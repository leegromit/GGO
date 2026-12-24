import { ARENA, BALL, CONTAINMENT, GOAL, PLAYER_LIMITS } from '../config/arena';
import { FORMATION_BY_ID } from '../config/formations';
import { SKILL_BY_ID } from '../config/skills';
import { TACTICS, TACTIC_BY_ID } from '../config/tactics';
import { TEAM_BY_ID, TEAMS } from '../config/teams';
import type {
  CommandType, FormationDef, GameMode, PlayerCardData, SkillDef, TacticDef, TacticId, TeamData,
} from '../config/types';
import { applyBrainOutput, evaluatePassOptions, computeShotPlan, isGoalieBrain, think, type BrainContext } from './brain';
import { cloneBall, createBall, crossingGoalLine, predictBallAtX, resetBallTo, stepBall, type BallState, type TouchKind } from './ball';
import { BASIC_COMMAND_BY_TYPE, COMMAND_LABEL, COMMAND_REJECT, type CommandResult, type CommandEnvelope } from './command';
import { decideCoachTactic, tacticName } from './coach';
import type { MatchEvent, MatchEventInput } from './events';
import { assignPlayersToFormation } from './formation';
import { angleTo, clamp, clamp01, clone2, dist2, len2, lerp, makeRng, mul2, norm2, sub2, v2, type V2 } from './math';
import type { Phase } from './formation';
import {
  attackDir, createPlayer, deriveFromCard, fromAttackFrame, integratePlayer, isKeeper, resetPlayerForKickoff, toAttackFrame,
  type BrainMode, type PlayerState,
} from './player';
import { keeperReadsSkill, planSkillLaunch } from './skill';

/**
 * GGOCompetition / Match 引擎：固定步长确定性模拟，负责
 *  - 比赛阶段（开场部署 / 上半场 / 半场 / 下半场 / 终场 / 自由练习）
 *  - 每个 tick：AI 大脑 → 意图物理 → 触球/抢断/传球/射门/扑救/犯规 → 球物理 → 进球/计时/统计
 *  - 领队 API：选人、基础指令、战术指令、阵型切换、阵型适配、绝招释放、快捷键；战术刷新、换人
 *  - 事件流与比赛数据结算
 * 不包含任何 Three.js / DOM 依赖，可在 Node 无头运行。
 */

export const DT = 1 / 120;
export const TICK_MS = 1000 / 120;

export type MatchStage = 'ready' | 'playing' | 'halfTime' | 'fullTime';
export type Half = 1 | 2;

export interface TeamState {
  index: number;
  data: TeamData;
  formation: FormationDef;
  /** 教练/玩家当前生效战术与到期时间 */
  tacticId: TacticId;
  tacticUntilMs: number;
  players: PlayerState[];
  /** 场下替补战卡（未装入战箱） */
  bench: PlayerCardData[];
  score: number;
  possessionMs: number;
  shots: number;
  shotsOnTarget: number;
  passes: number;
  passesCompleted: number;
  tackles: number;
  tacklesWon: number;
  interceptions: number;
  saves: number;
  skillUses: number;
  /** 上一场时间戳内控球时间归属的球员 */
  lastChangeFraction: number;
}

export type MatchStatus = 'ready' | 'playing' | 'halfTime' | 'fullTime';

export interface CommandFeedback {
  id: number;
  clockMs: number;
  text: string;
  tone: 'info' | 'good' | 'warn';
  targetLabel?: string;
}

export interface MatchSummary {
  score: [number, number];
  winner: number | null;
  possessionMs: [number, number];
  shots: [number, number];
  shotsOnTarget: [number, number];
  passes: [number, number];
  passesCompleted: [number, number];
  tackles: [number, number];
  tacklesWon: [number, number];
  interceptions: [number, number];
  saves: [number, number];
  skillUses: [number, number];
  playerStats: Record<string, PlayerMatchSummary>;
}
export interface PlayerMatchSummary {
  id: string;
  name: string;
  number: number;
  team: number;
  position: string;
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
  rating: number;
}

export interface MatchSetup {
  mode?: GameMode;
  teamA?: string;
  teamB?: string;
  formationA?: string;
  formationB?: string;
  tacticA?: TacticId;
  tacticB?: TacticId;
  halfMs?: number;
  seed?: number;
  /** 玩家控制方（默认 0 主队）。用于约束领队指令只能控制该队。 */
  controlledTeam?: number;
  /** 主队/客队出战战卡编号顺序（6 选 5 中选中的号码），未指定用前 5 名。 */
  rosterA?: number[];
  rosterB?: number[];
  /** 对方主教练是否自动调整战术（AI 对战 true；自由练习 false） */
  coachAI?: boolean;
  /** 玩家一侧是否也由 AI 教练代打（自动演示模式，可选） */
  autoPilotPlayer?: boolean;
  /** 简化犯规判罚开关 */
  foulsEnabled?: boolean;
}

export interface TacticalInfo {
  teamIndex: number;
  tacticId: TacticId;
  untilMs: number;
  formationId: string;
  score: [number, number];
  half: Half;
  clockMs: number;
}

export class Match {
  readonly mode: GameMode;
  readonly controlledTeam: number;
  readonly seed: number;
  readonly halfMs: number;
  readonly foulsEnabled: boolean;
  readonly coachAI: boolean;
  readonly autoPilotPlayer: boolean;
  readonly teams: [TeamState, TeamState];
  readonly ball: BallState = createBall();
  readonly rng: () => number;
  stage: MatchStage = 'playing';
  half: Half = 1;
  /** 当前半场已进行毫秒（停表时不增长），用于展示倒计时与事件时间戳 */
  halfClockMs = 0;
  /** 本场累计比赛时间（仅进行中累计） */
  totalClockMs = 0;
  /** 当前半场剩余毫秒 */
  halfRemainingMs: number;
  seq = 0;
  eventLog: MatchEvent[] = [];
  feed: CommandFeedback[] = [];
  feedbackSeq = 0;
  /** 正在带我方的持球人（最近触球的我方球员 id） */
  carrierId: string | null = null;
  carrierTeam = -1;
  lastTouchId: string | null = null;
  lastTouchTeam = -1;
  /** 最近一次球权转换发生于哪个半场时间 */
  lastTurnoverMs = -1e9;
  /** 上次触球的类型和传球元信息，用于传球成功率、助攻、拦截统计 */
  private pendingPass: { fromId: string; team: number; toId: string | null; startedMs: number } | null = null;
  private pendingShot: { shooterId: string; team: number; regular: boolean; blocked?: boolean; onTarget?: boolean } | null = null;
  lastPasserId: string | null = null;
  lastPassTeam = -1;
  /** 进球/庆祝后的重置倒计时（暂停比赛时钟） */
  private restartTimerMs = 0;
  private restartKind: 'goal' | null = null;
  /** 得分后的开球方 */
  private kickoffTeam = 0;
  /** 半场/全场已触发事件去重 */
  private halfEndEmitted = false;
  private fullTimeEmitted = false;
  /** 教练换战术检查节流 */
  private coachNextCheckMs = 12_000;
  /** 简化犯规后的临时任意球：执行延迟 */
  private freeKick: { team: number; x: number; z: number; untilMs: number } | null = null;
  /** 最近一帧（或最近一次 tick）渲染需要的信息 */
  pauseReason: 'goal' | 'foul' | 'halfTime' | 'fullTime' | null = null;
  /** 玩家通过暂停菜单手动冻结（与死球/半场独立，由 UI 驱动） */
  pauseUserPaused = false;
  /** 正在进行中的绝招（用于 UI / VFX 结束通知） */
  activeSkill: { playerId: string; team: number; skillId: string; startedMs: number } | null = null;
  /** 进球后倒计时用于 UI */
  celebrationRemainingMs = 0;
  /** 统计每一步耗时用（调试） */
  tickCount = 0;
  private playerMap = new Map<string, PlayerState>();

  constructor(setup: MatchSetup = {}) {
    const seed = setup.seed ?? 20260714;
    this.seed = seed;
    this.rng = makeRng(seed);
    this.mode = setup.mode ?? 'exhibition';
    this.controlledTeam = setup.controlledTeam ?? 0;
    this.halfMs = setup.halfMs ?? 45_000;
    this.halfRemainingMs = this.halfMs;
    this.foulsEnabled = setup.foulsEnabled ?? true;
    this.coachAI = setup.coachAI ?? true;
    this.autoPilotPlayer = setup.autoPilotPlayer ?? false;
    const teamA = TEAM_BY_ID[setup.teamA ?? 'ember'];
    const teamB = TEAM_BY_ID[setup.teamB ?? 'aurora'];
    if (!teamA || !teamB) throw new Error('未知的球队 id');
    if (teamA.id === teamB.id) throw new Error('两支球队不能相同');
    const makeTeam = (index: number, data: TeamData, formationId: string | undefined, tacticId: TacticId | undefined, roster?: number[]): TeamState => {
      const def = FORMATION_BY_ID[formationId ?? data.defaultFormationId];
      if (!def) throw new Error(`未知的阵型：${formationId}`);
      const formation = this.mode === 'practice' && index === 1 ? FORMATION_BY_ID.diamond : def;
      const chosen = roster?.length ? data.players.filter((p) => roster.includes(p.number)) : data.players.slice(0, 5);
      const effective = this.mode === 'practice' && index === 1 ? chosen.filter((p) => p.position === 'GK') : chosen;
      const starters = effective.slice(0, 5);
      if (this.mode === 'practice' && index === 1) {
        // 自由练习：对方只派出 1 名自主 AI 守门员（守门员单挑模式，用于练习传射/绝招/配合）
        const gkSlot = formation.slots.find((s) => s.duty === 'keeper')!;
        const gkIndex = formation.slots.indexOf(gkSlot);
        const gkCard = data.players.find((p) => p.position === 'GK')!;
        const gk = createPlayer({ card: gkCard, team: 1, slotIndex: gkIndex, slot: gkSlot, pos: fromAttackFrame(1, { x: gkSlot.x, z: gkSlot.z }), energy: 30 });
        gk.slotIndex = 0;
        const t1 = tacticId && TACTIC_BY_ID[tacticId] ? TACTIC_BY_ID[tacticId] : TACTIC_BY_ID.standard;
        return {
          index, data, formation, tacticId: t1.id, tacticUntilMs: Number.isFinite(t1.durationMs) ? t1.durationMs : Infinity,
          players: [gk], bench: data.players.filter((p) => p.id !== gkCard.id),
          score: 0, possessionMs: 0, shots: 0, shotsOnTarget: 0, passes: 0, passesCompleted: 0, tackles: 0, tacklesWon: 0,
          interceptions: 0, saves: 0, skillUses: 0, lastChangeFraction: 0,
        };
      }
      if (starters.length < 5) throw new Error(`${data.name} 的有效出战战卡不足 5 张`);
      const assignment = assignPlayersToFormation(starters, formation, null, index);
      const players: PlayerState[] = [];
      for (let s = 0; s < 5; s++) {
        const slot = formation.slots[s];
        const card = starters[assignment[s].cardIndex];
        const pos = fromAttackFrame(index, { x: slot.x, z: slot.z });
        // 开球站位：主队前锋稍微回撤避免站在对方半场开球前
        players.push(createPlayer({ card, team: index, slotIndex: s, slot, pos, energy: card.signatureSkillId ? 60 : 30 }));
      }
      const t = tacticId && TACTIC_BY_ID[tacticId] ? TACTIC_BY_ID[tacticId] : TACTIC_BY_ID.standard;
      const team: TeamState = {
        index, data, formation, tacticId: t.id, tacticUntilMs: Number.isFinite(t.durationMs) ? t.durationMs : Infinity,
        players, bench: data.players.filter((p) => !starters.some((s) => s.id === p.id)),
        score: 0, possessionMs: 0, shots: 0, shotsOnTarget: 0, passes: 0, passesCompleted: 0, tackles: 0, tacklesWon: 0,
        interceptions: 0, saves: 0, skillUses: 0, lastChangeFraction: 0,
      };
      return team;
    };
    this.teams = [
      makeTeam(0, teamA, setup.formationA, setup.tacticA as TacticId | undefined, setup.rosterA),
      makeTeam(1, teamB, this.mode === 'practice' ? 'diamond' : setup.formationB, setup.tacticB as TacticId | undefined, setup.rosterB),
    ];
    if (this.mode === 'practice') {
      this.kickoffTeam = this.controlledTeam;
    }
    this.registerPlayers();
    resetBallTo(this.ball, 0, 0);
    this.placeForKickoff(this.kickoffTeam);
    // 开场哨：引擎直接以 playing 开始（部署阶段由 UI 管理），上报 kickoff
    this.stage = 'playing';
    this.emit({ type: 'kickoff', team: this.kickoffTeam, half: 1 });
  }

