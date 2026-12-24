# GGO Final Feature Acceptance（阶段7，当前 V0.7.0 候选）

| 功能 | 状态 | 证据 |
|---|---|---|
| 主菜单/新游戏/继续/单场/训练/赛事/剧情/任务/设置 | 已实现；UI 按钮驱动全流程验收（-uiflowdemo 写 35/35、读 13/13）通过；真人桌面鼠标点击仍未完成 | V0.7.2 构建；见下方 UI 按钮驱动验收 |
| 15 支球队选择/比赛 | 已验证 | 核心 302/302；多球队演示 8/8（V0.7.0 构建） |
| 统一存档/校验/备份/多存档/旧成长迁移/成长与熟练度持久化 | 已验证 | 核心测试；真实退出重启 2/2；V0.7.2 UI 写阶段后 restore slot1 原值与读阶段还原验证 |
| 新星杯 4 队淘汰赛/群星挑战杯 8 队淘汰赛/结果自动回写/奖励 | 已验证（核心+入口） | 端到端 6/6（V0.7.0 构建）；赛事测试 |
| 原创支线「新星杯之路」「挑战之路」/按章节进度/6 项任务/解锁 | 已验证（核心+菜单） | 剧情/任务测试；剧情比赛自动回写 |
| 技能/组合/人机合一/战阵/成长 | 部分 | 96 技能/30 阵型/25 战阵（赤足 9 + 新队 16）；熟练度影响真实数值（专项 12/12）；新队战阵专项 24/24；部分技能 EffectPendingVerification |
| 音频/性能/特效池 | 部分 | 混音/BGM/声部池/性能采样/多场连续/Flare 池/镜头切换/2×45s/2×90s；正式性能验收待补 |
| 操作说明/配置说明/存档位置说明/发布说明 | 已提供（候选版 V0.7.0） | GGO_Player_Manual.md、GGO_Configuration_Guide.md、GGO_Save_Location.md、GGO_Release_Notes.md |
| 正式发布验收 | 未完成（剩真人桌面点击/签字） | 见 GGO_Final_Release_Checklist.md；UI 按钮驱动验收已通过 |

## V0.7.2 阶段7 UI 按钮驱动全流程验收报告（-uiflowdemo / -uiflowdemo=read，V0.7.2 构建）
> 说明：本验收用程序在运行中的构建里查找活跃 UI 按钮并调用其真实 `Button.onClick`（含界面校验、状态切换、存档写入），写/读分两个真实进程；它不是真人桌面鼠标操作，人工桌面点击签字仍保留在发布清单。

### 写阶段 35/35 ok（`artifacts/unity-uiflow-write.log`，约 81s）
| 分类 | 步骤（均 ok） |
|---|---|
| 主菜单 | 9 入口可见 + 副标题显示 `V0.7.2`；点「开始新游戏」→创建 slot1、进入部署 |
| 球队选择 | 点我方选择覆盖层 → 森巴队卡可见 → 卡上 Pick → 森巴 5 首发/阵型 samba_siege 生效 |
| 球员/首发 | 点守门员战卡 → 资料面板显示；`ToggleBox` 卸下→装回，5 人且门将仍在 |
| 配置 | 点阵型 samba_flow；点领队高迅；点时长 2×30s；战箱库打开/关闭 |
| 开赛 | 点 StartMatch → `samba vs baiyasi`，领队高迅，进入比赛 |
| 教练指令 | 点 `Cmd_shoot` 全队射门指令 → 真实 command 事件（修复空引用缺陷后）；个人指令面板开/关；阵型按钮；点 AllAttack 战术→点 Standard 恢复；暂停→继续 |
| 接管 | 点 TakeoverBtn → 接管；W/Shift 移动冲刺（真实位移 0.314m、体能消耗）；盘带（主动盘带提速护球）；传球给无极 1.1m；蓄力 85% 射门（目标 z=-0.13m）；点按钮释放控制权 |
| 绝招 | 经名单行点选持球者 + NextSkill + CastSkillMain2 → UI 驱动真实 skillCast 事件 |
| 中场/终场 | 中场覆盖层显示 → 点开始下半场（half=2）→ 终场报告显示（含 Again/ExportJson 按钮）→ 点导出 JSON → 点返回部署 |
| 结算/存档 | 玩家档案`matches=1`、胜平负与 match 数一致、进球/失球一致；10 名球员有成长日志；球队档案 samba:1、baiyasi:1；终场写入统一存档 |
### 读阶段 13/13 ok（`artifacts/unity-uiflow-read.log`，独立进程，约 9s）
- 主菜单显示 V0.7.2；读取写阶段进度副本：`matches=1`、W/D/L=1/0/0（与写阶段该次一致）、GF/GA、球队档案 samba=1/all=2、成长 entries=79（10 名成长球员值恢复、applied=79）。
- 设置/赛事/剧情/任务/档案五个菜单：打开→按钮可见→返回主菜单全部 ok；点「继续游戏」→进入部署（`click_continue ok`）。
- 写阶段把测试进度复制到独立槽供读阶段，并还原用户 slot1 备份（验证：演示/验收后 slot1 玩家「领队」，matches=0、金币 100、仅解锁探戈任务、档案 2 条）。
### 同名构建上的其它回归（V0.7.2，71,131,232 bytes，0 errors）
- 核心测试 **306/306**（新增 V0.7.2 回归 5 项：全队指令空引用、指定球员同步率、非搭档不加同步、RecordMatch 写入档案+任务）。
- `-autodemo` 15/15（组合绝招步骤加等待硬直后稳定）；`-featuredemo` 14/14+complete；`-controldemo` 9/9（主动抢断成功）；`-namedemo` 8/8；`-teamdemo` 8/8；`-e2edemo` 6/6；真实 `-e2erestart=write/read` 2/2（两次进程退出，GGO_GROWTH loaded entries=79、退出 saved player count=17）。正常启动主菜单 8 秒无异常。
### 本轮发现并修复的缺陷
1. **全队指令空引用**：`IssueCommand(0,null,Shoot)` → `GGOHumanMachineSystem.AddSync(null,1.5f)` 用 null 作为 Dictionary key 抛 `ArgumentNullException`（此前被 UI 吞掉）→ AddSync 对空 id 直接返回；新增核心回归测试（306/306 通过）。
2. **正常游玩终场不写玩家档案/任务**：原终场只写赛事/剧情/球队档案/成长，从未调 `GGOSaveSystem.RecordMatch` → 新增 `RecordActiveProfileResult()` 在终场写场次/胜平负/进失球/时长并 RefreshQuests（首胜/累计 3 球任务可解锁）；UI 实测通过。
3. **脚本化演示污染真实存档**：`-autodemo`/`-controldemo` 等演示结束时把演示比赛写进 slot1 的档案/任务/球队档案（实测 UI 验收前的 slot1 被改为 matches=1、任务 3 项）→ 终场记录加 `ScriptedDemoActive` 门控（仅 `-uiflowdemo` 允许写）；复跑 controldemo/autodemo 后 slot1 保持 matches=0、金币 100、仅 unlock_tango 任务；本轮临时写入已从备份还原。
4. **auto 演示偶发失败**：组合绝招 `twin_star_shot` 在上一步动作硬直未结束时释放偶发 `fail:动作硬直中` → 演示 step 加最多 2.5s 等待真实 actionLock/球权（不绕过校验）→ 复跑 15/15。
### V0.7.3 阶段4 曲坠弹地射球真实弹道（2026-12-25）\n- 状态 Implemented；真实实现飞行额外下坠、首次触地水平衰减、一次性侧向偏折、首次触地垂直弹跳缩放，仅该技能射门生效；实测特殊事件唯一。\n- 验证：专项 GGO_V073 `artifacts/unity-v073-curvedrop.log` **11/11 PASS**；核心 **312/312**；V0.7.3 构建 `-curvedropdemo` **9/9 ok**；其余演示回归全过且未写用户存档。详见 `docs/GGO_CurveDropBounceShot_V073.md`。\n- 参数为游戏设计建议（非官方）；动画逐帧表现仍待核对；剩余 EffectPendingVerification 技能 11 项。\n\n### V0.7.4 阶段4 第二批技能真实效果（2026-12-25）
- **极地急转** Implemented：高速带球中向空当侧 ±120° 瞬间变向真实改写速度矢量（vel (1.2,0)→(-0.750,-1.299)），1.8s 内速度×1.25/抗抢断 0.25/转向+95，到期恢复。
- **全弯月扫堂 / 弯月扫堂腿** Implemented：自动抢断频次 ×1.60 / ×1.40，拦截触及半径 +0.240m / +0.146m，拦截接球概率 0.232→0.309 / →0.280，抢断范围 +0.192 / +0.160，抢断成功 +0.300 / +0.250，甩球击退增强。
- **狙击轨迹** Implemented：队友 3.0s 射门精度 +16（进入 ExecuteShot σ 项）、`sniperTrajectory`/`sniperAssist` 事件；受辅助首脚横向误差 −0.011 vs 对照 −0.086。
- **熔岩封阻 / 铁甲流星锤**：核验既有真实消费链（Block 前摇→TryBlockShots 真实封阻/反击窗口；双人组合同步 85/0.6s 前摇/力量×1.8/失败失衡）后升 Implemented，进入可用绝招列表。
- 核心 **326/326 PASS**（新增 14 项 V0.7.4）；BuildAll OK；V0.7.4 构建（71,146,744 bytes，0 errors）全部演示回归通过；用户存档未被写入。详见 `docs/GGO_SkillEffects_V074.md`。
- 剩余 `EffectPendingVerification` **5 项**：剑道连击波、火狮爪阵、三人蜂群迭影射球、复制术、复刻术（如实保留，未虚报）。

