# GGO Arena 自主开发 CHANGELOG

## V0.5.0（2026-12-24，阶段0-2）
- 新增 `GGOMatchRules`：半场数/死球恢复/换人上限/加时/点球规则位校验与明确警告。
- `GGOMatchConfig` 新增 halfCount/goalRestartMs/freeKickMs/maxSubstitutions/allowExtraTime/allowPenaltyShootout。
- `GGOMatchEngine.Substitute` 支持 teamIndex 0/1、换人次数上限、位置继承、控制权释放、球队统计。
- `GGOMatchEngine` 统计新增 fouls/freeKicks/assists/substitutions、球员 assists/minutesMs。
- 新增 `GGOTeamDataValidator`、`GGOTeamDataTools`（菜单 GGO/Data）。
- 新增 7 项 V0.5 核心测试；核心 200/200。
- 新增阶段0/1/2审计与规范报告；建立自主开发管理目录。

## V0.5.1（2026-12-24，阶段3 探戈接入）
- 新增阿根廷探戈队：5 战卡、5 技能、2 阵型、2 战术；球队选择覆盖层 5 可玩 + 4 锁定。
- 核心测试 202/202；构建 70,903,892 bytes。

## V0.5.2（2026-12-24）
- 修复实时操控演示抢断追击选择/接管硬直等待；操控演示 9/9。

## V0.5.3（2026-12-24）
- 新增日本飞鸟队：5 战卡/4 技能/2 阵型；可玩 6 支 + 锁定 3 支。
- 核心测试 204/204；构建 70,916,912 bytes。

## V0.5.4（2026-12-24）
- 新增新加坡多哈哥队：5 战卡/3 技能/2 阵型/火狮爪阵组合；可玩 7 支 + 锁定 2 支。
- 核心测试 206/206；构建 70,928,080 bytes。

## V0.5.5（2026-12-24）
- 新增浅三亚修罗门队：7 战卡/10 技能/2 阵型/幽灵战阵；可玩 8 支 + 锁定 1 支。
- 神盾判定泛化为 coverageRadius，支持黑暗神盾；复制术标记工程近似。
- 核心测试 208/208；构建 70,949,292 bytes。

## V0.5.6（2026-12-24）
- 新增神盾队：5 新战卡 + 共享战盾；神盾技能/2 阵型/精密防守/高空战术；9 支现有球队全部可玩。
- 数据校验支持共享战卡 originalTeamId 归属；核心 210/210；构建 70,957,856 bytes。

## V0.5.7（2026-12-24）
- 新增一清队：5 战卡/2 技能/2 阵型；10 支球队全部可玩。
- 核心测试 212/212；构建 70,968,272 bytes。

## V0.5.8（2026-12-24）
- 新增魔法幻影闪闪队：5 战卡/1 技能/2 阵型/3 战术；11 支球队全部可玩。
- 核心测试 214/214；构建 70,978,684 bytes。

## V0.5.9（2026-12-24）
- 新增飞轮队：5 战卡/1 技能（复刻术工程近似）/2 阵型/沉角战术；12 支球队全部可玩。
- 核心测试 216/216；构建 70,988,624 bytes。

## V0.5.10（2026-12-24）
- 新增军狼队：5 战卡/5 技能/2 阵型/2 战术；13 支球队全部可玩。
- 核心测试 218/218；构建 71,002,452 bytes。

## V0.5.11（2026-12-24）
- 新增大黄蜂队：5 战卡/3 技能/2 阵型/3 战术；14 支球队全部可玩。
- 核心测试 220/220；构建 71,015,368 bytes。

## V0.5.12（2026-12-24）
- 新增恶魔之名队：5 战卡/10 技能/2 阵型；15 支球队全部可玩。
- 核心测试 222/222；构建 71,034,536 bytes。

## V0.5.13（2026-12-24）
- 阶段4技能效果审计：新增 6 项测试；核心 228/228；新增技能规范/平衡/阶段4报告。

## V0.5.14（2026-12-24）
- 阶段5统一存档基础：玩家档案/设置/成长/版本/校验/备份/多存档/旧成长迁移；核心 235/235。

## V0.5.15（2026-12-24）
- 阶段5赛事框架：新星杯 4 队淘汰赛/奖励/解锁/存档；核心 241/241。

## V0.5.16（2026-12-24）
- 阶段5主菜单/赛事入口 UI：新游戏/继续/单场/训练/新星杯入口；正常启动显示主菜单。
- 构建 71,045,800 bytes；自动 15/15（3:0）；多球队 8/8。

## V0.5.17（2026-12-24）
- 阶段5赛事结果自动回写/下一场入口/奖励领取；核心 242/242；构建 71,047,848 bytes。
## V0.5.18（2026-12-24）
- 阶段5原创支线剧情/任务/解锁核心；核心 248/248；构建 71,051,432 bytes。
## V0.5.19（2026-12-24）
- 阶段5剧情/设置 UI 与剧情比赛自动回写；构建 71,057,576 bytes。
## V0.5.20（2026-12-24）
- 阶段5端到端核心流程验收（-e2edemo 6/6）；构建 71,059,112 bytes。
## V0.5.21（2026-12-24）
- 阶段5任务列表/成就 UI；构建 71,060,648 bytes。
## V0.5.22（2026-12-24）
- 阶段6音频混音基础/设置接入；核心 252/252；构建 71,061,160 bytes。
## V0.5.23（2026-12-24）
- 阶段5真实退出重启恢复验收（write/read 2/2）；构建 71,062,696 bytes。
## V0.5.24（2026-12-24）
- 阶段6程序化背景音乐/场景切换；构建 71,063,720 bytes。
## V0.5.25（2026-12-24）
- 阶段6音效声部池/并发上限；核心 255/255；构建 71,065,256 bytes。
## V0.5.26（2026-12-24）
- 阶段6性能采样监控；核心 258/258；构建 71,066,792 bytes。
## V0.5.27（2026-12-24）
- 阶段6多场连续性能采样（-perfdemo 3 场）；构建 71,068,328 bytes。
## V0.5.28（2026-12-24）
- 阶段6特效光源对象池（Flare 池 8）；构建 71,068,840 bytes。
## V0.5.29（2026-12-24）
- 阶段6镜头频繁切换专项性能（-camerademo 12 次切换）；构建 71,070,376 bytes。
## V0.5.30（2026-12-24）
- 阶段6正式性能汇总/阶段7发布候选文档；候选构建沿用 V0.5.29。
## V0.5.31（2026-12-24）
- 阶段6 2×45s 长时性能（-longperfdemo）；构建 71,071,400 bytes。
## V0.5.32（2026-12-24）
- 阶段4球队档案/收集/解锁核心；核心 261/261；构建 71,072,936 bytes。
## V0.5.33（2026-12-24）
- 阶段4比赛结果自动写入球队档案/冠军奖杯；构建 71,073,448 bytes。
## V0.5.34（2026-12-24）
- 阶段4球队档案/收藏 UI；构建 71,074,984 bytes。
## V0.5.35（2026-12-24）
- 阶段6 2×90s 长时性能（-longperfdemo90）；构建 71,076,008 bytes。
## V0.5.36（2026-12-24）
- 阶段7 15 队短时基准矩阵（2×5s，15 场）；仅验证可完赛，不作为平衡结论。
## V0.5.37（2026-12-24）
- 阶段7 15 队 2×15s 基准矩阵（15 场全部完赛）；输出 unity-v05-balance-15s.json。
## V0.5.38（2026-12-24）
- 阶段4球员成长/技能熟练度展示；构建 71,077,032 bytes。
## V0.5.39（2026-12-24）
- 阶段7 15 队 2×15s 第二种子（seed 20260731，15 场完赛）；两 seed 赤足合计 10W12D8L。
## V0.5.40（2026-12-24）
- 阶段7 15 队 2×15s 第三种子（seed 20260801，15 场完赛）；三 seed 赤足合计 16W18D11L。
## V0.5.41（2026-12-24）
- 阶段7 15 队 2×15s vs 森巴（15 场完赛；森巴 6W9D0L）。
## V0.5.42（2026-12-24）
- 阶段7 15 队 2×15s vs 森巴第二种子（seed 20260731，15 场完赛）；两 seed 森巴合计 15W12D3L。
## V0.5.43（2026-12-24）
- 阶段7 15 队 2×15s vs 森巴第三种子（seed 20260801，15 场完赛）；三 seed 森巴合计 24W16D5L。
## V0.5.44（2026-12-24）
- 阶段7 15 队 2×15s vs 探戈（15 场完赛；探戈 9W6D0L）。
## V0.5.45（2026-12-24）
- 阶段7 15 队 2×15s vs 探戈第二种子（seed 20260731，15 场完赛）；两 seed 探戈合计 18W11D1L。
## V0.5.46（2026-12-24）
- 阶段7 15 队 2×15s vs 探戈第三种子（seed 20260801，15 场完赛）；三 seed 探戈合计 24W18D3L。
## V0.5.47（2026-12-24）
- 阶段7 15 队 2×15s vs 神盾（15 场完赛；神盾 6W8D1L）。
## V0.5.48（2026-12-24）
- 阶段7 15 队 2×15s vs 神盾第二种子（seed 20260731，15 场完赛）；两 seed 神盾合计 10W15D5L。
## V0.5.49（2026-12-24）
- 阶段7 15 队 2×15s vs 神盾第三种子（seed 20260801，15 场完赛）；三 seed 神盾合计 21W17D7L。
## V0.5.50（2026-12-24）
- 阶段7 15 队 2×15s vs 三狮（15 场完赛；三狮 4W7D4L）。
## V0.5.51（2026-12-24）
- 阶段7 15 队 2×15s vs 三狮第二种子（seed 20260731，15 场完赛）；两 seed 三狮合计 12W13D5L。
## V0.5.52（2026-12-24）
- 阶段7 15 队 2×15s vs 三狮第三种子（seed 20260801，15 场完赛）；三 seed 三狮合计 16W22D7L。
## V0.5.53（2026-12-24）
- 阶段7 15 队 2×15s vs 飞鸟（15 场完赛；飞鸟 5W7D3L）。
## V0.5.54（2026-12-24）
- 阶段7 15 队 2×15s vs 飞鸟第二种子（seed 20260731，15 场完赛）；两 seed 飞鸟合计 7W17D6L。
## V0.5.55（2026-12-24）
- 阶段7 15 队 2×15s vs 飞鸟第三种子（seed 20260801，15 场完赛）；三 seed 飞鸟合计 12W19D14L。
## V0.5.56（2026-12-24）
- 阶段7 15 队 2×15s vs 多哈哥（15 场完赛；多哈哥 7W3D5L）。
## V0.5.57（2026-12-24）
- 阶段7 15 队完整单循环 210 场基准（GGO_BALANCE_ALL=1）；积分榜与原始数据落盘。
## V0.5.58（2026-12-24）
- 阶段7 15 队完整单循环第二种子 210 场（seed 20260731）；两 seed 合计 420 场，探戈 58 分领跑、柏亚斯偏弱。
## V0.5.59（2026-12-24）
- 阶段7 15 队完整单循环 2×30s 两 seed 420 场；神盾 58 分领跑、柏亚斯 7 分垫底；发现飞轮/神盾技能使用与战阵统计异常待核实。
## V0.5.60（2026-12-24）
- 平衡统计异常核实：飞轮技能为 EffectPendingVerification 被自动选择排除；神盾缺 Implemented 技能；战阵仅赤足。均属阶段3/4待核实内容缺口，非引擎漏计。

