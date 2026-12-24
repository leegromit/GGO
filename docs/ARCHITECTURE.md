# 系统架构与模块设计

> 对应需求书 §10 的模块化建议与 §12 的「一次一个完整模块、实际运行测试」。本文说明原型实际代码结构、运行管线、AI/指令/绝招/物理设计，以及向 Unity 6 迁移的映射。

## 1. 技术路线与边界

| 项 | 实际选择 | 原因 |
|---|---|---|
| 语言/构建 | TypeScript 5.9 + Vite 7 | 严格类型、快速构建、浏览器直接运行 |
| 3D 渲染 | Three.js 0.188（WebGL2） | 本机无 Unity；可实机截图验收 |
| 测试 | Vitest 4 + Playwright Core 1.66（缓存 Chromium headless shell） | 领域层无头确定性测试 + 浏览器真实点击验收 |
| 音效 | WebAudio 程序化合成 | 无外部素材/版权风险，离线可用 |
| 字体 | 系统字体（Bahnschrift / Microsoft YaHei UI 等） | 不依赖外部 CDN |
| 领域层 | `src/sim/**` 纯 TypeScript，不导入 Three.js / DOM | 可无头整场模拟、可移植到 Unity C# |
| 渲染层 | `src/render/**` 只读 Match 状态 + 消费事件 | 表现与判定严格分离 |

**不是 Unity 6 成品**：本机没有 Unity Editor / .NET SDK，Unity 官方站点不可达。本原型用于验证玩法与核心链路；生产化迁移见 §10。

## 2. 目录与模块映射

| 需求书模块 | 原型文件 | 职责 |
|---|---|---|
| GGOArena | `src/config/arena.ts`、`src/render/GGOView.ts`（buildArena 等） | 尺寸/物理边界/线标/战台建模 |
| GGOPlayer | `src/sim/player.ts`、`src/render/RobotFactory.ts` | 运行态实体、属性→物理参数、体力/能量/动作锁；程序化机器人 |
| GGOBall | `src/sim/ball.ts` | 滚动/空气阻力、重力/弹跳、弧线、围挡/门柱/横梁/球网、门线判定、弹道外推 |
| GGOBrain | `src/sim/brain.ts` | 单球员感知→效用评估→行为模式→目标/动作请求；门将分支 |
| GGOController / GGOCommand | `src/sim/command.ts`、`src/sim/match.ts`（issueCommand/issueTactic/setFormation/castSkill）、`src/ui/Hud.ts` | 领队席位、指令定义/校验/生命周期、面板与热键 |
| GGOFormation | `src/config/formations.ts`、`src/sim/formation.ts` | 阵型槽位、最佳适配、动态站位计算 |
| GGOBattleArray | 仅预留（HUD 面板明确标注「预留」） | 本期不实现条件判定/加成，不提供虚假按钮 |
| GGOSkill | `src/config/skills.ts`、`src/sim/skill.ts`、`Match.launchSkill` | 绝招数据、资格校验、真实弧线弹道规划/发射/结算 |
| GGOCard / GGOBox | `src/config/teams.ts`、`src/ui/DeploymentScreen.ts` | 战卡数据、6 选 5、5 战箱部署、头像/能力/个性展示 |
| GGOAI | `src/sim/coach.ts`、`src/sim/brain.ts` | 对方主教练宏观战术；球员个体自主 AI |
| GGOCompetition | `src/sim/match.ts` | 固定步长整场流程、事件、统计、结算 |
| 表现层 | `src/render/GGOView.ts`、`RobotFactory.ts`、`SoundFX.ts`、`palette.ts` | 3D 场景、机器人、VFX、镜头、音效 |
| 应用/UI | `src/main.ts`、`src/ui/DeploymentScreen.ts`、`src/ui/Hud.ts`、`src/styles.css` | 屏幕切换、输入映射、rAF 循环、HUD/结算 |

## 3. 运行时数据流

