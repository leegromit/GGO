import { CONTAINMENT, GOAL } from '../config/arena';
import type { SkillDef } from '../config/types';
import { cloneBall, createBall, predictBallAtX, type BallState } from './ball';
import { clamp, norm2, type V2 } from './math';

/**
 * GGOSkill 的弹道规划器：绝招不是动画——它生成一份真实的球速/抬升/弧线参数，
 * 之后完全由 GGOBall 物理步进（可被扑救、门柱、围挡影响）。命中与否由真实弹道决定。
 */

export interface SkillLaunchPlan {
  /** 发射初速（真实 ball.vel）与侧向弧线加速度 */
  vel: { x: number; y: number; z: number };
  spin: number;
  /** 按当前真实弹道预测到门线的落点（不含门框/门将碰撞） */
  landingZ: number;
  landingY: number;
  flightT: number;
  /** 预测落点是否在球门框内（横梁/门柱内沿） */
  onFrame: boolean;
  /** 如果球没有弧线（直线），门将的“直觉”落点 */
  straightZ: number;
  /** 期望瞄准的球门一侧 */
  targetZ: number;
}

export interface SkillLaunchInput {
  ballPos: V2;
  team: number;
  skill: SkillDef;
  keeperZ?: number;
  /** 0..1 射手射门属性归一化 */
  shooting: number;
  rng: () => number;
}

export function goalXFor(team: number): number {
  return team === 0 ? CONTAINMENT.halfL : -CONTAINMENT.halfL;
}

/**
 * 绝招发射规划：
 * 1) 根据门将位置选择远角（若门将居中，按技能弧线正/负与随机种子选一侧）；
 * 2) 在初速方向区间内搜索，使「弧线球实际到门线的落点」落在框内且尽量靠近目标 z；
 * 3) 直线直觉落点（spin=0）与弧线落点差距越大，门将越容易被晃开。
 */