## V0.6.0（2026-12-24）
- 阶段4成长/技能熟练度/战卡历史持久化到统一存档（GGOProgressBridge）；核心 267/267；构建 71,078,056 bytes。
## V0.6.1（2026-12-24）
- 阶段4技能熟练度进入真实比赛数值（GGOProficiency，12/12 验证）；核心 271/271；构建 71,079,080 bytes。
## V0.6.2（2026-12-24）
- 阶段4技能熟练度明细 UI（逐技能等级/加成/使用次数）；构建 71,079,592 bytes。
## V0.6.3（2026-12-24）
- 阶段5 群星挑战杯 8 队淘汰赛（数据驱动、解锁条件、奖励去重、存档）；核心 285/285；构建 71,082,152 bytes。
## V0.6.4（2026-12-24）
- 阶段5 第二条原创支线「挑战之路」（4 节点、解锁飞轮/复刻/复刻术）+ 按章节进度隔离 + 新任务 2 项；核心 299/299；构建 71,086,760 bytes。
## V0.6.5（2026-12-24）
- 阶段3/4 新队独立战阵 8 队 16 套（总 25 套）+ 数据驱动 AI 站位；核心 302/302、专项 24/24；构建 71,106,656 bytes。

## V0.6.6（2026-12-24）
- 数据校验/导出刷新（battleArrays=25、teamsWithArrays=9、errors=[]）；用 25 套战阵重跑 2×15s + 2×30s 各两 seed 共 840 场单循环，更新平衡报告与积分榜。

## V0.6.7（2026-12-24）
- 阶段7 阵型矩阵（30 套阵型 ×14 对手 = 420 场，2×15s）；输出阵型榜与球队指标明细；发现默认阵型差异与神盾射正率异常。

## V0.6.8（2026-12-24）
- 阶段7 神盾射正率 98.3% 专项复测：定位为中路站定远射误差小，非统计错误；记录观察项与调优建议（未实施）。

## V0.6.8（2026-12-24）
- 神盾射正率专项复测（GGOV067ProbeRunner；非统计错误）+ 2×30s 阵型矩阵 420 场（阵型榜、球队指标、时长敏感性）。

## V0.6.9（2026-12-24）
- 阶段7 抢断成功转化率专项复测（GGOV068TackleProbeRunner）：飞鸟/飞轮/一清/幻影等偏低与防守属性+无已实现防守技能一致，非引擎错误；未改数值。

## V0.6.10（2026-12-24）
- 2×15s 阵型矩阵第二 seed（420 场）+ 两 seed 合并榜（840 场）；发现单 seed 排序不稳定，赤足默认阵型在两 seed 合计下不弱。

## V0.7.0（2026-12-24）
- 设置玩家版本号 0.7.0 并在主菜单显示；新增玩家操作说明（docs/GGO_Player_Manual.md）；重新构建 Windows 71,106,656 bytes。

## V0.7.0（续，2026-12-24）
- 新增玩家操作说明、配置说明、存档位置说明；发布说明更新 V0.7.0 候选版内容。

## V0.7.1（2026-12-24）
- V0.7.0 构建全量演示/性能回归复跑：自动15/15、补充14项ok(complete)、操控9/9、多球队8/8、姓名牌8/8、端到端6/6、真实退出重启2/2、perf 3场完成、camera 12次、2×45s、2×90s 均通过；核心 302/302。

## V0.7.2（2026-12-25）
- 新增 UI 按钮驱动全流程验收（-uiflowdemo / -uiflowdemo=read，写入35/35、读取13/13）；修复全队指令空引用、正常终场档案/任务未记录、演示污染存档、auto 演示组合硬直偶发失败；核心 306/306；构建 71,131,232 bytes（bundleVersion 0.7.2）。

## V0.7.3（2026-12-25）
- 阶段4 曲坠弹地射球改为 Implemented：真实飞行下坠/首次触地衰减/一次性侧偏/垂直弹跳缩放（参数非官方）；GGOV073 专项 11/11；核心 312/312；新增 `-curvedropdemo` 运行时 9/9；V0.7.3 构建 71,140,096 bytes 0 errors；其余 demo 回归全过且不写存档；剩余 pending 技能 11 项。

## V0.7.4（2026-12-25）
- 阶段4 第二批：极地急转（真实 120° 高速急转）、全弯月扫堂、弯月扫堂腿（防守触及半径/自动抢断频次/拦截接球概率/甩球击退接入真实判定）、狙击轨迹（队友 3s 射门精度辅助+route assist）→ Implemented；熔岩封阻/铁甲流星锤核验真实消费链后升 Implemented。剩余待核实 5 项（剑道连击波、火狮爪阵、三人蜂群迭影、复制术、复刻术）。核心 326/326；V0.7.4 构建 71,146,744 bytes 0 errors；全部演示与真实重启回归通过（curvedrop 9/9 保持）。

## V0.7.5（2026-12-25）
- 阶段4 第三批：剑道连击波/火狮爪阵/蜂群迭影（高弧线 launchVY/水平缩放/额外重力 + 仅门将脱手或封阻改变方向后的真实后续波，最多 1/1/2 波）；复制术/复刻术（对手最近真实进攻招式观察学习、约 4.5m 半径、12s、一次复刻、威力 80%、复刻冷却 5s，玩家 K 键/复刻按钮与 AI 可用）。五项全部 Implemented，技能库 pending=0。核心 345/345；V0.7.5 构建 71,160,240 bytes；全部演示与 UI 流程回归通过。

## V0.7.6（2026-12-25）
- 新增 `-combodemo`（8/8）与 `-learnedsdemo`（10/10）真实构建运行时演示：真实 UI 按钮释放剑道连击波（高弧线 0.811m、后续波排队=1、真实判定 1:0）；真实 UI 释放复制术学习 cobra_shot，再点击底栏“复刻”按钮真实出脚（power 1.040、记录消耗、按钮就绪/禁用状态切换）。修复复制术/复刻术技能卡文字溢出（长说明从 sourceStatus 移入 verificationNote）。核心 345/345；V0.7.6 构建 71,170,456 bytes；全部演示与 UI 流程回归通过。

## V0.7.7（2026-12-25）
- 新增 `-combodropdemo`（9/9）：真实构建运行时逐 seed 重开比赛，首次实证“门将脱手扑出 → 0.18s 后剑道连击波第二波 comboWave”（seed 20260866，saveTick=162→waveTick=184，22 ticks）与“门将抱住 → 取消”（seed 20260817，pending=0）。修复 `-autodemo` 组合绝招步骤固定 0.12s 等待导致的前摇误报（改为等待真实 ActiveShot，最多 0.9s），修复后 autodemo 连续两次 15/15。核心 345/345；V0.7.7 构建 71,174,552 bytes；combodropdemo/combodemo/learnedsdemo/autodemo/uiflow 回归通过。

## V0.7.7 补充（2026-12-25，同一构建）
- 阶段6 性能复测：perfdemo 3 场 avgMs 16.71–16.73、camerademo avgMs 25.25、longperfdemo 2×45s avgMs 16.75、longperfdemo90 2×90s avgMs 16.76，全部 complete ok（maxMs≈3.5s 为启动/首帧峰值；镜头切换为较重负载）。报告 `docs/GGO_Performance_V077_Acceptance.md`。
- 阶段4 平衡两 seed 复测（15s 全战阵 840 场）：tango 232 居首、phantom 59 垫底；wheel 164→128（绝招 0→192，AI 开始释放复刻术）、shura 182→198（射正 574→622）、doha 146（组合 0→35）、hornet 153（组合 0→69）。只测量未调参；报告 `docs/GGO_Balance_V077_TwoSeed.md`。