### V0.7.5 阶段4 第三批技能真实效果（2026-12-25）
- **剑道连击波/火狮爪阵/三人蜂群迭影射球** Implemented：高弧线（自定义 launchVY + 水平缩放 + 额外重力进入 StepBall）；真实后续波只在门将脱手扑出或封阻改变方向时触发（最多 1/1/2 波，间隔 0.18/0.20/0.14s），门将抱住/进球/开球/被控即取消；逐波由原射手门前重新起脚并进入正常判定（非直接加分）。核心实测：剑道轨迹顶点 0.812m（越门框下坠）；火狮爪阵前摇后 vy≈4.39、汉雷远离拒绝组合；蜂群 vy≈0.80、follow=2。
- **复制术/复刻术** Implemented：观察范围内对手最近真实释放的射门/盘带招式（1.8m×AiDistanceScale≈4.5m，12s 有效，一次复刻，模仿威力 0.8，复刻冷却 5s）；玩家底栏“复刻 (K)”按钮 + AI 概率复用；实测学习 fire_shot / cobra_dribble，复刻 cobra_shot power=1.040 真实出脚、再次复刻被拒。原盘带强化保留。
- 技能库 96 项全部 Implemented；EffectPendingVerification=0；核心 **345/345**；V0.7.5 构建（71,160,240 bytes，0 errors）全部演示与 UI 流程回归通过，slot1 未被写入。详见 `docs/GGO_SkillEffects_V075.md`。

### V0.7.6 阶段4 运行时演示与 UI 实测（2026-12-25）
- **`-combodemo` 8/8 ok**：飞鸟队真实部署/开赛，真实底栏按钮释放剑道连击波（skillCast 0→1）；出脚时后续波排队 queueAtLaunch=1/total=1；轨迹最高 **0.811m**（门框 0.5m）、最大垂直速度 4.30m/s；真实判定下本场 **1:0**，门将未触碰 → 后续波按规则取消（无凭空追加攻门）。
- **`-learnedsdemo` 10/10 ok**：修罗门真实部署/开赛；对手眼镜蛇真实释放 cobra_shot；真实底栏按钮释放复制术 → `learnedSkillId=cobra_shot`、来源 baiyasi_cobra、有效至 13629ms、`skillLearned` 事件；约 0.45s 后底栏“复刻”按钮就绪（label=`复刻:魔蛇射球 (K)`、interactable=True）；**真实点击 `ReuseLearned` 按钮** → `skillReused` 0→1、ActiveShot.skillId=cobra_shot、**power=1.040**、记录消耗；按钮随后 label=`复刻 (K)`、interactable=False。
- 修复 UI 缺陷：复制术/复刻术长说明从 `sourceStatus` 移入 `verificationNote`，解决 1600×900 技能卡文字溢出压住“释放选中绝招（R）”按钮的问题（截图确认）。
- 核心 **345/345**；V0.7.6 构建（71,170,456 bytes，0 errors）全部演示与 UI 流程回归通过；slot1 未被写入。详见 `docs/GGO_SkillEffects_V076_Runtime.md`。

### V0.7.7 阶段4 运行时补证：门将脱手 → 第二波（2026-12-25）
- **`-combodropdemo` 9/9 ok**：Time.timeScale=0 手动确定性推进，逐 seed 重开真实比赛（飞鸟 vs 柏亚斯，autoSkills=false，DebugHoldAll，门将默认站位），engine.CastSkill 真实释放剑道连击波。多数 seed 门将未触碰/未进球→无 comboWave；**seed 20260817 save=True hold=True → wave=False pending=0（抱住即取消）**；**seed 20260866 save=True drop=True hold=False → wave=True waveCount=1，saveTick=162、waveTick=184，间隔 22 ticks≈0.18s，comboWaveEvents=1、skillLaunchEvents=1、wavesDone=1、pending=0、比分 0:0**。首次在真实构建运行时实证“脱手→第二波 / 抱住→取消”正反两例。
- **`-autodemo` 稳定性修复**：V0.7.7 构建上曾连续两次 `combo_twin_star_shot => fail:动作硬直中`（固定等 0.12s 检查 ActiveShot，而组合绝招有前摇）；改为等待真实 ActiveShot 出现（最多 0.9s，不绕过校验）后，最终构建连续两次 **15/15 ok**（5:0 与 2:1）。
- 核心 **345/345**；V0.7.7 构建（71,174,552 bytes，0 errors）combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15×2、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.7）；slot1 未被写入。详见 `docs/GGO_SkillEffects_V077_DropFollowUp.md`。

