# GGO Final Release Checklist（阶段7，当前 V0.7.8 候选版；最终验收/签字未完成）

> 状态：**候选版可独立游玩，自动化验证通过；最终正式发布验收未完成**。详见 `docs/GGO_Final_Acceptance_Report_V078.md`。

## 已完成（有证据）
- [x] 阶段0 审计/规划报告（`GGO_Current_Architecture_Audit.md`、`GGO_Phase0_Implementation_Plan.md`、`GGO_Technical_Debt_Report.md`）
- [x] 阶段1 规则/换人/统计基础（`GGO_MatchRules_Specification.md`、`GGO_MatchStateMachine_Design.md`、`GGO_MatchStatistics_Specification.md`、`GGO_Phase1_TestReport.md`）
- [x] 阶段2 数据校验/导出工具（`GGO_DataValidation_Report.md` errors=[]、`GGO_Phase2_Migration_Report.md`、`GGO_Test_Baseline_Report.md`）
- [x] 15 支设定文档球队可玩（79 战卡/96 技能/6 领队/30 阵型/25 战阵；8 队 16 套独立战阵 + 赤足 9 套 = 25）
- [x] 阶段4 技能库 96 项全部 Implemented（`EffectPendingVerification=0`、`DocumentedPending=0`）：V0.7.3 曲坠弹地射球；V0.7.4 极地急转/全弯月扫堂/弯月扫堂腿/狙击轨迹/熔岩封阻/铁甲流星锤；V0.7.5 剑道连击波/火狮爪阵/三人蜂群迭影射球/复制术/复刻术；V0.7.8 purposeful AI 复制规则
- [x] 阶段4 成长/技能熟练度/收集/球队档案/25 战阵持久化（统一存档 v1 SHA256/.bak/迁移；`GGO_GrowthAndCollection_Specification.md`、`GGO_Final_SaveCompatibility_Report.md`）
- [x] 阶段5 统一存档/玩家档案/新星杯 4 队/群星挑战杯 8 队/两条原创支线（`rookie_road`/`star_road`）/6 任务/主菜单/设置/任务列表/UI 全流程：`-uiflowdemo` 写 35/35 读 13/13、`-e2edemo` 6/6、`-e2erestart` 2/2（V0.7.8 构建）
- [x] V0.7.15 阶段5 内容扩展：冠军联赛杯任务 `champions_champion`“冠军联赛杯冠军”（完成冠军联赛杯赛事，奖励 500 金币，游戏设计建议；原创单机赛事配套任务非官方）；`RefreshQuests` 按 `completedEventIds contains champions_cup` 结算一次；任务总数 6→7；`ShowQuestMenu` 面板高度 700→780 以容纳 7 项任务（避免与返回按钮重叠）；核心新增 1 项断言 → 365/365 PASS（V06ChallengeCupTests 任务总数断言更新为 7）；`-championsdemo` 扩展第 8b 步真实点击 Quests → 任务列表显示 7 项并结算冠军联赛杯冠军任务（coins 3400→3900、completedQuests=5/7、hasChampionsQuest=True），总 15/15 ok；截图 6 张（06-quests.png 目视 7 项无重叠）；V0.7.15 构建 71,189,404 bytes，全量运行时回归通过（autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.15）
- [x] V0.7.14 阶段5 运行时演示：冠军联赛杯 UI 全流程 `-championsdemo` 14/14 ok（临时存档根目录隔离；真实点击 Events/PickChampions 锁定→解锁→选中/Start/PlayNext/Claim/Back；第一场真实比赛 tango vs demon 用 DebugSetScore(2,0) 设定比分后推进到终场，真实终场回写 fixture[0] 2:0 played=True 并显示报告；其余 6 场核心 API RecordResult 完成；Claim 真实点击 +1200 金币 2200→3400、解锁 demon/demon_heidi/demon_dragon_shot、completed 含 champions_cup；用户真实 slot1 未被写入；截图 5 张，赛事菜单三按钮无重叠）；V0.7.14 构建 71,187,868 bytes，核心沿用 364/364，全量运行时回归通过（autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.14）
- [x] V0.7.13 阶段5 内容扩展：第三项原创单机赛事“冠军联赛杯”（`champions_cup`，8 队 knockout8：tango/demon/shen_dun/hornet/wheel/wolf/yiqing/flying_bird；完成群星挑战杯并领取奖励后开放；奖励 1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁；原创单机赛事非官方）；赛事菜单新增 `PickChampions` 并调整 State/PlayNext/Start/Claim 位置；核心新增 12 项 `V086ChampionsCupTests` → 364/364 PASS；V0.7.13 构建 71,180,188 bytes，运行时回归通过（autodemo 15/15（5:1）、featuredemo 14/14+complete、controldemo 复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.13）；冠军联赛杯运行时 UI 全流程演示待下一轮
- [x] V0.7.12 阶段6 启动优化（二）：草皮贴图生成——`GGOView.Build` 子阶段计时定位 pitch 783ms；禁区/球门区线段按像素区域早退 + 贴图 1024×640→768×480；实测 pitch 174–178ms、GGOView.Build ≈803→≈194ms（−约 609ms，−76%）；teamdemo 截图目视草皮/线条正常；启动：正常启动首帧 2629ms、uiflowdemo 延迟路径 2623ms（写35/35读13/13）、perfdemo 3472→2862ms、camerademo 3467→2857ms；V0.7.12 构建 71,179,164 bytes，全量运行时回归通过（autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13；perfdemo steadyAvg 16.88/16.79/16.76、camerademo steadyAvg 16.99）
- [x] V0.7.11 阶段6 启动优化：3D 视图延迟构建（`EnsureView`）——正常启动首帧 3481→2817ms（−664ms，约 −19%）、Awake 967→290ms；`-uiflowdemo` 延迟路径首帧 2628ms（−853ms，约 −24%）、Awake 112ms，写 35/35 读 13/13 通过（副标题 V0.7.11）；`GGOView.Build`≈0.82s 仅延迟到首次进入部署/比赛（未消除）；主菜单不再渲染 3D 球场背景；V0.7.11 构建 71,178,140 bytes，全量运行时回归通过（autodemo 15/15（7:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13；perfdemo steadyAvg 16.89/16.80/16.77、camerademo steadyAvg 16.99）
- [x] V0.7.10 阶段6 启动/首帧耗时定位：`GGO_STARTUP` + 9 个 `GGO_STARTUP_PHASE` 日志；首帧≈3.48s = 引擎初始化≈2.01s + Awake≈0.97s（其中 buildView≈0.82s）+ 场景启动≈0.51s；正常启动 9s 后进程存活、主菜单正常、无异常；V0.7.10 构建 71,177,628 bytes，全量运行时回归通过（autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.10；perfdemo steadyAvg 16.91/16.83/16.79、camerademo steadyAvg 16.99）；buildView 优化未实施（列为下一轮）
- [x] V0.7.9 阶段6 稳态帧时间指标：`GGOPerformanceMonitor` 新增 steadyAvgMs/steadyMaxMs/steadySamples/hitchCount（仅统计 ≤100ms 的帧）；V0.7.9 构建复测 perfdemo steadyAvg 16.82/16.78/16.77、camerademo steadyAvg **17.02ms**（原始 avgMs 25.36 系启动长帧摊薄所致）、longperfdemo 2×45s steadyAvg 16.70、longperfdemo90 2×90s steadyAvg 16.69，全部 complete ok；核心 352/352；启动/首帧约 3.5s 长帧仍为残余观察项
- [x] 阶段6 音频混音/程序化 BGM/场景切换/音效声部池/性能采样/Flare 池/镜头切换专项：V0.7.7 构建复测 `-perfdemo` 3 场 avgMs 16.73/16.72/16.71、`-camerademo` avgMs 25.25、`-longperfdemo` 2×45s avgMs 16.75、`-longperfdemo90` 2×90s avgMs 16.76，全部 complete ok（`GGO_Performance_V077_Acceptance.md`）
- [x] 阶段4/7 平衡基准与复测（只测量未调参）：V0.7.7 15s 两 seed 840 场；V0.7.8 三臂 A/B 各 840 场（purposeful/on/off 合计 2207/2196/2218；wheel 157/128/161、shura 178/198/191）；V0.7.8 30s 两 seed 840 场（tango 266/PPG 2.375 居首、phantom 38/0.339 垫底；wheel 156/1.393、shura 181/1.616）；V0.7.9 阴性 A/B 已回退（`GGO_Balance_V077_TwoSeed.md`、`GGO_Balance_V078_AiCopyAB.md`、`GGO_Balance_V078_30s_TwoSeed.md`、`GGO_Balance_V079_CopyDribbleScale.md`）
- [x] 阶段4 运行时演示：`-combodemo` 8/8（真实 UI 释放剑道连击波：高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消）；`-learnedsdemo` 10/10（真实 UI 释放复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗、按钮状态切换）；`-combodropdemo` 9/9（seed 20260866 门将脱手→0.18s 后第二波 comboWave，saveTick=162→waveTick=184；seed 20260817 抱住→取消 pending=0）
- [x] 阶段7 Windows x64 候选构建 **V0.7.8**（0 errors，71,175,068 bytes）+ 操作说明/配置说明/存档位置/发布说明/已知问题/检查清单/最终验收汇总报告
- [x] 核心测试 **349/349 PASS**（`artifacts/unity-tests-v078c.log`）；V0.7.8 构建全部运行时演示与 UI 流程回归通过（`-autodemo` 15/15、`-featuredemo` 14/14+complete、`-controldemo` 9/9、`-namedemo` 8/8、`-teamdemo` 8/8、`-e2edemo` 6/6、`-e2erestart` 2/2、`-curvedropdemo` 9/9、`-uiflowdemo` 写 35/35 读 13/13）
- [x] 用户存档保护：全部演示后 slot1 仍为玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条

