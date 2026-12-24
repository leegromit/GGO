# V0.7.5 阶段4 第三批技能效果实现与验证报告（剩余待核实 5 → 0）

> 状态：候选实现。技能名/归属为原作明确；新增数值（弧线初速、重力、观察距离、时长、威力缩放等）均为**游戏设计建议，非官方**（`parametersAreOfficial=false`）。具体动作编排/动画表现仍待原作动画逐帧核对。2026-12-25 实测：技能库 `EffectPendingVerification = 0`、`DocumentedPending = 0`。

## 1. 三招真实连续攻击（高弧线 + 条件式后续波）
### 1.1 剑道连击波（二刀流，`kendo_combo_wave`，飞鸟·隼）→ Implemented
- 新增通用真实参数：`launchVY=4.4`（覆盖默认低平起脚升力，直接给垂直初速 m/s）、`launchHorizontalScale=0.92`（水平速度缩放）、`launchExtraGravity=2.6`（飞行额外重力 m/s²，`StepBall` 实际消费）、`multiHitFollowUps=1`、`multiHitIntervalSeconds=0.18`、`comboSequencer="kendo_double_wave"`。
- **后续波调度**（`GGOMatchEngine.ComboFollowUpsPending/ComboWaveArmed/ProcessComboFollowUps`，在 `ResolveBallInteractions` 前每 Tick 检查）：
  - 首波出脚后只**排队**，`ComboWaveArmed=false`；只有门将**扑出但脱手**（`SaveByKeeper` 的 deflect 分支）或球被**封阻改变方向**（`TryBlockShots` 成功分支）才置 `ComboWaveArmed=true`；
  - 门将稳稳抱住、神盾完美挡出、进球、开球/重启、有人重新控制球（`GainLooseBall/GainFromInterception/ExecutePass`）都会 `CancelComboFollowUps()`；
  - 到间隔且球无人控制时，由**原射手**在门前（距底线约 0.72–1.02m）重新起脚，用同一技能参数、正常进入 `TryKeeperSaves/TryBlockShots/CheckGoal` 判定（不是直接加分），写入 `comboWave` 事件并累加该队 shots/shotsOnTarget。
- 实测（核心）：真实 CastSkill→前摇 0.15s 后出脚（20 ticks）：起脚 vy=2.28（模拟源最低值，后调校 4.4）、vx=4.47、排队 1 次；高弧线轨迹最高点从 0.235m（低弧初版）经调校后 **0.812m**（高于门框 0.5m），越顶后下坠，最终与梁/门线/门将判定交互（本次 seed 轨迹 ev=`floor|floor|wall|…`，门将未触碰，比赛继续）。后续波只在脱手/封堵改变方向时才可能出现（核心另有 fire_lion/蜂群直接出脚参数验证）；最坏情况下仍最多 1 次后续波，未出现额外加分。
### 1.2 火狮爪阵（`fire_lion_claw_formation`，多哈哥·电极/青石/汉雷）→ Implemented
- 三人组合校验保留原有：三人同时在场、同队、靠近 1.0m×场地缩放、各 95 能量/冷却满足，否则拒绝（核心以“汉雷远离”测得拒绝 `靠近`）。
- 首波高空弧线：`launchVY=4.5`、`launchHorizontalScale=0.90`、`launchExtraGravity=3.0`、`multiHitFollowUps=1`、`multiHitIntervalSeconds=0.20`、`comboSequencer="fire_lion_high_arc"`；成功后真实 `ActiveShot.combo=true/skillId/power=1.35` 并排队 1 波；核心实测前摇后 vy≈4.39（起脚 4.5 递减）、follow=1、comboUses=1。
- 后续波同样只在门将脱手/封阻改变方向后由原射手补射（`comboWave` 事件，文本“第 2 波”）。
### 1.3 三人蜂群迭影射球（`swarm_triple_shadow_shot`，大黄蜂·冲锋/冷锋/破锋）→ Implemented
- 三参与者校验保留；首波高速低弧：`launchVY=0.9`、`launchHorizontalScale=0.95`、`launchExtraGravity=2.5`（相对首波略下坠）、`multiHitFollowUps=2`、`multiHitIntervalSeconds=0.14`、`comboSequencer="hornet_swarm_relay"`；核心实测出脚 vy≈0.80、follow=2、comboUses=1。
- 脱手后最多两波“迭影”追加攻门（每波威力系数递减：第二波 ×0.93、第三波再 ×0.93；间隔 0.14s），门将抱住/进球/被控即取消。