### V0.7.7 阶段6 性能复测与阶段4 平衡两 seed 复测（2026-12-25）
- **性能（V0.7.7 构建）**：`-perfdemo` 3 场连续 2×5s avgMs 16.73/16.72/16.71、maxMs 3482.49、peakMem 12.1/16.5/17.1MB；`-camerademo`（每 0.5s 切镜头×12）avgMs 25.25、maxMs 3490.36；`-longperfdemo` 2×45s avgMs 16.75、gcDelta 192、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.76、gcDelta 382、peakMem 11.6MB；4 项全部 complete ok。常规/长时对局平均≈16.7ms（60fps）；镜头频繁切换 25.25ms（≈40fps）为已知较重负载未优化；maxMs≈3.5s 为启动/首帧加载峰值（未剔除首帧），如实保留。详见 `docs/GGO_Performance_V077_Acceptance.md`。
- **平衡（15s 全战阵 × 两 seed = 840 场，只测量未调参）**：tango 232、shura 198、demon 177、samba 174、lions 174、shen_dun 172、chizu 154、hornet 153、doha 146、wheel 128、flying_bird 120、wolf 119、yiqing 106、baiyasi 84、phantom 59。wheel 164→128（绝招 0→192，AI 开始释放复刻术；射正 532→489）为下一轮优先 A/B 项；shura 182→198（射正 574→622）；doha 组合 0→35、hornet 组合 0→69。详见 `docs/GGO_Balance_V077_TwoSeed.md`。

### V0.7.8 阶段4 平衡 A/B 与 AI 复制规则落地（2026-12-25）
- 三臂 A/B（15s 全战阵 × 两 seed，每臂 840 场）：on（V0.7.7 原行为）/ off（AI 跳过复制+自动复刻）/ purposeful（V0.7.8 新规则：AI 仅在尚未学会任何招式且确有可观察对手进攻招式时才主动释放复制术/复刻术）。两 seed 合并积分 purposeful/on/off：wheel **157/128/161**（绝招 67/192/0，射正 459/489）、shura **178/198/191**（射正 548/622）、hornet 163/153/162、doha 147/146/148、tango 233/232/232、phantom 55/59/56；合计 2207/2196/2218。
- 结论：wheel 下滑与 AI 释放 `wheel_copy_technique` 强相关（purposeful 相对 on +29、接近 off −4）；shura 在 purposeful 下降 20 分（其复制术同时是强力盘带技，限制释放后盘带收益减少；off 191 说明 198 可能含 RNG 偏高）；整体三臂 ±1% 属小样本/RNG 量级。落地 purposeful 规则为 V0.7.8 默认 AI 行为；**未改任何技能数值/概率**；shura 盘带收益权衡列为下一轮 A/B 项。详见 `docs/GGO_Balance_V078_AiCopyAB.md`。
- 核心新增 4 项 `V078AiCopyRuleTests` → **349/349 PASS**；V0.7.8 构建（71,175,068 bytes，0 errors）combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15（3:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.8）；slot1 未被写入。

### V0.7.9 阶段4 阴性 A/B（2026-12-25，已回退，不改变当前行为）
- 尝试“已学会后把复制术/复刻术当盘带技释放的概率缩放”（0.35 两 seed 840 场、1.0 单 seed 420 场）：结果与 V0.7.8 purposeful 基线 **SHA256 完全相同**（逐字节一致），该分支在自动对局中从未触发（学会后 `learnedSkillId` 很快被 `LearnedReuse` 消耗清空）。临时改动已全部回退，当前代码/构建仍为 V0.7.8（71,175,068 bytes）；未改任何技能数值。详见 `docs/GGO_Balance_V079_CopyDribbleScale.md`。

### V0.7.8 30s 半场两 seed 平衡复测（2026-12-25，全战阵 840 场，只测量未调参）
- 30s 两 seed 合并积分（PPG）：tango 266（2.375）、shen_dun 204（1.821）、demon 199（1.777）、lions 199（1.777）、shura 181（1.616）、samba 175（1.562）、chizu 164（1.188）、hornet 163（1.455）、wheel 156（1.393）、doha 149（1.330）、wolf 132（1.179）、yiqing 125（1.116）、flying_bird 122（1.089）、baiyasi 57（0.663）、phantom 38（0.339）。
- 对比旧 30s 单 seed 基线 PPG：wheel 1.571→1.393（−0.179，仍略低但远没有 15s on 臂 PPG 1.143 严重）、shura 1.732→1.616（−0.116；15s 的 198 分/1.768 明显偏高，V0.7.8 shura −20 更可能是短样本/RNG 波动）、tango 2.25→2.375、lions 1.25→1.777、shen_dun 1.714→1.821、baiyasi 0.395→0.663、phantom 0.357→0.339。
- 15s 与 30s 排序差异明显（shen_dun 第7→第2、lions 第5→并列第3、demon 第2→并列第3、baiyasi PPG 0.965→0.663），短半场两 seed 噪声大，不宜据此精细调参；未调任何数值，结合 V0.7.9 阴性结果暂不再对复制术调参，建议后续以 30s/更多 seed 为平衡判断基准。详见 `docs/GGO_Balance_V078_30s_TwoSeed.md`。

### V0.7.9 阶段6 稳态帧时间指标与复测（2026-12-25）
- `GGOPerformanceMonitor` 新增 `steadyAverageMs/steadyMaxMs/steadySamples/hitchCount`（自上次 Reset 起仅统计 `frameMs<=100ms` 的帧；>100ms 计为 hitch；原始 avgMs/maxMs/samples 保留）；`GGOApp` 5 处性能日志追加稳态字段；核心新增 3 项断言 → **352/352 PASS**（`artifacts/unity-tests-v079b.log`）。V0.7.9 构建 71,176,092 bytes，0 errors。
- V0.7.9 构建复测：`-perfdemo` 3 场 avgMs 16.73/16.72/16.70、steadyAvgMs **16.82/16.78/16.77**、steadyMaxMs 80.19、steadySamples 770/1396/2019、hitches 2/2/2、peakMem 11.9/16.4/16.4MB；`-camerademo`（每 0.5s 切镜头×12）avgMs 25.36、maxMs 3545.59、samples 423、**steadyAvgMs 17.02**、steadyMaxMs 94.81、steadySamples 422、hitches 1、peakMem 11.4MB；`-longperfdemo` 2×45s avgMs 16.78、steadyAvgMs **16.70**、steadyMaxMs 90.41、steadySamples 6313、hitches 1、gcDelta 198、peakMem 11.5MB；`-longperfdemo90` 2×90s avgMs 16.79、steadyAvgMs **16.69**、steadyMaxMs 88.21、steadySamples 12333、hitches 1、gcDelta 372、peakMem 11.5MB；全部 complete ok。
- 关键更正：此前 V0.7.7 的 `-camerademo` avgMs 25.25（≈40fps）主要是启动/首帧长帧（≈3.5s）被较短采样窗口（423 帧）摊薄所致；**镜头切换稳态平均帧时间 17.02ms（≈59fps）**，相对常规对局仅 +0.2–0.3ms，并非持续重负载。启动/首帧约 3.5s 长帧仍存在（未优化，列为残余观察项）；对局中稳态最大帧 80–95ms 偶发尖峰；长时对局 gcDelta 198/372 未优化。详见 `docs/GGO_Performance_V079_SteadyState.md`。
- V0.7.9 构建运行时回归：combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15（4:0）、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.9）；slot1 未被写入。

