import './styles.css';
import { Match } from './sim/match';
import { TEAM_BY_ID } from './config/teams';
import { TACTICS, TACTIC_COMMANDS, TACTIC_BY_ID } from './config/tactics';
import { FORMATIONS } from './config/formations';
import { SKILL_BY_ID } from './config/skills';
import type { CommandType, TacticId } from './config/types';
import { GGOView } from './render/GGOView';
import { unlockAudio, setAudioMuted, isAudioMuted, audioAvailable, playSfx } from './render/SoundFX';
import { defaultSetupState, renderSetup, type SetupState } from './ui/DeploymentScreen';
import {
  buildGameShellHtml, hideGoalBanner, hidePauseOverlay, hideReport, renderPauseOverlay, renderReport, resetFeedTracking,
  updateFeed, updateMarkers, updateRosterRows, updateScoreboard, updateTacticsAndIntel, renderSelectedCard, renderPostMatchCardNote,
  showGoalBanner,
} from './ui/Hud';

/**
 * 应用入口 / 总装配：
 * - 管理两个屏幕：赛前部署（SetupScreen）与 3D 比赛（GGOView + HUD）
 * - 真实时间 rAF 驱动 `match.step(dt)` 固定步长引擎，同时手动推进暂停/中场按钮的交互循环
 * - 键盘、鼠标点选/拖拽、指令面板、战术面板、阵型切换、绝招按钮都汇入 Match 的领队 API
 * - 所有比赛规则判定在 `src/sim`，本文件只做输入映射与展示编排
 */

const app = document.getElementById('app');
if (!app) throw new Error('未找到 #app 根元素');

type ScreenState = 'setup' | 'game';

interface Runtime {
  screen: ScreenState;
  setup: SetupState;
  setupRoot: HTMLElement;
  gameRoot: HTMLElement;
  match: Match | null;
  view: GGOView | null;
  selectedId: string | null;
  paused: boolean;
  userPaused: boolean;
  lastScore: [number, number];
  raf: number;
  lastFrame: number;
  attachedMatch: Match | null;
  /** 是否在测试/无 WebGL 时降级 */
  webglError: string | null;
  lastErrorToastAt: number;
  lastGoalBannerAt: number;
}

// 预热可复用的 DOM 结构：setupRoot 与 gameRoot 一次创建后常驻，切换只加 hidden
const setupRoot = document.createElement('div');
setupRoot.className = 'screen setup-screen';
const gameRoot = document.createElement('div');
gameRoot.className = 'game-shell hidden';
app.append(setupRoot, gameRoot);

const initialSetup = defaultSetupState();
const state: Runtime = {
  screen: 'setup', setup: initialSetup, setupRoot, gameRoot, match: null, view: null, selectedId: null, paused: false, userPaused: false,
  lastScore: [0, 0], raf: 0, lastFrame: 0, attachedMatch: null, webglError: null, lastErrorToastAt: 0, lastGoalBannerAt: 0,
};

// 会话持久化：localStorage 保存最近一次的部署配置与可选的"自动演示"开关（失败不影响运行）
const STORAGE_KEY = 'ggo-stage1-setup-v1';
try {
  const saved = localStorage.getItem(STORAGE_KEY);
  if (saved) {
    const parsed = JSON.parse(saved) as Partial<SetupState>;
  if (parsed && typeof parsed === 'object') {
      state.setup = { ...initialSetup, ...parsed };
      if (!TEAM_BY_ID[state.setup.homeTeamId]) state.setup.homeTeamId = initialSetup.homeTeamId;
      if (!TEAM_BY_ID[state.setup.awayTeamId]) state.setup.awayTeamId = initialSetup.awayTeamId;
      if (state.setup.homeTeamId === state.setup.awayTeamId) state.setup = initialSetup;
      state.setup.formationByTeam = { ...initialSetup.formationByTeam, ...(parsed.formationByTeam ?? {}) };
      state.setup.rosterByTeam = { ...initialSetup.rosterByTeam, ...(parsed.rosterByTeam ?? {}) };
      for (const tid of ['ember', 'aurora']) {
        const arr = state.setup.rosterByTeam[tid];
        if (!Array.isArray(arr) || arr.length !== 5) state.setup.rosterByTeam[tid] = initialSetup.rosterByTeam[tid];
      }
    }
  }
} catch { /* 忽略 */ }
// 可选 URL 参数：?halfMs=15000 用于演示/自动化验收缩短半场（不改变规则，仅改时长）
try {
  const qp = new URLSearchParams(window.location.search);
  const hm = Number(qp.get('halfMs'));
  if (Number.isFinite(hm) && hm >= 5000 && hm <= 300_000) state.setup.halfMs = hm;
} catch { /* 忽略 */ }
function saveSetup(): void {
  try { localStorage.setItem(STORAGE_KEY, JSON.stringify(state.setup)); } catch { /* 忽略 */ }
}

