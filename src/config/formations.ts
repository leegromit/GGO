import type { FormationDef } from './types';

export const FORMATIONS: FormationDef[] = [
  {
    id: 'diamond',
    name: '菱钻阵',
    shape: '1-2-1',
    style: 'balanced',
    description: '两名后卫分居肋部，一名中场镇守中枢，单箭头突前。攻守转换自然，适合组织型中场调度。',
    slots: [
      { key: 'GK', label: '门将', role: 'GK', x: 0.035, z: 0, duty: 'keeper', side: 'C' },
      { key: 'DEF_L', label: '左后卫', role: 'DEF', x: 0.25, z: -0.44, duty: 'defend', side: 'L' },
      { key: 'DEF_R', label: '右后卫', role: 'DEF', x: 0.25, z: 0.44, duty: 'defend', side: 'R' },
      { key: 'MID_C', label: '中前卫', role: 'MID', x: 0.51, z: 0, duty: 'support', side: 'C' },
      { key: 'FWD_C', label: '中锋', role: 'FWD', x: 0.72, z: 0, duty: 'striker', side: 'C' },
    ],
  },
  {
    id: 'wall',
    name: '铁壁阵',
    shape: '2-1-1',
    style: 'defensive',
    description: '双中卫收紧禁区前沿，后腰贴近保护，只留一名前锋牵制。低位防守稳固，适合稳守反击。',
    slots: [
      { key: 'GK', label: '门将', role: 'GK', x: 0.035, z: 0, duty: 'keeper', side: 'C' },
      { key: 'DEF_L', label: '左中卫', role: 'DEF', x: 0.21, z: -0.3, duty: 'defend', side: 'L' },
      { key: 'DEF_R', label: '右中卫', role: 'DEF', x: 0.21, z: 0.3, duty: 'defend', side: 'R' },
      { key: 'MID_C', label: '防守后腰', role: 'MID', x: 0.37, z: 0, duty: 'anchor', side: 'C' },
      { key: 'FWD_C', label: '突前前锋', role: 'FWD', x: 0.66, z: 0, duty: 'striker', side: 'C' },
    ],
  },
  {
    id: 'spear',
    name: '双锋破阵',
    shape: '1-1-2',
    style: 'attacking',
    description: '单后卫坐镇后场，中场负责串联，两名前锋一左一右撕扯防线。进攻火力足，但后场空间较大。',
    slots: [
      { key: 'GK', label: '门将', role: 'GK', x: 0.035, z: 0, duty: 'keeper', side: 'C' },
      { key: 'DEF_C', label: '清道后卫', role: 'DEF', x: 0.23, z: 0, duty: 'defend', side: 'C' },
      { key: 'MID_C', label: '组织中场', role: 'MID', x: 0.47, z: 0, duty: 'support', side: 'C' },
      { key: 'FWD_L', label: '左路影锋', role: 'FWD', x: 0.68, z: -0.35, duty: 'striker', side: 'L' },
      { key: 'FWD_R', label: '右路尖刀', role: 'FWD', x: 0.68, z: 0.35, duty: 'striker', side: 'R' },
    ],
  },
];

export const FORMATION_BY_ID: Record<string, FormationDef> = Object.fromEntries(
  FORMATIONS.map((f) => [f.id, f]),
);
