# GGO Arena 最终验收汇总报告（V0.7.8 候选版，2026-12-25；V0.7.9 更新见顶部）

> **更新（V0.7.15，2026-12-25）**：当前候选构建为 **V0.7.15**（bundleVersion 0.7.15，**71,189,404 bytes**，0 errors，`artifacts/unity-buildwin-v0715.log`）。V0.7.15 为阶段5 内容扩展：新增冠军联赛杯任务 `champions_champion`“冠军联赛杯冠军”（完成冠军联赛杯赛事，奖励 500 金币，游戏设计建议；原创单机赛事配套任务非官方）；`RefreshQuests` 按 `completedEventIds contains champions_cup` 结算一次；任务总数 6→7，既有 6 项不变。`ShowQuestMenu` 面板高度 700→780 以容纳 7 项任务（避免与返回按钮重叠）。核心：`V086ChampionsCupTests` 新增 1 项“V0.7.15 新任务：冠军联赛杯冠军（完成 champions_cup，奖励 500 金币，只发一次；任务总数 7）” PASS（`newly=champions_champion coins=3300->3800 again=0 total=7`）；`V06ChallengeCupTests` 任务总数断言 `Quests.Count == 6`→`== 7`；核心 **365/365 PASS**（`artifacts/unity-tests-v0715.log`）。运行时演示扩展：`-championsdemo` 新增第 8b 步（Claim 后 Back→主菜单→真实点击 Quests→任务列表显示 7 个任务并结算冠军联赛杯冠军任务 +500 金币）：`quest_champions_champion_via_ui => ok :: open=True questUi=True coins=3400->3900 completedQuests=5/7 hasChampionsQuest=True`；总 **15/15 ok**（`artifacts/unity-v0715-championsdemo.log`、`unity-player-championsdemo-v0715.log`；截图 6 张 `artifacts/unity-champions-shots/`；目视 `06-quests.png`：标题“任务列表 / 成就”、信息“已完成 5/7 · 金币 3900”、7 项任务全部显示、最后一项“冠军联赛杯冠军 ✓ 已完成 · 完成冠军联赛杯赛事 · 奖励 500 金币”、返回按钮无遮挡）。说明：`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0715-championsdemo.log`。V0.7.15 构建全量运行时回归通过：championsdemo 15/15、autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:主动抢断未成功，短暂动作僵直（时机抖动）复跑 9/9（无 retry，47s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.15；赛事菜单检查含 PickChampions）；slot1 未被写入；无 champions_demo_* 残留目录。局限：冠军联赛杯任务为原创单机赛事配套任务（非官方原作任务），奖励 500 金币为游戏设计建议；任务结算时机为打开任务列表/终场等既有 RefreshQuests 调用点（Claim 后不立即弹提示）；未新增冠军联赛杯专属剧情节点；其余局限同 V0.7.13/V0.7.14 报告。详见 `docs/GGO_ChampionsQuest_V0715.md`。最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。
> **更新（V0.7.14，2026-12-25）**：当前候选构建为 **V0.7.14**（bundleVersion 0.7.14，**71,187,868 bytes**，0 errors，`artifacts/unity-buildwin-v0714c.log`）。V0.7.14 为阶段5 运行时演示：新增 `-championsdemo`（`GGOAppChampionsDemo.cs`）——冠军联赛杯 UI 全流程。临时存档根目录隔离（`Application.persistentDataPath/champions_demo_<guid>`，结束恢复并删除）；真实点击 Events → PickChampions（锁定态标签“冠军联赛杯：完成群星挑战杯后开放”，点击只提示、selectedEventId 仍 rookie_cup）→ Back；临时存档核心 API 准备前置进度（完成并领取 rookie_cup + challenge_cup，coins=1300）→ 再次 Events → PickChampions 已解锁（标签“切换：冠军联赛杯（8 队）”）→ 点击选中 selectedEventId=champions_cup → Start（activeEvent champions_cup/QuarterFinal/4 场）→ PlayNext 启动真实比赛 tango vs demon（half=30）→ 为确定性 DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→真实 Update 终场回写（fixture[0] played=True 2:0、stage=QuarterFinal、fixtures=4）并显示报告 → 其余 6 场用 GGOEventSystem.RecordResult 核心 API 完成（stage=Completed、champion=tango、fixtures=7）→ 回主菜单 Events → Claim 按钮可见 → 点击领取（coins 2200→3400，+1200；rewardsClaimed=True；completed=rookie_cup,challenge_cup,champions_cup；解锁 demon/demon_heidi/demon_dragon_shot 校验通过）→ 恢复 RootOverride 后用户真实 slot1 仍为 领队/matches=0/coins=100（未被写入）。实测 **14/14 ok**（`artifacts/unity-v0714-championsdemo.log`、`unity-player-championsdemo-v0714.log`；截图 5 张 `artifacts/unity-champions-shots/`；目视 `02-events-unlocked.png` 三按钮纵向排列无重叠、标题/描述/参赛队/开始按钮正常；临时目录已删除无残留）。说明：第一场比分为 DebugSetScore(2,0) 演示设定（非 AI 实战结果）；其余 6 场用核心 API 完成（混合路径，非 7 场全部运行时逐场点击）；`%TEMP%` 路径在本机 Save 被拒绝，故临时根目录改用 persistentDataPath 子目录。核心沿用 **364/364**（未改核心逻辑）。V0.7.14 构建全量运行时回归通过：championsdemo 14/14、autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:持球时无法主动抢断（时机抖动）复跑 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.14；赛事菜单检查含 PickChampions）；slot1 未被写入。详见 `docs/GGO_ChampionsCup_V0714_Runtime.md`。最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。
> **更新（V0.7.13，2026-12-25）**：当前候选构建为 **V0.7.13**（bundleVersion 0.7.13，**71,180,188 bytes**，0 errors，`artifacts/unity-buildwin-v0713.log`）。V0.7.13 为阶段5 内容扩展：新增第三项**原创单机赛事“冠军联赛杯”**（`champions_cup`，8 队 knockout8：tango/demon/shen_dun/hornet/wheel/wolf/yiqing/flying_bird；完成群星挑战杯并领取奖励后开放；奖励 1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁；原创单机赛事非官方原作赛事，奖励数值为游戏设计建议）。赛程：1/4 决赛 探戈vs恶魔之名、神盾vs大黄蜂、飞轮vs军狼、一清vs飞鸟 → 半决赛 2 场 → 决赛 1 场 → 冠军；平局不推进、已赛场次不可重复记录、奖励不可重复领取。赛事菜单新增 `PickChampions` 按钮（未解锁灰显并提示；已解锁高亮切换），并调整 State/PlayNext/Start/Claim 位置；Start/Claim 提示新增分支；UiFlow 赛事菜单检查含 PickChampions。核心新增 12 项 `V086ChampionsCupTests` → **364/364 PASS**（`artifacts/unity-tests-v0713b.log`）。V0.7.13 构建运行时回归通过：autodemo 15/15（5:1）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:out_of_range 复跑 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.13；赛事菜单检查含 PickChampions）；slot1 未被写入。局限：冠军联赛杯为原创单机赛事（非官方原作赛事），名称/参赛队/奖励数值为游戏设计建议；尚未做冠军联赛杯运行时 UI 全流程演示（点击 PickChampions→Start→PlayNext→真实比赛→终场回写→Claim），列为下一轮候选；未新增冠军联赛杯专属任务/剧情节点。详见 `docs/GGO_ChampionsCup_V0713.md`。最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。
> **更新（V0.7.12，2026-12-25）**：当前候选构建为 **V0.7.12**（bundleVersion 0.7.12，**71,179,164 bytes**，0 errors，`artifacts/unity-buildwin-v0712b.log`）。V0.7.12 为阶段6 启动优化（二）：`GGOView.Build` 子阶段计时定位 **pitch 783ms**（`MakePitchTexture(1024,640)` 逐像素 PerlinNoise + 约 20 次 SegDist）；优化：禁区/球门区线段按像素区域早退（0.08m 余量）+ 贴图 1024×640→768×480。实测 pitch **174–178ms**、GGOView.Build **≈803→≈194ms（−约 609ms，约 −76%）**；teamdemo 截图目视草皮/线条正常。启动：正常启动首帧 **2629ms**（awakeDuration 116ms）；`-uiflowdemo` 延迟路径 **2623ms**（awakeDuration 111ms，写 35/35 读 13/13）；演示模式也受益：perfdemo **3472→2862ms**、camerademo **3467→2857ms**（Awake 961/958→350/351ms）。首次进入部署/比赛的一次性视图构建卡顿从 ≈0.82s 降到 ≈0.19s（未消除）。核心沿用 **352/352**（未改核心逻辑）。V0.7.12 构建全量运行时回归通过：autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8（截图 11 张）、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13；perfdemo 3 场 avgMs 16.72/16.70/16.71、steadyAvgMs 16.88/16.79/16.76、steadyMaxMs 85.88、hitches 1/1/1、gcDelta 39/66/98、peakMem 12.0/16.1/16.4MB；camerademo avgMs 23.71、maxMs 2856.85、samples 423、steadyAvgMs 16.99、steadyMaxMs 89.74、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok；slot1 未被写入。详见 `docs/GGO_Startup_V0712_PitchTexture.md`。最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。
> **更新（V0.7.11，2026-12-25）**：当前候选构建为 **V0.7.11**（bundleVersion 0.7.11，**71,178,140 bytes**，0 errors，`artifacts/unity-buildwin-v0711b.log`）。V0.7.11 为阶段6 启动优化：3D 视图延迟构建（`EnsureView`）——主菜单不预构建 GGOView，进入部署（`BuildSetup`）或比赛（`StartMatch`）时按需构建一次；`Awake` 仅演示/自动化模式预构建部署 UI，正常启动与 `-uiflowdemo` 先显示主菜单。实测正常启动首帧 **3481ms→2817ms（−664ms，约 −19%）**、Awake 967ms→290ms；`-uiflowdemo` 延迟路径首帧 **2628ms（−853ms，约 −24%）**、Awake 112ms，写 35/35 读 13/13 通过（副标题 V0.7.11）。`GGOView.Build`≈0.82s 只是延迟到首次进入部署/比赛（一次性卡顿，未消除）；主菜单阶段不再渲染 3D 球场背景（仅 UI 暗色遮罩），进入部署后正常显示；演示模式仍预构建（首帧≈3.47s）。核心沿用 **352/352**（未改核心逻辑）。V0.7.11 构建全量运行时回归通过：autodemo 15/15（7:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13；perfdemo 3 场 avgMs 16.72/16.70/16.72、steadyAvgMs 16.89/16.80/16.77、steadyMaxMs 86.05、hitches 1/1/1、gcDelta 39/71/103、peakMem 12.0/16.4/16.4MB；camerademo avgMs 25.16、maxMs 3467.34、samples 422、steadyAvgMs 16.99、steadyMaxMs 86.46、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok；slot1 未被写入。详见 `docs/GGO_Startup_V0711_LazyView.md`。最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。
> **更新（V0.7.10，2026-12-25）**：当前候选构建为 **V0.7.10**（bundleVersion 0.7.10，**71,177,628 bytes**，0 errors，`artifacts/unity-buildwin-v0710b.log`）。V0.7.10 仅新增启动耗时定位日志（`GGO_STARTUP` + 9 个 `GGO_STARTUP_PHASE`），未改玩法/数值；核心沿用 **352/352**。启动拆解：首帧≈3.48s = 引擎初始化≈2.01s（58%）+ Awake≈0.97s（28%，其中 **buildView≈0.82s** 占 Awake 85%）+ 场景启动/首帧准备≈0.51s（15%）；即使 Awake 全优化首帧也只能降到≈2.5s；`buildView` 延迟/分帧构建为下一轮优先项（本轮未实施）。正常启动 9s 后进程存活、主菜单正常、无异常日志。V0.7.10 构建全量运行时回归通过：autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.10）；perfdemo 3 场 avgMs 16.76/16.71/16.68、steadyAvgMs 16.91/16.83/16.79、steadyMaxMs 84.76、hitches 1/1/1、gcDelta 34/64/96、peakMem 11.5/16.4/16.5MB；camerademo avgMs 25.16、maxMs 3473.01、samples 423、steadyAvgMs 16.99、steadyMaxMs 86.27、hitches 1、gcDelta 17、peakMem 11.5MB；均 complete ok；slot1 未被写入。详见 `docs/GGO_Startup_V0710_Breakdown.md`。最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。
> **更新（V0.7.9，2026-12-25）**：当前候选构建已升级为 **V0.7.9**（bundleVersion 0.7.9，**71,176,092 bytes**，0 errors，`artifacts/unity-buildwin-v079.log`）。V0.7.9 仅新增阶段6 稳态帧时间指标（`GGOPerformanceMonitor.steadyAverageMs/steadyMaxMs/steadySamples/hitchCount`，仅统计 ≤100ms 的帧；原始 avgMs/maxMs/samples 保留）与日志字段，未改玩法/数值。核心 **352/352 PASS**（`artifacts/unity-tests-v079b.log`，新增 3 项稳态指标断言）。V0.7.9 构建复测：perfdemo steadyAvg 16.82/16.78/16.77、**camerademo steadyAvg 17.02ms（≈59fps；原始 avgMs 25.36 系启动/首帧长帧≈3.5s 被 423 帧窗口摊薄所致，并非镜头切换持续重负载）**、longperfdemo 2×45s steadyAvg 16.70、longperfdemo90 2×90s steadyAvg 16.69，全部 complete ok；启动/首帧约 3.5s 长帧仍存在（未优化，列为残余观察项）。V0.7.9 构建运行时回归：combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15（4:0）、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.9）；slot1 未被写入。详见 `docs/GGO_Performance_V079_SteadyState.md`。以下 V0.7.8 内容保留为历史记录；最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。