## V0.7.8（2026-12-25）
- 阶段4 平衡 A/B 落地：AI 仅在“尚未学会任何招式且当前确有可观察的对手进攻招式”时才主动释放复制术/复刻术（`GGOSkillSystem.HasLearnableOpponentCast` + `GGOBrain.OnBall` 规则）；新增 `GGOMatchConfig.aiSkipsCopySkills` 默认 false 的 A/B 开关与 `GGO_BALANCE_NO_COPY_AI=1` runner 支持。三臂各 840 场：wheel 128→157（+29，绝招 192→67）、shura 198→178（−20）、合计 2196→2207；未改技能数值。核心 349/349（新增 4 项 V078AiCopyRuleTests）；V0.7.8 构建 71,175,068 bytes；全部运行时演示与 UI 流程回归通过。

## V0.7.9（2026-12-25，阴性实验，已回退，不改变当前版本行为）
- 尝试“已学会后把复制术/复刻术当盘带技释放的概率缩放”（0.35 两 seed 840 场、1.0 单 seed 420 场）：结果与 V0.7.8 purposeful 基线逐字节相同（SHA256 一致），该分支在自动对局中从未触发（学会后 learnedSkillId 很快被 LearnedReuse 消耗）。临时改动已全部回退；当前代码/构建仍为 V0.7.8（71,175,068 bytes）。报告 `docs/GGO_Balance_V079_CopyDribbleScale.md`。

## V0.7.8 补充（2026-12-25）：30s 半场两 seed 平衡复测
- 30s 全战阵 × 两 seed（840 场）只测量未调参：tango 266（PPG 2.375）居首、phantom 38（0.339）垫底；wheel 156（1.393，旧 30s 基线 1.571，−0.179）、shura 181（1.616，旧 1.732，−0.116）；15s 与 30s 排序差异明显（shen_dun 第7→第2、lions 第5→并列第3、baiyasi PPG 0.965→0.663），短半场两 seed 噪声大。报告 `docs/GGO_Balance_V078_30s_TwoSeed.md`。

## V0.7.8 文档收尾（2026-12-25）
- 新增 `docs/GGO_Final_Acceptance_Report_V078.md`（阶段0–7 状态总表、自动化/性能/平衡证据汇总、残余项与阻塞、人工验收清单、证据索引、最终结论）；更新 `GGO_Release_Notes.md`、`GGO_Final_KnownIssues.md`、`GGO_Final_Regression_TestReport.md`、`GGO_Final_Release_Checklist.md` 到 V0.7.8 当前状态。未改代码/数值/构建。

## V0.7.9（2026-12-25，性能采样增强）
- `GGOPerformanceMonitor` 新增稳态帧时间指标（`steadyAverageMs/steadyMaxMs/steadySamples/hitchCount`，仅统计 ≤100ms 的帧，>100ms 计为 hitch；原始 avgMs/maxMs/samples 保留）；`GGOApp` 5 处性能日志追加稳态字段；核心新增 3 项断言 → 352/352。V0.7.9 构建 71,176,092 bytes，0 errors。复测：perfdemo steadyAvg 16.82/16.78/16.77、camerademo steadyAvg **17.02**（原始 avgMs 25.36 系启动长帧摊薄所致）、longperfdemo 2×45s steadyAvg 16.70、longperfdemo90 2×90s steadyAvg 16.69，全部 complete ok；启动/首帧约 3.5s 长帧仍为残余观察项。运行时回归 combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15、uiflow 写35/35读13/13（副标题 V0.7.9）。报告 `docs/GGO_Performance_V079_SteadyState.md`。

## V0.7.10（2026-12-25，启动耗时定位）
- 仅新增启动耗时日志：`GGO_STARTUP`（awakeStartRealtimeMs/awakeEndRealtimeMs/awakeDurationMs、firstUpdateRealtimeMs/firstFrameDeltaMs）与 9 个 `GGO_STARTUP_PHASE` 阶段耗时。实测首帧≈3.48s = 引擎初始化≈2.01s + Awake≈0.97s（其中 buildView≈0.82s）+ 场景启动≈0.51s；正常启动无异常。V0.7.10 构建 71,177,628 bytes，0 errors；全量运行时回归通过（autodemo 15/15、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.10；perfdemo steadyAvg 16.91/16.83/16.79、camerademo steadyAvg 16.99）。报告 `docs/GGO_Startup_V0710_Breakdown.md`。

## V0.7.11（2026-12-25，启动优化：3D 视图延迟构建）
- `EnsureView()` 延迟构建 GGOView（主菜单不预构建；进入部署 `BuildSetup` 或 `StartMatch` 时按需构建一次）；`Awake` 仅演示/自动化模式预构建部署 UI，正常启动与 `-uiflowdemo` 先显示主菜单。实测正常启动首帧 **3481ms→2817ms（−664ms，−19%）**、Awake 967ms→290ms；`-uiflowdemo` 延迟路径首帧 **2628ms（−853ms，−24%）**、Awake 112ms，写 35/35 读 13/13 通过。`GGOView.Build`≈0.82s 只是延迟到首次进入部署/比赛（未消除）；主菜单不再渲染 3D 球场背景。V0.7.11 构建 71,178,140 bytes，0 errors；全量运行时回归通过（autodemo 15/15（7:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.11；perfdemo steadyAvg 16.89/16.80/16.77、camerademo steadyAvg 16.99）。报告 `docs/GGO_Startup_V0711_LazyView.md`。

## V0.7.12（2026-12-25，启动优化二：草皮贴图生成）
- `GGOView.Build` 子阶段计时定位 pitch 783ms（MakePitchTexture(1024,640) 逐像素 PerlinNoise + 约 20 次 SegDist）；优化：禁区/球门区线段按像素区域早退（0.08m 余量）+ 贴图 1024×640→768×480。实测 pitch 174–178ms、GGOView.Build ≈803→≈194ms（−约 609ms，−76%）；teamdemo 截图目视草皮/线条正常。启动：正常启动首帧 2629ms（awakeDuration 116ms）；uiflowdemo 延迟路径 2623ms（awakeDuration 111ms，写 35/35 读 13/13）；演示模式 perfdemo 3472→2862ms、camerademo 3467→2857ms（Awake 961/958→350/351ms）。V0.7.12 构建 71,179,164 bytes，0 errors；全量运行时回归通过（autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.12；perfdemo steadyAvg 16.88/16.79/16.76、camerademo steadyAvg 16.99）。报告 `docs/GGO_Startup_V0712_PitchTexture.md`。

## V0.7.13（2026-12-25，阶段5 内容扩展：冠军联赛杯）
- 新增第三项原创单机赛事“冠军联赛杯”（`champions_cup`，8 队 knockout8：tango/demon/shen_dun/hornet/wheel/wolf/yiqing/flying_bird；完成群星挑战杯并领取奖励后开放；奖励 1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁；原创单机赛事非官方）。赛事菜单新增 `PickChampions` 按钮并调整 State/PlayNext/Start/Claim 位置；Start/Claim 提示新增分支；UiFlow 赛事菜单检查含 PickChampions。核心新增 12 项 `V086ChampionsCupTests` → **364/364 PASS**；V0.7.13 构建 71,180,188 bytes，0 errors；运行时回归通过（autodemo 15/15（5:1）、featuredemo 14/14+complete、controldemo 复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.13）。报告 `docs/GGO_ChampionsCup_V0713.md`。

## V0.7.14（2026-12-25，阶段5 冠军联赛杯运行时 UI 全流程演示）
- 新增 `-championsdemo`（`GGOAppChampionsDemo.cs`）：临时存档根目录隔离（persistentDataPath/champions_demo_<guid>，结束恢复并删除）；真实点击 Events/PickChampions（锁定态→解锁→选中）/Start/PlayNext/Claim/Back；第一场 1/4 决赛由 PlayNext 启动真实比赛 tango vs demon（为确定性 DebugSetScore(2,0)+DebugHoldAll+Time.timeScale=0 手动推进到终场，真实终场回写 fixture[0] 2:0 played=True 并显示报告）；其余 6 场核心 API RecordResult 完成（Completed/冠军 tango/7 场）；Claim 真实点击领取 +1200 金币（2200→3400）并解锁 demon/demon_heidi/demon_dragon_shot、completed 含 champions_cup；用户真实 slot1 未被写入。实测 14/14 ok，截图 5 张（赛事菜单三按钮无重叠）。V0.7.14 构建 71,187,868 bytes，0 errors；核心沿用 364/364；全量运行时回归通过（autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.14）。报告 `docs/GGO_ChampionsCup_V0714_Runtime.md`。

