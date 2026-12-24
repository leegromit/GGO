import { PLAYER_LIMITS } from '../config/arena';
import { FORMATION_BY_ID } from '../config/formations';
import { TACTIC_BY_ID } from '../config/tactics';
import type { FormationDef, FormationSlot, PlayerCardData, Position, TacticId, TacticDef, TacticalParams } from '../config/types';

/**
 * GGOFormation：阵型是「站位规则」而非硬编码位置。
 * 对每一名外场球员：按槽位归一化坐标 + 战术倾向（前压/回收、边路宽度、控球侧偏移）计算目标站位。
 */

export type Phase = 'attack' | 'defend' | 'loose';

const SIDE_DELTA_L = 0.08; // 左路偏置（归一化 z 单位）
const SIDE_DELTA_R = 0.08; // 右路偏置

export interface StationContext {
  team: number;
  slot: FormationSlot;
  formation: FormationDef;
  tactic: TacticalParams;
  phase: Phase;
  /** 该队归一化进攻坐标下的球位置（x 0..1，z -1..1） */
  ballRel: { x: number; z: number };
  /** 全队归一化平均 x（我方阵线中心） */
  lineX: number;
  /** 对手防线最高点（其最靠本方球门的球员进攻坐标） */
  oppDepthX: number;
  /** 最近一次球权转换后经过的毫秒数（反击计时） */
  sinceTurnoverMs: number;
}

export interface StationResult {
  x: number;
  z: number;
}

/**
 * 计算某槽位的目标站位（归一化进攻坐标）。
 * 设计原则：
 * - 防守阶段收窄并向球侧滑动，越靠后的角色横向移动权重越低（保持中路保护）；
 * - 进攻阶段按战术 attackWidth 拉开两翼，整体前移但没有球权的外场没人会「瞬移」；
 * - high line 受对手最有威胁的远端球员牵制（不被一个直塞全打穿）。
 */
export function computeStation(ctx: StationContext): StationResult {
  const { slot, tactic: t, phase, ballRel } = ctx;
  if (slot.duty === 'keeper') {
    // 门将站位由门将逻辑独立处理，此处只给默认
    return { x: t.keeperLine, z: 0 };
  }
  let x = slot.x;
  let z = slot.z;

  // 1) 战术整体阵线偏移：正值 = 整体前提（进攻/防守阶段都更高），负值 = 整体回收；
  //    球权均势时只部分体现，避免无球权瞬间整条防线瞬移。
  x += t.lineShift * (phase === 'loose' ? 0.35 : 1);
  // 2) 球位置沿阵线的水平牵引（球在哪一侧，阵型就向哪一侧滑）
  const ballSidePull = (slot.duty === 'striker' ? 0.16 : slot.duty === 'support' ? 0.26 : 0.22);
  z += (ballRel.z - z) * (phase === 'defend' ? ballSidePull : ballSidePull * 0.7);
  // 3) 横向宽度
  const width = phase === 'defend' ? t.defendWidth : t.attackWidth;
  if (slot.side === 'L' || slot.side === 'R') {
    z *= width;
  } else {
    // 中路球员在窄宽度战术时稍向球侧靠
    z = z * width + (ballRel.z - z) * 0.06;
  }
  if (phase === 'attack' && (slot.side === 'L' || slot.side === 'R')) {
    // 边路战术：两翼外拉一点
    z += Math.sign(z) * 0.06 * t.wideFocus;
  }
  // 战术横向意图：边路突破放大翼侧拉边宽度，中路渗透把两翼/边卫向肋部与中路收拢
  z *= 1 + 0.28 * t.wideFocus - 0.42 * t.centralFocus;

  // 4) 随球纵向移动（越靠后的位置动得越少，前锋最积极前后接应）
  const ballAdvance = ballRel.x - ctx.lineX;
  const verticalFollow = slot.duty === 'defend' ? 0.32 : slot.duty === 'anchor' ? 0.38 : slot.duty === 'support' ? 0.6 : 0.72;
  if (phase === 'attack') {
    x += Math.max(0, ballAdvance) * verticalFollow + (slot.duty === 'striker' ? 0.09 : slot.duty === 'support' ? 0.05 : 0.02);
    // 快速传递/中场渗透倾向：组织者向持球者靠拢接应
    if (slot.duty === 'support') z *= 0.9;
  } else if (phase === 'defend') {
    x += Math.min(0, ballAdvance) * verticalFollow;
    // 低位时后卫线更深
    if (t.lineShift < -0.1) x -= 0.02;
  } else {
    x += ballAdvance * 0.18;
  }
  // 5) 反击：夺回球权后，前锋/边翼迅速向前拉开纵深，支援持球者
  if (phase === 'attack' && t.counter > 0.3 && ctx.sinceTurnoverMs < 5200) {
    const boost = t.counter * (slot.duty === 'striker' ? 0.12 : slot.duty === 'support' ? 0.07 : 0.03);
    x += boost;
    if (slot.duty === 'striker') z *= 1.08;
  }
  // 6) 边路突破：靠边球员更靠边路走廊、稍向前顶
  if (t.wideFocus > 0 && (slot.side === 'L' || slot.side === 'R')) {
    z += Math.sign(z) * 0.05 * t.wideFocus;
    x += 0.025 * t.wideFocus;
  }
  // 7) 中路渗透：锋线与中场更紧凑，留在中路肋部
  if (t.centralFocus > 0) {
    z *= 1 - 0.26 * t.centralFocus;
    x += 0.035 * t.centralFocus;
  }
  // 边路突破时进攻阶段更宽、防守阶段保持紧凑
  if (t.wideFocus > 0 && phase === 'attack') z *= 1 + 0.18 * t.wideFocus;
  // 8) 高位压迫/压迫强度：防守时整体前提（越靠前越多）
  if (phase === 'defend') {
    // pressHeight 越小代表压迫起始位置越高（更靠对方球门）→ 防线随之前移
    x += (0.42 - t.pressHeight) * 0.3 * t.pressIntensity;
  }
  // 9) 均势时回中
  if (phase === 'loose') {
    x += (0.5 - ctx.lineX) * 0.12;
  }
  // 10) 限制在有效区域（外场不能进入门线或越过对方球门）
  x = Math.min(0.93, Math.max(0.12, x));
  z = Math.max(-0.95, Math.min(0.95, z));
  return { x, z };
}

