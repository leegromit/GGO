import { describe, expect, it } from 'vitest';
import { createBall, stepBall, crossingGoalLine, resetBallTo, predictBallAtX, ballSpeed } from '../src/sim/ball';
import { BALL, CONTAINMENT, GOAL } from '../src/config/arena';

function kick(b: ReturnType<typeof createBall>, vx: number, vy: number, vz: number, spin = 0) {
  b.vel = { x: vx, y: vy, z: vz };
  b.spin = spin;
}

describe('S2 GGOBall 物理与进球判定', () => {
  it('平踢进右上角：越过 +x 门线后返回主队得分', () => {
    const b = createBall();
    resetBallTo(b, 1.0, 0.06);
    kick(b, 2.4, 0.6, 0.0);
    let goal = null as number | null;
    for (let i = 0; i < 240 && goal === null; i++) {
      stepBall(b, 1 / 120);
      goal = crossingGoalLine(b);
    }
    expect(goal).toBe(0);
    expect(b.pos.y).toBeLessThan(GOAL.height);
    expect(Math.abs(b.pos.z)).toBeLessThan(GOAL.halfWidth);
  });

  it('镜像方向攻左门：客队得分', () => {
    const b = createBall();
    resetBallTo(b, -1.0, -0.05);
    kick(b, -2.4, 0.55, 0.0);
    let goal = null as number | null;
    for (let i = 0; i < 240 && goal === null; i++) {
      stepBall(b, 1 / 120);
      goal = crossingGoalLine(b);
    }
    expect(goal).toBe(1);
  });

  it('打在门柱外侧的平射不是进球，且撞击门柱会反弹', () => {
    const b = createBall();
    resetBallTo(b, 1.5, GOAL.halfWidth + 0.03);
    kick(b, 3.0, 0, 0);
    let hitPost = false;
    let goal = null as number | null;
    for (let i = 0; i < 200 && goal === null; i++) {
      const ev = stepBall(b, 1 / 240);
      if (ev.some((e) => e.type === 'post' || e.type === 'crossbar')) hitPost = true;
      goal = crossingGoalLine(b);
    }
    expect(hitPost).toBe(true);
    expect(goal).toBeNull();
    expect(b.pos.x).toBeLessThan(CONTAINMENT.halfL + 0.01); // 未进入球网
  });

  it('高出横梁的球撞网顶/围挡反弹，不算进球', () => {
    const b = createBall();
    resetBallTo(b, 1.6, 0.0);
    kick(b, 4.0, 2.2, 0);
    let goal = null as number | null;
    for (let i = 0; i < 200 && goal === null; i++) {
      stepBall(b, 1 / 240);
      goal = crossingGoalLine(b);
    }
    expect(goal).toBeNull();
    expect(b.pos.x).toBeLessThan(CONTAINMENT.halfL + 0.21);
  });

  it('正常射门进入门线后会被后网兜住，不会穿透战台飞出', () => {
    const b = createBall();
    resetBallTo(b, 1.0, 0);
    kick(b, 4.5, 0.2, 0);
    for (let i = 0; i < 600; i++) stepBall(b, 1 / 240);
    expect(Math.abs(b.pos.x)).toBeLessThanOrEqual(CONTAINMENT.halfL + GOAL.depth);
    expect(Math.abs(b.pos.z)).toBeLessThanOrEqual(CONTAINMENT.halfW);
    expect(Number.isFinite(b.pos.x + b.pos.y + b.pos.z)).toBe(true);
  });

  it('侧边围挡反射并保留部分能量；滚动摩擦使地滚球最终停下', () => {
    const b = createBall();
    resetBallTo(b, 0, 0.5);
    kick(b, 0, 0, 2.2);
    let bounced = false;
    for (let i = 0; i < 120; i++) {
      const ev = stepBall(b, 1 / 120);
      if (ev.some((e) => e.type === 'wall')) bounced = true;
    }
    expect(bounced).toBe(true);
    for (let i = 0; i < 2400; i++) stepBall(b, 1 / 120);
    expect(ballSpeed(b)).toBeLessThan(0.02);
  });

  it('弧线球会真实横向偏移（同一初速下，spin 不同落点不同），且衰减', () => {
    const plain = createBall();
    const curly = createBall();
    resetBallTo(plain, -1.0, 0);
    resetBallTo(curly, -1.0, 0);
    kick(plain, 2.0, 0.5, 0, 0);
    kick(curly, 2.0, 0.5, 0, 2.4);
    for (let i = 0; i < 60; i++) {
      stepBall(plain, 1 / 180);
      stepBall(curly, 1 / 180);
    }
    expect(Math.abs(curly.pos.z - plain.pos.z)).toBeGreaterThan(0.05);
    expect(Math.abs(curly.spin)).toBeLessThan(2.4);
    expect(Math.abs(plain.pos.z)).toBeLessThan(0.06);
  });

  it('predictBallAtX 与真实步进到门线的结果一致（误差容忍 1 步）', () => {
    const b = createBall();
    resetBallTo(b, -1.1, 0.02);
    kick(b, -2.6, 0.8, 0.28, 1.6);
    const pred = predictBallAtX(b, -CONTAINMENT.halfL);
    expect(Number.isFinite(pred.t)).toBe(true);
    let t = 0;
    while (t < pred.t - 0.002) {
      stepBall(b, 1 / 180);
      t += 1 / 180;
    }
    stepBall(b, 1 / 180);
    t += 1 / 180;
    expect(Math.abs(b.pos.z - pred.z)).toBeLessThan(0.09);
    expect(Math.abs(pred.t - t)).toBeLessThan(0.02);
  });

  it('球半径常量未被意外改写', () => {
    expect(BALL.radius).toBe(0.025);
    expect(GOAL.depth).toBe(0.16);
  });
});
