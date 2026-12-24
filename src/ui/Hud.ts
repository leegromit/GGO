import { BASIC_COMMANDS, BASIC_COMMAND_BY_TYPE, COMMAND_LABEL, LEADER_SEATS, type BasicCommandDef } from '../sim/command';
import { TACTICS, TACTIC_BY_ID, TACTIC_COMMANDS } from '../config/tactics';
import { FORMATIONS } from '../config/formations';
import { SKILL_BY_ID } from '../config/skills';
import { MATCH_LENGTHS, POSITION_LABELS, BASE_ATTR_LABELS, TECH_ATTR_LABELS, type CommandType, type TacticId } from '../config/types';
import type { Match, MatchSummary, PlayerMatchSummary, TeamState } from '../sim/match';
import type { PlayerState } from '../sim/player';
import type { MatchEvent } from '../sim/events';
import { isKeeper } from '../sim/player';

import { CAMERA_MODES, type GGOView } from '../render/GGOView';

function esc(s: string): string {
  return s.replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c] as string));
}
function fmtTime(ms: number): string {
  const total = Math.max(0, Math.ceil(ms / 1000));
  const m = Math.floor(total / 60);
  const s = total % 60;
  return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
}
function fmtCount(ms: number): string {
  const s = Math.max(0, Math.floor(ms / 1000));
  return `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`;
}
export function pct(a: number, b: number): string {
  if (b <= 0) return '—';
  return `${Math.round((a / b) * 100)}%`;
}
function avatarStyle(hue: number): string {
  return `background: linear-gradient(165deg, hsl(${hue} 82% 58%) 0%, hsl(${hue} 72% 36%) 58%, hsl(${hue} 62% 22%) 100%)`;
}

/** 指挥面板的分组顺序（12 条基础指令全部在面板上，一键可达）。 */
export const CMD_GROUPING: { label: string; cmds: CommandType[] }[] = [
  { label: '移动 · MOVE', cmds: ['advance', 'retreat', 'left', 'right', 'sprint', 'slow'] },
  { label: '技术 · SKILL', cmds: ['pass', 'shoot', 'tackle', 'intercept'] },
  { label: '职责 · DUTY', cmds: ['recover', 'keeper'] },
];

/** 键位提示（与 main.ts 键盘监听一一对应）。 */
export const HOTKEYS: Record<CommandType, string> = {
  advance: 'W', retreat: 'S', left: 'A', right: 'D', sprint: '⇧', slow: 'C',
  pass: 'F', shoot: 'G', tackle: 'V', intercept: 'B', recover: 'H', keeper: 'J',
};