### V0.7.10 阶段6 启动/首帧耗时定位与全量回归（2026-12-25）
- 仅新增启动耗时日志（`GGO_STARTUP` + 9 个 `GGO_STARTUP_PHASE`），未改行为/数值；bundleVersion **0.7.10**，Windows 构建 **71,177,628 bytes，0 errors**；核心沿用 **352/352**。
- 启动拆解（正常启动/perfdemo/camerademo 三次一致）：引擎初始化→Awake 开始 **≈2.01s**；Awake 自身 **≈0.97s**，其中 **buildView≈0.82s**（占 Awake 85%、首帧约 24%），其余 uiKit 38ms、buildSetup 54ms、ensureMusic 14ms、loadGrowth 14ms、db 8ms、canvas 5ms、save 3ms、menu 2ms；Awake 结束→首次 Update ≈0.51s；首次 Update 实时 ≈3.49s；首帧 delta（监控 maxMs）≈3.48s。结论：首帧≈3.48s = 引擎初始化≈2.01s（58%）+ Awake≈0.97s（28%）+ 场景启动/首帧准备≈0.51s（15%）；即使 Awake 全优化首帧也只能降到≈2.5s；`buildView` 延迟/分帧构建为下一轮优先项（本轮未实施）。正常启动 9s 后进程存活、主菜单正常、无异常日志。详见 `docs/GGO_Startup_V0710_Breakdown.md`。
- V0.7.10 构建全量运行时回归：autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.10）；perfdemo 3 场 avgMs 16.76/16.71/16.68、steadyAvgMs 16.91/16.83/16.79、steadyMaxMs 84.76、hitches 1/1/1、gcDelta 34/64/96、peakMem 11.5/16.4/16.5MB；camerademo avgMs 25.16、maxMs 3473.01、samples 423、steadyAvgMs 16.99、steadyMaxMs 86.27、hitches 1、gcDelta 17、peakMem 11.5MB；均 complete ok；slot1 未被写入。

### V0.7.11 阶段6 启动优化：3D 视图延迟构建（2026-12-25）
- `EnsureView()` 延迟构建 GGOView（主菜单不预构建；进入部署 `BuildSetup` 或 `StartMatch` 时按需构建一次）；`Awake` 仅演示/自动化模式预构建部署 UI，正常启动与 `-uiflowdemo` 先显示主菜单。bundleVersion **0.7.11**，Windows 构建 **71,178,140 bytes，0 errors**；核心沿用 **352/352**。
- 实测：正常启动首帧 **3481ms→2817ms（−664ms，约 −19%）**、Awake 967ms→290ms（uiKit 194、db 13、loadGrowth 19、buildCanvas 8、buildViewDeferred 0、loadSlot1Audio 2、ensureMusic 17、buildSetup 0 deferred=True、showMainMenu 29）；`-uiflowdemo` 延迟路径首帧 **2628ms（−853ms，约 −24%）**、Awake 112ms，写 35/35 读 13/13 通过（副标题 V0.7.11）。演示模式仍预构建（perfdemo buildSetup 872ms deferred=False、firstFrameDelta 3472；camerademo 870ms、3467）。
- 说明：`GGOView.Build`≈0.82s 只是延迟到首次进入部署/比赛时一次性发生，并未消除；主菜单阶段不再渲染 3D 球场背景（仅 UI 暗色遮罩），进入部署后正常显示；演示模式首帧仍≈3.47s（有意保留既有演示时序）。详见 `docs/GGO_Startup_V0711_LazyView.md`。
- V0.7.11 构建全量运行时回归：autodemo 15/15（7:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13；perfdemo 3 场 avgMs 16.72/16.70/16.72、steadyAvgMs 16.89/16.80/16.77、steadyMaxMs 86.05、hitches 1/1/1、gcDelta 39/71/103、peakMem 12.0/16.4/16.4MB；camerademo avgMs 25.16、maxMs 3467.34、samples 422、steadyAvgMs 16.99、steadyMaxMs 86.46、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok；slot1 未被写入。

### V0.7.12 阶段6 启动优化（二）：草皮贴图生成（2026-12-25）
- `GGOView.Build` 子阶段计时定位 **pitch 783ms**（`MakePitchTexture(1024,640)` 对 655,360 像素逐像素 PerlinNoise + 约 20 次 SegDist，含 12 次禁区/球门区线段）；优化：① 禁区/球门区线段按像素区域早退（0.08m 余量 > 线宽/2+0.012 描边范围）；② 贴图 1024×640→768×480（像素数 56%，RGBA32 内存 2.6MB→1.47MB）。bundleVersion **0.7.12**，Windows 构建 **71,179,164 bytes，0 errors**；核心沿用 **352/352**。
- 实测：pitch **174ms（uiflowdemo 延迟路径）/178ms（perfdemo、teamdemo）**，GGOView.Build 合计 **≈803→≈194ms（−约 609ms，约 −76%）**；teamdemo 截图（`artifacts/unity-team-shots/06-match-samba-vs-lions.png`）目视草皮条纹、边线/中线、中圈、禁区、球门区、点球点、角球弧均正常清晰。
- 启动：正常启动首帧 **2629ms**（awakeDuration 116ms）；`-uiflowdemo` 延迟路径 **2623ms**（awakeDuration 111ms，写 35/35 读 13/13）；演示模式也受益：perfdemo **3472→2862ms**、camerademo **3467→2857ms**（Awake 961/958→350/351ms）。首次进入部署/比赛的一次性视图构建卡顿从 ≈0.82s 降到 ≈0.19s（未消除）。详见 `docs/GGO_Startup_V0712_PitchTexture.md`。
- V0.7.12 构建全量运行时回归：autodemo 15/15（3:1）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8（截图 11 张）、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.12）；perfdemo 3 场 avgMs 16.72/16.70/16.71、steadyAvgMs 16.88/16.79/16.76、steadyMaxMs 85.88、hitches 1/1/1、gcDelta 39/66/98、peakMem 12.0/16.1/16.4MB；camerademo avgMs 23.71、maxMs 2856.85、samples 423、steadyAvgMs 16.99、steadyMaxMs 89.74、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok；slot1 未被写入。

