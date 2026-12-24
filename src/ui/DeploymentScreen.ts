import { FORMATIONS, FORMATION_BY_ID } from '../config/formations';
import { TACTICS, TACTIC_BY_ID } from '../config/tactics';
import { TEAM_BY_ID } from '../config/teams';
import { MATCH_LENGTHS, POSITION_LABELS, ARCHETYPE_LABELS } from '../config/types';
import type { TacticId } from '../config/types';
import type { MatchSetup } from '../sim/match';
import { SKILL_BY_ID } from '../config/skills';

/**
 * 赛前部署界面（§8 流程 1–5）：选择模式 → 选择本队球队 → 6 选 5 装入战箱 → 阵型/战术/时长/规则 → 进入战台。
 * 纯 DOM 渲染，无框架；每次状态变化整体重绘，使用事件委托。
 */
export interface SetupState {
  mode: 'exhibition' | 'practice';
  homeTeamId: string;
  awayTeamId: string;
  formationByTeam: Record<string, string>;
  /** 各队的首发战卡号码（6 选 5） */
  rosterByTeam: Record<string, number[]>;
  homeTacticId: TacticId;
  awayTacticId: TacticId;
  halfMs: number;
  foulsEnabled: boolean;
}

export function defaultSetupState(): SetupState {
  return {
    mode: 'exhibition',
    homeTeamId: 'ember',
    awayTeamId: 'aurora',
    formationByTeam: { ember: 'spear', aurora: 'diamond' },
    rosterByTeam: {
      ember: TEAM_BY_ID.ember.players.slice(0, 5).map((p) => p.number),
      aurora: TEAM_BY_ID.aurora.players.slice(0, 5).map((p) => p.number),
    },
    homeTacticId: 'standard',
    awayTacticId: 'standard',
    halfMs: 45_000,
    foulsEnabled: true,
  };
}

function esc(s: string): string {
  return s.replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c] as string));
}

function avatarStyle(hue: number): string {
  return `background: linear-gradient(165deg, hsl(${hue} 82% 58%) 0%, hsl(${hue} 72% 36%) 58%, hsl(${hue} 62% 22%) 100%)`;
}

export function rosterValid(state: SetupState): { ok: boolean; reason: string } {
  const home = TEAM_BY_ID[state.homeTeamId];
  const away = TEAM_BY_ID[state.awayTeamId];
  const hr = state.rosterByTeam[home.id] ?? [];
  if (hr.length !== 5) return { ok: false, reason: `${home.name} 需装入恰好 5 张战卡（当前 ${hr.length}）` };
  if (!hr.some((n) => home.players.find((p) => p.number === n)?.position === 'GK')) return { ok: false, reason: `${home.name} 必须装入 1 名守门员战卡` };
  if (state.mode === 'exhibition') {
    const ar = state.rosterByTeam[away.id] ?? [];
    if (ar.length !== 5) return { ok: false, reason: `${away.name} 需装入恰好 5 张战卡（当前 ${ar.length}）` };
    if (!ar.some((n) => away.players.find((p) => p.number === n)?.position === 'GK')) return { ok: false, reason: `${away.name} 必须装入 1 名守门员战卡` };
  }
  return { ok: true, reason: '' };
}

export function setupToMatchOptions(state: SetupState): MatchSetup {
  const home = TEAM_BY_ID[state.homeTeamId];
  const away = TEAM_BY_ID[state.awayTeamId];
  return {
    mode: state.mode,
    teamA: home.id,
    teamB: away.id,
    formationA: state.formationByTeam[home.id],
    formationB: state.formationByTeam[away.id],
    tacticA: state.mode === 'practice' ? 'standard' : state.homeTacticId,
    tacticB: state.awayTacticId,
    halfMs: state.halfMs,
    rosterA: [...(state.rosterByTeam[home.id] ?? [])].sort((a, b) => home.players.findIndex((p) => p.number === a) - home.players.findIndex((p) => p.number === b)),
    rosterB: state.mode === 'exhibition' ? [...(state.rosterByTeam[away.id] ?? [])].sort((a, b) => away.players.findIndex((p) => p.number === a) - away.players.findIndex((p) => p.number === b)) : undefined,
    foulsEnabled: state.foulsEnabled,
    coachAI: state.mode === 'exhibition',
  };
}

