export type BaseAttr = 'speed' | 'accel' | 'agility' | 'stamina' | 'strength' | 'reflexes';
export type TechAttr =
  | 'control'
  | 'passing'
  | 'shooting'
  | 'dribbling'
  | 'tackling'
  | 'interception'
  | 'positioning';

export const BASE_ATTR_LABELS: Record<BaseAttr, string> = {
  speed: '速度',
  accel: '加速',
  agility: '敏捷',
  stamina: '耐力',
  strength: '力量',
  reflexes: '反应',
};
export const TECH_ATTR_LABELS: Record<TechAttr, string> = {
  control: '控球',
  passing: '传球',
  shooting: '射门',
  dribbling: '盘带',
  tackling: '抢断',
  interception: '拦截',
  positioning: '选位',
};

export type Position = 'GK' | 'DEF' | 'MID' | 'FWD';
export const POSITION_LABELS: Record<Position, string> = {
  GK: '守门员',
  DEF: '后卫',
  MID: '中场',
  FWD: '前锋',
};

export type Archetype = 'goalMachine' | 'creator' | 'wall' | 'keeper';
export const ARCHETYPE_LABELS: Record<Archetype, string> = {
  goalMachine: '进攻型',
  creator: '组织型',
  wall: '防守型',
  keeper: '守门员',
};

export interface PlayerTraits {
  /** 射门欲望倍率 */
  shotAppetite: number;
  /** 传球/组织倾向倍率 */
  passFocus: number;
  /** 盘带冒险倾向倍率 */
  dribbleFlair: number;
  /** 上抢积极性倍率 */
  pressDrive: number;
  /** 风险容忍度倍率 */
  riskTolerance: number;
}

export interface PlayerCardData {
  id: string;
  teamId: string;
  number: number;
  name: string;
  /** 战卡头像：程序化生成的纹章字形（原创，不依赖外部美术资产） */
  avatar: { monogram: string; hue: number };
  position: Position;
  personality: {
    archetype: Archetype;
    title: string;
    description: string;
    traits: PlayerTraits;
  };
  /** 基础能力 */
  base: Record<BaseAttr, number>;
  /** 技术能力 */
  technical: Record<TechAttr, number>;
  /** 成长速度（预留；本期不执行跨场养成） */
  growthRate: number;
  /** 特殊绝招引用 */
  signatureSkillId: string | null;
  /** 成长记录（预留） */
  growthLog: GrowthRecord[];
  /** 最近一场比赛数据（赛后回写） */
  lastMatch?: Record<string, number> | null;
}

export interface GrowthRecord {
  matchId: string;
  timestamp: string;
  note: string;
}

export interface TeamData {
  id: string;
  name: string;
  epithet: string;
  motto: string;
  colors: {
    primary: string;
    secondary: string;
    glow: string;
    chassis: string;
    dark: string;
  };
  defaultFormationId: string;
  defaultTacticId: string;
  players: PlayerCardData[];
}

export type SlotKey = 'GK' | 'DEF_L' | 'DEF_R' | 'DEF_C' | 'MID_C' | 'MID_L' | 'MID_R' | 'FWD_C' | 'FWD_L' | 'FWD_R';

export interface FormationSlot {
  key: SlotKey;
  label: string;
  role: Position;
  /** 归一化进攻坐标：x=0 本方门线 → x=1 对方门线；z∈[-1,1]，z<0 为自己视角左路 */
  x: number;
  z: number;
  duty: 'keeper' | 'defend' | 'anchor' | 'support' | 'striker';
  side: 'L' | 'R' | 'C';
}

export interface FormationDef {
  id: string;
  name: string;
  shape: string;
  style: 'balanced' | 'defensive' | 'attacking';
  description: string;
  slots: FormationSlot[];
}

export type TacticId =
  | 'standard'
  | 'all_attack'
  | 'counter'
  | 'high_press'
  | 'quick_pass'
  | 'wing_break'
  | 'central_break'
  | 'packed_defense'
  | 'all_out';

export interface TacticalParams {
  /** 外场站位整体前压(+) / 回收(-)，归一化 x 偏移 */
  lineShift: number;
  /** 我方持球时横向展开倍率 */
  attackWidth: number;
  /** 防守时横向紧凑倍率（越小越向中路收缩） */
  defendWidth: number;
  /** 压迫起始高度：对方持球时，球在本方进攻坐标 x 大于该阈值才主动高位施压 */
  pressHeight: number;
  /** 压迫人数/速度强度 */
  pressIntensity: number;
  /** 抢断投入与犯规风险倍率 */
  tackleAggression: number;
  /** 持球者传球倾向倍率 */
  passBias: number;
  /** 向前传球权重倍率 */
  passForward: number;
  /** 冒险传球容忍度倍率 */
  passRisk: number;
  /** 快速出球倍率（越大越快把球传出去、传球球速越快） */
  quickPass: number;
  /** 起脚射门倾向与射程倍率 */
  shotBias: number;
  /** 持球推进盘带倾向倍率 */
  dribbleBias: number;
  /** 门将站位高度（归一化 x，从本方门线起） */
  keeperLine: number;
  /** 反击倾向 0..1：夺回球权后的纵向速度与直塞倾向 */
  counter: number;
  /** 边路倾向：>0 更偏向边路与套边 */
  wideFocus: number;
  /** 中路倾向：>0 更偏向中路短传渗透与内切 */
  centralFocus: number;
}

export interface TacticDef {
  id: TacticId;
  name: string;
  summary: string;
  /** 效果持续时间；到期自动回到均衡 */
  durationMs: number;
  params: TacticalParams;
}

export interface SkillFx {
  colorA: string;
  colorB: string;
  trail: boolean;
  sfx: string;
}

export interface SkillDef {
  id: string;
  name: string;
  type: 'specialShot';
  description: string;
  /** 能量与冷却 */
  energyCost: number;
  cooldownMs: number;
  /** 触发/释放条件：持球且进攻坐标 x >= minAttackX、距对方球门 <= maxRange */
  minAttackX: number;
  maxRange: number;
  /** 弹道：初速、抬升、横向弧线加速度（m/s²）与衰减系数 */
  speed: number;
  lift: number;
  curveAccel: number;
  curveDecay: number;
  /** 射向球门远角（相对门将位置） */
  targetMargin: number;
  /** 动作与特效 */
  castMs: number;
  fx: SkillFx;
  /** 守门员对弧线球的早期预判能力（0..1）：越低越难提前识破 */
  keeperRead: number;
  /** 对普通拦截的穿透（触球后仍然保留的速度比例） */
  power: number;
}

export type CommandType =
  | 'advance'
  | 'retreat'
  | 'left'
  | 'right'
  | 'sprint'
  | 'slow'
  | 'pass'
  | 'shoot'
  | 'tackle'
  | 'intercept'
  | 'recover'
  | 'keeper';

export type GameMode = 'exhibition' | 'practice';

export interface MatchLengthOption {
  id: string;
  label: string;
  halfMs: number;
}

export const MATCH_LENGTHS: MatchLengthOption[] = [
  { id: 'short', label: '快速赛 · 2×30 秒', halfMs: 30_000 },
  { id: 'standard', label: '标准赛 · 2×45 秒', halfMs: 45_000 },
  { id: 'long', label: '耐力赛 · 2×90 秒', halfMs: 90_000 },
];