### V0.7.13 阶段5 内容扩展：第三项原创单机赛事“冠军联赛杯”（2026-12-25）
- `GGOEventSystem.BuildEvents` 新增 `champions_cup` 冠军联赛杯：format `knockout8`（复用既有 8 队淘汰赛状态机，7 场），8 队 tango/demon/shen_dun/hornet/wheel/wolf/yiqing/flying_bird；rewardCoins **1200**（游戏设计建议）、rewardTeamId `demon`、rewardPlayerId `demon_heidi`（黑帝）、rewardSkillId `demon_dragon_shot`（鬼龙卷射球）；unlockCondition“完成群星挑战杯并领取奖励后开放”；description 明确“原创单机赛事（非官方原作赛事）”。门控：`StartEvent` 对 champions_cup 要求 `completedEventIds.Contains("challenge_cup")`（ClaimRewards 时写入）。赛程：1/4 决赛 探戈vs恶魔之名、神盾vs大黄蜂、飞轮vs军狼、一清vs飞鸟 → 半决赛 2 场 → 决赛 1 场 → 冠军；平局不推进、已赛场次不可重复记录、奖励不可重复领取。
- 赛事菜单 UI（`GGOApp.ShowEventMenu`）：新增按钮 `PickChampions`（y=-244；未解锁灰显并提示“需先完成群星挑战杯并领取奖励”；已解锁高亮“切换：冠军联赛杯（8 队）”，点击 selectedEventId="champions_cup" 并重建菜单）；为容纳第三入口，State -250→-296、PlayNext -292→-338、Start（有下一场 -352→-398 / 否则 -292→-338）、Claim -352→-398；Start 失败提示新增冠军联赛杯分支；Claim 成功提示新增“已领取：1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁”；`GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickChampions")`。
- 核心新增 `V086ChampionsCupTests` 12 项（配置/门控/新存档与仅新星杯均不能开始/开始生成 4 场 1/4 决赛/四场后生成半决赛/重复记录拒绝/半决赛后生成决赛/决赛冠军完成/奖励 1200 金币+解锁+完成记录/不可重复领取/存档恢复/RecordMatchResult 自动回写）→ 核心 **364/364 PASS**（`artifacts/unity-tests-v0713b.log`）。bundleVersion **0.7.13**，Windows 构建 **71,180,188 bytes，0 errors**。
- V0.7.13 构建运行时回归：autodemo 15/15（5:1）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:out_of_range（抢断距离窗口抖动）复跑 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.13；赛事菜单检查含 PickChampions）；slot1 未被写入。详见 `docs/GGO_ChampionsCup_V0713.md`。
- 局限：冠军联赛杯为原创单机赛事（非官方原作赛事），名称/参赛队/奖励数值为游戏设计建议；尚未做冠军联赛杯运行时 UI 全流程演示（点击 PickChampions→Start→PlayNext→真实比赛→终场回写→Claim），列为下一轮候选；未新增冠军联赛杯专属任务/剧情节点。

### V0.7.14 阶段5 运行时演示：冠军联赛杯 UI 全流程（2026-12-25）
- 新增 `-championsdemo`（`GGOAppChampionsDemo.cs`，纳入 demoLike/ScriptedDemoActive；终场回写条件 `!ScriptedDemoActive || uiFlowDemo || championsDemo`）。存档隔离：`GGOSaveSystem.RootOverride = Application.persistentDataPath/champions_demo_<guid>`（临时子目录，结束恢复并删除）。真实 UI 点击：Events → PickChampions（锁定态标签“冠军联赛杯：完成群星挑战杯后开放”，点击只提示、selectedEventId 仍 rookie_cup）→ Back；临时存档核心 API 准备前置进度（完成并领取 rookie_cup + challenge_cup，coins=1300）→ 再次 Events → PickChampions 已解锁（标签“切换：冠军联赛杯（8 队）”）→ 点击选中 selectedEventId=champions_cup → Start（activeEvent champions_cup/QuarterFinal/4 场）→ PlayNext 启动真实比赛 tango vs demon（half=30）→ 为确定性 DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→真实 Update 终场回写（fixture[0] played=True 2:0、stage=QuarterFinal、fixtures=4）并显示报告 → 其余 6 场用 GGOEventSystem.RecordResult 核心 API 完成（stage=Completed、champion=tango、fixtures=7）→ 回主菜单 Events → Claim 按钮可见 → 点击领取（coins 2200→3400，+1200；rewardsClaimed=True；completed=rookie_cup,challenge_cup,champions_cup；解锁 demon/demon_heidi/demon_dragon_shot 校验通过）→ 恢复 RootOverride 后用户真实 slot1 仍为 领队/matches=0/coins=100（未被写入）。实测 **14/14 ok**（`artifacts/unity-v0714-championsdemo.log`、`unity-player-championsdemo-v0714.log`；截图 5 张 `artifacts/unity-champions-shots/`；目视 `02-events-unlocked.png` 三按钮纵向排列无重叠、标题/描述/参赛队/开始按钮正常；临时目录已删除无残留）。
- 说明：第一场比分为 DebugSetScore(2,0) 演示设定（非 AI 实战结果）；其余 6 场用核心 API 完成（混合路径，非 7 场全部运行时逐场点击）；`%TEMP%` 路径在本机 Save 被拒绝，故临时根目录改用 persistentDataPath 子目录。bundleVersion **0.7.14**，Windows 构建 **71,187,868 bytes，0 errors**；核心沿用 **364/364**（未改核心逻辑）。
- V0.7.14 构建全量运行时回归：championsdemo 14/14、autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:持球时无法主动抢断（时机抖动）复跑 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.14；赛事菜单检查含 PickChampions）；slot1 未被写入。详见 `docs/GGO_ChampionsCup_V0714_Runtime.md`。

### V0.7.15 阶段5 内容扩展：冠军联赛杯任务“冠军联赛杯冠军”（2026-12-25）
- `GGOStorySystem.BuildQuests` 新增 `champions_champion`（title 冠军联赛杯冠军、description 完成冠军联赛杯赛事、condition `completedEventIds contains champions_cup`、rewardCoins **500** 游戏设计建议）；`RefreshQuests` 新增 `case "champions_champion": done = data.profile.completedEventIds.Contains("champions_cup"); break;`；任务总数 6→7，既有 6 项不变。`GGOApp.ShowQuestMenu` 面板高度 700→780（7 项按 86px 行距排列，原 700 会与返回按钮重叠；标题/信息/行距/返回按钮位置不变）。
- 核心：`V086ChampionsCupTests` 新增 1 项“V0.7.15 新任务：冠军联赛杯冠军（完成 champions_cup，奖励 500 金币，只发一次；任务总数 7）” PASS（`newly=champions_champion coins=3300->3800 again=0 total=7`）；`V06ChallengeCupTests` 任务总数断言 `Quests.Count == 6`→`== 7`；核心 **365/365 PASS**（`artifacts/unity-tests-v0715.log`）。
- 运行时演示扩展：`-championsdemo` 新增第 8b 步（Claim 后 Back→主菜单→真实点击 Quests→任务列表显示 7 个任务并结算冠军联赛杯冠军任务 +500 金币）：`quest_champions_champion_via_ui => ok :: open=True questUi=True coins=3400->3900 completedQuests=5/7 hasChampionsQuest=True`；总 **15/15 ok**（`artifacts/unity-v0715-championsdemo.log`、`unity-player-championsdemo-v0715.log`；截图 6 张 `artifacts/unity-champions-shots/`；目视 `06-quests.png`：标题“任务列表 / 成就”、信息“已完成 5/7 · 金币 3900”、7 项任务全部显示、最后一项“冠军联赛杯冠军 ✓ 已完成 · 完成冠军联赛杯赛事 · 奖励 500 金币”、返回按钮无遮挡）。说明：`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0715-championsdemo.log`。
- bundleVersion **0.7.15**，Windows 构建 **71,189,404 bytes，0 errors**。V0.7.15 构建全量运行时回归：championsdemo 15/15、autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:主动抢断未成功，短暂动作僵直（时机抖动）复跑 9/9（无 retry，47s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.15；赛事菜单检查含 PickChampions）；slot1 未被写入；无 champions_demo_* 残留目录。详见 `docs/GGO_ChampionsQuest_V0715.md`。
- 局限：冠军联赛杯任务为原创单机赛事配套任务（非官方原作任务），奖励 500 金币为游戏设计建议；任务结算时机为打开任务列表/终场等既有 RefreshQuests 调用点（Claim 后不立即弹提示）；未新增冠军联赛杯专属剧情节点；其余局限同 V0.7.13/V0.7.14 报告。

