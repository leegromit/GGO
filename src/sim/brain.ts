import { BALL, CONTAINMENT, GOAL, PLAYER_LIMITS } from '../config/arena';
import { SKILL_BY_ID } from '../config/skills';
import type { FormationDef, SkillDef, TacticalParams } from '../config/types';
import { predictBallAtX, type BallState } from './ball';
import { computeStation, type Phase, type StationContext } from './formation';
import {
  add2, clamp, clamp01, clone2, dist2, dot2, fromAttackFrame, len2, lerp2, mul2, norm2, perp2, sub2,
  toAttackFrame, type V2,
} from './math';
import {
  attackDir, attrNorm, baseNorm, isKeeper, type BrainMode, type PlayerState,
} from './player';

/**
 * GGOBrain：每名球员独立的决策器。
 *
 * 决策管线（无副作用，只读快照 → 返回输出，由 Match 统一写回并结算）：
 *   感知（球、队友、对手、战术、球权阶段）
 *     → 角色/个性/战术加权评估（效用评分）
 *     → 显式行为模式（BrainMode：carry/pass/shoot/support/cover/tackle/intercept/keeper/chase）
 *     → 移动目标点 / 动作请求（pass / shoot / skill）
 *     → 领队意图融合（finalizeOutfieldIntent：指令改变目标与紧迫度，不直接写位置）
 *
 * 守门员独立分支 keeperBrain：预测来球到门线的落点并横移，信号带「识破误差」。
 */

type TacticsParams = TacticalParams;

export interface BrainContext {
  me: PlayerState;
  /** 同队球员（含自己），按槽位顺序 */
  mates: PlayerState[];
  opponents: PlayerState[];
  ball: BallState;
  team: number;
  phase: Phase;
  tactic: TacticsParams;
  formation: FormationDef;
  rng: () => number;
  clockMs: number;
  sinceTurnoverMs: number;
  possession: 'mine' | 'team' | 'opponent' | 'loose';
  carrierId: string | null;
  /** 队友传球飞行中、本次传球的指定接球人 id（接球人会主动迎球） */
  passTargetId?: string | null;
  /** 当前对球有求取意向的落点（世界坐标，x,z） */
  ballPred: V2;
  /** 门将预判偏差（仅门将大脑使用；由持球者的弧线/技能和门将识破能力共同决定） */
  keeperReadNoise?: number;
  /** 对方球门中心 / 本方球门中心（世界 x,z） */
  oppGoal: V2;
  ownGoal: V2;
  oppGoalX: number;
  ownGoalX: number;
  /** 对方守门员（若在场） */
  oppKeeper?: PlayerState;
  practice: boolean;
}

export interface BrainOutput {
  mode: BrainMode;
  reason: string;
  target: V2 | null;
  urgency: number;
  /** 由大脑决定的移动目标（false 表示不移动） */
  brainMove?: boolean;
  /** 动作请求：由 Match 结算（需要持球等资格校验） */
  request?: 'pass' | 'shoot' | 'skill' | null;
}

export interface PassOption {
  targetId: string;
  aim: V2;
  leadTime: number;
  speed: number;
  distance: number;
  forward: number;
  openness: number;
  clearance: number;
  risk: number;
  score: number;
  reason: string;
}

export interface ShotPlan {
  /** 球门线上期望落点（世界 z） */
  targetZ: number;
  dir: V2;
  speed: number;
  lift: number;
  quality: number;
  distance: number;
}

export function isGoalieBrain(p: PlayerState): boolean {
  return p.slot.duty === 'keeper';
}

/** 判断球员是否处于可释放绝招的位置条件（能量/冷却由调用方另行校验）。 */
export function canCastSkill(me: PlayerState, skill: SkillDef): boolean {
  const rel = toAttackFrame(me.team, me.pos);
  if (rel.x < skill.minAttackX) return false;
  const gx = attackDir(me.team) * CONTAINMENT.halfL;
  const goalDist = Math.hypot(gx - me.pos.x, 0 - me.pos.z);
  return goalDist <= skill.maxRange;
}

export function nearestOppDist(me: PlayerState, opponents: PlayerState[]): number {
  let best = Infinity;
  for (const o of opponents) {
    const d = dist2(me.pos, o.pos);
    if (d < best) best = d;
  }
  return best;
}

/** 预测足球在 h 秒后的位置：按与 stepBall 相同的滚动/空气阻力做解析近似。 */
export function ballPred(ctx: { ball: BallState }, horizon = 0.16): V2 {
  const b = ctx.ball;
  const h = clamp(horizon, 0.03, 0.5);
  const speed = Math.hypot(b.vel.x, b.vel.z);
  if (speed < 0.05) return { x: b.pos.x, z: b.pos.z };
  const k = BALL.rollFriction + BALL.dragK * speed;
  const dist = (speed / k) * (1 - Math.exp(-k * h));
  return { x: b.pos.x + (b.vel.x / speed) * dist, z: b.pos.z + (b.vel.z / speed) * dist };
}

// ---------------------------------------------------------------------------
//  传球与射门评估
// ---------------------------------------------------------------------------

function laneClearance(from: V2, to: V2, opponents: PlayerState[]): { clearance: number } {
  let minClear = Infinity;
  const dl = len2(sub2(to, from));
  if (dl < 1e-6) return { clearance: 0 };
  const dir = mul2(sub2(to, from), 1 / dl);
  const n = perp2(dir);
  for (const o of opponents) {
    if (isKeeper(o)) continue;
    const rel = sub2(o.pos, from);
    const along = dot2(rel, dir);
    if (along < 0.02 || along > dl + 0.08) continue;
    const lateral = Math.abs(dot2(rel, n));
    minClear = Math.min(minClear, Math.max(0, lateral - 0.052));
  }
  return { clearance: minClear };
}

/**
 * 枚举传给每名队友的传球选项并做效用评分。
 * 评分因子：向前推进、接球人周围空间（openness）、线路通畅度（clearance × 战术 passRisk）、
 * 接球人受盯防程度、距离风险、接球人威胁位置、反击直塞、边/中路倾向、快速传递短传加分、后场安全、门将回传惩罚。
 */