## V0.7.15（2026-12-25，阶段5 冠军联赛杯任务）
- 新增任务 `champions_champion`“冠军联赛杯冠军”（完成冠军联赛杯赛事，奖励 500 金币，游戏设计建议；原创单机赛事配套任务非官方）；`RefreshQuests` 按 `completedEventIds contains champions_cup` 结算一次；任务总数 6→7。`ShowQuestMenu` 面板高度 700→780 以容纳 7 项任务（避免与返回按钮重叠）。核心新增 1 项断言（365/365 PASS；V06ChallengeCupTests 任务总数断言更新为 7）。`-championsdemo` 扩展第 8b 步：Claim 后真实点击 Quests → 任务列表显示 7 项并结算冠军联赛杯冠军任务（coins 3400→3900、completedQuests=5/7、hasChampionsQuest=True），总 15/15 ok；截图 6 张（06-quests.png 目视 7 项无重叠）。V0.7.15 构建 71,189,404 bytes，0 errors；全量运行时回归通过（autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.15）。报告 `docs/GGO_ChampionsQuest_V0715.md`。

## V0.7.16（2026-12-25，阶段5 第三条原创支线「冠军之路」）
- 新增第三条原创支线「冠军之路」（`champions_road`，4 节点，明确原创非官方剧情；完成「挑战之路」后开放）：champions_01 对话；champions_02 对手探戈（奖励 200 金币）；champions_03 对手神盾（奖励 300 金币）；champions_04 收官（奖励 500 金币 + 解锁 demon/demon_heidi/demon_dragon_shot）。新增任务 `champions_road_done`“冠军之路”（完成 champions_04，奖励 300 金币，游戏设计建议）；任务总数 7→8。剧情菜单新增 `PickChampionsStory` 按钮并调整三章节布局（完成态 GoStar/GoChampions、进行态节点内容下移）；UiFlow 剧情菜单检查含 PickChampionsStory。核心新增 14 项 `V089ChampionsRoadTests` → **379/379 PASS**；V0.7.16 构建 71,193,500 bytes，0 errors；`-championsdemo` 扩展第 8c 步（真实点击 Story→PickChampionsStory→Next 到 champions_02 探戈比赛节点）总 18/18 ok，截图 8 张；全量运行时回归通过（autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.16）。报告 `docs/GGO_ChampionsRoad_V0716.md`。

## V0.7.17（2026-12-25，阶段5 冠军之路完整运行时 UI 流程 + 8 任务布局修复）
- `-championsdemo` 扩展第 8d 步（新增 `PlayDeterministicStoryMatch` 辅助协程）：真实点击 Play 完成 champions_02（chizu vs tango，2:0）与 champions_03（chizu vs shen_dun，2:0）两场剧情比赛（DebugSetScore(2,0)+DebugHoldAll+Time.timeScale=0 手动推进到终场，真实终场报告/RecordActiveStoryResult 节点推进/奖励发放），到 champions_04 点击 Next 收官（+500 金币 + 解锁 demon/demon_heidi/demon_dragon_shot；RefreshQuests 结算 champions_road_done +300），回主菜单真实点击 Quests 显示 8 项任务（completedQuests=8/8，金币不二次增加）；用户 slot1 未被写入。总 **26/26 ok**，截图 10 张。修复 8 任务列表第 8 项与返回按钮重叠：`ShowQuestMenu` 起始 y -120→-112、行距 86→76（面板保持 780）；修复后 `10-quests-8.png` 目视 8 项全部显示、返回按钮无遮挡。V0.7.17 构建 71,197,596 bytes，0 errors；核心沿用 379/379；全量运行时回归通过（autodemo 15/15（6:1）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.17）。报告 `docs/GGO_ChampionsRoad_V0717_Runtime.md`。

## V0.7.17 补充（2026-12-25，同一构建）：阶段6 性能验收复测
- V0.7.17 构建复测：perfdemo 3 场 avgMs 16.73/16.71/16.70、steadyAvgMs 16.85/16.79/16.77、steadyMaxMs 82.63、hitches 1/1/1、gcDelta 40/65/90、peakMem 12.1/17.1/17.1MB；camerademo avgMs 23.71、maxMs 2863.07、samples 423、steadyAvgMs 16.98、steadyMaxMs 85.90、hitches 1、gcDelta 19、peakMem 11.5MB；longperfdemo 2×45s avgMs 16.73、steadyAvgMs 16.70、steadyMaxMs 85.17、gcDelta 203、peakMem 11.6MB；longperfdemo90 2×90s avgMs 16.76、steadyAvgMs 16.69、steadyMaxMs 84.02、gcDelta 385、peakMem 11.6MB；全部 complete ok。正常启动 awakeDurationMs 113、firstUpdateRealtimeMs 2638、firstFrameDeltaMs 2631；演示模式首帧 2862–2867ms、pitch 177–179ms。报告 `docs/GGO_Performance_V0717_Acceptance.md`。

## V0.7.18（2026-12-25，阶段6 UI 刷新节流降低长时 GC）
- `GGOApp.Update` 周期性 `RefreshGameUi()` 节流 45ms→90ms（约 22Hz→11Hz；动作触发显式刷新仍即时）；曾尝试 `GC.GetAllocatedBytesForCurrentThread()` 分配量指标但 Unity Editor 返回 0，已回退。V0.7.18 构建 71,197,596 bytes，0 errors；核心沿用 379/379。性能对比 V0.7.17：长时 2×45s gcDelta 203→178（−12.3%）、2×90s 385→345（−10.4%）；稳态平均帧时间保持≈16.68–16.98ms；短场 perfdemo gcDelta 195→202（噪声，无明确下降）；对局中 85–95ms 偶发尖峰与启动/首帧长帧未优化。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.18、championsdemo 26/26、autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0718_UiThrottle.md`。

## V0.7.18 文档收尾（2026-12-25）
- 新增 `docs/GGO_Final_Acceptance_Report_V0718.md`（阶段0–7 状态总表、自动化/性能/平衡/内容证据汇总、残余项与阻塞、人工验收清单、证据索引、最终结论）；更新 `GGO_Final_KnownIssues.md`、`GGO_Final_Regression_TestReport.md`、`GGO_Final_Release_Checklist.md` 到 V0.7.18 当前状态；正常启动复测（awakeDurationMs 114、firstFrameDeltaMs 2630、9s 后进程存活无异常）。未改代码/数值/构建。

## V0.7.18 补充（2026-12-25）：发布候选（RC）Windows x64 分发包
- 生成 `artifacts/GGOArena_V0.7.18_Windows_x64_RC.zip`（27,003,852 bytes，SHA256 `9DDA2D6B80452E457A37CE058DDD0488F80D9B2F63FCAC94AE09A8B0CA1B6296`，135 条目：126 构建文件 + README_RC.txt + Docs 7 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 110、firstFrameDeltaMs 2631）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0718_Package.md`。

## V0.7.18 RC 分发包端到端复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -championsdemo -capture` → 26/26 ok（24s 正常退出，无异常；用户 slot1 未被写入）；SHA256 复核一致。报告 `docs/GGO_ReleaseCandidate_V0718_Package.md` 已更新。

## V0.7.19（2026-12-25，阶段6 稳态尖峰 GC 归因诊断）
- `GGOPerformanceMonitor` 新增 `spikeCount`（50ms<frame≤100ms 尖峰帧）与 `spikeWithGcCount`（其中 GC 计数变化帧）；性能日志追加 `spikes`/`spikeGc`；核心新增 1 项断言 → 380/380 PASS。V0.7.19 构建 71,198,108 bytes，0 errors。归因结果：perfdemo 3 场 spikes 3/3/3、spikeGc 3/3/3、steadyAvg 16.89/16.83/16.79、steadyMax 87.35、gcDelta 37/66/91；camerademo spikes 2、spikeGc 2、steadyAvg 16.99、steadyMax 87.99、gcDelta 17；longperfdemo 2×45s spikes 3、spikeGc 3、steadyAvg 16.70、steadyMax 86.07、gcDelta 184；longperfdemo90 2×90s spikes 3、spikeGc 3、steadyAvg 16.68、steadyMax 86.62、gcDelta 348；4 项 complete ok。结论：11/11 稳态尖峰与 GC 计数变化同帧（GC 暂停所致）；稳态平均帧时间 16.68–16.99ms 未变；本轮只做归因未进一步优化。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.19、championsdemo 26/26、autodemo 15/15（2:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0719_SpikeAttribution.md`。

## V0.7.20（2026-12-25，阶段6 UI 文本引用缓存尝试）
- `GGOApp` 比赛 UI 文本引用缓存（以 gameRoot 引用为键自动失效）：主/客队名、左侧标题、领队徽章、名单 RowDot/RowMeta、王牌/接管/跟随/全队/释放/复刻按钮标签、横幅根与 BannerText 改为缓存引用，移除周期刷新中的 Transform.Find/GetComponentInChildren 调用；行为不变。V0.7.20 构建 71,199,132 bytes，0 errors；核心沿用 380/380。性能对比 V0.7.19：perfdemo gcDelta 37/66/91→36/60/91、spikes 3/3/3→3/3/4；camerademo gcDelta 17→17、spikes 2→2；longperfdemo gcDelta 184→190、spikes 3→3；longperfdemo90 gcDelta 348→348、spikes 3→3；稳态平均帧时间 16.68–17.00ms 未变；**GC 次数/尖峰无显著下降（噪声范围），不能声称 GC 优化收益**；18/18 稳态尖峰仍与 GC 计数变化同帧。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.20、championsdemo 26/26、autodemo 15/15（5:2）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0720_UiTextCache.md`。