  private registerPlayers(): void {
    this.playerMap.clear();
    for (const t of this.teams) for (const p of t.players) this.playerMap.set(p.id, p);
  }

  get controlled(): TeamState {
    return this.teams[this.controlledTeam];
  }

  get opponent(): TeamState {
    return this.teams[1 - this.controlledTeam];
  }

  player(id: string): PlayerState | undefined {
    return this.playerMap.get(id);
  }

  allPlayers(): PlayerState[] {
    return [...this.teams[0].players, ...this.teams[1].players];
  }

  teamPlayers(team: number): PlayerState[] {
    return this.teams[team].players;
  }

  emit(input: MatchEventInput): MatchEvent {
    const ev = { ...input, clockMs: this.totalClockMs, seq: ++this.seq } as MatchEvent;
    this.eventLog.push(ev);
    if (this.eventLog.length > 400) this.eventLog.splice(0, this.eventLog.length - 400);
    return ev;
  }

  pushFeedback(text: string, tone: CommandFeedback['tone'] = 'info', targetLabel?: string): void {
    this.feed.push({ id: ++this.feedbackSeq, clockMs: this.totalClockMs, text, tone, targetLabel });
    if (this.feed.length > 6) this.feed.splice(0, this.feed.length - 6);
  }

  /** 按当前阵型/战卡重新摆放两队开球站位；球放在中圈给开球方。 */
  placeForKickoff(kickoffTeam: number): void {
    resetBallTo(this.ball, 0, 0);
    this.carrierId = null;
    this.carrierTeam = -1;
    this.lastTouchId = null;
    this.lastTouchTeam = -1;
    this.pendingPass = null;
    this.pendingShot = null;
    this.activeSkill = null;
    for (const t of this.teams) {
      for (const p of t.players) {
        let rel = { x: p.slot.x, z: p.slot.z };
        // 开球时全员回到本方半场
        if (p.slot.duty !== 'keeper') rel = { x: clamp(p.slot.x, 0.1, 0.49), z: p.slot.z };
        if (t.index === kickoffTeam && p.slot.duty === 'striker') {
          // 开球方最近的外场站在中圈准备触球（由 CPU/玩家第一时间抢球）
          rel = { x: 0.49, z: p.slot.z * 0.5 };
        }
        const pos = fromAttackFrame(t.index, rel);
        resetPlayerForKickoff(p, pos);
        p.keeperReadNoise = 0;
        p.debugHold = false;
        p.pendingSkillId = null;
        p.pendingSkillRemainingMs = 0;
        p.tackleCooldownMs = 0;
        p.shieldMs = 0;
      }
    }
  }

  // -------------------------------------------------------------------------
  //  领队 API
  // -------------------------------------------------------------------------

  /** 开球：清空计时/事件，用于部署界面或重新开赛（保留构造时的战卡/阵型/战术）。 */
  kickoff(): void {
    if (this.stage === 'fullTime') this.resetMatch();
    this.stage = 'playing';
    this.pauseReason = null;
    this.halfRemainingMs = this.halfMs;
  }

  /** 重置一场全新比赛（同配置）：比分/统计/时间/站位，用于结束后的「再来一场」。 */
  resetMatch(): void {
    this.stage = 'playing';
    this.half = 1;
    this.halfClockMs = 0;
    this.totalClockMs = 0;
    this.halfRemainingMs = this.halfMs;
    this.halfEndEmitted = false;
    this.fullTimeEmitted = false;
    this.restartTimerMs = 0;
    this.restartKind = null;
    this.celebrationRemainingMs = 0;
    this.pauseReason = null;
    this.coachNextCheckMs = 12_000;
    this.freeKick = null;
    this.lastTurnoverMs = -1e9;
    this.eventLog = [];
    this.feed = [];
    this.seq = 0;
    this.feedbackSeq = 0;
    this.kickoffTeam = this.mode === 'practice' ? this.controlledTeam : 0;
    for (const t of this.teams) {
      t.score = 0; t.possessionMs = 0; t.shots = 0; t.shotsOnTarget = 0; t.passes = 0; t.passesCompleted = 0;
      t.tackles = 0; t.tacklesWon = 0; t.interceptions = 0; t.saves = 0; t.skillUses = 0; t.lastChangeFraction = 0;
      t.tacticId = 'standard';
      t.tacticUntilMs = Infinity;
      for (const p of t.players) {
        p.stats = { goals: 0, shots: 0, shotsOnTarget: 0, passes: 0, passesCompleted: 0, tackles: 0, tacklesWon: 0, interceptions: 0, saves: 0, skillUses: 0, touches: 0, distance: 0, possessionMs: 0 };
        p.energy = p.card.signatureSkillId ? 60 : 30;
        p.skillCooldownMs = 0;
        p.stamina = 100;
        p.intent = null;
        p.brainReason = '等待开球';
        p.brainMode = 'kickoff';
      }
    }
    this.placeForKickoff(this.kickoffTeam);
    this.emit({ type: 'kickoff', team: this.kickoffTeam, half: 1 });
  }

  /** 领队下达基础指令。校验阶段、领队席位、目标与门将保护。 */
  issueCommand(teamIndex: number, targetId: string | null, command: CommandType, opts: { leaderSeat?: number } = {}): CommandResult {
    const seat = opts.leaderSeat ?? 0;
    if (teamIndex !== this.controlledTeam) return { ok: false, reason: '只能指挥己方球队' };
    if (seat !== 0) return { ok: false, reason: COMMAND_REJECT.NO_LEADER };
    if (this.stage !== 'playing') return { ok: false, reason: COMMAND_REJECT.NOT_PLAYING };
    if (this.pauseReason !== null) return { ok: false, reason: COMMAND_REJECT.DEAD_BALL };
    const def = BASIC_COMMAND_BY_TYPE[command];
    if (!def) return { ok: false, reason: '未知指令' };
    const team = this.teams[teamIndex];
    const targets = targetId ? [this.player(targetId)].filter(Boolean) as PlayerState[] : team.players;
    if (targets.length === 0) return { ok: false, reason: COMMAND_REJECT.NO_TARGET };
    if (!targetId && command === 'shoot') {
      // 全队射门：交给队内最靠近对方球门的人执行射门意图，其余人前插抢点
    }
    for (const p of targets) {
      if (p.team !== teamIndex) return { ok: false, reason: '该球员不属于你的球队' };
    }
    const understoodParts: string[] = [];
    for (const p of targets) {
      // 守门员保护：驻守门线的门将只接受守门类指令；对门将下前进/抢断等需先解除保护
      let intentType: BrainMode | CommandType = command;
      void intentType;
      let duration = def.durationMs ?? 0;
      const isGk = isKeeper(p);
      if (isGk && !def.keeperAllowed && command !== 'keeper' && command !== 'intercept' && command !== 'recover') {
        return { ok: false, reason: COMMAND_REJECT.KEEPER_LOCKED };
      }
      p.intent = {
        type: command,
        remainingMs: duration,
        issuedAtMs: this.totalClockMs,
      };
      p.debugHold = false;
      // 动作指令即时反馈由 Match.tryUserAction 在下一帧大脑读取后结算；这里先记一条“已理解”
      const text = this.describeUnderstanding(p, command);
      understoodParts.push(text);
      // 传球/射门为瞬时代入请求：下一 tick 的大脑会读取 intent 作为 think 输入
    }
    const label = targetId ? `#${targets[0].card.number} ${targets[0].card.name}` : '全队';
    this.emit({
      type: 'command', leaderId: seat, command: COMMAND_LABEL[command], targetId: targetId ?? null, team: teamIndex,
      understood: understoodParts[0] ?? '',
    });
    const understood = targets.length === 1
      ? `${label} 接收「${COMMAND_LABEL[command]}」→ ${understoodParts[0]}`
      : `全队接收「${COMMAND_LABEL[command]}」→ ${understoodParts[0]}`;
    this.pushFeedback(understood, 'good', label);
    return { ok: true, understood };
  }

  private describeUnderstanding(p: PlayerState, command: CommandType): string {
    const hasBall = this.carrierId === p.id;
    const isGk = isKeeper(p);
    if (isGk) {
      switch (command) {
        case 'keeper': return '稳守门线、专注封堵射门角度';
        case 'intercept': return '预判线路，提前调整封堵站位';
        case 'recover': return '回收门线，保护近角';
        default: return '按门将判断调整站位';
      }
    }
    switch (command) {
      case 'advance': return '前插支援、向对方半场施压';
      case 'retreat': return '回收保护、向本方半场回撤';
      case 'left': return `向${p.team === 0 ? '左（-z）' : '左（+z）'}路移动接应`;
      case 'right': return `向${p.team === 0 ? '右（+z）' : '右（-z）'}路移动接应`;
      case 'sprint': return '全速冲刺、消耗体力换取机动性';
      case 'slow': return '放缓节奏、观察局势护球';
      case 'pass': return hasBall ? '寻找最佳出球线路并立即传球' : '球不在脚下，主动跑位接应';
      case 'shoot': return hasBall ? '摆腿起脚攻门' : '球不在脚下，前插禁区寻找抢点机会';
      case 'tackle': return hasBall ? '球在我方脚下，转为主动护球推进' : '主动贴近持球者尝试抢断';
      case 'intercept': return '预判线路，提前卡位断球';
      case 'recover': return '回追落位，优先保护本方防区';
      case 'keeper': return '回退补位保护门线';
    }
  }

  /**
   * 领队下达战术指令（8 条 + 默认均衡）。战术有到期时间，到期自动恢复均衡。
   * 影响 GGOBrain 的站位、逼抢、传球、盘带、射门倾向（全部来自战术参数表）。
   */
  issueTactic(teamIndex: number, tacticId: TacticId, opts: { leaderSeat?: number } = {}): CommandResult {
    if (teamIndex !== this.controlledTeam) return { ok: false, reason: '只能指挥己方球队' };
    if ((opts.leaderSeat ?? 0) !== 0) return { ok: false, reason: COMMAND_REJECT.NO_LEADER };
    if (this.stage !== 'playing') return { ok: false, reason: COMMAND_REJECT.NOT_PLAYING };
    if (this.pauseReason !== null) return { ok: false, reason: COMMAND_REJECT.DEAD_BALL };
    const def = TACTIC_BY_ID[tacticId];
    if (!def) return { ok: false, reason: '未知战术' };
    const team = this.teams[teamIndex];
    team.tacticId = def.id;
    team.tacticUntilMs = Number.isFinite(def.durationMs) ? this.totalClockMs + def.durationMs : Infinity;
    team.lastChangeFraction = this.playedFraction();
    this.emit({ type: 'tactic', team: teamIndex, tacticId: def.id });
    const text = `全队切换战术「${def.name}」：${def.summary}${Number.isFinite(def.durationMs) ? `（持续 ${Math.round(def.durationMs / 1000)} 秒）` : ''}`;
    this.pushFeedback(text, 'good');
    return { ok: true, understood: text };
  }