export function evaluatePassOptions(
  me: PlayerState,
  mates: PlayerState[],
  opponents: PlayerState[],
  tactic: TacticsParams,
  opts: { force?: boolean; keeperMode?: boolean } = {},
): PassOption[] {
  const options: PassOption[] = [];
  const dir = attackDir(me.team);
  const fieldL = CONTAINMENT.halfL;
  const maxZ = CONTAINMENT.halfW - 0.06;
  for (const mate of mates) {
    if (mate.id === me.id) continue;
    if (isKeeper(mate) && !opts.keeperMode) {
      // 非门将很少回传门将；只有在受压且没有更好选择时才考虑（评分压低）
    }
    const d0 = dist2(me.pos, mate.pos);
    if (d0 < 0.095) continue;
    const speedBase = 1.25 + 0.5 * attrNorm(me, 'passing');
    const flight = d0 / (speedBase + d0 * 0.45);
    const lead = clamp(flight * 0.92, 0, 0.56);
    let aim = add2(mate.pos, mul2(mate.vel, lead));
    // 接球点不越出台面：若领先量会出界，则缩短领先量并朝接球者当前位置回收
    aim = {
      x: clamp(aim.x, -fieldL + 0.07, fieldL - 0.07),
      z: clamp(aim.z, -maxZ, maxZ),
    };
    // 让球领向接球者前进方向
    const d = dist2(me.pos, aim);
    if (d < 0.1) continue;
    if (isKeeper(mate) && Math.abs(aim.x - me.pos.x) > 0.85) continue;
    const forward = (aim.x - me.pos.x) * dir;
    const { clearance } = laneClearance(me.pos, aim, opponents);
    let markPressure = 0;
    let closestOpp = 9;
    for (const o of opponents) {
      const od = dist2(o.pos, aim);
      if (!isKeeper(o)) closestOpp = Math.min(closestOpp, od);
      if (od < 0.23) markPressure += 1 - od / 0.23;
    }
    // 对方门将离接球点太近也会压缩接球空间
    const keeperNear = ctxOppKeeperNear(opponents, aim);
    closestOpp -= keeperNear * 0.004;
    const openness = clamp01(closestOpp / 0.38);
    const laneScore = clearance === Infinity ? 1 : clamp01(clearance / 0.13);
    const toKeeper = isKeeper(mate);
    let score = 0;
    if (opts.keeperMode) {
      // 门将出球：优先找离自己较近、身边无人、且向前的安全点；避免直接送给被夹防的人
      score += openness * 1.2 + laneScore * 1.0 + clamp01(forward / 1.2) * 0.8 - markPressure * 0.9 - Math.max(0, d - 0.85) * 0.75;
      if (toKeeper) continue;
      if (clearance < 0.055 && d > 0.36) score -= 1.4;
    } else {
      score += forward * 1.72 * tactic.passForward;
      score += (openness - 0.5) * 0.52;
      score += (laneScore - 0.5) * 0.8 * tactic.passRisk;
      score -= markPressure * 0.5 / Math.max(0.55, tactic.passRisk);
      score -= Math.max(0, d - 0.75) * 0.62;
      score -= Math.max(0, 0.32 - d) * 0.8; // 贴身倒脚容易被断，降低无谓短传
      score += ((mate.pos.x * dir) / fieldL) * 0.12 * tactic.passForward;
      if (toKeeper) score -= 1.4;
      if (mate.slot.duty === 'striker') score += 0.1 * tactic.passForward;
      if (tactic.counter > 0.4 && forward > 0.25) score += 0.55 * tactic.counter * tactic.passForward;
      if (tactic.wideFocus > 0) {
        score += 0.34 * tactic.wideFocus * Math.min(1, Math.abs(mate.pos.z) / 0.45)
          * (forward > 0.03 || Math.abs(me.pos.z) > 0.25 ? 1 : 0.5);
      }
      if (tactic.centralFocus > 0) {
        score += 0.4 * tactic.centralFocus * (1 - Math.min(1, Math.abs(mate.pos.z) / 0.45));
      }
      if (tactic.quickPass > 1.25 && d < 0.62) score += 0.2 * (tactic.quickPass - 1);
      const nearOwnGoal = me.pos.x * dir < -fieldL * 0.62;
      if (nearOwnGoal && forward < 0.05) score -= 0.9;
      if (me.pos.x * dir > 1.15 && mate.pos.x * dir > 1.3) score += 0.35;
    }
    if (opts.force) score += 0.8;
    const quick = opts.keeperMode ? 1.25 : tactic.quickPass;
    const speed = clamp((speedBase + d * 0.45) * quick, 1.15, 3.05);
    const risk = clamp01(1 - laneScore * 0.72 - openness * 0.28);
    options.push({
      targetId: mate.id,
      aim,
      leadTime: lead,
      speed,
      distance: d,
      forward,
      openness,
      clearance: clearance === Infinity ? 2 : clearance,
      risk,
      score,
      reason: `${mate.card.name}（${mate.slot.label}）`,
    });
  }
  options.sort((a, b) => b.score - a.score);
  return options;
}

function ctxOppKeeperNear(opponents: PlayerState[], _p: V2): number {
  for (const o of opponents) if (isKeeper(o)) return 1;
  return 0;
}

/**
 * 普通射门规划：选择远离门将的一侧；球速由射门属性/力量/距离决定；
 * 瞄准误差随射门属性、距离、被逼抢程度变化（两次均匀分布的近正态）。
 */
export function computeShotPlan(
  ctx: Pick<BrainContext, 'me' | 'opponents' | 'oppGoalX' | 'oppKeeper' | 'rng' | 'team'>,
  opts: { power?: number; placement?: 'far' | 'near' } = {},
): ShotPlan {
  const me = ctx.me;
  const dir = attackDir(ctx.team);
  const gx = ctx.oppGoalX;
  const d = Math.abs(gx - me.pos.x);
  const shooting = attrNorm(me, 'shooting');
  const kz = ctx.oppKeeper ? ctx.oppKeeper.pos.z : 0;
  const power = opts.power ?? 1;
  let side: number;
  if (opts.placement === 'near') side = kz > 0.015 ? 1 : kz < -0.015 ? -1 : (ctx.rng() < 0.5 ? 1 : -1);
  else side = kz > 0.015 ? -1 : kz < -0.015 ? 1 : (ctx.rng() < 0.5 ? -1 : 1);
  const targetZ = clamp(side * 0.162 + kz * 0.1, -(GOAL.halfWidth - 0.038), GOAL.halfWidth - 0.038);
  const speed = (1.95 + 0.74 * shooting + 0.4 * baseNorm(me, 'strength')) * power * (1.06 - clamp(d / 3.2, 0, 0.24));
  const pressure = nearestOppDist(me, ctx.opponents) < 0.15 ? 0.55 : 0;
  const sigma = (1 - shooting) * 0.102 + d * 0.036 + pressure * 0.05;
  const err = (ctx.rng() + ctx.rng() - 1) * sigma * 2.1;
  const aimZ = clamp(targetZ + err, -(GOAL.halfWidth + 0.07), GOAL.halfWidth + 0.07);
  const lift = 0.07 + 0.12 * shooting + (pressure > 0 ? 0.08 : 0);
  const aim: V2 = { x: gx, z: aimZ };
  const dirTo = norm2(sub2(aim, me.pos));
  const quality = clamp01((0.45 + 0.4 * shooting + 0.15 * attrNorm(me, 'control')) * (1 - clamp(d / 3.0, 0, 0.5)) - pressure * 0.22);
  return { targetZ: aimZ, dir: dirTo, speed, lift, quality, distance: d };
}