function snd(kind: Parameters<typeof playSfx>[0]): void {
  if (state.screen !== 'game' && state.match) return;
  if (audioAvailable()) playSfx(kind);
}

function showSetup(): void {
  state.screen = 'setup';
  state.paused = true;
  if (state.view) {
    try { state.view.dispose(); } catch { /* 忽略 */ }
    state.view = null;
    state.attachedMatch = null;
  }
  gameRoot.classList.add('hidden');
  setupRoot.classList.remove('hidden');
  renderSetup(setupRoot, state.setup, (next) => startMatch(next));
  requestAnimationFrame(() => setupRoot.querySelector<HTMLElement>('[data-testid="start-match"]')?.focus());
}

function startMatch(setupState: SetupState): void {
  state.setup = setupState;
  saveSetup();
  unlockAudio();
  try {
    const options = setupFromState(setupState);
    const match = new Match(options);
    state.match = match;
    state.selectedId = null;
    state.paused = false;
    state.userPaused = false;
    state.lastScore = [0, 0];
    state.attachedMatch = null;
    state.lastGoalBannerAt = 0;
    hidePauseOverlay();
    hideReport();
    hideGoalBanner();
    resetFeedTracking();
    renderPostMatchCardNote(match);
  state.screen = 'game';
  if (state.view) {
    try { state.view.dispose(); } catch { /* 忽略 */ }
    state.view = null;
    state.attachedMatch = null;
  }
  setupRoot.classList.add('hidden');
    gameRoot.classList.remove('hidden');
    gameRoot.innerHTML = buildGameShellHtml(match);
    bindGameEvents(match);
    requestAnimationFrame(() => {
      try {
        if (!state.view) state.view = new GGOView(document.getElementById('stage') as HTMLCanvasElement);
        if (state.match !== match) return;
        attachMatchToView(match);
        lastFrameUiUpgrade(match);
      } catch (err) {
        onWebglFail(err);
      }
    });
  } catch (err) {
    console.error(err);
    showFatal(err);
  }
}

function setupFromState(s: SetupState) {
  // 延迟 import 避免循环；实际为纯函数
  const opts = makeOptions(s);
  return opts;
}
import { setupToMatchOptions } from './ui/DeploymentScreen';
function makeOptions(s: SetupState) { return setupToMatchOptions(s); }

function attachMatchToView(match: Match): void {
  if (!state.view) return;
  state.view.attachMatch(match);
  state.view.selectedId = null;
  state.attachedMatch = match;
  resetFeedTracking();
  state.lastFrame = performance.now();
  // 让场景先渲染一帧点亮
  state.view.update(match, 1 / 60);
  state.view.composer.render();
}

function lastFrameUiUpgrade(_match: Match): void {
  // 预留钩子：首帧后给画布聚焦
  const c = document.getElementById('stage');
  if (c) c.focus({ preventScroll: true });
}