```
用户输入（鼠标/键盘/按钮）
        │
        ▼
main.ts（GGOApp 运行时）
  ├─ 赛前：DeploymentScreen → SetupState → setupToMatchOptions() → new Match(setup)
  └─ 赛中：issueCommand / issueTactic / setFormation / castSkill
        │
        ▼
Match（src/sim/match.ts）固定步长 1/120s 引擎
  tick(dt):
   1. 停表阶段：进球庆祝 restartTimerMs / 简化犯规 freeKick / 半场 / 终场
   2. 比赛时钟 halfClockMs/totalClockMs、战术到期、教练 AI、绝招冷却
   3. 球权状态更新 updatePossessionState
   4. runBrainsAndPhysics:
        每名球员构造 BrainContext → think(ctx) → applyBrainOutput
        → executeBrainRequest(pass/shoot/skill) → integratePlayer（真实加减速/转向/边界）
        → 体力/能量恢复、球员软碰撞分离
   5. updateBallPhysics：持球时球贴脚；无主时 stepBall 物理积分
   6. resolveBallInteractions：门将扑救、接球/拦截/折射、抢断/犯规、无主球拾取
   7. checkGoal：球心越过门线且在门框内 → 进球/停表/庆祝
   8. 控球时间统计（持球 + 己方传球/射门在途）
        │
        ├─ eventLog（MatchEvent[]，seq 递增）
        ├─ feed（给玩家的指令/战术/事件反馈）
        └─ 状态（teams/players/ball/score/clock）
        │
        ▼
main.ts 每帧：
  m.step(dt) → processNewEvents(m) → view.handleEvent(ev)（VFX/SFX）
  view.update(m, dt)（只读状态，插值/动画/相机/粒子）
  updateScoreboard / updateRosterRows / updateTacticsAndIntel / updateFeed / updateMarkers
  renderer.render 或 composer.render
```

**确定性**：所有随机来自 `makeRng(seed)`（mulberry32）；同一 seed + 同一指令序列 → 完全相同的 summary（单测验证）。浏览器 rAF 的 dt 只影响推进速度，不影响固定步长内的结果。

## 4. 比赛阶段与流程

- `stage`: `playing`（进行中，含内部停表）→ `halfTime`（上半场结束，等待玩家点击「开始下半场」）→ `playing`（下半场）→ `fullTime`（终场结算）。
- 内部 `pauseReason`: `goal`（庆祝 2.35s，自由练习 1.9s）、`foul`（简化任意球停表 0.65s）、`halfTime`、`fullTime`；`pauseUserPaused` 为玩家手动暂停（独立于死球）。
- 开球：`placeForKickoff(kickoffTeam)` 重置站位/球权/意图；开球方前锋靠近中圈；下半场交换开球方。
- 时钟：`halfRemainingMs = halfMs - halfClockMs`，仅在 `playing` 且非停表时推进；`totalClockMs` 为累计比赛时间（停表不计）。
- 自由练习：`mode='practice'`，对方仅 1 名 AI 守门员；`handleClockExpired` 重置剩余时间，不自动终场；`endPractice()` 进入结算。

## 5. GGOBrain 决策架构

### 5.1 感知（BrainContext）

每 tick 为每名球员构造只读上下文：`me / mates / opponents / ball / team / phase / tactic / formation / rng / clockMs / sinceTurnoverMs / possession / carrierId / ballPred / oppGoal / ownGoal / oppGoalX / ownGoalX / oppKeeper / keeperReadNoise / passTargetId / practice`。

`possession` 相对该球员：`mine`（自己持球）、`team`（队友持球或己方传球在途）、`opponent`、`loose`。

### 5.2 行为模式（显式状态）

`BrainMode = kickoff | chase | support | carry | pass | shoot | tackle | intercept | cover | keeper`。

`think(ctx)` 返回 `BrainOutput { mode, reason, target, urgency, request?: 'pass'|'shoot'|'skill' }`；`applyBrainOutput` 只写回表现字段（brainMode/brainReason/moveTarget/urgency），位置与速度由 `integratePlayer` 统一物理积分。

### 5.3 持球者（possession === 'mine'）