## 2. 复制术 / 复刻术：真实观察学习与一次复刻
### 2.1 数据与状态
- `copy_technique`（修罗门·复刻）与 `wheel_copy_technique`（飞轮·复刻）→ **Implemented**；新增参数 `learnsOpponentSkill=true`、`learnRadiusMeters=1.8`（×AiDistanceScale 2.5 → 有效观察半径约 4.5m）、`learnedSkillSeconds=12`、`learnedSkillPower=0.8`、`learnedSkillCooldownSeconds=5`。原盘带强化参数（2.0s、速度×1.25、抗抢断 0.25、转弯 85）保留并仍真实进入 `activeDribble` 消费链。
### 2.2 实现机制（`GGOSkillSystem.LearnFromOpponent / CheckReuseEligibility / ReuseLearnedSkill`，`GGOMatchEngine.LastObservedCast`）
- 每次真实 `Activate` 成功写 `LastObservedCast = {skillId, playerId, team, clockMs}`（复制/复刻自身不会更新为自身，先读取旧值）。
- 发动复制术/复刻术时，若 `LastObservedCast` 属于**对方**、未超龄、来源球员在观察半径内，且该技能是**射门/盘带类（进攻招式）**，则记录到攻击者：`learnedSkillId/learnedSkillFrom/learnedSkillUntil=now+12s/learnedSkillPower=0.8`，写 `skillLearned` 事件；否则不学习（只保留自身盘带强化）。
- **复刻**：`ReuseLearnedSkill(engine,player)`（引擎自动 AI 经 `GGOBrainRequest.LearnedReuse` 或玩家 UI `ReuseLearned` 按钮/K 键调用）先经 `CheckReuseEligibility`（记录有效未过期、未冷却、比赛进行中、可行动、已持球、能量≥10），通过后消耗 10 能量 + 一次记录 + 5s 复刻冷却：
  - 射门/组合射门：`player.learnedShotScale=0.8` → `ExecuteSkillShot(player, learned, {player})`。`ExecuteShot` 用 `borrowedShot` 乘 power（0.8）并把 `speedMult × (0.6+0.4×0.8=0.92)`，随后重置为 1；**真实弹道/门将/封阻/进球判定照常**，并于同一函数写 `skillReused` 事件。
  - 盘带：进入 `activeDribble=learned`，持续 `windup+duration`，速度倍率 `1+(mult-1)×0.8`、抗抢断×0.8，`skillReused` 事件；不复制急转瞬间位移。
  - 复刻不更新 `LastObservedCast`（清空），避免双方互相无限学习。
- **观察记录到期**：`Skills.Update` 在 `now>=learnedSkillUntil` 时清除；开球不保留（在 `PlaceForKickoff` 重置在同一循环，learned 字段保留到到期）。
### 2.3 核心实测证据（345/345 PASS；`artifacts/unity-tests-v075h.log`）
| 检查 | 结果 |
|---|---|
| 五项状态/参数/非官方标注、pending=0 | PASS（kendo/fire/swarm/copy1/copy2 均 Implemented） |
| 五招进入各自拥有者可用绝招列表 | PASS（飞鸟·隼 kendo；多哈·青石 fire；大黄蜂·冲锋 swarm；修罗·复刻 copy；飞轮·复刻 wheel_copy） |
| 剑道连击波真实出脚高弧线 + 排队后续波 | PASS：vy 4.4 参数，前摇后真实出脚；轨迹顶点 **0.812m**（>门框 0.5m），最低参数调校后不会在 0.3m 以下触地 |
| 剑道连击波后续波触发规则 | PASS：仅在门将脱手/封阻时可能触发；本次实测门将未触碰→无 comboWave、失败/封阻事件与比分自洽 |
| 火狮爪阵三人校验/真实出脚/缺员(远离)拒绝 | PASS：出脚 vy≈4.39、follow=1；汉雷远离→拒绝“靠近” |
| 蜂群迭影三人校验/高速低弧出脚/2 次后续波 | PASS：vy≈0.80、follow=2、comboUses=1 |
| 复制术：范围内观察对手真实释放的 fire_shot 并学会 | PASS（修复位置后）：`learnedSkillId=fire_shot`、来源记录、`skillLearned` 事件、12s 有效 |
| 复制术自身盘带强化仍生效 | PASS：activeDribble=copy_technique、speedBoostMult=1.25、tackleResistance=0.25 |
| 距离限制：来源在约 4.5m 半径外不学习 | PASS：farLearned=null |
| 复制术学习射门招式 cobra_shot → 复刻真实出脚 | PASS：ActiveShot.skillId=cobra_shot、power **1.040**（cobra_shot 原 1.3 × 0.8）、速度 4.53m/s、`skillReused` 事件 |
| 复刻仅一次：复刻后记录消耗，再复刻拒绝 | PASS：“尚未学会对手招式” |
| 飞轮复刻术同样学习对手盘带 cobra_dribble | PASS：learnedSkillId=cobra_dribble、skillLearned 事件 |
| 全量核心 | **345 / 345 PASS** |

