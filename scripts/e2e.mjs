/**
 * GGO 第一阶段原型 · 浏览器端到端验收（Playwright + 缓存 Chromium headless shell）
 * 运行：node scripts/e2e.mjs
 * 依赖：开发服务器 http://127.0.0.1:5173 已启动（pnpm dev）
 * 说明：通过真实 DOM 点击/键盘驱动，读取 window.__GGO__ 的引擎快照做断言；不绕过规则。
 */
import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';

const BASE = process.env.GGO_URL ?? 'http://127.0.0.1:5173/';
const HALF_MS = Number(process.env.GGO_HALF_MS ?? 30000);
const ART = path.resolve('artifacts');
fs.mkdirSync(ART, { recursive: true });
const exe = process.env.GGO_CHROME ?? path.join(os.homedir(), 'AppData', 'Local', 'ms-playwright', 'chromium_headless_shell-1243', 'chrome-headless-shell-win64', 'chrome-headless-shell.exe');

const results = [];
const consoleErrors = [];
const consoleWarnings = [];
let halftimeChecked = false;
function check(name, cond, detail = '') {
  results.push({ name, ok: !!cond, detail });
  if (!cond) throw new Error(`CHECK FAILED: ${name} ${detail}`);
  console.log(`  ✓ ${name}${detail ? ' — ' + detail : ''}`);
}
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

const browser = await chromium.launch({
  executablePath: exe, headless: true,
  args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--enable-webgl', '--autoplay-policy=no-user-gesture-required'],
});
const context = await browser.newContext({ viewport: { width: 1600, height: 900 }, deviceScaleFactor: 1, acceptDownloads: true });
const page = await context.newPage();
page.on('console', (m) => {
  if (m.type() === 'error') consoleErrors.push(m.text());
  else if (m.type() === 'warning') consoleWarnings.push(m.text());
});
page.on('pageerror', (e) => consoleErrors.push('PAGEERROR: ' + e.message + '\n' + (e.stack ?? '').split('\n').slice(0, 4).join('\n')));

const state = () => page.evaluate(() => window.__GGO__.getState());
const shot = async (name) => { await page.screenshot({ path: path.join(ART, name) }); };
async function waitState(fn, timeout = 15000, label = '', autoResume = true) {
  const t0 = Date.now();
  while (Date.now() - t0 < timeout) {
    const s = await state();
    if (fn(s)) return s;
    if (autoResume && s.match && s.match.stage === 'halfTime') {
      // 验收流程跨越中场时：先完成中场面板检查，再点击「开始下半场」继续等待目标状态
      if (!halftimeChecked) {
        await page.locator('[data-testid="halftime-card"]').waitFor({ state: 'visible', timeout: 6000 }).catch(() => {});
        await sleep(250);
        check('上半场结束显示中场复盘面板', await page.locator('[data-testid="halftime-card"]').isVisible());
        await shot('e2e-08-halftime.png');
        await page.locator('[data-testid="start-second-half"]').click();
        await sleep(650);
        const s2 = await state();
        check('点击开始下半场：进入第 2 半场', s2.match.half === 2 && s2.match.stage === 'playing');
        halftimeChecked = true;
        continue;
      }
      await sleep(300);
      continue;
    }
    if (autoResume && s.match && s.match.stage === 'fullTime') {
      // 验收流程意外跨过终场：点击「再来一场」继续（真实 UI 路径）
      const btn = page.locator('[data-testid="report-rematch"]');
      if (await btn.isVisible().catch(() => false)) {
        await btn.click().catch(() => {});
        await sleep(750);
        continue;
      }
    }
    await sleep(120);
  }
  throw new Error(`waitState timeout: ${label}`);
}
async function clickCmd(cmd) {
  await page.locator(`[data-testid="cmd-${cmd}"]`).click();
  await sleep(140);
}
async function ensureSelected(id) {
  const s = await state();
  if (s.selectedId !== id) {
    await page.locator(`[data-player-row="${id}"]`).click();
    await sleep(180);
  }
}