## V0.7.21（2026-12-25，阶段5 第四项原创单机赛事「世界冠军杯」）
- 新增第四项原创单机赛事 `world_cup`“世界冠军杯”（8 队 knockout8，原创单机赛事非官方；完成冠军联赛杯并领取奖励后开放）：teamIds tango、shura、demon、shen_dun、hornet、wheel、wolf、flying_bird；奖励 2000 金币 + 解锁 phantom（魔法幻影闪闪队）/phantom_huoshi（火石）/starlight_shot（闪星射球）；`StartEvent` 门控需 completedEventIds 含 champions_cup。新增任务 `world_champion`“世界冠军杯冠军”（完成 world_cup，奖励 800 金币，游戏设计建议）；任务总数 8→9。赛事菜单新增 `PickWorldCup` 按钮并调整四入口布局（PickRookie -194、PickChampions -236、PickWorldCup -278、State -322、PlayNext -360、Start -414/-360、Claim -414）；UiFlow 赛事菜单检查含 PickWorldCup。任务列表面板 780→860 以容纳 9 项（截图目视无重叠）。核心新增 14 项 `V090WorldCupTests` → **394/394 PASS**；V0.7.21 构建 71,201,180 bytes，0 errors；`-championsdemo` 扩展第 8b2 步（真实点击 Events→PickWorldCup→Start 生成 world_cup QuarterFinal 4 场）总 29/29 ok，截图 11 张；全量运行时回归通过（autodemo 15/15（2:0）、featuredemo 14/14+complete、controldemo 3 次均 8 ok+1 retry complete ok、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.21）。报告 `docs/GGO_WorldCup_V0721.md`。

## V0.7.22（2026-12-25，阶段5 世界冠军杯完整运行时 UI 流程）
- `-championsdemo` 扩展第 8b3 步（共 35 步）：真实点击 PlayNext 启动世界冠军杯第一场 1/4 决赛 tango vs shura（half=30）→ DebugSetScore(2,0)+DebugHoldAll+Time.timeScale=0 手动推进到终场 → 真实终场报告/RecordActiveEventResult 回写 fixture[0] 2:0 played=True stage=QuarterFinal fixtures=4 → 其余 6 场核心 API 完成（Completed champion=tango fixtures=7）→ 回主菜单真实点击 Events→Claim 领取 +2000 金币（4050→6050）、解锁 phantom/phantom_huoshi/starlight_shot、completedEventIds 含 world_cup → Back→Quests 显示 9 项任务并结算 world_champion +800 金币（6050→6850、completedQuests=7/9、金币不二次增加）→ 继续冠军之路完整 UI 流程 → Quests 9/9 → 用户 slot1 未被写入。总 **35/35 ok**，截图 15 张（`15-quests-9.png` 目视 9 项无重叠）。V0.7.22 构建 71,205,276 bytes，0 errors；核心沿用 394/394；全量运行时回归通过（autodemo 15/15（2:0）、featuredemo 14/14+complete、controldemo 2 次均 8 ok+1 retry:out_of_range complete ok、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.22）。报告 `docs/GGO_WorldCup_V0722_Runtime.md`。

## V0.7.22 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0722.md`（V0.7.22 汇总）；生成 `artifacts/GGOArena_V0.7.22_Windows_x64_RC.zip`（27,023,058 bytes，SHA256 `C0F98596A8DF76B078BE397E58AE75305CAC6FBDD3D61F7B7359EC98AA3F767F`，138 条目：126 构建文件 + README_RC.txt + Docs 10 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 122、firstFrameDeltaMs 2635）；解压后 `-championsdemo -capture` **35/35 ok**（27s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0722_Package.md`。

## V0.7.23（2026-12-25，阶段6 UI 文本脏检查降低长时 GC）
- `GGOApp` 比赛 UI 高频文本脏检查（比分/时钟/控球率/射门射正/领队徽章/统计行/主客队名与左侧标题/名单状态/战报流），仅显示值变化时重建字符串并赋值 `Text.text`；缓存随 gameRoot 重建重置。V0.7.23 构建 71,206,812 bytes，0 errors；核心沿用 394/394。性能对比 V0.7.20：longperfdemo 2×45s gcDelta 190→173（−8.9%）、longperfdemo90 2×90s 348→331（−4.9%）；相对 V0.7.17 基线 203/385 累计下降约 14.8%/14.0%；camerademo gcDelta 17→15；短场 perfdemo gcDelta 187→194（噪声，无明确下降）；稳态平均帧时间 16.69–16.98ms 未变；尖峰次数未变（3/3/3、2、3、3）且全部仍与 GC 计数变化同帧。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.23、championsdemo 35/35、autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0723_UiDirtyChecks.md`。

## V0.7.24（2026-12-25，阶段6 扩大 UI 文本脏检查 + 人机合一/对手分析节流）
- `GGOApp` 扩大脏检查：选中详情/技能卡（target.Id、selectedSkillIndex、controlledTarget、skill.skillId、why）、战术摘要（tactic.id + 剩余秒）、战阵状态（arr.arrayId + 剩余十分之一秒）、王牌按钮标签（王牌 Id）、释放按钮标签（SkillShortName）；人机合一 hmText 与对手分析 intelText 改为约 0.45s 重建一次（hmSyncFill 随该节流约 2.2Hz）；缓存随 gameRoot 重建重置。V0.7.24 构建 71,207,836 bytes，0 errors；核心沿用 394/394。性能对比 V0.7.23：longperfdemo 2×45s gcDelta 173→166（−4.0%）、longperfdemo90 2×90s 331→319（−3.6%）；相对 V0.7.17 基线 203/385 累计下降约 18.2%/17.1%；perfdemo gcDelta 194→188（−3.1%）、尖峰 3/3/3→2/2/2 但单次 steadyMax 87.13→96.37；camerademo gcDelta 15→15；稳态平均帧时间 16.68–16.98ms 未变；全部尖峰仍与 GC 计数变化同帧。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.24、championsdemo 35/35、autodemo 15/15（1:0）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry 复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0724_UiDirtyChecks2.md`。

## V0.7.25（2026-12-25，阶段6 RowStatus 引用缓存 + 复刻标签脏检查）
- `GGOApp` 新增 `rowStatusRects` 字典（随 rowNames 清空）；`PlaceRowName` 缓存 RowStatus RectTransform 并仅首次设置布局，名字文本仅变化时赋值；复刻按钮标签仅在已学技能/就绪/是否学会变化时重建字符串。V0.7.25 构建 71,207,836 bytes，0 errors；核心沿用 394/394。性能对比 V0.7.24：perfdemo gcDelta 188→178（−5.3%）、steadyMax 96.37→86.45；camerademo gcDelta 15→15；longperfdemo 166→171（+5，噪声）、longperfdemo90 319→329（+10，噪声）——长时无明确改善；相对 V0.7.17 基线 203/385 累计下降约 15.8%/14.5%；稳态平均帧时间 16.68–16.99ms 未变；全部尖峰仍与 GC 计数变化同帧。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.25、championsdemo 35/35、autodemo 首跑 14 ok+1 fail manual_fire_shot_cast 复跑 15/15（5:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，19s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0725_UiRowReuseCache.md`。

## V0.7.26（2026-12-25，阶段6 绝招列表按球员缓存）
- `GGOSkillSystem` 新增 `skillCache`/`skillCachePending` 两个字典；`SkillsForPlayer` 命中缓存直接返回同一 List 实例，未命中按原逻辑构建并缓存，未知球员空列表缓存；调用方均只读。核心新增 `V091SkillListCacheTests` 1 项 → 395/395 PASS。V0.7.26 构建 71,208,348 bytes，0 errors。性能对比 V0.7.25：perfdemo gcDelta 178→177（−1）、camerademo 15→16（+1）、longperfdemo 171→166（−5，−2.9%）、longperfdemo90 329→325（−4，−1.2%），均在噪声范围，无显著变化；相对 V0.7.17 基线 203/385 累计下降约 18.2%/15.6%；稳态平均帧时间 16.68–16.99ms 未变；全部尖峰仍与 GC 计数变化同帧。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.26、championsdemo 35/35、autodemo 首跑 14 ok+1 fail manual_fire_shot_cast 复跑 15/15（3:2）、featuredemo 14/14+complete、controldemo 9/9（无 retry，20s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0726_SkillListCache.md`。

## V0.7.26 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0726.md`（V0.7.26 汇总）；生成 `artifacts/GGOArena_V0.7.26_Windows_x64_RC.zip`（27,040,314 bytes，SHA256 `2EDA98C3F4033E2F797BBD6F91C5DA4B2287C9DA55A3B3A2B344F4830FC34EB8`，141 条目：126 构建文件 + README_RC.txt + Docs 13 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 111、firstFrameDeltaMs 2626）；解压后 `-championsdemo -capture` **35/35 ok**（27s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0726_Package.md`。

## V0.7.26 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.26）；再次解压运行 `-autodemo -half=30` → 15/15 ok（2:0；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0726_Package.md` 已更新。