> **结论先行**：V0.7.8 是**可独立游玩的 Windows 单机候选版**；阶段0–6 的自动化/运行时验证与阶段7 的候选构建、回归、性能复测、平衡复测均已完成并有证据。**最终正式发布尚未完成**：仍缺①真人在桌面上的逐步鼠标点击全流程验收（本会话为 API 驱动，桌面 Computer Use 此前超时未获准，不自行重试）与②正式发布签字/发布说明终稿。另：阶段3 的 6 队无独立战阵、各队领队/控制者/替补资料待核实（缺原始资料，记录为 BLOCKERS）。因此本报告**不宣称最终正式发布版**，目标保持 active。

## 1. 交付物与版本
| 项 | 值 |
|---|---|
| 候选构建 | `UnityProject/Build/GGOArena.exe`（Windows x64，Unity 2022.3.62f3c1） |
| bundleVersion | **0.7.8**（主菜单副标题 `单机版 · 选择入口 · V0.7.8`） |
| 构建大小/错误 | **71,175,068 bytes，0 errors**（`artifacts/unity-buildwin-v078.log`：`GGO_BUILD_WINDOWS_RESULT Succeeded`） |
| 分支 | `feature/ggo-full-singleplayer`（未合并 main） |
| 本地提交 | 最新 `d3717c2`（含 V0.7.7/V0.7.8/V0.7.9 报告与 30s 平衡复测）；代码/构建对应 V0.7.8 提交 `21e0e89` |
| 远端状态 | `origin/feature/ggo-full-singleplayer` 仍为 `b6d0626`（V0.7.6）；本机代理 `127.0.0.1:22307` 不可达导致 push 多次失败，**推送待重试**（详见 `NEXT_ACTION.md`） |
| 数据资产 | `GGO_BUILD_ALL_OK cards=79 skills=96 leaders=6 formations=30 arrays=25 teams=15`（`artifacts/unity-buildall-v076.log` 等） |
| 技能库状态 | 96 项全部 `Implemented`；`EffectPendingVerification=0`、`DocumentedPending=0` |