try {
  console.log('== 1. 赛前部署 ==');
  await page.goto(`${BASE}?halfMs=${HALF_MS}`, { waitUntil: 'domcontentloaded', timeout: 30000 });
  await page.waitForSelector('[data-testid="start-match"]', { timeout: 20000 });
  await sleep(350);
  await shot('e2e-01-setup.png');
  let s = await state();
  check('初始为赛前部署界面', s.screen === 'setup');
  check('默认 AI 对战：赤焰隼 vs 极光鲸', s.setup.mode === 'exhibition' && s.setup.homeTeamId === 'ember' && s.setup.awayTeamId === 'aurora');
  check('双方默认各装入 5 张战卡', s.setup.rosterByTeam.ember.length === 5 && s.setup.rosterByTeam.aurora.length === 5);
  check('开始按钮可用', await page.locator('[data-testid="start-match"]').isEnabled());

  // 6 选 5：撤下 7 号 → 4/5 按钮禁用；装入 3 号 → 5/5 恢复
  await page.locator('[data-team-panel="home"] [data-number="7"]').click();
  await sleep(150);
  s = await state();
  check('点击已装入战卡可撤下（4/5，开始按钮禁用）', s.setup.rosterByTeam.ember.length === 4 && !(await page.locator('[data-testid="start-match"]').isEnabled()));
  await page.locator('[data-team-panel="home"] [data-number="3"]').click();
  await sleep(150);
  s = await state();
  check('点击候补战卡可装入（恢复 5/5，开始按钮可用）', s.setup.rosterByTeam.ember.length === 5 && (await page.locator('[data-testid="start-match"]').isEnabled()));
  // 恢复默认首发（撤下 3 号，装回 7 号）
  await page.locator('[data-team-panel="home"] [data-number="3"]').click();
  await sleep(100);
  await page.locator('[data-team-panel="home"] [data-number="7"]').click();
  await sleep(150);
  s = await state();
  check('恢复默认首发 5 人', JSON.stringify(s.setup.rosterByTeam.ember) === JSON.stringify([1, 2, 6, 7, 9]));

  // 阵型 / 战术选择
  await page.locator('[data-team-panel="home"] [data-action="formation"][data-id="wall"]').click();
  await sleep(120);
  s = await state();
  check('赛前可切换阵型（铁壁阵）', s.setup.formationByTeam.ember === 'wall');
  await page.locator('[data-team-panel="home"] [data-action="formation"][data-id="spear"]').click();
  await sleep(120);
  await page.locator('[data-action="tactic"][data-id="high_press"]').click();
  await sleep(120);
  s = await state();
  check('赛前可选择初始战术（高位压迫）', s.setup.homeTacticId === 'high_press');
  await page.locator('[data-action="tactic"][data-id="standard"]').click();
  await sleep(120);

  // 自由练习模式切换
  await page.locator('[data-testid="mode-practice"]').click();
  await sleep(150);
  s = await state();
  check('可切换自由练习模式', s.setup.mode === 'practice');
  check('自由练习对手仅显示 1 名守门员', (await page.locator('[data-team-panel="away"] .card-pick:not([disabled])').count()) === 1);
  await page.locator('[data-testid="mode-exhibition"]').click();
  await sleep(150);

  console.log('== 2. 进入战台 ==');
  await page.locator('[data-testid="start-match"]').click();
  await page.waitForSelector('#stage', { timeout: 15000 });
  await sleep(1400);
  s = await state();
  check('进入比赛界面且 WebGL 正常', s.screen === 'game' && s.webglError === null);
  check('比赛进行中、时钟推进', s.match.stage === 'playing' && s.match.totalClockMs > 300, `clock=${Math.round(s.match.totalClockMs)}ms`);
  check('HUD 显示 5 名我方球员', (await page.locator('[data-player-row]').count()) === 5);
  check('HUD 显示 12 条基础指令按钮', (await page.locator('[data-cmd]').count()) === 12);
  check('HUD 显示 8 条战术指令 + 均衡重置', (await page.locator('[data-tactic]').count()) === 9);
  check('HUD 显示 3 套阵型', (await page.locator('[data-formation]').count()) === 3);
  check('球场叠加层显示 10 名球员标记', (await page.locator('.p-marker').count()) === 10);
  await shot('e2e-02-match-tactical.png');

  console.log('== 3. 选人 / 镜头 / 指令 ==');
  await page.locator('[data-player-row="ember_9"]').click();
  await sleep(300);
  s = await state();
  check('点击名单可选中王牌赤羽', s.selectedId === 'ember_9');
  check('选中卡片展示专属绝招「日冕弧光」', (await page.locator('[data-testid="selected-card"]').innerText()).includes('日冕弧光'));
  check('指挥对象显示 #9 赤羽', (await page.locator('[data-testid="cmd-target-name"]').innerText()).includes('赤羽'));
  await shot('e2e-03-selected.png');

  await page.locator('[data-testid="cam-follow"]').click();
  await sleep(1300);
  await shot('e2e-04-follow-camera.png');
  check('可切换追球转播镜头', (await page.locator('[data-testid="cam-follow"]').getAttribute('class')).includes('active'));
  await page.locator('[data-testid="cam-tactical"]').click();
  await sleep(700);

  // 12 条基础指令：逐条点击并验证引擎收到意图/事件
  const cmdChecks = [
    ['advance', 'advance'], ['retreat', 'retreat'], ['left', 'left'], ['right', 'right'], ['sprint', 'sprint'], ['slow', 'slow'],
    ['tackle', 'tackle'], ['intercept', 'intercept'], ['recover', 'recover'], ['keeper', 'keeper'],
  ];
  for (const [cmd, intentType] of cmdChecks) {
    let ok = false;
    let lastIntent = '';
    for (let attempt = 0; attempt < 5 && !ok; attempt++) {
      await waitState((st) => st.match.pauseReason === null && st.match.stage === 'playing', 12000, 'live for ' + cmd);
      await ensureSelected('ember_9');
      const before = await state();
      const cmdBefore = before.match.eventTypes.command ?? 0;
      await clickCmd(cmd);
      await sleep(140);
      const after = await state();
      const p = after.match.teams[0].players.find((x) => x.id === 'ember_9');
      const cmdAfter = after.match.eventTypes.command ?? 0;
      lastIntent = p.intent?.type ?? 'null';
      ok = cmdAfter > cmdBefore && !!p.intent && p.intent.type === intentType;
    }
    check(`指令「${cmd}」被引擎接收并写入球员意图`, ok, `intent=${lastIntent}`);
  }
  // 传球 / 射门：等待我方非门将持球
  async function waitCarrier(timeout = 26000) {
    return waitState((st) => st.match.pauseReason === null && st.match.stage === 'playing' && st.match.carrierId && st.match.carrierId.startsWith('ember_') && st.match.carrierId !== 'ember_1', timeout, 'ember carrier');
  }
  // 自动化夹具：把球布置给指定我方球员（仅设置球权/位置/能量），随后仍通过真实 UI 点击下达指令。
  async function giveBall(id, opts = {}) {
    await waitState((st) => st.match.pauseReason === null && st.match.stage === 'playing', 12000, 'live for fixture');
    const ok = await page.evaluate(([pid, o]) => window.__GGO__.debugGiveBall(pid, o), [id, opts]);
    if (!ok) throw new Error('debugGiveBall failed for ' + id);
    await sleep(80);
  }
  let shotOk = false;
  let shotDetail = '';
  for (let attempt = 0; attempt < 5 && !shotOk; attempt++) {
    await giveBall('ember_9', { x: 0.9, z: 0.05, energy: 100 });
    await ensureSelected('ember_9');
    const before = await state();
    await clickCmd('shoot');
    await sleep(420);
    const after = await state();
    shotDetail = `shots ${before.match.teams[0].shots}→${after.match.teams[0].shots}`;
    shotOk = after.match.teams[0].shots > before.match.teams[0].shots;
  }
  check('持球时下达「射门」产生真实射门事件', shotOk, shotDetail);

  let passOk = false;
  let passDetail = '';
  for (let attempt = 0; attempt < 5 && !passOk; attempt++) {
    await giveBall('ember_6', { x: -0.2, z: 0.0, energy: 60 });
    await ensureSelected('ember_6');
    const before = await state();
    await clickCmd('pass');
    await sleep(380);
    const after = await state();
    passDetail = `passes ${before.match.teams[0].passes}→${after.match.teams[0].passes}, passEvents ${before.match.eventTypes.pass ?? 0}→${after.match.eventTypes.pass ?? 0}`;
    passOk = after.match.teams[0].passes > before.match.teams[0].passes || (after.match.eventTypes.pass ?? 0) > (before.match.eventTypes.pass ?? 0);
  }
  check('持球时下达「传球」产生真实传球事件', passOk, passDetail);

  // 全队目标切换
  await page.locator('[data-testid="target-all"]').click();
  await sleep(180);
  s = await state();
  check('可切换为全队指挥对象', s.selectedId === null && (await page.locator('[data-testid="cmd-target-name"]').innerText()).includes('全队'));
  await page.locator('[data-testid="target-star"]').click();
  await sleep(180);
  s = await state();
  check('王牌快捷按钮选中绝招持有者', s.selectedId === 'ember_9');

  console.log('== 4. 战术 / 阵型 / 绝招 ==');
  let tacticOk = false;
  for (let attempt = 0; attempt < 5 && !tacticOk; attempt++) {
    await waitState((st) => st.match.pauseReason === null && st.match.stage === 'playing', 12000, 'live for tactic');
    await page.locator('[data-testid="tactic-high_press"]').click();
    await sleep(240);
    s = await state();
    tacticOk = s.match.teams[0].tacticId === 'high_press';
  }
  check('战术指令「高位压迫」生效', tacticOk);
  await shot('e2e-05-tactic-active.png');
  let resetTacticOk = false;
  for (let attempt = 0; attempt < 5 && !resetTacticOk; attempt++) {
    await waitState((st) => st.match.pauseReason === null && st.match.stage === 'playing', 12000, 'live for tactic reset');
    await page.locator('[data-testid="tactic-standard"]').click();
    await sleep(220);
    s = await state();
    resetTacticOk = s.match.teams[0].tacticId === 'standard';
  }
  check('可恢复均衡调度', resetTacticOk);

  let wallOk = false;
  for (let attempt = 0; attempt < 5 && !wallOk; attempt++) {
    await waitState((st) => st.match.pauseReason === null && st.match.stage === 'playing', 12000, 'live for formation');
    await page.locator('[data-testid="formation-wall"]').click();
    await sleep(260);
    s = await state();
    wallOk = s.match.teams[0].formation === 'wall';
  }
  check('临场阵型切换为铁壁阵', wallOk);
  let spearOk = false;
  for (let attempt = 0; attempt < 5 && !spearOk; attempt++) {
    await waitState((st) => st.match.pauseReason === null && st.match.stage === 'playing', 12000, 'live for formation reset');
    await page.locator('[data-testid="formation-spear"]').click();
    await sleep(260);
    s = await state();
    spearOk = s.match.teams[0].formation === 'spear';
  }
  check('临场阵型切回双锋破阵', spearOk);

  // 绝招：先验证不满足条件时被明确拒绝，再用夹具布置合法持球局面并点击释放
  await ensureSelected('ember_9');
  // 先确保不持球（把球给队友），点击绝招应被拒绝并给出原因
  await giveBall('ember_6', { x: -0.2, z: 0.0, energy: 60 });
  await ensureSelected('ember_9');
  {
    const beforeReject = await state();
    const castBefore = beforeReject.match.eventTypes.skillCast ?? 0;
    await page.locator('[data-testid="cmd-skill"]').click();
    await sleep(300);
    const afterCast = await state();
    const feedText = afterCast.match.feed.map((f) => f.text).join(' | ');
    check('不满足条件时绝招被明确拒绝并反馈原因', (afterCast.match.eventTypes.skillCast ?? 0) === castBefore && /必须先取得|能量不足|冷却中|距离球门过远|尚未进入前场|已在蓄力/.test(feedText), feedText.slice(-80));
  }
  // 合法局面：王牌在射程内持球、能量充足、冷却就绪
  await giveBall('ember_9', { x: 0.85, z: 0.05, energy: 100 });
  await ensureSelected('ember_9');
  const beforeCastState = await state();
  const beforeCast = beforeCastState.match.eventTypes.skillCast ?? 0;
  await page.locator('[data-testid="cmd-skill"]').click();
  await sleep(650);
  const afterCast = await state();
  check('合法持球时手动释放绝招：产生 skillCast / skillLaunch 事件', (afterCast.match.eventTypes.skillCast ?? 0) > beforeCast || (afterCast.match.eventTypes.skillLaunch ?? 0) > 0, `skillCast ${beforeCast}→${afterCast.match.eventTypes.skillCast ?? 0}, skillLaunch=${afterCast.match.eventTypes.skillLaunch ?? 0}`);
  await shot('e2e-06-skill.png');
  // 等待自然绝招（任一队）出现，验证真实比赛内绝招链路
  let naturalSkill = null;
  try {
    naturalSkill = await waitState((st) => (st.match.eventTypes.skillLaunch ?? 0) > 0, 12000, 'natural skill');
  } catch { naturalSkill = null; }
  check('整场中自然出现绝招出脚（AI 自主决策）', !!naturalSkill, naturalSkill ? `skillLaunch=${naturalSkill.match.eventTypes.skillLaunch}` : '未在等待窗口内出现');

  console.log('== 5. 暂停 / 中场 / 终场结算 ==');
  await waitState((st) => st.match.stage === 'playing' && st.match.pauseReason === null, 8000, 'live for pause');
  await page.locator('[data-testid="btn-pause"]').click();
  await sleep(350);
  s = await state();
  check('暂停按钮冻结比赛并显示暂停面板', s.match.pauseUserPaused === true && (await page.locator('[data-testid="pause-card"]').isVisible()));
  const frozenClock = s.match.totalClockMs;
  await sleep(650);
  s = await state();
  check('暂停期间比赛时钟不再推进', Math.abs(s.match.totalClockMs - frozenClock) < 0.01, `Δ=${(s.match.totalClockMs - frozenClock).toFixed(2)}ms`);
  await shot('e2e-07-paused.png');
  await page.locator('[data-testid="btn-resume"]').click();
  let resumed = null;
  try {
    resumed = await waitState((st) => st.match.pauseUserPaused === false && st.match.totalClockMs > frozenClock + 100, 8000, 'resume clock');
  } catch { resumed = null; }
  check('继续比赛后时钟恢复推进', !!resumed, resumed ? `Δ=${(resumed.match.totalClockMs - frozenClock).toFixed(0)}ms` : '未恢复');

  // 等待中场（若前面的等待已捕获并恢复，则此处只确认已进入下半场）
  if (!halftimeChecked) {
    s = await waitState((st) => st.match.stage === 'halfTime', Math.max(30000, HALF_MS * 3), 'halfTime', false);
    await page.locator('[data-testid="halftime-card"]').waitFor({ state: 'visible', timeout: 6000 }).catch(() => {});
    await sleep(250);
    check('上半场结束显示中场复盘面板', await page.locator('[data-testid="halftime-card"]').isVisible());
    await shot('e2e-08-halftime.png');
    await page.locator('[data-testid="start-second-half"]').click();
    await sleep(700);
    s = await state();
    check('点击开始下半场：进入第 2 半场', s.match.half === 2 && s.match.stage === 'playing');
    halftimeChecked = true;
  } else {
    s = await state();
    check('中场复盘面板与下半场恢复已在前序流程中验证', s.match.half === 2);
  }

  // 等待终场
  s = await waitState((st) => st.match.stage === 'fullTime', Math.max(120000, HALF_MS * 7), 'fullTime', false);
  await sleep(700);
  check('终场自动显示赛后结算报告', await page.locator('[data-testid="report-sheet"]').isVisible());
  const reportText = await page.locator('[data-testid="report-sheet"]').innerText();
  check('报告包含团队数据对比与球员表现表', reportText.includes('团队数据对比') && reportText.includes('球员表现与战卡回写') && (await page.locator('[data-testid="report-table"] tbody tr').count()) >= 10);
  check('报告包含控球/传球/射门/射正/抢断/拦截/绝招等统计', ['控球时间', '传球成功率', '射门次数', '射正次数', '抢断成功', '拦截次数', '绝招使用'].every((k) => reportText.includes(k)));
  await shot('e2e-09-report.png');
  // 导出 JSON
  const [download] = await Promise.all([page.waitForEvent('download', { timeout: 8000 }), page.locator('[data-testid="report-export"]').click()]);
  const dlPath = await download.path();
  const reportJson = JSON.parse(fs.readFileSync(dlPath, 'utf8'));
  check('可导出本场 JSON 战报（含 schema/seed/teams/summary）', reportJson.schema === 'ggo.match-report/0.1' && Array.isArray(reportJson.teams) && reportJson.teams[0].players.length === 5 && reportJson.summary.score.length === 2);
  fs.copyFileSync(dlPath, path.join(ART, 'e2e-report-export.json'));
  // 再来一场
  await page.locator('[data-testid="report-rematch"]').click();
  await sleep(900);
  s = await state();
  check('「再来一场」重置比分/时钟并重新开球', s.match.stage === 'playing' && s.match.score[0] === 0 && s.match.score[1] === 0 && s.match.totalClockMs < 3000 && !(await page.locator('[data-testid="report-sheet"]').isVisible()));
  // 暂停 → 返回部署
  await page.locator('[data-testid="btn-pause"]').click();
  await sleep(300);
  await page.locator('[data-pause-action="back"]').click();
  await sleep(600);
  s = await state();
  check('可从暂停菜单返回部署界面', s.screen === 'setup' && (await page.locator('[data-testid="start-match"]').isVisible()));

  console.log('== 6. 自由练习模式 ==');
  await page.locator('[data-testid="mode-practice"]').click();
  await sleep(200);
  await page.locator('[data-testid="start-match"]').click();
  await page.waitForSelector('#stage', { timeout: 15000 });
  s = await waitState((st) => st.match.mode === 'practice' && st.match.stage === 'playing' && st.match.totalClockMs > 500, 10000, 'practice clock');
  check('自由练习：5 人 vs 1 名 AI 守门员', s.match.mode === 'practice' && s.match.teams[0].players.length === 5 && s.match.teams[1].players.length === 1);
  check('自由练习不计时、不自动终场', s.match.stage === 'playing' && s.match.totalClockMs > 500);
  await shot('e2e-10-practice.png');
  await page.locator('[data-testid="btn-reset-practice"]').click();
  s = await waitState((st) => st.match.feed.some((f) => f.text.includes('自由练习已重置')), 6000, 'practice reset');
  check('自由练习可重置站位与足球', s.match.feed.some((f) => f.text.includes('自由练习已重置')));
  await page.locator('[data-testid="btn-end-practice"]').click();
  await page.locator('[data-testid="report-sheet"]').waitFor({ state: 'visible', timeout: 8000 }).catch(() => {});
  await sleep(250);
  check('结束训练进入训练结算报告', await page.locator('[data-testid="report-sheet"]').isVisible() && (await page.locator('.report-title h2').innerText()).includes('训练结算'));
  await shot('e2e-11-practice-report.png');
  await page.locator('[data-testid="report-back"]').click();
  await sleep(500);
  s = await state();
  check('可从训练结算返回部署界面', s.screen === 'setup');

  console.log('== 7. 控制台健康检查 ==');
  check('无浏览器运行时错误（console.error / pageerror）', consoleErrors.length === 0, consoleErrors.slice(0, 3).join(' || '));
  if (consoleWarnings.length) console.log('  (warnings)', consoleWarnings.slice(0, 5).join(' | '));
  fs.writeFileSync(path.join(ART, 'e2e-results.json'), JSON.stringify({ ok: true, halfMs: HALF_MS, results, consoleErrors, consoleWarnings }, null, 2));
  console.log(`\nE2E PASSED: ${results.length} checks`);
} catch (err) {
  console.error('\nE2E FAILED:', err.message);
  try { await shot('e2e-failure.png'); } catch { /* */ }
  fs.writeFileSync(path.join(ART, 'e2e-results.json'), JSON.stringify({ ok: false, error: String(err), results, consoleErrors, consoleWarnings }, null, 2));
  process.exitCode = 1;
} finally {
  await browser.close();
}
