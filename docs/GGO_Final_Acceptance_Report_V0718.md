# GGO Arena 最终验收汇总报告（V0.7.18 候选版，2026-12-25）

> **更新（V0.7.19，2026-12-25）**：当前候选构建为 **V0.7.19**（bundleVersion 0.7.19，**71,198,108 bytes**，0 errors，`artifacts/unity-buildwin-v0719.log`）。V0.7.19 为阶段6 性能诊断：`GGOPerformanceMonitor` 新增 `spikeCount`（50ms<frameMs≤100ms 的稳态尖峰帧数）与 `spikeWithGcCount`（其中采样时 gcCount 相对上一采样发生变化的帧数）；`Sample` 统计、`Reset` 清零；`hitchCount`（>100ms）语义不变。`GGOApp` 5 处性能日志追加 `spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount}`。核心新增 1 项断言（60/70/80ms 三帧计入尖峰、120ms 长帧不计、GC 计数变化 2 帧计入 spikeWithGc）→ PASS（spikes=3 spikeGc=2 hitches=1）；Reset 断言追加 spikeCount/spikeWithGcCount==0。核心 **380/380 PASS**（`artifacts/unity-tests-v0719.log`）。归因结果（V0.7.19 构建）：`-perfdemo` 3 场 avgMs 16.73/16.72/16.69、maxMs 2885.68、steadyAvgMs 16.89/16.83/16.79、steadyMaxMs 87.35、steadySamples 779/1405/2027、hitches 1/1/1、**spikes 3/3/3、spikeGc 3/3/3**、gcDelta 37/66/91、peakMem 12.0/16.6/16.6MB，complete ok；`-camerademo` avgMs 23.74、maxMs 2875.00、samples 423、steadyAvgMs 16.99、steadyMaxMs 87.99、steadySamples 422、hitches 1、**spikes 2、spikeGc 2**、gcDelta 17、peakMem 11.6MB，complete ok；`-longperfdemo` 2×45s avgMs 16.76、maxMs 2864.55、steadyAvgMs 16.70、steadyMaxMs 86.07、steadySamples 6100、hitches 1、**spikes 3、spikeGc 3**、gcDelta 184、peakMem 11.6MB，complete ok；`-longperfdemo90` 2×90s avgMs 16.74、maxMs 2866.84、steadyAvgMs 16.68、steadyMaxMs 86.62、steadySamples 12372、hitches 1、**spikes 3、spikeGc 3**、gcDelta 348、peakMem 11.6MB，complete ok。结论：4 项演示共 11 个稳态尖峰（50–100ms），11 个全部与 GC 计数变化同帧（3/3、2/2、3/3、3/3）→ 对局中偶发 85–95ms 稳态最大帧来自 GC 暂停，而非渲染/逻辑计算尖峰。稳态平均帧时间仍为 16.68–16.99ms（≈59–60fps）；gcDelta 184/348 与 V0.7.18 的 178/345 基本一致（本轮未改分配行为，差异属运行波动）；hitches=1 为启动/首帧长帧（>100ms，不计入尖峰归因）。本轮只做归因，未进一步减少托管分配/未降低尖峰次数。V0.7.19 构建全量运行时回归通过：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.19）、championsdemo 26/26（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入）、autodemo 15/15（2:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，32s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10；slot1 未被写入；无 champions_demo_* 残留目录。局限：尖峰归因粗粒度（GC 计数变化同帧，不测精确暂停时长/不分代）；>100ms 启动/首帧长帧不计入尖峰统计；本轮只做归因，未进一步减少托管分配/未降低尖峰次数；对局中 85–95ms 偶发尖峰（2×90s 约 3 次）与启动/首帧长帧仍为残余观察项；性能数据为本机单次测量。详见 `docs/GGO_Performance_V0719_SpikeAttribution.md`。最终人工验收/签字与阶段3 资料 BLOCKERS 仍未完成，目标保持 active。
> **补充（V0.7.18 RC 分发包，2026-12-25）**：已生成发布候选 Windows x64 分发包 `artifacts/GGOArena_V0.7.18_Windows_x64_RC.zip`（**27,003,852 bytes**，SHA256 `9DDA2D6B80452E457A37CE058DDD0488F80D9B2F63FCAC94AE09A8B0CA1B6296`，135 条目：126 个构建文件 + `README_RC.txt` + `Docs/` 7 份文档）。解压到临时目录后 `GGOArena.exe` 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2017 awakeEndRealtimeMs=2127 awakeDurationMs=110 firstUpdateRealtimeMs=2639 firstFrameDeltaMs=2631`（`artifacts/unity-player-rcverify-v0718.log`）；验证后临时目录已删除。**端到端复验**：重新解压 RC zip（SHA256 复核一致）到临时目录后直接运行解压出的 `GGOArena.exe -championsdemo -capture` → **26/26 ok**（`artifacts/unity-v0718-rc-championsdemo.log`、`unity-player-rcverify-champions-v0718.log`；24s 正常退出，无异常；冠军联赛杯 UI 全流程 + 冠军之路完整 UI 流程两场剧情比赛→收官→Quests 8/8；用户真实 slot1 未被写入）。分发包为**候选版（非最终正式发布）**，未签名/未做安装器/未做多硬件兼容性测试。详见 `docs/GGO_ReleaseCandidate_V0718_Package.md`。


> **结论先行**：V0.7.18 是**可独立游玩的 Windows 单机候选版**。阶段0–6 的自动化/运行时验证与阶段7 的候选构建、回归、性能复测、平衡复测、内容扩展均已完成并有证据。**最终正式发布尚未完成**：仍缺①真人在桌面上的逐步鼠标点击全流程验收（本会话为 API 驱动，桌面 Computer Use 此前超时未获准，不自行重试）与②正式发布签字/发布说明终稿。另：阶段3 的 6 队无独立战阵、各队领队/控制者/替补资料待核实（缺原始资料，记录为 BLOCKERS）；本地提交领先远端（代理 `127.0.0.1:22307` 不可达，push 待重试）。因此本报告**不宣称最终正式发布版**，目标保持 active。

## 1. 交付物与版本
| 项 | 值 |
|---|---|
| 候选构建 | `UnityProject/Build/GGOArena.exe`（Windows x64，Unity 2022.3.62f3c1） |
| bundleVersion | **0.7.18**（主菜单副标题 `单机版 · 选择入口 · V0.7.18`） |
| 构建大小/错误 | **71,197,596 bytes，0 errors**（`artifacts/unity-buildwin-v0718b.log`：`GGO_BUILD_WINDOWS_RESULT Succeeded`） |
| 分支 | `feature/ggo-full-singleplayer`（未合并 main） |
| 本地提交 | 最新 `071bc0e`（推送状态说明）；代码/构建对应 V0.7.18 提交 `36a7e4f` |
| 远端状态 | `origin/feature/ggo-full-singleplayer` 仍为 `b6d0626`（V0.7.6）；本机代理 `127.0.0.1:22307` 不可达导致 push 多次失败，**推送待重试**（详见 `NEXT_ACTION.md`） |
| 数据资产 | `GGO_BUILD_ALL_OK cards=79 skills=96 leaders=6 formations=30 arrays=25 teams=15` |
| 技能库状态 | 96 项全部 `Implemented`；`EffectPendingVerification=0`、`DocumentedPending=0` |
| 内容规模 | 15 队可玩；3 项单机赛事（新星杯 4 队、群星挑战杯 8 队、冠军联赛杯 8 队）；3 条原创支线（新星杯之路/挑战之路/冠军之路，各 4 节点）；8 项任务；25 套战阵 |

## 2. 阶段0–7 状态总表
| 阶段 | 状态 | 主要证据 |
|---|---|---|
| 0 审计/规划 | ✅ 完成 | `docs/GGO_Current_Architecture_Audit.md`、`GGO_Phase0_Implementation_Plan.md`、`GGO_Technical_Debt_Report.md` |
| 1 规则/换人/统计基础 | ✅ 完成 | `GGO_MatchRules_Specification.md`、`GGO_MatchStateMachine_Design.md`、`GGO_MatchStatistics_Specification.md`、`GGO_Phase1_TestReport.md` |
| 2 数据校验/导出工具 | ✅ 完成 | `GGO_DataValidation_Report.md`（errors=[]）、`GGO_Phase2_Migration_Report.md`、`GGO_Test_Baseline_Report.md` |
| 3 球队接入 | 🟡 部分完成（有记录 BLOCKERS） | 15 队可玩（79 卡/96 技能/6 领队/30 阵型/25 战阵）；8 队有 16 套独立战阵 + 赤足 9 套 = 25；**6 队无独立战阵**（柏亚斯、森巴、飞鸟、多哈哥、一清、恶魔之名——设定文档未提供可核实战阵名）；各新队领队/控制者/替补资料待核实。见 `GGO_Final_Team_Completion_Matrix.md`、`GGO_TeamIntegration_TestReport.md`、`GGO_Final_KnownIssues.md` |
| 4 技能/组合/战阵/成长 | ✅ 自动化验证完成（数值为游戏设计建议非官方） | 96 技能全部 Implemented（V0.7.3 曲坠弹地、V0.7.4 极地急转/弯月扫堂/扫堂腿/狙击轨迹/熔岩封阻/铁甲流星锤、V0.7.5 剑道连击波/火狮爪阵/蜂群迭影/复制术/复刻术、V0.7.8 purposeful AI 复制规则）；成长/熟练度/收集/球队档案/25 战阵持久化；`GGO_SkillEffects_V074.md`、`V075.md`、`V076_Runtime.md`、`V077_DropFollowUp.md`、`GGO_Balance_V077_TwoSeed.md`、`GGO_Balance_V078_AiCopyAB.md`、`GGO_Balance_V078_30s_TwoSeed.md`、`GGO_Balance_V079_CopyDribbleScale.md` |
| 5 单机赛事与剧情 | ✅ 自动化/运行时验证完成（原创内容标注） | 统一存档 v1 SHA256/.bak/迁移；新星杯 4 队淘汰 + 群星挑战杯 8 队 knockout8 + **冠军联赛杯 8 队 knockout8（V0.7.13，完成群星挑战杯并领取奖励后开放；奖励 1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁）**；三条原创支线：`rookie_road`、`star_road`、**`champions_road`（V0.7.16，4 节点：champions_01 对话、champions_02 对手探戈 +200、champions_03 对手神盾 +300、champions_04 收官 +500 金币并解锁 demon/demon_heidi/demon_dragon_shot；完成挑战之路后开放）**；8 项任务（含 V0.7.15 `champions_champion` +500、V0.7.16 `champions_road_done` +300）；主菜单/赛事/剧情/设置/任务 UI；`-uiflowdemo` 写 35/35、读 13/13；`-championsdemo` 26/26（真实 UI 锁定→解锁→Start→PlayNext 真实比赛→终场回写→Claim→Quests 8/8；真实点击 Play 完成 champions_02/03 两场剧情比赛→终场回写→champions_04 收官→Quests 8/8；用户 slot1 未被写入）；`GGO_ChampionsCup_V0713.md`、`GGO_ChampionsCup_V0714_Runtime.md`、`GGO_ChampionsQuest_V0715.md`、`GGO_ChampionsRoad_V0716.md`、`GGO_ChampionsRoad_V0717_Runtime.md` |
| 6 程序化表现与音频 | ✅ 自动化验证完成（有残余观察项） | 统一音频混音/程序化 BGM/场景切换/音效声部池/性能采样/Flare 池/镜头；V0.7.9 稳态帧时间指标；V0.7.11 3D 视图延迟构建（EnsureView）；V0.7.12 草皮贴图生成优化（pitch 783→177–179ms，GGOView.Build ≈803→≈194ms）；V0.7.18 UI 刷新节流 45ms→90ms（长时 GC 次数 203→178、385→345）；V0.7.18 构建性能复测：稳态平均帧时间 16.68–16.98ms（≈59–60fps），4 项性能演示全部 complete ok；正常启动首帧 2630ms、演示模式首帧 2862–2867ms；`GGO_Performance_V077_Acceptance.md`、`GGO_Performance_V079_SteadyState.md`、`GGO_Startup_V0710_Breakdown.md`、`GGO_Startup_V0711_LazyView.md`、`GGO_Startup_V0712_PitchTexture.md`、`GGO_Performance_V0717_Acceptance.md`、`GGO_Performance_V0718_UiThrottle.md` |
| 7 整合发布 | 🟡 候选版完成，最终验收/签字未完成 | V0.7.18 构建全量运行时回归通过（见 §3）；性能/平衡复测完成；**真人桌面点击全流程验收与正式发布签字未完成**；push 待重试 |

## 3. 自动化验证汇总（当前候选版 V0.7.18）
### 3.1 核心测试（Editor batchmode，V0.7.18 代码）
- **379 / 379 PASS**（`artifacts/unity-tests-v0718b.log`：`GGO_CORE_TESTS_DONE passed=379 failed=0`）。
- 演进：V0.7.4 326 → V0.7.5 345 → V0.7.8 349 → V0.7.9 352 → V0.7.13 364 → V0.7.15 365 → V0.7.16 379（V0.7.17/V0.7.18 未改核心逻辑，沿用 379）。

### 3.2 V0.7.18 构建运行时演示（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.18** | `artifacts/unity-uiflow-write-v0718.log`、`unity-uiflow-read-v0718.log` |
| `-championsdemo -capture` | **26/26 ok**（冠军联赛杯 UI 全流程 + 冠军之路完整 UI 流程 + Quests 8/8；用户 slot1 未写入） | `artifacts/unity-v0718-championsdemo.log`、`unity-player-championsdemo-v0718.log`、`artifacts/unity-champions-shots/`（10 张） |
| `-autodemo -half=30` | **15/15 ok**（4:0；shots 23/3、passes 23/44、saves 0/9、skills 19/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4） | `artifacts/unity-player-autodemo-v0718.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0718.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，26s） | `artifacts/unity-player-control-v0718.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0718.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0718.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0718.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0718.log`、`-read-v0718.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0718.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 门将脱手→0.18s 后第二波 comboWave，saveTick=162→waveTick=184；seed 20260817 抱住→取消 pending=0） | `artifacts/unity-v0718-combodropdemo.log`、`unity-player-combodropdemo-v0718.log` |
| `-combodemo -capture` | **8/8**（真实 UI 释放剑道连击波：高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0718-combodemo.log`、`unity-player-combodemo-v0718.log` |
| `-learnedsdemo -capture` | **10/10**（真实 UI 释放复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗、按钮状态切换） | `artifacts/unity-v0718-learnedsdemo.log`、`unity-player-learnedsdemo-v0718.log` |
| 正常启动（无演示参数） | 9s 后进程存活、主菜单正常、无异常；awakeDurationMs 114、firstUpdateRealtimeMs 2638、firstFrameDeltaMs **2630** | `artifacts/unity-player-normalstart-v0718.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

### 3.3 性能复测（V0.7.18 构建 vs V0.7.17 基线）
| 演示 | avgMs（原始） | steadyAvgMs | steadyMaxMs | hitches | gcDelta（V0.7.18 / V0.7.17） | peakMemMB | 结果 |
|---|---|---|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | 16.76 / 16.69 / 16.72 | 16.92 / 16.81 / 16.79 | 95.11 | 1/1/1 | 37/68/97（合计 202）/ 40/65/90（195） | 12.2 / 16.6 / 16.8 | complete ok |
| `-camerademo` 12 次切镜头 | 23.70 | 16.98 | 85.14 | 1 | 18 / 19 | 11.6 | complete ok |
| `-longperfdemo` 2×45s | 16.75 | 16.70 | 86.14 | 1 | **178 / 203（−12.3%）** | 11.6 | complete ok |
| `-longperfdemo90` 2×90s | 16.74 | 16.68 | 85.05 | 1 | **345 / 385（−10.4%）** | 11.7 | complete ok |
- 解读：稳态平均帧时间 16.68–16.98ms（≈59–60fps）；长时对局 GC 次数下降约 10–12%（V0.7.18 UI 刷新节流 45ms→90ms）；短场 perfdemo gcDelta 略升属噪声；`-camerademo` 原始 avgMs 23.70 仍受单个启动长帧在 424 帧窗口内摊薄影响，稳态 16.98ms 才是对局真实帧时间；4 项演示各 1 次 hitch（>100ms）均为启动/首帧；对局中稳态最大帧 85–95ms 偶发尖峰；启动/首帧长帧（正常启动 2630ms、演示模式 2862–2867ms）未进一步优化。详见 `GGO_Performance_V0718_UiThrottle.md`、`GGO_Performance_V0717_Acceptance.md`。

### 3.4 平衡复测（只测量未调参）
- **V0.7.7 15s 全战阵 × 两 seed（840 场）**：tango 232、shura 198、demon 177、samba 174、lions 174、shen_dun 172、chizu 154、hornet 153、doha 146、wheel 128、flying_bird 120、wolf 119、yiqing 106、baiyasi 84、phantom 59。wheel 下滑与 AI 释放 `wheel_copy_technique` 强相关（绝招 0→192）。
- **V0.7.8 三臂 A/B（各 840 场）**：purposeful/on/off 合计 2207/2196/2218；wheel 157/128/161（purposeful 相对 on +29、接近 off −4）；shura 178/198/191（−20）；落地 purposeful 规则为 V0.7.8 默认 AI 行为，未改技能数值。详见 `GGO_Balance_V078_AiCopyAB.md`。
- **V0.7.8 30s 全战阵 × 两 seed（840 场）**：tango 266（PPG 2.375）居首、phantom 38（0.339）垫底；wheel 156（PPG 1.393，旧 30s 基线 1.571，−0.179）、shura 181（1.616，旧 1.732，−0.116）；15s 与 30s 排序差异明显（shen_dun 第7→第2、lions 第5→并列第3、baiyasi PPG 0.965→0.663），短半场两 seed 噪声大，不宜据此精细调参。详见 `GGO_Balance_V078_30s_TwoSeed.md`。
- **V0.7.9 阴性 A/B（已回退）**：已学会后把复制/复刻当盘带技释放的概率缩放 0.35（两 seed 840 场）与 1.0（单 seed 420 场）结果与 purposeful 基线 SHA256 完全相同（分支从未触发：学会后 `learnedSkillId` 很快被 `LearnedReuse` 消耗）；临时改动已回退，未改技能数值。详见 `GGO_Balance_V079_CopyDribbleScale.md`。

## 4. 已知残余项与阻塞（如实）
1. **最终人工验收未完成**：真人在桌面 UI 上逐步鼠标点击全流程（新游戏→选队→配置→比赛→指令/接管/释放→绝招→终场→成长→解锁→赛事→剧情→存档→退出→重启恢复）与正式发布签字。桌面 Computer Use 此前超时/未获准，本会话不自行重试；需用户授权或手工完成。
2. **阶段3 资料 BLOCKERS**：6 队无独立战阵（柏亚斯、森巴、飞鸟、多哈哥、一清、恶魔之名——缺可核实战阵名）；各新队领队/控制者/替补资料待核实；未编造原作资料，保持缺省并记录。
3. **技能参数为游戏设计建议非官方**（`parametersAreOfficial=false`）：所有新增数值/弧线/连携/学习参数待原作动画逐帧核对；无专属动画/配音/解说；三招连携以多波真实攻门近似，无逐人跑位编排；复制/复刻仅限本场真实出现过的射门/盘带招式、无跨场持久化、模仿威力固定 80%。
4. **原创内容声明**：冠军联赛杯（V0.7.13）、冠军联赛杯任务（V0.7.15）、第三条原创支线「冠军之路」及其任务（V0.7.16）均为**原创单机内容（非官方原作赛事/剧情/任务）**，名称/参赛队/奖励数值为游戏设计建议；未编造原作资料。
5. **平衡观察项（未调参）**：30s 两 seed 下 tango 266 分居首、phantom 38 分垫底；wheel/shura 相对旧 30s 基线小幅下降；15s 短半场排序噪声大；防守端失球偏高（phantom 253、chizu 259、shen_dun 156）；未做 45s/90s 平衡矩阵与逐技能 A/B（除复制技规则外）。
6. **性能观察项**：启动/首帧长帧（正常启动 2630ms、演示模式 2862–2867ms；hitches=1）未进一步优化；对局中稳态最大帧 85–95ms 偶发尖峰；长时对局 gcDelta 178/345（V0.7.18 已较 V0.7.17 下降 10–12%，仍为累计 GC 次数）；`GC.GetAllocatedBytesForCurrentThread` 在 Unity Editor 返回 0，分配热点未定位；`GGOView.Build` 剩余 ≈194ms 未继续优化。
7. **推送待重试**：本地领先 origin 34 个提交；代理 `127.0.0.1:22307` 不可达；代理恢复后 `git push origin feature/ggo-full-singleplayer`。
8. **其他**：跨版本存档迁移仅 version=1；赛事 3 项（新星杯 4 队、群星挑战杯 8 队、冠军联赛杯 8 队）；剧情为 3 条原创支线（各 4 节点）；无官方剧情资料；演示中部分比赛比分为 `DebugSetScore` 设定（非 AI 实战结果，已在各报告标注）。

## 5. 人工验收清单（待用户/桌面执行）
- [ ] 正常启动 `GGOArena.exe`，主菜单副标题显示 `V0.7.18`，无异常日志。
- [ ] 新游戏→选择球队（15 队可选）→部署（首发 5 人含门将、阵型、领队、模式/时长）→开始比赛。
- [ ] 比赛中：全队指令（W/S/A/D/Shift/C/F/G/V/B/H/J 与底栏按钮）、接管（E）、个人指令、换人、暂停/恢复、镜头切换、音频开关；注意 UI 周期刷新约 11Hz（动作触发即时）。
- [ ] 绝招：选中球员→换绝招→释放（R）；复制术学习后底栏“复刻 (K)”按钮就绪/点击/消耗状态；连击后续波（可选观察）。
- [ ] 终场报告→导出 JSON→返回部署/再来一场；成长/熟练度/球队档案/任务/金币回写。
- [ ] 赛事：新星杯 4 队、群星挑战杯 8 队、冠军联赛杯 8 队（完成群星挑战杯并领取奖励后开放）；剧情：新星杯之路/挑战之路/冠军之路（各 4 节点，依次解锁）；任务列表 8 项；设置（音量/静音/镜头/姓名牌）。
- [ ] 退出→重启→继续游戏：存档恢复（slot1 或新建存档）；存档位置 `%USERPROFILE%\AppData\LocalLow\GGO Prototype\GGO 超智能足球\`。
- [ ] 正式发布签字：发布说明终稿、版本号/构建哈希、已知问题确认。

## 6. 证据索引
- 核心：`artifacts/unity-tests-v0718b.log`（379/379）
- 构建：`artifacts/unity-buildwin-v0718b.log`（Succeeded，71,197,596 bytes）
- 运行时演示（V0.7.18）：`artifacts/unity-player-*-v0718.log`、`unity-v0718-championsdemo.log`、`unity-v0718-combodemo.log`、`unity-v0718-learnedsdemo.log`、`unity-v0718-combodropdemo.log`、`unity-uiflow-write-v0718.log`、`unity-uiflow-read-v0718.log`、`unity-runtime-smoke.log`、`unity-feature-smoke.log`、`unity-control-smoke.log`、`unity-name-smoke.log`、`unity-team-smoke.log`、`unity-e2e-smoke.log`、`unity-e2e-restart.log`、`unity-curvedrop-smoke.log`、`unity-player-normalstart-v0718.log`、`artifacts/unity-champions-shots/`（10 张）
- 性能：`artifacts/unity-perf-smoke-v0718.log`、`unity-camera-smoke-v0718.log`、`unity-longperf-smoke-v0718.log`、`unity-longperf90-smoke-v0718.log`；V0.7.17 基线 `unity-*-smoke-v0717.log`
- 平衡：`artifacts/unity-v05-balance-15s-form-seed20260730.json`、`...20260731.json`、`...-v077-copyai-on.json`、`...-nocopyai.json`、`...-v078-purposeful.json`、`...seed20260730-copyscale1.json`、`unity-v05-balance-15s-form-v078-ab-copyai.json`、`unity-v05-balance-30s-form-seed20260730.json`、`...20260731.json`、`unity-v05-balance-30s-form-v078-two-seeds-standings.json`、`unity-v05-balance-30s-form-v078-ppg-table.json`、`pre-v077-*`、`pre-v078-*`
- 文档：`docs/GGO_Final_Feature_Acceptance.md`、`GGO_Final_Balance_Report.md`、`GGO_Final_Release_Checklist.md`、`GGO_Final_KnownIssues.md`、`GGO_Release_Notes.md`、`GGO_Final_Regression_TestReport.md`、`GGO_Performance_V0717_Acceptance.md`、`GGO_Performance_V0718_UiThrottle.md`、`GGO_Performance_V079_SteadyState.md`、`GGO_Startup_V0710_Breakdown.md`、`GGO_Startup_V0711_LazyView.md`、`GGO_Startup_V0712_PitchTexture.md`、`GGO_SkillEffects_V074/V075/V076_Runtime/V077_DropFollowUp.md`、`GGO_Balance_V077_TwoSeed/V078_AiCopyAB/V078_30s_TwoSeed/V079_CopyDribbleScale.md`、`GGO_ChampionsCup_V0713.md`、`GGO_ChampionsCup_V0714_Runtime.md`、`GGO_ChampionsQuest_V0715.md`、`GGO_ChampionsRoad_V0716.md`、`GGO_ChampionsRoad_V0717_Runtime.md`、`Documentation/AutonomousDevelopment/{PROGRESS,CHANGELOG,REGRESSION_LOG,NEXT_ACTION}.md`

## 7. 最终结论
- **可独立游玩的 Windows 单机候选版已交付**：V0.7.18 构建 0 errors；核心 379/379；V0.7.18 构建全部运行时演示与 UI 流程回归通过；性能复测（稳态 16.68–16.98ms、长时 GC 次数下降 10–12%）与平衡复测完成并有原始数据；用户存档 slot1 未被演示写入。
- **最终正式发布验收未完成**：仍缺真人桌面点击全流程验收与正式发布签字；阶段3 资料 BLOCKERS 未解除；push 待重试。目标保持 **active**，不宣称最终正式发布版。