1. **领队明确指令优先**：`intent.type === 'pass'` → 评估最佳出球点并请求传球；`shoot` → 请求射门；无出球点时护球调整。
2. **绝招**：满足能量/冷却/射程/持球后，按机会评分 × 个性射门欲望 × 战术射门倾向决定是否请求 `skill`（高光时刻；玩家也可手动 `R`）。
3. **普通射门**：`evaluateShotDesire` 综合距离、角度、门将离位、压迫、射门/控球属性、个性 `shotAppetite/riskTolerance`、战术 `shotBias`；超过阈值且不比最佳传球差 → 请求射门。
4. **传球**：`evaluatePassOptions` 枚举每名队友，评分包含向前推进、接球人周围空间、线路通畅度（对手到传球线距离）、受盯防程度、距离、接球人威胁位置、反击直塞、边/中路倾向、快速传递短传加分、后场安全、门将回传惩罚；超过阈值且风险可接受 → 请求传球。
5. **盘带**：`carryTarget` 朝对方球门推进，同时用垂直转向避开对手；边路战术向外带、中路战术内切；`urgency` 受盘带倾向与战术影响。

### 5.4 无球进攻（team）

- 若 `passTargetId === me.id` 且球是队友传球：主动迎向预测落点（接球跑位）。
- 否则 `supportSpot`：从进攻站位出发，与持球者保持接应三角、避开防守者、前锋前插禁区/边路抢点、中场提供出球线路、反击时加速前插。

### 5.5 防守（opponent）

- `choosePressers` 按距离、职责、逼抢个性选出第一/第二防守人；当球进入 `pressHeight` 阈值以上时上抢；第一人逼向持球者，第二人封堵回传/转身线路。
- 其余球员：`stationFor('defend')` 计算回收站位；`wall` 防守型球员在己方半场对位盯防最危险对手（卡在对手与球门之间）；其他人向球侧收缩保护。
- 门将持球时不盲目上抢，保持阵型。

### 5.6 无主球（loose）

- `claimRank` 按到落点距离、职责（前锋在对方半场优先、后卫在本方半场优先）、反应属性排名；第 1/2 名追球，其余按球所在区域选择攻/守/均势站位。

### 5.7 守门员（keeperBrain）

- 持球时：`evaluatePassOptions(keeperMode)` 找安全出球点；无线路时小幅带球调整。
- 非持球：跟球横移封角度；来球朝本方球门且速度足够时，`predictBallAtX` 外推到门线落点。
- **反应延迟**：`reactUntilMs` 之前只按来球当前轨迹微调；普通射门约 0.20–0.28s，绝招被识破约 0.11s、未识破约 0.23–0.30s。
- **识破误差**：`keeperReadNoise` 在出脚瞬间固化；普通射门很小；绝招由 `keeperReadsSkill` 决定是否识破，未识破时按直线直觉落点被带偏。
- **扑救接触**：`tryKeeperSaves` 在球到门将可及范围时按横向距离 `reach`、高度、来球速度判定；`saveByKeeper` 决定没收或扑出，并计入扑救统计。
- 禁区内无人保护的皮球：门将出击没收。

### 5.8 个性与战术如何进入决策

- 个性 `traits`：`shotAppetite`（射门欲望）、`passFocus`（组织倾向）、`dribbleFlair`（盘带冒险）、`pressDrive`（上抢积极性）、`riskTolerance`（风险容忍）。直接乘入射门/传球/盘带/逼抢评分与防守人选择。
- 战术 `TacticalParams` 16 个参数：`lineShift / attackWidth / defendWidth / pressHeight / pressIntensity / tackleAggression / passBias / passForward / passRisk / quickPass / shotBias / dribbleBias / keeperLine / counter / wideFocus / centralFocus`。`computeStation` 与 `evaluatePassOptions`、`evaluateShotDesire`、`carryTarget`、`choosePressers` 等读取。
- 对方主教练 `decideCoachTactic`：落后且时间少 → 全面进攻/全员压上；领先尾声 → 集中防守/稳守反击；控球低 → 高位压迫；传球成功率低 → 中路渗透；落后射门少 → 快速传递。每 9 秒最多检查一次，不偷看玩家指令。

## 6. 领队指令系统

### 6.1 指令生命周期