  /** 赛前/赛中切换基础阵型（只改变站位规则；场上球员由 AI 跑向新站位，不是瞬间瞬移）。 */
  setFormation(teamIndex: number, formationId: string): CommandResult {
    if (teamIndex !== this.controlledTeam) return { ok: false, reason: '只能调整己方阵型' };
    if (this.stage !== 'playing') return { ok: false, reason: COMMAND_REJECT.NOT_PLAYING };
    if (this.pauseReason !== null) return { ok: false, reason: '死球期间不可切换阵型' };
    return this.applyFormationInternal(teamIndex, formationId, true);
  }

  /** 内部：阵型切换/适配。保持门将不动，外场 4 人按最佳位置适配重新分配槽位。 */
  private applyFormationInternal(teamIndex: number, formationId: string, announce: boolean): CommandResult {
    const def = FORMATION_BY_ID[formationId];
    if (!def) return { ok: false, reason: '未知阵型' };
    const team = this.teams[teamIndex];
    if (team.formation.id === def.id) return { ok: true, understood: '阵型未变化' };
    const cards = team.players.map((p) => p.card);
    const worldPositions = team.players.map((p) => ({ x: p.pos.x, z: p.pos.z }));
    const assignment = assignPlayersToFormation(cards, def, worldPositions, teamIndex);
    const newPlayers: PlayerState[] = [];
    for (let s = 0; s < 5; s++) {
      const old = team.players[assignment[s].cardIndex];
      old.slotIndex = s;
      old.slot = def.slots[s];
      // 关键：位置/速度保留，AI 会按新槽位与职责跑位（非瞬移）
      newPlayers.push(old);
    }
    team.formation = def;
    team.players = newPlayers;
    this.registerPlayers();
    // 清掉之前已过期的单人次阵型指令
    for (const p of team.players) if (p.intent?.type === 'formation') p.intent = null;
    if (announce) {
      this.emit({ type: 'formation', team: teamIndex, formationId: def.id });
      const text = `阵型变更为「${def.name}」（${def.shape}）：${def.description}`;
      this.pushFeedback(text, 'good');
      return { ok: true, understood: text };
    }
    return { ok: true };
  }

  /**
   * 手动释放球员绝招（选中持有绝招且合法时可主动触发）；不合法返回明确原因。
   * 自动释放由 AI 大脑决定，这里为领队提供高光时刻的直接手段。
   */
  castSkill(teamIndex: number, playerId: string, leaderSeat = 0): CommandResult {
    if (teamIndex !== this.controlledTeam) return { ok: false, reason: '只能指挥己方球队' };
    if (leaderSeat !== 0) return { ok: false, reason: COMMAND_REJECT.NO_LEADER };
    if (this.stage !== 'playing' || this.pauseReason !== null) return { ok: false, reason: COMMAND_REJECT.DEAD_BALL };
    const p = this.player(playerId);
    if (!p || p.team !== teamIndex) return { ok: false, reason: COMMAND_REJECT.NO_TARGET };
    const skill = p.card.signatureSkillId ? SKILL_BY_ID[p.card.signatureSkillId] : null;
    if (!skill) {
      const text = `#${p.card.number} ${p.card.name} 没有可释放的专属绝招`;
      this.pushFeedback(text, 'warn');
      return { ok: false, reason: text };
    }
    const chk = this.checkSkillEligibility(p, skill);
    if (!chk.ok) {
      const text = `无法释放「${skill.name}」：${chk.reason}`;
      const ev = this.emit({ type: 'skillRejected', playerId: p.id, skillId: skill.id, reason: chk.reason });
      void ev;
      this.pushFeedback(text, 'warn');
      return { ok: false, reason: chk.reason };
    }
    // 接管为当前意图：通过大脑在下一 tick 前摇并释放（保持统一管线）
    p.debugHold = false;
    p.intent = { type: 'skill', remainingMs: 900, issuedAtMs: this.totalClockMs, refId: skill.id };
    if (p.pendingSkillRemainingMs <= 0) {
      p.pendingSkillId = skill.id;
      p.pendingSkillRemainingMs = skill.castMs;
      p.actionLockMs = Math.max(p.actionLockMs, skill.castMs);
      // 起手蓄力即消耗能量/冷却/次数：若蓄力中丢球导致释放失败，代价照付，防止取消套利
      p.skillCooldownMs = skill.cooldownMs;
      p.energy = Math.max(0, p.energy - skill.energyCost);
      p.stats.skillUses++;
      this.teams[p.team].skillUses++;
      this.emit({ type: 'skillCast', playerId: p.id, team: p.team, skillId: skill.id });
    }
    const text = `#${p.card.number} ${p.card.name} 开始蓄力「${skill.name}」！`;
    this.pushFeedback(text, 'good');
    return { ok: true, understood: text };
  }

  /** 绝招释放资格检查：能量、冷却、球权、区域/距离。返回玩家可读的原因。 */
  checkSkillEligibility(p: PlayerState, skill: SkillDef): { ok: boolean; reason: string } {
    if (p.card.signatureSkillId !== skill.id) return { ok: false, reason: '该球员未装备此绝招' };
    if (this.pauseReason !== null || this.stage !== 'playing') return { ok: false, reason: '死球或停表期间不能释放' };
    if (this.carrierId !== p.id) return { ok: false, reason: '必须先取得并控制住球权' };
    if (p.energy < skill.energyCost) return { ok: false, reason: `能量不足（${Math.floor(p.energy)}/${skill.energyCost}）` };
    if (p.skillCooldownMs > 0) return { ok: false, reason: `绝招冷却中（剩余 ${(p.skillCooldownMs / 1000).toFixed(1)} 秒）` };
    const rel = toAttackFrame(p.team, p.pos);
    if (rel.x < skill.minAttackX) return { ok: false, reason: '尚未进入前场有效区域' };
    const gx = attackDir(p.team) * CONTAINMENT.halfL;
    const dist = Math.hypot(gx - p.pos.x, 0 - p.pos.z);
    if (dist > skill.maxRange) return { ok: false, reason: `距离球门过远（${dist.toFixed(2)}m，射程 ${skill.maxRange.toFixed(2)}m）` };
    if (p.actionLockMs > 0 && !p.pendingSkillId) return { ok: false, reason: '动作硬直中' };
    if (p.pendingSkillId) return { ok: false, reason: '已在蓄力中' };
    return { ok: true, reason: '' };
  }

  /** 赛前换人（部署阶段由 UI 调用）；返回是否成功。 */
  private _setLineupByCards(teamIndex: number, cards: PlayerCardData[], formation: FormationDef): void {
    const team = this.teams[teamIndex];
    const assignment = assignPlayersToFormation(cards, formation, null, teamIndex);
    const players: PlayerState[] = [];
    for (let s = 0; s < 5; s++) {
      const slot = formation.slots[s];
      const card = cards[assignment[s].cardIndex];
      const pos = fromAttackFrame(teamIndex, { x: slot.x, z: slot.z });
      players.push(createPlayer({ card, team: teamIndex, slotIndex: s, slot, pos, energy: card.signatureSkillId ? 60 : 30 }));
    }
    team.players = players;
    team.formation = formation;
    this.registerPlayers();
  }

  /** 赛中自动刷新已到期的战术为均衡。 */
  private advanceTactics(): void {
    for (const t of this.teams) {
      if (t.index === this.controlledTeam && this.autoPilotPlayer) {
        // 自动演示模式交由简单规则处理（保持战术）
      }
      if (Number.isFinite(t.tacticUntilMs) && this.totalClockMs >= t.tacticUntilMs) {
        t.tacticId = 'standard';
        t.tacticUntilMs = Infinity;
      }
    }
  }

  /** 对手主教练检查并可能换战术。 */
  private runCoachAI(): void {
    if (!this.coachAI || this.mode === 'practice') return;
    if (this.totalClockMs < this.coachNextCheckMs) return;
    this.coachNextCheckMs = this.totalClockMs + 9_000;
    const other = this.opponent;
    const meTeam = this.controlled;
    const playMs = Math.max(1, meTeam.possessionMs + other.possessionMs);
    const decision = decideCoachTactic({
      myIndex: other.index,
      myScore: other.score,
      oppScore: meTeam.score,
      half: this.half,
      remainingFraction: 1 - this.playedFraction(),
      myTacticId: other.tacticId,
      myPossessionShare: other.possessionMs / playMs,
      myPassCompletion: other.passes > 2 ? other.passesCompleted / other.passes : 0.7,
      myShots: other.shots,
      oppShots: meTeam.shots,
      lastChangeFraction: other.lastChangeFraction,
      coachStyle: other.data.id === 'aurora' ? 'balanced' : 'balanced',
    });
    if (decision) {
      const def = TACTIC_BY_ID[decision.tacticId];
      other.tacticId = def.id;
      other.tacticUntilMs = I_AM_INFINITY(def.durationMs) ? Number.POSITIVE_INFINITY : this.totalClockMs + def.durationMs;
      other.lastChangeFraction = this.playedFraction();
      this.emit({ type: 'tactic', team: other.index, tacticId: def.id });
      this.pushFeedback(`对方主教练调整战术为「${def.name}」：${decision.reason}`, 'info');
    }
  }

  // -------------------------------------------------------------------------
  //  主步进
  // -------------------------------------------------------------------------

  /** 全场已进行比例 0..1（上半场 0→0.5，下半场 0.5→1），用于教练决策与换战术节流。 */
  playedFraction(): number {
    const remFrac = clamp01(this.halfRemainingMs / this.halfMs);
    return this.half === 1 ? 0.5 * (1 - remFrac) : 0.5 + 0.5 * (1 - remFrac);
  }

  /**
   * 推进一帧模拟。dt 以秒计，内部会按固定步长 TICK 累计，允许可变帧率（浏览器 rAF）或固定批量（无头测试）。
   * 返回本次新产生的事件列表（便于渲染层/测试消费）。
   */
  step(dtSeconds: number): MatchEvent[] {
    const startSeq = this.seq;
    if (this.stage !== 'playing' || this.pauseUserPaused) return [];
    let remaining = Math.min(dtSeconds, 0.25);
    // 累加器：不保存跨调用的小数 dt 误差太大；固定步内循环
    while (remaining > 1e-7) {
      const dt = Math.min(DT, remaining);
      remaining -= dt;
      this.tick(dt);
      if (this.stage !== 'playing') break;
    }
    return this.eventLog.filter((e) => e.seq > startSeq);
  }

  /** 模拟指定毫秒（供无头脚本与测试使用，和 rAF 实际循环一致地调用内部 tick）。 */
  advance(ms: number): void {
    let left = ms;
    while (left > 1e-6) {
      const dtMs = Math.min(TICK_MS, left);
      left -= dtMs;
      if (this.stage !== 'playing') break;
      this.tick(dtMs / 1000);
    }
  }

  /** 半场结束 → 开始下半场。 */
  startSecondHalf(): void {
    if (this.stage !== 'halfTime') return;
    this.half = 2;
    this.halfClockMs = 0;
    this.halfRemainingMs = this.halfMs;
    this.halfEndEmitted = false;
    this.stage = 'playing';
    this.pauseReason = null;
    this.kickoffTeam = 1 - this.kickoffTeam;
    this.placeForKickoff(this.kickoffTeam);
    // 半场恢复后球员护球/冷却/意图清空
    for (const t of this.teams) for (const p of t.players) {
      p.intent = null;
      p.shieldMs = 0;
      p.tackleCooldownMs = 0;
    }
    this.emit({ type: 'kickoff', team: this.kickoffTeam, half: 2 });
  }

  /** 自由练习：手动重置站位与球（不计成绩）。 */
  resetPractice(): void {
    if (this.mode !== 'practice') return;
    this.placeForKickoff(this.kickoffTeam);
    for (const t of this.teams) for (const p of t.players) {
      p.energy = p.card.signatureSkillId ? 60 : 30;
      p.skillCooldownMs = 0;
      p.stamina = 100;
      p.intent = null;
    }
    this.pushFeedback('自由练习已重置站位与足球', 'info');
  }

