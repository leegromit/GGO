import type { BaseAttr, PlayerCardData, Position, TeamData, TechAttr, Archetype } from './types';

interface PlayerSeed {
  number: number;
  name: string;
  monogram: string;
  hue: number;
  position: Position;
  archetype: Archetype;
  title: string;
  description: string;
  traits: [number, number, number, number, number];
  base: [number, number, number, number, number, number];
  tech: [number, number, number, number, number, number, number];
  growthRate: number;
  skill?: string;
}

const BASE_KEYS: BaseAttr[] = ['speed', 'accel', 'agility', 'stamina', 'strength', 'reflexes'];
const TECH_KEYS: TechAttr[] = ['control', 'passing', 'shooting', 'dribbling', 'tackling', 'interception', 'positioning'];

function buildPlayers(teamId: string, seeds: PlayerSeed[]): PlayerCardData[] {
  return seeds.map((s, idx) => {
    const base = Object.fromEntries(BASE_KEYS.map((k, i) => [k, s.base[i]])) as Record<BaseAttr, number>;
    const technical = Object.fromEntries(TECH_KEYS.map((k, i) => [k, s.tech[i]])) as Record<TechAttr, number>;
    return {
      id: `${teamId}_${s.number}`,
      teamId,
      number: s.number,
      name: s.name,
      avatar: { monogram: s.monogram, hue: s.hue },
      position: s.position,
      personality: {
        archetype: s.archetype,
        title: s.title,
        description: s.description,
        traits: {
          shotAppetite: s.traits[0],
          passFocus: s.traits[1],
          dribbleFlair: s.traits[2],
          pressDrive: s.traits[3],
          riskTolerance: s.traits[4],
        },
      },
      base,
      technical,
      growthRate: s.growthRate,
      signatureSkillId: s.skill ?? null,
      growthLog: [],
      lastMatch: null,
      _seedIndex: idx,
    } as PlayerCardData;
  });
}

function withOrder(cards: PlayerCardData[]): PlayerCardData[] {
  // 保持稳定顺序并清理构建期临时字段
  return cards.map((c) => {
    const clean: Record<string, unknown> = { ...c };
    delete clean._seedIndex;
    return clean as unknown as PlayerCardData;
  });
}

/** 赤焰隼 —— 原创球队 A（主色熔金橙红，主场位于战台左侧 / 先攻右） */
const EMBER_SEEDS: PlayerSeed[] = [
  {
    number: 1, name: '焰盾', monogram: '盾', hue: 24, position: 'GK', archetype: 'keeper',
    title: '沉稳门神', description: '站位优先、极少盲目出击；面对重炮时更相信预判而非扑救幅度。',
    traits: [0.08, 0.62, 0.05, 0.3, 0.32],
    base: [38, 48, 72, 70, 62, 90],
    tech: [58, 66, 25, 22, 30, 45, 88],
    growthRate: 68,
  },
  {
    number: 2, name: '赤砾', monogram: '砾', hue: 14, position: 'DEF', archetype: 'wall',
    title: '铁血盾卫', description: '身体强壮、贴身强硬，优先保护防区；出球选择偏保守。',
    traits: [0.18, 0.72, 0.25, 0.95, 0.3],
    base: [60, 64, 58, 80, 88, 52],
    tech: [58, 62, 35, 40, 88, 82, 80],
    growthRate: 74,
  },
  {
    number: 3, name: '锻锋', monogram: '锋', hue: 34, position: 'DEF', archetype: 'wall',
    title: '补位匠人', description: '速度快、协防覆盖面大，能在转换中快速回追并补上被突破的缺口。',
    traits: [0.2, 0.8, 0.3, 1.05, 0.36],
    base: [72, 74, 68, 82, 76, 55],
    tech: [64, 70, 38, 50, 78, 82, 84],
    growthRate: 80,
  },
  {
    number: 6, name: '炎策', monogram: '策', hue: 40, position: 'MID', archetype: 'creator',
    title: '节拍器', description: '主动寻找传球线路、判断比赛节奏；能在压迫下用一脚出球改变进攻方向。',
    traits: [0.5, 1.36, 0.8, 0.78, 0.82],
    base: [68, 72, 76, 85, 60, 60],
    tech: [82, 89, 58, 76, 60, 68, 80],
    growthRate: 88,
  },
  {
    number: 7, name: '跃焰', monogram: '跃', hue: 10, position: 'FWD', archetype: 'goalMachine',
    title: '机会主义射手', description: '嗅觉灵敏、启动极快；一旦看见射门角度就敢于起脚，不爱回传。',
    traits: [1.28, 0.64, 1.0, 0.52, 1.12],
    base: [86, 90, 84, 78, 58, 62],
    tech: [80, 62, 86, 84, 30, 40, 76],
    growthRate: 84,
  },
  {
    number: 9, name: '赤羽', monogram: '羽', hue: 28, position: 'FWD', archetype: 'goalMachine',
    title: '弧光王牌', description: '队伍王牌。盘带与射门俱佳，越接近禁区越具威胁；体内能量达到阈值可释放专属绝招「日冕弧光」。',
    traits: [1.1, 0.76, 1.06, 0.6, 0.96],
    base: [80, 82, 88, 76, 56, 66],
    tech: [86, 76, 92, 88, 34, 46, 82],
    growthRate: 92,
    skill: 'coronaArc',
  },
];