1. UI 选中目标（单人 id 或全队 null）→ 点击按钮/热键 → `Match.issueCommand(teamIndex, targetId, command, {leaderSeat})`。
2. 校验：己方球队、领队席位 0（预留 1–4 未激活）、`stage==='playing'`、无死球/停表、目标存在、门将保护（`keeperAllowed`）。
3. 写入 `PlayerState.intent = { type, remainingMs, issuedAtMs }`；`debugHold=false`；发出 `command` 事件 + `feed` 反馈（含 AI 理解文本）。
4. 下一 tick `think(ctx)` 读取 intent：
   - 持球者：`pass/shoot` 直接请求动作；`advance/retreat/left/right/sprint/slow` 影响带球目标/紧迫度；`tackle/intercept/recover/keeper` 按语义调整。
   - 无球者：`finalizeOutfieldIntent` 把意图融合进大脑目标（前插/回收/左移/右移/加速/减速/主动上抢/预判线路/回防/补门/接应/抢点）。
5. 意图到期自动清除；瞬时动作意图在动作执行后清除；环境变化（丢球、死球、被抢断）由大脑重新评估，不保证机械执行。

### 6.2 12 条基础指令语义

| 指令 | 类型/时长 | 持球时 | 无球时（AI 理解） |
|---|---|---|---|
| 前进 advance | 移动 4.2s | 向前推进/带球 | 前插支援、向对方半场施压 |
| 后退 retreat | 移动 4.2s | 回撤护球 | 回收保护、向本方半场回撤 |
| 左移 left | 移动 3.6s | 向该队视角左路带球 | 向左侧移动接应（主队 -z，客队 +z） |
| 右移 right | 移动 3.6s | 向该队视角右路带球 | 向右侧移动接应 |
| 加速 sprint | 移动 3.6s | 全速推进、消耗体力 | 全速冲刺、更积极争抢 |
| 减速 slow | 移动 3.6s | 放缓节奏、护球观察 | 降低跑动速率、稳住球权 |
| 传球 pass | 瞬时 | 立即寻找最佳出球线路并传球 | 主动跑位接应，等待队友出球 |
| 射门 shoot | 瞬时 | 立即起脚攻门（门将不可用） | 前插禁区寻找抢点机会 |
| 抢断 tackle | 1.6s | 转为护球推进 | 主动贴近持球者尝试抢断 |
| 拦截 intercept | 3.2s | 预判线路/调整站位 | 预判持球者推进或足球线路，提前卡位 |
| 回防 recover | 5.2s | 回撤保护 | 立刻回追落位防守 |
| 守门 keeper | 5.2s | 门将稳守门线/外场回退补门 | 回退补位保护门线 |

### 6.3 8 条战术指令（+ 均衡）

`all_attack 全面进攻`、`counter 稳守反击`、`high_press 高位压迫`、`quick_pass 快速传递`、`wing_break 边路突破`、`central_break 中路渗透`、`packed_defense 集中防守`、`all_out 全员压上`；`standard 均衡调度` 为默认/重置。每条持续 28s 后自动回均衡（`standard` 常驻）。参数表见 `src/config/tactics.ts` 与 `docs/DATA_STRUCTURES.md`。

### 6.4 阵型切换

`setFormation(teamIndex, formationId)`：校验己方/进行中/无停表 → `assignPlayersToFormation` 以位置适配 + 归位距离最小重新分配槽位 → 保留球员位置/速度/能量/统计，只更新 `slotIndex/slot` → 大脑按新槽位与职责跑位（不瞬移）。门将始终占门将槽。

### 6.5 绝招释放

- 手动：`castSkill(teamIndex, playerId)` 校验 `checkSkillEligibility`（专属绝招、进行中无停表、持球、能量 ≥ cost、冷却 0、前场 `rel.x ≥ minAttackX`、距球门 ≤ maxRange、非硬直/蓄力中）→ 起手蓄力 `castMs=260ms`，立即扣能量/进入冷却/计使用次数，锁定移动；蓄力完成 `launchSkill` 若仍持球则发射，否则失败（代价已付）。
- AI：`think` 在持球分支满足条件时按机会/个性/战术请求 `skill`，走同一 `executeBrainRequest` 管线。
- 发射：`planSkillLaunch` 搜索初始方向，使带弧线的真实弹道落点在门框内且远离门将；设置真实 `ball.vel`（速度/抬升）与 `ball.spin`（横向弧线加速度，指数衰减）；之后完全由 `stepBall` 物理积分，可被门将扑救/门柱/围挡影响。