  /** 自由练习：玩家主动结束训练，进入结算面板（不计胜负，只展示本场练习数据）。 */
  endPractice(): void {
    if (this.mode !== 'practice' || this.stage !== 'playing') return;
    this.stage = 'fullTime';
    this.pauseReason = 'fullTime';
    for (const p of this.allPlayers()) p.moveTarget = null;
    this.pendingPass = null;
    this.pendingShot = null;
    this.emit({ type: 'fullTime', score: [this.teams[0].score, this.teams[1].score], winner: null });
  }

  private setTouch(p: PlayerState | null, team: number, kind: TouchKind): void {
    this.lastTouchId = p?.id ?? null;
    this.lastTouchTeam = team;
    this.ball.lastTouchId = p?.id ?? null;
    this.ball.lastTouchTeam = team;
    this.ball.lastTouchKind = kind;
    this.ball.sinceTouch = 0;
    if (p) p.stats.touches++;
  }

  private givePossession(p: PlayerState | null, team: number, kind: TouchKind): void {
    if (this.carrierTeam !== team && team >= 0) this.lastTurnoverMs = this.halfClockMs;
    this.carrierId = p?.id ?? null;
    this.carrierTeam = team;
  }

  private computePhaseAndPossession(teamIdx: number): { phase: Phase; possession: 'mine' | 'team' | 'opponent' | 'loose' } {
    const me = this.teams[teamIdx];
    if (this.carrierId && this.carrierTeam === teamIdx) {
      const carrier = this.player(this.carrierId);
      return { phase: 'attack', possession: carrier && this.isHeldByTeam(carrier, teamIdx) ? 'mine' : 'loose' };
    }
    if (this.carrierId && this.carrierTeam >= 0 && this.carrierTeam !== teamIdx) return { phase: 'defend', possession: 'opponent' };
    // 传球飞行中：如果最近触球是队友的传球 → 仍视为我方进攻球权（接应跑位）
    if (this.ball.lastTouchTeam === teamIdx && this.carrierId === null && this.pendingPass && this.pendingPass.team === teamIdx) {
      return { phase: 'attack', possession: 'team' };
    }
    void me;
    return { phase: 'loose', possession: 'loose' };
  }

  private isHeldByTeam(p: PlayerState, teamIdx: number): boolean {
    return p.team === teamIdx && this.carrierId === p.id;
  }

  private tick(dt: number): void {
    this.tickCount++;
    // 1) 停表阶段（进球庆祝、死球任意球等待、半场）
    if (this.restartTimerMs > 0) {
      this.restartTimerMs -= dt * 1000;
      this.celebrationRemainingMs = Math.max(0, this.restartTimerMs);
      // 庆祝期间球仍在物理运动（入网等），但不计时/无 AI 决策
      this.updateBallPhysics(dt, false);
      if (this.restartTimerMs <= 0) {
        this.restartTimerMs = 0;
        this.celebrationRemainingMs = 0;
        this.restartKind = null;
        this.pauseReason = null;
        this.placeForKickoff(this.kickoffTeam);
        this.emit({ type: 'kickoff', team: this.kickoffTeam, half: this.half });
        this.pushFeedback(`中圈重新开球：${this.teams[this.kickoffTeam].data.name}`, 'info');
      }
      return;
    }
    // 简化犯规的临时任意球：哨响停表，倒计时结束由被犯规方发球
    if (this.freeKick) {
      this.freeKick.untilMs -= dt * 1000;
      if (this.freeKick.untilMs <= 0) {
        const fk = this.freeKick;
        this.freeKick = null;
        this.pauseReason = null;
        this.ball.pos.x = fk.x;
        this.ball.pos.z = fk.z;
        this.ball.pos.y = BALL.radius;
        this.ball.vel.x = 0; this.ball.vel.y = 0; this.ball.vel.z = 0; this.ball.spin = 0;
        this.ball.sinceTouch = 0;
        const players = this.teams[fk.team].players.filter((p) => !isKeeper(p));
        let best: PlayerState | null = null;
        let bd = Infinity;
        for (const p of players) {
          const d = dist2(p.pos, fk);
          if (d < bd) { bd = d; best = p; }
        }
        // 对方防守者退开一点，给发球留出空间
        for (const o of this.teams[1 - fk.team].players) {
          if (isKeeper(o)) continue;
          const dd = dist2(o.pos, fk);
          if (dd < 0.16 && dd > 1e-4) {
            const away = norm2(sub2(o.pos, fk));
            o.pos.x += away.x * (0.16 - dd);
            o.pos.z += away.z * (0.16 - dd);
          }
        }
        if (best) {
          best.pos = { x: clamp(fk.x + attackDir(fk.team) * -0.055, -PLAYER_LIMITS.maxBoundX, PLAYER_LIMITS.maxBoundX), z: clamp(fk.z, -PLAYER_LIMITS.maxBoundZ, PLAYER_LIMITS.maxBoundZ) };
          best.vel = { x: 0, z: 0 };
          this.carrierId = best.id;
          this.carrierTeam = fk.team;
          this.setTouch(best, fk.team, 'loose');
          this.ball.lastTouchKind = 'loose';
          best.shieldMs = 450;
          this.lastTurnoverMs = this.halfClockMs;
          this.pushFeedback(`任意球 ${this.teams[fk.team].data.name} #${best.card.number} ${best.card.name} 发球`, 'info');
        }
      }
      return;
    }
    if (this.pauseReason !== null) return;

    // 2) 比赛时钟
    this.halfClockMs += dt * 1000;
    this.totalClockMs += dt * 1000;
    this.halfRemainingMs = Math.max(0, this.halfMs - this.halfClockMs);
    this.advanceTactics();
    this.runCoachAI();
    // 绝招冷却
    for (const p of this.allPlayers()) {
      if (p.skillCooldownMs > 0) p.skillCooldownMs = Math.max(0, p.skillCooldownMs - dt * 1000);
    }

    // 3) 半场/终场
    if (this.halfRemainingMs <= 0) {
      this.handleClockExpired();
      return;
    }

    // 5) 感知：球权、持球者归属
    this.updatePossessionState(dt);

    // 6) 每名球员的大脑（先全部思考，再一起写回，避免顺序偏差）
    this.runBrainsAndPhysics(dt);

    // 7) 球物理 + 事件
    this.updateBallPhysics(dt, true);

    // 8) 触球/抢断/扑救/射门结算
    this.resolveBallInteractions(dt);

    // 9) 进球检查（在物理与拦截之后）
    this.checkGoal();

    // 10) 统计控球时间（当前持球者在己方控球且比赛进行中）
    if (this.carrierId && this.carrierTeam >= 0) {
      const carrier = this.player(this.carrierId);
      if (carrier) {
        this.teams[carrier.team].possessionMs += dt * 1000;
        carrier.stats.possessionMs += dt * 1000;
      }
    } else if (this.pendingPass) {
      // 传球在途期间计入传球方控球时间（控球时间 = 持球 + 己方传球飞行）
      this.teams[this.pendingPass.team].possessionMs += dt * 1000;
    } else if (this.pendingShot) {
      // 射门/绝招在途期间仍计入射门方控球时间，直到进球、扑救或球权转换
      this.teams[this.pendingShot.team].possessionMs += dt * 1000;
    }
  }

  private handleClockExpired(): void {
    if (this.mode === 'practice') {
      // 自由练习不计时：回满剩余时间
      this.halfRemainingMs = this.halfMs;
      return;
    }
    if (this.half === 1) {
      if (!this.halfEndEmitted) {
        this.halfEndEmitted = true;
        this.stage = 'halfTime';
        this.pauseReason = 'halfTime';
        this.emit({ type: 'halfEnd', half: 1, score: [this.teams[0].score, this.teams[1].score] });
      }
    } else if (!this.fullTimeEmitted) {
      this.fullTimeEmitted = true;
      this.stage = 'fullTime';
      this.pauseReason = 'fullTime';
      for (const p of this.allPlayers()) {
        p.moveTarget = null;
      }
      const s0 = this.teams[0].score;
      const s1 = this.teams[1].score;
      this.emit({ type: 'fullTime', score: [s0, s1], winner: s0 === s1 ? null : s0 > s1 ? 0 : 1 });
    }
  }

  /** 感知与状态：球的持有判定（球在持球者可及范围内且无人抢走）。 */
  private updatePossessionState(_dt: number): void {
    if (this.carrierId) {
      const holder = this.player(this.carrierId);
      if (!holder) {
        this.carrierId = null; this.carrierTeam = -1;
      } else {
        const d = dist2(holder.pos, this.ball.pos);
        // 如果球因为物理/枪断离脚或已经飞走（传球/射门），清除持球状态
        const flying = this.ball.lastTouchKind !== 'dribble' && Math.hypot(this.ball.vel.x, this.ball.vel.z) > 1.45 && this.ball.sinceTouch > 0.1;
        if (d > 0.155 || flying) {
          // 交由 pendingPass/pendingShot 或 loose ball 处理
          this.carrierId = null;
          this.carrierTeam = -1;
        }
      }
    }
  }

  private runBrainsAndPhysics(dt: number): void {
    const outputs: { p: PlayerState; request: BrainOutputRequest | null; out: ReturnType<typeof think> }[] = [];
    for (let ti = 0; ti < 2; ti++) {
      const team = this.teams[ti];
      const tactic = TACTIC_BY_ID[team.tacticId].params;
      const opp = this.teams[1 - ti];
      const { phase, possession } = this.computePhaseAndPossession(ti);
      for (const p of team.players) {
        // 减少分配：开球前静置
        p.actionLockMs = Math.max(0, p.actionLockMs - dt * 1000);
        p.foulLockMs = Math.max(0, p.foulLockMs - dt * 1000);
        p.tackleCooldownMs = Math.max(0, p.tackleCooldownMs - dt * 1000);
        p.shieldMs = Math.max(0, p.shieldMs - dt * 1000);
        // 意图过期
        if (p.intent) {
          if (p.intent.type === 'pass' || p.intent.type === 'shoot' || p.intent.type === 'skill') {
            // 瞬时动作意图保留到被消费（最多 0.6s）
            p.intent.remainingMs -= dt * 1000;
            if (p.intent.remainingMs < -500) p.intent = null;
          } else {
            p.intent.remainingMs -= dt * 1000;
            if (p.intent.remainingMs <= 0) p.intent = null;
          }
        }
        // 绝招蓄力：到点则释放（若球权仍在脚下）
        if (p.pendingSkillId && p.pendingSkillRemainingMs > 0) {
          p.pendingSkillRemainingMs -= dt * 1000;
          if (p.pendingSkillRemainingMs <= 0) {
            const cast = this.launchSkill(p);
            if (cast) {
              p.pendingSkillId = null;
              // 意图消费掉
              if (p.intent?.type === 'skill') p.intent = null;
            } else {
              p.pendingSkillId = null;
            }
          }
        }
        // 处理领队绝招请求（仅当大脑请求为 skill 时）
        const goal: V2 = { x: ti === 0 ? CONTAINMENT.halfL : -CONTAINMENT.halfL, z: 0 };
        const own: V2 = { x: ti === 0 ? -CONTAINMENT.halfL : CONTAINMENT.halfL, z: 0 };
        const oppKeeper = opp.players.find((o) => isKeeper(o));
        const keeper = p;
        void keeper;
        const ctx: BrainContext = {
          me: p, mates: team.players, opponents: opp.players, ball: this.ball, team: ti, phase, tactic, formation: team.formation,
          rng: this.rng, clockMs: this.totalClockMs, sinceTurnoverMs: this.totalClockMs - this.turnoverToTotalMs(),
          possession, carrierId: this.carrierId, ballPred: { x: this.ball.pos.x + this.ball.vel.x * 0.16, z: this.ball.pos.z + this.ball.vel.z * 0.16 },
          oppGoal: goal, ownGoal: own, oppGoalX: goal.x, ownGoalX: own.x,
          oppKeeper: oppKeeper && !isKeeper(oppKeeper) ? undefined : oppKeeper,
          keeperReadNoise: p.keeperReadNoise,
          passTargetId: this.pendingPass && this.pendingPass.team === ti && this.pendingPass.toId === p.id ? this.pendingPass.toId : null,
          practice: this.mode === 'practice',
        };
        const out = think(ctx);
        applyBrainOutput(p, out);
        outputs.push({ p, request: out.request ? { kind: out.request } : null, out });
      }
    }
    // 写回后再处理动作请求与物理
    for (const { p, request } of outputs) {
      if (request) this.executeBrainRequest(p, request.kind);
      const tactic = TACTIC_BY_ID[this.teams[p.team].tacticId].params;
      const sprinting = !isKeeper(p) && (p.urgency > 0.8 || p.intent?.type === 'sprint' || (p.team === this.controlledTeam && tactic.pressIntensity > 1));
      // 实际冲刺也消耗体力；恢复/减速指令降低速度
      let speedMult = 1;
      if (p.intent?.type === 'slow') speedMult = 0.55;
      if (p.intent?.type === 'sprint') speedMult = 1.08;
      integratePlayer(p, dt, sprinting && p.moveTarget !== null && p.intent?.type !== 'slow', speedMult);
      // 体力
      if (sprinting && p.moveTarget !== null) p.stamina = Math.max(8, p.stamina - dt * (6.5 + 2.5 / Math.max(0.3, p.card.base.stamina / 100)));
      else p.stamina = Math.min(100, p.stamina + dt * (1.1 + 2.8 * (p.card.base.stamina / 100)));
      // 绝招能量：随时间缓充 + 持球/触球增加
      const holding = this.carrierId === p.id;
      const hasSig = p.card.signatureSkillId != null;
      p.energy = Math.min(100, p.energy + dt * (hasSig ? (holding ? 2.9 : 1.25) : 1.8));
    }
    // 球员之间的软碰撞分离（避免重叠），不改变速度太多
    this.resolvePlayerOverlap();
  }