export function buildGameShellHtml(match: Match): string {
  const [a, b] = match.teams;
  const rosters = (team: TeamState) => team.players.map((p) => {
    const skill = p.card.signatureSkillId ? SKILL_BY_ID[p.card.signatureSkillId] : null;
    return `<button class="player-row" data-player-row="${p.id}" data-testid="row-${p.id}">
        <span class="pav" style="${avatarStyle(p.card.avatar.hue)}">${esc(p.card.avatar.monogram)}</span>
        <span class="pinfo">
          <span class="pname"><b>${esc(p.card.name)}</b><span>#${p.card.number}</span><i class="${p.slot.duty === 'keeper' ? 'gk' : skill ? 'sig' : ''}">${skill ? esc(skill.name) : p.slot.label}</i></span>
          <span class="pstate" data-state-for="${p.id}">等待开球</span>
          <span class="pbar"><i data-bar-for="${p.id}" style="width:${p.energy}%"></i></span>
        </span>
        <span class="pright"><span class="energy-num" data-energy-for="${p.id}">${Math.floor(p.energy)}</span><span class="holder-dot hidden" data-holder-for="${p.id}"></span></span>
      </button>`;
  }).join('');

  const cmdButtons = CMD_GROUPING.map((g) => `<div class="cmd-group"><span class="g-label">${g.label}</span><div class="g-btns">${g.cmds.map((c) => {
    const def = BASIC_COMMAND_BY_TYPE[c];
    const hot = c === 'pass' || c === 'shoot' || c === 'tackle';
    return `<button class="cmd-btn ${hot ? 'hot' : ''}" data-cmd="${c}" data-testid="cmd-${c}" title="${esc(def.hint)}"><span class="key">${HOTKEYS[c]}</span><span class="lbl">${esc(def.label)}</span></button>`;
  }).join('')}</div></div>`).join('');

  const tacticButtons = TACTIC_COMMANDS.map((id, i) => {
    const t = TACTIC_BY_ID[id];
    return `<button class="tactic-btn" data-tactic="${id}" data-testid="tactic-${id}" title="${esc(t.summary)}"><b>${esc(t.name)}</b><span>${['1', '2', '3', '4', '5', '6', '7', '8'][i]} · ${t.durationMs === Infinity ? '常驻' : `${Math.round(t.durationMs / 1000)}s`}</span></button>`;
  }).join('');

  const formationButtons = FORMATIONS.map((f) => `<button class="form-btn" data-formation="${f.id}" data-testid="formation-${f.id}" title="${esc(f.description)}"><b>${esc(f.name)}</b><span>${f.shape}</span></button>`).join('');

  return `
    <div class="stage-wrap">
      <canvas id="stage" data-testid="stage" tabindex="0" aria-label="GGO 3D 微缩战台"></canvas>
      <div class="world-overlay" id="world-overlay"></div>
    </div>
    <header class="topbar">
      <div class="top-brand"><span class="brand-mark"><span></span></span><div><strong>GGO 智能足球</strong><small>LEADER TERMINAL · STAGE 1</small></div></div>
      <div class="scoreboard" id="scoreboard" data-testid="scoreboard">
        <div class="sb-team home"><span class="dot"></span><div><h2>${esc(a.data.name)}</h2><small>${esc(a.data.epithet)}</small></div><span class="team-crest crest">${esc(a.data.name.slice(-1))}</span></div>
        <div class="sb-score" id="sb-score"><b data-score="0">0</b><span class="colon">:</span><b data-score="1">0</b></div>
        <div class="sb-clock" id="sb-clock"><span class="half" id="sb-half">上半场 · 1ST HALF</span><span class="time"><b id="sb-time">${fmtTime(match.halfRemainingMs)}</b><span id="sb-time-label">剩余</span></span></div>
        <div class="sb-team away"><span class="dot"></span><div><h2>${esc(b.data.name)}</h2><small>${esc(b.data.epithet)}</small></div><span class="team-crest crest">${esc(b.data.name.slice(-1))}</span></div>
        <div class="sb-extra"><span><i>控球率</i><em id="sb-poss">50% / 50%</em></span><span><i>射门</i><em id="sb-shots">0 / 0</em></span><span id="sb-mode-line"><em class="sb-mode" id="sb-mode">${match.mode === 'practice' ? '自由练习' : 'AI 对战'}</em></span></div>
      </div>
      <div class="top-actions">
        ${match.mode === 'practice' ? `<button class="glass-btn" id="btn-reset-practice" data-testid="btn-reset-practice" title="重置站位与足球（N）"><span class="lbl">重置练习</span><span aria-hidden="true">↺</span></button><button class="glass-btn" id="btn-end-practice" data-testid="btn-end-practice" title="结束自由练习并查看训练结算（K）"><span class="lbl">结束训练</span><span aria-hidden="true">■</span></button>` : ''}
        <div class="cam-select" id="cam-select">${CAMERA_MODES.map((c) => `<button data-camera="${c.id}" class="${c.id === 'tactical' ? 'active' : ''}" data-testid="cam-${c.id}" title="${esc(c.hint)}">${esc(c.label)}</button>`).join('')}</div>
        <button class="glass-btn" id="btn-sound" data-testid="btn-sound" title="切换音效"><span class="lbl">音效：开</span><span aria-hidden="true">♪</span></button>
        <button class="glass-btn" id="btn-pause" data-testid="btn-pause" title="暂停 / 菜单（Esc）"><span class="lbl">暂停</span><span aria-hidden="true">❚❚</span></button>
      </div>
    </header>

    <aside class="side-panel side-left" id="side-left">
      <section class="panel roster-panel" aria-label="我方球员名单">
        <div class="panel-head"><h3>我方战箱 · 场上 5 人</h3><span class="meta">${esc(a.data.epithet)}</span></div>
        <div class="roster-list" id="roster-list">${rosters(a)}</div>
      </section>
      <section class="panel selected-card" id="selected-card" data-testid="selected-card"></section>
    </aside>

    <aside class="side-panel side-right" id="side-right">
      <section class="panel tactic-panel">
        <div class="panel-head"><h3>临场战术</h3><span class="meta">1–8 / 0 键</span></div>
        <div class="tactic-now"><b id="tactic-now-name">均衡调度</b><span id="tactic-now-time">常驻</span></div>
        <div class="tactic-desc" id="tactic-desc">${esc(TACTIC_BY_ID.standard.summary)}</div>
        <div class="tactic-grid" id="tactic-grid">
          <button class="tactic-btn reset" data-tactic="standard" data-testid="tactic-standard" title="回到均衡调度并清除战术到期计时"><b>0 · 均衡调度</b><span>重置为默认</span></button>
          ${tacticButtons}
        </div>
      </section>
      <section class="panel formation-panel">
        <div class="panel-head"><h3>阵型站位</h3><span class="meta">Z 键轮换</span></div>
        <div class="formation-strip" id="formation-strip">${formationButtons}</div>
      </section>
      <section class="panel intel-panel">
        <div class="panel-head"><h3>对手分析 · 实时</h3><span class="meta">LIVE SCOUT</span></div>
        <div class="intel-body" id="intel-body"></div>
      </section>
      <section class="panel array-panel">
        <h4>战阵系统 <span>预留</span></h4>
        <p><b>下一阶段解锁</b>：检测全队站位是否满足指定条件后激活战阵增益；本期不提供虚假按钮。</p>
      </section>
    </aside>

    <div class="goal-banner" id="goal-banner" data-testid="goal-banner"><div class="eyebrow" id="goal-eyebrow">G O A L</div><div class="big" id="goal-big">进球！</div><div class="sub" id="goal-sub"></div></div>

    <div class="bottom-dock">
      <div class="feed-stack" id="feed-stack" data-testid="feed-stack"></div>
      <div class="command-dock" data-testid="command-dock">
        <div class="cmd-target">
          <small>当前指挥对象</small>
          <b id="cmd-target-name" data-testid="cmd-target-name">全队</b>
          <div class="target-toggle" id="target-toggle"><button data-select-all class="active" data-testid="target-all">全队</button><button data-select-star data-testid="target-star">王牌</button></div>
        </div>
        <div class="cmd-groups">${cmdButtons}</div>
        <div class="cmd-group" style="border-left:1px solid var(--line-soft)"><span class="g-label">绝招 · R</span><div class="g-btns"><button class="cmd-btn skill disabled" id="cmd-skill" data-testid="cmd-skill" title="选中持有绝招的球员并满足球权/能量/冷却/位置条件时可释放"><span class="key">R</span><span class="lbl" id="cmd-skill-label">释放绝招</span></button></div></div>
      </div>
      <div class="dock-hint"><span><b>鼠标左键</b> 点球员 / 拖动环绕</span><span><b>F</b> 传球</span><span><b>G</b> 射门</span><span><b>R</b> 绝招</span><span><b>Z</b> 换阵型</span><span><b>Esc / P</b> 暂停</span><span id="hint-practice" style="display:none;color:var(--amber)"><b>自由练习</b> N 重置 · K 结束训练</span></div>
    </div>

    <div class="pause-overlay hidden" id="pause-overlay" data-testid="pause-overlay"></div>
    <div class="report-overlay hidden" id="report-overlay" data-testid="report-overlay"></div>
  `;
}

// ---------------------------------------------------------------------------
//  小幅高频更新
// ---------------------------------------------------------------------------
export function updateScoreboard(match: Match, lastScore: [number, number]): void {
  const scoreEl = document.getElementById('sb-score');
  if (!scoreEl) return;
  const [a, b] = match.teams;
  (scoreEl.querySelector('[data-score="0"]') as HTMLElement).textContent = String(a.score);
  (scoreEl.querySelector('[data-score="1"]') as HTMLElement).textContent = String(b.score);
  if (lastScore[0] !== a.score || lastScore[1] !== b.score) {
    scoreEl.classList.remove('pop');
    void scoreEl.offsetWidth;
    scoreEl.classList.add('pop');
  }
  const clock = document.getElementById('sb-clock');
  const hudPaused = match.stage !== 'playing' || match.pauseReason !== null;
  document.getElementById('sb-half')!.textContent = match.mode === 'practice' ? '自由练习 · 无限时' : match.half === 1 ? (hudPaused && match.pauseReason === 'halfTime' ? '中场休息 · HALF TIME' : '上半场 · 1ST HALF') : (hudPaused && match.pauseReason === 'halfTime' ? '中场休息 · HALF TIME' : '下半场 · 2ND HALF');
  const timeEl = document.getElementById('sb-time')!;
  timeEl.textContent = match.mode === 'practice' ? fmtCount(match.totalClockMs) : fmtTime(match.halfRemainingMs);
  document.getElementById('sb-time-label')!.textContent = match.mode === 'practice' ? '已训练' : hudPaused ? '停表' : '剩余';
  clock?.classList.toggle('paused', hudPaused);
  const pm = Math.max(1, a.possessionMs + b.possessionMs);
  document.getElementById('sb-poss')!.textContent = `${Math.round((a.possessionMs / pm) * 100)}% / ${Math.round((b.possessionMs / pm) * 100)}%`;
  document.getElementById('sb-shots')!.textContent = `${a.shots} / ${b.shots}`;
}

