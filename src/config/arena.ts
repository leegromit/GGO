/**
 * 战台与物理规则参数（单位：米、秒）。
 * 明确给定：战台长 4.0m、宽 1.5m、高 0.7m。
 * 其余为工程假设，集中在此处便于调整；见 docs/REQUIREMENTS_BREAKDOWN.md §5。
 */
export const ARENA = {
  length: 4.0,
  width: 1.5,
  height: 0.7,
  halfLength: 2.0,
  halfWidth: 0.75,
  rimThickness: 0.03,
  rimHeight: 0.045,
  slotCountPerSide: 5,
} as const;

/** 正规足球场线标按「长度比例」缩小的草皮绘图区：3.6m × 1.2m。 */
export const PITCH = {
  halfL: 1.8,
  halfW: 0.6,
  lineWidth: 0.016,
  // 以下由真实球场比例换算（105m 长、68m 宽为基准，两轴分别缩放）
  centerCircleR: (9.15 / 105) * 3.6,
  penaltyAreaDepth: (16.5 / 105) * 3.6,
  penaltyAreaHalfW: (40.32 / 68) * 1.2 * 0.5,
  goalAreaDepth: (5.5 / 105) * 3.6,
  goalAreaHalfW: (18.32 / 68) * 1.2 * 0.5,
  penaltySpot: (11 / 105) * 3.6,
  cornerArcR: (1 / 105) * 3.6,
} as const;

/** 物理围挡（战台外沿内侧）；与绘制线标不同，四周围挡真实回弹足球。 */
export const CONTAINMENT = {
  halfL: ARENA.halfLength - ARENA.rimThickness, // 1.97
  halfW: ARENA.halfWidth - ARENA.rimThickness, // 0.72
  restitution: 0.56,
  tangentDamping: 0.82,
} as const;

export const GOAL = {
  halfWidth: 0.21,
  height: 0.16,
  depth: 0.16,
  postRadius: 0.012,
  crossbarRadius: 0.010,
} as const;

export const BALL = {
  radius: 0.025,
  // 速度相关滚动阻力：dv/dt = -rollFriction - dragK * |v| * v
  rollFriction: 0.58,
  dragK: 0.19,
  gravity: 9.81,
  bounceRestitution: 0.46,
  spinDecay: 0.9, // 弧线加速度衰减系数
} as const;

export const PLAYER_LIMITS = {
  maxBoundX: CONTAINMENT.halfL - 0.035,
  maxBoundZ: CONTAINMENT.halfW - 0.035,
  baseSpeedMin: 0.62,
  baseSpeedMax: 0.96,
  sprintFactor: 1.18,
  slowFactor: 0.78,
  baseAccel: 2.4,
} as const;
