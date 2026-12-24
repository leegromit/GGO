import { BALL, CONTAINMENT, GOAL } from '../config/arena';
import { clamp, type V2, type V3 } from './math';

export type TouchKind = 'dribble' | 'pass' | 'shot' | 'clear' | 'skill' | 'deflect' | 'keeper' | 'loose';

export interface BallState {
  pos: V3;
  vel: V3;
  /** 横向弧线加速度因子：正值使球朝运动方向左侧弯曲（+z 当沿 +x 前进时朝... 由实现决定）。 */
  spin: number;
  lastTouchId: string | null;
  lastTouchTeam: number;
  lastTouchKind: TouchKind;
  /** 自上次触球以来的飞行时间（秒） */
  sinceTouch: number;
  /** 门将当前这一脚收到的「识破信号」：由马赫效应/弧线/门将反应共同决定的误差；普通射门近似 0 */
  keeperNoise?: number;
}

export interface BallEvent {
  type: 'wall' | 'netBack' | 'post' | 'crossbar' | 'floor' | 'goal';
  side?: number;
  speed?: number;
  pos?: V2;
  normal?: V2;
}

export function createBall(): BallState {
  return {
    pos: { x: 0, y: BALL.radius, z: 0 },
    vel: { x: 0, y: 0, z: 0 },
    spin: 0,
    lastTouchId: null,
    lastTouchTeam: 0,
    lastTouchKind: 'loose',
    sinceTouch: 0,
  };
}

export function resetBallTo(state: BallState, x = 0, z = 0): void {
  state.pos.x = x;
  state.pos.y = BALL.radius;
  state.pos.z = z;
  state.vel.x = 0;
  state.vel.y = 0;
  state.vel.z = 0;
  state.spin = 0;
  state.lastTouchId = null;
  state.lastTouchTeam = 0;
  state.lastTouchKind = 'loose';
  state.sinceTouch = 0;
  state.keeperNoise = undefined;
}

export function cloneBall(b: BallState): BallState {
  return { ...b, pos: { ...b.pos }, vel: { ...b.vel } };
}

/**
 * 足球积分（半隐式欧拉，固定步长由调用者决定）：
 * - 地面滚动：速度相关阻力 dv/dt = -(roll + dragK*|v|)·v̂；
 * - 腾空：重力 + 空气阻力 + 弧线横向加速度（spin 沿运动方向垂直，spin 指数衰减）；
 * - 战台四周围挡回弹：法向恢复系数 + 切向阻尼；
 * - 门柱（竖直圆柱）、横梁（水平圆柱）、球网后壁回弹；进球由 crossingGoalLine 报告。
 * 返回事件列表用于表现/音效，位置状态直接原地更新。
 */
