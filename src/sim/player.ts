import { ARENA, PLAYER_LIMITS } from '../config/arena';
import type { BaseAttr, FormationSlot, PlayerCardData, Position, SkillDef, TechAttr } from '../config/types';
import { clamp, fromAttackFrame, toAttackFrame } from './math';
import type { V2, V3 } from './math';

export type BrainMode = 'kickoff' | 'chase' | 'support' | 'carry' | 'pass' | 'shoot' | 'tackle' | 'intercept' | 'cover' | 'keeper';

export interface PlayerCommandIntent {
  type: 'advance' | 'retreat' | 'left' | 'right' | 'sprint' | 'slow' | 'pass' | 'shoot' | 'tackle' | 'intercept' | 'recover' | 'keeper' | 'formation' | 'skill';
  /** 剩余有效时间（毫秒）；0 表示瞬时动作/取消 */
  remainingMs: number;
  issuedAtMs: number;
  /** 执行目标（例如守门指令指定站位点、阵型变更目标槽位） */
  target?: { x: number; z: number };
  /** 对应阵型槽位键或绝招 id */
  refId?: string;
}

export interface PlayerState {
  id: string;
  card: PlayerCardData;
  team: number;
  /** 在队伍中的实时槽位索引 */
  slotIndex: number;
  slot: FormationSlot;
  pos: V2;
  vel: V2;
  heading: number;
  /** 能力换算出的运行参数（由战卡派生） */
  maxSpeed: number;
  accel: number;
  turnRate: number;
  /** 体力 0–100 */
  stamina: number;
  /** 绝招能量 0–100（随时间恢复/触球/抢断积累） */
  energy: number;
  /** 绝招冷却剩余（毫秒） */
  skillCooldownMs: number;
  /** 行为锁/眩晕等剩余（毫秒） */
  actionLockMs: number;
  /** 抢断动作后的个人冷却（毫秒） */
  tackleCooldownMs: number;
  /** 刚接到球/抢断后的护球时间，期间不会被瞬间反抢（毫秒） */
  shieldMs: number;
  /** 绝招吟唱（动作前摇）状态：正在蓄力时锁住移动，到 0 时由 Match 发射；丢球会打断 */
  pendingSkillId: string | null;
  pendingSkillRemainingMs: number;
  /** 本帧大脑输出 */
  brainMode: BrainMode;
  /** 大脑解释：为什么当前这样做（给 HUD 展示） */
  brainReason: string;
  /** 由大脑输出的移动目标点；null 表示当前不需要移动（站住） */
  moveTarget: V2 | null;
  /** 大脑输出的移动紧迫度 0..1（影响是否冲刺） */
  urgency: number;
  /** 门将这一脚来球的预判偏差（世界 z），由出脚瞬间结算；非射门时保持 0 */
  keeperReadNoise: number;
  /** 门将反应延迟：在此比赛时间之前不会提前移向预测落点（毫秒，totalClockMs 基准） */
  reactUntilMs: number;
  /** 自动化验收夹具：为 true 时该球员暂不自主决策，等待测试通过真实 UI 下达指令后解除（正常对局始终为 undefined/false） */
  debugHold?: boolean;
  /** 领队意图与用户下发的瞬时指令（同一字段承载，带过期时间） */
  intent: PlayerCommandIntent | null;
  /** 最近的移动指令朝向反馈 */
  /** 本场统计 */
  stats: PlayerMatchStats;
  /** 是否在本帧中被救护/被裁判盯防（犯规后冷却） */
  foulLockMs: number;
}

export interface PlayerMatchStats {
  goals: number;
  shots: number;
  shotsOnTarget: number;
  passes: number;
  passesCompleted: number;
  tackles: number;
  tacklesWon: number;
  interceptions: number;
  saves: number;
  skillUses: number;
  touches: number;
  distance: number;
  /** 该球员触球时的控球时间（毫秒，本场累计大致） */
  possessionMs: number;
}

export interface PlayerDerived {
  maxSpeed: number;
  accel: number;
  turnRate: number;
}

