import type { TacticId } from '../config/types';
import { TACTIC_BY_ID } from '../config/tactics';

/**
 * GGOAI —— 对方主教练（宏观层面）：
 * 球员个体由各自 GGOBrain 独立决策；主教练只依据比分、时间、球权/压迫效果调整「战术指令」，
 * 与玩家拥有同一套战术参数表，不偷看玩家指令、不直接改球员坐标。
 */
export interface CoachView {
  myIndex: number;
  myScore: number;
  oppScore: number;
  half: number;
  remainingFraction: number; // 0..1 全场剩余时间
  myTacticId: TacticId;
  myPossessionShare: number; // 0..1 我方控球占比
  myPassCompletion: number; // 0..1
  myShots: number;
  oppShots: number;
  lastChangeFraction: number;
  coachStyle: 'balanced' | 'attacking' | 'pragmatic';
}

export interface CoachDecision {
  tacticId: TacticId;
  reason: string;
}

/** 返回 null 表示维持当前战术。 */
export function decideCoachTactic(v: CoachView): CoachDecision | null {
  const diff = v.myScore - v.oppScore;
  const late = v.remainingFraction < 0.34;
  const veryLate = v.remainingFraction < 0.16;
  const changedRecently = v.lastChangeFraction > 0 && v.remainingFraction - v.lastChangeFraction < 0.085;
  // 默认均衡战术且刚换过：暂不重复切换
  const current = v.myTacticId;
  if (late && diff < 0) {
    if (veryLate && current !== 'all_out') {
      return { tacticId: 'all_out', reason: '比分落后且时间所剩无几，全员压上孤注一掷' };
    }
    if (current !== 'all_attack' && current !== 'all_out') {
      return { tacticId: 'all_attack', reason: '比分落后，主教练切换全面进攻' };
    }
    return null;
  }
  if (late && diff > 0) {
    if (current !== 'packed_defense' && current !== 'counter') {
      return { tacticId: 'packed_defense', reason: '领先进入尾声，主教练要求全队集中防守保住胜果' };
    }
    return null;
  }
  if (changedRecently) return null;
  if (diff === 0 && v.myPossessionShare < 0.44 && current !== 'high_press' && v.coachStyle !== 'pragmatic') {
    return { tacticId: 'high_press', reason: '控球处于下风，主教练提高前场压迫强度' };
  }
  if (diff > 0 && v.myPossessionShare < 0.47 && current !== 'counter' && v.coachStyle === 'pragmatic') {
    return { tacticId: 'counter', reason: '领先时主动回收，改为稳守反击' };
  }
  if (diff < 0 && v.myShots < v.oppShots && current === 'standard') {
    return { tacticId: 'quick_pass', reason: '落后且射门落后，主教练要求加快传球节奏' };
  }
  if (diff === 0 && v.myPassCompletion < 0.52 && current === 'standard') {
    return { tacticId: 'central_break', reason: '传球成功率偏低，主教练安排中路短传渗透' };
  }
  if (diff > 0 && v.myScore > 0 && current !== 'standard' && v.remainingFraction > 0.45) {
    // 领先且时间尚早：回到均衡
    return null;
  }
  return null;
}

export function tacticName(id: TacticId): string {
  return TACTIC_BY_ID[id]?.name ?? id;
}