## 7. 物理与判定细节

### 7.1 足球

- 地面滚动：`dv/dt = -(rollFriction + dragK·|v|)·v̂`（0.58 + 0.19|v|）；腾空：重力 9.81 + 空气阻力；落地反弹恢复系数 0.46。
- 弧线：`spin` 沿运动方向垂直施加横向加速度，`spin *= exp(-spinDecay·dt)`（0.9）。
- 围挡：`CONTAINMENT.halfL=1.97, halfW=0.72`，法向恢复 0.56、切向阻尼 0.82；门洞区域（|z|<0.21 且 y<0.16）放行进入球门，后网在 `halfL+depth=2.13` 处兜住。
- 门柱：竖直圆柱（半径 0.012）在 x=±1.97、z=±0.21；横梁：水平圆柱（半径 0.010）在 y=0.16；球心与线段距离碰撞，恢复系数 0.66。
- 进球：`crossingGoalLine` 球心越过 ±1.97 门线、|z|<0.21、y<0.16 → 得分方 0/1；`checkGoal` 记分、记射手/助攻/乌龙、进入庆祝停表。
- 弹道预测 `predictBallAtX`：复制球状态以 1/180s 步进（关闭碰撞），用于射正判定、门将预判、绝招瞄准；若落点出框/撞框则判无效。

### 7.2 持球/传球/射门/抢断/扑救

- 持球：`carrierId` 存在时球贴脚（持球者朝向/速度前方 0.058m），球速=持球者速度；`updatePossessionState` 在球离脚或飞行时清除持球。
- 传球：`doPass` 选最佳选项，按传球属性加角度误差；`pendingPass` 记录传球者/接球人；队友接到 → `passComplete`；对手碰到/拦截 → `passLost` + `intercept`；球停无人 → 失败。
- 射门：`doShot` 用 `computeShotPlan` 选远角、球速、抬升、误差；`pendingShot` 记录射手/是否射正；`predictBallAtX` 判射正；门将反应延迟/识破误差在出脚瞬间设置。
- 抢断：防守者贴近持球者（约 0.082m）且冷却结束 → 按属性/战术/意图计算尝试概率与成功率；成功可夺球或捅开；失败可能吹罚简化犯规（任意球停表 0.65s，被犯规方最近外场发球，无牌/无点球）。
- 接球/拦截/折射：`resolveBallInteractions` 对飞行球找最近可触及球员；门将可扑救/没收；队友接传球；对手按拦截属性概率断球，否则折射；无主慢球最近球员取得。
- 门将扑救：`tryKeeperSaves` 在球接近门线/门将时按 `reach` 与高度判定；`saveByKeeper` 记录扑救并决定没收或扑出；绝招扑救同样走此逻辑。

## 8. 渲染与 UI

### 8.1 GGOView

- 场景：暗色实验室地面/穹顶/灯带/观众虚化灯点；战台 `arenaGroup`；球员 `robotsGroup`；VFX `vfxGroup`；DOM 名牌叠加层 `world-overlay`。
- 灯光：Hemisphere + 主方向光（阴影）+ 冷/暖轮廓光 + 两盏 SpotLight；PMREM 环境贴图；ACES 色调映射；UnrealBloomPass（`?lowfx=1` 时关闭 Bloom/阴影并直接 renderer.render）。
- 相机：`tactical` 战术俯瞰（默认，完整战台）、`follow` 追球转播、`free` 场边直拍；平滑阻尼跟随、进球推近、技能/进球震动、鼠标拖拽环绕（`orbitBy`）、`resetOrbit`。
- 机器人：`RobotFactory.buildRobotModel(role, palette, hue)` 程序化建模（头盔/目镜/躯干/双臂/臂刃/双足轮/位置特征）；`GGOView.update` 做位置插值、朝向、奔跑倾斜、车轮旋转、蓄力抖动、目镜发光、脚下光环、假阴影。
- 足球：球体 + 12 个五边形贴片 + 金线；滚动旋转；球阴影随高度缩小；持球/绝招光晕与点光。
- VFX：对象池粒子（sparks 64、confetti 80）、扩散环、球拖尾、绝招双色拖尾、蓄力涡旋粒子、进球彩带/冲击环/镜头震动；`handleEvent` 消费 MatchEvent。
- 音效：`SoundFX.ts` 合成 UI/踢球/传球/射门/蓄力/绝招/进球/哨声/扑救/门柱/围挡/抢断/犯规/拦截/拒绝；首次用户交互 `unlockAudio()`；静音开关。