/** 把 0–100 的配置属性映射为真实物理参数（见 docs/ARCHITECTURE.md「属性→行为」表）。 */
export function deriveFromCard(card: PlayerCardData): PlayerDerived {
  const base = card.base;
  const tech = card.technical;
  const speedT = base.speed / 100;
  const maxSpeed = PLAYER_LIMITS.baseSpeedMin + (PLAYER_LIMITS.baseSpeedMax - PLAYER_LIMITS.baseSpeedMin) * Math.pow(speedT, 1.35);
  const accel = PLAYER_LIMITS.baseAccel * (0.62 + 0.62 * (base.accel / 100)) * (0.92 + 0.16 * (tech.control / 100) + 0.12 * (tech.dribbling / 100));
  const turnRate = (3.1 + 3.4 * (base.agility / 100)) * (0.82 + 0.38 * (tech.dribbling / 100));
  return { maxSpeed, accel, turnRate };
}

export function emptyStats(): PlayerMatchStats {
  return {
    goals: 0, shots: 0, shotsOnTarget: 0, passes: 0, passesCompleted: 0, tackles: 0, tacklesWon: 0,
    interceptions: 0, saves: 0, skillUses: 0, touches: 0, distance: 0, possessionMs: 0,
  };
}

export interface CreatePlayerOpts {
  card: PlayerCardData;
  team: number;
  slotIndex: number;
  slot: FormationSlot;
  pos: V2;
  energy?: number;
}

export function createPlayer(o: CreatePlayerOpts): PlayerState {
  const derived = deriveFromCard(o.card);
  // 门将：横向移动速度刻意低于外场球员（球门仅 0.42m 宽，若门将能全速横移将封死所有角度）；
  // 反应速度由 reflexes 决定，扑救范围由 tryKeeperSaves 的 reach 决定。
  if (o.slot.duty === 'keeper') {
    derived.maxSpeed = 0.28 + 0.1 * (o.card.base.reflexes / 100);
    derived.accel = 2.6 + 1.2 * (o.card.base.reflexes / 100);
    derived.turnRate = 5.5;
  }
  return {
    id: o.card.id,
    card: o.card,
    team: o.team,
    slotIndex: o.slotIndex,
    slot: o.slot,
    pos: { x: o.pos.x, z: o.pos.z },
    vel: { x: 0, z: 0 },
    heading: o.team === 0 ? 0 : Math.PI,
    maxSpeed: derived.maxSpeed,
    accel: derived.accel,
    turnRate: derived.turnRate,
    stamina: 100,
    energy: o.energy ?? 25,
    skillCooldownMs: 0,
    actionLockMs: 0,
    tackleCooldownMs: 0,
    shieldMs: 0,
    pendingSkillId: null,
    pendingSkillRemainingMs: 0,
    brainMode: 'kickoff',
    brainReason: '等待开球',
    moveTarget: null,
    urgency: 0,
    keeperReadNoise: 0,
    reactUntilMs: 0,
    intent: null,
    stats: emptyStats(),
    foulLockMs: 0,
  };
}

export function isKeeper(p: PlayerState): boolean {
  return p.slot.duty === 'keeper';
}

/** 每队进攻方向：主队 +x，客队 -x。 */
export function attackDir(team: number): number {
  return team === 0 ? 1 : -1;
}

export { toAttackFrame, fromAttackFrame };
export function fromAttackFrameClamped(team: number, rel: V2, clampPos = true): V2 {
  const d = attackDir(team);
  const w = ARENA.halfWidth - ARENA.rimThickness;
  const l = ARENA.halfLength - ARENA.rimThickness;
  let z = rel.z * w * d;
  let x = d > 0 ? rel.x * 2 * l - l : l - rel.x * 2 * l;
  if (clampPos) {
    x = clamp(x, -PLAYER_LIMITS.maxBoundX, PLAYER_LIMITS.maxBoundX);
    z = clamp(z, -PLAYER_LIMITS.maxBoundZ, PLAYER_LIMITS.maxBoundZ);
  }
  return { x, z };
}

