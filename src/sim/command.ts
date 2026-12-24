import type { CommandType, GameMode } from '../config/types';

/**
 * GGOCommand：领队指令的数据定义、校验与「意图→大脑理解→运动/决策」的解释映射。
 * 指令不是直接改坐标的脚本：每条基础指令都会写入球员的 intent（带时效），
 * 由 GGOBrain 读取并决定如何执行（例如传球指令需要先有球可传；无球时主动跑位接应）。
 */

export const LEADER_MAX = 5;

export type LeaderRole = 'overall' | 'attack' | 'midfield' | 'defense' | 'goalkeeping';

export const LEADER_ROLES: Record<LeaderRole, { label: string; duty: string }> = {
  overall: { label: '总领队', duty: '总体战术 · 可指挥全队与任意单人' },
  attack: { label: '进攻领队', duty: '前锋进攻 · 仅能指挥锋线' },
  midfield: { label: '中场领队', duty: '中场组织 · 仅能指挥中场线' },
  defense: { label: '后防领队', duty: '后防指挥 · 仅能指挥后卫' },
  goalkeeping: { label: '门将领队', duty: '守门及防守 · 仅能指挥门将' },
};

export interface LeaderSeat {
  /** 0 = 总领队（本期唯一激活）；1–4 为预留席位 */
  seat: number;
  role: LeaderRole;
  active: boolean;
  label: string;
}

/** 最多五名领队架构预留。第一阶段只激活 0 号席位，其他人 active=false。 */
export const LEADER_SEATS: LeaderSeat[] = [
  { seat: 0, role: 'overall', active: true, label: LEADER_ROLES.overall.label },
  { seat: 1, role: 'attack', active: false, label: LEADER_ROLES.attack.label },
  { seat: 2, role: 'midfield', active: false, label: LEADER_ROLES.midfield.label },
  { seat: 3, role: 'defense', active: false, label: LEADER_ROLES.defense.label },
  { seat: 4, role: 'goalkeeping', active: false, label: LEADER_ROLES.goalkeeping.label },
];

export interface CommandEnvelope {
  leaderId: number;
  /** 下发时的比赛时间（毫秒） */
  issuedAtMs: number;
  /** null 表示全队；否则是单个球员 id */
  targetPlayerId: string | null;
  command: CommandType;
}

export interface BasicCommandDef {
  type: CommandType;
  label: string;
  short: string;
  category: 'move' | 'action' | 'duty';
  /** 意图持续时间（毫秒）；瞬时动作为 null */
  durationMs: number | null;
  /** 是否需要该球员持球才能执行（无球时 AI 转为主动接应/逼抢） */
  requiresBall: boolean;
  /** 是否允许应用于门将（门将受保护，仍可手动出征但风险自负） */
  keeperAllowed: boolean;
  /** 给玩家看的真实语义（不是硬编码坐标移动） */
  effect: string;
  hint: string;
}

export const BASIC_COMMANDS: BasicCommandDef[] = [
  {
    type: 'advance', label: '前进', short: '前进', category: 'move', durationMs: 4200, requiresBall: false, keeperAllowed: true,
    effect: '前压支援', hint: '外场球员向对方半场前插接应/施压；有球时向前推进。',
  },
  {
    type: 'retreat', label: '后退', short: '后退', category: 'move', durationMs: 4200, requiresBall: false, keeperAllowed: true,
    effect: '回收保护', hint: '向本方半场回撤，收缩身后空间，优先保护防线。',
  },
  {
    type: 'left', label: '左移', short: '左移', category: 'move', durationMs: 3600, requiresBall: false, keeperAllowed: true,
    effect: '左路跑位', hint: '向该球员视角的左路移动、拉开或套边。',
  },
  {
    type: 'right', label: '右移', short: '右移', category: 'move', durationMs: 3600, requiresBall: false, keeperAllowed: true,
    effect: '右路跑位', hint: '向该球员视角的右路移动、拉开或套边。',
  },
  {
    type: 'sprint', label: '加速', short: '加速', category: 'move', durationMs: 3600, requiresBall: false, keeperAllowed: true,
    effect: '全速冲刺', hint: '短时提高移动速度，消耗更多体力；球权争夺中更积极。',
  },
  {
    type: 'slow', label: '减速', short: '减速', category: 'move', durationMs: 3600, requiresBall: false, keeperAllowed: true,
    effect: '控节奏缓冲', hint: '降低跑动速率、稳住球权，便于等待队友接应。',
  },
  {
    type: 'pass', label: '传球', short: '传球', category: 'action', durationMs: null, requiresBall: true, keeperAllowed: true,
    effect: '组织出球', hint: '持球时立即寻找最佳出球点；无球时主动跑位接应。',
  },
  {
    type: 'shoot', label: '射门', short: '射门', category: 'action', durationMs: null, requiresBall: true, keeperAllowed: false,
    effect: '起脚攻门', hint: '持球时立即起脚（不在射程内会盘带靠近后射）；无球时前插抢点。',
  },
  {
    type: 'tackle', label: '抢断', short: '抢断', category: 'action', durationMs: 1600, requiresBall: false, keeperAllowed: false,
    effect: '主动上抢', hint: '立即靠近对方持球者尝试夺回球权；鲁莽上抢有犯规风险。',
  },
  {
    type: 'intercept', label: '拦截', short: '拦截', category: 'action', durationMs: 3200, requiresBall: false, keeperAllowed: true,
    effect: '封锁线路', hint: '预判并移动到对方传球/带球线路上，尝试断传。',
  },
  {
    type: 'recover', label: '回防', short: '回防', category: 'duty', durationMs: 5200, requiresBall: false, keeperAllowed: true,
    effect: '回追落位', hint: '立刻回追，优先回到本方防守站位并盯防危险对手。',
  },
  {
    type: 'keeper', label: '守门', short: '守门', category: 'duty', durationMs: 5200, requiresBall: false, keeperAllowed: true,
    effect: '驻守门线', hint: '回到门线附近专注扑救；已选门将时为稳定站位，选中外场球员时回退补门。',
  },
];

export const BASIC_COMMAND_BY_TYPE: Record<CommandType, BasicCommandDef> = Object.fromEntries(
  BASIC_COMMANDS.map((c) => [c.type, c]),
) as Record<CommandType, BasicCommandDef>;

export const COMMAND_LABEL: Record<CommandType, string> = Object.fromEntries(
  BASIC_COMMANDS.map((c) => [c.type, c.label]),
) as Record<CommandType, string>;

export interface CommandResult {
  ok: boolean;
  reason?: string;
  /** 玩家看到的执行说明：指令已被 AI 接收后的理解 */
  understood?: string;
}

export const COMMAND_REJECT = {
  NOT_PLAYING: '当前不在比赛指挥阶段',
  NO_LEADER: '当前领队席位未激活（本阶段仅总领队可下令）',
  NO_TARGET: '请先在球场或列表中选中要指挥的球员（或切换为全队）',
  KEEPER_LOCKED: '守门员驻守门线时仅接受守门类指令；先对其下达「守门」以外的指令解除保护',
  DEAD_BALL: '死球/停表期间暂不受理临场指令',
} as const;

export interface MatchModeInfo {
  mode: GameMode;
  controllable: boolean;
}