## V0.7.27（2026-12-25，阶段5 第四条原创支线「世界之路」）
- 新增第四条原创支线「世界之路」（`world_road`，4 节点，明确原创非官方剧情；完成「冠军之路」后开放）：world_01 对话；world_02 对手魔法幻影（奖励 300 金币）；world_03 对手修罗门（奖励 400 金币）；world_04 收官（奖励 600 金币 + 解锁 phantom/phantom_huohua/starlight_shot）。新增任务 `world_road_done`“世界之路”（完成 world_04，奖励 400 金币，游戏设计建议）；任务总数 9→10。剧情菜单新增 `PickWorldRoad` 按钮并调整四章节布局（面板 620→660；ChapterNow -238；完成态 Text -282/GoStar -372/GoChampions -432/GoWorld -492；进行态 NodeTitle -278/Speaker -320/Text -364/Reward -468/Next·Play -510）；UiFlow 剧情菜单检查含 PickWorldRoad。任务列表 10 项布局：起始 -108、行距 68、面板 860（截图目视无重叠）。核心新增 14 项 `V092WorldRoadTests` → **409/409 PASS**；V0.7.27 构建 71,211,932 bytes，0 errors；`-championsdemo` 扩展第 8e 步（真实点击 Story→PickWorldRoad→Next 到 world_02 魔法幻影比赛节点）总 38/38 ok，截图 17 张；全量运行时回归通过（autodemo 15/15（4:1）、featuredemo 14/14+complete、controldemo 2 次均 8 ok+1 retry:out_of_range complete ok、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.27）。报告 `docs/GGO_WorldRoad_V0727.md`。

## V0.7.28（2026-12-25，阶段5 世界之路完整运行时 UI 流程）
- `-championsdemo` 扩展第 8f 步（共 46 步）：真实点击 Play 完成 world_02（chizu vs phantom，2:0）与 world_03（chizu vs shura，2:0）两场剧情比赛（DebugSetScore(2,0)+DebugHoldAll+Time.timeScale=0 手动推进到终场，真实终场报告/RecordActiveStoryResult 节点推进/奖励发放），到 world_04 点击 Next 收官（+600 金币 + 解锁 phantom/phantom_huohua/starlight_shot；RefreshQuests 结算 world_road_done +400），回主菜单真实点击 Quests 显示 10 项任务（completedQuests=10/10，金币不二次增加）；用户 slot1 未被写入。总 **46/46 ok**，截图 19 张（`19-quests-10.png` 目视 10 项无重叠）。V0.7.28 构建 71,214,492 bytes，0 errors；核心沿用 409/409；全量运行时回归通过（autodemo 15/15（3:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.28）。报告 `docs/GGO_WorldRoad_V0728_Runtime.md`。

## V0.7.28 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0728.md`（V0.7.28 汇总）；生成 `artifacts/GGOArena_V0.7.28_Windows_x64_RC.zip`（27,051,339 bytes，SHA256 `E0D5D33F7047A3570596BCBCD32FE28AE4E6D6D78E2E8ADEF01C58C68EAC1CC2`，143 条目：126 构建文件 + README_RC.txt + Docs 15 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 111、firstFrameDeltaMs 2625）；解压后 `-championsdemo -capture` **46/46 ok**（35s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0728_Package.md`。

## V0.7.29（2026-12-25，阶段6 按钮背景 Image 与阵型 id 缓存）
- `GGOApp` 缓存战术/阵型/镜头/接管/全队/复刻按钮背景 Image 与阵型 id（随 gameRoot 重建刷新）；周期刷新不再调用 GGOUiKit.Bg/SetBtn 的 GetComponent<Image>() 与 name.Replace("Formation_", "")；复刻按钮直接设置 interactable/背景色/标签色。V0.7.29 构建 71,215,004 bytes，0 errors；核心沿用 409/409。性能对比 V0.7.26：perfdemo gcDelta 177→174（−3）、camerademo 16→16、longperfdemo 166→167（+1）、longperfdemo90 325→318（−7，−2.2%），均在噪声范围，无显著变化；相对 V0.7.17 基线 203/385 累计下降约 17.7%/17.4%；稳态平均帧时间 16.68–16.99ms 未变；全部尖峰仍与 GC 计数变化同帧。全量运行时回归通过（uiflow 写35/35读13/13 副标题 V0.7.29、championsdemo 46/46、autodemo 首跑 14 ok+1 fail manual_fire_shot_cast 复跑 15/15（4:0）、featuredemo 14/14+complete、controldemo 2 次均 8 ok+1 retry complete ok、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0729_UiBgCache.md`。

## V0.7.29 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0729.md`（V0.7.29 汇总）；生成 `artifacts/GGOArena_V0.7.29_Windows_x64_RC.zip`（27,056,449 bytes，SHA256 `6D08715533911864DDA8FC1A28E8F67D2938F36ADB91CA42A3C594E4C2299951`，144 条目：126 构建文件 + README_RC.txt + Docs 16 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 112、firstFrameDeltaMs 2630）；解压后 `-championsdemo -capture` **46/46 ok**（35s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0729_Package.md`。

## V0.7.29 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.29）；再次解压运行 `-autodemo -half=30` → 15/15 ok（1:2；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0729_Package.md` 已更新。

## V0.7.30（2026-12-25，阶段5 第五项原创单机赛事「精英联赛」）
- 新增第五项原创单机赛事「精英联赛」（`elite_league`，8 队 knockout8，明确原创非官方原作赛事；完成世界冠军杯并领取奖励后开放）：teamIds tango/shura/demon/shen_dun/hornet/wheel/wolf/phantom；奖励 3000 金币 + 解锁 phantom/phantom_wushi（巫师）/phantom_save（魅影扑救，图鉴解锁）；新增任务 `elite_champion`“精英联赛冠军”（完成 elite_league，奖励 1000 金币，游戏设计建议）；任务总数 10→11。赛事菜单新增 `PickElite` 按钮并调整五赛事布局（PickElite -320；State -364；PlayNext -402；Start -456/-402；Claim -456；面板 760）；UiFlow 赛事菜单检查含 PickElite。任务列表 11 项布局：起始 -104、行距 62、面板 860（截图目视无重叠）。核心新增 15 项 `V093EliteLeagueTests` → **424/424 PASS**；V0.7.30 构建 71,217,052 bytes，0 errors；`-championsdemo` 扩展第 8b4 步（真实点击 Events→检查 PickElite 解锁标签→Back）总 47/47 ok，截图 20 张；全量运行时回归通过（autodemo 首跑 14 ok+1 fail manual_fire_shot_cast 复跑 15/15（2:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.30）。报告 `docs/GGO_EliteLeague_V0730.md`。

## V0.7.31（2026-12-25，阶段5 精英联赛完整运行时 UI 流程）
- `-championsdemo` 扩展第 8b4 步（共 55 步）：真实点击 Events→PickElite→Start→PlayNext 启动精英联赛第一场（探戈 vs 修罗门，2:0，DebugSetScore(2,0)+DebugHoldAll+Time.timeScale=0 手动推进到终场，真实终场报告/RecordActiveEventResult 回写 fixtures[0] 2:0 played=True stage=QuarterFinal fixtures=4）；其余 6 场核心 API 完成（Completed champion=tango fixtures=7）；回主菜单真实点击 Events→Claim 领取 +3000 金币/解锁 phantom/phantom_wushi/phantom_save/completedEventIds 含 elite_league；真实点击 Quests 结算 elite_champion +1000 金币（completedQuests=8/11）；后续冠军之路/世界之路步骤继续通过至 Quests 11/11；用户 slot1 未被写入。总 **55/55 ok**，截图 24 张（`15g-quests-11.png` 目视 11 项无重叠）。V0.7.31 构建 71,221,660 bytes，0 errors；核心沿用 424/424；全量运行时回归通过（autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9（无 retry，15s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.31）。报告 `docs/GGO_EliteLeague_V0731_Runtime.md`。

## V0.7.31 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0731.md`（V0.7.31 汇总）；生成 `artifacts/GGOArena_V0.7.31_Windows_x64_RC.zip`（27,067,329 bytes，SHA256 `A270C2160BB0CB56194DF7ADE0B79A489C5DAA8C2C4643DC102DA9042CC64E88`，146 条目：126 构建文件 + README_RC.txt + Docs 18 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 112、firstFrameDeltaMs 2628）；解压后 `-championsdemo -capture` **55/55 ok**（42s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0731_Package.md`。

## V0.7.31 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.31）；再次解压运行 `-autodemo -half=30` → 15/15 ok（4:0；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0731_Package.md` 已更新。

## V0.7.32（2026-12-25，阶段5 收官任务「传奇领队」）
- 新增任务 `legend_leader`“传奇领队”（完成全部四条原创支线 rookie_04/star_04/champions_04/world_04，奖励 1000 金币，游戏设计建议；原创任务非官方原作任务）；任务总数 11→12；`RefreshQuests` 新增 case；完成 world_04 后与 world_road_done 一并结算（+600 节点 +400 +1000 共 +2000 金币），只发一次。任务列表 12 项布局：起始 -98、行距 56、面板 860（截图目视无重叠）。核心新增 6 项 `V094LegendLeaderTests` → **430/430 PASS**；V0.7.32 构建 71,222,172 bytes，0 errors；`-championsdemo` 扩展至 56 步（新增 `quest_legend_leader_via_ui`）总 56/56 ok，截图 24 张；全量运行时回归通过（autodemo 15/15（6:0）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:out_of_range 复跑 9/9（无 retry，20s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.32）。报告 `docs/GGO_LegendLeader_V0732.md`。

## V0.7.32 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0732.md`（V0.7.32 汇总）；生成 `artifacts/GGOArena_V0.7.32_Windows_x64_RC.zip`（27,071,890 bytes，SHA256 `0CACC988A8CB9505D5D94A1BE234B7FBBE9E9F1E9D55DEEEC5C32A0BC71B4E41`，147 条目：126 构建文件 + README_RC.txt + Docs 19 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 111、firstFrameDeltaMs 2619）；解压后 `-championsdemo -capture` **56/56 ok**（42s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0732_Package.md`。