/** 球员朝向平滑 + 速度积分。领队指令不直接改位置，只提供意图；运动物理在这里统一发生。 */
export function integratePlayer(p: PlayerState, dt: number, sprinting: boolean, speedMult = 1): void {
  let speedCap = p.maxSpeed;
  speedCap *= speedMult;
  if (sprinting) speedCap *= PLAYER_LIMITS.sprintFactor;
  // 体力影响：低于 35 后逐渐掉速
  const staminaFactor = p.stamina < 35 ? 0.8 + 0.2 * (p.stamina / 35) : 1;
  speedCap *= staminaFactor;
  const accel = p.accel * staminaFactor;
  const targetVel = { x: 0, z: 0 };
  if (p.moveTarget && p.actionLockMs <= 0) {
    const dx = p.moveTarget.x - p.pos.x;
    const dz = p.moveTarget.z - p.pos.z;
    const d = Math.hypot(dx, dz);
    if (d > 0.004) {
      const desiredSpeed = Math.min(speedCap, Math.max(0.25, d * 2.6 + 0.12));
      targetVel.x = (dx / d) * desiredSpeed;
      targetVel.z = (dz / d) * desiredSpeed;
    }
  }
  // 速度向目标速度加速，受最大加速度限制
  const dvx = targetVel.x - p.vel.x;
  const dvz = targetVel.z - p.vel.z;
  const dv = Math.hypot(dvx, dvz);
  const maxDv = (accel * speedMult + (p.vel.x * targetVel.x + p.vel.z * targetVel.z < 0 ? accel * 0.9 : 0)) * dt;
  if (dv > maxDv && dv > 1e-9) {
    p.vel.x += (dvx / dv) * maxDv;
    p.vel.z += (dvz / dv) * maxDv;
  } else {
    p.vel.x = targetVel.x;
    p.vel.z = targetVel.z;
  }
  // 无移动目标时摩擦减速
  if (!p.moveTarget || p.actionLockMs > 0) {
    const damp = Math.exp(-8 * dt);
    p.vel.x *= damp;
    p.vel.z *= damp;
  }
  const before = p.pos;
  p.pos = { x: p.pos.x + p.vel.x * dt, z: p.pos.z + p.vel.z * dt };
  p.pos.x = clamp(p.pos.x, -PLAYER_LIMITS.maxBoundX, PLAYER_LIMITS.maxBoundX);
  p.pos.z = clamp(p.pos.z, -PLAYER_LIMITS.maxBoundZ, PLAYER_LIMITS.maxBoundZ);
  p.stats.distance += Math.hypot(p.pos.x - before.x, p.pos.z - before.z);
  const sp = Math.hypot(p.vel.x, p.vel.z);
  if (sp > 0.05) {
    const targetHeading = Math.atan2(p.vel.z, p.vel.x);
    p.heading = turnToward(p.heading, targetHeading, p.turnRate * dt);
  }
}

export function turnToward(current: number, target: number, maxDelta: number): number {
  let diff = target - current;
  while (diff > Math.PI) diff -= Math.PI * 2;
  while (diff < -Math.PI) diff += Math.PI * 2;
  if (Math.abs(diff) <= maxDelta) return target;
  return current + Math.sign(diff) * maxDelta;
}

/** 把球踢向方向（单位向量）与球速；用于传球/射门/解围。 */
export function kickVector(direction: V2, speed: number, liftY = 0): V3 {
  return { x: direction.x * speed, y: liftY, z: direction.z * speed };
}

export function attrNorm(p: PlayerState, key: TechAttr): number {
  return p.card.technical[key] / 100;
}
export function baseNorm(p: PlayerState, key: BaseAttr): number {
  return p.card.base[key] / 100;
}

export function skillForPlayer(p: PlayerState, skills: Record<string, SkillDef>): SkillDef | null {
  return p.card.signatureSkillId ? skills[p.card.signatureSkillId] ?? null : null;
}

export function positionGroup(p: PlayerState): Position {
  return p.slot.role;
}

export function staminaRegenRate(p: PlayerState): number {
  return 1.4 + 1.6 * (p.card.base.stamina / 100);
}

export function playerDisplayName(p: PlayerState): string {
  return `#${p.card.number} ${p.card.name}`;
}

export function resetPlayerForKickoff(p: PlayerState, pos: V2): void {
  p.pos = { x: pos.x, z: pos.z };
  p.vel = { x: 0, z: 0 };
  p.heading = p.team === 0 ? 0 : Math.PI;
  p.intent = null;
  p.moveTarget = null;
  p.brainMode = 'kickoff';
  p.brainReason = '等待开球';
  p.actionLockMs = 0;
  p.foulLockMs = 0;
}