export function planSkillLaunch(inp: SkillLaunchInput): SkillLaunchPlan {
  const { ballPos, team, skill, shooting, rng } = inp;
  const gx = goalXFor(team);
  const distance = Math.hypot(gx - ballPos.x, ballPos.z);
  // 弧线符号由技能定义：正 = 朝当前运动方向的 +侧弯曲；离球门越近弧线展开空间越小，因此按距离缩放
  const spinBase = skill.curveAccel * (1.08 - clamp(distance / 4.6, 0, 0.5));
  const speed = skill.speed * (0.955 + 0.075 * clamp(shooting, 0, 1));
  const lift = skill.lift * (0.92 + 0.16 * rng());
  const kz = inp.keeperZ ?? 0;
  // 目标：远离门将的一侧（门将偏左 → 打右）。门将居中：弧线正值（向 +z 弯）时偏 +z 方向，以便弧线有空间展开
  let side = kz > 0.02 ? -1 : kz < -0.02 ? 1 : spinBase >= 0 ? 1 : -1;
  const innerW = GOAL.halfWidth - GOAL.postRadius - 0.036;
  let targetZ = clamp(side * 0.15 + kz * 0.15, -innerW + 0.012, innerW - 0.012);
  const boundaryZ = GOAL.halfWidth - GOAL.postRadius - 0.028;

  interface Cand {
    aimZ: number;
    lz: number;
    ly: number;
    t: number;
    onFrame: boolean;
    score: number;
  }
  const candidates: Cand[] = [];
  // 初始方向：以直线瞄准 z 从 -0.9 到 0.9 采样（压缩到可行角度）
  for (let aimZ = -0.95; aimZ <= 0.9501; aimZ += 0.05) {
    const sim = createBall();
    sim.pos = { x: ballPos.x, y: 0.025, z: ballPos.z };
    const d = norm2({ x: gx - ballPos.x, z: aimZ - ballPos.z });
    sim.vel = { x: d.x * speed, y: lift, z: d.z * speed };
    sim.spin = spinBase;
    const pred = predictBallAtX(sim, gx, 3.0);
    if (!Number.isFinite(pred.t)) continue;
    const onFrame = Math.abs(pred.z) <= boundaryZ && pred.y > 0.015 && pred.y <= GOAL.height - GOAL.crossbarRadius - 0.025;
    // 目标侧偏好得分：落点越靠近期望 z 越好；出框重罚
    let score = -Math.abs(pred.z - targetZ) * 3.2 - Math.abs(pred.y - 0.07) * 0.55;
    if (!onFrame) score -= 8 + Math.min(4, Math.abs(pred.z) - boundaryZ + Math.max(0, pred.y - (GOAL.height - 0.045)));
    candidates.push({ aimZ, lz: pred.z, ly: pred.y, t: pred.t, onFrame, score });
  }
  candidates.sort((a, b) => b.score - a.score);
  let best = candidates[0];
  if (!best) {
    // 极端角度（几乎贴门柱）兜底：直接直线踢向最近门柱内侧
    const fallbackZ = clamp(kz > 0 ? -innerW : innerW, -innerW, innerW);
    const d = norm2({ x: gx - ballPos.x, z: fallbackZ - ballPos.z });
    return {
      vel: { x: d.x * speed, y: lift, z: d.z * speed }, spin: 0, landingZ: fallbackZ, landingY: 0.08, flightT: distance / speed,
      onFrame: true, straightZ: fallbackZ, targetZ: fallbackZ,
    };
  }

  // 加入小量“射手手感”扰动：70% 射门属性时误差极小，仍有手感波动
  const humanErr = (rng() + rng() - 1) * (1 - clamp(shooting, 0, 1)) * 0.11;
  // 若扰动会明显出框，则减半，保证绝招大致有威胁（不是必定进）
  let chosen = best;
  for (const c of candidates) {
    if (!c.onFrame) continue;
    if (Math.abs(c.lz - (best.lz + humanErr)) < Math.abs(chosen.lz - (best.lz + humanErr))) chosen = c;
  }
  const w = 0.05 * clamp(shooting + 0.15, 0, 1);
  const aimZFinal = clamp(chosen.aimZ + (rng() - 0.5) * 0.03, -0.95, 0.95);
  const delta = aimZFinal - chosen.aimZ;
  const d = norm2({ x: gx - ballPos.x, z: aimZFinal - ballPos.z });
  // 重新精确预测最终落点
  const simFinal = createBall();
  simFinal.pos = { x: ballPos.x, y: 0.025, z: ballPos.z };
  simFinal.vel = { x: d.x * speed, y: lift, z: d.z * speed };
  simFinal.spin = spinBase;
  const predFinal = predictBallAtX(simFinal, gx, 3.0);
  const landingZ = predFinal.z;
  const landingY = predFinal.y;
  const onFrame = Number.isFinite(predFinal.t) && Math.abs(landingZ) <= boundaryZ && landingY > 0.015 && landingY <= GOAL.height - GOAL.crossbarRadius - 0.025;
  // 直线（无 spin）落点，用于门将误判
  const simStraight = createBall();
  simStraight.pos = { x: ballPos.x, y: 0.025, z: ballPos.z };
  simStraight.vel = { x: d.x * speed, y: lift, z: d.z * speed };
  simStraight.spin = 0;
  const predStraight = predictBallAtX(simStraight, gx, 3.0);
  const straightZ = Number.isFinite(predStraight.t) ? predStraight.z : aimZFinal;
  void w;
  void delta;
  return {
    vel: { x: d.x * speed, y: lift, z: d.z * speed },
    spin: spinBase,
    landingZ: Number.isFinite(landingZ) ? landingZ : aimZFinal,
    landingY: Number.isFinite(landingY) ? landingY : 0,
    flightT: Number.isFinite(predFinal.t) ? predFinal.t : 1,
    onFrame,
    straightZ,
    targetZ,
  };
}

/** 门将能否识破弧线：反应、选位越好越可能提前读出；技能 keeperRead 越低越难读。 */
export function keeperReadsSkill(reflexes: number, positioning: number, skill: SkillDef, rng: () => number): boolean {
  const p = clamp(0.12 + 0.22 * reflexes + 0.12 * positioning + 0.35 * skill.keeperRead, 0.08, 0.72);
  return rng() < p;
}