  private turnoverToTotalMs(): number {
    return this.lastTurnoverMs;
  }

  private resolvePlayerOverlap(): void {
    const all = this.allPlayers();
    const minD = 0.072;
    for (let i = 0; i < all.length; i++) {
      for (let j = i + 1; j < all.length; j++) {
        const a = all[i], b = all[j];
        const dx = b.pos.x - a.pos.x, dz = b.pos.z - a.pos.z;
        const d = Math.hypot(dx, dz);
        if (d < minD && d > 1e-5) {
          const push = (minD - d) * 0.5;
          const nx = dx / d, nz = dz / d;
          // 门将/持球者被推得少，非持球者让位
          const aw = this.carrierId === a.id ? 0.25 : 1;
          const bw = this.carrierId === b.id ? 0.25 : 1;
          const sum = aw + bw;
          a.pos.x -= nx * push * 2 * (aw / sum); a.pos.z -= nz * push * 2 * (aw / sum);
          b.pos.x += nx * push * 2 * (bw / sum); b.pos.z += nz * push * 2 * (bw / sum);
        }
      }
    }
  }

  /** 处理大脑产生的动作请求（传球 / 射门 / 绝招）。仅持球者可执行。 */
  private executeBrainRequest(p: PlayerState, kind: 'pass' | 'shoot' | 'skill'): void {
    if (this.pauseReason !== null || this.stage !== 'playing') return;
    if (this.carrierId !== p.id) {
      // 无球时的请求不作动作；若意图是瞬时指令且无球，消费掉避免一直挂着（但大脑会把它当跑位意图，最多保留 0.5 秒）
      return;
    }
    if (p.actionLockMs > 0.02) return;
    if (kind === 'skill') {
      const skill = p.card.signatureSkillId ? SKILL_BY_ID[p.card.signatureSkillId] : null;
      if (!skill) return;
      const chk = this.checkSkillEligibility(p, skill);
      if (!chk.ok) return;
      p.intent = { type: 'skill', remainingMs: skill.castMs + 400, issuedAtMs: this.totalClockMs, refId: skill.id };
      p.pendingSkillId = skill.id;
      p.pendingSkillRemainingMs = skill.castMs;
      p.actionLockMs = Math.max(p.actionLockMs, skill.castMs);
      p.skillCooldownMs = skill.cooldownMs; // 冷却从起手开始计算
      p.energy = Math.max(0, p.energy - skill.energyCost);
      p.stats.skillUses++;
      this.teams[p.team].skillUses++;
      this.emit({ type: 'skillCast', playerId: p.id, team: p.team, skillId: skill.id });
      if (p.team === this.controlledTeam) this.pushFeedback(`#${p.card.number} ${p.card.name} 蓄力释放「${skill.name}」！`, 'good');
      return;
    }
    if (kind === 'shoot') {
      this.doShot(p, false);
      if (p.intent?.type === 'shoot') p.intent = null;
      return;
    }
    if (kind === 'pass') {
      this.doPass(p, p.intent?.type === 'pass');
      if (p.intent?.type === 'pass') p.intent = null;
    }
  }

  /** 普通射门：真实踢出，记录射门/射正，设置 pendingShot。 */
  private doShot(p: PlayerState, special: boolean, skill?: SkillDef): void {
    const dir = attackDir(p.team);
    const opp = this.teams[1 - p.team];
    const oppKeeper = opp.players.find((o) => isKeeper(o));
    const plan = computeShotPlan({
      me: p, opponents: opp.players, oppGoalX: dir * CONTAINMENT.halfL, oppKeeper, rng: this.rng, team: p.team,
    });
    // 朝方向踢出：球的初始位置略向前
    this.ball.pos.x = p.pos.x + plan.dir.x * 0.065;
    this.ball.pos.z = p.pos.z + plan.dir.z * 0.065;
    this.ball.pos.y = BALL.radius;
    // 射门准确性受距离与压迫影响，已经反映在 plan.dir 上
    this.ball.vel.x = plan.dir.x * plan.speed;
    this.ball.vel.z = plan.dir.z * plan.speed;
    this.ball.vel.y = plan.lift;
    this.ball.spin = 0;
    this.ball.keeperNoise = 0;
    p.shieldMs = 0;
    this.setTouch(p, p.team, 'shot');
    // 让球飞离持球者
    this.carrierId = null;
    this.carrierTeam = -1;
    // 射正：根据真实弹道到对方门线的预测
    const gx = dir * CONTAINMENT.halfL;
    const pred = predictBallAtX(this.ball, gx, 2.5);
    const onTarget = Number.isFinite(pred.t) && Math.abs(pred.z) < GOAL.halfWidth && pred.y < GOAL.height;
    p.stats.shots++;
    p.stats.shotsOnTarget += onTarget ? 1 : 0;
    this.teams[p.team].shots++;
    this.teams[p.team].shotsOnTarget += onTarget ? 1 : 0;
    this.pendingShot = { shooterId: p.id, team: p.team, regular: !special, onTarget };
    this.pendingPass = null;
    this.lastPasserId = null;
    this.emit({ type: 'shot', playerId: p.id, team: p.team, onTarget, x0: p.pos.x, z0: p.pos.z, targetX: gx, targetZ: pred.z, special });
    // 门将读球误差：对普通射门极小；对绝招由起脚瞬间的识破与否决定
    if (oppKeeper) {
      if (special && skill) {
        const reads = keeperReadsSkill(oppKeeper.card.base.reflexes / 100, oppKeeper.card.technical.positioning / 100, skill, this.rng);
        if (reads) {
          // 识破：仅轻微迟疑（仍可能被强弧线骗过）
          oppKeeper.keeperReadNoise = (this.rng() - 0.5) * 0.06;
        } else {
          // 被假弧线带偏：先朝直线落点移动
          const straightZ = (plan as unknown as { straightZ?: number }).straightZ;
          const predicted = Number.isFinite(pred.t) ? pred.z : plan.targetZ;
          oppKeeper.keeperReadNoise = (straightZ !== undefined ? straightZ - predicted : (this.rng() - 0.5) * 0.36);
          if (Math.abs(oppKeeper.keeperReadNoise) > 0.35) oppKeeper.keeperReadNoise = Math.sign(oppKeeper.keeperReadNoise) * 0.35;
        }
        // 稍稍不同反应延迟：绝招更难扑
        oppKeeper.actionLockMs = Math.max(oppKeeper.actionLockMs, reads ? 40 : 100);
      } else {
        const err = (this.rng() - 0.5) * 0.12 * (1 - oppKeeper.card.base.reflexes / 100);
        oppKeeper.keeperReadNoise = Number.isFinite(pred.t) ? err : 0.08;
        // 普通射门反应延迟：约 0.20–0.28 秒（反应属性越高越快）
        oppKeeper.reactUntilMs = this.totalClockMs + 200 + 80 * (1 - oppKeeper.card.base.reflexes / 100);
      }
    }
    p.actionLockMs = Math.max(p.actionLockMs, 230); // 随球摆腿后短暂收势
  }

  /** 绝招发射（由蓄力完成调用）：planSkillLaunch 规划真实弧线弹道，之后交给 GGOBall 物理。 */
  private launchSkill(p: PlayerState): boolean {
    if (this.carrierId !== p.id || this.stage !== 'playing' || this.pauseReason !== null) return false;
    const skill = p.card.signatureSkillId ? SKILL_BY_ID[p.card.signatureSkillId] : null;
    if (!skill) return false;
    const opp = this.teams[1 - p.team];
    const oppKeeper = opp.players.find((o) => isKeeper(o));
    const gx = attackDir(p.team) * CONTAINMENT.halfL;
    const plan = planSkillLaunch({
      ballPos: { x: p.pos.x, z: p.pos.z }, team: p.team, skill, keeperZ: oppKeeper?.pos.z ?? 0,
      shooting: p.card.technical.shooting / 100, rng: this.rng,
    });
    this.ball.pos.x = p.pos.x + Math.cos(angleTo(p.pos, v2(gx, 0))) * 0.07;
    this.ball.pos.z = p.pos.z + Math.sin(angleTo(p.pos, v2(gx, 0))) * 0.07;
    this.ball.pos.y = BALL.radius;
    this.ball.vel.x = plan.vel.x;
    this.ball.vel.y = plan.vel.y;
    this.ball.vel.z = plan.vel.z;
    this.ball.spin = plan.spin;
    this.setTouch(p, p.team, 'skill');
    this.carrierId = null;
    this.carrierTeam = -1;
    const onTarget = plan.onFrame;
    p.stats.shots++;
    p.stats.shotsOnTarget += onTarget ? 1 : 0;
    this.teams[p.team].shots++;
    this.teams[p.team].shotsOnTarget += onTarget ? 1 : 0;
    this.pendingShot = { shooterId: p.id, team: p.team, regular: false, onTarget };
    this.activeSkill = { playerId: p.id, team: p.team, skillId: skill.id, startedMs: this.totalClockMs };
    this.emit({ type: 'skillLaunch', playerId: p.id, team: p.team, skillId: skill.id, pos: { ...this.ball.pos }, goalX: gx, goalZ: plan.landingZ });
    this.emit({ type: 'shot', playerId: p.id, team: p.team, onTarget, x0: p.pos.x, z0: p.pos.z, targetX: gx, targetZ: plan.landingZ, special: true });
    // 门将识破与偏差：通过「真实弧线落点 vs 直线落点」的认知误差建模
    if (oppKeeper) {
      const reads = keeperReadsSkill(oppKeeper.card.base.reflexes / 100, oppKeeper.card.technical.positioning / 100, skill, this.rng);
      if (reads) {
        oppKeeper.keeperReadNoise = (this.rng() - 0.5) * 0.065;
        oppKeeper.actionLockMs = Math.max(oppKeeper.actionLockMs, 30);
        oppKeeper.reactUntilMs = this.totalClockMs + 110;
        this.pushFeedback(`${opp.data.name} 门将 #${oppKeeper.card.number} ${oppKeeper.card.name} 识破了弧线！`, 'warn');
      } else {
        // 门将按直线直觉飞行，误差幅度与弧线展开量挂钩（限定非无穷大）
        const delta = clamp(plan.straightZ - plan.landingZ, -0.5, 0.5);
        const lateRead = this.rng() < 0.42; // 有一半左右能在飞行中途反应过来
        oppKeeper.keeperReadNoise = lateRead ? delta * 0.35 : delta * (0.72 + 0.25 * this.rng());
        oppKeeper.actionLockMs = Math.max(oppKeeper.actionLockMs, lateRead ? 70 : 120);
        oppKeeper.reactUntilMs = this.totalClockMs + (lateRead ? 230 : 300);
        this.pushFeedback(`${opp.data.name} 门将 #${oppKeeper.card.number} ${oppKeeper.card.name} 被弧线晃开重心！`, 'good');
      }
    }
    if (p.team === this.controlledTeam) {
      this.pushFeedback(`「${skill.name}」出脚！弧线重炮直扑球门。`, 'good');
    }
    p.shieldMs = 0;
    p.actionLockMs = Math.max(p.actionLockMs, 180);
    return true;
  }