/** 射门意愿（效用值）：> threshold 即倾向起脚。综合距离、角度、门将站位、压迫、属性、个性、战术。 */
function evaluateShotDesire(ctx: BrainContext): number {
  const { me, tactic, opponents } = ctx;
  const rel = toAttackFrame(me.team, me.pos);
  if (rel.x < 0.4) return -1;
  const t = me.card.personality.traits;
  const distGoal = Math.hypot(ctx.oppGoalX - me.pos.x, me.pos.z);
  const range = 1.38 + 0.48 * t.shotAppetite * tactic.shotBias + 0.1 * attrNorm(me, 'shooting');
  if (distGoal > range) return -1 + (rel.x - 0.4) * 0.2;
  const angleQuality = 1 - clamp(Math.abs(me.pos.z) / (CONTAINMENT.halfW * 0.96), 0, 1) * 0.72;
  const distanceQuality = 1 - clamp(distGoal / range, 0, 1);
  const pressure = nearestOppDist(me, opponents);
  const pressurePenalty = pressure < 0.085 ? 0.4 : pressure < 0.15 ? 0.18 : 0;
  const keeperOff = ctx.oppKeeper ? Math.abs(ctx.oppKeeper.pos.x - ctx.oppGoalX) : 0.35;
  const keeperOpen = clamp(keeperOff / 0.4, 0, 1) * 0.26;
  const attrBoost = 0.32 * attrNorm(me, 'shooting') + 0.12 * attrNorm(me, 'control');
  let value = -0.42 + distanceQuality * 1.2 + angleQuality * 0.6 + keeperOpen + attrBoost;
  value += (t.shotAppetite - 0.75) * 0.55 + (t.riskTolerance - 0.8) * 0.22;
  value *= 0.74 + 0.26 * tactic.shotBias;
  value -= pressurePenalty;
  if (distGoal < 0.55 && !ctx.oppKeeper) value += 1.2;
  return value;
}

// ---------------------------------------------------------------------------
//  站位 / 支援 / 带球
// ---------------------------------------------------------------------------

function stationFor(ctx: BrainContext, phase: Phase): { x: number; z: number } {
  const ballRel = toAttackFrame(ctx.team, ctx.ballPred);
  let sumX = 0;
  let n = 0;
  let oppDeepX = 1;
  for (const m of ctx.mates) {
    if (!isKeeper(m)) {
      sumX += toAttackFrame(ctx.team, m.pos).x;
      n++;
    }
  }
  for (const o of ctx.opponents) {
    if (!isKeeper(o)) oppDeepX = Math.min(oppDeepX, toAttackFrame(ctx.team, o.pos).x);
  }
  const lineX = n > 0 ? sumX / n : ballRel.x;
  const sc: StationContext = {
    team: ctx.team, slot: ctx.me.slot, formation: ctx.formation, tactic: ctx.tactic,
    phase, ballRel, lineX, oppDepthX: oppDeepX, sinceTurnoverMs: ctx.sinceTurnoverMs,
  };
  let res = computeStation(sc);
  if (phase === 'defend' && ctx.me.slot.duty === 'defend') {
    // 高位防线受球位置牵制，不脱离整体太远
    if (ctx.tactic.pressIntensity > 0.8) {
      res.x = Math.min(res.x, Math.max(ballRel.x - 0.04, 0.33));
    }
    // 对手最有威胁的拖后点（不越位式保护可配置为后续工作；当前仅做深度牵制）
    if (ctx.tactic.pressHeight < 0.15 && oppDeepX < res.x) {
      res.x = Math.min(res.x, oppDeepX - 0.02);
    }
    res.x = Math.max(0.13, res.x);
  }
  return res;
}

function clampToField(p: V2, margin = 0.075): V2 {
  return {
    x: clamp(p.x, -CONTAINMENT.halfL + margin, CONTAINMENT.halfL - margin),
    z: clamp(p.z, -(CONTAINMENT.halfW - margin), CONTAINMENT.halfW - margin),
  };
}