### V0.7.16 阶段5 内容扩展：第三条原创支线「冠军之路」（2026-12-25）
- `GGOStorySystem`：新增 `ChampionsRoadChapterId="champions_road"`、`ChampionsRoadNodes=BuildChampionsRoadNodes()`（4 节点，全部 isOriginalSideStory=true）：champions_01 启程·冠军之路（对话，高迅）；champions_02 强攻考验·探戈（对手 tango，奖励 200 金币）；champions_03 铁壁考验·神盾（对手 shen_dun，奖励 300 金币）；champions_04 冠军之路·收官（对话，奖励 500 金币 + 解锁 demon/demon_heidi/demon_dragon_shot）。`NodesFor` 支持 champions_road；`FindNode` 搜索三条支线全部节点；`StartStory` 门控：champions_road 需 `IsStoryComplete(data, StarRoadChapterId)`（仅完成新星杯之路不够）；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 经 NodesFor 自动支持；storyChapters 三章节并存。新增任务 `champions_road_done`“冠军之路”（完成 champions_04，奖励 300 金币，游戏设计建议）；`RefreshQuests` 新增 case；任务总数 7→8。
- 剧情菜单 UI（`GGOApp.ShowStoryMenu`）：新增按钮 `PickChampionsStory`（y=-154；未解锁灰显“冠军之路：完成挑战之路后开放”并提示“需先完成原创支线「挑战之路」”；已解锁高亮“冠军之路（4 节点）”，点击 StartStory(champions_road) 并保存/重建菜单）；ChapterNow y -152→-196 支持三章节名称；完成态 Text -120→-240、GoStar -230→-330、新增 GoChampions（y=-390，“体验第三条原创支线：冠军之路”，当已解锁且当前不在冠军之路时显示）；进行态 NodeTitle -190→-236、Speaker -232→-278、Text -276→-322、Reward -380→-426、Next/Play -422→-468；Back 不变。`GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickChampionsStory")`。
- 核心新增 `V089ChampionsRoadTests` 14 项（配置/节点奖励/任务配置/新存档与仅新星杯之路均不能开始/完成挑战之路后开始 champions_01 三章节并存/对话推进 champions_02/失败不推进可重试/胜探戈→champions_03 +200/胜神盾→champions_04 +300/收官 +500 金币+解锁 demon·demon_heidi·demon_dragon_shot/新任务 champions_road_done +300 只发一次/存档恢复三章节与节点 4/旧存档兼容）→ 核心 **379/379 PASS**（`artifacts/unity-tests-v0716.log`；V06ChallengeCupTests/V086ChampionsCupTests 任务总数断言 7→8）。
- 运行时演示扩展：`-championsdemo` 新增第 8c 步（临时存档完成前两条支线后真实点击 Story → PickChampionsStory → Next）：`story_champions_unlocked_button => ok :: open=True label=冠军之路（4 节点）`；`story_pick_champions_road => ok :: chapter=champions_road node=champions_01`；`story_next_to_tango_match_node => ok :: node=champions_02 opp=tango playLabel=进行剧情比赛：赤足 vs 探戈`；总 **18/18 ok**（`artifacts/unity-v0716-championsdemo.log`、`unity-player-championsdemo-v0716.log`；截图 8 张 `artifacts/unity-champions-shots/`；目视 `08-story-tango-node.png` 三章节按钮纵向排列无重叠、当前章节/节点标题/讲述/奖励/Play 按钮/返回按钮正常）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/8。
- bundleVersion **0.7.16**，Windows 构建 **71,193,500 bytes，0 errors**。V0.7.16 构建全量运行时回归：championsdemo 18/18、autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，32s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.16；剧情菜单检查含 PickChampionsStory）；slot1 未被写入；无 champions_demo_* 残留目录。详见 `docs/GGO_ChampionsRoad_V0716.md`。
- 局限：「冠军之路」为原创支线剧情（非官方剧情），节点奖励/解锁/任务奖励数值为游戏设计建议；运行时 UI 验证覆盖 Story 菜单 PickChampionsStory 解锁标签、点击选中 champions_road、Next 推进到 champions_02（探戈比赛节点，Play 按钮标签正确），未在运行时点击 Play 完成 champions_02/champions_03 两场剧情比赛并走到收官（章节状态机/奖励/持久化由核心 14 项测试覆盖）；任务结算时机同既有任务；其余局限同 V0.7.13–V0.7.15 报告。