  /** 普通传球：把球踢向最佳接应点（领先量），并记录 pendingPass。 */
  private doPass(p: PlayerState, forced: boolean): void {
    const team = this.teams[p.team];
    const opp = this.teams[1 - p.team];
    const tactic = TACTIC_BY_ID[team.tacticId].params;
    const keeperMode = isKeeper(p);
    const options = evaluatePassOptions(p, team.players, opp.players, tactic, { force: forced, keeperMode });
    const best = options[0];
    if (!best) {
      if (forced) this.pushFeedback(`#${p.card.number} ${p.card.name} 找不到安全的传球点，继续控球`, 'warn');
      return;
    }
    // 低传球属性会带来少量瞄准误差
    const passing = p.card.technical.passing / 100;
    const sigma = (1 - passing) * 0.055 + best.distance * 0.012;
    const errAngle = (this.rng() + this.rng() - 1) * sigma;
    const baseDir = norm2(sub2(best.aim, p.pos));
    // 旋转误差
    const ca = Math.cos(errAngle), sa = Math.sin(errAngle);
    const dir = { x: baseDir.x * ca - baseDir.z * sa, z: baseDir.x * sa + baseDir.z * ca };
    // 球当前位置在脚前
    this.ball.pos.x = p.pos.x + dir.x * 0.062;
    this.ball.pos.z = p.pos.z + dir.z * 0.062;
    this.ball.pos.y = BALL.radius;
    // 传球以贴地为主，偶尔略抬避免被贴地脚挡
    this.ball.vel.x = dir.x * best.speed;
    this.ball.vel.z = dir.z * best.speed;
    this.ball.vel.y = best.distance > 0.9 ? 0.22 : 0.04;
    this.ball.spin = 0;
    this.ball.keeperNoise = undefined;
    this.setTouch(p, p.team, 'pass');
    this.carrierId = null;
    this.carrierTeam = -1;
    // 传球发起统计
    p.stats.passes++;
    team.passes++;
    this.pendingPass = { fromId: p.id, team: p.team, toId: best.targetId, startedMs: this.totalClockMs };
    this.pendingShot = null;
    this.lastPasserId = p.id;
    this.lastPassTeam = p.team;
    this.emit({ type: 'pass', fromId: p.id, team: p.team, toId: best.targetId, speed: best.speed });
    // 传球后收势
    p.actionLockMs = Math.max(p.actionLockMs, 150);
  }

  private updateBallPhysics(dt: number, resolveWallEvents: boolean): void {
    if (this.ball.lastTouchKind === 'dribble' || this.ball.lastTouchKind === 'loose') {
      // 持球期间：球被吸在脚下，由持球逻辑维护（不是物理飞行）
    }
    if (this.carrierId) {
      this.dribbleBallWithHolder(dt);
      return;
    }
    const events = stepBall(this.ball, dt);
    for (const e of events) {
      if (resolveWallEvents) {
        if (e.type === 'post' || e.type === 'crossbar') {
          this.emit({ type: 'post', x: e.pos?.x ?? this.ball.pos.x, z: e.pos?.z ?? this.ball.pos.z });
          this.pushFeedback(e.type === 'post' ? '砰！皮球击中门柱！' : '皮球砸在横梁上！', 'warn');
          if (this.pendingShot) this.pendingShot.onTarget = false;
        } else if (e.type === 'wall') {
          this.emit({ type: 'wall', x: e.pos?.x ?? this.ball.pos.x, z: e.pos?.z ?? this.ball.pos.z, speed: e.speed ?? 0 });
        } else if (e.type === 'netBack') {
          // 球在门内被网兜住：保持等待进球判定
        }
      }
    }
  }

  private dribbleBallWithHolder(dt: number): void {
    const p = this.player(this.carrierId!)!;
    // 持球期间也累计球在脚下的时间（供大脑判断是否已完成停球/可释放绝招/是否该出球）
    this.ball.sinceTouch += dt;
    // 球的运动跟随持球者：位于其朝向/移动方向的前方；球速度真实等于持球者速度（用于统计/物理）
    const speed = Math.hypot(p.vel.x, p.vel.z);
    const dir = speed > 0.05 ? { x: p.vel.x / speed, z: p.vel.z / speed } : { x: Math.cos(p.heading), z: Math.sin(p.heading) };
    this.ball.pos.x = p.pos.x + dir.x * 0.058;
    this.ball.pos.z = p.pos.z + dir.z * 0.058;
    this.ball.pos.y = BALL.radius;
    this.ball.vel.x = p.vel.x;
    this.ball.vel.z = p.vel.z;
    this.ball.vel.y = 0;
    this.ball.spin = 0;
    this.ball.keeperNoise = undefined;
    // 每帧刷新球归属标记，避免飞行检测误伤
    this.ball.lastTouchKind = 'dribble';
    this.ball.lastTouchId = p.id;
    this.ball.lastTouchTeam = p.team;
    this.carrierId = p.id;
  }

  /**
   * 触球与对抗结算：
   * - 无主球 / 传球飞行中的球：距离足够近的球员可以取得控球（接球），对手也可以拦截/断球；
   * - 高空球（y 过高）不会被简单脚下接住（除非在接球半径且高度低）；
   * - 防守者主动贴近持球者时按频率与能力尝试抢断（含犯规概率）；
   * - 门将扑救：靠近来球线路且在球高度可达范围内，按反应与站位概率接触扑救。
   */
  private resolveBallInteractions(dt: number): void {
    void dt;
    const b = this.ball;
    const speed = Math.hypot(b.vel.x, b.vel.z);
    const isFlying = this.carrierId === null && speed > 0.42 && b.sinceTouch < 4.5 && (b.lastTouchKind === 'pass' || b.lastTouchKind === 'shot' || b.lastTouchKind === 'skill' || b.lastTouchKind === 'deflect' || b.lastTouchKind === 'clear' || b.lastTouchKind === 'keeper');
    // 1) 门将扑救（对正在飞向本方球门的球）
    this.tryKeeperSaves();
    // 2) 无主球：任意速度下，附近可触及的球员都可能碰到球。
    //    - 高速飞行球：传给队友 → 接球；传给对手 → 拦截/折射；射门/绝招 → 门将扑救或防守折射；
    //    - 低速/已停下的球 → 最近的可触及球员直接取得控球（避免慢速传球变成无人问津的死球）。
    if (this.carrierId === null) {
      const touchRadius = b.pos.y <= 0.085 ? 0.074 : 0.045;
      let best: { p: PlayerState; d: number } | null = null;
      for (const p of this.allPlayers()) {
        if (p.actionLockMs > 180 || p.foulLockMs > 0) continue;
        // 自己刚踢出的球给一个极短的离脚保护，避免立即回吸
        if (p.id === b.lastTouchId && b.sinceTouch < 0.16) continue;
        // 绝招蓄力中的球员不参与无球拾取
        if (p.pendingSkillId) continue;
        const d = Math.hypot(p.pos.x - b.pos.x, p.pos.z - b.pos.z);
        const reachable = isKeeper(p) ? b.pos.y <= GOAL.height : b.pos.y <= 0.095;
        if (!reachable || d > touchRadius + (isKeeper(p) ? 0.03 : 0)) continue;
        if (!best || d < best.d) best = { p, d };
      }
      if (best) {
        const kind = b.lastTouchKind;
        const slow = speed < 0.5;
        if (slow && best.p === this.teams[0].players[0]) {
          // 慢球滚到门将脚边且无射门在途：门将直接没收
          if (!this.pendingShot) this.gainLooseBall(best.p, true);
        } else if (slow) {
          // 已慢下来的球：按球种结算（队友接传球 / 对手断传球 / 其他拿球）
          if (kind === 'pass') this.resolvePlayerBallTouch(best.p, false);
          else if (kind === 'dribble') {
            // 球刚被拨走（持球人失去控球权）→ 无主球
            this.gainLooseBall(best.p);
          } else if (kind === 'loose' || kind === 'deflect' || kind === 'clear' || kind === 'keeper') {
            this.gainLooseBall(best.p);
          } else {
            // 射门/绝招后减速停下的球 → 视为二点球
            this.pendingShot = null;
            this.activeSkill = null;
            this.gainLooseBall(best.p);
          }
        } else {
          this.resolvePlayerBallTouch(best.p, isFlying && kind !== 'loose');
        }
      }
    }
    // 4) 持球者护球与抢断尝试
    if (this.carrierId) {
      const holder = this.player(this.carrierId)!;
      const opp = this.teams[1 - holder.team];
      // 绝招蓄力期间不能被轻易打断（但可被犯规/丢球？这里：前摇期间不可抢断，确保绝招能踢出去）
      if (!holder.pendingSkillId && holder.shieldMs <= 0) {
        for (const o of opp.players) {
          if (o.actionLockMs > 0 || o.foulLockMs > 0 || o.tackleCooldownMs > 0) continue;
          const d = dist2(o.pos, holder.pos);
          if (d > (isKeeper(o) ? 0.085 : 0.082)) continue;
          // 只允许面向正确的防守者尝试；每个防守者按抢断属性与冷却周期性尝试
          const tactic = TACTIC_BY_ID[opp.tacticId].params;
          const staminaFactor = o.stamina < 30 ? 0.78 : 1;
          const intentBoost = o.intent?.type === 'tackle' ? 1.3 : 1;
          const pAttempt = (0.34 + 0.55 * (o.card.technical.tackling / 100) + 0.25 * (o.card.personality.traits.pressDrive - 0.85)) * staminaFactor * intentBoost * this.rng() / (isKeeper(o) ? 3.2 : 1) / 1;
          // 约每秒 3~4 次判定；成功率按属性差
          const attemptChance = clamp01(pAttempt * 0.085);
          if (this.rng() < attemptChance) {
            // 做出一次抢断尝试（记录）
            o.tackleCooldownMs = 520;
            const holderDribble = (holder.card.technical.dribbling / 100) * 0.62 + (holder.card.technical.control / 100) * 0.38;
            const tackleSkill = (o.card.technical.tackling / 100) * 0.58 + (o.card.base.strength / 100) * 0.22 + (o.card.base.agility / 100) * 0.2;
            const holderStrength = (holder.card.base.strength / 100) * 0.16;
            const aggression = tactic.tackleAggression * intentBoost;
            const foulThreshold = this.foulsEnabled ? clamp(0.075 * aggression + (0.18 - 0.05 * (o.card.technical.tackling / 100)), 0.04, 0.24) : 0;
            const winChance = clamp(tackleSkill * 0.9 + 0.18 - holderDribble * 0.48 + (o.intent?.type === 'tackle' ? 0.16 : 0) - holderStrength * 0.3, 0.1, 0.82);
            o.stats.tackles++;
            opp.tackles++;
            if (this.rng() < foulThreshold && !holder.pendingSkillId) {
              // 简化鲁莽犯规：哨响，短暂停表，被犯规方在犯规地点发球（不判牌/点球）
              this.emit({ type: 'tackle', tacklerId: o.id, victimId: holder.id, team: o.team, won: false });
              this.emit({ type: 'foul', offenderId: o.id, victimId: holder.id, team: o.team, x: holder.pos.x, z: holder.pos.z });
              o.foulLockMs = 1100;
              holder.foulLockMs = 260;
              holder.shieldMs = 0;
              this.freeKick = {
                team: holder.team, x: clamp(holder.pos.x, -CONTAINMENT.halfL + 0.12, CONTAINMENT.halfL - 0.12),
                z: clamp(holder.pos.z, -(CONTAINMENT.halfW - 0.12), CONTAINMENT.halfW - 0.12), untilMs: 650,
              };
              this.pauseReason = 'foul';
              this.carrierId = null;
              this.carrierTeam = -1;
              this.pushFeedback(`哨响！${opp.data.name} #${o.card.number} ${o.card.name} 鲁莽抢断放倒 ${holder.card.name}，判${this.teams[holder.team].data.name}任意球`, 'warn');
              return;
            }
            const won = this.rng() < winChance;
            this.emit({ type: 'tackle', tacklerId: o.id, victimId: holder.id, team: o.team, won });
            if (won) {
              o.stats.tacklesWon++;
              opp.tacklesWon++;
              // 夺走球权：犯规成功者持球/或球被捅开
              const poke = this.rng() < 0.32;
              holder.shieldMs = 0;
              this.setTouch(o, o.team, 'loose');
              if (poke) {
                // 捅球：球弹出到两人斜侧，无主球
                this.carrierId = null;
                this.carrierTeam = -1;
                b.lastTouchKind = 'loose';
                this.ball.pos.x = holder.pos.x + (this.rng() - 0.5) * 0.1;
                this.ball.pos.z = holder.pos.z + (this.rng() - 0.5) * 0.1;
                this.ball.pos.y = BALL.radius;
                b.vel.x = (o.team === 0 ? 1 : -1) * (0.2 + 0.3 * this.rng());
                b.vel.z = (this.rng() - 0.5) * 0.7;
                b.vel.y = 0.05;
                b.sinceTouch = 0;
                this.lastTurnoverMs = this.halfClockMs;
              } else {
                o.pos.x += (holder.pos.x - o.pos.x) * 0.22;
                o.pos.z += (holder.pos.z - o.pos.z) * 0.22;
                this.carrierId = o.id;
                this.carrierTeam = o.team;
                o.shieldMs = 380;
                b.lastTouchKind = 'dribble';
                b.vel.x = 0; b.vel.z = 0; b.vel.y = 0;
                this.lastTurnoverMs = this.halfClockMs;
                o.tackleCooldownMs = 900;
                if (this.pendingPass && this.pendingPass.team !== o.team) this.failPass(null);
                this.pendingShot = null;
                holder.actionLockMs = Math.max(holder.actionLockMs, 170);
                holder.tackleCooldownMs = 300;
                // 被断球者短暂失衡
              }
              if (o.team === this.controlledTeam) this.pushFeedback(`抢断成功！#${o.card.number} ${o.card.name} 从${holder.card.name}脚下夺回球权！`, 'good');
              return;
            } else {
              // 抢断失败但未犯规：持球者继续/略微踉跄
              holder.actionLockMs = Math.max(holder.actionLockMs, 90);
              holder.shieldMs = Math.max(holder.shieldMs, 240);
              o.tackleCooldownMs = 760;
            }
          }
        }
      }
    }
  }