## 3. 玩家与 AI 可用性
- **玩家 UI（V0.7.5）**：战斗底栏新增“复刻 (K)”按钮（`ReuseLearned` 按钮位于底部指令坞第三行）；`RefreshGameUi` 每帧如己方有人学会招式则显示 `复刻:技能名 (K)`（条件满足高亮可点）或“未就绪”（过期/冷却/无球/能量不足），否则灰显禁点；点击或按 K 触发 `TryReuseLearnedSkill`→`ReuseLearnedSkill`；学会后该学徒的可用绝招列表不变（复刻走独立入口，不占原技能槽）。
- **AI**：`GGOBrain.Think` 在自身技能选择后，对满足 `CheckReuseEligibility` 的已学者按射门 0.20×shotAppetite / 盘带 0.14×dribbleFlair 概率发出 `GGOBrainRequest.LearnedReuse`，引擎调用 `ReuseLearnedSkill`；自动对局可实际复刻并由正常判定结算（核心已测真实复刻出脚）。
- **提示/战报**：`skillLearned`、`skillReused`、`comboWave` 三类事件已入战报/事件流（UI 侧现有对 skillCast/skillLaunch 的音效已覆盖释放时表现）。

## 4. 验证汇总（V0.7.5，71,160,240 bytes，0 errors，bundleVersion 0.7.5）
| 项 | 结果 |
|---|---|
| 核心测试 | **345 / 345 PASS**（新增 19 项 V0.7.5；V0.7.4 及之前 326 项全部通过，原“5 项保留 pending”的旧断言已更新为“5 项升 Implemented，pending=0”） |
| BuildAll | `GGO_BUILD_ALL_OK cards=79 skills=96 leaders=6 formations=30 arrays=25 teams=15` |
| `-autodemo -half=30`（V0.7.5 构建） | **15/15**（5:0；射门 14/3、传球 38/21、扑救 2/2、绝招 21/9、combos 1/0、hm 1/0、战阵 3、进球 5） |
| `-featuredemo -capture` | **14/14 + complete** |
| `-controldemo -capture` | **9/9** |
| `-namedemo -capture` | **8/8** |
| `-teamdemo -capture` | **8/8** |
| `-e2edemo` | **6/6** |
| `-e2erestart=write/read` | **2/2**（两个真实进程） |
| `-curvedropdemo`（V0.7.3 保持） | **9/9** |
| `-uiflowdemo` / `=read`（V0.7.2 保持） | **35/35** / **13/13**；主菜单副标题显示 V0.7.5 |
| 用户存档保护 | 全部演示后 slot1 仍为：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条 |
| 剩余待核实 | `EffectPendingVerification` **0**、`DocumentedPending` **0**（技能库 96 项全部 Implemented；各队领队/控制者/替补资料与 6 队无独立战阵仍为数据资料 BLOCKERS，不影响技能状态） |

## 5. 局限与待核实
- 所有技能数值/弧线/连携幅度为**非官方游戏设计建议**；没有原始动画/视频可核对，后续如获得原作逐帧资料应校准参数与动作编排。
- 三招的“连续跑位/多点传球”仅以“原出脚点/门前危险区的多波真实攻门+间隔”近似；没有独立的队友跑位动画与逐人动作编排。
- 复制术/复刻术只可学习**本场真实出现过**的进攻招式（射门/盘带），不复制守门/防御/人机合一；无持久化学习（每场重置）；模仿威力固定 80%，非原作的精确复制机制。
- 后续波需要门将脱手/封堵改变方向才会触发，概率性发生（本次测试的固定种子剑道波被门框/落地截断，未触发后续波）；如实标注，不虚报“总能三连”。
- 无专属动画/视觉资源；UI 复刻按钮已接入并通过编译与运行时回归，但还没有专门的 `-learnedskilldemo` 运行时演示（本轮核心已覆盖真实机制，运行时回归全部通过）。