function teamPanel(state: SetupState, teamId: string, role: 'home' | 'away'): string {
  const team = TEAM_BY_ID[teamId];
  const isPractice = state.mode === 'practice';
  const practiceKeeperOnly = isPractice && role === 'away';
  const roster = state.rosterByTeam[teamId] ?? [];
  const formationId = state.formationByTeam[teamId];
  const shape = FORMATION_BY_ID[formationId]?.shape ?? '';
  const count = practiceKeeperOnly ? 1 : roster.length;
  const pill = role === 'home'
    ? '<span class="team-pill you">你的球队 · 领队席</span>'
    : isPractice
      ? '<span class="team-pill">陪练 AI · 仅守门员</span>'
      : '<span class="team-pill">对方 · AI 主教练</span>';
  const buttons = role === 'home'
    ? `<button class="select-btn active">我方：${esc(team.name)}</button>` +
      `<button class="select-btn" data-action="pick-away" data-team="${team.id}">改为对手</button>`
    : `<button class="select-btn" data-action="pick-home" data-team="${team.id}">改为我方</button>`;
  const cards = team.players.map((p) => {
    const included = practiceKeeperOnly ? p.position === 'GK' : roster.includes(p.number);
    const skill = p.signatureSkillId ? SKILL_BY_ID[p.signatureSkillId] : null;
    const attrs: [string, number][] = [
      ['速度', p.base.speed], ['射门', p.technical.shooting], ['传球', p.technical.passing], ['盘带', p.technical.dribbling],
    ];
    const disabled = practiceKeeperOnly && p.position !== 'GK' ? 'disabled' : '';
    return `
      <button class="card-pick ${included ? 'in' : ''}" data-action="${role === 'home' ? 'toggle-home' : 'toggle-away'}" data-team="${team.id}" data-number="${p.number}" ${disabled} title="${esc(p.personality.description)}">
        <span class="check">✓</span>
        <span class="card-avatar" style="${avatarStyle(p.avatar.hue)}">${esc(p.avatar.monogram)}</span>
        <span class="num">NO.${p.number} · ${POSITION_LABELS[p.position]}</span>
        <span class="nm">${esc(p.name)}</span>
        <span class="role-line"><span class="role">${POSITION_LABELS[p.position]}</span><span class="arch">${ARCHETYPE_LABELS[p.personality.archetype]} · ${esc(p.personality.title)}</span>${skill ? `<span class="sig">绝招</span>` : ''}</span>
        <span class="mini-bars">${attrs.map(([k, v]) => `<span class="mini-attr"><span>${k}</span><i style="--v:${v}"></i><em>${v}</em></span>`).join('')}</span>
      </button>`;
  }).join('');
  const formationSeg = FORMATIONS.map((f) => `<button class="${formationId === f.id ? 'active' : ''}" data-action="formation" data-team="${team.id}" data-id="${f.id}" title="${esc(f.description)}">${esc(f.name)} · ${f.shape}</button>`).join('');
  const desc = FORMATION_BY_ID[formationId]?.description ?? '';
  const name = FORMATION_BY_ID[formationId]?.name ?? '';
  return `
    <section class="team-pick ${team.id} ${role === 'home' ? 'selected' : ''}" data-team-panel="${role}">
      <header class="team-head">
        <div class="team-name-wrap"><span class="team-crest">${esc(team.name.slice(-1))}</span><div><h3>${esc(team.name)}</h3><small>${esc(team.epithet)}</small></div></div>
        ${pill}
      </header>
      <div class="team-actions">${buttons}<span class="team-pill ${role === 'home' ? 'active' : ''}" style="margin-left:auto">战箱 ${count}/5 · 阵型 ${shape}</span></div>
      <div class="roster-grid">${cards}</div>
      ${practiceKeeperOnly
        ? `<div class="formation-desc" style="padding:0 16px 14px;margin-top:0">自由练习：对方仅派出自主 AI 守门员与你 5 名球员对抗，无计时、不计胜负，适合练习传射、阵型与绝招。</div>`
        : `<div class="team-actions" style="padding-top:2px"><span style="font-size:11px;color:var(--text-mute)">阵型</span>${formationSeg}</div>
           <div class="formation-desc" style="padding:8px 16px 14px;margin-top:0"><b>${esc(name)} ${shape}</b> · ${esc(desc)}</div>`}
    </section>`;
}