  /** 飞行球被非触球者碰到：根据球种判定接球（队友接传球）、拦截（对手断传球）、扑救（门将）或折射。 */
  private resolvePlayerBallTouch(p: PlayerState, wasFlying: boolean): void {
    const b = this.ball;
    const speed = Math.hypot(b.vel.x, b.vel.z);
    const isKeeperTouch = isKeeper(p) && b.pos.y <= GOAL.height;
    const kind = b.lastTouchKind;
    const lastTeam = b.lastTouchTeam;
    const lastId = b.lastTouchId;
    void wasFlying;
    // --- 门将扑救 / 接球 ---
    if (isKeeperTouch) {
      const wasShot = (kind === 'shot' || kind === 'skill') && lastTeam !== p.team;
      if (wasShot && this.pendingShot && this.pendingShot.team !== p.team) {
        this.saveByKeeper(p, kind === 'skill');
        return;
      }
      // 传中/传球被门将破坏：门将没收或扑出
      if (this.rng() < 0.6) {
        this.setTouch(p, p.team, 'loose');
        this.gainLooseBall(p, true);
      } else {
        // 击出
        const dir = attackDir(p.team);
        b.vel.x = dir * (0.7 + this.rng() * 0.7);
        b.vel.z = (this.rng() - 0.5) * 1.2;
        b.vel.y = 0.35;
        b.lastTouchKind = 'deflect';
        b.lastTouchTeam = p.team;
        b.lastTouchId = p.id;
        b.sinceTouch = 0;
        this.emit({ type: 'hit', x: b.pos.x, z: b.pos.z, strength: 0.6, kind: 'deflect' });
      }
      return;
    }
    // --- 同队接球（传球完成 / 射门折射后队友补到）---
    if (lastTeam === p.team) {
      if (kind === 'pass' || kind === 'shot' || kind === 'skill' || kind === 'deflect') {
        // 传球完成：接球人获得控球；射门/绝招后队友触到一般是折射，不直接获得控球
        if (kind === 'pass') {
          const control = p.card.technical.control / 100;
          // 球速过高时可能停球失误（弹开）
          if (speed > 2.35 && this.rng() > 0.55 + 0.4 * control) {
            this.deflectBall(p, speed);
            return;
          }
          this.gainFromPassTouch(p);
          return;
        }
        // 射门/绝招撞到队友：折射
        if (this.rng() < 0.5) {
          this.deflectBall(p, speed);
        }
      }
      return;
    }
    // --- 对手碰球：拦截传球 / 折射射门 ---
    if (kind === 'shot' || kind === 'skill') {
      // 非门将的防守球员：小概率用身体/腿挡出（折射），绝招球更粗壮更难挡
      const isSkill = kind === 'skill';
      const activeSkillDef = isSkill && this.activeSkill ? SKILL_BY_ID[this.activeSkill.skillId] : null;
      const blockP = isSkill ? 0.2 * (1 - 0.5 * clamp((activeSkillDef?.power ?? 0.8) - 0.5, 0.2, 1)) : 0.42;
      if (this.rng() < blockP && b.pos.y < 0.1) {
        this.emit({ type: 'hit', x: b.pos.x, z: b.pos.z, strength: speed / 4, kind: 'deflect' });
        this.deflectBall(p, speed);
        if (this.pendingShot) this.pendingShot.blocked = true;
      }
      return;
    }
    if (kind === 'pass') {
      // 对手断传球：成功概率由拦截/位置感/控球 vs 传球速度决定
      const interceptSkill = (p.card.technical.interception / 100) * 0.55 + (p.card.technical.positioning / 100) * 0.25 + (p.card.base.agility / 100) * 0.2;
      const catchP = clamp(0.12 + 0.36 * interceptSkill + (speed < 1.7 ? 0.16 : 0) - speed * 0.04, 0.05, 0.6);
      if (this.rng() < catchP) {
        // 成功拦截
        p.stats.interceptions++;
        this.teams[p.team].interceptions++;
        this.gainFromInterception(p);
      } else {
        // 碰到但没拿稳/折射
        this.deflectBall(p, speed);
      }
      return;
    }
    // 其他无主/解围球碰到：随机取得或弹开
    if (this.rng() < 0.45) this.gainLooseBall(p, true);
    else this.deflectBall(p, speed);
    void lastId;
  }

  private deflectBall(p: PlayerState, speed: number): void {
    const b = this.ball;
    const n = new V2Helper(p.pos.x, b.pos.x, p.pos.z, b.pos.z);
    // 简单折射：朝远离来球方向弹出，附带原球速的 45%
    let dx = b.pos.x - p.pos.x, dz = b.pos.z - p.pos.z;
    if (Math.hypot(dx, dz) < 1e-4) { dx = (this.rng() - 0.5); dz = (this.rng() - 0.5); }
    const dl = Math.hypot(dx, dz) || 1;
    const out = Math.max(0.45, Math.min(speed * 0.45, 1.5)) * (0.65 + 0.35 * this.rng());
    b.vel.x = (dx / dl) * out + (this.rng() - 0.5) * 0.5;
    b.vel.z = (dz / dl) * out + (this.rng() - 0.5) * 0.5;
    b.vel.y = Math.max(b.vel.y, 0.12 + this.rng() * 0.2);
    b.spin *= 0.2;
    b.lastTouchId = p.id;
    b.lastTouchTeam = p.team;
    b.lastTouchKind = 'deflect';
    b.sinceTouch = 0;
    b.keeperNoise = undefined;
    p.stats.touches++;
    p.actionLockMs = Math.max(p.actionLockMs, 90);
    // 若那是传球：记失败（若随后的队友拿到则是被碰，仍算失败）
    if (this.pendingPass && this.pendingPass.team !== p.team) {
      this.failPass(p.id);
    }
    void n;
  }

  private gainFromPassTouch(p: PlayerState): void {
    this.ball.vel.x = 0; this.ball.vel.z = 0; this.ball.vel.y = 0; this.ball.spin = 0;
    this.setTouch(p, p.team, 'dribble');
    this.carrierId = p.id;
    this.carrierTeam = p.team;
    this.ball.lastTouchKind = 'dribble';
    p.shieldMs = 320;
    p.energy = Math.min(100, p.energy + 3);
    if (this.pendingPass && this.pendingPass.team === p.team) {
      // 传球完成！接球者可为发出者本人（回做）
      this.teams[p.team].passesCompleted++;
      p.stats.touches++;
      const passer = this.player(this.pendingPass.fromId);
      if (passer) passer.stats.passesCompleted++;
      this.emit({ type: 'passComplete', fromId: this.pendingPass.fromId, toId: p.id, team: p.team });
      if (this.pendingPass.fromId !== p.id) this.lastPasserId = this.pendingPass.fromId;
      this.pendingPass = null;
    }
  }

  private gainFromInterception(p: PlayerState): void {
    this.ball.vel.x = 0; this.ball.vel.z = 0; this.ball.vel.y = 0; this.ball.spin = 0;
    this.setTouch(p, p.team, 'dribble');
    this.carrierId = p.id;
    this.carrierTeam = p.team;
    this.ball.lastTouchKind = 'dribble';
    p.shieldMs = 360;
    p.energy = Math.min(100, p.energy + 6);
    if (this.pendingPass && this.pendingPass.team !== p.team) {
      this.failPass(p.id);
      this.emit({ type: 'intercept', interceptorId: p.id, fromId: this.lastPasserId ?? '', team: p.team });
      if (p.team === this.controlledTeam) this.pushFeedback(`漂亮的拦截！#${p.card.number} ${p.card.name} 读懂了传球线路`, 'good');
    }
    this.pendingShot = null;
  }

  private gainLooseBall(p: PlayerState, fromKeeper?: boolean): void {
    this.ball.vel.x = 0; this.ball.vel.z = 0; this.ball.vel.y = 0; this.ball.spin = 0;
    this.setTouch(p, p.team, 'dribble');
    this.carrierId = p.id;
    this.carrierTeam = p.team;
    this.ball.lastTouchKind = 'dribble';
    p.shieldMs = 300;
    p.energy = Math.min(100, p.energy + 2);
    if (this.pendingPass && this.pendingPass.team === p.team) {
      // 传球被门将/防守碰了但队友最终拿到：仍视为传球成功？按规则定义「被对手碰过则传球失败」，
      // 但门将击出后队友抢到二点不算原传球成功。pendingPass 在对手触球时已失败清除。
    } else if (this.pendingPass && this.pendingPass.team !== p.team) {
      // 门将没收传球等
      this.failPass(p.id);
    }
    this.pendingShot = null;
    void fromKeeper;
  }