/** 无球进攻支援：从阵型站位出发，修正为可接应的空当（与持球者保持三角、避开防守、前插）。 */
function supportSpot(ctx: BrainContext): V2 {
  const { me, carrierId, mates, opponents, tactic } = ctx;
  const dir = attackDir(ctx.team);
  const carrier = mates.find((m) => m.id === carrierId);
  let goal: V2 = fromAttackFrame(ctx.team, stationFor(ctx, 'attack'));
  if (carrier) {
    // 拉开接球角度：站位离持球者太近时后撤拉开
    const dToCarrier = dist2(goal, carrier.pos);
    if (dToCarrier < 0.2) {
      let away = norm2(sub2(goal, carrier.pos));
      if (len2(away) < 0.01) away = { x: -dir, z: me.slot.side === 'L' ? dir : -dir };
      goal = add2(goal, mul2(away, 0.22 - dToCarrier));
    }
    const forward = (goal.x - carrier.pos.x) * dir;
    // 锋线/中场保持不过分平行，提供纵向接应点
    if (me.slot.duty === 'striker') {
      const boxX = ctx.oppGoalX - dir * 0.3;
      // 若禁区内没有队友，前锋适度前插抢占射门空当
      const mateInBox = mates.some((m) => m.id !== me.id && (m.pos.x - ctx.oppGoalX) * dir > -0.36 && (m.pos.x - ctx.oppGoalX) * dir < 0);
      if (mateInBox) goal.x = Math.min(goal.x, ctx.oppGoalX - dir * 0.5);
      else goal.x = Math.max(goal.x, Math.min(boxX, ctx.oppGoalX - dir * 0.22));
    } else if (me.slot.duty === 'support') {
      if (forward < 0.08) goal = add2(goal, { x: dir * 0.07, z: 0 });
    }
    if (tactic.centralFocus > 0.5 && me.slot.duty === 'support') {
      goal = lerp2(goal, add2(carrier.pos, { x: dir * 0.3, z: 0 }), 0.42);
    }
    if (tactic.wideFocus > 0.5 && me.slot.duty === 'striker') {
      const side = me.pos.z === 0 ? (me.slot.side === 'L' ? -dir : dir) : Math.sign(me.pos.z);
      goal = lerp2(goal, { x: ctx.oppGoalX - dir * 0.26, z: side * 0.2 }, 0.6);
    }
    if (tactic.counter > 0.4 && ctx.sinceTurnoverMs < 5200 && me.slot.duty !== 'defend') {
      goal = add2(goal, { x: dir * 0.1, z: 0 });
    }
    // 不抢持球者的带球走廊：若站位正好挡在持球者与对方球门之间且太近，则横向让开
    const rel = sub2(goal, carrier.pos);
    const corridor = norm2(sub2(ctx.oppGoal, carrier.pos));
    const along = dot2(rel, corridor);
    if (along > 0 && along < 0.34) {
      const lateral = dot2(rel, perp2(corridor));
      if (Math.abs(lateral) < 0.11) {
        const side = lateral >= 0 ? 1 : -1;
        goal = add2(goal, mul2(perp2(corridor), side * (0.13 - Math.abs(lateral))));
      }
    }
  }
  // 避开防守者身边（保持空位，给持球者清晰的传球线路）
  for (const o of opponents) {
    if (isKeeper(o)) continue;
    const d = dist2(goal, o.pos);
    if (d < 0.125 && d > 1e-4) {
      goal = add2(goal, mul2(norm2(sub2(goal, o.pos)), (0.125 - d) + 0.03));
    }
  }
  return clampToField(goal, 0.085);
}

/** 持球带球目标：朝球门推进 + 避开防守 + 战术边/中倾向。 */
function carryTarget(ctx: BrainContext): V2 {
  const { me, opponents, tactic } = ctx;
  const dir = attackDir(ctx.team);
  const gx = ctx.oppGoalX;
  const goal: V2 = { x: gx, z: clamp(me.pos.z * 0.3, -0.26, 0.26) };
  let steer = norm2(sub2(goal, me.pos));
  const sideN = perp2(steer);
  for (const o of opponents) {
    const rel = sub2(o.pos, me.pos);
    const along = dot2(rel, steer);
    const lateral = dot2(rel, sideN);
    if (isKeeper(o)) {
      if (along > 0 && along < 0.3 && Math.abs(lateral) < 0.12) steer = add2(steer, mul2(sideN, lateral > 0 ? -0.45 : 0.45));
      continue;
    }
    if (along < -0.05 || along > 0.5) continue;
    const danger = 0.08 + Math.max(0, 0.3 - Math.abs(along)) * 0.42;
    if (Math.abs(lateral) < danger) {
      const avoidSide = lateral > 0 ? -1 : 1;
      steer = add2(steer, mul2(sideN, avoidSide * (danger - Math.abs(lateral)) * 2.8));
    }
  }
  if (tactic.wideFocus > 0.3) {
    const sideSign = Math.abs(me.pos.z) > 0.02 ? Math.sign(me.pos.z) : me.slot.side === 'R' ? 1 : -1;
    steer = add2(steer, { x: dir * -0.04 * tactic.wideFocus, z: sideSign * 0.66 * tactic.wideFocus });
  }
  if (tactic.centralFocus > 0.3) {
    steer = add2(steer, { x: dir * 0.28 * tactic.centralFocus, z: -me.pos.z * 1.35 * tactic.centralFocus });
  }
  steer = norm2(steer);
  // 连续转向目标点：每次目标点随位置更新，盘带路线转弯是真实速度/加速度产生的
  const wanted = add2(me.pos, mul2(steer, 0.4));
  return clampToField(wanted, 0.1);
}

// ---------------------------------------------------------------------------
//  守门员大脑
// ---------------------------------------------------------------------------