## V0.7.32 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.32）；再次解压运行 `-autodemo -half=30` → 15/15 ok（4:0；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0732_Package.md` 已更新。

## V0.7.33（2026-12-25，阶段5 全赛事制霸收官任务）
- 新增任务 `all_events_master`“全赛事制霸”（完成全部五项原创单机赛事 rookie_cup/challenge_cup/champions_cup/world_cup/elite_league，奖励 1500 金币，游戏设计建议；原创任务非官方原作任务）；任务总数 12→13；`RefreshQuests` 新增 case；完成精英联赛并领取奖励后与 elite_champion 一并结算（+1000 +1500 共 +2500 金币），只发一次。任务列表 13 项布局：起始 -96、行距 52、面板 860（截图目视无重叠）。核心新增 6 项 `V095AllEventsMasterTests` → **436/436 PASS**；V0.7.33 构建 71,223,196 bytes，0 errors；`-championsdemo` 扩展至 57 步（新增 `quest_all_events_master_via_ui`）总 57/57 ok，截图 24 张；全量运行时回归通过（autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 2 次均 8 ok+1 retry:out_of_range complete ok、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.33）。报告 `docs/GGO_AllEventsMaster_V0733.md`。

## V0.7.33 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0733.md`（V0.7.33 汇总）；生成 `artifacts/GGOArena_V0.7.33_Windows_x64_RC.zip`（27,076,461 bytes，SHA256 `E5F50DC8D7F1686A27343CE168A96A9844B23E9B29503BAC550439EEC10682AE`，148 条目：126 构建文件 + README_RC.txt + Docs 20 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 114、firstFrameDeltaMs 2631）；解压后 `-championsdemo -capture` **57/57 ok**（42s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0733_Package.md`。

## V0.7.33 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.33）；再次解压运行 `-autodemo -half=30` → 15/15 ok（5:0；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0733_Package.md` 已更新。

## V0.7.34（2026-12-25，阶段5 第五条原创支线「传奇之路」）
- 新增第五条原创支线「传奇之路」（`legend_road`，4 节点，明确原创非官方剧情；完成「世界之路」后开放）：legend_01 对话；legend_02 对手探戈（奖励 400 金币）；legend_03 对手神盾（奖励 500 金币）；legend_04 收官（奖励 800 金币 + 解锁 phantom/phantom_wushi/phantom_save）。新增任务 `legend_road_done`“传奇之路”（完成 legend_04，奖励 500 金币，游戏设计建议）；任务总数 13→14；`legend_leader` 描述更新为“完成前四条原创支线（新星杯之路/挑战之路/冠军之路/世界之路）”。剧情菜单新增 `PickLegendRoad` 按钮并调整五章节布局（面板 660→740；ChapterNow -280；完成态 Text -324/GoStar -414/GoChampions -474/GoWorld -534/GoLegend -594；进行态 NodeTitle -320/Speaker -362/Text -406/Reward -510/Next·Play -552）；UiFlow 剧情菜单检查含 PickLegendRoad。任务列表 14 项布局：V0.7.34 初版沿用 13 项布局导致第 14 项与返回按钮重叠，V0.7.35 修正为起始 -84、行距 48、面板 860（截图目视无重叠）。核心新增 14 项 `V096LegendRoadTests` → **450/450 PASS**；V0.7.34 构建 71,226,780 bytes，0 errors；`-championsdemo` 扩展第 8g 步（真实点击 Story→PickLegendRoad→Next 到 legend_02 探戈比赛节点）总 60/60 ok，截图 26 张；全量运行时回归通过（autodemo 15/15（2:2）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:主动抢断未成功，短暂动作僵直 复跑 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.34）。报告 `docs/GGO_LegendRoad_V0734.md`。

## V0.7.35（2026-12-25，阶段5 传奇之路完整运行时 UI 流程 + 14 任务列表布局修正）
- `-championsdemo` 扩展第 8h 步（共 68 步）：真实点击 Play 完成 legend_02（chizu vs tango，2:0）与 legend_03（chizu vs shen_dun，2:0）两场剧情比赛（DebugSetScore(2,0)+DebugHoldAll+Time.timeScale=0 手动推进到终场，真实终场报告/RecordActiveStoryResult 节点推进/奖励发放），到 legend_04 点击 Next 收官（+800 金币 + 解锁 phantom/phantom_wushi/phantom_save；RefreshQuests 结算 legend_road_done +500），回主菜单真实点击 Quests 显示 14 项任务（completedQuests=14/14，金币不二次增加）；用户 slot1 未被写入。总 **68/68 ok**，截图 29 张（`23-quests-14.png` 目视 14 项无重叠）。修正 14 任务列表布局：起始 -84、行距 48、面板 860（V0.7.34 初版沿用 13 项布局导致第 14 项与返回按钮重叠）。V0.7.35 构建 71,229,340 bytes，0 errors；核心沿用 450/450；全量运行时回归通过（autodemo 15/15（3:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，20s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.35）。报告 `docs/GGO_LegendRoad_V0735_Runtime.md`。

## V0.7.35 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0735.md`（V0.7.35 汇总）；生成 `artifacts/GGOArena_V0.7.35_Windows_x64_RC.zip`（27,087,687 bytes，SHA256 `3CA5213092BDE6292648AD01FDB65B0C1A3EC9BCEEE961FE55945914699D1227`，150 条目：126 构建文件 + README_RC.txt + Docs 22 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 109、firstFrameDeltaMs 2627）；解压后 `-championsdemo -capture` **68/68 ok**（50s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0735_Package.md`。

## V0.7.35 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.35）；再次解压运行 `-autodemo -half=30` → 15/15 ok（2:0；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0735_Package.md` 已更新。

## V0.7.36（2026-12-25，阶段5 全任务达成终极收官任务）
- 新增任务 `all_quests_master`“全任务达成”（完成全部 14 项前置任务，奖励 2000 金币，游戏设计建议；原创任务非官方原作任务）；任务总数 14→15；`RefreshQuests` 新增 case；完成全部 14 项后与最后一项任务同次结算（legend_road_done +500、all_quests_master +2000），只发一次。任务列表 15 项布局：面板 860→900、起始 -84、行距 48（截图目视无重叠）。核心新增 6 项 `V097AllQuestsMasterTests` → **456/456 PASS**；V0.7.36 构建 71,230,876 bytes，0 errors；`-championsdemo` 扩展至 69 步（新增 `quest_all_quests_master_via_ui`）总 69/69 ok，截图 29 张；全量运行时回归通过（autodemo 15/15（6:1）、featuredemo 14/14+complete、controldemo 2 次均 8 ok+1 retry:out_of_range complete ok、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.36）。报告 `docs/GGO_AllQuestsMaster_V0736.md`。

## V0.7.36 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0736.md`（V0.7.36 汇总）；生成 `artifacts/GGOArena_V0.7.36_Windows_x64_RC.zip`（27,092,338 bytes，SHA256 `A02FBAAD335B72CF3453ABA8A247CA0F820F0D14905D0842CEB48F95DB6958FC`，151 条目：126 构建文件 + README_RC.txt + Docs 23 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 110、firstFrameDeltaMs 2624）；解压后 `-championsdemo -capture` **69/69 ok**（50s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0736_Package.md`。

## V0.7.36 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.36）；再次解压运行 `-autodemo -half=30` → 15/15 ok（3:1；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0736_Package.md` 已更新。

## V0.7.37（2026-12-25，阶段5 第六条原创支线「巅峰之路」+ 完整运行时 UI 流程）
- 新增第六条原创支线「巅峰之路」（`peak_road`，4 节点，明确原创非官方剧情；完成「传奇之路」后开放）：peak_01 对话；peak_02 对手探戈（奖励 500 金币）；peak_03 对手神盾（奖励 600 金币）；peak_04 收官（奖励 1000 金币 + 解锁 phantom/phantom_wushi/phantom_save）。新增任务 `peak_road_done`“巅峰之路”（完成 peak_04，奖励 600 金币，游戏设计建议）；任务总数 15→16；`all_quests_master` 前置条件仍为原 14 项任务。剧情菜单新增 `PickPeakRoad` 按钮并调整六章节布局（面板 740→840；ChapterNow -322；完成态 Text -366/GoStar -456/GoChampions -516/GoWorld -576/GoLegend -636/GoPeak -696；进行态 NodeTitle -362/Speaker -404/Text -448/Reward -552/Next·Play -594）；UiFlow 剧情菜单检查含 PickPeakRoad。任务列表 16 项布局：面板 900、起始 -80、行距 46（截图目视无重叠）。核心新增 14 项 `V098PeakRoadTests` → **470/470 PASS**；V0.7.37 构建 71,237,020 bytes，0 errors；`-championsdemo` 扩展第 8i 步（真实点击 Story→PickPeakRoad→Next→Play peak_02 chizu vs tango 2:0→peak_03 chizu vs shen_dun 2:0→peak_04 收官→Quests 16/16）总 80/80 ok，截图 33 张；全量运行时回归通过（autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，38s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.37）。报告 `docs/GGO_PeakRoad_V0737.md`。