function onWebglFail(err: unknown): void {
  console.error(err);
  state.webglError = String(err);
  const msg = err instanceof Error ? err.message : String(err);
  gameRoot.innerHTML = `<div class="boot-error"><div><h2>无法启动 3D 战台</h2><p>当前浏览器或环境未能创建 WebGL 渲染上下文。请使用桌面版 Chrome / Edge 并开启硬件加速；核心比赛逻辑仍可在无头测试中运行。</p><code>${escapeText(msg)}</code><div style="margin-top:14px"><button class="btn-primary" onclick="location.reload()">重新加载</button></div></div></div>`;
}
function showFatal(err: unknown): void {
  const msg = err instanceof Error ? err.stack ?? err.message : String(err);
  app!.innerHTML = `<div class="boot-error"><div><h2>启动失败</h2><p>初始化时发生错误，请将下面信息反馈给开发人员。</p><code>${escapeText(msg)}</code><div style="margin-top:14px"><button class="btn-primary" onclick="location.reload()">重新加载</button></div></div></div>`;
}
function escapeText(s: string): string {
  return s.replace(/[&<>]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;' }[c] as string));
}

// ---------------------------------------------------------------------------
//  比赛内交互
// ---------------------------------------------------------------------------
function selectPlayer(id: string | null): void {
  const m = state.match;
  if (!m) return;
  if (id && m.player(id) && m.player(id)!.team !== m.controlledTeam) return;
  state.selectedId = id;
  if (state.view) state.view.selectedId = id;
  lastSelectedUpdate = 0;
  if (m) {
    updateRosterRows(m, id);
    renderSelectedCard(m, id);
  }
  const label = id ? `#${m.player(id)!.card.number} ${m.player(id)!.card.name}` : '全队';
  // 选中反馈 chime
  snd('uiConfirm');
  void label;
}

let lastSelectedUpdate = 0;
function dispatchCommand(cmd: CommandType): void {
  const m = state.match;
  if (!m || state.paused) return;
  const target = state.selectedId;
  // 如果是“全队”并且选中的是射门/传球，还按队内最靠前/持球者优先？ Match.issueCommand 对 targetId=null 已做全员理解；
  // 这里保持语义：明确选中单人 → 单人；全队 → 全体（AI 自行判断谁最该做）。
  const res = m.issueCommand(m.controlledTeam, target, cmd);
  if (!res.ok) {
    m.pushFeedback(`指令未执行：${res.reason}`, 'warn');
    snd('reject');
  } else {
    snd(cmd === 'pass' || cmd === 'shoot' ? 'uiConfirm' : 'ui');
    if (cmd === 'shoot' || cmd === 'pass' || cmd === 'tackle') {
      const btn = document.querySelector<HTMLElement>(`[data-cmd="${cmd}"]`);
      btn?.classList.remove('flash'); void btn?.offsetWidth; btn?.classList.add('flash');
    }
  }
  updateFeed(m);
}

function setTactic(id: TacticId): void {
  const m = state.match;
  if (!m || state.paused) return;
  const res = m.issueTactic(m.controlledTeam, id);
  if (!res.ok) { m.pushFeedback(`战术切换失败：${res.reason}`, 'warn'); snd('reject'); }
  else { snd('uiConfirm'); state.view?.spawnRing(0, 0, '#FFC66B', 0.02, 0.06, 0.32, 480); }
  lastSelectedUpdate = 0;
  updateFeed(m);
}

function cycleFormation(): void {
  const m = state.match;
  if (!m || state.paused) return;
  const cur = m.controlled.formation.id;
  const idx = FORMATIONS.findIndex((f) => f.id === cur);
  const next = FORMATIONS[(idx + 1) % FORMATIONS.length];
  if (m.pauseReason === 'goal' || m.stage !== 'playing') { m.pushFeedback('死球/停表期间不可切换阵型，请等待重新开球', 'warn'); snd('reject'); return; }
  m.pushFeedback(`阵型调整 → 「${next.name}」（${next.shape}）。球员将按新职责自主跑位。`, 'info');
  lastSelectedUpdate = 0;
  updateFeed(m);
  // 用 Queue 的下一帧态执行以保证提示顺序；直接调用也可以
  const keep = next.id;
  // 注意：setFormation 会检查 pauseReason；上面已检查
  const res = m.setFormation(m.controlledTeam, keep);
  if (res.ok) { snd('uiConfirm'); state.view?.spawnRing(0, 0, '#FFC66B', 0.02, 0.06, 0.32, 480); }
  else { m.pushFeedback(res.reason ?? '阵型切换失败', 'warn'); }
}

function castSkill(): void {
  const m = state.match;
  if (!m || state.paused) return;
  const sel = state.selectedId ? m.player(state.selectedId) : null;
  const star = m.controlled.players.find((p) => p.card.signatureSkillId);
  if (!sel) {
    if (star) {
      selectPlayer(star.id);
      m.pushFeedback(`已选中王牌 #${star.card.number} ${star.card.name}，再按 R 或点击「释放绝招」即可蓄力。`, 'info');
      snd('ui');
    } else m.pushFeedback('本队没有持有绝招的球员', 'warn');
    return;
  }
  if (!state.view) return;
  const res = m.castSkill(m.controlledTeam, sel.id);
  if (!res.ok) {
    m.pushFeedback(res.reason ?? '当前无法释放绝招', 'warn');
    snd('reject');
  } else {
    snd('uiConfirm');
  }
  lastSelectedUpdate = 0;
  updateFeed(m);
}

function selectStar(): void {
  const m = state.match;
  if (!m) return;
  const star = m.controlled.players.find((p) => p.card.signatureSkillId);
  if (star) selectPlayer(star.id);
}

function togglePause(force?: boolean): void {
  const m = state.match;
  if (!m || !state.view) return;
  if (m.stage === 'halfTime' || m.stage === 'fullTime') {
    // 中场/终场由专门界面管理，P 键不覆盖
    return;
  }
  const next = force !== undefined ? force : !state.userPaused;
  state.userPaused = next;
  m.pauseUserPaused = next;
  if (next) {
    renderPauseOverlay('userPaused', m, pauseCallbacks());
  } else {
    hidePauseOverlay();
  }
}

function pauseCallbacks() {
  return {
    onStartSecondHalf: () => {
      const m = state.match;
      if (!m || m.stage !== 'halfTime') return;
      m.startSecondHalf();
      hidePauseOverlay();
      resetFeedTracking();
      state.userPaused = false;
      m.pauseUserPaused = false;
      snd('whistle');
    },
    onResume: () => {
      const m = state.match;
      if (!m) return;
      state.userPaused = false;
      m.pauseUserPaused = false;
      hidePauseOverlay();
    },
    onBackToSetup: () => {
      const m = state.match;
      if (m) { state.setup.mode = m.mode === 'practice' ? 'practice' : 'exhibition'; }
      state.userPaused = false;
      if (m) m.pauseUserPaused = false;
      state.view?.resetOrbit();
      showSetup();
    },
    onResetMatch: () => {
      const m = state.match;
      if (!m) return;
      state.userPaused = false;
      m.pauseUserPaused = false;
      hidePauseOverlay();
      m.resetMatch();
      state.lastScore = [0, 0];
      state.selectedId = null;
      state.view?.attachMatch(m);
      if (state.view) state.view.selectedId = null;
      resetFeedTracking();
      m.pushFeedback('本场已重置，重新开球。', 'info');
    },
  };
}

// ---------------------------------------------------------------------------
//  规则/事件 -> UI 状态
// ---------------------------------------------------------------------------
let processedEventSeq = 0;

function processEvents(m: Match, newEvents: MatchEventLite[]): void {
  for (const ev of newEvents) {
    if (ev.seq <= processedEventSeq) continue;
    processedEventSeq = ev.seq;
    try {
      state.view?.handleEvent(ev);
    } catch (err) {
      console.warn('view event error', err);
    }
    switch (ev.type) {
      case 'goal': {
        const team = m.teams[ev.team];
        const scorer = ev.scorerId ? m.player(ev.scorerId) : null;
        const assist = ev.assistId ? m.player(ev.assistId) : null;
        if (ev.team === m.controlledTeam) {
          showGoalBanner({ big: '进球！', eyebrow: 'G O A L  ·  ' + team.data.name, sub: ev.ownGoal ? '对方乌龙送礼' : `<b>#${scorer?.card.number} ${escapeText(scorer?.card.name ?? '')}</b>${assist ? ` · 助攻 ${escapeText(assist.card.name)}` : ''} · 比分 ${ev.score[0]} : ${ev.score[1]}`, team: ev.team });
        } else {
          showGoalBanner({ big: '失球', eyebrow: 'G O A L  ·  ' + team.data.name, sub: ev.ownGoal ? '我方乌龙球' : `${team.data.name} <b>#${scorer?.card.number} ${escapeText(scorer?.card.name ?? '')}</b>${assist ? ` · 助攻 ${escapeText(assist.card.name)}` : ''} · 比分 ${ev.score[0]} : ${ev.score[1]}`, team: ev.team });
        }
        state.lastGoalBannerAt = performance.now();
        break;
      }
      case 'shot':
        if (ev.special) state.view?.setSkillTrailColors(SKILL_BY_ID[m.activeSkill?.skillId ?? (ev.team === 0 ? 'coronaArc' : 'auroraSwoop')] ?? SKILL_BY_ID.coronaArc);
        break;
      case 'skillCast':
        break;
      case 'halfEnd':
        showGoalBanner({ big: '半场结束', eyebrow: 'H A L F   T I M E', sub: `上半场 ${ev.score[0]} : ${ev.score[1]} · 技战术复盘`, team: 0 });
        break;
      default:
        break;
    }
  }
}

type MatchEventLite = ReturnType<Match['step']>[number];

let lastUiTick = 0;
let lastReportShown = false;
let matchOverlayMode: 'none' | 'halfTime' | 'userPaused' | 'report' = 'none';

function bindGameEvents(match: Match): void {
  processedEventSeq = 0;
  lastReportShown = false;
  matchOverlayMode = 'none';
  // 点击面板/名单/指令/按钮：全部事件委托在 gameRoot 上
  if (!gameRoot._boundClick) {
    gameRoot._boundClick = true;
    gameRoot.addEventListener('click', (e) => {
      const m = state.match;
      if (!m) return;
      const target = e.target as HTMLElement;
      const cmdBtn = target.closest<HTMLElement>('[data-cmd]');
      if (cmdBtn) { dispatchCommand(cmdBtn.dataset.cmd as CommandType); return; }
      const playerRow = target.closest<HTMLElement>('[data-player-row]');
      if (playerRow) { selectPlayer(state.selectedId === playerRow.dataset.playerRow ? null : playerRow.dataset.playerRow!); return; }
      const tacticBtn = target.closest<HTMLElement>('[data-tactic]');
      if (tacticBtn) { setTactic(tacticBtn.dataset.tactic as TacticId); return; }
      const formBtn = target.closest<HTMLElement>('[data-formation]');
      if (formBtn) {
        if (m.pauseReason !== null || m.stage !== 'playing') { m.pushFeedback('停表/死球期间不可切换阵型', 'warn'); updateFeed(m); return; }
        const r = m.setFormation(m.controlledTeam, formBtn.dataset.formation!);
        if (r.ok) { snd('uiConfirm'); state.view?.spawnRing(0, 0, '#FFC66B', 0.02, 0.06, 0.32, 480); }
        lastSelectedUpdate = 0; updateFeed(m); return;
      }
      const tip = target.closest<HTMLElement>('[data-tooltip]');
      if (tip) { m.pushFeedback(tip.dataset.tooltip!, 'info'); updateFeed(m); return; }
      if (target.closest('#cmd-skill') || target.closest('#selected-skill-btn')) { castSkill(); return; }
      if (target.closest('[data-select-all]')) { selectPlayer(null); return; }
      if (target.closest('[data-select-star]')) { selectStar(); return; }
      if (target.closest('#btn-pause')) { togglePause(); return; }
      if (target.closest('#btn-reset-practice')) {
        m.resetPractice(); resetFeedTracking(); state.selectedId = null; updateFeed(m); snd('whistle'); return;
      }
      if (target.closest('#btn-end-practice')) { m.endPractice(); return; }
      if (target.closest('#btn-sound')) { toggleSound(); return; }
      const camBtn = target.closest<HTMLElement>('[data-camera]');
      if (camBtn) {
        state.view?.setCameraMode(camBtn.dataset.camera!);
        document.querySelectorAll<HTMLElement>('[data-camera]').forEach((b) => b.classList.toggle('active', b === camBtn));
        snd('ui');
        return;
      }
    });
  }
  // 画布点击 / 拖拽环绕
  const canvas = document.querySelector<HTMLCanvasElement>('#stage');
  if (canvas && !canvas._boundPointer) {
    canvas._boundPointer = true;
    let downAt: { x: number; y: number } | null = null;
    let dragging = false;
    let lastMove = { x: 0, y: 0 };
    canvas.addEventListener('pointerdown', (e) => {
      if (e.button !== 0) return;
      downAt = { x: e.clientX, y: e.clientY };
      lastMove = { x: e.clientX, y: e.clientY };
      dragging = false;
      canvas.setPointerCapture(e.pointerId);
    });
    canvas.addEventListener('pointermove', (e) => {
      if (!downAt || !state.view) return;
      const dx = e.clientX - lastMove.x;
      const dy = e.clientY - lastMove.y;
      lastMove = { x: e.clientX, y: e.clientY };
      if (!dragging && Math.hypot(e.clientX - downAt.x, e.clientY - downAt.y) > 6) {
        dragging = true;
        canvas.classList.add('grabbing');
      }
      if (dragging) state.view.orbitBy(dx, dy);
    });
    const finish = (e: PointerEvent, cancelled: boolean) => {
      if (!downAt) return;
      const wasDrag = dragging;
      downAt = null; dragging = false;
      canvas.classList.remove('grabbing');
      try { canvas.releasePointerCapture(e.pointerId); } catch { /* */ }
      if (wasDrag || cancelled || !state.view || !state.match) return;
      const rect = canvas.getBoundingClientRect();
      // 世界拾取（先精确 raycast 到草皮，再查屏幕投影，提升背面视角的点击容错）
      let id = state.view.pickPlayerByScreen(e.clientX, e.clientY, state.match.controlledTeam, 34);
      if (!id) id = state.view.pickPlayerAt(e.clientX - rect.left, e.clientY - rect.top, state.match.controlledTeam);
      if (id) selectPlayer(id);
      else selectPlayer(null);
    };
    canvas.addEventListener('pointerup', (e) => finish(e, false));
    canvas.addEventListener('pointercancel', (e) => finish(e, true));
  }
}

let soundOn = true;
function toggleSound(): void {
  unlockAudio();
  soundOn = !soundOn;
  setAudioMuted(!soundOn);
  const btn = document.getElementById('btn-sound');
  if (btn) {
    btn.classList.toggle('on', soundOn);
    const lbl = btn.querySelector('.lbl');
    if (lbl) lbl.textContent = `音效：${soundOn ? '开' : '关'}`;
  }
}

// 键盘：全局监听，依当前屏幕分派
window.addEventListener('keydown', (e) => {
  const m = state.match;
  if (state.screen === 'setup') return;
  if (!m) return;
  if (state.webglError) return;
  const key = e.key;
  const lower = key.length === 1 ? key.toLowerCase() : key;
  // 覆盖层/暂停按键
  if (m.stage === 'halfTime') {
    if (key === ' ' || key === 'Enter') { e.preventDefault(); pauseCallbacks().onStartSecondHalf?.(); }
    if (key === 'Escape') pauseCallbacks().onBackToSetup?.();
    return;
  }
  if (m.stage === 'fullTime') {
    if (key === 'Enter' || key === ' ') { e.preventDefault(); state.reportRematchCallback?.(); }
    if (key === 'Escape') state.reportBackCallback?.();
    return;
  }
  if (key === 'Escape' || lower === 'p') {
    e.preventDefault();
    if (m.pauseReason === 'foul' || m.pauseReason === 'goal') return;
    togglePause();
    return;
  }
  if (m.pauseUserPaused || state.paused) return;
  if (e.target instanceof HTMLInputElement || e.target instanceof HTMLTextAreaElement) return;
  const isMod = e.ctrlKey || e.metaKey || e.altKey;
  if (isMod) return;
  // 基础指令热键
  const hot: Record<string, CommandType> = {
    w: 'advance', arrowup: 'advance', s: 'retreat', arrowdown: 'retreat', a: 'left', arrowleft: 'left', d: 'right', arrowright: 'right',
    f: 'pass', g: 'shoot', v: 'tackle', b: 'intercept', h: 'recover', j: 'keeper', c: 'slow',
  };
  if (key === 'Shift' || lower === 'shift') { e.preventDefault(); dispatchCommand('sprint'); return; }
  if (hot[lower]) { e.preventDefault(); dispatchCommand(hot[lower]); return; }
  if (lower === 'r') { e.preventDefault(); castSkill(); return; }
  if (lower === 't') { e.preventDefault(); selectStar(); return; }
  if (lower === 'z') { e.preventDefault(); cycleFormation(); return; }
  if (lower === 'q') { e.preventDefault(); toggleSound(); return; }
  if (lower === '1' || lower === '2' || lower === '3' || lower === '4' || lower === '5' || lower === '6' || lower === '7' || lower === '8') {
    e.preventDefault();
    setTactic(TACTIC_COMMANDS[Number(lower) - 1]);
    return;
  }
  if (lower === '0') { e.preventDefault(); setTactic('standard'); return; }
  if (m.mode === 'practice') {
    if (lower === 'n') { e.preventDefault(); m.resetPractice(); resetFeedTracking(); state.selectedId = null; updateFeed(m); snd('whistle'); return; }
    if (lower === 'k') { e.preventDefault(); m.endPractice(); return; }
  }
  if (lower === 'x') { e.preventDefault(); dispatchCommand('retreat'); return; }
});
window.addEventListener('keyup', (e) => { void e; });

// 主循环
function frame(now: number): void {
  state.raf = requestAnimationFrame(frame);
  if (state.screen !== 'game') return;
  const m = state.match;
  if (!m) return;
  const view = state.view;
  if (!view) {
    // 若上一帧初始化 view 失败，则不再循环
    return;
  }
  const dtMs = Math.min(100, Math.max(0, now - state.lastFrame));
  state.lastFrame = now;
  const dt = dtMs / 1000;
  try {
    if (m.stage === 'fullTime') {
      // 终场：冻结模拟；只推进相机/粒子
      view.update(m, Math.min(dt, 1 / 30));
      if (matchOverlayMode !== 'report') {
        matchOverlayMode = 'report';
        renderPostMatchCardNote(m);
        renderReport(m, {
          onRematch: () => { rematchSameConfig(m); },
          onBackToSetup: () => { hideReport(); showSetup(); },
        }, { mode: m.mode });
        hidePauseOverlay();
      }
    } else if (m.stage === 'halfTime') {
      if (matchOverlayMode !== 'halfTime') {
        matchOverlayMode = 'halfTime';
        renderPauseOverlay('halfTime', m, pauseCallbacks());
        // 手动叠加暂停界面的开始下半场回调
      }
      view.update(m, Math.min(dt, 1 / 30));
    } else if (m.pauseUserPaused) {
      if (matchOverlayMode !== 'userPaused') {
        matchOverlayMode = 'userPaused';
        renderPauseOverlay('userPaused', m, pauseCallbacks());
      }
      view.update(m, Math.min(dt, 1 / 30));
    } else {
      if (matchOverlayMode !== 'none') { matchOverlayMode = 'none'; }
      // 正常步进（包括进球庆祝、犯规任意球停表都在引擎内处理并冻结比赛时钟）
      m.step(dt);
      processNewEvents(m);
      // 其它实时状态来自引擎：信息流/比分/名单
      updateFeed(m);
      view.update(m, dt);
    }
    // 标签目标：检测是否选中的球员已被换下/换队后不在本队
    if (state.selectedId) {
      const sel = m.player(state.selectedId);
      if (!sel || sel.team !== m.controlledTeam) state.selectedId = null;
    }
    if (state.view) state.view.selectedId = state.selectedId;
    const nowMs = now;
    if (nowMs - lastUiTick > 90) {
      lastUiTick = nowMs;
      updateScoreboard(m, state.lastScore);
      state.lastScore = [m.teams[0].score, m.teams[1].score];
      updateTacticsAndIntel(m);
      updateRosterRows(m, state.selectedId);
      if (nowMs - lastSelectedUpdate > 160) {
        lastSelectedUpdate = nowMs;
        renderSelectedCard(m, state.selectedId);
      }
    }
    updateMarkers(m, state.view!, state.selectedId);
    // 菜单状态刷新：暂停按钮/音效按钮图标
    const pauseBtn = document.getElementById('btn-pause');
    if (pauseBtn) pauseBtn.classList.toggle('on', m.pauseUserPaused);
    // 渲染
    if (state.view!.lowFx) state.view!.renderer.render(state.view!.scene, state.view!.camera);
    else state.view!.composer.render();
    // 如果引擎出现半场/终场、用户暂停切换，及时重绘覆盖层（在下一帧开头处理）
  } catch (err) {
    // 防止单帧异常导致整场白屏：记录错误并显示一次
    console.error('frame error', err);
    if (now - state.lastErrorToastAt > 4000) {
      state.lastErrorToastAt = now;
      try { m.pushFeedback(`运行异常已拦截：${err instanceof Error ? err.message : String(err)}`, 'warn'); updateFeed(m); } catch { /* */ }
    }
  }
}

/** 消费引擎事件日志中所有尚未处理的事件（包括手动指令/绝招起手等非 step 内产生的事件）。 */
function processNewEvents(m: Match): void {
  const fresh: MatchEventLite[] = [];
  for (const ev of m.eventLog) if (ev.seq > processedEventSeq) fresh.push(ev);
  if (fresh.length > 0) processEvents(m, fresh);
}

function rematchSameConfig(m: Match): void {
  hideReport();
  hideGoalBanner();
  m.resetMatch();
  state.paused = false;
  state.userPaused = false;
  m.pauseUserPaused = false;
  state.selectedId = null;
  state.lastScore = [0, 0];
  matchOverlayMode = 'none';
  resetFeedTracking();
  processedEventSeq = 0;
  if (state.view) {
    state.view.attachMatch(m);
    state.view.selectedId = null;
    state.view.resetOrbit();
  }
  m.pushFeedback('新一场比赛开始，祝指挥顺利。', 'info');
  snd('whistle');
}

// ---------------------------------------------------------------------------
//  启动
// ---------------------------------------------------------------------------
try {
  showSetup();
  state.raf = requestAnimationFrame(frame);
  window.addEventListener('beforeunload', () => { cancelAnimationFrame(state.raf); state.view?.dispose(); });
  // 暴露只读调试接口（e2e 验收脚本读取真实引擎数据，非用户可见功能）
  (window as unknown as { __GGO__: unknown }).__GGO__ = {
    getState: () => ({
      screen: state.screen, setup: setupRoot._setupState ?? state.setup, paused: state.paused, userPaused: state.userPaused, selectedId: state.selectedId,
      webglError: state.webglError, matchOverlayMode, processedEventSeq,
      match: state.match ? getMatchSnapshot(state.match) : null,
    }),
    // 仅测试/演示用入口：通过正常按钮走流程（不绕过规则）
    selectOnly: (id: string | null) => selectPlayer(id),
    setHalfMsForTest: (ms: number) => { state.setup = { ...state.setup, halfMs: ms }; saveSetup(); },
    /**
     * 自动化验收夹具（仅测试用）：把球权/位置/能量布置到指定我方球员，随后仍通过真实 UI 点击下达指令。
     * 不改变任何规则判定；用于消除「等待自然球权」带来的测试不确定性。
     */
    debugGiveBall: (playerId: string, opts: { x?: number; z?: number; energy?: number } = {}) => {
      const m = state.match;
      if (!m || m.stage !== 'playing' || m.pauseReason !== null) return false;
      const p = m.player(playerId);
      if (!p || p.team !== m.controlledTeam) return false;
      if (opts.x !== undefined) p.pos.x = opts.x;
      if (opts.z !== undefined) p.pos.z = opts.z;
      p.vel.x = 0; p.vel.z = 0;
      p.actionLockMs = 0; p.foulLockMs = 0; p.shieldMs = 0; p.tackleCooldownMs = 0;
      p.pendingSkillId = null; p.pendingSkillRemainingMs = 0;
      p.skillCooldownMs = 0; p.intent = null; p.stamina = 100;
      p.debugHold = true;
      if (opts.energy !== undefined) p.energy = opts.energy;
      m.carrierId = p.id;
      m.carrierTeam = p.team;
      m.ball.pos.x = p.pos.x + 0.058; m.ball.pos.y = 0.025; m.ball.pos.z = p.pos.z;
      m.ball.vel.x = 0; m.ball.vel.y = 0; m.ball.vel.z = 0; m.ball.spin = 0;
      m.ball.lastTouchId = p.id; m.ball.lastTouchTeam = p.team; m.ball.lastTouchKind = 'dribble'; m.ball.sinceTouch = 0.2;
      return true;
    },
  };
} catch (err) {
  showFatal(err);
}

function getMatchSnapshot(m: Match) {
  return {
    stage: m.stage, half: m.half, pauseReason: m.pauseReason, pauseUserPaused: m.pauseUserPaused, mode: m.mode,
    restartTimerMs: (m as unknown as { restartTimerMs: number }).restartTimerMs, freeKick: (m as unknown as { freeKick: unknown }).freeKick,
    halfRemainingMs: m.halfRemainingMs, totalClockMs: m.totalClockMs, halfMs: m.halfMs, seed: m.seed,
    score: [m.teams[0].score, m.teams[1].score], carrierId: m.carrierId, pauseOverlayMode: matchOverlayMode,
    teams: m.teams.map((t) => ({
      name: t.data.name, formation: t.formation.id, tacticId: t.tacticId, tacticUntilMs: t.tacticUntilMs, score: t.score,
      possessionMs: t.possessionMs, shots: t.shots, shotsOnTarget: t.shotsOnTarget, passes: t.passes, passesCompleted: t.passesCompleted,
      tackles: t.tackles, tacklesWon: t.tacklesWon, interceptions: t.interceptions, saves: t.saves, skillUses: t.skillUses,
      players: t.players.map((p) => ({
        id: p.id, name: p.card.name, number: p.card.number, role: p.slot.label, pos: { x: p.pos.x, z: p.pos.z }, vel: { x: p.vel.x, z: p.vel.z },
        energy: p.energy, skillCooldownMs: p.skillCooldownMs, brainMode: p.brainMode, brainReason: p.brainReason, intent: p.intent, holding: m.carrierId === p.id,
        stats: p.stats, signatureSkillId: p.card.signatureSkillId, pendingSkillId: p.pendingSkillId,
      })),
    })),
    ball: { pos: { ...m.ball.pos }, vel: { ...m.ball.vel }, spin: m.ball.spin, lastTouchKind: m.ball.lastTouchKind, lastTouchTeam: m.ball.lastTouchTeam },
    activeSkill: m.activeSkill, feed: m.feed.slice(-3), eventCount: m.eventLog.length,
    eventTypes: m.eventLog.reduce<Record<string, number>>((acc, e) => { acc[e.type] = (acc[e.type] ?? 0) + 1; return acc; }, {}),
    summary: m.summary(),
  };
}

declare global {
  interface Window {
    __GGO__?: unknown;
  }
  interface HTMLCanvasElement {
    _boundPointer?: boolean;
  }
  interface HTMLElement {
    _boundPointer?: boolean;
  }
  interface HTMLElement {
    _boundClick?: boolean;
  }
  interface Match {
    pauseUserPaused?: boolean;
  }
}
// 声明 runtime 扩展（用户临时暂停与犯规死球/庆祝分离）
interface Runtime {
  reportRematchCallback?: () => void;
  reportBackCallback?: () => void;
}

void TACTICS; void TACTIC_BY_ID; void isAudioMuted;