/** 纯函数：对当前部署状态应用一次点击动作，返回新状态；无需处理的操作返回 null。 */
export function applySetupAction(state: SetupState, target: HTMLElement): SetupState | null {
  const action = target.dataset.action;
  const next: SetupState = { ...state, formationByTeam: { ...state.formationByTeam }, rosterByTeam: { ...state.rosterByTeam } };
  const rawText = (target.textContent ?? '').trim();
  switch (action) {
    case 'mode':
      next.mode = target.dataset.id === 'practice' ? 'practice' : 'exhibition';
      return next;
    case 'pick-home': {
      const id = target.dataset.team!;
      if (!TEAM_BY_ID[id]) return null;
      const prevHome = state.homeTeamId;
      if (id === prevHome) return null;
      next.homeTeamId = id;
      next.awayTeamId = prevHome;
      next.homeTacticId = state.awayTacticId;
      next.awayTacticId = state.homeTacticId;
      return next;
    }
    case 'pick-away': {
      const id = target.dataset.team!;
      if (!TEAM_BY_ID[id] || id === state.awayTeamId) return null;
      const prevAway = state.awayTeamId;
      next.awayTeamId = id;
      next.homeTeamId = prevAway;
      next.homeTacticId = state.awayTacticId;
      next.awayTacticId = state.homeTacticId;
      return next;
    }
    case 'toggle-home':
    case 'toggle-away': {
      const teamId = target.dataset.team!;
      const team = TEAM_BY_ID[teamId];
      const num = Number(target.dataset.number);
      if (!team || !Number.isFinite(num)) return null;
      if (next.mode === 'practice' && action === 'toggle-away') return null;
      const arr = [...(next.rosterByTeam[teamId] ?? [])];
      const idx = arr.indexOf(num);
      if (idx >= 0) {
        arr.splice(idx, 1);
      } else {
        if (arr.length >= 5) arr.shift();
        arr.push(num);
      }
      const hasKeeper = arr.some((n) => team.players.find((p) => p.number === n)?.position === 'GK');
      if (!hasKeeper) {
        const gkNum = team.players.find((p) => p.position === 'GK')!.number;
        if (arr.length >= 5) arr.shift();
        arr.unshift(gkNum);
      }
      const order = team.players.map((p) => p.number);
      arr.sort((a, b) => order.indexOf(a) - order.indexOf(b));
      next.rosterByTeam[teamId] = arr;
      return next;
    }
    case 'formation': {
      const teamId = target.dataset.team!;
      const fid = target.dataset.id!;
      if (!TEAM_BY_ID[teamId] || !FORMATION_BY_ID[fid]) return null;
      next.formationByTeam[teamId] = fid;
      return next;
    }
    case 'tactic': {
      const id = target.dataset.id as TacticId;
      if (!TACTIC_BY_ID[id]) return null;
      next.homeTacticId = id;
      return next;
    }
    case 'length': {
      const ms = Number(target.dataset.ms);
      if (!Number.isFinite(ms) || !MATCH_LENGTHS.some((m) => m.halfMs === ms)) return null;
      next.halfMs = ms;
      return next;
    }
    case 'fouls':
      next.foulsEnabled = !state.foulsEnabled;
      return next;
    default:
      void rawText;
      return null;
  }
}