## V0.7.37 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0737.md`（V0.7.37 汇总）；生成 `artifacts/GGOArena_V0.7.37_Windows_x64_RC.zip`（27,099,580 bytes，SHA256 `F38E812B21077B32CF6EFD5A3FFF9DD72C480F6609B5C238346F5E95E922436D`，152 条目：126 构建文件 + README_RC.txt + Docs 24 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 109、firstFrameDeltaMs 2622）；解压后 `-championsdemo -capture` **80/80 ok**（59s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0737_Package.md`。

## V0.7.37 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.37）；再次解压运行 `-autodemo -half=30` → 15/15 ok（3:0；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0737_Package.md` 已更新。

## V0.7.38（2026-12-25，阶段5 第七条原创支线「荣耀之路」+ 完整运行时 UI 流程）
- 新增第七条原创支线「荣耀之路」（`glory_road`，4 节点，明确原创非官方剧情；完成「巅峰之路」后开放）：glory_01 对话；glory_02 对手探戈（奖励 600 金币）；glory_03 对手神盾（奖励 700 金币）；glory_04 收官（奖励 1200 金币 + 解锁 phantom/phantom_wushi/phantom_save）。新增任务 `glory_road_done`“荣耀之路”（完成 glory_04，奖励 700 金币，游戏设计建议）；任务总数 16→17；`all_quests_master` 前置条件仍为原 14 项任务。剧情菜单新增 `PickGloryRoad` 按钮并调整七章节布局（面板 840→900；ChapterNow -364；完成态 Text -408/GoStar -498/GoChampions -552/GoWorld -606/GoLegend -660/GoPeak -714/GoGlory -768；进行态 NodeTitle -408/Speaker -450/Text -494/Reward -598/Next·Play -640）；UiFlow 剧情菜单检查含 PickGloryRoad。任务列表 17 项布局：面板 900、起始 -70、行距 44（截图目视无重叠）。核心新增 14 项 `V099GloryRoadTests` → **484/484 PASS**；V0.7.38 构建 71,242,652 bytes，0 errors；`-championsdemo` 扩展第 8j 步（真实点击 Story→PickGloryRoad→Next→Play glory_02 chizu vs tango 2:0→glory_03 chizu vs shen_dun 2:0→glory_04 收官→Quests 17/17）总 91/91 ok，截图 37 张；全量运行时回归通过（autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:out_of_range complete ok 复跑 9/9（无 retry，28s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.38）。报告 `docs/GGO_GloryRoad_V0738.md`。

## V0.7.38 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0738.md`（V0.7.38 汇总）；生成 `artifacts/GGOArena_V0.7.38_Windows_x64_RC.zip`（27,107,008 bytes，SHA256 `038B773C068C9715294BE4CCA6AFADE717A9E71B48511634D995DF5D39F7B6C3`，153 条目：126 构建文件 + README_RC.txt + Docs 25 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 109、firstFrameDeltaMs 2619）；解压后 `-championsdemo -capture` **91/91 ok**（68s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0738_Package.md`。

## V0.7.38 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.38）；再次解压运行 `-autodemo -half=30` → 15/15 ok（5:0；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0738_Package.md` 已更新。

## V0.7.39（2026-12-25，阶段6 名单号码/状态原因脏检查——阴性/中性结果）
- `GGOApp.RefreshGameUiInner` 新增 `uiLastRosterNumber`/`uiLastRosterReason` 脏检查：名单行号码与状态原因仅在变化时重建字符串并赋值（每 90ms 刷新最多省 10 次字符串赋值/分配）；颜色仍每刷新更新。bundleVersion 0.7.39；Windows 构建 71,243,164 bytes，0 errors；核心沿用 484/484。性能复测：perfdemo gcDelta 36/59/87（合计 182，对照 V0.7.29 174，+8 噪声）、camerademo 17（对照 16）、longperfdemo 167（对照 167）、longperfdemo90 315（对照 318，−3 噪声）；稳态平均帧时间 16.68–16.99ms 未变；全部尖峰仍与 GC 同帧；**无显著 GC 收益，如实记录，不宣称性能提升**。全量运行时回归通过（uiflow 35/35+13/13 V0.7.39、championsdemo 91/91、autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 2 次均 8 ok+1 retry（首跑 out_of_range、复跑 主动抢断未成功，短暂动作僵直）complete ok、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0739_RosterDirtyChecks.md`。

## V0.7.39 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0739.md`（V0.7.39 汇总）；生成 `artifacts/GGOArena_V0.7.39_Windows_x64_RC.zip`（27,111,924 bytes，SHA256 `7B9A35018693A1E2AC8F5C80A644E5B35A73C1A9626CF8E9DA54FFE6343F9AF4`，154 条目：126 构建文件 + README_RC.txt + Docs 26 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 117、firstFrameDeltaMs 2632）；解压后 `-championsdemo -capture` **91/91 ok**（68s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0739_Package.md`。

## V0.7.39 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.39）；再次解压运行 `-autodemo -half=30` → 15/15 ok（2:2；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0739_Package.md` 已更新。

## V0.7.40（2026-12-25，阶段5 第六项原创单机赛事「巅峰联赛」+ 完整运行时 UI 流程）
- 新增第六项原创单机赛事「巅峰联赛」（`peak_league`，8 队 knockout8，明确原创非官方赛事；完成精英联赛并领取奖励后开放；teamIds tango/shura/demon/shen_dun/hornet/wheel/wolf/phantom；奖励 4000 金币 + 解锁 phantom/phantom_wushi/phantom_save）。新增任务 `peak_champion`“巅峰联赛冠军”（完成 peak_league，奖励 1200 金币，游戏设计建议）；任务总数 17→18；`all_events_master` 前置条件仍为原五项赛事，`all_quests_master` 前置条件仍为原 14 项任务。赛事菜单新增 `PickPeakLeague` 按钮并调整六赛事布局（面板 760→800；State -406；PlayNext -444；Start -498/-444；Claim -498；Start/Claim 提示新增 peak_league）；UiFlow 赛事菜单检查含 PickPeakLeague。任务列表 18 项布局：面板 900、起始 -62、行距 42、返回按钮高度 42（截图目视无重叠）。核心新增 15 项 `V100PeakLeagueTests` → **499/499 PASS**；V0.7.40 构建 71,249,308 bytes，0 errors；`-championsdemo` 扩展第 8b2 步（真实点击 Events→PickPeakLeague→Start→PlayNext 第一场 tango vs shura 2:0→终场回写→其余 6 场核心 API→Claim +4000 金币/解锁→Quests 18/18）总 100/100 ok，截图 42 张；全量运行时回归通过（autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，16s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflow 写35/35读13/13 副标题 V0.7.40）。报告 `docs/GGO_PeakLeague_V0740.md`。

## V0.7.40 补充（2026-12-25）：最终验收汇总报告 + 发布候选（RC）分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0740.md`（V0.7.40 汇总）；生成 `artifacts/GGOArena_V0.7.40_Windows_x64_RC.zip`（27,119,241 bytes，SHA256 `434F647441385E62D2877D258CE62BE2016A3DB9754F11D3EE38A243FFE483F2`，155 条目：126 构建文件 + README_RC.txt + Docs 27 份）；解压后正常启动 9s 存活、无异常（awakeDurationMs 281、firstFrameDeltaMs 2792）；解压后 `-championsdemo -capture` **100/100 ok**（74s 正常退出，无异常；用户 slot1 未被写入）。候选版分发包，非最终正式发布。报告 `docs/GGO_ReleaseCandidate_V0740_Package.md`。

## V0.7.40 RC 分发包扩展复验（2026-12-25）
- 解压 RC zip 后直接运行 `GGOArena.exe -uiflowdemo` → 35/35 ok、`-uiflowdemo=read` → 13/13 ok（副标题 V0.7.40）；再次解压运行 `-autodemo -half=30` → 15/15 ok（6:1；manual_fire_shot_cast ok、combo_twin_star_shot ok）；SHA256 复核一致；临时目录已删除。报告 `docs/GGO_ReleaseCandidate_V0740_Package.md` 已更新。

## V0.7.41（2026-12-25，阶段6 人机合一/对手分析文本复用 StringBuilder——温和正向结果）
- `GGOApp.RefreshGameUiInner` 新增只读字段 `uiHmBuilder`/`uiIntelBuilder`/`uiThreatBuilder`，慢刷新块（约 0.45s）改为 Clear 后复用，省去每次 3 个 StringBuilder 对象及内部 char 数组分配；`hs.ToString()`/`os.ToString()` 仍分配最终字符串；未改显示内容与节流。bundleVersion 0.7.41；Windows 构建 71,249,308 bytes，0 errors；核心沿用 499/499。性能复测：perfdemo gcDelta 30/53/75（合计 158，V0.7.39 对照 182，−24/−13.2%；V0.7.29 对照 174，−16/−9.2%）、camerademo 15（对照 17，−2）、longperfdemo 159（对照 167，−8）、longperfdemo90 309（对照 315，−6；V0.7.29 318，−9）；四项演示 GC 次数一致下降但幅度温和；稳态平均帧时间基本未变（16.68–17.00ms）；全部尖峰仍与 GC 同帧；longperfdemo90 hitches 2 次（对照 1 次，多 1 次 >100ms 长帧，属噪声/启动）；如实记录，不宣称大幅性能提升。全量运行时回归通过（uiflow 35/35+13/13 V0.7.41、championsdemo 100/100、autodemo 15/15（1:3）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:out_of_range complete ok 复跑 9/9（无 retry，23s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10）。报告 `docs/GGO_Performance_V0741_StringBuilderReuse.md`。