## 未完成 / 阻塞（保持未勾选）
- [ ] 阶段3 资料 BLOCKERS：6 队无独立战阵（柏亚斯、森巴、飞鸟、多哈哥、一清、恶魔之名——缺可核实战阵名）；各新队领队/控制者/替补资料待核实（缺原始资料，未编造，保持缺省并记录）
- [ ] 阶段4 技能参数为游戏设计建议非官方（`parametersAreOfficial=false`），待原作动画逐帧核对；无专属动画/配音/解说；三招连携以多波真实攻门近似，无逐人跑位编排
- [ ] 阶段4/6 平衡与性能观察项未调优：30s 下 tango 266 居首、phantom 38 垫底；wheel/shura 相对旧 30s 基线小幅下降；防守端失球偏高；镜头频繁切换 avgMs 25.25（≈40fps）未优化；maxMs≈3.5s 为启动/首帧峰值未剔除；长时对局 gcDelta 192/382 未优化
- [ ] 阶段5 更多赛事/官方剧情资料（当前仅新星杯 4 队 + 群星挑战杯 8 队；剧情为原创支线）
- [ ] 阶段7 **最终人工点击全流程验收**（新游戏→选择球队→配置→比赛→指令/接管/释放→绝招→终场→成长→解锁→赛事→剧情→存档→退出→重启恢复；需真人在桌面逐步鼠标点击；桌面 Computer Use 此前超时/未获准，本会话不自行重试）
- [ ] 阶段7 **正式发布签字/发布说明终稿**（需用户/发布负责人）
- [ ] 推送待重试：本地领先 origin 10 个提交；代理 `127.0.0.1:22307` 不可达；代理恢复后 `git push origin feature/ggo-full-singleplayer`

## 结论
- V0.7.8 是**可独立游玩的 Windows 单机候选版**，自动化/运行时/性能/平衡验证与报告齐备；**不是最终正式发布版**，最终人工验收与签字未完成，目标保持 active。