### 8.2 UI

- `DeploymentScreen.ts`：纯函数 `applySetupAction` + 事件委托；模式、球队互换、6 选 5（始终保留 1 门将）、阵型、初始战术、时长、简化犯规开关；`rosterValid` 校验；`setupToMatchOptions`。
- `Hud.ts`：`buildGameShellHtml` 静态骨架；`updateScoreboard/updateRosterRows/updateTacticsAndIntel/updateFeed/updateMarkers` 高频/低频更新；`renderSelectedCard` 战卡详情（头像/位置/个性/5 项个性倍率/10 项能力/绝招按钮）；`renderPauseOverlay` 中场/暂停；`renderReport` 赛后报告；`exportReportJson` 导出；`renderPostMatchCardNote` 回写 `card.lastMatch`。
- `main.ts`：屏幕切换、rAF 循环、事件消费、键盘/指针绑定、暂停/中场/终场状态机、`__GGO__` 调试/验收接口。

## 9. 测试与可观测性

- 单元/集成：`tests/config.test.ts`（9）、`tests/ball.test.ts`（9）、`tests/sim.test.ts`（19）→ 37 通过。
- 无头整场：`scripts/headless-match.ts`（`pnpm sim`），可传 `--ms= --seed= --halves= --verbose --fouls=0`。
- 浏览器 E2E：`scripts/e2e.mjs`（60 项检查），真实点击/键盘/下载；`window.__GGO__.getState()` 返回引擎快照；`debugGiveBall` 为验收夹具（仅布置球权/位置/能量并暂挂 AI 决策，指令仍由真实 UI 点击触发）。
- 截图与导出：`artifacts/final-*.png`、`artifacts/e2e-*.png`、`artifacts/e2e-results.json`、`artifacts/e2e-report-export.json`。

## 10. Unity 6 迁移映射（取得 Editor 后）

1. **纯逻辑层移植**：`src/sim/**` → C# 纯类库（无 UnityEngine 依赖），`Match` 固定步长 `Tick`；`makeRng` → 确定性 PRNG；`BrainContext` → struct/class 快照；`TacticalParams/FormationDef/SkillDef/PlayerCardData` → ScriptableObject 或 JSON 配置。
2. **表现层重建**：`GGOView` → URP 场景 + Cinemachine 三机位 + Animator/程序化动画；`RobotFactory` → 正式原创模型/材质；VFX → ParticleSystem/VFX Graph；`SoundFX` → AudioSource + 合成/正式音频。
3. **UI**：`DeploymentScreen/Hud` → UI Toolkit 或 UGUI，保持同一信息架构与交互；`__GGO__` 调试接口 → 测试专用 `IGGOEngine`。
4. **寻路**：平坦战台继续自定义转向/避让；若加入障碍/实验室场景再接 NavMesh。
5. **回归**：把 37 个单测与 60 项 E2E 验收映射为 Unity EditMode/PlayMode 测试；保持确定性种子与统计口径一致。

## 11. 关键设计取舍

- **为什么不是纯 ECS**：10 名球员规模小，面向对象 + 显式 Brain 更易读、易测；性能足够。
- **为什么指令不是直接控制**：需求强调 AI 自主与领队角色；意图 + 时效 + 大脑解释保留自主性，同时保证可观测效果。
- **为什么门将调低速度/加反应延迟**：0.42m 宽球门若门将全速横移会封死所有角度；调参后默认 2×45s 整场可产生 4:3 等有威胁的比分（见 TEST_CASES）。
- **为什么用 `?lowfx=1`**：headless SwiftShader 无 GPU，全特效帧率低导致验收超时；低特效仅影响表现，不影响规则。