function keeperBrain(ctx: BrainContext, out: BrainOutput): void {
  const { me, ball, tactic, opponents, mates } = ctx;
  const team = ctx.team;
  const dir = attackDir(team);
  const ownX = ctx.ownGoal.x;
  const lineX = fromAttackFrame(team, { x: tactic.keeperLine, z: 0 }).x;

  // 门将持球：出球组织，不盲目带出禁区
  if (ctx.carrierId === me.id) {
    const options = evaluatePassOptions(me, mates, opponents, tactic, { keeperMode: true, force: me.intent?.type === 'pass' });
    const best = options[0];
    if (best && (me.intent?.type === 'pass' || best.score > 0.05 || ball.sinceTouch > 0.75)) {
      out.mode = 'pass';
      out.reason = `门将持球 → 出球给${best.reason}`;
      out.request = 'pass';
      out.target = null;
      out.urgency = 0.3;
      return;
    }
    // 暂无安全线路：小幅带球拉开角度
    out.mode = 'carry';
    out.reason = '门将持球 → 小幅调整角度寻找出球线路';
    out.target = clampToField(add2(me.pos, { x: dir * 0.16, z: clamp(-me.pos.z * 0.5, -0.12, 0.12) }), 0.06);
    out.brainMove = true;
    out.urgency = 0.2;
    return;
  }

  const speed = Math.hypot(ball.vel.x, ball.vel.z);
  const towardOwn = ball.vel.x * dir < -0.22;
  const ballRelX = toAttackFrame(team, { x: ball.pos.x, z: ball.pos.z }).x;
  const hasCurve = Math.abs(ball.spin) > 0.35 || ball.lastTouchKind === 'skill';
  let targetX = lineX;
  let targetZ = clamp(ball.pos.z * 0.6, -GOAL.halfWidth * 0.8, GOAL.halfWidth * 0.8);
  let reason = '观察来球 · 随球横移封堵角度';
  let mode: BrainMode = 'keeper';
  let urgency = 0.4;

  // 来球威胁：朝本方球门运动且速度够快
  if (towardOwn && speed > 0.85 && ball.sinceTouch < 4 && ballRelX < 0.52) {
    const pred = predictBallAtX(ball, ownX);
    if (Number.isFinite(pred.t) && pred.t < 1.6 && pred.t > -0.02) {
      // 反应延迟：射门刚出脚的一小段时间内，门将仍按来球当前轨迹微调，不会瞬间“预知”落点
      if (ctx.clockMs < me.reactUntilMs) {
        out.mode = 'keeper';
        out.reason = '观察来球 · 准备扑救';
        out.target = clampToField({ x: lineX, z: clamp(ball.pos.z * 0.6, -GOAL.halfWidth * 0.8, GOAL.halfWidth * 0.8) }, 0.05);
        out.urgency = 0.45;
        out.brainMove = true;
        return;
      }
      // 读球误差在出脚瞬间由 Match 固化并传入 keeperReadNoise；针对弧线球有时会被带偏
      const noise = ctx.keeperReadNoise ?? 0;
      targetZ = clamp(pred.z + noise, -(GOAL.halfWidth + 0.05), GOAL.halfWidth + 0.05);
      // 站位略超前门线迎球，时间越充裕越向前一步
      let tx = Math.min(0.3, 0.032 + pred.t * 0.075);
      if (hasCurve && Math.abs(noise) > 0.035) {
        // 被假弧线带偏方向：向错误的一侧提前移动，给真实弧线留出反角
        tx += 0.09;
      }
      targetX = ownX + dir * tx;
      reason = hasCurve ? '弧线球！按预判横移扑救' : '判断射门方向 · 横移封堵落点';
      urgency = 1;
    }
  }
  // 禁区内无人保护的皮球：门将出击没收
  if (!(towardOwn && speed > 0.85) && ballRelX < 0.185 && ball.sinceTouch > 0.22 && ball.pos.y < 0.1) {
    const bp = ctx.ballPred;
    const oppNearest = nearestOppDistTo(bp, opponents);
    const myNearest = nearestOppDistTo(bp, mates);
    if (oppNearest > 0.25 || myNearest > 0.3) {
      out.mode = 'chase';
      out.reason = '球在本方危险区域且无人保护 · 门将果断出击';
      out.target = clampToField(bp, 0.06);
      out.urgency = 0.9;
      out.brainMove = true;
      return;
    }
  }
  // 远端无威胁时缓步回位
  const intent = me.intent;
  if (intent) {
    if (intent.type === 'advance' || intent.type === 'left' || intent.type === 'right') urgency = Math.max(urgency, 0.5);
    if (intent.type === 'keeper') {
      targetX = fromAttackFrame(team, { x: Math.max(0.02, tactic.keeperLine * 0.7), z: 0 }).x;
      reason = '领会「守门」：稳守门线，专注封堵射门角度';
    }
    if (intent.type === 'recover') reason = '领会「回防」：门将回收门线保护近角';
    if (intent.type === 'intercept') {
      const carrier = opponents.find((o) => o.id === ctx.carrierId);
      if (carrier) targetZ = clamp(targetZ + (carrier.pos.z * 0.5 - targetZ) * 0.5, -0.22, 0.22);
      reason = '领会「拦截」：预判对方推进线路、调整封堵站位';
    }
  }
  out.mode = mode;
  out.reason = reason;
  out.target = clampToField({ x: targetX, z: targetZ }, 0.05);
  out.urgency = urgency;
  out.brainMove = true;
}

function nearestOppDistTo(p: V2, list: PlayerState[]): number {
  let best = Infinity;
  for (const o of list) {
    const d = dist2(p, o.pos);
    if (d < best) best = d;
  }
  return best;
}

// ---------------------------------------------------------------------------
//  防守：选择上抢者 / 二点球排名
// ---------------------------------------------------------------------------

function choosePressers(ctx: BrainContext, ballPos: V2): { first: PlayerState | null; second: PlayerState | null } {
  const relX = toAttackFrame(ctx.team, ballPos).x;
  const scored: { p: PlayerState; score: number }[] = [];
  for (const p of ctx.mates) {
    if (isKeeper(p) || p.actionLockMs > 0 || p.foulLockMs > 0) continue;
    const d = dist2(p.pos, ballPos);
    const dutyBalance = p.slot.duty === 'striker' ? (relX > 0.52 ? -0.1 : 0.22) : p.slot.duty === 'defend' ? (relX < 0.5 ? -0.1 : 0.25) : 0;
    const drive = (1.2 - p.card.personality.traits.pressDrive) * 0.11;
    scored.push({ p, score: d - dutyBalance + drive });
  }
  scored.sort((a, b) => a.score - b.score);
  const first = scored[0]?.p ?? null;
  let second: PlayerState | null = null;
  if (first && scored.length > 1) {
    const rest = scored.slice(1).map((s) => ({
      p: s.p,
      score: dist2(s.p.pos, ballPos) + (s.p.slot.duty === 'striker' ? 0.06 : s.p.slot.duty === 'defend' ? 0.03 : 0),
    }));
    rest.sort((a, b) => a.score - b.score);
    const cand = rest[0]?.p ?? null;
    if (cand && (dist2(cand.pos, ballPos) < 0.52 || (ctx.tactic.pressIntensity > 1.1 && dist2(cand.pos, ballPos) < 0.85))) {
      second = cand;
    }
  }
  return { first, second };
}

function claimRank(ctx: BrainContext, me: PlayerState): number {
  const list = ctx.mates.filter((p) => !isKeeper(p) && p.actionLockMs <= 0 && p.foulLockMs <= 0);
  const relX = toAttackFrame(ctx.team, ctx.ballPred).x;
  const scored = list.map((p) => {
    let d = dist2(p.pos, ctx.ballPred);
    if (p.slot.duty === 'striker' && relX > 0.55) d -= 0.12;
    if (p.slot.duty === 'striker' && relX < 0.4) d += 0.2;
    if ((p.slot.duty === 'defend' || p.slot.duty === 'anchor') && relX < 0.5) d -= 0.1;
    if ((p.slot.duty === 'defend' || p.slot.duty === 'anchor') && relX > 0.62) d += 0.2;
    // 反应快的人略优先；持球者不参与抢二点
    d -= (p.card.base.reflexes - 50) * 0.0006;
    if (ctx.carrierId === p.id) d += 9;
    return { id: p.id, d };
  });
  scored.sort((a, b) => a.d - b.d);
  if (scored.length === 0) return 99;
  const idx = scored.findIndex((s) => s.id === me.id);
  if (idx === 1 && scored[1].d - scored[0].d > 0.16) return 5;
  return idx;
}