/** 给每名非门将球员算一个临时「槽位」（为阵型匹配与任意阵型球员分配服务）。 */
export interface SlotAssignment {
  slotIndex: number;
  slot: FormationSlot;
}

/**
 * 阵型最佳适配：枚举 5! / 门将固定后的 4! = 24 种外场槽位分配，
 * 以「位置适配成本 + 归位距离成本」最小为最优。用于球员换位与阵型切换时保持阵容稳定。
 */
export function assignPlayersToFormation(
  cards: PlayerCardData[],
  formation: FormationDef,
  worldPositions: { x: number; z: number }[] | null,
  team: number,
): { slotIndex: number; cardIndex: number }[] {
  const keepers = cards.map((c, i) => ({ c, i })).filter((e) => e.c.position === 'GK');
  const outfield = cards.map((c, i) => ({ c, i })).filter((e) => e.c.position !== 'GK');
  const gkSlotIdx = formation.slots.findIndex((s) => s.duty === 'keeper');
  if (keepers.length !== 1 || outfield.length !== 4 || gkSlotIdx < 0) {
    throw new Error('assignPlayersToFormation：当前仅支持 1 名门将 + 4 名外场球员的 5 人阵容');
  }
  const outSlotIdxs = formation.slots.map((_, i) => i).filter((i) => i !== gkSlotIdx);
  const roleFit: Record<Position, Record<Position, number>> = {
    FWD: { FWD: 0, MID: 20, DEF: 42, GK: 999 },
    MID: { MID: 0, FWD: 18, DEF: 16, GK: 999 },
    DEF: { DEF: 0, MID: 16, FWD: 36, GK: 999 },
    GK: { GK: 0, DEF: 999, MID: 999, FWD: 999 },
  };
  let bestPerm: number[] | null = null;
  let bestCost = Infinity;
  // 排列生成：outIdxOfSlot[k] = outfield 中的索引
  const perm = [0, 1, 2, 3];
  const used = [false, false, false, false];
  const cur: number[] = [0, 0, 0, 0];
  const evalCost = (p: number[]): number => {
    let cost = 0;
    p.forEach((outIdx, k) => {
      const card = outfield[outIdx].c;
      const slot = formation.slots[outSlotIdxs[k]];
      cost += roleFit[card.position][slot.role];
      // 防守型球员偏好防守槽位、进攻型偏好进攻槽位
      if (card.personality.archetype === 'wall') {
        cost += slot.duty === 'defend' || slot.duty === 'anchor' ? 0 : slot.duty === 'support' ? 8 : 22;
      } else if (card.personality.archetype === 'goalMachine') {
        cost += slot.duty === 'striker' ? 0 : slot.duty === 'support' ? 10 : 26;
      } else if (card.personality.archetype === 'creator') {
        cost += slot.duty === 'support' || slot.duty === 'anchor' ? 0 : 12;
      }
      if (worldPositions) {
        const wp = worldPositions[cards.indexOf(card)];
        if (wp) {
          const d = Math.hypot((wp.x - slot.x) * 2.5, wp.z - slot.z);
          cost += d * 18;
        }
      }
    });
    return cost;
  };
  const rec = (k: number): void => {
    if (k === 4) {
      const c = evalCost(cur);
      if (c < bestCost) {
        bestCost = c;
        bestPerm = cur.slice();
      }
      return;
    }
    for (let i = 0; i < 4; i++) {
      if (used[i]) continue;
      used[i] = true;
      cur[k] = perm[i];
      // 轻微剪枝：只按当前行的部分成本排序
      rec(k + 1);
      used[i] = false;
    }
  };
  rec(0);
  const assignment: { slotIndex: number; cardIndex: number }[] = [];
  assignment[gkSlotIdx] = { slotIndex: gkSlotIdx, cardIndex: keepers[0].i };
  (bestPerm as unknown as number[]).forEach((outIdx, k) => {
    assignment[outSlotIdxs[k]] = { slotIndex: outSlotIdxs[k], cardIndex: outfield[outIdx].i };
  });
  return assignment;
}

export function formationById(id: string): FormationDef {
  const f = FORMATION_BY_ID[id];
  if (!f) throw new Error(`未知阵型：${id}`);
  return f;
}

export function tacticById(id: TacticId): TacticDef {
  const t = TACTIC_BY_ID[id];
  if (!t) throw new Error(`未知战术：${id}`);
  return t;
}

/** 世界坐标（归一化 x/z）由调用方从 MatchState 提供；此处不导入 player 以避免循环依赖。 */
export function normalizeBounds(): { maxBoundX: number; maxBoundZ: number } {
  return { maxBoundX: PLAYER_LIMITS.maxBoundX, maxBoundZ: PLAYER_LIMITS.maxBoundZ };
}

export { SIDE_DELTA_L, SIDE_DELTA_R };