  private failPass(byOpponentId: string | null): void {
    if (!this.pendingPass) return;
    const pp = this.pendingPass;
    this.pendingPass = null;
    this.emit({ type: 'passLost', fromId: pp.fromId, team: pp.team, interceptorId: byOpponentId ?? undefined });
    if (pp.team === this.controlledTeam) this.pushFeedback(`传球被断：${this.player(pp.fromId)?.card.name ?? ''} 的传球被${byOpponentId ? `#${this.player(byOpponentId)?.card.number} ${this.player(byOpponentId)?.card.name}` : '对手'}破坏`, 'warn');
  }

  /** 门将扑救判定：接触点在球高度可达，概率由反应、选位、球速、绝招识破偏差决定。 */
  private tryKeeperSaves(): void {
    const b = this.ball;
    if (this.carrierId !== null) return;
    const kind = b.lastTouchKind;
    if (kind !== 'shot' && kind !== 'skill') return;
    const shot = this.pendingShot;
    if (!shot) return;
    if (shot.blocked) return;
    const defTeam = 1 - shot.team;
    const keeper = this.teams[defTeam].players.find((p) => isKeeper(p));
    if (!keeper) return;
    if (keeper.actionLockMs > 260) return;
    const dir = attackDir(shot.team); // 射门方进攻方向
    const ownX = -dir * CONTAINMENT.halfL;
    // 只处理球已进入门将可及范围（距门线 < 0.28m）且朝本方门线飞行
    const distLine = Math.abs(ownX - b.pos.x);
    if (b.vel.x * dir < 0) return; // 球未朝球门飞行
    if (distLine > 0.24 && Math.hypot(keeper.pos.x - b.pos.x, keeper.pos.z - b.pos.z) > 0.075) return;
    // 当球到门将身体附近（命中判定）
    const dz = Math.abs(keeper.pos.z - b.pos.z);
    const dy = Math.abs(b.pos.y - (GOAL.height * 0.5)); // 门将扑救覆盖高度约 0..0.16 + 臂展
    const dx = distLine;
    // 门将横移速度（真实速度已在物理中移动，这里只算身体接触范围）
    // 门将可覆盖范围随反应与站位属性略增；扑救范围约 ±0.085m 双臂
    const reach = 0.045 + 0.02 * (keeper.card.base.reflexes / 100) + 0.012 * (keeper.card.base.agility / 100) + 0.006;
    if (dz < reach && dy < 0.11 && dx < 0.085) {
      // 接触了：决定是稳稳没收还是扑出
      const speed = Math.hypot(b.vel.x, b.vel.z);
      const isSkill = kind === 'skill';
      // 扑救成功率：把握度决定要不要扑出；球速高/绝招更易脱手
      const secure = clamp(0.62 - speed * 0.06 - (isSkill ? 0.22 : 0) + 0.25 * (keeper.card.technical.control / 100) + 0.1 * (keeper.card.base.reflexes / 100), 0.08, 0.9);
      this.saveByKeeper(keeper, isSkill, secure);
    }
  }

  /** 记录一次扑救：把球挡出或没收。 */
  private saveByKeeper(keeper: PlayerState, skill: boolean, secureRoll?: number): void {
    const b = this.ball;
    const shot = this.pendingShot;
    keeper.stats.saves++;
    this.teams[keeper.team].saves++;
    this.emit({ type: 'save', keeperId: keeper.id, team: keeper.team, skill });
    this.pushFeedback(`${this.teams[keeper.team].data.name} 门将 #${keeper.card.number} ${keeper.card.name} 扑出了${skill ? '绝招重炮' : '射门'}！`, keeper.team === this.opponent.index ? 'warn' : 'good');
    // 球被挡出：反弹回场内，或直接没收
    const dir = attackDir(shot?.team ?? (1 - keeper.team));
    // dir 是射门方进攻方向；门将把球往回场内打即朝 -dir? 不，场内是朝 dir 的反向
    const r = secureRoll ?? this.rng();
    if (this.pendingPass || true) this.pendingPass = null;
    this.pendingShot = null;
    if (r > 0.55) {
      // 没收：门将获得控球
      b.vel.x = 0; b.vel.z = 0; b.vel.y = 0; b.spin = 0;
      this.setTouch(keeper, keeper.team, 'dribble');
      this.carrierId = keeper.id;
      this.carrierTeam = keeper.team;
      b.lastTouchKind = 'dribble';
      keeper.shieldMs = 450;
      this.lastTurnoverMs = this.halfClockMs;
    } else {
      // 扑出：球弹向场内斜侧，可能被进攻者补射
      const back = -dir * (0.65 + 0.9 * this.rng());
      b.vel.x = back;
      b.vel.z = (keeper.pos.z >= 0 ? -1 : 1) * (0.35 + 0.85 * this.rng());
      b.vel.y = 0.22 + 0.25 * this.rng();
      b.spin = 0;
      b.lastTouchId = keeper.id;
      b.lastTouchTeam = keeper.team;
      b.lastTouchKind = 'deflect';
      b.sinceTouch = 0;
      keeper.stats.touches++;
      keeper.actionLockMs = Math.max(keeper.actionLockMs, 220);
      b.keeperNoise = undefined;
      this.carrierId = null;
      this.carrierTeam = -1;
      // 扑救后球仍在场内，可能补射
    }
    this.activeSkill = null;
  }

  /** 进球判定：球完全越过门线、在门框内、低于横梁即得分。 */
  private checkGoal(): void {
    if (this.restartTimerMs > 0 || this.stage !== 'playing') return;
    const scorer = crossingGoalLine(this.ball);
    if (scorer === null) return;
    // 只有球从场内朝球门方向进入才算（门内反弹后已经判过，无需再判）
    const scoringTeam = scorer; // 0 主队攻 +x；1 客队攻 -x（与 crossingGoalLine 约定一致）
    const team = this.teams[scoringTeam];
    // 避免同一球重复判分：立即进入庆祝停表
    team.score++;
    let shooterId = this.ball.lastTouchId;
    let ownGoal = false;
    if (!shooterId || this.player(shooterId)?.team !== scoringTeam) {
      // 折射/乌龙：记给本队射门者（若有 pendingShot），否则记对方最后触球者乌龙
      ownGoal = true;
      shooterId = this.ball.lastTouchId;
    }
    const shooter = shooterId ? this.player(shooterId) ?? null : null;
    const assist = !ownGoal && shooter && this.lastPasserId && this.lastPassTeam === scoringTeam && this.lastPasserId !== shooter.id ? this.lastPasserId : null;
    if (!ownGoal && shooter) shooter.stats.goals++;
    const ev = this.emit({
      type: 'goal', team: scoringTeam, scorerId: ownGoal ? null : shooterId, assistId: assist, ownGoal,
      score: [this.teams[0].score, this.teams[1].score], x: this.ball.pos.x, z: this.ball.pos.z,
    });
    void ev;
    if (this.mode === 'practice') {
      this.pushFeedback(`进球！${ownGoal ? '乌龙球' : `#${shooter?.card.number} ${shooter?.card.name}`}！练习模式继续自由对抗`, 'good');
      // 自由练习：进球后稍作庆祝，然后中圈开球继续（不计时）
      this.restartKind = 'goal';
      this.restartTimerMs = 1900;
      this.celebrationRemainingMs = 1900;
      this.kickoffTeam = this.opponent.index;
      this.pauseReason = 'goal';
      this.pendingPass = null;
      this.pendingShot = null;
      return;
    }
    this.pushFeedback(
      `进球！${team.data.name}${ownGoal ? '（对方乌龙）' : ` #${shooter?.card.number} ${shooter?.card.name}`}${assist ? `（${this.player(assist)?.card.name} 助攻）` : ''}，比分 ${this.teams[0].score} : ${this.teams[1].score}！`,
      scoringTeam === this.controlledTeam ? 'good' : 'warn',
    );
    this.restartKind = 'goal';
    this.restartTimerMs = 2350;
    this.celebrationRemainingMs = 2350;
    this.kickoffTeam = 1 - scoringTeam;
    this.pauseReason = 'goal';
    this.pendingPass = null;
    this.pendingShot = null;
    this.activeSkill = null;
  }

  // -------------------------------------------------------------------------
  //  视图辅助与结算
  // -------------------------------------------------------------------------

  tacticFor(teamIndex: number): TacticDef {
    const t = this.teams[teamIndex];
    return TACTIC_BY_ID[t.tacticId] ?? TACTICS[0];
  }

  /** 给 UI 的轻量快照（不暴露可变内部对象）。 */
  info(): TacticalInfo {
    return {
      teamIndex: this.controlledTeam,
      tacticId: this.teams[this.controlledTeam].tacticId,
      untilMs: this.teams[this.controlledTeam].tacticUntilMs,
      formationId: this.teams[this.controlledTeam].formation.id,
      score: [this.teams[0].score, this.teams[1].score],
      half: this.half,
      clockMs: this.totalClockMs,
    };
  }

  summary(): MatchSummary {
    const T = this.teams;
    const ps: Record<string, PlayerMatchSummary> = {};
    for (const p of this.allPlayers()) {
      const s = p.stats;
      // 球员评分（6.0 起）：进球/助攻/扑救/抢断/传球/射门等贡献加权，用于赛后表现展示
      let rating = 6.0;
      rating += s.goals * 1.5 + s.shotsOnTarget * 0.18 + s.shots * 0.05 + s.passesCompleted * 0.12 + s.tacklesWon * 0.35 + s.interceptions * 0.28 + s.saves * 0.4 + s.skillUses * 0.12;
      rating -= Math.max(0, s.shots - s.shotsOnTarget) * 0.1;
      ps[p.id] = {
        id: p.id, name: p.card.name, number: p.card.number, team: p.team, position: p.slot.label,
        goals: s.goals, shots: s.shots, shotsOnTarget: s.shotsOnTarget, passes: s.passes, passesCompleted: s.passesCompleted,
        tackles: s.tackles, tacklesWon: s.tacklesWon, interceptions: s.interceptions, saves: s.saves, skillUses: s.skillUses,
        touches: s.touches, distance: s.distance, rating: Math.min(10, Math.max(3.5, Number(rating.toFixed(1)))),
      };
    }
    return {
      score: [T[0].score, T[1].score],
      winner: T[0].score === T[1].score ? null : T[0].score > T[1].score ? 0 : 1,
      possessionMs: [T[0].possessionMs, T[1].possessionMs],
      shots: [T[0].shots, T[1].shots],
      shotsOnTarget: [T[0].shotsOnTarget, T[1].shotsOnTarget],
      passes: [T[0].passes, T[1].passes],
      passesCompleted: [T[0].passesCompleted, T[1].passesCompleted],
      tackles: [T[0].tackles, T[1].tackles],
      tacklesWon: [T[0].tacklesWon, T[1].tacklesWon],
      interceptions: [T[0].interceptions, T[1].interceptions],
      saves: [T[0].saves, T[1].saves],
      skillUses: [T[0].skillUses, T[1].skillUses],
      playerStats: ps,
    };
  }
}

// --- 内部小工具 ---
function I_AM_INFINITY(ms: number): boolean {
  return !Number.isFinite(ms);
}
interface BrainOutputRequest {
  kind: 'pass' | 'shoot' | 'skill';
}
class V2Helper {
  constructor(public ax: number, public bx: number, public az: number, public bz: number) {
    void ax; void bx; void az; void bz;
  }
}

// 给 PlayerState 补充两个小辅助（通过原型方法而非修改类型，仅匹配调用）
declare module './player' {
  interface PlayerState {
    /** 朝向对方球门的角度（用于绝招从脚前起脚） */
    angleToGoal?: () => number;
  }
}
