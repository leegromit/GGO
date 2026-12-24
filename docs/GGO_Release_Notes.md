# GGO Release Notes（阶段7，当前为候选版本，非最终正式发布）

## V0.7.11 候选版（2026-12-25，当前最新；非最终正式发布）
- 版本：bundleVersion=**0.7.11**；主菜单副标题 `单机版 · 选择入口 · V0.7.11`；Windows 构建 **71,178,140 bytes，0 errors**（`artifacts/unity-buildwin-v0711b.log`）。
- 阶段6 启动优化：3D 视图延迟构建（`EnsureView`）——主菜单不预构建 GGOView，进入部署（`BuildSetup`）或比赛（`StartMatch`）时按需构建一次；`Awake` 仅演示/自动化模式预构建部署 UI，正常启动与 `-uiflowdemo` 先显示主菜单。实测正常启动首帧 **3481ms→2817ms（−664ms，约 −19%）**、Awake 967ms→290ms；`-uiflowdemo` 延迟路径首帧 **2628ms（−853ms，约 −24%）**、Awake 112ms，写 35/35 读 13/13 通过（副标题 V0.7.11）。`GGOView.Build`≈0.82s 只是延迟到首次进入部署/比赛（一次性卡顿，未消除）；主菜单阶段不再渲染 3D 球场背景（仅 UI 暗色遮罩），进入部署后正常显示；演示模式仍预构建（首帧≈3.47s）。详见 `GGO_Startup_V0711_LazyView.md`。
- V0.7.11 构建全量运行时回归：`-autodemo -half=30` 15/15（7:0）、`-featuredemo` 14/14+complete、`-controldemo` 9/9（无 retry）、`-namedemo` 8/8、`-teamdemo` 8/8、`-e2edemo` 6/6、`-e2erestart` 2/2、`-curvedropdemo` 9/9、`-combodropdemo` 9/9、`-combodemo` 8/8、`-learnedsdemo` 10/10、`-uiflowdemo` 写 35/35 读 13/13（副标题 V0.7.11）；性能：`-perfdemo` 3 场 avgMs 16.72/16.70/16.72、steadyAvgMs 16.89/16.80/16.77、steadyMaxMs 86.05、hitches 1/1/1、gcDelta 39/71/103、peakMem 12.0/16.4/16.4MB；`-camerademo` avgMs 25.16、maxMs 3467.34、samples 422、steadyAvgMs 16.99、steadyMaxMs 86.46、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok。核心沿用 **352/352**（未改核心逻辑）。slot1 未被写入。
- 其余已知残余项同 V0.7.8–V0.7.10（人工桌面验收/签字未完成、阶段3 资料 BLOCKERS、非官方参数、平衡观察项、首次进入部署的一次性视图构建≈0.82s 未消除、push 待重试）。**本版本不是最终正式发布版**。
## V0.7.10 候选版（2026-12-25，当前最新；非最终正式发布）
- 版本：bundleVersion=**0.7.10**；主菜单副标题 `单机版 · 选择入口 · V0.7.10`；Windows 构建 **71,177,628 bytes，0 errors**（`artifacts/unity-buildwin-v0710b.log`）。
- 阶段6 启动/首帧耗时定位（仅日志，不改行为/数值）：`GGO_STARTUP awakeStartRealtimeMs/awakeEndRealtimeMs/awakeDurationMs/firstUpdateRealtimeMs/firstFrameDeltaMs` + 9 个 `GGO_STARTUP_PHASE`（uiKit、dbLoadIndexSnapshot、loadGrowth、buildCanvas、buildView、loadSlot1Audio、ensureMusic、buildSetup、showMainMenu）。实测首帧≈3.48s = 引擎初始化≈2.01s（58%）+ Awake≈0.97s（28%，其中 **buildView≈0.82s** 占 Awake 85%）+ 场景启动/首帧准备≈0.51s（15%）；即使 Awake 全优化首帧也只能降到≈2.5s；`buildView` 延迟/分帧构建为下一轮优先项（本轮未实施）。正常启动 9s 后进程存活、主菜单正常、无异常日志。详见 `GGO_Startup_V0710_Breakdown.md`。
- V0.7.10 构建全量运行时回归：`-autodemo -half=30` 15/15（3:1）、`-featuredemo` 14/14+complete、`-controldemo` 9/9（无 retry）、`-namedemo` 8/8、`-teamdemo` 8/8、`-e2edemo` 6/6、`-e2erestart` 2/2、`-curvedropdemo` 9/9、`-combodropdemo` 9/9、`-combodemo` 8/8、`-learnedsdemo` 10/10、`-uiflowdemo` 写 35/35 读 13/13（副标题 V0.7.10）；性能：`-perfdemo` 3 场 avgMs 16.76/16.71/16.68、steadyAvgMs 16.91/16.83/16.79、steadyMaxMs 84.76、hitches 1/1/1、gcDelta 34/64/96、peakMem 11.5/16.4/16.5MB；`-camerademo` avgMs 25.16、maxMs 3473.01、samples 423、steadyAvgMs 16.99、steadyMaxMs 86.27、hitches 1、gcDelta 17、peakMem 11.5MB；均 complete ok。核心沿用 **352/352**（未改核心逻辑）。slot1 未被写入。
- 其余已知残余项同 V0.7.8/V0.7.9（人工桌面验收/签字未完成、阶段3 资料 BLOCKERS、非官方参数、平衡观察项、启动/首帧长帧未优化、push 待重试）。**本版本不是最终正式发布版**。
## V0.7.9 候选版（2026-12-25，当前最新；非最终正式发布）
- 版本：bundleVersion=**0.7.9**；主菜单副标题 `单机版 · 选择入口 · V0.7.9`；Windows 构建 **71,176,092 bytes，0 errors**（`artifacts/unity-buildwin-v079.log`）。
- 阶段6 性能采样增强：`GGOPerformanceMonitor` 新增稳态帧时间指标 `steadyAverageMs/steadyMaxMs/steadySamples/hitchCount`（自上次 Reset 起仅统计 `frameMs<=100ms` 的帧，>100ms 计为 hitch；原始 avgMs/maxMs/samples 保留）；`GGOApp` 5 处性能日志追加稳态字段；核心新增 3 项断言 → **352/352 PASS**（`artifacts/unity-tests-v079b.log`）。
- V0.7.9 构建性能复测：`-perfdemo` 3 场 avgMs 16.73/16.72/16.70、steadyAvgMs 16.82/16.78/16.77、steadyMaxMs 80.19、hitches 2/2/2；`-camerademo`（每 0.5s 切镜头×12）avgMs 25.36、maxMs 3545.59、samples 423、**steadyAvgMs 17.02**、steadyMaxMs 94.81、hitches 1；`-longperfdemo` 2×45s avgMs 16.78、steadyAvgMs 16.70、steadyMaxMs 90.41、hitches 1、gcDelta 198；`-longperfdemo90` 2×90s avgMs 16.79、steadyAvgMs 16.69、steadyMaxMs 88.21、hitches 1、gcDelta 372；全部 complete ok。**更正**：此前 V0.7.7 的 camerademo avgMs 25.25（≈40fps）主要是启动/首帧长帧（≈3.5s）被较短采样窗口（423 帧）摊薄所致；镜头切换稳态平均帧时间 17.02ms（≈59fps），并非持续重负载。启动/首帧约 3.5s 长帧仍存在（未优化，列为残余观察项）；对局中稳态最大帧 80–95ms 偶发尖峰；长时对局 gcDelta 198/372 未优化。详见 `GGO_Performance_V079_SteadyState.md`。
- V0.7.9 构建运行时回归：`-combodropdemo` 9/9、`-combodemo` 8/8、`-learnedsdemo` 10/10、`-autodemo -half=30` 15/15（4:0）、`-uiflowdemo` 写 35/35 读 13/13（副标题 V0.7.9）；slot1 未被写入。
- 说明：此前 V0.7.9 曾用于“已学会后把复制/复刻当盘带技释放的概率缩放”阴性 A/B，该实验代码已回退（`GGO_Balance_V079_CopyDribbleScale.md`）；当前 V0.7.9 构建只含本轮性能采样增强。其余已知残余项同 V0.7.8（人工桌面验收/签字未完成、阶段3 资料 BLOCKERS、非官方参数、平衡观察项、push 待重试）。**本版本不是最终正式发布版**。
## V0.7.8 候选版（2026-12-25，当前最新；非最终正式发布）
- 版本：PlayerSettings bundleVersion=**0.7.8**；主菜单副标题 `单机版 · 选择入口 · V0.7.8`；Windows 构建 `GGOArena.exe` **71,175,068 bytes，0 errors**（`artifacts/unity-buildwin-v078.log`）。
- 技能库：96 项全部 `Implemented`（`EffectPendingVerification=0`、`DocumentedPending=0`）。V0.7.3 曲坠弹地射球；V0.7.4 极地急转（120° 真实转向）、全弯月扫堂/弯月扫堂腿（触及半径/自动抢断/拦截接球概率/击退）、狙击轨迹（队友 3s 射门精度辅助）、熔岩封阻/铁甲流星锤核验；V0.7.5 剑道连击波（二刀流高弧线 + 门将脱手/封阻改变方向后的第二波）、火狮爪阵（三人高空弧线 + 补射波）、三人蜂群迭影射球（高速低弧 + 最多两波后续）、复制术/复刻术（观察对手最近真实进攻招式，约 4.5m 半径、12s 有效、一次复刻、威力 80%、复刻冷却 5s；玩家底栏“复刻 (K)”按钮与 AI 可用）；V0.7.8 AI 复制/复刻规则：仅在尚未学会且确有可观察对手进攻招式时才主动释放（避免无目标空放），已学会后仍可自动复刻；`aiSkipsCopySkills` 默认 false 仅作 A/B 开关。
- 运行时演示（V0.7.8 构建）：`-autodemo -half=30` 15/15（3:0）、`-featuredemo` 14/14+complete、`-controldemo` 9/9、`-namedemo` 8/8、`-teamdemo` 8/8、`-e2edemo` 6/6、`-e2erestart` 2/2、`-curvedropdemo` 9/9、`-uiflowdemo` 写 35/35 读 13/13（副标题 V0.7.8）、`-combodemo` 8/8、`-learnedsdemo` 10/10、`-combodropdemo` 9/9（seed 20260866 门将脱手→0.18s 后第二波 comboWave；seed 20260817 抱住→取消）。核心 **349/349**（`artifacts/unity-tests-v078c.log`）。
- 性能复测（V0.7.7 构建，V0.7.8 未改渲染/物理/音频）：`-perfdemo` 3 场 avgMs 16.73/16.72/16.71、`-camerademo` avgMs 25.25、`-longperfdemo` 2×45s avgMs 16.75、`-longperfdemo90` 2×90s avgMs 16.76，全部 complete ok；maxMs≈3.5s 为启动/首帧峰值；镜头频繁切换 25.25ms（≈40fps）为已知较重负载未优化。详见 `GGO_Performance_V077_Acceptance.md`。
- 平衡复测（只测量未调参）：V0.7.7 15s 两 seed 840 场（tango 232 居首、phantom 59 垫底；wheel 164→128，绝招 0→192）；V0.7.8 三臂 A/B 各 840 场（purposeful/on/off 合计 2207/2196/2218；wheel 157/128/161、shura 178/198/191）；V0.7.8 30s 两 seed 840 场（tango 266/PPG 2.375 居首、phantom 38/0.339 垫底；wheel 156/1.393、shura 181/1.616）；V0.7.9 阴性 A/B（已学会后当盘带技释放的概率缩放 0.35/1.0 与 purposeful 基线 SHA256 完全相同，分支从未触发，已回退）。详见 `GGO_Balance_V077_TwoSeed.md`、`GGO_Balance_V078_AiCopyAB.md`、`GGO_Balance_V078_30s_TwoSeed.md`、`GGO_Balance_V079_CopyDribbleScale.md`。
- 已知残余项：真人桌面点击全流程验收与正式发布签字未完成；6 队无独立战阵、各队领队/控制者/替补资料待核实（缺原始资料，记录 BLOCKERS）；技能参数为游戏设计建议非官方、无专属动画/配音；平衡/性能观察项未调优；本地提交领先 origin（代理 127.0.0.1:22307 不可达，push 待重试）。详见 `GGO_Final_Acceptance_Report_V078.md`、`GGO_Final_KnownIssues.md`。
- **本版本不是最终正式发布版**；最终发布验收见 `GGO_Final_Release_Checklist.md`。
## V0.7.0 候选版（2026-12-24）
- 版本：PlayerSettings bundleVersion=0.7.0；主菜单副标题 `单机版 · 选择入口 · V0.7.0`。
- Windows 构建：GGOArena.exe 全目录 126 文件 / 71,106,656 bytes（约 67.8MB），0 errors。
- 15 支设定文档球队全部可玩（79 战卡/96 技能/6 领队/30 阵型/25 战阵）；8 队 16 套独立战阵 + 数据驱动 AI 站位。
- 阶段5：统一存档/玩家档案/新星杯 4 队 + 群星挑战杯 8 队/主菜单/下一场入口/结果自动回写/奖励/两条原创支线（新星杯之路 + 挑战之路）/6 项任务/剧情与设置 UI/任务列表/端到端 6/6/真实退出重启 2/2。
- 阶段4：球队档案/收集/解锁/自动回写；成长/技能熟练度/战卡历史统一存档持久化（279→302 测试演进）；技能熟练度进入真实比赛数值（冷却、射速、命中、弧线、盘带、抢断、传球、扑救、封阻）；熟练度明细 UI。
- 阶段6：统一音频混音/程序化 BGM/场景切换/音效声部池/性能采样/多场连续/Flare 光源池/镜头切换/2×45s/2×90s 长时。
- 核心测试 302/302；技能熟练度专项 12/12；新队战阵专项 24/24；多球队 8/8；端到端 6/6（均为构建版验证）。
- 文档：玩家操作说明 GGO_Player_Manual.md、配置说明 GGO_Configuration_Guide.md、存档位置 GGO_Save_Location.md、已知问题 GGO_Final_KnownIssues.md、平衡报告 GGO_Final_Balance_Report.md。
- 平衡数据：25 战阵 2×15s + 2×30s 各两 seed 共 840 场单循环；阵型矩阵 2×15s 两 seed 840 场 + 2×30s 420 场；射正率/抢断专项复测。
- 已知问题（详见 GGO_Final_KnownIssues.md）：部分球队领队/控制者/替补/独立战阵/技能效果待核实；6 队无独立战阵；飞轮/神盾部分技能未实现；柏亚斯/魔法幻影偏弱；神盾射正率偏高观察项；低防守属性队抢断成功偏低；尚未完成最终人工点击全流程验收与正式发布。
- **本版本不是最终正式发布版**；最终发布验收见 GGO_Final_Release_Checklist.md。