## 2. 阶段0–7 状态总表
| 阶段 | 状态 | 主要证据 |
|---|---|---|
| 0 审计/规划 | ✅ 完成 | `docs/GGO_Current_Architecture_Audit.md`、`GGO_Phase0_Implementation_Plan.md`、`GGO_Technical_Debt_Report.md` |
| 1 规则/换人/统计基础 | ✅ 完成 | `GGO_MatchRules_Specification.md`、`GGO_MatchStateMachine_Design.md`、`GGO_MatchStatistics_Specification.md`、`GGO_Phase1_TestReport.md` |
| 2 数据校验/导出工具 | ✅ 完成 | `GGO_DataValidation_Report.md`（errors=[]）、`GGO_Phase2_Migration_Report.md`、`GGO_Test_Baseline_Report.md` |
| 3 球队接入 | 🟡 部分完成（有记录 BLOCKERS） | 15 队可玩（79 卡/96 技能/6 领队/30 阵型/25 战阵）；8 队有 16 套独立战阵 + 赤足 9 套 = 25；**6 队无独立战阵**（柏亚斯、森巴、飞鸟、多哈哥、一清、恶魔之名——设定文档未提供可核实战阵名）；各新队领队/控制者/替补资料待核实。见 `GGO_Final_Team_Completion_Matrix.md`、`GGO_TeamIntegration_TestReport.md`、`GGO_Final_KnownIssues.md` |
| 4 技能/组合/战阵/成长 | ✅ 自动化验证完成（数值为游戏设计建议非官方） | 96 技能全部 Implemented（V0.7.3 曲坠弹地、V0.7.4 极地急转/弯月扫堂/扫堂腿/狙击轨迹/熔岩封阻/铁甲流星锤、V0.7.5 剑道连击波/火狮爪阵/蜂群迭影/复制术/复刻术、V0.7.8 purposeful AI 复制规则）；成长/熟练度/收集/球队档案/25 战阵持久化；`GGO_SkillEffects_V074.md`、`V075.md`、`V076_Runtime.md`、`V077_DropFollowUp.md`、`GGO_Balance_V078_AiCopyAB.md`、`GGO_Balance_V078_30s_TwoSeed.md`、`GGO_Balance_V079_CopyDribbleScale.md` |
| 5 单机赛事与剧情 | ✅ 自动化验证完成（原创内容标注） | 统一存档 v1 SHA256/.bak/迁移；新星杯 4 队淘汰 + 群星挑战杯 8 队 knockout8；`rookie_road`/`star_road` 原创支线（`isOriginalSideStory=true`）、6 任务；主菜单/赛事/剧情/设置/任务 UI；`-uiflowdemo` 写 35/35、读 13/13；`-e2edemo` 6/6；`-e2erestart` 2/2；`GGO_Phase5_TestReport.md`、`GGO_SinglePlayerEvent_System.md`、`GGO_StorySystem_Design.md`、`GGO_Tournament_Rules.md` |
| 6 程序化表现与音频 | ✅ 自动化验证完成（有残余观察项） | 统一音频混音/程序化 BGM/场景切换/音效声部池/性能采样/Flare 池/镜头；V0.7.7 构建复测：`-perfdemo` 3 场 avgMs 16.73/16.72/16.71、`-camerademo` avgMs 25.25、`-longperfdemo` 2×45s avgMs 16.75、`-longperfdemo90` 2×90s avgMs 16.76，全部 complete ok；`GGO_Performance_V077_Acceptance.md`、`GGO_AudioSystem_Design.md` |
| 7 整合发布 | 🟡 候选版完成，最终验收/签字未完成 | V0.7.8 构建全部运行时演示与 UI 流程回归通过（见 §3）；性能/平衡复测完成；**真人桌面点击全流程验收与正式发布签字未完成**；push 待重试 |