### V0.7.17 阶段5 运行时演示：第三条原创支线「冠军之路」完整 UI 流程（2026-12-25）
- 运行时演示扩展（`GGOAppChampionsDemo.cs`）：新增辅助协程 `PlayDeterministicStoryMatch(oppId, tag)`（真实点击 Play→等待 1.4s→检查 chizu vs oppId、half=30→DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→Time.timeScale=1→等待 0.6s→检查 FullTime/reportShown→ClearOverlay(); ShowMainMenu()）。在 V0.7.16 的 18 步基础上新增第 8d 步（共 **26 步**）：`story_champions_02_play_real_match`（clicked=True chizu vs tango stage=Playing half=30）、`story_champions_02_fulltime_report`（FullTime reportShown=True 2:0）、`story_champions_02_won_to_shen_dun`（node=champions_03 opp=shen_dun coins=5850，真实终场回写 RecordActiveStoryResult 推进节点并发放 200 金币）、`story_champions_03_play_real_match`（chizu vs shen_dun）、`story_champions_03_fulltime_report`（2:0）、`story_champions_03_won_to_finale`（node=champions_04 coins=6150）、`story_champions_04_finale_rewards`（点击 Next 完成收官：coins 6150→6950，+500 节点奖励 + 解锁 demon/demon_heidi/demon_dragon_shot；RefreshQuests 同时结算 champions_road_done +300）、`quest_champions_road_done_via_ui`（回主菜单→真实点击 Quests→8 项任务显示、Q_champions_road_done 存在、coins 6950→6950 不二次增加、completedQuests=8/8）、`user_slot1_untouched`（领队/matches=0/coins=100）。实测 **26/26 ok**（`artifacts/unity-v0717-championsdemo.log`、`unity-player-championsdemo-v0717.log`；截图 10 张 `artifacts/unity-champions-shots/`）。
- 修复 UI 缺陷：8 个任务时任务列表第 8 项与返回按钮重叠（V0.7.15 面板 700→780 只适配 7 项；8 项按 86px 行距时第 8 项标题 -722、描述 -750，返回按钮顶部约 -710）。`GGOApp.ShowQuestMenu` 任务起始 y -120→-112、行距 86→76（面板高度保持 780）；修复后第 8 项标题 -644、描述 -672（底部约 -696），返回按钮顶部约 -710，不再重叠。修复后截图 `10-quests-8.png` 目视：已完成 8/8 · 金币 6950，8 项任务全部显示（首场胜利/进攻火力/新星杯冠军/探戈之约/群星挑战杯冠军/挑战之路/冠军联赛杯冠军/冠军之路），最后一项“冠军之路 ✓ 已完成 · 完成原创支线「冠军之路」· 奖励 300 金币”，返回按钮无遮挡。
- bundleVersion **0.7.17**，Windows 构建 **71,197,596 bytes，0 errors**；核心沿用 **379/379**（未改核心逻辑）。V0.7.17 构建全量运行时回归：championsdemo 26/26、autodemo 15/15（6:1）、featuredemo 14/14+complete、controldemo 9/9（无 retry，30s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.17；剧情菜单检查含 PickChampionsStory）；slot1 未被写入；无 champions_demo_* 残留目录。详见 `docs/GGO_ChampionsRoad_V0717_Runtime.md`。
- 局限：两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果）；真实流程覆盖 Play 启动、半场/全场推进、终场报告、节点推进/奖励/解锁与任务结算；任务列表 8 项布局仅通过 `10-quests-8.png` 截图目视检查；其余局限同 V0.7.13–V0.7.16 报告。

### V0.7.17 阶段6 性能验收复测（2026-12-25，当前候选构建）
- 本轮未改性能相关代码，仅对 V0.7.17 构建复测（含 V0.7.9 稳态指标、V0.7.11 延迟视图构建、V0.7.12 草皮贴图优化后的最终状态）。`-perfdemo` 3 场 avgMs 16.73/16.71/16.70、maxMs 2864.70、steadyAvgMs **16.85/16.79/16.77**、steadyMaxMs 82.63、steadySamples 908/1663/2289、hitches 1/1/1、gcDelta 40/65/90、peakMem 12.1/17.1/17.1MB，complete ok；`-camerademo` avgMs 23.71、maxMs 2863.07、samples 423、**steadyAvgMs 16.98**、steadyMaxMs 85.90、steadySamples 422、hitches 1、gcDelta 19、peakMem 11.5MB，complete ok；`-longperfdemo` 2×45s avgMs 16.73、maxMs 2861.68、steadyAvgMs **16.70**、steadyMaxMs 85.17、steadySamples 6143、hitches 1、gcDelta 203、peakMem 11.6MB，complete ok；`-longperfdemo90` 2×90s avgMs 16.76、maxMs 2866.95、steadyAvgMs **16.69**、steadyMaxMs 84.02、steadySamples 12598、hitches 1、gcDelta 385、peakMem 11.6MB，complete ok。
- 启动：正常启动 awakeDurationMs 113（uiKit 40、db 8、loadGrowth 14、buildCanvas 5、buildViewDeferred 0、loadSlot1Audio 3、ensureMusic 14、buildSetup 0 deferred=True、showMainMenu 24）、firstUpdateRealtimeMs 2638、firstFrameDeltaMs **2631**（9s 后进程存活、主菜单正常、无异常）；演示模式 perfdemo/camerademo/longperfdemo/longperfdemo90 awakeDurationMs 354/352/353/356、firstFrameDeltaMs 2865/2863/2862/2867、pitch 179/178/177/179ms。对比 V0.7.7 首帧≈3.48s → V0.7.17 演示模式 2862–2867ms（−约 610ms）；正常启动 2631ms（V0.7.10 基线 3481ms，−850ms）。
- 解读：稳态平均帧时间 16.69–16.98ms（≈59–60fps）；camerademo 原始 avgMs 23.71 仍受单个启动长帧在 423 帧窗口内摊薄影响，稳态 16.98ms 为真实对局帧时间；4 项演示各 1 次 hitch（>100ms）均为启动/首帧；对局中稳态最大帧 82.63–85.90ms 偶发尖峰；长时 gcDelta 203/385（V0.7.9 为 198/372，略有增加属波动量级）；峰值内存 11.5–17.1MB。启动/首帧长帧、偶发尖峰、长时 GC 次数列为残余观察项（未优化）。详见 `docs/GGO_Performance_V0717_Acceptance.md`。

### V0.7.18 阶段6 性能优化：UI 刷新节流 45ms→90ms（2026-12-25）
- `GGOApp.Update`：`if (uiTick > 0.045f) { uiTick = 0f; RefreshGameUi(); }` → `if (uiTick > 0.09f) { uiTick = 0f; RefreshGameUi(); }`（约 22Hz→11Hz；动作触发的显式 RefreshGameUi 调用仍即时）。说明：曾尝试在 `GGOPerformanceMonitor` 增加 `GC.GetAllocatedBytesForCurrentThread()` 分配量指标，但 Unity Editor 运行时返回 0（核心断言 allocatedBytes=0 失败），不可靠，已回退该指标/日志/断言；最终 V0.7.18 只含 UI 刷新节流。bundleVersion **0.7.18**；Windows 构建 **71,197,596 bytes，0 errors**；核心沿用 **379/379**（`artifacts/unity-tests-v0718b.log`）。
- 性能对比（V0.7.18 vs V0.7.17 基线）：`-perfdemo` 3 场 avgMs 16.76/16.69/16.72（基线 16.73/16.71/16.70）、steadyAvgMs 16.92/16.81/16.79（16.85/16.79/16.77）、steadyMaxMs 95.11（82.63）、hitches 1/1/1、gcDelta 37/68/97 合计 202（基线 40/65/90 合计 195，短场噪声无明确下降）、peakMem 12.2/16.6/16.8MB；`-camerademo` avgMs 23.70、maxMs 2867.09、samples 424、steadyAvgMs 16.98、steadyMaxMs 85.14、steadySamples 423、hitches 1、gcDelta 18（基线 19）、peakMem 11.6MB；`-longperfdemo` 2×45s avgMs 16.75、maxMs 2864.99、steadyAvgMs 16.70、steadyMaxMs 86.14、steadySamples 6013、hitches 1、**gcDelta 178（基线 203，−25，−12.3%）**、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.74、maxMs 2863.30、steadyAvgMs 16.68、steadyMaxMs 85.05、steadySamples 12200、hitches 1、**gcDelta 345（基线 385，−40，−10.4%）**、peakMem 11.7MB；4 项均 complete ok。
- 解读：长时对局 GC 次数下降约 10–12%，稳态平均帧时间保持≈16.68–16.98ms 未变差；短场 perfdemo gcDelta 略升属噪声；对局中 85–95ms 偶发尖峰与启动/首帧长帧（hitches=1）未优化；UI 周期刷新约 11Hz（动作触发显式刷新仍即时）。
- V0.7.18 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.18）、championsdemo 26/26（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入）、autodemo 15/15（4:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，26s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10；slot1 未被写入；无 champions_demo_* 残留目录。详见 `docs/GGO_Performance_V0718_UiThrottle.md`。
- 局限：GC 次数下降幅度有限（长时 −10–12%），未定位/消除具体分配热点（`GC.GetAllocatedBytesForCurrentThread` 在 Unity Editor 返回 0，已回退该指标）；短场 `-perfdemo` gcDelta 无明确下降（噪声）；对局中 85–95ms 偶发尖峰、启动/首帧长帧未优化；UI 周期刷新约 11Hz，仅通过自动化 UI 流程/截图验证，未做真人视觉验收/多分辨率对比；性能数据为本机单次测量。