export function stepBall(
  b: BallState,
  dt: number,
  /** 是否应用四壁/门柱碰撞。纯弹道预测传 false，调用方自行判断越过球门线。 */
  collide = true,
): BallEvent[] {
  const events: BallEvent[] = [];
  const r = BALL.radius;
  const p = b.pos;
  const v = b.vel;
  b.sinceTouch += dt;

  // 1) 竖直方向
  const airborne = p.y > r + 1e-5 || v.y > 0;
  if (airborne) {
    v.y -= BALL.gravity * dt;
    p.y += v.y * dt;
    if (p.y < r) {
      p.y = r;
      if (v.y < -0.25) {
        events.push({ type: 'floor', speed: Math.abs(v.y), pos: { x: p.x, z: p.z } });
      }
      v.y = -v.y * BALL.bounceRestitution;
      if (Math.abs(v.y) < 0.3) v.y = 0;
      // 落地损耗地面速度
      v.x *= 0.93;
      v.z *= 0.93;
    }
  } else {
    p.y = r;
    v.y = 0;
  }

  // 2) 水平方向阻力 + 弧线
  const hs = Math.hypot(v.x, v.z);
  if (hs > 1e-6) {
    const rolling = p.y <= r + 1e-4;
    const linear = rolling ? BALL.rollFriction : 0.08;
    const dragA = linear + BALL.dragK * (rolling ? 1 : 0.35) * hs;
    const ux = v.x / hs;
    const uz = v.z / hs;
    v.x -= dragA * hs * ux * dt;
    v.z -= dragA * hs * uz * dt;
    // 侧向弧线加速度：垂直于当前速度方向
    if (Math.abs(b.spin) > 1e-4) {
      const curveA = b.spin * (rolling ? 1 : 0.55);
      v.x += -uz * curveA * dt;
      v.z += ux * curveA * dt;
    }
  }
  b.spin *= Math.exp(-BALL.spinDecay * dt);
  if (Math.abs(b.spin) < 0.02) b.spin = 0;

  // 3) 位置推进
  p.x += v.x * dt;
  p.z += v.z * dt;

  if (!collide) return events;

  // 4) 门柱 / 横梁（在四壁之前处理，避免穿透）
  for (const sx of [-1, 1]) {
    const gx = sx * CONTAINMENT.halfL;
    for (const sz of [-1, 1]) {
      const gz = gx, gzz = sz * GOAL.halfWidth;
      if (p.y < GOAL.height + r) {
        const dx = p.x - gx;
        const dz = p.z - gzz;
        const d = Math.hypot(dx, dz);
        const minD = GOAL.postRadius + r;
        if (d < minD && d > 1e-6) {
          const nx = dx / d;
          const nz = dz / d;
          p.x = gx + nx * minD;
          p.z = gzz + nz * minD;
          const vn = v.x * nx + v.z * nz;
          if (vn < 0) {
            v.x -= (1 + 0.66) * vn * nx;
            v.z -= (1 + 0.66) * vn * nz;
            events.push({ type: 'post', speed: Math.abs(vn), pos: { x: p.x, z: p.z } });
          }
        }
      }
    }
    // 横梁：球心在 x 接近门线时，与 (gx, GOAL.height) 的距离
    if (Math.abs(p.z) < GOAL.halfWidth + r * 0.2) {
      const dx = p.x - gx;
      const dy = p.y - GOAL.height;
      const d = Math.hypot(dx, dy);
      const minD = GOAL.crossbarRadius + r;
      if (d < minD && d > 1e-6) {
        const nx = dx / d;
        const ny = dy / d;
        p.x = gx + nx * minD;
        p.y = GOAL.height + ny * minD;
        const vn = v.x * nx + v.y * ny;
        if (vn < 0) {
          v.x -= 1.62 * vn * nx;
          v.y -= 1.62 * vn * ny;
          events.push({ type: 'crossbar', speed: Math.abs(vn), pos: { x: p.x, z: p.z } });
        }
      }
    }
  }

  // 5) 四周围挡（门洞区域放行）
  const inMouthZ = Math.abs(p.z) < GOAL.halfWidth - r * 0.15;
  const belowBar = p.y < GOAL.height - r * 0.15;
  const withinBack = Math.abs(p.x) > CONTAINMENT.halfL;

  // 左右端线 / 球网
  if (inMouthZ && belowBar) {
    // 门洞内部：后网
    const backLimit = CONTAINMENT.halfL + GOAL.depth;
    if (Math.abs(p.x) > backLimit - r) {
      p.x = Math.sign(p.x) * (backLimit - r);
      if (Math.sign(v.x) === Math.sign(p.x) && Math.abs(v.x) > 1e-6) {
        v.x *= -0.18;
        v.z *= 0.35;
        events.push({ type: 'netBack', speed: Math.abs(v.x), pos: { x: p.x, z: p.z } });
      }
    }
  } else if (Math.abs(p.x) > CONTAINMENT.halfL - r) {
    const sx = Math.sign(p.x);
    p.x = sx * (CONTAINMENT.halfL - r);
    if (v.x * sx > 0) {
      const impact = Math.abs(v.x);
      v.x = -v.x * CONTAINMENT.restitution;
      v.z *= CONTAINMENT.tangentDamping;
      events.push({
        type: 'wall', speed: impact, pos: { x: p.x, z: p.z },
        normal: { x: -sx, z: 0 },
      });
    }
  }
  if (Math.abs(p.z) > CONTAINMENT.halfW - r) {
    const sz = Math.sign(p.z);
    p.z = sz * (CONTAINMENT.halfW - r);
    if (v.z * sz > 0) {
      const impact = Math.abs(v.z);
      v.z = -v.z * CONTAINMENT.restitution;
      v.x *= CONTAINMENT.tangentDamping;
      events.push({
        type: 'wall', speed: impact, pos: { x: p.x, z: p.z },
        normal: { x: 0, z: -sz },
      });
    }
  }
  // 防止门内贴边时的极端飞越
  if (withinBack === false && belowBar && inMouthZ) {
    // 正常门洞内，x 可超过 halfL 直到后网
  }
  void clamp;
  return events;
}

/**
 * 检查是否完成进球：球心越过门线（±CONTAINMENT.halfL），|z|<GOAL.halfWidth，y<GOAL.height。
 * 返回得分方索引：0 = 主队（攻右门 +x），1 = 客队（攻左门 -x）；无进球返回 null。
 */
export function crossingGoalLine(b: BallState): number | null {
  if (Math.abs(b.pos.z) >= GOAL.halfWidth) return null;
  if (b.pos.y >= GOAL.height) return null;
  if (b.pos.x > CONTAINMENT.halfL) return 0;
  if (b.pos.x < -CONTAINMENT.halfL) return 1;
  return null;
}

export function ballSpeed(b: BallState): number {
  return Math.hypot(b.vel.x, b.vel.z);
}

/**
 * 外推当前弹道（速度/弧线保持、无重力以外的扰动）到指定 x 平面（如球门线），
 * 用于射正判定、门将预判与自动瞄准。返回落点 y/z 与飞行时间（秒）；若轨迹在到达前停止则 t = Infinity。
 */
export function predictBallAtX(b: BallState, targetX: number, maxT = 4): { y: number; z: number; t: number } {
  const sim = cloneBall(b);
  let t = 0;
  const dt = 1 / 180;
  const delta = targetX - b.pos.x;
  if (Math.abs(delta) < 1e-6) return { y: b.pos.y, z: b.pos.z, t: 0 };
  const dirSign = Math.sign(delta);
  if (Math.sign(b.vel.x) !== dirSign) return { y: 0, z: 0, t: Infinity };
  while (t < maxT) {
    stepBall(sim, dt, false);
    t += dt;
    if (Math.sign(sim.vel.x) !== dirSign) break;
    if ((sim.pos.x - targetX) * dirSign >= 0) {
      // 门线外沿被门框/后网挡住的轨迹，预测阶段直接判为无效弹道
      if (sim.pos.y >= GOAL.height || Math.abs(sim.pos.z) >= GOAL.halfWidth) {
        return { y: sim.pos.y, z: sim.pos.z, t: Infinity };
      }
      return { y: sim.pos.y, z: sim.pos.z, t };
    }
    const hs = Math.hypot(sim.vel.x, sim.vel.z);
    if (hs < 0.03 && sim.pos.y <= BALL.radius + 1e-4) break;
  }
  return { y: 0, z: 0, t: Infinity };
}
