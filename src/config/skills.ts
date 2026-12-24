import type { SkillDef } from './types';

/**
 * 原创绝招设定（非《超智能足球》官方招式名/数值）。
 * 两项均为同一套「弧线重炮」机制的球员专属实例：参数不同、轨迹弧向不同。
 */
export const SKILLS: SkillDef[] = [
  {
    id: 'coronaArc',
    name: '日冕弧光',
    type: 'specialShot',
    description:
      '赤羽的专属重炮：将能量压入战靴侧刃，踢出向外剧烈横移的弧线球。球速快、中段突然变线，门将极难提前读准落点，但消耗大且必须进入前场射程。',
    energyCost: 40,
    cooldownMs: 12_000,
    minAttackX: 0.05,
    maxRange: 1.72,
    speed: 3.75,
    lift: 0.52,
    curveAccel: 2.55,
    curveDecay: 0.95,
    targetMargin: 0.062,
    castMs: 260,
    fx: { colorA: '#FFC26B', colorB: '#FF6B2C', trail: true, sfx: 'corona' },
    keeperRead: 0.24,
    power: 0.8,
  },
  {
    id: 'auroraSwoop',
    name: '极光弯刀',
    type: 'specialShot',
    description:
      '极星的专属重炮：反向内旋的弯刀弧线，轨迹与日冕弧光镜像。高速掠过草皮，逼抢中起脚仍能保持大部分球速。',
    energyCost: 40,
    cooldownMs: 12_000,
    minAttackX: 0.05,
    maxRange: 1.72,
    speed: 3.72,
    lift: 0.5,
    curveAccel: -2.5,
    curveDecay: 0.95,
    targetMargin: 0.062,
    castMs: 260,
    fx: { colorA: '#8AFBFF', colorB: '#2A9DFF', trail: true, sfx: 'aurora' },
    keeperRead: 0.24,
    power: 0.8,
  },
];

export const SKILL_BY_ID: Record<string, SkillDef> = Object.fromEntries(SKILLS.map((s) => [s.id, s]));