## 3. 自动化验证汇总（当前候选版）
### 3.1 核心测试（Editor batchmode，V0.7.8 代码）
- **349 / 349 PASS**（`artifacts/unity-tests-v078c.log`：`GGO_CORE_TESTS_DONE passed=349 failed=0`）；含 V0.7.8 新增 4 项 `V078AiCopyRuleTests`。
- 历史：V0.7.4 326 → V0.7.5 345 → V0.7.8 349（V0.7.9 临时实验 350，已回退）。

### 3.2 V0.7.8 构建运行时演示（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-autodemo -half=30` | **15/15 ok**（3:0；shots 11/5、passes 45/34、saves 0/1、skills 19/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 3） | `artifacts/unity-player-autodemo-v078.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v078.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry） | `artifacts/unity-player-control-v078.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v078.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v078.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v078.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v078.log`、`-read-v078.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v078.log`、`unity-curvedrop-smoke.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；副标题显示 V0.7.8 | `artifacts/unity-uiflow-write-v078.log`、`unity-uiflow-read-v078.log` |
| `-combodemo -capture` | **8/8**（真实 UI 释放剑道连击波：高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v078-combodemo.log`、`unity-player-combodemo-v078.log` |
| `-learnedsdemo -capture` | **10/10**（真实 UI 释放复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗、按钮状态切换） | `artifacts/unity-v078-learnedsdemo.log`、`unity-player-learnedsdemo-v078.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 门将脱手→0.18s 后第二波 comboWave，saveTick=162→waveTick=184；seed 20260817 门将抱住→取消 pending=0） | `artifacts/unity-v078-combodropdemo.log`、`unity-player-combodropdemo-v078.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入） | 实测 |

### 3.3 性能复测（V0.7.7 构建；V0.7.8 仅改 AI 决策规则，未改渲染/物理/音频）
| 演示 | avgMs | maxMs | samples | gcDelta | peakMemMB | 结果 |
|---|---|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | 16.73 / 16.72 / 16.71 | 3482.49 | 600×3 | 36 / 69 / 94 | 12.1 / 16.5 / 17.1 | complete ok |
| `-camerademo` 12 次切镜头 | 25.25 | 3490.36 | 421 | 19 | 11.5 | complete ok |
| `-longperfdemo` 2×45s | 16.75 | 3489.16 | 600 | 192 | 11.6 | complete ok |
| `-longperfdemo90` 2×90s | 16.76 | 3533.78 | 600 | 382 | 11.6 | complete ok |
- 解读：常规/长时对局平均≈16.7ms（60fps）；镜头频繁切换 25.25ms（≈40fps）为已知较重负载未优化；maxMs≈3.5s 为启动/首帧加载峰值（监控从启动即采样，未剔除首帧）。详见 `GGO_Performance_V077_Acceptance.md`。

### 3.4 平衡复测（只测量未调参）
- **15s 全战阵 × 两 seed（V0.7.7 代码，840 场）**：tango 232、shura 198、demon 177、samba 174、lions 174、shen_dun 172、chizu 154、hornet 153、doha 146、wheel 128、flying_bird 120、wolf 119、yiqing 106、baiyasi 84、phantom 59。wheel 下滑与 AI 释放 `wheel_copy_technique` 强相关（绝招 0→192）。
- **V0.7.8 三臂 A/B（各 840 场）**：purposeful/on/off 合计 2207/2196/2218；wheel 157/128/161（purposeful 相对 on +29、接近 off −4）；shura 178/198/191（−20）；落地 purposeful 规则为 V0.7.8 默认 AI 行为，未改技能数值。详见 `GGO_Balance_V078_AiCopyAB.md`。
- **V0.7.8 30s 全战阵 × 两 seed（840 场）**：tango 266（PPG 2.375）居首、phantom 38（0.339）垫底；wheel 156（PPG 1.393，旧 30s 基线 1.571，−0.179）、shura 181（1.616，旧 1.732，−0.116）；15s 与 30s 排序差异明显（shen_dun 第7→第2、lions 第5→并列第3、baiyasi PPG 0.965→0.663），短半场两 seed 噪声大，不宜据此精细调参。详见 `GGO_Balance_V078_30s_TwoSeed.md`。
- **V0.7.9 阴性 A/B（已回退）**：已学会后把复制/复刻当盘带技释放的概率缩放 0.35（两 seed 840 场）与 1.0（单 seed 420 场）结果与 purposeful 基线 SHA256 完全相同（分支从未触发：学会后 `learnedSkillId` 很快被 `LearnedReuse` 消耗）；临时改动已回退，未改技能数值。详见 `GGO_Balance_V079_CopyDribbleScale.md`。

## 4. 已知残余项与阻塞（如实）
1. **最终人工验收未完成**：真人在桌面 UI 上逐步鼠标点击全流程（新游戏→选队→配置→比赛→指令/接管/释放→绝招→终场→成长→解锁→赛事→剧情→存档→退出→重启恢复）与正式发布签字。桌面 Computer Use 此前超时/未获准，本会话不自行重试；需用户授权或手工完成。
2. **阶段3 资料 BLOCKERS**：6 队无独立战阵（柏亚斯、森巴、飞鸟、多哈哥、一清、恶魔之名——缺可核实战阵名）；各新队领队/控制者/替补资料待核实；未编造原作资料，保持缺省并记录。
3. **技能参数为游戏设计建议非官方**（`parametersAreOfficial=false`）：所有新增数值/弧线/连携/学习参数待原作动画逐帧核对；无专属动画/配音/解说；三招连携以多波真实攻门近似，无逐人跑位编排。
4. **平衡观察项（未调参）**：30s 下 tango 266 分居首、phantom 38 分垫底；wheel/shura 相对旧 30s 基线小幅下降；15s 短半场排序噪声大；防守端失球偏高（phantom 253、chizu 259、shen_dun 156）。未做 45s/90s 平衡矩阵与逐技能 A/B（除复制技规则外）。
5. **性能观察项**：镜头频繁切换 avgMs 25.25（≈40fps）未优化；maxMs≈3.5s 为启动/首帧峰值未剔除；长时对局 gcDelta 192/382 未优化。
6. **推送待重试**：本地领先 origin 10 个提交；代理 `127.0.0.1:22307` 不可达；代理恢复后 `git push origin feature/ggo-full-singleplayer`。
7. **其他**：跨版本存档迁移仅 version=1；赛事仅新星杯 4 队 + 群星挑战杯 8 队；剧情为原创支线；无官方剧情资料。

## 5. 人工验收清单（待用户/桌面执行）
- [ ] 正常启动 `GGOArena.exe`，主菜单副标题显示 `V0.7.8`，无异常日志。
- [ ] 新游戏→选择球队（15 队可选）→部署（首发 5 人含门将、阵型、领队、模式/时长）→开始比赛。
- [ ] 比赛中：全队指令（W/S/A/D/Shift/C/F/G/V/B/H/J 与底栏按钮）、接管（E）、个人指令、换人、暂停/恢复、镜头切换、音频开关。
- [ ] 绝招：选中球员→换绝招→释放（R）；复制术学习后底栏“复刻 (K)”按钮就绪/点击/消耗状态；连击后续波（可选观察）。
- [ ] 终场报告→导出 JSON→返回部署/再来一场；成长/熟练度/球队档案/任务/金币回写。
- [ ] 赛事：新星杯 4 队、群星挑战杯 8 队；剧情：新星之路/挑战之路；任务列表；设置（音量/静音/镜头/姓名牌）。
- [ ] 退出→重启→继续游戏：存档恢复（slot1 或新建存档）；存档位置 `%USERPROFILE%\AppData\LocalLow\GGO Prototype\GGO 超智能足球\`。
- [ ] 正式发布签字：发布说明终稿、版本号/构建哈希、已知问题确认。

## 6. 证据索引
- 核心：`artifacts/unity-tests-v078c.log`（349/349）
- 构建：`artifacts/unity-buildwin-v078.log`（Succeeded，71,175,068 bytes）
- 运行时演示：`artifacts/unity-player-*-v078.log`、`unity-v078-combodemo.log`、`unity-v078-learnedsdemo.log`、`unity-v078-combodropdemo.log`、`unity-uiflow-write-v078.log`、`unity-uiflow-read-v078.log`、`unity-runtime-smoke.log`、`unity-feature-smoke.log`、`unity-control-smoke.log`、`unity-name-smoke.log`、`unity-team-smoke.log`、`unity-e2e-smoke.log`、`unity-e2e-restart.log`、`unity-curvedrop-smoke.log`
- 性能：`artifacts/unity-perf-smoke-v077.log`、`unity-camera-smoke-v077.log`、`unity-longperf-smoke-v077.log`、`unity-longperf90-smoke-v077.log`
- 平衡：`artifacts/unity-v05-balance-15s-form-seed20260730.json`、`...20260731.json`、`...-v077-copyai-on.json`、`...-nocopyai.json`、`...-v078-purposeful.json`、`...seed20260730-copyscale1.json`、`unity-v05-balance-15s-form-v078-ab-copyai.json`、`unity-v05-balance-30s-form-seed20260730.json`、`...20260731.json`、`unity-v05-balance-30s-form-v078-two-seeds-standings.json`、`unity-v05-balance-30s-form-v078-ppg-table.json`、`pre-v077-*`、`pre-v078-*`
- 文档：`docs/GGO_Final_Feature_Acceptance.md`、`GGO_Final_Balance_Report.md`、`GGO_Final_Release_Checklist.md`、`GGO_Final_KnownIssues.md`、`GGO_Release_Notes.md`、`GGO_Final_Regression_TestReport.md`、`GGO_Performance_V077_Acceptance.md`、`GGO_SkillEffects_V074/V075/V076_Runtime/V077_DropFollowUp.md`、`GGO_Balance_V077_TwoSeed/V078_AiCopyAB/V078_30s_TwoSeed/V079_CopyDribbleScale.md`、`Documentation/AutonomousDevelopment/{PROGRESS,CHANGELOG,REGRESSION_LOG,NEXT_ACTION}.md`

## 7. 最终结论
- **可独立游玩的 Windows 单机候选版已交付**：V0.7.8 构建 0 errors；核心 349/349；V0.7.8 构建全部运行时演示与 UI 流程回归通过；性能/平衡复测完成并有原始数据；用户存档 slot1 未被演示写入。
- **最终正式发布验收未完成**：仍缺真人桌面点击全流程验收与正式发布签字；阶段3 资料 BLOCKERS 未解除；push 待重试。目标保持 **active**，不宣称最终正式发布版。