// ---------------------------------------------------------------------------
//  领队意图融合
// ---------------------------------------------------------------------------

function finalizeOutfieldIntent(ctx: BrainContext, out: BrainOutput): BrainOutput {
  const { me } = ctx;
  const dir = attackDir(me.team);
  const intent = me.intent;
  if (!intent) return out;
  const base = out.target ? clone2(out.target) : clone2(me.pos);
  let target = base;
  switch (intent.type) {
    case 'advance': {
      const extra = 0.2 + 0.06 * me.card.personality.traits.pressDrive;
      target = add2(base, { x: dir * extra, z: 0 });
      out.reason = `领会「前进」：前插支援 — ${out.reason}`;
      out.mode = out.mode === 'cover' ? 'support' : out.mode;
      break;
    }
    case 'retreat': {
      target = add2(base, { x: -dir * 0.24, z: 0 });
      out.reason = `领会「后退」：回收保护 — ${out.reason}`;
      break;
    }
    case 'left': {
      target = add2(base, { x: 0, z: -dir * 0.34 });
      out.reason = `领会「左移」：向左侧移动接应 — ${out.reason}`;
      break;
    }
    case 'right': {
      target = add2(base, { x: 0, z: dir * 0.34 });
      out.reason = `领会「右移」：向右侧移动接应 — ${out.reason}`;
      break;
    }
    case 'sprint': {
      out.urgency = 1;
      out.reason = `领会「加速」：全速冲刺 — ${out.reason}`;
      break;
    }
    case 'slow': {
      target = lerp2(me.pos, base, 0.35);
      out.urgency = 0.1;
      out.reason = `领会「减速」：放缓节奏、观察局势 — ${out.reason}`;
      break;
    }
    case 'tackle': {
      const carrier = ctx.opponents.find((o) => o.id === ctx.carrierId);
      if (carrier) {
        target = lerp2(me.pos, add2(carrier.pos, mul2(carrier.vel, 0.05)), 0.7);
        out.mode = 'tackle';
      } else if (ctx.possession === 'mine' || ctx.possession === 'team') {
        target = add2(base, { x: dir * 0.12, z: 0 });
        out.reason = `领会「抢断」：球在我方脚下 → 转为主动护球推进 — ${out.reason}`;
        return finish(ctx, out, target);
      } else {
        target = ctx.ballPred;
        out.mode = 'chase';
      }
      out.reason = `领会「抢断」：主动贴近持球者尝试夺回球权 — ${out.reason}`;
      out.urgency = 1;
      break;
    }
    case 'intercept': {
      const carrier = ctx.opponents.find((o) => o.id === ctx.carrierId);
      out.mode = 'intercept';
      if (carrier) {
        const toward = norm2(sub2(ctx.ownGoal, carrier.pos));
        target = add2(carrier.pos, mul2(toward, 0.27));
        target = add2(target, { x: carrier.vel.x * 0.15, z: carrier.vel.z * 0.15 });
        out.reason = `领会「拦截」：预判持球者推进线路，提前卡位断球 — ${out.reason}`;
      } else {
        target = ctx.ballPred;
        out.reason = `领会「拦截」：预判足球运动线路，提前占位 — ${out.reason}`;
      }
      out.urgency = 0.95;
      break;
    }
    case 'recover': {
      target = fromAttackFrame(me.team, stationFor(ctx, 'defend'));
      out.mode = 'cover';
      out.reason = '领会「回防」：立刻回追并落位防守 — 优先保护本方防区';
      out.urgency = 0.95;
      break;
    }
    case 'keeper': {
      target = { x: ctx.ownGoal.x + dir * 0.07, z: 0 };
      out.mode = 'cover';
      out.reason = '领会「守门」：回退补位保护门线';
      out.urgency = 0.95;
      break;
    }
    case 'pass': {
      // 无球时领会为「主动跑位接应，准备接球」
      out.urgency = Math.max(out.urgency, 0.75);
      out.reason = `领会「传球」：球不在脚下 → 主动跑位接应，等待队友出球 — ${out.reason}`;
      if (ctx.possession === 'team') {
        const carrier = ctx.mates.find((m) => m.id === ctx.carrierId);
        if (carrier) {
          // 靠近持球者到可接应距离
          target = lerp2(base, add2(carrier.pos, { x: dir * 0.22, z: (me.pos.z >= carrier.pos.z ? 1 : -1) * 0.16 }), 0.5);
        }
      }
      break;
    }
    case 'shoot': {
      // 无球时领会为「前插禁区抢点」
      out.urgency = Math.max(out.urgency, 0.85);
      target = lerp2(base, { x: ctx.oppGoalX - dir * 0.24, z: base.z * 0.5 }, 0.55);
      out.reason = `领会「射门」：球不在脚下 → 前插禁区寻找抢点机会 — ${out.reason}`;
      break;
    }
    default:
      return out;
  }
  return finish(ctx, out, target);
}

function finish(_ctx: BrainContext, out: BrainOutput, target: V2): BrainOutput {
  out.target = clampToField(target);
  out.brainMove = true;
  return out;
}

// ---------------------------------------------------------------------------
//  主入口
// ---------------------------------------------------------------------------