/** 极光鲸 —— 原创球队 B（主色极光青蓝，客场 / 后攻左） */
const AURORA_SEEDS: PlayerSeed[] = [
  {
    number: 1, name: '霜盾', monogram: '霜', hue: 188, position: 'GK', archetype: 'keeper',
    title: '预判门神', description: '对远射线路的预判更敏锐，擅长封堵近角；出击谨慎，脚下出球干净。',
    traits: [0.08, 0.68, 0.05, 0.32, 0.32],
    base: [40, 50, 76, 72, 60, 88],
    tech: [60, 74, 22, 24, 30, 48, 86],
    growthRate: 72,
  },
  {
    number: 3, name: '澜壁', monogram: '澜', hue: 200, position: 'DEF', archetype: 'wall',
    title: '铁闸', description: '作风硬朗的正面防守者，卡位准、铲抢狠，习惯用身体封住对手的推进线路。',
    traits: [0.18, 0.72, 0.25, 0.98, 0.3],
    base: [64, 68, 60, 82, 86, 52],
    tech: [60, 68, 40, 46, 86, 84, 82],
    growthRate: 76,
  },
  {
    number: 5, name: '深蓝', monogram: '蓝', hue: 214, position: 'DEF', archetype: 'wall',
    title: '区域守护者', description: '站位纪律严明，擅长区域保护与协防补位，是后防线上的稳定器。',
    traits: [0.2, 0.8, 0.3, 0.86, 0.4],
    base: [70, 72, 70, 84, 78, 56],
    tech: [68, 72, 42, 54, 80, 82, 84],
    growthRate: 82,
  },
  {
    number: 8, name: '潮汐', monogram: '汐', hue: 176, position: 'MID', archetype: 'creator',
    title: '空间组织者', description: '擅长发现防线身后的空当，注重团队配合，是极光鲸进攻的节拍来源。',
    traits: [0.5, 1.4, 0.82, 0.8, 0.84],
    base: [70, 72, 78, 88, 58, 62],
    tech: [84, 90, 56, 80, 62, 70, 80],
    growthRate: 90,
  },
  {
    number: 7, name: '银梭', monogram: '梭', hue: 196, position: 'FWD', archetype: 'goalMachine',
    title: '速度型边锋', description: '全队最快。喜欢在边路持球推进、用速度甩开防守，箭头直指球门。',
    traits: [1.05, 0.62, 1.26, 0.55, 1.05],
    base: [90, 92, 86, 80, 54, 60],
    tech: [78, 64, 82, 90, 28, 40, 74],
    growthRate: 83,
  },
  {
    number: 10, name: '极星', monogram: '星', hue: 232, position: 'FWD', archetype: 'goalMachine',
    title: '巧射王牌', description: '极光鲸的进攻核心。脚下细腻、射门角度刁钻；能量充盈时可射出镜像弧线绝招「极光弯刀」。',
    traits: [1.15, 0.78, 1.0, 0.6, 1.0],
    base: [82, 84, 86, 78, 55, 68],
    tech: [88, 80, 91, 88, 34, 46, 82],
    growthRate: 94,
    skill: 'auroraSwoop',
  },
];

export const EMBER: TeamData = {
  id: 'ember',
  name: '赤焰隼',
  epithet: 'EMBER FALCONS',
  motto: '炽焰不熄 · 逆风而前',
  colors: {
    primary: '#FF6A2B',
    secondary: '#FFD27A',
    glow: '#FF8A3D',
    chassis: '#2B1D19',
    dark: '#120B09',
  },
  defaultFormationId: 'spear',
  defaultTacticId: 'standard',
  // 首发顺序：GK 焰盾 → 后卫 赤砾 → 中场 炎策 → 前锋 跃焰 → 王牌 赤羽；替补：后备后卫 锻锋
  players: withOrder(reorder(buildPlayers('ember', EMBER_SEEDS), [1, 2, 6, 7, 9, 3])),
};

export const AURORA: TeamData = {
  id: 'aurora',
  name: '极光鲸',
  epithet: 'AURORA LEVIATHANS',
  motto: '静海之下 · 光芒万丈',
  colors: {
    primary: '#2FD4E0',
    secondary: '#D6FBFF',
    glow: '#67E8F9',
    chassis: '#12232B',
    dark: '#07161C',
  },
  defaultFormationId: 'diamond',
  defaultTacticId: 'standard',
  // 首发顺序：GK 霜盾 → 后卫 澜壁、深蓝 → 中场 潮汐 → 王牌 极星；替补：速度边锋 银梭
  players: withOrder(reorder(buildPlayers('aurora', AURORA_SEEDS), [1, 3, 5, 8, 10, 7])),
};

function reorder(cards: PlayerCardData[], numbers: number[]): PlayerCardData[] {
  return numbers.map((n) => {
    const c = cards.find((p) => p.number === n);
    if (!c) throw new Error(`阵容配置错误：缺少 ${n} 号战卡`);
    return c;
  });
}

export const TEAMS: TeamData[] = [EMBER, AURORA];
export const TEAM_BY_ID: Record<string, TeamData> = { ember: EMBER, aurora: AURORA };

export function getSignatureHolder(team: TeamData, skillId: string): PlayerCardData | undefined {
  return team.players.find((p) => p.signatureSkillId === skillId);
}