export function renderSetup(root: HTMLElement, state: SetupState, onStart: (state: SetupState) => void): void {
  const home = TEAM_BY_ID[state.homeTeamId];
  const away = TEAM_BY_ID[state.awayTeamId];
  const valid = rosterValid(state);
  const modes = [
    { id: 'exhibition', title: 'AI 对战 · 完整赛制', desc: '5v5 两个半场、实时指挥、对方 AI 主教练会按比分与场面调整战术。' },
    { id: 'practice', title: '自由练习 · 无计时训练', desc: '你的 5 人 vs AI 陪练守门员，不计时不计胜负，随时重置或结束。' },
  ];
  const tactics = TACTICS.map((t) => `<button class="${state.homeTacticId === t.id ? 'active' : ''}" data-action="tactic" data-id="${t.id}" title="${esc(t.summary)}">${esc(t.name)}</button>`).join('');
  const lengths = MATCH_LENGTHS.map((m) => `<button class="${state.halfMs === m.halfMs ? 'active' : ''}" data-action="length" data-ms="${m.halfMs}">${esc(m.label)}</button>`).join('');
  root.innerHTML = `
    <div class="setup-inner">
      <div class="brand-row">
        <div class="brand"><span class="brand-mark"><span></span></span><div class="brand-copy"><strong>GGO 智能足球</strong><span>LEADER COMMAND TERMINAL</span></div></div>
        <span class="stage-tag"><b>第一阶段原型</b>可运行验证版 · 非 Unity 成品</span>
      </div>
      <div class="setup-hero">
        <div>
          <h1>执掌一支会思考的<br><em>微型机器人球队。</em></h1>
          <p>你不直接操控球员。你是领队：下达战术、点名指挥、切换阵型，场上的 GGO 球员用各自的大脑理解、跑位、传球、射门和防守。</p>
        </div>
        <div class="hero-keys">
          <div><b>2 × 5</b><span>GGO 自主球员</span></div>
          <div><b>4.0m</b><span>微缩科技战台</span></div>
          <div><b>12 + 8</b><span>基础 / 战术指令</span></div>
          <div><b>×1</b><span>弧线绝招机制</span></div>
        </div>
      </div>

      <div>
        <div class="setup-section-head"><h2>01 · 选择模式</h2><span>比赛模式</span><span class="line"></span></div>
        <div class="mode-row">
          ${modes.map((m) => `<button class="mode-card ${state.mode === m.id ? 'active' : ''}" data-action="mode" data-id="${m.id}" data-testid="mode-${m.id}"><b>${esc(m.title)}</b><span>${esc(m.desc)}</span></button>`).join('')}
        </div>
      </div>

      <div>
        <div class="setup-section-head"><h2>02 · 选择球队与装入战卡</h2><span>每队 6 张战卡中选 5 张首发，装入 5 个战箱插槽</span><span class="line"></span></div>
        <div class="setup-grid">
          ${teamPanel(state, home.id, 'home')}
          ${teamPanel(state, away.id, 'away')}
        </div>
      </div>

      <div>
        <div class="setup-section-head"><h2>03 · 配置战术与比赛规则</h2><span>赛前选定，进入比赛后仍可临场调整阵型与战术</span><span class="line"></span></div>
        <div class="setup-bottom">
          <div class="setup-option">
            <h4>我方赛前战术部署</h4>
            <div class="seg">${tactics}</div>
            <div class="formation-desc">${esc(state.mode === 'practice' ? '自由练习中战术仍会影响我方跑位、传球与逼抢，但不会计时。' : TACTIC_BY_ID[state.homeTacticId].summary)}</div>
          </div>
          <div class="setup-option">
            <h4>${state.mode === 'exhibition' ? '比赛时长（每半场）' : '训练设置'}</h4>
            <div class="seg">${lengths}</div>
            <div class="formation-desc">${state.mode === 'exhibition' ? '中场休息可查看数据后再开始下半场；全场共两个半场。' : '自由练习不计时，下方时长选择不生效。'}</div>
            <div class="seg" style="margin-top:8px">
              <button class="${state.foulsEnabled ? 'active' : ''}" data-action="fouls" data-testid="fouls-toggle">简化犯规判罚：${state.foulsEnabled ? '开' : '关'}</button>
            </div>
            <div class="formation-desc">莽撞抢断可能吹罚任意球（不判点球/不出牌），为工程简化规则，可关闭。</div>
          </div>
          <div class="setup-cta">
            <button class="cta-primary" data-action="start" data-testid="start-match" ${valid.ok ? '' : 'disabled'}>进入战台 · 领队就位 <span>DEPLOY →</span></button>
            <div class="cta-note" data-testid="setup-lineup-summary">${valid.ok ? `对阵：${esc(home.name)}（你的指挥席） vs ${esc(away.name)}（${state.mode === 'practice' ? 'AI 陪练门将' : 'AI 主教练'}）` : esc(valid.reason)}</div>
          </div>
        </div>
      </div>

      <div class="setup-footnote">
        <span><b>原创声明</b>：球队、球员、绝招与数值均为本项目原创设定，非《超智能足球》官方素材。</span>
        <span><b>操作</b>：点击球员 / 名单选人 · W A S D 位移 · Shift / C 加减速 · F 传球 · G 射门 · V 抢断 · B 拦截 · H 回防 · J 守门 · R 绝招 · Z 换阵型 · 1–8 / 0 战术</span>
        <span><b>建议</b>：使用桌面端 Chrome / Edge，开启硬件加速体验 WebGL 3D 与合成音效。</span>
      </div>
    </div>`;

  // 事件委托：单一 click 监听，每次都以 root._setupState 为当前状态
  root._setupState = state;
  root._setupOnStart = onStart;
  if (!root._setupBound) {
    root._setupBound = true;
    root.addEventListener('click', (e) => {
      const target = (e.target as HTMLElement).closest('[data-action]') as HTMLElement | null;
      if (!target || (target as HTMLButtonElement).disabled) return;
      const cur = root._setupState!;
      if (target.dataset.action === 'start') {
        if (rosterValid(cur).ok) root._setupOnStart?.(cur);
        return;
      }
      const next = applySetupAction(cur, target);
      if (next) renderSetup(root, next, root._setupOnStart!);
    });
  }
}

declare global {
  interface HTMLElement {
    _setupState?: SetupState;
    _setupOnStart?: (state: SetupState) => void;
    _setupBound?: boolean;
  }
}