### V0.7.18 发布候选（RC）Windows x64 分发包（2026-12-25）
- 生成 `artifacts/GGOArena_V0.7.18_Windows_x64_RC.zip`：**27,003,852 bytes**，SHA256 `9DDA2D6B80452E457A37CE058DDD0488F80D9B2F63FCAC94AE09A8B0CA1B6296`，135 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 7 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0718/Release Checklist）。来源 `UnityProject/Build/`（V0.7.18，71,197,596 bytes，0 errors）。
- 验证：ZipFile 读取条目 135、Docs 7 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0718` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2017 awakeEndRealtimeMs=2127 awakeDurationMs=110 firstUpdateRealtimeMs=2639 firstFrameDeltaMs=2631`（`artifacts/unity-player-rcverify-v0718.log`）；验证后临时目录已删除。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。详见 `docs/GGO_ReleaseCandidate_V0718_Package.md`。
- 端到端复验（2026-12-25）：重新解压 RC zip（SHA256 复核一致 `9DDA2D6B…6296`）到临时目录 `artifacts/_rc_verify_v0718b`，直接运行解压出的 `GGOArena.exe -championsdemo -capture` → **26/26 ok**（`artifacts/unity-v0718-rc-championsdemo.log`、`unity-player-rcverify-champions-v0718.log`；24s 正常退出；无异常日志）：冠军联赛杯 UI 全流程 + 冠军之路完整 UI 流程（两场剧情比赛→收官→Quests 8/8）+ 用户真实 slot1 未被写入（领队/matches=0/coins=100）；验证后临时目录已删除。

### V0.7.19 阶段6 性能诊断：稳态偶发尖峰（50–100ms）归因（2026-12-25）
- `GGOPerformanceMonitor` 新增 `spikeCount`（50ms<frameMs≤100ms 的稳态尖峰帧数）与 `spikeWithGcCount`（其中采样时 gcCount 相对上一采样发生变化的帧数）；`Sample` 统计、`Reset` 清零；`hitchCount`（>100ms）语义不变。`GGOApp` 5 处性能日志追加 `spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount}`。核心新增 1 项断言（60/70/80ms 三帧计入尖峰、120ms 长帧不计、GC 计数变化 2 帧计入 spikeWithGc）→ PASS（spikes=3 spikeGc=2 hitches=1）；Reset 断言追加 spikeCount/spikeWithGcCount==0。核心 **380/380 PASS**（`artifacts/unity-tests-v0719.log`）。bundleVersion **0.7.19**；Windows 构建 **71,198,108 bytes，0 errors**（`artifacts/unity-buildwin-v0719.log`）。
- 归因结果（V0.7.19 构建）：`-perfdemo` 3 场 avgMs 16.73/16.72/16.69、maxMs 2885.68、steadyAvgMs 16.89/16.83/16.79、steadyMaxMs 87.35、steadySamples 779/1405/2027、hitches 1/1/1、**spikes 3/3/3、spikeGc 3/3/3**、gcDelta 37/66/91、peakMem 12.0/16.6/16.6MB，complete ok；`-camerademo` avgMs 23.74、maxMs 2875.00、samples 423、steadyAvgMs 16.99、steadyMaxMs 87.99、steadySamples 422、hitches 1、**spikes 2、spikeGc 2**、gcDelta 17、peakMem 11.6MB，complete ok；`-longperfdemo` 2×45s avgMs 16.76、maxMs 2864.55、steadyAvgMs 16.70、steadyMaxMs 86.07、steadySamples 6100、hitches 1、**spikes 3、spikeGc 3**、gcDelta 184、peakMem 11.6MB，complete ok；`-longperfdemo90` 2×90s avgMs 16.74、maxMs 2866.84、steadyAvgMs 16.68、steadyMaxMs 86.62、steadySamples 12372、hitches 1、**spikes 3、spikeGc 3**、gcDelta 348、peakMem 11.6MB，complete ok。
- 结论：4 项演示共 11 个稳态尖峰（50–100ms），11 个全部与 GC 计数变化同帧（3/3、2/2、3/3、3/3）→ 对局中偶发 85–95ms 稳态最大帧来自 GC 暂停，而非渲染/逻辑计算尖峰。稳态平均帧时间仍为 16.68–16.99ms（≈59–60fps）；gcDelta 184/348 与 V0.7.18 的 178/345 基本一致（本轮未改分配行为，差异属运行波动）；hitches=1 为启动/首帧长帧（>100ms，不计入尖峰归因）。本轮只做归因，未进一步减少托管分配/未降低尖峰次数。
- V0.7.19 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.19）、championsdemo 26/26（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入）、autodemo 15/15（2:0）、featuredemo 14/14+complete、controldemo 9/9（无 retry，32s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10；slot1 未被写入；无 champions_demo_* 残留目录。详见 `docs/GGO_Performance_V0719_SpikeAttribution.md`。
- 局限：尖峰归因粗粒度（GC 计数变化同帧，不测精确暂停时长/不分代）；>100ms 启动/首帧长帧不计入尖峰统计；本轮只做归因，未进一步减少托管分配/未降低尖峰次数；对局中 85–95ms 偶发尖峰（2×90s 约 3 次）与启动/首帧长帧仍为残余观察项；性能数据为本机单次测量。

### 局限
- 按钮由程序调用 onClick，无真实鼠标/键盘系统输入；UI 视觉布局/字体/可读性需真人查看截图（`artifacts/unity-shots` 等）。
- `-uiflowdemo` 的赛事/剧情菜单只验证入口开/关/返回，不替代真实点击逐场推进赛事/剧情的完整人工验收； refresca 赛事流程、剧情节点由核心/端到端测试覆盖。
- slot1 当前保留用户原进度（matches=0）；验收副本在写阶段结束后复制到 uiflow_slot，读阶段验证后删除。