export interface RowUpdate {
  el?: HTMLElement;
  stateEl?: HTMLElement;
  barEl?: HTMLElement;
  energyEl?: HTMLElement;
  dotEl?: HTMLElement;
}
const rowCache = new Map<string, RowUpdate>();
let rowCacheMatch: Match | null = null;

export function updateRosterRows(match: Match, selectedId: string | null): void {
  if (rowCacheMatch !== match) { rowCache.clear(); rowCacheMatch = match; }
  const starForControlled = match.controlled.players.find((p) => p.card.signatureSkillId);
  for (const p of match.controlled.players) {
    let c = rowCache.get(p.id);
    if (!c) {
      c = {
        el: document.querySelector<HTMLElement>(`[data-player-row="${p.id}"]`) ?? undefined,
        stateEl: document.querySelector<HTMLElement>(`[data-state-for="${p.id}"]`) ?? undefined,
        barEl: document.querySelector<HTMLElement>(`[data-bar-for="${p.id}"]`) ?? undefined,
        energyEl: document.querySelector<HTMLElement>(`[data-energy-for="${p.id}"]`) ?? undefined,
        dotEl: document.querySelector<HTMLElement>(`[data-holder-for="${p.id}"]`) ?? undefined,
      };
      // 为有绝招的球员的能量条添加消耗刻度
      if (c.barEl && p.card.signatureSkillId && c.el) {
        const cost = SKILL_BY_ID[p.card.signatureSkillId].energyCost;
        if (!c.el.querySelector('.cost')) {
          const mark = document.createElement('span');
          mark.className = 'cost';
          mark.style.left = `${cost}%`;
          c.barEl.parentElement?.appendChild(mark);
        }
      }
      rowCache.set(p.id, c);
    }
    const holding = match.carrierId === p.id;
    if (c.el) c.el.classList.toggle('selected', selectedId === p.id);
    if (c.stateEl) {
      const txt = holding ? `持球 · ${p.brainReason}` : p.brainReason;
      c.stateEl.innerHTML = holding ? `<span class="hold">● 持球</span> · ${esc(p.brainReason)}` : esc(txt);
      c.stateEl.title = p.brainReason;
    }
    if (c.barEl) c.barEl.style.width = `${Math.max(0, Math.min(100, p.energy))}%`;
    if (c.energyEl) {
      const hasSkill = !!p.card.signatureSkillId;
      c.energyEl.textContent = hasSkill ? `${Math.floor(p.energy)}` : `${Math.floor(p.stamina)}`;
      c.energyEl.title = hasSkill
        ? `绝招能量 ${Math.floor(p.energy)}/100${p.skillCooldownMs > 0 ? `，冷却 ${(p.skillCooldownMs / 1000).toFixed(1)}s` : '，冷却就绪'}`
        : `体力 ${Math.floor(p.stamina)}/100（普通球员无绝招，显示体力）`;
      c.energyEl.classList.toggle('dim', !hasSkill);
    }
    if (c.dotEl) c.dotEl.classList.toggle('hidden', !holding);
  }
  // 目标提示与绝招按钮状态
  const targetName = document.getElementById('cmd-target-name');
  const skillBtn = document.getElementById('cmd-skill');
  const skillLabel = document.getElementById('cmd-skill-label');
  const targetAllBtn = document.querySelector<HTMLElement>('[data-select-all]');
  const targetStarBtn = document.querySelector<HTMLElement>('[data-select-star]');
  const sel = selectedId ? match.player(selectedId) : null;
  if (targetName) targetName.textContent = sel ? `#${sel.card.number} ${sel.card.name}` : '全队 5 人';
  targetAllBtn?.classList.toggle('active', selectedId === null);
  targetStarBtn?.classList.toggle('active', !!starForControlled && selectedId === starForControlled.id);
  if (skillBtn && skillLabel) {
    if (!sel) {
      skillBtn.classList.add('disabled');
      skillLabel.textContent = '释放绝招';
      skillBtn.title = starForControlled ? `先选中王牌 #${starForControlled.card.number} ${starForControlled.card.name}（或按 T 快速选中王牌）` : '本队没有持有绝招的球员';
    } else if (!sel.card.signatureSkillId) {
      skillBtn.classList.add('disabled');
      skillLabel.textContent = '无绝招';
      skillBtn.title = `#${sel.card.number} ${sel.card.name} 没有专属绝招`;
    } else {
      const skill = SKILL_BY_ID[sel.card.signatureSkillId];
      const chk = match.stage === 'playing' && match.pauseReason === null ? match.checkSkillEligibility(sel, skill) : { ok: false, reason: '停表中' };
      skillBtn.classList.toggle('disabled', !chk.ok);
      skillLabel.textContent = chk.ok ? `释放「${skill.name}」` : sel.skillCooldownMs > 0 ? `冷却 ${Math.ceil(sel.skillCooldownMs / 1000)}s` : `${skill.name}（不可用）`;
      skillBtn.title = chk.ok ? `能量 ${Math.floor(sel.energy)}/${skill.energyCost} · 冷却就绪 · 点击或按 R 释放` : `当前无法释放：${chk.reason}`;
    }
  }
}

