# GGO Arena 最终验收汇总报告（V0.7.40 候选版，2026-12-25）

> **补充（V0.7.40 RC 分发包，2026-12-25）**：已生成发布候选 Windows x64 分发包 `artifacts/GGOArena_V0.7.40_Windows_x64_RC.zip`（**27,119,241 bytes**，SHA256 `434F647441385E62D2877D258CE62BE2016A3DB9754F11D3EE38A243FFE483F2`，155 条目：126 个构建文件 + `README_RC.txt` + `Docs/` 27 份文档）。解压到临时目录后 `GGOArena.exe` 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2005 awakeEndRealtimeMs=2287 awakeDurationMs=281 firstUpdateRealtimeMs=2799 firstFrameDeltaMs=2792`（`artifacts/unity-player-rcverify-v0740.log`）。**端到端复验**：同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **100/100 ok**（`artifacts/unity-v0740-rc-championsdemo.log`、`unity-player-rcverify-champions-v0740.log`；74s 正常退出，无异常；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 巅峰联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + 传奇之路完整 UI 流程 + 巅峰之路完整 UI 流程 + 荣耀之路完整 UI 流程 + Quests 18/18；用户真实 slot1 未被写入）。验证后临时目录已删除。**扩展复验**：重新解压 RC zip（SHA256 复核一致）后直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（副标题 V0.7.40）、`-uiflowdemo=read` → **13/13 ok**（重启恢复验证通过）；再次解压运行 `-autodemo -half=30` → **15/15 ok**（6:1；shots 26/3、passes 22/28、saves 1/12、skills 16/8、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 7；manual_fire_shot_cast ok、combo_twin_star_shot ok）；临时目录均已删除（无 `_rc_*` 残留）。分发包为**候选版（非最终正式发布）**，未签名/未做安装器/未做多硬件兼容性测试。详见 `docs/GGO_ReleaseCandidate_V0740_Package.md`。


> **结论先行**：V0.7.40 是**可独立游玩的 Windows 单机候选版**。阶段0–6 的自动化/运行时验证与阶段7 的候选构建、回归、性能复测、平衡复测、内容扩展均已完成并有证据。**最终正式发布尚未完成**：仍缺①真人在桌面上的逐步鼠标点击全流程验收（本会话为 API 驱动，桌面 Computer Use 此前超时未获准，不自行重试）与②正式发布签字/发布说明终稿。另：阶段3 的 6 队无独立战阵、各队领队/控制者/替补资料待核实（缺原始资料，记录为 BLOCKERS）。**推送已恢复**：本轮 `git push origin feature/ggo-full-singleplayer` 成功（`b6d0626..b52f4e4`），远端已更新到 V0.7.40，随后推送状态说明 `3340625`，当前 `origin=3340625`、`HEAD=3340625`。因此本报告**不宣称最终正式发布版**，目标保持 active。

## 1. 交付物与版本
| 项 | 值 |
|---|---|
| 候选构建 | `UnityProject/Build/GGOArena.exe`（Windows x64，Unity 2022.3.62f3c1） |
| bundleVersion | **0.7.40**（主菜单副标题 `单机版 · 选择入口 · V0.7.40`） |
| 构建大小/错误 | **71,249,308 bytes，0 errors**（`artifacts/unity-buildwin-v0740.log`：`GGO_BUILD_WINDOWS_RESULT Succeeded`） |
| 分支 | `feature/ggo-full-singleplayer`（未合并 main） |
| 本地/远端提交 | 最新 `3340625`（推送状态说明）；代码/构建对应 V0.7.40 提交 `b52f4e4`；`origin/feature/ggo-full-singleplayer` 已同步到 `3340625`（**推送成功**） |
| 数据资产 | `GGO_BUILD_ALL_OK cards=79 skills=96 leaders=6 formations=30 arrays=25 teams=15` |
| 技能库状态 | 96 项全部 `Implemented`；`EffectPendingVerification=0`、`DocumentedPending=0` |
| 内容规模 | 15 队可玩；**6 项单机赛事**（新星杯 4 队、群星挑战杯 8 队、冠军联赛杯 8 队、世界冠军杯 8 队、精英联赛 8 队、巅峰联赛 8 队）；**7 条原创支线**（新星杯之路/挑战之路/冠军之路/世界之路/传奇之路/巅峰之路/荣耀之路，各 4 节点）；**18 项任务**（含收官任务“传奇领队”“全赛事制霸”“全任务达成”）；25 套战阵 |

## 2. 阶段0–7 状态总表
| 阶段 | 状态 | 主要证据 |
|---|---|---|
| 0 审计/规划 | ✅ 完成 | `docs/GGO_Current_Architecture_Audit.md`、`GGO_Phase0_Implementation_Plan.md`、`GGO_Technical_Debt_Report.md` |
| 1 规则/换人/统计基础 | ✅ 完成 | `GGO_MatchRules_Specification.md`、`GGO_MatchStateMachine_Design.md`、`GGO_MatchStatistics_Specification.md`、`GGO_Phase1_TestReport.md` |
| 2 数据校验/导出工具 | ✅ 完成 | `GGO_DataValidation_Report.md`（errors=[]）、`GGO_Phase2_Migration_Report.md`、`GGO_Test_Baseline_Report.md` |
| 3 球队接入 | 🟡 部分完成（有记录 BLOCKERS） | 15 队可玩（79 卡/96 技能/6 领队/30 阵型/25 战阵）；8 队有 16 套独立战阵 + 赤足 9 套 = 25；**6 队无独立战阵**（柏亚斯、森巴、飞鸟、多哈哥、一清、恶魔之名——设定文档未提供可核实战阵名）；各新队领队/控制者/替补资料待核实。见 `GGO_Final_Team_Completion_Matrix.md`、`GGO_TeamIntegration_TestReport.md`、`GGO_Final_KnownIssues.md` |
| 4 技能/组合/战阵/成长 | ✅ 自动化验证完成（数值为游戏设计建议非官方） | 96 技能全部 Implemented（V0.7.3 曲坠弹地、V0.7.4 极地急转/弯月扫堂/扫堂腿/狙击轨迹/熔岩封阻/铁甲流星锤、V0.7.5 剑道连击波/火狮爪阵/蜂群迭影/复制术/复刻术、V0.7.8 purposeful AI 复制规则）；成长/熟练度/收集/球队档案/25 战阵持久化；`GGO_SkillEffects_V074.md`、`V075.md`、`V076_Runtime.md`、`V077_DropFollowUp.md`、`GGO_Balance_V077_TwoSeed.md`、`GGO_Balance_V078_AiCopyAB.md`、`GGO_Balance_V078_30s_TwoSeed.md`、`GGO_Balance_V079_CopyDribbleScale.md` |
| 5 单机赛事与剧情 | ✅ 自动化/运行时验证完成（原创内容标注） | 统一存档 v1 SHA256/.bak/迁移；新星杯 4 队淘汰 + 群星挑战杯 8 队 knockout8 + 冠军联赛杯 8 队 knockout8（V0.7.13，完成群星挑战杯并领取奖励后开放；奖励 1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁）+ 世界冠军杯 8 队 knockout8（V0.7.21，完成冠军联赛杯并领取奖励后开放；奖励 2000 金币 + 魔法幻影/火石/闪星射球解锁）+ 精英联赛 8 队 knockout8（V0.7.30，完成世界冠军杯并领取奖励后开放；teamIds tango/shura/demon/shen_dun/hornet/wheel/wolf/phantom；奖励 3000 金币 + 解锁 phantom/phantom_wushi/phantom_save）+ 巅峰联赛 8 队 knockout8（V0.7.40，完成精英联赛并领取奖励后开放；teamIds tango/shura/demon/shen_dun/hornet/wheel/wolf/phantom；奖励 4000 金币 + 解锁 phantom/phantom_wushi/phantom_save）；七条原创支线：`rookie_road`、`star_road`、`champions_road`（V0.7.16，4 节点：champions_01 对话、champions_02 对手探戈 +200、champions_03 对手神盾 +300、champions_04 收官 +500 金币并解锁 demon/demon_heidi/demon_dragon_shot；完成挑战之路后开放）、`world_road`（V0.7.27，4 节点：world_01 对话、world_02 对手魔法幻影 +300、world_03 对手修罗门 +400、world_04 收官 +600 金币并解锁 phantom/phantom_huohua/starlight_shot；完成冠军之路后开放）、`legend_road`（V0.7.34，4 节点：legend_01 对话、legend_02 对手探戈 +400、legend_03 对手神盾 +500、legend_04 收官 +800 金币并解锁 phantom/phantom_wushi/phantom_save；完成世界之路后开放）、`peak_road`（V0.7.37，4 节点：peak_01 对话、peak_02 对手探戈 +500、peak_03 对手神盾 +600、peak_04 收官 +1000 金币并解锁 phantom/phantom_wushi/phantom_save；完成传奇之路后开放）、`glory_road`（V0.7.38，4 节点：glory_01 对话、glory_02 对手探戈 +600、glory_03 对手神盾 +700、glory_04 收官 +1200 金币并解锁 phantom/phantom_wushi/phantom_save；完成巅峰之路后开放）；18 项任务（含 V0.7.15 `champions_champion` +500、V0.7.16 `champions_road_done` +300、V0.7.21 `world_champion` +800、V0.7.27 `world_road_done` +400、V0.7.30 `elite_champion` +1000、V0.7.32 `legend_leader` +1000、V0.7.33 `all_events_master` +1500、V0.7.34 `legend_road_done` +500、V0.7.36 `all_quests_master` +2000、V0.7.37 `peak_road_done` +600、V0.7.38 `glory_road_done` +700、V0.7.40 `peak_champion` +1200）；主菜单/赛事/剧情/设置/任务 UI；`-uiflowdemo` 写 35/35、读 13/13；`-championsdemo` **100/100**（V0.7.40：冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 巅峰联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + 传奇之路完整 UI 流程 + 巅峰之路完整 UI 流程 + 荣耀之路完整 UI 流程→Quests 18/18；用户 slot1 未被写入）；`GGO_ChampionsCup_V0713.md`、`GGO_ChampionsCup_V0714_Runtime.md`、`GGO_ChampionsQuest_V0715.md`、`GGO_ChampionsRoad_V0716.md`、`GGO_ChampionsRoad_V0717_Runtime.md`、`GGO_WorldCup_V0721.md`、`GGO_WorldCup_V0722_Runtime.md`、`GGO_WorldRoad_V0727.md`、`GGO_WorldRoad_V0728_Runtime.md`、`GGO_EliteLeague_V0730.md`、`GGO_EliteLeague_V0731_Runtime.md`、`GGO_LegendLeader_V0732.md`、`GGO_AllEventsMaster_V0733.md`、`GGO_LegendRoad_V0734.md`、`GGO_LegendRoad_V0735_Runtime.md`、`GGO_AllQuestsMaster_V0736.md`、`GGO_PeakRoad_V0737.md`、`GGO_GloryRoad_V0738.md`、`GGO_PeakLeague_V0740.md` |
| 6 程序化表现与音频 | ✅ 自动化验证完成（有残余观察项；V0.7.39 微优化无显著 GC 收益） | 统一音频混音/程序化 BGM/场景切换/音效声部池/性能采样/Flare 池/镜头；V0.7.9 稳态帧时间指标；V0.7.11 3D 视图延迟构建（EnsureView）；V0.7.12 草皮贴图生成优化（pitch 783→177–179ms，GGOView.Build ≈803→≈194ms）；V0.7.18 UI 刷新节流 45ms→90ms（长时 GC 次数 203→178、385→345）；V0.7.19 稳态尖峰归因（11/11 尖峰与 GC 计数变化同帧）；V0.7.20 UI 文本引用缓存（消除周期刷新 Transform.Find/GetComponentInChildren；GC 次数/尖峰无显著下降，如实记录）；V0.7.23 UI 高频文本脏检查（长时 GC 190→173、348→331）；V0.7.24 扩大脏检查 + 人机合一/对手分析节流 0.45s（长时 GC 173→166、331→319）；V0.7.25 RowStatus 引用缓存 + 复刻标签脏检查（短场 GC 188→178，长时噪声）；V0.7.26 绝招列表按球员缓存（GC 无显著变化，噪声）；V0.7.29 缓存按钮背景 Image 与阵型 id（GC 无显著变化，噪声）；V0.7.39 名单号码/状态原因脏检查（每 90ms 刷新最多省 10 次字符串赋值/分配；GC 无显著变化：perfdemo 182 对照 174、camerademo 17 对照 16、longperfdemo 167 对照 167、longperfdemo90 315 对照 318，均噪声范围；如实记录，不宣称性能提升）；性能复测（V0.7.39 构建，当前性能代码与 V0.7.40 相同）：稳态平均帧时间 16.68–16.99ms（≈59–60fps），4 项性能演示全部 complete ok；正常启动首帧 2630ms（V0.7.18 复测）、演示模式首帧 2858–2860ms；`GGO_Performance_V077_Acceptance.md`、`GGO_Performance_V079_SteadyState.md`、`GGO_Startup_V0710_Breakdown.md`、`GGO_Startup_V0711_LazyView.md`、`GGO_Startup_V0712_PitchTexture.md`、`GGO_Performance_V0717_Acceptance.md`、`GGO_Performance_V0718_UiThrottle.md`、`GGO_Performance_V0719_SpikeAttribution.md`、`GGO_Performance_V0720_UiTextCache.md`、`GGO_Performance_V0723_UiDirtyChecks.md`、`GGO_Performance_V0724_UiDirtyChecks2.md`、`GGO_Performance_V0725_UiRowReuseCache.md`、`GGO_Performance_V0726_SkillListCache.md`、`GGO_Performance_V0729_UiBgCache.md`、`GGO_Performance_V0739_RosterDirtyChecks.md` |
| 7 整合发布 | 🟡 候选版完成，最终验收/签字未完成 | V0.7.40 构建全量运行时回归通过（见 §3）；性能/平衡复测完成；**真人桌面点击全流程验收与正式发布签字未完成**；推送已恢复并成功（origin=3340625） |

## 3. 自动化验证汇总（当前候选版 V0.7.40）
### 3.1 核心测试（Editor batchmode，V0.7.40 代码）
- **499 / 499 PASS**（`artifacts/unity-tests-v0740.log`：`GGO_CORE_TESTS_DONE passed=499 failed=0`）。
- 演进：V0.7.4 326 → V0.7.5 345 → V0.7.8 349 → V0.7.9 352 → V0.7.13 364 → V0.7.15 365 → V0.7.16 379 → V0.7.19 380 → V0.7.21 394 → V0.7.26 395 → V0.7.27 409 → V0.7.30 424 → V0.7.32 430 → V0.7.33 436 → V0.7.34 450 → V0.7.36 456 → V0.7.37 470 → V0.7.38 484 → V0.7.40 499（新增 15 项 `V100PeakLeagueTests`）。

### 3.2 V0.7.40 最终构建运行时演示（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.40**；赛事菜单检查含 `PickWorldCup`/`PickElite`/`PickPeakLeague`、剧情菜单检查含 `PickWorldRoad`/`PickLegendRoad`/`PickPeakRoad`/`PickGloryRoad` | `artifacts/unity-uiflow-write-v0740.log`、`unity-uiflow-read-v0740.log` |
| `-championsdemo -capture` | **100/100 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 巅峰联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + 传奇之路完整 UI 流程 + 巅峰之路完整 UI 流程 + 荣耀之路完整 UI 流程 + Quests 18/18；用户 slot1 未写入） | `artifacts/unity-v0740-championsdemo.log`、`unity-player-championsdemo-v0740.log`、`artifacts/unity-champions-shots/`（42 张） |
| `-autodemo -half=30` | **15/15 ok**（5:0；shots 23/3、passes 38/48、saves 2/10、skills 18/4、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5） | `artifacts/unity-player-autodemo-v0740.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0740.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，16s） | `artifacts/unity-player-control-v0740.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0740.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0740.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0740.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0740.log`、`-read-v0740.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0740.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 门将脱手→0.18s 后第二波 comboWave，saveTick=162→waveTick=184；seed 20260817 抱住→取消 pending=0） | `artifacts/unity-v0740-combodropdemo.log`、`unity-player-combodropdemo-v0740.log` |
| `-combodemo -capture` | **8/8**（真实 UI 释放剑道连击波：高弧线 0.812m、maxVy 4.19m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0740-combodemo.log`、`unity-player-combodemo-v0740.log` |
| `-learnedsdemo -capture` | **10/10**（真实 UI 释放复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗、按钮状态切换） | `artifacts/unity-v0740-learnedsdemo.log`、`unity-player-learnedsdemo-v0740.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录；无残留 GGOArena 进程 | 实测 |

### 3.3 性能复测（V0.7.39 构建，当前性能代码与 V0.7.40 相同；V0.7.40 未改性能代码、未重跑性能演示）
| 演示 | avgMs（原始） | steadyAvgMs | steadyMaxMs | hitches | spikes / spikeGc | gcDelta | peakMemMB | 结果 |
|---|---|---|---|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | 16.69 / 16.70 / 16.72 | 16.85 / 16.80 / 16.77 | 98.44 | 1/1/1 | 2/2/2 / 2/2/2 | 36/59/87（合计 182） | 12.1 / 17.0 / 17.0 | complete ok |
| `-camerademo` 12 次切镜头 | 23.72 | 16.99 | 86.75 | 1 | 2 / 2 | 17 | 11.5 | complete ok |
| `-longperfdemo` 2×45s | 16.75 | 16.70 | 85.47 | 1 | 3 / 3 | 167 | 11.5 | complete ok |
| `-longperfdemo90` 2×90s | 16.74 | 16.68 | 91.15 | 1 | 3 / 3 | 315 | 11.5 | complete ok |
- 对照 V0.7.29（同性能代码基线）：perfdemo gcDelta 32/57/85（合计 174）→ V0.7.39 182（+8，+4.6%，噪声）；camerademo 16→17（+1）；longperfdemo 167→167（0）；longperfdemo90 318→315（−3，−0.9%，噪声）。V0.7.39 改动为名单号码/状态原因脏检查（每 90ms 刷新最多省 10 次字符串赋值/分配），**无显著 GC 收益，如实记录，不宣称性能提升**。
- 优化历程（长时 gcDelta 2×45s / 2×90s）：V0.7.17 基线 203/385 → V0.7.18 UI 刷新节流 178/345 → V0.7.20 UI 文本引用缓存 190/348（噪声）→ V0.7.23 高频文本脏检查 173/331 → V0.7.24 扩大脏检查 + 人机合一/对手分析节流 166/319 → V0.7.25 RowStatus 缓存 + 复刻标签脏检查 171/329（噪声）→ V0.7.26 绝招列表缓存 166/325（噪声）→ V0.7.29 按钮背景 Image/阵型 id 缓存 167/318（噪声）→ V0.7.39 名单号码/状态原因脏检查 167/315（噪声）。相对 V0.7.17 基线累计下降约 17.7%/18.2%。
- 解读：稳态平均帧时间 16.68–16.99ms（≈59–60fps）；V0.7.19 归因确认稳态偶发尖峰（50–100ms）全部与 GC 计数变化同帧；V0.7.39 全部稳态尖峰仍与 GC 同帧（2/2/2、2、3、3）；`-camerademo` 原始 avgMs 23.72 仍受单个启动长帧在 424 帧窗口内摊薄影响，稳态 16.99ms 才是对局真实帧时间；4 项演示各 1 次 hitch（>100ms）均为启动/首帧；对局中稳态最大帧 85–98ms 偶发尖峰；启动/首帧长帧（正常启动 2630ms、演示模式 2858–2860ms）未进一步优化。详见 `GGO_Performance_V0718_UiThrottle.md`、`GGO_Performance_V0719_SpikeAttribution.md`、`GGO_Performance_V0720_UiTextCache.md`、`GGO_Performance_V0723_UiDirtyChecks.md`、`GGO_Performance_V0724_UiDirtyChecks2.md`、`GGO_Performance_V0725_UiRowReuseCache.md`、`GGO_Performance_V0726_SkillListCache.md`、`GGO_Performance_V0729_UiBgCache.md`、`GGO_Performance_V0739_RosterDirtyChecks.md`。

### 3.4 平衡复测（只测量未调参）
- **V0.7.7 15s 全战阵 × 两 seed（840 场）**：tango 232、shura 198、demon 177、samba 174、lions 174、shen_dun 172、chizu 154、hornet 153、doha 146、wheel 128、flying_bird 120、wolf 119、yiqing 106、baiyasi 84、phantom 59。wheel 下滑与 AI 释放 `wheel_copy_technique` 强相关（绝招 0→192）。
- **V0.7.8 三臂 A/B（各 840 场）**：purposeful/on/off 合计 2207/2196/2218；wheel 157/128/161（purposeful 相对 on +29、接近 off −4）；shura 178/198/191（−20）；落地 purposeful 规则为 V0.7.8 默认 AI 行为，未改技能数值。详见 `GGO_Balance_V078_AiCopyAB.md`。
- **V0.7.8 30s 全战阵 × 两 seed（840 场）**：tango 266（PPG 2.375）居首、phantom 38（0.339）垫底；wheel 156（PPG 1.393，旧 30s 基线 1.571，−0.179）、shura 181（1.616，旧 1.732，−0.116）；15s 与 30s 排序差异明显（shen_dun 第7→第2、lions 第5→并列第3、baiyasi PPG 0.965→0.663），短半场两 seed 噪声大，不宜据此精细调参。详见 `GGO_Balance_V078_30s_TwoSeed.md`。
- **V0.7.9 阴性 A/B（已回退）**：已学会后把复制/复刻当盘带技释放的概率缩放 0.35（两 seed 840 场）与 1.0（单 seed 420 场）结果与 purposeful 基线 SHA256 完全相同（分支从未触发：学会后 `learnedSkillId` 很快被 `LearnedReuse` 消耗）；临时改动已回退，未改技能数值。详见 `GGO_Balance_V079_CopyDribbleScale.md`。

## 4. 已知残余项与阻塞（如实）
1. **最终人工验收未完成**：真人在桌面 UI 上逐步鼠标点击全流程（新游戏→选队→配置→比赛→指令/接管/释放→绝招→终场→成长→解锁→赛事→剧情→存档→退出→重启恢复）与正式发布签字。桌面 Computer Use 此前超时/未获准，本会话不自行重试；需用户授权或手工完成。
2. **阶段3 资料 BLOCKERS**：6 队无独立战阵（柏亚斯、森巴、飞鸟、多哈哥、一清、恶魔之名——缺可核实战阵名）；各新队领队/控制者/替补资料待核实；未编造原作资料，保持缺省并记录。
3. **技能参数为游戏设计建议非官方**（`parametersAreOfficial=false`）：所有新增数值/弧线/连携/学习参数待原作动画逐帧核对；无专属动画/配音/解说；三招连携以多波真实攻门近似，无逐人跑位编排；复制/复刻仅限本场真实出现过的射门/盘带招式、无跨场持久化、模仿威力固定 80%。
4. **原创内容声明**：冠军联赛杯（V0.7.13）、冠军联赛杯任务（V0.7.15）、第三条原创支线「冠军之路」及其任务（V0.7.16）、第四项原创单机赛事「世界冠军杯」及其任务（V0.7.21）、第四条原创支线「世界之路」及其任务（V0.7.27）、第五项原创单机赛事「精英联赛」及其任务（V0.7.30）、收官任务「传奇领队」（V0.7.32）、收官任务「全赛事制霸」（V0.7.33）、第五条原创支线「传奇之路」及其任务（V0.7.34）、终极收官任务「全任务达成」（V0.7.36）、第六条原创支线「巅峰之路」及其任务（V0.7.37）、第七条原创支线「荣耀之路」及其任务（V0.7.38）、第六项原创单机赛事「巅峰联赛」及其任务（V0.7.40）均为**原创单机内容（非官方原作赛事/剧情/任务）**，名称/参赛队/奖励数值为游戏设计建议；未编造原作资料。
5. **平衡观察项（未调参）**：30s 两 seed 下 tango 266 分居首、phantom 38 分垫底；wheel/shura 相对旧 30s 基线小幅下降；15s 短半场排序噪声大；防守端失球偏高（phantom 253、chizu 259、shen_dun 156）；未做 45s/90s 平衡矩阵与逐技能 A/B（除复制技规则外）。
6. **性能观察项**：启动/首帧长帧（正常启动 2630ms、演示模式 2858–2860ms；hitches=1）未进一步优化；对局中稳态最大帧 85–98ms 偶发尖峰（V0.7.19 归因为 GC 暂停）；长时对局 gcDelta 167/315（V0.7.39；相对 V0.7.17 基线 203/385 累计下降约 17.7%/18.2%）；V0.7.25/V0.7.26/V0.7.29/V0.7.39 改动未带来显著额外 GC 下降（噪声范围）；`GC.GetAllocatedBytesForCurrentThread` 在 Unity Editor 返回 0，分配热点未定位；`GGOView.Build` 剩余 ≈194ms 未继续优化。
7. **推送已恢复**：`git push origin feature/ggo-full-singleplayer` 成功（`b6d0626..b52f4e4`），随后推送状态说明 `3340625`；当前 `origin=3340625`、`HEAD=3340625`，工作区干净。
8. **其他**：跨版本存档迁移仅 version=1；赛事 6 项（新星杯 4 队、群星挑战杯 8 队、冠军联赛杯 8 队、世界冠军杯 8 队、精英联赛 8 队、巅峰联赛 8 队）；剧情为 7 条原创支线（各 4 节点）；无官方剧情资料；演示中部分比赛比分为 `DebugSetScore` 设定（非 AI 实战结果，已在各报告标注）；`-controldemo` 偶发 1 次主动抢断时机 retry（complete ok）；`-autodemo` 偶发 1 次 `manual_fire_shot_cast` 时机失败（动作硬直中，复跑通过）。

## 5. 人工验收清单（待用户/桌面执行）
- [ ] 正常启动 `GGOArena.exe`，主菜单副标题显示 `V0.7.40`，无异常日志。
- [ ] 新游戏→选择球队（15 队可选）→部署（首发 5 人含门将、阵型、领队、模式/时长）→开始比赛。
- [ ] 比赛中：全队指令（W/S/A/D/Shift/C/F/G/V/B/H/J 与底栏按钮）、接管（E）、个人指令、换人、暂停/恢复、镜头切换、音频开关；注意 UI 周期刷新约 11Hz（动作触发即时），人机合一/对手分析文本约 0.45s 更新一次。
- [ ] 绝招：选中球员→换绝招→释放（R）；复制术学习后底栏“复刻 (K)”按钮就绪/点击/消耗状态；连击后续波（可选观察）。
- [ ] 终场报告→导出 JSON→返回部署/再来一场；成长/熟练度/球队档案/任务/金币回写。
- [ ] 赛事：新星杯 4 队、群星挑战杯 8 队、冠军联赛杯 8 队（完成群星挑战杯并领取奖励后开放）、世界冠军杯 8 队（完成冠军联赛杯并领取奖励后开放）、精英联赛 8 队（完成世界冠军杯并领取奖励后开放）、巅峰联赛 8 队（完成精英联赛并领取奖励后开放）；剧情：新星杯之路/挑战之路/冠军之路/世界之路/传奇之路/巅峰之路/荣耀之路（各 4 节点，依次解锁）；任务列表 18 项（含完成前四条支线的“传奇领队”、完成全部五项赛事的“全赛事制霸”、完成传奇之路的“传奇之路”、完成全部 14 项前置任务的“全任务达成”、完成巅峰之路的“巅峰之路”、完成荣耀之路的“荣耀之路”、完成巅峰联赛的“巅峰联赛冠军”）；设置（音量/静音/镜头/姓名牌）。
- [ ] 退出→重启→继续游戏：存档恢复（slot1 或新建存档）；存档位置 `%USERPROFILE%\AppData\LocalLow\GGO Prototype\GGO 超智能足球\`。
- [ ] 正式发布签字：发布说明终稿、版本号/构建哈希、已知问题确认。

## 6. 证据索引
- 核心：`artifacts/unity-tests-v0740.log`（499/499）
- 构建：`artifacts/unity-buildwin-v0740.log`（Succeeded，71,249,308 bytes）
- 运行时演示（V0.7.40）：`artifacts/unity-player-*-v0740.log`、`unity-v0740-championsdemo.log`、`unity-v0740-combodemo.log`、`unity-v0740-learnedsdemo.log`、`unity-v0740-combodropdemo.log`、`unity-uiflow-write-v0740.log`、`unity-uiflow-read-v0740.log`、`unity-runtime-smoke.log`、`unity-feature-smoke.log`、`unity-control-smoke.log`、`unity-name-smoke.log`、`unity-team-smoke.log`、`unity-e2e-smoke.log`、`unity-e2e-restart.log`、`unity-curvedrop-smoke.log`、`artifacts/unity-champions-shots/`（42 张）
- 性能：`artifacts/unity-player-perf-v0739.log`、`unity-perf-smoke-v0739.log`、`unity-player-camera-v0739.log`、`unity-camera-smoke-v0739.log`、`unity-player-longperf-v0739.log`、`unity-player-longperf90-v0739.log`、`unity-longperf90-smoke-v0739.log`；历史 `unity-*-smoke-v0729.log`、`v0717..v0726.log`
- 平衡：`artifacts/unity-v05-balance-15s-form-seed20260730.json`、`...20260731.json`、`...-v077-copyai-on.json`、`...-nocopyai.json`、`...-v078-purposeful.json`、`...seed20260730-copyscale1.json`、`unity-v05-balance-15s-form-v078-ab-copyai.json`、`unity-v05-balance-30s-form-seed20260730.json`、`...20260731.json`、`unity-v05-balance-30s-form-v078-two-seeds-standings.json`、`unity-v05-balance-30s-form-v078-ppg-table.json`、`pre-v077-*`、`pre-v078-*`
- 文档：`docs/GGO_Final_Feature_Acceptance.md`、`GGO_Final_Balance_Report.md`、`GGO_Final_Release_Checklist.md`、`GGO_Final_KnownIssues.md`、`GGO_Release_Notes.md`、`GGO_Final_Regression_TestReport.md`、`GGO_Performance_V0717_Acceptance.md`、`GGO_Performance_V0718_UiThrottle.md`、`GGO_Performance_V0719_SpikeAttribution.md`、`GGO_Performance_V0720_UiTextCache.md`、`GGO_Performance_V0723_UiDirtyChecks.md`、`GGO_Performance_V0724_UiDirtyChecks2.md`、`GGO_Performance_V0725_UiRowReuseCache.md`、`GGO_Performance_V0726_SkillListCache.md`、`GGO_Performance_V0729_UiBgCache.md`、`GGO_Performance_V0739_RosterDirtyChecks.md`、`GGO_Performance_V079_SteadyState.md`、`GGO_Startup_V0710_Breakdown.md`、`GGO_Startup_V0711_LazyView.md`、`GGO_Startup_V0712_PitchTexture.md`、`GGO_SkillEffects_V074/V075/V076_Runtime/V077_DropFollowUp.md`、`GGO_Balance_V077_TwoSeed/V078_AiCopyAB/V078_30s_TwoSeed/V079_CopyDribbleScale.md`、`GGO_ChampionsCup_V0713.md`、`GGO_ChampionsCup_V0714_Runtime.md`、`GGO_ChampionsQuest_V0715.md`、`GGO_ChampionsRoad_V0716.md`、`GGO_ChampionsRoad_V0717_Runtime.md`、`GGO_WorldCup_V0721.md`、`GGO_WorldCup_V0722_Runtime.md`、`GGO_WorldRoad_V0727.md`、`GGO_WorldRoad_V0728_Runtime.md`、`GGO_EliteLeague_V0730.md`、`GGO_EliteLeague_V0731_Runtime.md`、`GGO_LegendLeader_V0732.md`、`GGO_AllEventsMaster_V0733.md`、`GGO_LegendRoad_V0734.md`、`GGO_LegendRoad_V0735_Runtime.md`、`GGO_AllQuestsMaster_V0736.md`、`GGO_PeakRoad_V0737.md`、`GGO_GloryRoad_V0738.md`、`GGO_PeakLeague_V0740.md`、`GGO_ReleaseCandidate_V0718_Package.md`、`GGO_ReleaseCandidate_V0722_Package.md`、`GGO_ReleaseCandidate_V0726_Package.md`、`GGO_ReleaseCandidate_V0728_Package.md`、`GGO_ReleaseCandidate_V0729_Package.md`、`GGO_ReleaseCandidate_V0731_Package.md`、`GGO_ReleaseCandidate_V0732_Package.md`、`GGO_ReleaseCandidate_V0733_Package.md`、`GGO_ReleaseCandidate_V0735_Package.md`、`GGO_ReleaseCandidate_V0736_Package.md`、`GGO_ReleaseCandidate_V0737_Package.md`、`GGO_ReleaseCandidate_V0738_Package.md`、`GGO_ReleaseCandidate_V0739_Package.md`、`Documentation/AutonomousDevelopment/{PROGRESS,CHANGELOG,REGRESSION_LOG,NEXT_ACTION}.md`

## 7. 最终结论
- **可独立游玩的 Windows 单机候选版已交付**：V0.7.40 构建 0 errors；核心 499/499；V0.7.40 最终构建全部运行时演示与 UI 流程回归通过（含巅峰联赛完整 UI 流程 100/100）；性能复测（稳态 16.68–16.99ms、长时 GC 次数较 V0.7.17 基线累计下降约 17.7%/18.2%、尖峰归因 GC；V0.7.39 微优化无显著额外 GC 收益，如实记录）与平衡复测完成并有原始数据；用户存档 slot1 未被演示写入；**推送已恢复并成功（origin=3340625）**。
- **最终正式发布验收未完成**：仍缺真人桌面点击全流程验收与正式发布签字；阶段3 资料 BLOCKERS 未解除。目标保持 **active**，不宣称最终正式发布版。