export function think(ctx: BrainContext): BrainOutput {
  const { me, mates, opponents, ball, tactic } = ctx;
  const dir = attackDir(ctx.team);
  const out: BrainOutput = { mode: me.brainMode, reason: '', target: null, urgency: 0.4, request: null };

  // 动作锁定：绝招前摇、被抢断/被犯规后的硬直、摊倒恢复
  if (me.actionLockMs > 0 || me.foulLockMs > 0 || me.pendingSkillRemainingMs > 0) {
    out.mode = me.brainMode;
    out.reason = me.pendingSkillRemainingMs > 0 ? '绝招蓄力中，锁定身位' : me.foulLockMs > 0 ? '受冲撞硬直，恢复重心' : '完成技术动作';
    out.target = null;
    out.urgency = 0;
    return out;
  }
  if (me.debugHold) {
    out.mode = me.brainMode;
    out.reason = '等待领队指令';
    out.target = null;
    out.urgency = 0;
    return out;
  }
  if (isGoalieBrain(me)) {
    keeperBrain(ctx, out);
    if (out.target && me.intent && (me.intent.type === 'left' || me.intent.type === 'right' || me.intent.type === 'advance')) {
      // 门将也理解基础位移指令（小幅度）
      if (me.intent.type === 'left') out.target = { x: out.target.x, z: out.target.z - dir * 0.12 };
      if (me.intent.type === 'right') out.target = { x: out.target.x, z: out.target.z + dir * 0.12 };
      if (me.intent.type === 'advance') out.target = { x: out.target.x + dir * 0.12, z: out.target.z };
      out.target = clampToField(out.target, 0.05);
    }
    return out;
  }

  // ---- 我持球 ----
  if (ctx.possession === 'mine') {
    const skill: SkillDef | null = me.card.signatureSkillId ? SKILL_BY_ID[me.card.signatureSkillId] ?? null : null;
    const skillReady = skill != null && me.energy >= skill.energyCost && me.skillCooldownMs <= 0 && canCastSkill(me, skill);
    const options = evaluatePassOptions(me, mates, opponents, tactic, { force: me.intent?.type === 'pass' });
    const bestPass = options[0];
    const shootVal = evaluateShotDesire(ctx);
    const touchAge = ball.sinceTouch;

    // 1) 领队明确指令优先被 AI 理解执行
    if (me.intent?.type === 'pass') {
      if (bestPass) {
        out.mode = 'pass';
        out.reason = `领队要求传球 → 找到${bestPass.reason}`;
        out.request = 'pass';
      } else {
        out.mode = 'carry';
        out.reason = '领队要求传球，但暂无出球点 → 先护球调整脚步';
        out.target = carryTarget(ctx);
        out.brainMove = true;
        out.urgency = 0.3;
      }
      return out;
    }
    if (me.intent?.type === 'shoot') {
      out.mode = 'shoot';
      out.reason = '领队要求射门 → 摆腿起脚攻门';
      out.request = 'shoot';
      return out;
    }

    // 2) 绝招：满足能量/冷却/射程后按机会与个性决定是否释放（高光时刻）
    if (skillReady && skill) {
      const distGoal = Math.abs(ctx.oppGoalX - me.pos.x);
      const urge = (0.95 + 0.55 * Math.max(0, shootVal) - 0.22 * clamp(distGoal - 1.15, 0, 0.7)) * me.card.personality.traits.shotAppetite * (0.7 + 0.55 * tactic.shotBias);
      const chance = 0.08 * clamp(urge - 0.5, 0.35, 2.2);
      const opponentCarrier = ctx.carrierId !== me.id;
      const wantsShot = shootVal > 1.02 - 0.2 * me.card.personality.traits.riskTolerance;
      if (!opponentCarrier && ((wantsShot && ctx.rng() < 0.72) || ctx.rng() < chance) && ball.sinceTouch > 0.045) {
        out.mode = 'shoot';
        out.reason = `机会出现 → 准备释放绝招「${skill.name}」`;
        out.request = 'skill';
        return out;
      }
    }

    // 3) 普通射门：效用高于门槛且不比最佳传球明显差
    const shotThreshold = 1.02 - 0.2 * me.card.personality.traits.riskTolerance;
    const passScore = bestPass ? bestPass.score : -9;
    if (shootVal > shotThreshold && (passScore < shootVal * 1.22 - 0.22 || touchAge > 0.55)) {
      out.mode = 'shoot';
      out.reason = '看见射门机会 → 起脚攻门';
      out.request = 'shoot';
      return out;
    }
    // 4) 传球
    if (bestPass && bestPass.score > (touchAge < 0.22 ? 0.72 : 0.46) && bestPass.risk < 0.86) {
      out.mode = 'pass';
      out.reason = `${bestPass.reason} 处于空当 → 传球优先`;
      out.request = 'pass';
      return out;
    }
    // 5) 盘带推进
    out.mode = 'carry';
    out.reason = tactic.wideFocus > 0.3
      ? '边路突破 · 带球沿边线推进'
      : tactic.centralFocus > 0.3
        ? '中路渗透 · 带球内切寻找配合'
        : tactic.quickPass > 1.3
          ? '控球观察 · 等待下一脚快速传递'
          : '盘带推进，寻找射门或传球机会';
    out.target = carryTarget(ctx);
    out.brainMove = true;
    out.urgency = clamp(0.52 + 0.24 * me.card.personality.traits.dribbleFlair * tactic.dribbleBias, 0.35, 0.95);
    return out;
  }

  // ---- 队友持球：无球跑位支援 ----
  if (ctx.possession === 'team') {
    // 队友传球找我：主动迎球到预测落点（接球跑位），不是站着等球
    if (ctx.passTargetId === me.id && ball.lastTouchKind === 'pass') {
      const sp = Math.hypot(ball.vel.x, ball.vel.z);
      const dToBall = dist2(me.pos, ctx.ballPred);
      const horizon = clamp(dToBall / Math.max(0.55, sp + 0.4), 0.04, 0.32);
      const meet = add2({ x: ball.pos.x, z: ball.pos.z }, mul2({ x: ball.vel.x, z: ball.vel.z }, horizon * 0.82));
      out.mode = 'support';
      out.reason = '队友传球找我 → 主动调整脚步迎向球的落点';
      out.target = clampToField(meet, 0.055);
      out.urgency = 0.86;
      out.brainMove = true;
      return out;
    }
    out.mode = 'support';
    out.brainMove = true;
    out.target = supportSpot(ctx);
    out.urgency = 0.46;
    out.reason = me.slot.duty === 'striker'
      ? '前插接应 · 抢占射门空间'
      : me.slot.duty === 'support'
        ? '穿插接应 · 提供出球线路'
        : '拉开宽度与纵深 · 保护身后';
    if (ctx.tactic.counter > 0.4 && ctx.sinceTurnoverMs < 4800 && me.slot.duty !== 'defend') {
      out.reason = '反击良机！加速前插';
      out.urgency = 0.92;
    }
    if (me.card.personality.archetype === 'goalMachine' && me.slot.duty === 'striker') out.urgency = Math.max(out.urgency, 0.68);
    return finalizeOutfieldIntent(ctx, out);
  }

  // ---- 对手持球：防守 ----
  if (ctx.possession === 'opponent') {
    const carrier = opponents.find((o) => o.id === ctx.carrierId) ?? null;
    const ballPos: V2 = carrier ? { x: carrier.pos.x, z: carrier.pos.z } : ctx.ballPred;
    const ballRel = toAttackFrame(ctx.team, ballPos);
    const st = stationFor(ctx, 'defend');
    const baseStation = fromAttackFrame(ctx.team, st);
    const carrierIsKeeper = carrier ? isKeeper(carrier) : false;
    const { first, second } = choosePressers(ctx, ballPos);
    const shouldPress = !carrierIsKeeper && carrier != null && (
      ballRel.x >= ctx.tactic.pressHeight
      || (ctx.tactic.pressIntensity > 1.0 && ballRel.x >= ctx.tactic.pressHeight - 0.08)
    );
    if (shouldPress && (me.id === first?.id || me.id === second?.id)) {
      const lead = clamp(0.07 + 0.05 * ctx.tactic.pressIntensity, 0.06, 0.14);
      let pressPoint = add2(ballPos, mul2(carrier!.vel, lead));
      const goalSide = norm2(sub2(ctx.ownGoal, pressPoint));
      if (me.id === first?.id) {
        pressPoint = add2(pressPoint, mul2(goalSide, 0.05));
        out.reason = '第一防守人 · 逼近持球者并寻机抢断';
      } else {
        // 第二防守人封住持球者向中路/向前的转身线路
        pressPoint = add2(pressPoint, mul2(goalSide, 0.14));
        out.reason = '协同夹击 · 封堵回传与转身线路';
      }
      out.mode = 'tackle';
      out.target = clampToField(pressPoint);
      out.urgency = ctx.tactic.pressIntensity > 0.85 ? 0.95 : 0.72;
      out.brainMove = true;
      return finalizeOutfieldIntent(ctx, out);
    }

    // 不直接上抢者：保持防守阵型/盯人/保护二点
    let target = baseStation;
    let mark: PlayerState | null = null;
    if (me.slot.duty !== 'striker') {
      const ownNet = ctx.ownGoal;
      const candidates = opponents.filter((o) => !isKeeper(o) && o.id !== ctx.carrierId);
      let bestSc = -Infinity;
      for (const c of candidates) {
        const threat = 1 - clamp(dist2(c.pos, ownNet) / 2.4, 0, 1);
        const sideFit = 1 - clamp(Math.abs(c.pos.z - me.pos.z) / 0.9, 0, 1) * 0.6;
        const sc = threat * sideFit + (me.slot.duty === 'defend' && c.slot.duty === 'striker' ? 0.18 : 0) + (me.card.personality.archetype === 'wall' && c.slot.duty === 'striker' ? 0.08 : 0);
        if (sc > bestSc) {
          bestSc = sc;
          mark = c;
        }
      }
    }
    const inOwnHalf = ballRel.x < 0.56;
    if (mark && inOwnHalf && me.card.personality.archetype === 'wall') {
      const goalSide = norm2(sub2({ x: ctx.ownGoal.x, z: 0 }, mark.pos));
      const markPos = add2(mark.pos, mul2(goalSide, 0.085));
      target = lerp2(baseStation, clampToField(markPos), 0.62);
      out.mode = 'cover';
      out.reason = `盯防${mark.card.name} · 卡在对手与球门之间`;
    } else {
      // 非盯人者向球侧收缩保护
      const bias = mul2(norm2(sub2(ballPos, baseStation)), 0.04 * clamp(1.25 - ctx.tactic.defendWidth * 0.55, 0.4, 1.2));
      target = add2(baseStation, bias);
      out.mode = 'cover';
      out.reason = carrierIsKeeper
        ? '对门将持球保持阵型 · 封锁出球线路等待压迫时机'
        : shouldPress && me.id !== first?.id && me.id !== second?.id
          ? '收缩保护 · 准备接应上抢队友的二点球'
          : ctx.tactic.pressHeight < 0.12
            ? '高位防线保持紧凑 · 等待围抢时机'
            : '回收站位 · 保护中路与身后区域';
    }
    out.target = clampToField(target);
    out.urgency = clamp(0.45 + 0.35 * ctx.tactic.pressIntensity, 0.35, 0.9);
    out.brainMove = true;
    return finalizeOutfieldIntent(ctx, out);
  }

  // ---- 无主球：争抢落点 / 占据位置 ----
  {
    const rank = claimRank(ctx, me);
    if (rank === 0 || rank === 1) {
      out.mode = 'chase';
      out.reason = rank === 0 ? '判断落点 · 全速争抢球权' : '协同逼抢 · 夹击二点球';
      out.target = clampToField(ctx.ballPred, 0.055);
      out.urgency = 0.98;
      out.brainMove = true;
      return finalizeOutfieldIntent(ctx, out);
    }
    const rel = toAttackFrame(ctx.team, ctx.ballPred);
    let phaseLocal: Phase = rel.x > 0.55 ? 'attack' : rel.x < 0.44 ? 'defend' : 'loose';
    if (ctx.tactic.pressIntensity > 0.9 && rel.x > 0.34) phaseLocal = 'attack';
    const st = stationFor(ctx, phaseLocal);
    out.mode = phaseLocal === 'defend' ? 'cover' : 'support';
    out.target = clampToField(fromAttackFrame(ctx.team, st));
    out.reason = phaseLocal === 'defend'
      ? '球权未定 · 回到防守位置保护'
      : phaseLocal === 'attack'
        ? '前压等待二次进攻机会'
        : '观察落点 · 调整接应角度';
    out.urgency = 0.58;
    out.brainMove = true;
    return finalizeOutfieldIntent(ctx, out);
  }
}

/** 把大脑输出写回 PlayerState（不修改位置/速度/比分）。 */
export function applyBrainOutput(me: PlayerState, out: BrainOutput): void {
  me.brainMode = out.mode;
  me.brainReason = out.reason;
  me.moveTarget = out.target;
  me.urgency = out.urgency;
}

/** 对手教练 GGOAI 使用：判断该队王牌是否值得现在请求绝招（简化版：直接由持球大脑的绝招通路触发）。 */
export function skillReadAccuracy(keeper: PlayerState, skill: SkillDef): number {
  // 门将预判准确度：反应/选位越好、绝招越容易被提前识破（keeperRead 越低越难读）
  const base = 0.36 + 0.44 * baseNorm(keeper, 'reflexes') + 0.2 * attrNorm(keeper, 'positioning');
  return clamp01(base * (0.58 + 0.82 * skill.keeperRead));
}

export { GOAL, PLAYER_LIMITS };