/** 选中球员详情/全队提示（低频刷新，按状态哈希去重）。 */
let selectedCardKey = '';
export function renderSelectedCard(match: Match, selectedId: string | null): void {
  const el = document.getElementById('selected-card');
  if (!el) return;
  const sel = selectedId ? match.player(selectedId) : null;
  if (!sel || sel.team !== match.controlledTeam) {
    const team = match.controlled;
    const key = `team-${team.tacticId}-${team.formation.id}-${(match.totalClockMs / 400 | 0)}`;
    if (selectedCardKey === key) return;
    selectedCardKey = key;
    const skillOwner = team.players.find((p) => p.card.signatureSkillId);
    const skill = skillOwner?.card.signatureSkillId ? SKILL_BY_ID[skillOwner.card.signatureSkillId] : null;
    el.innerHTML = `<div class="panel-head"><h3>指挥简报 · 全队</h3><span class="meta">TEAM BRIEF</span></div>
      <div class="selected-team-note">
        <b>当前指挥对象为全队 5 人。</b>移动类指令（前进/后退/左/右/加速/减速）会写入每名球员的短期意图，由各自大脑结合阵型与战况理解执行；传球/射门/抢断/拦截在无球时会自动转化为接应、前插或压迫。<br>
        当前阵型 <b>${esc(team.formation.name)} · ${team.formation.shape}</b>；战术 <b>${esc(TACTIC_BY_ID[team.tacticId].name)}</b>。<br>
        ${skill && skillOwner ? `需要释放绝招时，点选王牌 <b>#${skillOwner.card.number} ${esc(skillOwner.card.name)}</b>（或按 <b>T</b>），能量达到 ${skill.energyCost} 且持球进入前场射程后即可释放「<b>${esc(skill.name)}</b>」。` : ''}
        点击场上任意一名己方球员或左侧名单即可点名指挥。
      </div>`;
    return;
  }
  const key = `${sel.id}-${Math.floor(sel.energy / 2)}-${sel.skillCooldownMs > 0 ? Math.ceil(sel.skillCooldownMs / 300) : 0}-${match.carrierId === sel.id ? 1 : 0}-${Math.floor(match.totalClockMs / 500)}-${sel.pendingSkillId ? 1 : 0}`;
  if (selectedCardKey === key) return;
  selectedCardKey = key;
  const skill = sel.card.signatureSkillId ? SKILL_BY_ID[sel.card.signatureSkillId] : null;
  const chk = skill && match.stage === 'playing' && match.pauseReason === null && sel.pendingSkillId === null ? match.checkSkillEligibility(sel, skill) : null;
  const attrs: [string, string, number, number][] = [];
  const baseKeys = Object.keys(BASE_ATTR_LABELS) as (keyof typeof BASE_ATTR_LABELS)[];
  const techKeys = Object.keys(TECH_ATTR_LABELS) as (keyof typeof TECH_ATTR_LABELS)[];
  for (let i = 0; i < 5; i++) {
    attrs.push([BASE_ATTR_LABELS[baseKeys[i]], 'base', sel.card.base[baseKeys[i]], 0]);
    attrs.push([TECH_ATTR_LABELS[techKeys[i]], 'tech', sel.card.technical[techKeys[i]], 0]);
  }
  const traits: [string, number][] = [
    ['射门欲', sel.card.personality.traits.shotAppetite], ['组织', sel.card.personality.traits.passFocus], ['盘带', sel.card.personality.traits.dribbleFlair], ['逼抢', sel.card.personality.traits.pressDrive], ['冒险', sel.card.personality.traits.riskTolerance],
  ];
  el.innerHTML = `<div class="panel-head"><h3>球员战卡 · 当前选中</h3><span class="meta">${sel.card.teamId.toUpperCase()} · NO.${sel.card.number}</span></div>
    <div class="selected-head" style="padding:10px 12px 0">
      <span class="pav big-av" style="${avatarStyle(sel.card.avatar.hue)};width:40px;height:44px;border-radius:7px 7px 11px 11px;display:grid;place-items:center;font-family:var(--font-display);font-weight:700;font-size:21px;color:#fff">${esc(sel.card.avatar.monogram)}</span>
      <div><h4>${esc(sel.card.name)} <span style="font-family:var(--font-num);font-size:12px;color:var(--text-mute)">#${sel.card.number}</span> <span style="font-size:10px;padding:1px 5px;border-radius:4px;background:rgba(255,255,255,0.08);color:var(--text-dim);font-family:var(--font-body);font-weight:400">${esc(sel.slot.label)}</span></h4>
        <p>${esc(sel.card.personality.title)} · ${sel.card.personality.archetype === 'goalMachine' ? '进攻型' : sel.card.personality.archetype === 'creator' ? '组织型' : sel.card.personality.archetype === 'wall' ? '防守型' : '守门员'}</p></div>
    </div>
    <div class="selected-desc" style="margin:8px 12px 9px">${esc(sel.card.personality.description)}</div>
    <div style="padding:0 12px 2px"><div class="trait-row">${traits.map(([k, v]) => `<div class="trait"><span>${k}</span><b class="${v >= 1.15 ? 'hot' : ''}">×${v.toFixed(2)}</b></div>`).join('')}</div>
    <div class="attr-table">${attrs.map(([k, kind, v]) => `<div class="attr-item"><span>${k}</span><i style="--v:${v}"></i><em>${v}</em></div>`).join('')}</div>
    ${skill ? `<button class="skill-button" id="selected-skill-btn" data-testid="selected-skill" ${chk && chk.ok ? '' : 'disabled'} title="${esc(chk && !chk.ok ? chk.reason : '点击或按 R 释放绝招')}"><span>✦ ${esc(skill.name)} <small>· 消耗 ${skill.energyCost} 能量 / 冷却 ${skill.cooldownMs / 1000}s</small></span><span style="font-family:var(--font-num);font-size:11px">${sel.skillCooldownMs > 0 ? `冷却 ${(sel.skillCooldownMs / 1000).toFixed(1)}s` : sel.energy >= skill.energyCost ? (chk?.ok ? 'READY · 可释放' : '待持球进前场') : `能量 ${Math.floor(sel.energy)}/${skill.energyCost}`}</span></button>
    <div style="font-size:10px;color:var(--text-mute);margin-top:6px;line-height:1.5">${chk && !chk.ok ? `当前：${esc(chk.reason)}。` : '真弧线弹道 · 门将可识破或扑救；起手即消耗能量并进入冷却。'}</div>` : `<div style="font-size:10.5px;color:var(--text-mute);line-height:1.5">该球员无专属绝招；普通射门与传球仍会因技术属性与个性产生差异。</div>`}
    </div>`;
}

/** 低频刷新：战术高亮与剩余时间、对手分析、战报流。 */
let tacticKey = '';
export function updateTacticsAndIntel(match: Match): void {
  const team = match.controlled;
  const def = TACTIC_BY_ID[team.tacticId];
  const remain = Number.isFinite(team.tacticUntilMs) ? Math.max(0, team.tacticUntilMs - match.totalClockMs) : null;
  const key = `${team.tacticId}-${remain === null ? 'inf' : Math.ceil(remain / 250)}-${team.formation.id}-${match.stage}-${match.pauseReason}-${match.half}`;
  if (tacticKey === key) return;
  tacticKey = key;
  document.getElementById('tactic-now-name')!.textContent = def.name;
  document.getElementById('tactic-now-time')!.textContent = remain === null ? '常驻 · 可随时切换' : `效果剩余 ${Math.ceil(remain / 1000)}s → 后自动回均衡`;
  document.getElementById('tactic-desc')!.textContent = def.summary;
  document.querySelectorAll<HTMLElement>('[data-tactic]').forEach((b) => {
    b.classList.toggle('active', b.dataset.tactic === team.tacticId);
  });
  document.querySelectorAll<HTMLElement>('[data-formation]').forEach((b) => {
    b.classList.toggle('active', b.dataset.formation === team.formation.id);
  });
  renderIntel(match);
}

function renderIntel(match: Match): void {
  const el = document.getElementById('intel-body');
  if (!el) return;
  const me = match.controlled;
  const opp = match.opponent;
  const practice = match.mode === 'practice';
  const oppTactic = TACTIC_BY_ID[opp.tacticId];
  const passPct = me.passes > 0 ? `${Math.round((me.passesCompleted / me.passes) * 100)}%` : '—';
  const notePct = opp.passes > 0 ? `${Math.round((opp.passesCompleted / opp.passes) * 100)}%` : '—';
  const threat = [...opp.players].sort((a, b) => b.stats.shots + b.stats.goals * 2 - (a.stats.shots + a.stats.goals * 2))[0];
  const holder = match.carrierId ? match.player(match.carrierId) : null;
  const skillOwner = me.players.find((p) => p.card.signatureSkillId);
  const myTactic = TACTIC_BY_ID[me.tacticId];
  const myParams = myTactic.params;
  let alert = '球权开放 · 正在争夺';
  let alertCls = '';
  if (holder) {
    if (holder.team === me.index) {
      alert = `${holder.card.name} 持球推进`; alertCls = 'amber';
    } else {
      alert = `${opp.data.name} ${holder.card.name} 持球`; alertCls = practice ? 'cyan' : 'warn';
    }
    if (holder.team === me.index && myParams.counter > 0.5) alert += ' · 反击模式';
  }
  el.innerHTML = `
    <div class="intel-row"><span class="label">场上态势</span><span class="val ${alertCls}">${esc(alert)}</span></div>
    ${practice
      ? `<div class="intel-row"><span class="label">陪练对手</span><span class="val cyan">${esc(opp.players[0]?.card.name ?? '守门员')} · 自主 AI 守门员</span></div>
         <div class="intel-row"><span class="label">被识破 / 扑救</span><span class="val">扑救 ${opp.saves} 次 · 射正 ${me.shotsOnTarget}</span></div>`
      : `<div class="intel-row"><span class="label">对方战术</span><span class="val cyan" data-testid="intel-opp-tactic">${esc(oppTactic.name)}</span></div>
         <div class="intel-row"><span class="label">对手威胁点</span><span class="val ${alertCls}">${threat ? `#${threat.card.number} ${esc(threat.card.name)} · ${threat.stats.shots} 射 ${threat.stats.goals} 球` : '—'}</span></div>
         <div class="intel-row"><span class="label">对方门将</span><span class="val">已扑救 ${opp.saves} 次</span></div>`}
    <div class="intel-split">
      <div class="intel-cell"><span>我方控球 <em>${fmtCount(me.possessionMs)}</em></span><div class="bar"><i class="home" style="width:${Math.round(100 * me.possessionMs / Math.max(1, me.possessionMs + opp.possessionMs))}%"></i><i class="away" style="width:${Math.round(100 * opp.possessionMs / Math.max(1, me.possessionMs + opp.possessionMs))}%"></i></div></div>
      <div class="intel-cell"><span>我方传球成功率 <em>${passPct}</em></span><div class="bar"><i class="home" style="width:${me.passes > 0 ? Math.round(100 * me.passesCompleted / me.passes) : 0}%"></i></div></div>
      <div class="intel-cell"><span>射门 / 射正 <em>${me.shots} / ${me.shotsOnTarget}</em></span><div class="bar"><i class="home" style="width:${me.shots > 0 ? Math.round(100 * me.shotsOnTarget / me.shots) : 0}%"></i></div></div>
      <div class="intel-cell"><span>抢断 / 拦截 <em>${me.tacklesWon} / ${me.interceptions}</em></span><div class="bar"><i class="home" style="width:${Math.min(100, me.tacklesWon * 12 + me.interceptions * 8)}%"></i></div></div>
    </div>
    <div class="intel-row" style="margin-top:2px"><span class="label">下一位交手</span><span class="val ${practice ? 'dim' : ''}">${skillOwner && skillOwner.card.signatureSkillId ? `王牌绝招已用 ${me.skillUses} 次 · 能量 ${Math.floor(skillOwner.energy)}%` : ''}</span></div>
    <div class="intel-row" style="margin-top:0"><span class="label">对手传球成功率</span><span class="val">${notePct} · 抢断 ${opp.tacklesWon} · 拦截 ${opp.interceptions}</span></div>
  `;
  void TACTICS;
  void COMMAND_LABEL;
}

/** 底部战报流（按事件 id 增量渲染）。 */
let lastFeedCount = 0;
export function updateFeed(match: Match): void {
  const el = document.getElementById('feed-stack');
  if (!el) { lastFeedCount = 0; return; }
  const total = match.feedbackSeq;
  if (lastFeedCount === 0) {
    // 初次或换场：全量渲染最近几条
    el.innerHTML = '';
    for (const f of match.feed.slice(-2)) el.insertAdjacentHTML('beforeend', `<div class="feed-item ${f.tone}">${esc(f.text)}</div>`);
    lastFeedCount = total;
  } else if (total !== lastFeedCount) {
    // 新消息：用 feedbackSeq 差推断最新若干条
    el.innerHTML = '';
    for (const f of match.feed.slice(-2)) el.insertAdjacentHTML('beforeend', `<div class="feed-item ${f.tone}">${esc(f.text)}</div>`);
    lastFeedCount = total;
  }
}
export function resetFeedTracking(): void { lastFeedCount = 0; selectedCardKey = ''; tacticKey = ''; }

/** 在球场叠加层上更新浮动名牌（每帧）。 */
let markerEls: Map<string, HTMLElement> = new Map();
let markerMatch: Match | null = null;
export function updateMarkers(match: Match, view: GGOView, selectedId: string | null): void {
  const root = document.getElementById('world-overlay');
  if (!root) return;
  if (markerMatch !== match) {
    markerMatch = match;
    markerEls = new Map();
    root.innerHTML = '';
    for (const team of match.teams) {
      for (const p of team.players) {
        const el = document.createElement('div');
        el.className = `p-marker ${team.index === 0 ? 'home' : 'away'}`;
        el.dataset.marker = p.id;
        el.innerHTML = `<div class="tag"><span class="n">${p.card.number}</span><span class="nm">${esc(p.card.name)}</span><span class="mode" data-marker-mode></span></div><div class="leader-line"></div><div class="reticle"></div>`;
        root.appendChild(el);
        markerEls.set(p.id, el);
      }
    }
  }
  const anchors = view.getHudAnchors();
  for (const a of anchors) {
    const el = markerEls.get(a.id);
    if (!el) continue;
    const controlled = a.team === match.controlledTeam;
    // 对方标记在紧凑视图也显示名字，但不显示长句大脑状态（避免干扰）；只有己方显示简短状态
    let mode = '';
    if (controlled) {
      mode = a.holding ? '持球' : brainShort(a.brain);
    }
    el.className = `p-marker ${a.team === 0 ? 'home' : 'away'} ${a.selected ? 'selected' : ''} ${a.holding ? 'holding' : ''} ${a.visible ? '' : 'hidden'}`;
    // 标记位置：头顶上方（投影点 y 为头顶点；再上移 12px）
    el.style.transform = `translate(${a.x.toFixed(1)}px, ${(a.y - 6).toFixed(1)}px) translate(-50%, -100%)`;
    const modeEl = el.querySelector<HTMLElement>('[data-marker-mode]');
    if (modeEl) {
      modeEl.textContent = mode;
      modeEl.style.display = mode ? '' : 'none';
    }
  }
}

function brainShort(reason: string): string {
  // 解释文本太长时截取指令/战术核心词
  const m = reason.match(/领会「([^」]+)」/);
  if (m) return m[1];
  if (reason.includes('绝招')) return '绝招蓄力';
  if (reason.includes('射门')) return '起脚射门';
  if (reason.includes('传球')) return '出球';
  if (reason.includes('盘带') || reason.includes('突破') || reason.includes('渗透')) return '持球推进';
  if (reason.includes('接应') || reason.includes('前插') || reason.includes('抢点') || reason.includes('前压')) return '无球接应';
  if (reason.includes('抢断') || reason.includes('逼抢') || reason.includes('夹击') || reason.includes('上抢')) return '压迫抢断';
  if (reason.includes('盯防')) return '盯人';
  if (reason.includes('回收') || reason.includes('防守站位') || reason.includes('保护')) return '防守落位';
  if (reason.includes('观察') || reason.includes('线路') || reason.includes('封堵') || reason.includes('横移') || reason.includes('扑救')) return '守门预判';
  if (reason.includes('落点') || reason.includes('球权')) return '争抢球权';
  return reason.slice(0, 6);
}

/** 角标横幅。 */
let bannerTimeout: number | null = null;
export function showGoalBanner(text: { big: string; sub: string; team: number; eyebrow?: string }): void {
  const el = document.getElementById('goal-banner');
  if (!el) return;
  const big = document.getElementById('goal-big')!;
  big.textContent = text.big;
  big.className = `big ${text.team === 0 ? 'home' : 'away'}`;
  document.getElementById('goal-eyebrow')!.textContent = text.eyebrow ?? 'G O A L';
  document.getElementById('goal-sub')!.innerHTML = text.sub;
  el.classList.add('show');
  if (bannerTimeout !== null) window.clearTimeout(bannerTimeout);
  bannerTimeout = window.setTimeout(() => { el.classList.remove('show'); }, 2350);
}
export function hideGoalBanner(): void {
  document.getElementById('goal-banner')?.classList.remove('show');
  if (bannerTimeout !== null) { window.clearTimeout(bannerTimeout); bannerTimeout = null; }
}

/** 中场 / 用户暂停的覆盖层。 */
export function renderPauseOverlay(kind: 'halfTime' | 'userPaused', match: Match, callbacks: { onStartSecondHalf?: () => void; onResume?: () => void; onBackToSetup?: () => void; onResetMatch?: () => void }): void {
  const el = document.getElementById('pause-overlay');
  if (!el) return;
  el.classList.remove('hidden');
  if (kind === 'halfTime') {
    const [a, b] = match.teams;
    const ia = a.players.reduce((s, p) => s + p.stats.shots, 0);
    const ib = b.players.reduce((s, p) => s + p.stats.shots, 0);
    void ia; void ib;
    el.innerHTML = `<div class="half-card" data-testid="halftime-card">
      <div class="hc-top"><div class="eyebrow">HALF TIME · 技战术复盘</div><h2>中场休息</h2><p>比赛时钟暂停。双方球员回到指定站位等待重新开球，你可以在这里查看上半场数据后开始下半场。</p></div>
      <div class="hc-score"><div class="tm"><span class="crest team-crest" style="width:22px;height:26px;font-size:12px;background:var(--ember);color:#1a0b04">${esc(a.data.name.slice(-1))}</span>${esc(a.data.name)}</div><b>${a.score}</b><span class="colon">:</span><b>${b.score}</b><div class="tm right">${esc(b.data.name)}<span class="team-crest" style="width:22px;height:26px;font-size:12px;background:var(--aurora);color:#041519">${esc(b.data.name.slice(-1))}</span></div></div>
      <div class="hc-stats">
        ${halfStat('控球时间', `${fmtCount(a.possessionMs)} / ${fmtCount(b.possessionMs)}`)}
        ${halfStat('射门 · 射正', `${a.shots} (${a.shotsOnTarget}) / ${b.shots} (${b.shotsOnTarget})`)}
        ${halfStat('传球 · 成功率', `${a.passesCompleted}/${a.passes} (${pct(a.passesCompleted, a.passes)}) / ${b.passesCompleted}/${b.passes} (${pct(b.passesCompleted, b.passes)})`)}
        ${halfStat('抢断成功 · 拦截', `${a.tacklesWon} · ${a.interceptions} / ${b.tacklesWon} · ${b.interceptions}`)}
        ${halfStat('门将扑救', `${a.saves} / ${b.saves}`)}
        ${halfStat('绝招使用', `${a.skillUses} / ${b.skillUses}`)}
      </div>
      <div class="hc-actions">
        <button class="btn-ghost" data-pause-action="back">返回部署界面</button>
        <button class="btn-primary" data-pause-action="second-half" data-testid="start-second-half">开始下半场 · 交换开球方 <kbd>空格</kbd></button>
        <div class="hc-hint">下半场双方交换开球权；你的指挥席与球队方向不变。</div>
      </div>
    </div>`;
  } else {
    const a = match.teams[0];
    const b = match.teams[1];
    el.innerHTML = `<div class="half-card" data-testid="pause-card">
      <div class="hc-top"><div class="eyebrow">PAUSED · 赛况冻结</div><h2>已暂停</h2><p>比赛时钟与所有球员动作冻结。当前比分 ${a.score} : ${b.score}，${match.half === 1 ? '上半场' : '下半场'}剩余 ${fmtTime(match.halfRemainingMs)}。</p></div>
      <div class="hc-actions" style="padding-top:18px">
        <button class="btn-ghost" data-pause-action="back">返回部署界面</button>
        <button class="btn-primary" data-pause-action="resume" data-testid="btn-resume">继续比赛 <kbd>Esc</kbd></button>
        <button class="btn-ghost" data-pause-action="restart">重置本场</button>
      </div>
    </div>`;
  }
  el._pauseCallbacks = callbacks;
  if (!el._pauseBound) {
    el._pauseBound = true;
    el.addEventListener('click', (e) => {
      const btn = (e.target as HTMLElement).closest('[data-pause-action]') as HTMLElement | null;
      if (!btn) return;
      const cbs = el._pauseCallbacks ?? {};
      if (btn.dataset.pauseAction === 'second-half') cbs.onStartSecondHalf?.();
      if (btn.dataset.pauseAction === 'resume') cbs.onResume?.();
      if (btn.dataset.pauseAction === 'back') cbs.onBackToSetup?.();
      if (btn.dataset.pauseAction === 'restart') cbs.onResetMatch?.();
    });
  }
}
function halfStat(label: string, value: string): string {
  return `<div class="hc-stat"><span>${label}</span><b>${esc(value)}</b></div>`;
}
export function hidePauseOverlay(): void {
  document.getElementById('pause-overlay')?.classList.add('hidden');
}

declare global {
  interface HTMLElement {
    _pauseCallbacks?: { onStartSecondHalf?: () => void; onResume?: () => void; onBackToSetup?: () => void; onResetMatch?: () => void };
    _pauseBound?: boolean;
  }
}

/** 赛后结算报告：团队对比 + 全部球员表现 + 本场回写战卡 + 导出 JSON。 */
export function renderReport(match: Match, callbacks: { onRematch?: () => void; onBackToSetup?: () => void }, setupState?: { mode?: string }): void {
  const el = document.getElementById('report-overlay');
  if (!el) return;
  el.classList.remove('hidden');
  const s = match.summary();
  const [a, b] = match.teams;
  const practice = match.mode === 'practice';
  const youWon = s.winner === match.controlledTeam;
  const youLost = s.winner !== null && s.winner !== match.controlledTeam;
  const title = practice ? '训练结算' : youWon ? '胜利 · 指挥席奏效' : youLost ? '惜败 · 复盘再战' : '平局 · 难分高下';
  const subtitle = practice
    ? `自由练习不计胜负：你指挥 ${a.data.name} 对 AI 守门员完成了 ${fmtCount(match.totalClockMs)} 训练。`
    : `全场 ${fmtCount(match.totalClockMs)} · ${a.data.name} ${s.score[0]} : ${s.score[1]} ${b.data.name}。本场数据已回写球员战卡（跨场持久化养成在后续阶段）。`;
  const statLine = (label: string, h: number, aw: number, fmt: (v: number) => string): string => {
    const total = h + aw;
    const hp = total > 0 ? (h / total) * 100 : 50;
    return `<div class="stat-line"><span class="vhome">${esc(fmt(h))}</span><span class="sbar"><i class="home" style="width:${hp}%"></i><i class="away" style="width:${100 - hp}%"></i></span><span class="slabel">${esc(label)}</span><span class="vaway" style="display:none"></span><span class="vaway">${esc(fmt(aw))}</span></div>`;
  };
  // 上面的结构为了维持五列网格：vhome | bar | label | vaway? —— 保持简洁：把两侧数字放在 bar 两端
  const line = (label: string, h: number, aw: number, fmtV: (v: number) => string): string => {
    const total = h + aw;
    const hp = total > 0 ? (h / total) * 100 : 50;
    return `<div class="stat-line" style="grid-template-columns:44px 1fr 44px;gap:6px"><span class="vhome" style="grid-column:1;grid-row:1;text-align:center">${esc(fmtV(h))}</span><span class="slabel" style="grid-column:2;text-align:center">${esc(label)}</span><span class="vaway" style="grid-column:3;grid-row:1;text-align:center">${esc(fmtV(aw))}</span><span class="sbar" style="grid-column:1 / span 3;grid-row:2;flex-direction:row"><i class="home" style="width:${hp}%;order:1"></i><i class="away" style="width:${100 - hp}%;order:2"></i></span></div>`;
  };
  void statLine;
  const playerRow = (id: string, team: number): string => {
    const ps: PlayerMatchSummary = s.playerStats[id];
    if (!ps) return '';
    return `<tr class="${team === 1 ? 'away-team' : ''}"><td class="name"><small>#${ps.number}</small>${esc(ps.name)}<span class="pos">${esc(ps.position)}</span></td><td>${ps.goals}</td><td>${ps.shots}/${ps.shotsOnTarget}</td><td>${ps.passesCompleted}/${ps.passes}</td><td>${ps.tacklesWon}/${ps.tackles}</td><td>${ps.interceptions}</td><td>${ps.saves}</td><td>${ps.skillUses}</td><td><span class="rtg">${ps.rating.toFixed(1)}</span></td></tr>`;
  };
  const rowsHome = a.players.map((p) => playerRow(p.id, 0)).join('');
  const rowsAway = b.players.map((p) => playerRow(p.id, 1)).join('');
  el.innerHTML = `<div class="report-sheet" data-testid="report-sheet">
    <div class="report-top">
      <div class="report-title"><div class="eyebrow">${practice ? 'TRAINING REPORT' : 'POST-MATCH REPORT · 赛后结算'}</div><h2>${esc(title)}</h2><p>${esc(subtitle)}</p></div>
      <div class="report-meta"><div><span>模式 / MODE</span><b>${practice ? '自由练习' : 'AI 对战'}</b></div><div><span>总时长</span><b>${fmtCount(match.totalClockMs)}</b></div><div><span>种子</span><b>#${match.seed}</b></div></div>
    </div>
    <div class="report-scoreline">
      <div class="rt"><span class="team-crest" style="width:36px;height:40px;font-size:18px;background:linear-gradient(160deg,var(--ember),#7d2e11);color:#1a0b04">${esc(a.data.name.slice(-1))}</span><div class="rt-txt">${esc(a.data.name)}<small>${esc(a.data.epithet)} · ${practice ? '你的指挥席' : '你的指挥席 · 阵型 ' + esc(a.formation.name)}</small></div></div>
      <div class="rs"><b>${s.score[0]}</b><span>:</span><b>${s.score[1]}</b></div>
      <div class="rt right"><span class="team-crest" style="width:36px;height:40px;font-size:18px;background:linear-gradient(160deg,var(--aurora),#12515a);color:#041519">${esc(b.data.name.slice(-1))}</span><div class="rt-txt">${esc(b.data.name)}<small>${esc(b.data.epithet)} · ${practice ? 'AI 陪练门将' : 'AI 主教练 · 阵型 ' + esc(b.formation.name)}</small></div></div>
    </div>
    <div class="report-grid">
      <div class="report-col">
        <h3>团队数据对比 <small>本场统计口径见文档</small></h3>
        ${line('控球时间', s.possessionMs[0], s.possessionMs[1], (v) => fmtCount(v))}
        ${line('传球成功率', s.passes[0] > 0 ? s.passesCompleted[0] / s.passes[0] : 0, s.passes[1] > 0 ? s.passesCompleted[1] / s.passes[1] : 0, (v) => `${Math.round(v * 100)}%`)}
        ${line('传球次数', s.passes[0], s.passes[1], (v) => String(v))}
        ${line('射门次数', s.shots[0], s.shots[1], (v) => String(v))}
        ${line('射正次数', s.shotsOnTarget[0], s.shotsOnTarget[1], (v) => String(v))}
        ${line('进球', s.score[0], s.score[1], (v) => String(v))}
        ${line('抢断成功', s.tacklesWon[0], s.tacklesWon[1], (v) => String(v))}
        ${line('拦截次数', s.interceptions[0], s.interceptions[1], (v) => String(v))}
        ${line('门将扑救', s.saves[0], s.saves[1], (v) => String(v))}
        ${line('绝招使用', s.skillUses[0], s.skillUses[1], (v) => String(v))}
        <h3 style="margin-top:14px">核心链路核验 <small>真实运行结果</small></h3>
        <div style="font-size:11px;color:var(--text-dim);line-height:1.7">领队指令 <b style="color:var(--amber)">→</b> 大脑理解 <b style="color:var(--amber)">→</b> 自主移动 <b style="color:var(--amber)">→</b> 足球物理 <b style="color:var(--amber)">→</b> 比分与数据。本场记录：指令 ${countEvents(match, ['command'])} 次 · 战术调整 ${countEvents(match, ['tactic'])} 次 · 阵型变更 ${countEvents(match, ['formation'])} 次 · 绝招起手 ${countEvents(match, ['skillCast'])} 次 / 实际出脚 ${countEvents(match, ['skillLaunch'])} 次 · 犯规停表 ${countEvents(match, ['foul'])} 次。</div>
      </div>
      <div class="report-col">
        <h3>球员表现与战卡回写 <small>点击「导出 JSON」可在后续阶段写入养成系统</small></h3>
        <div class="report-table-wrap">
        <table class="report-table" data-testid="report-table">
          <thead><tr><th>球员</th><th>进球</th><th>射门/射正</th><th>传球完/尝试</th><th>抢断成/尝试</th><th>拦截</th><th>扑救</th><th>绝招</th><th>评分</th></tr></thead>
          <tbody>
            <tr class="team-divider"><td colspan="9"><b>${esc(a.data.name)}</b> · 你的指挥席${practice ? '' : ` · ${esc(TACTIC_BY_ID[a.tacticId].name)}`}</td></tr>
            ${rowsHome}
            <tr class="team-divider"><td colspan="9"><b>${esc(b.data.name)}</b> · ${practice ? 'AI 陪练门将' : '对手 AI'}</td></tr>
            ${rowsAway}
          </tbody>
        </table>
        </div>
      </div>
    </div>
    <div class="report-actions">
      <div class="left-note"><b>诚实说明：</b>这是第一阶段验证型原型（TypeScript + Three.js），以实测可运行链路为先；跨场成长、战阵激活、收集与在线等属后续阶段，数据模型已预留。</div>
      <div class="btn-row">
        <button class="btn-ghost" data-report-action="export" data-testid="report-export">导出本场 JSON</button>
        <button class="btn-ghost" data-report-action="back" data-testid="report-back">返回部署界面</button>
        <button class="btn-primary" data-report-action="rematch" data-testid="report-rematch">${practice ? '继续训练（同配置）' : '再来一场（同配置）'} <kbd>↵</kbd></button>
      </div>
    </div>
  </div>`;
  el._reportCallbacks = callbacks;
  if (!el._reportBound) {
    el._reportBound = true;
    el.addEventListener('click', (e) => {
      const btn = (e.target as HTMLElement).closest('[data-report-action]') as HTMLElement | null;
      if (!btn) return;
      const cbs = el._reportCallbacks ?? {};
      switch (btn.dataset.reportAction) {
        case 'rematch': cbs.onRematch?.(); break;
        case 'back': cbs.onBackToSetup?.(); break;
        case 'export': exportReportJson(match); break;
        default: break;
      }
    });
  }
  void setupState;
}
function countEvents(match: Match, types: MatchEvent['type'][]): number {
  let n = 0;
  for (const e of match.eventLog) if (types.includes(e.type)) n++;
  return n;
}
export function hideReport(): void {
  document.getElementById('report-overlay')?.classList.add('hidden');
}

declare global {
  interface HTMLElement {
    _reportCallbacks?: { onRematch?: () => void; onBackToSetup?: () => void };
    _reportBound?: boolean;
  }
}

export function buildReportJson(match: Match): string {
  const s: MatchSummary = match.summary();
  const cards = [0, 1].map((i) => match.teams[i].players.map((p) => ({
    id: p.card.id, name: p.card.name, number: p.card.number, position: p.card.position, slot: p.slot.label,
    team: p.team, stats: p.stats, energy: p.energy, lastMatch: s.playerStats[p.id],
  })));
  return JSON.stringify({
    schema: 'ggo.match-report/0.1',
    generatedAt: new Date().toISOString(),
    engine: 'GGO Stage-1 Prototype (TypeScript + Three.js)',
    seed: match.seed, mode: match.mode, halfMs: match.halfMs, totalClockMs: match.totalClockMs,
    teams: [0, 1].map((i) => ({
      name: match.teams[i].data.name, score: match.teams[i].score, formation: match.teams[i].formation.name, tactic: TACTIC_BY_ID[match.teams[i].tacticId].name,
      players: cards[i],
      teamStats: { possessionMs: match.teams[i].possessionMs, shots: match.teams[i].shots, shotsOnTarget: match.teams[i].shotsOnTarget, passes: match.teams[i].passes, passesCompleted: match.teams[i].passesCompleted, tackles: match.teams[i].tackles, tacklesWon: match.teams[i].tacklesWon, interceptions: match.teams[i].interceptions, saves: match.teams[i].saves, skillUses: match.teams[i].skillUses },
    })),
    summary: s,
    eventCounts: match.eventLog.reduce<Record<string, number>>((acc, e) => { acc[e.type] = (acc[e.type] ?? 0) + 1; return acc; }, {}),
  }, null, 2);
}

export function exportReportJson(match: Match): void {
  const blob = new Blob([buildReportJson(match)], { type: 'application/json;charset=utf-8' });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = `GGO-match-report-seed${match.seed}-${new Date().toISOString().slice(0, 10)}.json`;
  document.body.appendChild(a);
  a.click();
  a.remove();
  setTimeout(() => URL.revokeObjectURL(url), 2000);
}

export function renderPostMatchCardNote(match: Match): void {
  // 将本场数据回写到球队卡片的 lastMatch 字段；成长记录接口预留（不自动升级）
  const s = match.summary();
  for (const p of match.allPlayers()) {
    const out = s.playerStats[p.id];
    p.card.lastMatch = {
      goals: out.goals, shots: out.shots, shotsOnTarget: out.shotsOnTarget, passes: out.passes, passesCompleted: out.passesCompleted,
      tackles: out.tackles, tacklesWon: out.tacklesWon, interceptions: out.interceptions, saves: out.saves, skillUses: out.skillUses, rating: out.rating,
    };
  }
}

void LEADER_SEATS;
void MATCH_LENGTHS;
void POSITION_LABELS;
void isKeeper;
