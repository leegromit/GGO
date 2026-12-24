# GGO Arena 自主开发 PROGRESS

## 2026-12-24
- 已读取总控提示词与 8 份阶段任务书；建立 Git 基线（ad530e8，分支 feature/ggo-full-singleplayer）。
- 阶段0：完成工程/模块/数据/存档/测试基线审计报告（docs/GGO_*）。
- 阶段1：新增 GGOMatchRules 可配置规则校验；统一双方换人接口（maxSubstitutions、位置继承、控制权释放）；统计扩展（犯规/任意球/助攻/换人/出场时间）；新增 7 项测试。
- 阶段2：新增 GGOTeamDataValidator 与 GGOTeamDataTools（校验/导出）；validation errors=0；新增测试。
- 核心测试：200/200 通过（原 193 + 7 项 V0.5 测试）。
- Windows 构建：Succeeded，0 errors，70,890,468 bytes。
- 自动演示：15/15 通过（3:1；射门 9/5、传球 23/17、扑救 0/4、绝招 17/7、战阵 3、进球事件 4）。
- 补充演示：14/14 通过（神盾本次失败神盾 confidence=43.9）。
- 姓名牌回归：8/8 通过。
- 实时操控演示：8/9（抢断 retry:out_of_range；其余 ok）——已记录为当前回归问题，待修复。
- 多球队演示：V0.5 重跑 8/8 通过（`artifacts/unity-player-team-v05.log`）。
- 阶段3-7：未开始/待继续；详见 NEXT_ACTION.md。

## 2026-12-24 阶段3 首批接入（探戈）
- 阿根廷探戈队接入：5 战卡/5 技能/2 阵型/2 战术；可玩球队 5 支（赤足/柏亚斯/森巴/三狮/探戈），锁定 4 支（飞鸟/多哈哥/修罗门/神盾）。
- 核心测试 202/202；Windows 构建 0 errors，70,903,892 bytes；自动演示 15/15（2:0）；补充演示 14/14；多球队演示 8/8；姓名牌 8/8。
- 探戈领队/控制者/替补/组合/独立战阵/荆棘技能待核实；飞鸟/多哈哥/修罗门/神盾待接入。

## 2026-12-24 V0.5.2 操控演示抢断修复
- 修复 RunControlDemo 抢断追击：选择最接近持球者未来位置的可操作己方球员，等待接管球员 actionLock 结束，再追抢；真实抢断判定未改。
- 实时操控演示 9/9 通过（player_tackle => ok:主动抢断成功，夺回球权）；核心 202/202；构建 0 errors，70,904,916 bytes。

## 2026-12-24 V0.5.3 日本飞鸟队接入
- 新增日本飞鸟队：5 战卡（隼/鹰爪/凤凰/天火/铁羽）、4 技能（天鸟展翅/天鸟滑翔/剑道连击波（二刀流）/天鸟斩）、2 阵型（飞鸟·疾风/飞鸟·双翼）；通用战术；铁羽技能待核实。
- 可玩球队 6 支（赤足/柏亚斯/森巴/三狮/探戈/飞鸟），锁定 3 支（多哈哥/修罗门/神盾）。
- 核心测试 204/204；Windows 构建 0 errors，70,916,912 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受飞鸟数据影响）。

## 2026-12-24 V0.5.4 新加坡多哈哥队接入
- 新增新加坡多哈哥队：5 战卡（电极/青石/汉雷/火焰/冻结）、3 技能（狮爪拦截/火狮头槌/火狮爪阵组合）、2 阵型（多哈哥·火狮爪/多哈哥·双狮）；通用战术；火焰/冻结技能待核实。
- 可玩球队 7 支（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥），锁定 2 支（修罗门/神盾）。
- 核心测试 206/206；Windows 构建 0 errors，70,928,080 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受多哈哥数据影响）。

## 2026-12-24 V0.5.5 浅三亚修罗门队接入
- 新增浅三亚修罗门队：7 战卡（复刻/克隆流星/克隆核能/克隆铁甲/克隆影眼/克隆疾电/克隆战盾）、10 技能（复制术/幽灵盘球/幽灵火焰射球/幽灵射球/黑暗引力盘球/黑暗全方位拦截/黑暗战车铲球/黑暗零角度射球/黑暗残影扑救/黑暗神盾）、2 阵型（修罗门·幽灵/修罗门·镜像）、幽灵战阵战术。
- 黑暗神盾复用可复用神盾判定（coverageRadius 泛化，非复制原版战盾技能）；复制术为工程近似并标记 EffectPendingVerification。
- 可玩球队 8 支（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门），锁定 1 支（神盾）。
- 核心测试 208/208；Windows 构建 0 errors，70,949,292 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受修罗门数据影响）。

## 2026-12-24 V0.5.6 神盾队接入
- 新增神盾队：5 新战卡（空中霸王/封阻/截击/御军/破裂）+ 共享战盾（chizu_shield，originalTeamId=shen_dun，不复制成长数据）；技能 神盾（divine_shield）；2 阵型（神盾·铁壁/神盾·高空）；战术 精密防守/高空战术。
- 数据校验允许共享战卡按 originalTeamId 归属；神盾队 6 人含门将，战盾仍归属赤足且仅 1 张卡。
- 全部 9 支现有球队可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾），0 支锁定；第一部其他球队尚未收录。
- 核心测试 210/210；Windows 构建 0 errors，70,957,856 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受神盾数据影响）。

## 2026-12-24 V0.5.7 一清队接入（第一部扩展）
- 新增一清队：5 战卡（雷霆/天网/旋风/迅雷/反射）、2 技能（异漩涡射球/异漩涡传球，4 名场上球员共用）、2 阵型（一清·异漩涡/一清·长传）；通用战术；反射技能待核实。
- 当前 10 支球队全部可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾/一清），0 支锁定；第一部其他球队（大黄蜂/魔法幻影/飞轮/军狼/恶魔之名）待核实接入。
- 核心测试 212/212；Windows 构建 0 errors，70,968,272 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受一清数据影响）。

## 2026-12-24 V0.5.8 魔法幻影闪闪队接入（第一部扩展）
- 新增魔法幻影闪闪队：5 战卡（火石/火花/轰炸/毁坏/巫师）、1 技能（闪星射球，火石/火花共用）、2 阵型（幻影·掩眼/幻影·闪星）、3 战术（掩眼法/闪闪攻击/三人挡车）；轰炸/毁坏/巫师技能待核实。
- 当前 11 支球队全部可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾/一清/魔法幻影），0 支锁定；第一部其他球队（飞轮/军狼/恶魔之名/大黄蜂）待核实接入。
- 核心测试 214/214；Windows 构建 0 errors，70,978,684 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受魔法幻影数据影响）。

## 2026-12-24 V0.5.9 飞轮队接入（第一部扩展）
- 新增飞轮队：5 战卡（复刻/猎鹰/渗透/战斧/铁面）、1 技能（复刻术，工程近似，EffectPendingVerification）、2 阵型（飞轮·沉角/飞轮·逆境反击）、1 战术（沉角）；猎鹰/渗透/战斧/铁面技能待核实。
- 当前 12 支球队全部可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾/一清/魔法幻影/飞轮），0 支锁定；第一部其他球队（军狼/恶魔之名/大黄蜂）待核实接入。
- 核心测试 216/216；Windows 构建 0 errors，70,988,624 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受飞轮数据影响）。

## 2026-12-24 V0.5.10 军狼队接入（第一部扩展）
- 新增军狼队：5 战卡（重炮/司令/导弹/鱼雷/雷达）、5 技能（狙击射球/狙击传球/狙击轨迹/导弹射球/鱼雷射球）、2 阵型（军狼·诺曼底/军狼·狙击轨迹）、2 战术（诺曼底战阵/狙击轨迹战阵）；狙击轨迹为工程近似；雷达技能待核实。
- 当前 13 支球队全部可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾/一清/魔法幻影/飞轮/军狼），0 支锁定；第一部其他球队（恶魔之名/大黄蜂）待核实接入。
- 核心测试 218/218；Windows 构建 0 errors，71,002,452 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受军狼数据影响）。

## 2026-12-24 V0.5.11 大黄蜂队接入（第一部扩展）
- 新增大黄蜂队：5 战卡（冲锋/冷锋/破锋/刺针/蜂巢）、3 技能（蜂群迭影射球/三人蜂群迭影射球组合/黄蜂尾上针）、2 阵型（蜂群·三角阵/蜂群·Z战阵）、3 战术（蜂群Z战阵/蜂群三角攻击/蜂群三角阵）；三人蜂群迭影射球为工程近似；蜂巢技能待核实。
- 当前 14 支球队全部可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾/一清/魔法幻影/飞轮/军狼/大黄蜂），0 支锁定；第一部其他球队（恶魔之名）待核实接入。
- 核心测试 220/220；Windows 构建 0 errors，71,015,368 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受大黄蜂数据影响）。

## 2026-12-24 V0.5.12 恶魔之名队接入（第一部扩展）
- 新增恶魔之名队：5 战卡（黑帝/歼灭/爆破/破坏/盖世太保）、10 技能（黑帝4/歼灭2/爆破1/破坏2/盖世太保1）、2 阵型（恶魔·鬼龙/恶魔·鬼影）；通用战术。
- 当前 15 支球队全部可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾/一清/魔法幻影/飞轮/军狼/大黄蜂/恶魔之名），0 支锁定；设定文档列出的球队均已接入。
- 核心测试 222/222；Windows 构建 0 errors，71,034,536 bytes；多球队演示 8/8；自动/补充/操控/姓名牌沿用 V0.5.2 通过结果（未受恶魔之名数据影响）。

## 2026-12-24 V0.5.13 阶段4 技能效果审计
- 新增 6 项 V0.5 阶段4 测试：曲坠弹地射球/极地急转/全弯月扫堂/弯月扫堂腿真实参数；剑道连击波/火狮爪阵/三人蜂群迭影射球组合参数；复制术/复刻术/狙击轨迹工程近似与待核实状态；黑暗神盾可复用判定参数。
- 核心测试 228/228；Windows 构建 0 errors，71,034,536 bytes（exe 未变，测试/文档更新）。
- 阶段4未完成：完整原作动画/轨迹核实、新队组合/独立战阵、成长收集/球队档案/奖励。

## 2026-12-24 V0.5.14 阶段5 统一存档基础
- 新增 GGOSaveSystem/GGOSaveData/GGOPlayerProfile/GGOSaveSettings：版本、SHA256 校验、.bak 备份恢复、多存档、比赛结果写入档案、旧版 ggo_growth.json 迁移。
- 新增 7 项阶段5核心测试；核心测试 235/235；Windows 构建 0 errors，71,038,632 bytes。
- 未完成：主菜单/继续游戏/赛事/剧情/任务/解锁/设置 UI 与端到端实机验收。

## 2026-12-24 V0.5.15 阶段5 赛事框架
- 新增 GGOEventSystem/GGOEventDef/GGOEventState/GGOEventFixture：新星杯 4 队淘汰赛（半决赛→决赛→冠军→奖励/解锁）；赛事进度写入统一存档。
- 新增 6 项阶段5赛事测试；核心测试 241/241；Windows 构建 0 errors，71,041,704 bytes。
- 未完成：主菜单/继续游戏/赛事/剧情/任务/解锁/设置 UI；实际比赛结果自动回写赛事；剧情节点触发比赛。

## 2026-12-24 V0.5.16 阶段5 主菜单/赛事入口 UI
- 新增主菜单：开始新游戏（创建 slot1 档案）、继续游戏（读取 slot1）、单场比赛、训练模式、赛事模式（新星杯入口）、资料库、设置占位。
- 新增赛事菜单：显示新星杯介绍/参赛球队/当前进度；可开始新星杯并写入存档；返回主菜单。
- 正常启动显示主菜单；自动演示/团队演示等仍跳过主菜单直接运行。
- 核心测试 241/241；Windows 构建 0 errors，71,045,800 bytes；自动演示 15/15（3:0）；多球队演示 8/8；正常启动 7 秒无异常。
- 未完成：赛事实际比赛结果自动回写/赛程 UI、剧情/任务/解锁 UI、设置 UI、资料库独立界面。

## 2026-12-24 V0.5.17 阶段5 赛事结果自动回写/下一场入口
- GGOEventSystem 新增 NextFixture/RecordMatchResult：按玩家球队/对手匹配未赛场次，把实际比赛结果回写半决赛/决赛并自动推进。
- 赛事菜单新增“进行下一场：主队 vs 客队”按钮（自动配置双方球队/首发/阵型并开始 2×30s 比赛）；终场时 RecordActiveEventResult 自动回写 slot1 赛事进度；完成后可领取奖励。
- 核心测试 242/242；Windows 构建 0 errors，71,047,848 bytes；正常启动 7 秒无异常；多球队演示 8/8。
## 2026-12-24 V0.5.18 阶段5 原创支线剧情/任务/解锁核心
- 新增 GGOStorySystem/GGOStoryNode/GGOQuestDef：原创支线 rookie_road 4 节点（对话/比赛节点，失败不推进，获胜奖励/解锁）；4 个任务（首胜/累计3球/新星杯冠军/解锁探戈），奖励只发一次。
- 新增 6 项阶段5剧情/任务测试；核心测试 248/248；Windows 构建 0 errors，71,051,432 bytes。
- 未完成：剧情/任务/解锁/设置 UI；实际比赛自动触发剧情节点；退出重启端到端实机验收。
## 2026-12-24 V0.5.19 阶段5 剧情/设置 UI 与剧情比赛回写
- 主菜单新增“剧情模式（原创支线）”；剧情菜单显示节点标题/讲述/文本/奖励，可继续对话或进行剧情比赛（赤足 vs 柏亚斯/森巴，2×30s）。
- 终场 RecordActiveStoryResult 自动回写剧情比赛节点：获胜推进并发放奖励/解锁，失败可重试；同时刷新任务。
- 设置菜单：主音量/音乐/音效循环切换、静音、镜头模式、姓名牌开关；保存到 slot1 并应用 AudioListener/镜头。
- Windows 构建 0 errors，71,057,576 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 248/248。
## 2026-12-24 V0.5.20 阶段5 端到端核心流程验收
- 新增 -e2edemo：新游戏→保存/读取→新星杯半决赛/决赛/奖励→原创支线剧情→任务→再保存/读取；6/6 通过（new_game/save_load/event_flow/story_quest_flow/progress_persisted/e2e_complete）。
- Windows 构建 0 errors，71,059,112 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 248/248。
## 2026-12-24 V0.5.21 阶段5 任务列表/成就 UI
- 主菜单新增“任务列表 / 成就”；显示 4 个任务完成状态/描述/奖励/金币；打开时自动 RefreshQuests 并保存。
- Windows 构建 0 errors，71,060,648 bytes；正常启动 7 秒无异常；核心测试沿用 248/248。
## 2026-12-24 V0.5.22 阶段6 音频混音基础
- 新增 GGOAudioMix：主/音乐/音效/单次衰减/静音/钳制/null 安全；4 项阶段6核心测试。
- GGOApp 设置接入：ApplyAudioSettings 应用到 AudioListener/sfxSource/musicSource；PlaySfx 使用混音；启动读取 slot1 设置；HUD 静音使用主音量。
- 核心测试 252/252；Windows 构建 0 errors，71,061,160 bytes；正常启动 7 秒无异常。
- 阶段6未完成：背景音乐资源/场景切换、统一音频对象池/泄漏检查、赛事/剧情音频、性能报告。
## 2026-12-24 V0.5.23 阶段5 真实退出重启恢复验收
- 新增 -e2erestart=write/read：write 进程创建档案/新星杯冠军/剧情完成/任务奖励并保存后退出；read 进程重新启动后读取并验证全部进度。
- 结果：write_saved => ok；read_restored => ok（2/2）。
- Windows 构建 0 errors，71,062,696 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 252/252。
## 2026-12-24 V0.5.24 阶段6 背景音乐与场景切换
- 新增 EnsureMusic/MakeMusicClip：程序化生成 8 秒循环 BGM（220/277/329/440Hz 和弦），musicSource 循环播放；音量由 GGOAudioMix.Music 控制。
- SetMusicScene：主菜单/部署/比赛/结算切换 pitch（menu 1.0 / match 1.04 / report 0.96）；StartMatch/ShowReportOverlay/BackToSetup/ShowMainMenu 调用。
- Windows 构建 0 errors，71,063,720 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 252/252。
## 2026-12-24 V0.5.25 阶段6 音效声部池/并发上限
- 新增 GGOAudioPool(maxVoices=16)：TryAcquire/Release/Reset/rejectedCount；PlaySfx 获取声部，播放后按 clip.length 释放；达到上限拒绝新声部，避免连续释放叠加无限声部。
- 新增 3 项阶段6音效池测试；核心测试 255/255；Windows 构建 0 errors，71,065,256 bytes；正常启动 7 秒无异常；多球队演示 8/8。
- 阶段6未完成：长时间性能/GC/内存采样、特效对象池、镜头频繁切换性能、正式性能报告。
## 2026-12-24 V0.5.26 阶段6 性能采样监控
- 新增 GGOPerformanceMonitor：600 样本环形缓冲/平均/最大帧时间/GC 增量/内存峰值/Reset；3 项阶段6性能测试。
- GGOApp 每帧采样并每 5 秒输出 GGO_PERF；多球队演示 28 秒实测 avgMs=22.99、maxMs=3477.26（首帧启动）、samples=587、gcDelta=58、peakMemMB=18.7。
- 核心测试 258/258；Windows 构建 0 errors，71,066,792 bytes；正常启动 8 秒无异常；多球队演示 8/8。
## 2026-12-24 V0.5.27 阶段6 多场连续性能采样
- 新增 -perfdemo：3 场 2×5s 连续比赛，记录累计帧时间/GC/内存峰值。
- 实测：match_1 avgMs=16.79/gcDelta=36/peakMemMB=12.0；match_2 avgMs=16.68/gcDelta=60/peakMemMB=16.9；match_3 avgMs=16.70/gcDelta=91/peakMemMB=16.9；maxMs=3672.77（首帧启动）；内存峰值 match_2 后稳定。
- Windows 构建 0 errors，71,068,328 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 258/258。
## 2026-12-24 V0.5.28 阶段6 特效光源对象池
- GGOView 新增 8 个 Flare 光源池（PoolFlare）；AddFlare 复用池对象，到期隐藏并回池，不再每次 Destroy/New；粒子池 140/圆环池 18 沿用。
- Windows 构建 0 errors，71,068,840 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 258/258。
## 2026-12-24 V0.5.29 阶段6 镜头频繁切换专项性能
- 新增 -camerademo：比赛中每 0.5s 切换战术/追球/场边镜头共 12 次，记录帧时间/GC/内存。
- 实测：avgMs=25.20、maxMs=3499.95（首帧启动）、samples=424、gcDelta=19、peakMemMB=11.2；camera_demo_complete => ok。
- Windows 构建 0 errors，71,070,376 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 258/258。
## 2026-12-24 V0.5.30 阶段6/7 正式性能汇总与发布候选文档
- 更新 GGO_Performance_TestReport.md 为正式汇总（多场/镜头/音频/特效池实测）。
- 新增阶段7文档：GGO_Final_Feature_Acceptance.md、GGO_Final_Team_Completion_Matrix.md、GGO_Final_Regression_TestReport.md、GGO_Final_Balance_Report.md、GGO_Final_SaveCompatibility_Report.md、GGO_Final_KnownIssues.md、GGO_Release_Notes.md、GGO_Final_Release_Checklist.md。
- 当前为 V0.5.29 候选版本（构建 71,070,376 bytes，核心 258/258）；阶段7未最终验收，不宣称正式发布。
## 2026-12-24 V0.5.31 阶段6 2×45s 长时性能
- 新增 -longperfdemo：单场 2×45s 完整比赛，记录帧时间/GC/内存峰值。
- 实测：avgMs=16.72、maxMs=3510.66（首帧启动）、samples=600、gcDelta=207、peakMemMB=11.3；long_perf_complete => ok。
- Windows 构建 0 errors，71,071,400 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 258/258。
## 2026-12-24 V0.5.32 阶段4 球队档案/收集/解锁
- 新增 GGOCollectionSystem/GGOTeamArchive：球队历史（场次/胜平负/进失球/奖杯/历史）、球员/技能解锁去重、按球队隔离、随统一存档持久化。
- 新增 3 项阶段4收集测试；核心测试 261/261；Windows 构建 0 errors，71,072,936 bytes；正常启动 7 秒无异常；多球队演示 8/8。
- 阶段4未完成：球队档案/收藏 UI、比赛奖励自动写入球队档案、完整原作技能效果核实、新队组合/独立战阵。
## 2026-12-24 V0.5.33 阶段4 比赛结果自动写入球队档案
- GGOApp 终场 RecordActiveTeamArchive：自动把双方比赛结果写入球队档案（场次/胜平负/进失球/历史）；新星杯冠军自动为冠军球队添加奖杯；保存 slot1。
- Windows 构建 0 errors，71,073,448 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 261/261。
## 2026-12-24 V0.5.34 阶段4 球队档案/收藏 UI
- 主菜单“球队档案 / 资料库”改为 ShowArchiveMenu：显示金币/解锁球员/技能/任务进度，以及各球队档案（场次/胜平负/进失球/奖杯/解锁/历史条数）。
- Windows 构建 0 errors，71,074,984 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 261/261。
## 2026-12-24 V0.5.35 阶段6 2×90s 长时性能
- 新增 -longperfdemo90：单场 2×90s 完整比赛，记录帧时间/GC/内存峰值。
- 实测：avgMs=16.75、maxMs=3473.65（首帧启动）、samples=600、gcDelta=387、peakMemMB=11.3；long_perf90_complete => ok。
- Windows 构建 0 errors，71,076,008 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 261/261。
## 2026-12-24 V0.5.36 阶段7 15 队短时基准矩阵
- 新增 GGOV05BalanceRunner：15 队各 vs 赤足/柏亚斯，2×5s，seed 20260730，applyGrowth=false；输出 artifacts/unity-v05-balance.json。
- 结果：15 场中 14 场 0:0、1 场 1:1；2×5s 过短，仅验证 15 队均可进入统一引擎并完赛，不作为平衡结论。
- 阶段7平衡验收未完成；需更长时长/更多种子/阵型矩阵。
## 2026-12-24 V0.5.37 阶段7 15 队 2×15s 基准矩阵
- GGOV05BalanceRunner 支持 GGO_BALANCE_HALF/GGO_BALANCE_SEED；运行 15 队 vs 赤足/柏亚斯 2×15s（seed 20260730，applyGrowth=false），输出 artifacts/unity-v05-balance-15s.json。
- 结果：15 场全部完赛；赤足 5 胜 5 平 5 负；战胜赤足：探戈/神盾/魔法幻影/飞轮/大黄蜂；战平：柏亚斯/森巴/飞鸟/修罗门/恶魔之名；负于赤足：柏亚斯/三狮/多哈哥/一清/军狼。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.38 阶段4 球员成长/技能熟练度展示
- 球队档案界面新增“球员成长 / 技能熟练度”区：显示有成长记录球员的等级/XP/技能成长项数（最多 3 名）；无记录时提示完成比赛并启用成长后自动记录。
- Windows 构建 0 errors，71,077,032 bytes；正常启动 7 秒无异常；多球队演示 8/8；核心测试沿用 261/261。
## 2026-12-24 V0.5.39 阶段7 15 队 2×15s 第二种子
- 运行 seed 20260731（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-seed20260731.json；保留 seed 20260730 数据。
- 赤足 seed 20260731：5 胜 7 平 3 负；两 seed 合计 10 胜 12 平 8 负（30 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.40 阶段7 15 队 2×15s 第三种子
- 运行 seed 20260801（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-seed20260801.json；保留前两 seed 数据。
- 赤足 seed 20260801：6 胜 6 平 3 负；三 seed 合计 16 胜 18 平 11 负（45 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.41 阶段7 15 队 2×15s vs 森巴
- GGOV05BalanceRunner 支持 GGO_BALANCE_OPPONENT；运行 15 队 vs 森巴 2×15s（seed 20260730，applyGrowth=false），输出 artifacts/unity-v05-balance-15s-vs-samba.json。
- 结果：15 场全部完赛；森巴 6 胜 9 平 0 负（含 vs 赤足两场 0:0、4:0 胜柏亚斯、2:1 胜探戈/多哈哥、1:0 胜一清/军狼/大黄蜂）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.42 阶段7 15 队 2×15s vs 森巴第二种子
- 运行 seed 20260731（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-samba-seed20260731.json；保留 seed 20260730 数据。
- 森巴 seed 20260731：9 胜 3 平 3 负；两 seed 合计 15 胜 12 平 3 负（30 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.43 阶段7 15 队 2×15s vs 森巴第三种子
- 运行 seed 20260801（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-samba-seed20260801.json；保留前两 seed 数据。
- 森巴 seed 20260801：9 胜 4 平 2 负；三 seed 合计 24 胜 16 平 5 负（45 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.44 阶段7 15 队 2×15s vs 探戈
- 运行 15 队 vs 探戈 2×15s（seed 20260730，applyGrowth=false），输出 artifacts/unity-v05-balance-15s-vs-tango.json。
- 结果：15 场全部完赛；探戈 9 胜 6 平 0 负。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.45 阶段7 15 队 2×15s vs 探戈第二种子
- 运行 seed 20260731（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-tango-seed20260731.json；保留 seed 20260730 数据。
- 探戈 seed 20260731：9 胜 5 平 1 负；两 seed 合计 18 胜 11 平 1 负（30 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.46 阶段7 15 队 2×15s vs 探戈第三种子
- 运行 seed 20260801（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-tango-seed20260801.json；保留前两 seed 数据。
- 探戈 seed 20260801：6 胜 7 平 2 负；三 seed 合计 24 胜 18 平 3 负（45 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.47 阶段7 15 队 2×15s vs 神盾
- 运行 15 队 vs 神盾 2×15s（seed 20260730，applyGrowth=false），输出 artifacts/unity-v05-balance-15s-vs-shen_dun.json。
- 结果：15 场全部完赛；神盾 6 胜 8 平 1 负。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.48 阶段7 15 队 2×15s vs 神盾第二种子
- 运行 seed 20260731（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-shen_dun-seed20260731.json；保留 seed 20260730 数据。
- 神盾 seed 20260731：4 胜 7 平 4 负；两 seed 合计 10 胜 15 平 5 负（30 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.49 阶段7 15 队 2×15s vs 神盾第三种子
- 运行 seed 20260801（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-shen_dun-seed20260801.json；保留前两 seed 数据。
- 神盾 seed 20260801：11 胜 2 平 2 负；三 seed 合计 21 胜 17 平 7 负（45 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.50 阶段7 15 队 2×15s vs 三狮
- 运行 15 队 vs 三狮 2×15s（seed 20260730，applyGrowth=false），输出 artifacts/unity-v05-balance-15s-vs-lions.json。
- 结果：15 场全部完赛；三狮 4 胜 7 平 4 负。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.51 阶段7 15 队 2×15s vs 三狮第二种子
- 运行 seed 20260731（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-lions-seed20260731.json；保留 seed 20260730 数据。
- 三狮 seed 20260731：8 胜 6 平 1 负；两 seed 合计 12 胜 13 平 5 负（30 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.52 阶段7 15 队 2×15s vs 三狮第三种子
- 运行 seed 20260801（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-lions-seed20260801.json；保留前两 seed 数据。
- 三狮 seed 20260801：4 胜 9 平 2 负；三 seed 合计 16 胜 22 平 7 负（45 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.53 阶段7 15 队 2×15s vs 飞鸟
- 运行 15 队 vs 飞鸟 2×15s（seed 20260730，applyGrowth=false），输出 artifacts/unity-v05-balance-15s-vs-flying_bird.json。
- 结果：15 场全部完赛；飞鸟 5 胜 7 平 3 负。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.54 阶段7 15 队 2×15s vs 飞鸟第二种子
- 运行 seed 20260731（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-flying_bird-seed20260731.json；保留 seed 20260730 数据。
- 飞鸟 seed 20260731：2 胜 10 平 3 负；两 seed 合计 7 胜 17 平 6 负（30 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.55 阶段7 15 队 2×15s vs 飞鸟第三种子
- 运行 seed 20260801（15 场全部完赛）；输出 artifacts/unity-v05-balance-15s-vs-flying_bird-seed20260801.json；保留前两 seed 数据。
- 飞鸟 seed 20260801：5 胜 2 平 8 负；三 seed 合计 12 胜 19 平 14 负（45 场）。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.56 阶段7 15 队 2×15s vs 多哈哥
- 运行 15 队 vs 多哈哥 2×15s（seed 20260730，applyGrowth=false），输出 artifacts/unity-v05-balance-15s-vs-doha.json。
- 结果：15 场全部完赛；多哈哥 7 胜 3 平 5 负。
- 仍非完整两两对阵/多种子/阵型矩阵；阶段7平衡验收未完成。
## 2026-12-24 V0.5.57 阶段7 15 队完整单循环 210 场基准
- GGOV05BalanceRunner 新增 GGO_BALANCE_ALL=1 完整两两对阵；运行 15 队 × 14 场 = 210 场（2×15s，seed 20260730，applyGrowth=false），全部完赛。
- 输出 artifacts/unity-v05-balance-15s-all.json（210 场）与 artifacts/unity-v05-balance-15s-all-standings.json（积分榜）。
- 积分榜前列：探戈 32 分、森巴 30 分、修罗门 25 分、恶魔之名 24 分、飞轮 20 分；赤足 19 分（3 胜 10 平 1 负）第 6；柏亚斯/军狼/飞鸟垫底。
- 局限：仅 1 seed、2×15s、默认阵型；平衡验收仍未完成。
## 2026-12-24 V0.5.58 阶段7 15 队完整单循环第二种子（210 场）
- 运行 GGO_BALANCE_ALL=1 seed 20260731（2×15s），210 场全部完赛；输出 artifacts/unity-v05-balance-15s-all-seed20260731.json 与 standings。
- seed 20260731 前列：探戈 26 分、三狮 24 分、修罗门 22 分、大黄蜂/恶魔之名 19 分；柏亚斯 5 分垫底。
- 两 seed 合计 420 场：探戈 58 分第 1、森巴/修罗门 47 分、恶魔之名 43 分；赤足 33 分第 9；柏亚斯 14 分第 15（进 6 失 50）。
- 仍仅 2 seed/2×15s/默认阵型；平衡验收未完成。
## 2026-12-24 V0.5.59 阶段7 15 队完整单循环 2×30s（两 seed 420 场）
- 运行 GGO_BALANCE_ALL=1 GGO_BALANCE_HALF=30 seed 20260730 与 20260731；各 210 场全部完赛；输出 unity-v05-balance-30s-all-seed20260730/20260731.json 与合计榜 unity-v05-balance-30s-all-two-seeds-standings.json。
- 两 seed 合计：神盾 58 分第 1、恶魔之名 57、探戈 56、森巴 56、大黄蜂 45；柏亚斯 7 分第 15（1 胜 4 平 23 负，进 18 失 80）；赤足 19 分第 14。
- 统计异常待核实：飞轮 28 场 skillUses=0；神盾仅 8 次；arrayTriggers 仅赤足（232 次）。
- 与 2×15s 对比：神盾 15s 第 7 → 30s 第 1；赤足 15s 第 9 → 30s 第 14；柏亚斯两个时长均垫底。
- 阶段7平衡验收仍未完成；需阵型/战术矩阵与平衡调参。
## 2026-12-24 V0.5.60 阶段7 平衡统计异常核实
- 飞轮 28 场 skillUses=0：飞轮唯一技能「复刻术」(wheel_copy_technique) 状态为 EffectPendingVerification；`GGOSkillSystem.SkillsForPlayer` 默认排除非 Implemented 技能（第 27 行），自动绝招不会选用。属阶段3/4待核实技能缺口，非引擎漏计。
- 神盾 28 场仅 8 次技能使用：神盾 5 张战卡技能多为「待核实/未配置已证实专属绝招」，无 Implemented 常态技能；仅少量通用可释放技能。属待核实数据缺口。
- `arrayTriggers` 仅赤足有（232 次）、其他队 0：战阵/组合仅赤足 9 套独立战阵已实现，其他队无独立战阵。属阶段3/4缺口（新队独立战阵待补）。
- 结论：三项统计异常均已定位为已知阶段3/4内容缺口，已写入 GGO_Final_Balance_Report.md 与 GGO_Final_KnownIssues.md；未改动引擎逻辑。

## 2026-12-24 V0.6.0 阶段4 成长/熟练度/战卡历史统一存档持久化
- 新增 GGOProgressBridge（Snapshot/Apply/CaptureInto/ResetTo）；GGOApp 启动快照基线，LoadGrowth 从统一存档 slot1 读取（旧 ggo_growth.json 仅迁移来源），终场/退出 SaveGrowth 写回统一存档，继续游戏 Apply 恢复，开始新游戏 ResetTo 基线。
- 新增 6 项 V0.6 阶段4测试；核心测试 267/267；Windows 构建 0 errors，71,078,056 bytes；正常启动 8 秒无异常；多球队演示 8/8；真实退出重启 write/read 2/2（GGO_GROWTH loaded entries=79）。
## 2026-12-24 V0.6.1 阶段4 技能熟练度进入真实比赛数值
- 新增 GGOProficiency（Lv1..10，每级 +4%，上限 +36%）：冷却缩短、射门球速/命中/弧线、盘带成功率、抢断/拦截加成、传球精度/速度、扑救成功率/范围、封阻概率全部按熟练度加成；无记录按 Lv1。
- 验证：GGOV06ProficiencyRunner 12/12；核心测试 271/271（新增 4 项）；火焰射球 Lv10 球速 5.990→7.064、冷却 6.00→5.19s。
- Windows 构建 0 errors，71,079,080 bytes；正常启动 8 秒无异常；多球队演示 8/8；真实退出重启 2/2。
## 2026-12-24 V0.6.2 阶段4 技能熟练度明细 UI
- 球队档案界面在成长球员列表下方新增首个成长球员的逐技能熟练度明细（技能名/等级/熟练加成百分比/使用次数，最多 3 项；无记录提示 Lv1 无加成）。
- Windows 构建 0 errors，71,079,592 bytes；正常启动 8 秒无异常；多球队演示 8/8；核心测试沿用 271/271；熟练度专项 12/12。
## 2026-12-24 V0.6.3 阶段5 第二项赛事「群星挑战杯」（8 队淘汰赛可选）
- GGOEventSystem 新增 challenge_cup（8 队：四分之一→半决赛→决赛，7 场，奖励 800 金币+修罗门/复刻/复制术；需先完成并领取新星杯）；Advance 支持 QuarterFinal→Semifinal→Final→Completed（8 队 round 2/3/4），4 队赛制回归不受影响。
- GGOApp ShowEventMenu 新增赛事选择/切换；PlayNext 按下一未赛场次自动配置；奖励文案区分赛事。
- 新增 14 项 V0.6.3 赛事核心测试；总核心测试 285/285；Windows 构建 0 errors，71,082,152 bytes；正常启动 8 秒无异常；多球队演示 8/8；端到端演示 6/6。
## 2026-12-24 V0.6.4 阶段5 第二条原创支线「挑战之路」+ 新任务
- GGOStorySystem 新增 StarRoadChapterId=star_road 与 StarRoadNodes 4 节点（star_01 对话→star_02 比赛vs飞鸟 150→star_03 比赛vs修罗门 250→star_04 镜像/收官 400 金币+解锁飞轮/复刻/复刻术）；需先完成 rookie_road。
- 新增 GGOStoryChapterProgress 与 profile.storyChapters 按章节隔离进度（旧存档兼容），GrantNodeReward 支持球员/技能解锁。
- 新增任务 challenge_champion(400)、star_road_done(200)；共 6 任务，奖励只发一次。
- GGOApp ShowStoryMenu 增加两章切换按钮、当前章节显示、第一章完成后的“体验第二条原创支线”按钮、节点/奖励位置调整。
- 新增 15 项 V0.6.4 剧情测试；核心测试 299/299；Windows 构建 0 errors，71,086,760 bytes；正常启动 8 秒无异常；多球队演示 8/8；端到端演示 6/6。
## 2026-12-24 V0.6.5 阶段3/4 新队独立战阵（8 队 16 套）与数据驱动 AI 站位
- 新增 16 套新队战阵并在 GGODatabaseSeeder.BattleArrays 中加入（总 25），8 队 TeamDef.battleArrayIds 已绑定；战阵数据重新 BuildAll（79 卡/96 技能/6 领队/30 阵型/25 战阵/15 队）。
- GGOBrain.ArrayHint 新增非赤足队数据驱动站位提示（zone 中心、球权/球区前置校验）；防守相位允许新队战阵生效；赤足 9 套保持原行为。
- 验证：GGOV06NewArraysRunner 24/24；核心测试 302/302（新增 3 项 V0.6.5 测试）；Windows 构建 0 errors，71,106,656 bytes；正常启动 8 秒无异常；多球队 8/8；端到端 6/6。
- 仍待完成：柏亚斯/飞鸟/多哈哥/一清/恶魔之名缺独立战阵；新队战阵具体站位/效果需动画核实。

## 2026-12-24 V0.6.6 阶段3/4/7 新队战阵数据重跑平衡矩阵 + 数据校验/导出刷新
- GGOTeamDataTools 校验/导出加入 battleArrays/teamsWithArrays/team.battleArrayIds 与 25 套战阵清单；运行结果 teams=15 cards=79 skills=96 battleArrays=25 teamsWithArrays=9 errors=[]。
- 用重建设置（25 套战阵 + 数据驱动 AI 站位）重跑 15 队完整单循环：2×15s 两 seed 420 场 + 2×30s 两 seed 420 场，全部完赛（每轮 210 场约 44s/80s）。
- 2×15s 两 seed 合计：探戈 50、恶魔之名 47、三狮 44、多哈哥 44、大黄蜂 43、飞轮 42、森巴 42、修罗门 35、神盾 35、赤足 28、军狼 24、飞鸟 23、魔法幻影 16、一清 15、柏亚斯 12。
- 2×30s 两 seed 合计：探戈 58、恶魔之名 53、修罗门 50、神盾 48、大黄蜂 47、飞轮 46、森巴 46、三狮 34、军狼 34、多哈哥 32、赤足 28、一清 24、飞鸟 24、柏亚斯 13、魔法幻影 12。
- 新队战阵真实触发：2×15s 合计 356 次（三狮 72、神盾 56、修罗门 49、魔法幻影 49、大黄蜂 37、探戈 36、飞轮 33、军狼 24）；2×30s 合计 636 次（三狮 123、赤足 120、神盾 99、魔法幻影 87、修罗门 81、大黄蜂 69、飞轮 57、探戈 56、军狼 46）。
- 柏亚斯两种时长均垫底（2×30s 2 胜 7 平 19 负、失 75）；带战阵球队普遍受益（仅修罗门 2×15s 明显下降）；平衡调参仍未实施。

## 2026-12-24 V0.6.7 阶段7 阵型矩阵（30 套阵型 ×14 对手，420 场）
- GGOV05BalanceRunner 新增 GGO_BALANCE_FORMATIONS=1（schema 1.1，新增 formationId/opponentFormationId/tackles/tacklesWon/interceptions/fouls/combos/hm/possMs 字段）；运行 2×15s seed 20260730，420/420 场完赛（约 87s）。输出 artifacts/unity-v05-balance-15s-form.json 与 unity-v05-balance-15s-form-standings.json。
- 阵型榜前列：demon_dragon 28、tango_rose 27、hornet_triangle 27、tango_bloom 26、shura_mirror/samba_siege 24；垫底 baiyasi_iron 5、phantom_spark 7、wheel_counter 9、phantom_illusion 10、yiqing_vortex 10。
- 关键发现：赤足默认 chizu_diamond 12 分 < chizu_wings 20 分（+8）；修罗门默认 shura_ghost 19 < shura_mirror 24；柏亚斯唯一阵型 5 分垫底（进 6 失 28）。
- 球队指标（420 场）：总射门 2192（场均5.22）、射正率 63.8%；传球成功率 38.3%；抢断成功率 40.6%；扑救 755；技能 2211；战阵 419。
- 异常：神盾射正率 98.3%（需复核）、神盾/飞轮技能使用近 0（待核实技能缺口）、飞轮/飞鸟抢断成功偏低；均记录待专项复测。

## 2026-12-24 V0.6.8 阶段7 神盾射正率专项复测
- 新增 GGOV067ProbeRunner.RunShotProbe（artifacts/unity-v067-shotprobe.log）：神盾两阵型 ×6 对手 12 场 2×15s（seed 20260730）逐射探测；shots=49 onTarget=49（1.000），空中霸王 48/48（DMF shooting82 shotAccuracy80）、截击 1/1；autoSkills=false 的单独一场 8/8（2:0），与技能无关。
- 原始 420 行阵型矩阵复核：onTarget≤shots 恒成立（异常 0），神盾合计 114/116。机制：神盾进攻集中于站定中路的空中霸王，正面无压迫射门的落点误差（σ·0.55·Gaussian）小于球门半宽可容许偏差，故几乎全部射正；但门将扑救多，28 场进 10 失 10、胜率 35.7%。
- 结论：非统计 bug，为真实引擎输出与可解释的平衡观察项；未改动引擎数值。飞轮/飞鸟抢断成功率偏低尚未专项复测。

## 2026-12-24 V0.6.8 阶段7 神盾射正率专项复测 + 2×30s 阵型矩阵（420 场）
- 新增 GGOV067ProbeRunner 逐射探测（artifacts/unity-v067-shotprobe.log）：神盾 2 阵型×6 对手 12 场 shots=49/onTarget=49；空中霸王 48/48；autoSkills=false 单场 8/8（2:0）。定位：中路站定射门误差小于门框半宽，门将仍大量扑出（28 场进 10 失 10、胜率 35.7%）；原始 420 行 onTarget≤shots 恒成立、合计一致，非统计错误。未改数值。
- 运行 2×30s 阵型矩阵（GGO_BALANCE_FORMATIONS=1，seed 20260730，约 149s）：420/420 场完赛；输出 artifacts/unity-v05-balance-30s-form.json 与 unity-v05-balance-30s-form-standings.json。
- 2×30s 阵型榜：tango_bloom 31、demon_dragon 31、tango_rose 27、samba_siege 25、shura_mirror/ghost 24；垫底 phantom_illusion 5、baiyasi_iron 6、phantom_spark 9、lions_mirror_lunar/chizu_fortress 12。
- 2×15s 与 2×30s 排名多处翻转（tango rose/bloom、shen_dun fortress/high_ball、wolf sniper/normandy、wheel counter/corner、chizu diamond/wings）；赤足默认 diamond 仅在短时 2×15s 明显偏弱，故暂不调默认阵型。柏亚斯两种时长均垫底。
- 2×30s 合计（主队口径）：射门 4404（10.49/场）、射正 2942（66.8%）；传球 10189/成功 3861（37.9%）；抢断 2501/成功 1076（43.0%）；扑救 1644；技能 4181；战阵 759；犯规 165。神盾射正率 96.8%（2×15s 98.3%）为跨时长稳定观察项；飞轮/森巴/军狼/飞鸟抢断成功偏低原因未定位，待专项复测。

## 2026-12-24 V0.6.9 阶段7 抢断成功转化率专项复测
- 新增 GGOV068TackleProbeRunner（artifacts/unity-v068-tackleprobe.log）：15 队各作为主队 vs 其余 14 队（2×15s，seed 20260730，autoSkills=true，默认阵型）统计 tackle 事件与 summary。
- 结果（14 场/队）：飞鸟 33 抢断 3 成功（9.1%）、飞轮 27/5（18.5%）、一清 32/6（18.8%）、幻影 50/9（18.0%）、柏亚斯 73/19（26.0%）、森巴 20/7（35.0%）、神盾 21/8（38.1%）、大黄蜂 38/15（39.5%）、多哈哥 85/37（43.5%）、军狼 18/8（44.4%）、三狮 35/16（45.7%）、恶魔之名 60/30（50.0%）、探戈 67/39（58.2%）、赤足 58/34（58.6%）、修罗门 73/46（63.0%）。
- 理论自动抢断概率：飞鸟 7.6%、飞轮 15.5%、军狼 16.1%、森巴 18.7%、恶魔之名 22.4%、多哈哥 24.2%、探戈 23.4%、赤足 22.7%；防守属性均值（非门将）：飞鸟 tackling50.5/str68.5/def56.5 最低，飞轮 58.5/72.0/63.5，军狼 54.5/81.0，森巴 68.5/75.5。
- 高成功队中有必成功技能抢断（修罗门 35/35、探戈 30/30、恶魔之名 24/24、赤足 22/22、多哈哥 22/22、柏亚斯 11/11）；飞鸟/飞轮/森巴/军狼/一清/幻影技能抢断=0（无已实现防守技能或复刻术未实现）。
- 结论：抢断成功率偏低与防守属性+无已实现防守技能一致，非统计错误/引擎缺陷；为观察项（1 seed、14 场/队小样本），未改数值。

## 2026-12-24 V0.6.10 阶段7 2×15s 阵型矩阵第二 seed + 两 seed 合并榜
- 运行 GGO_BALANCE_FORMATIONS=1 seed 20260731（420 场，约 77s 完赛），输出 artifacts/unity-v05-balance-15s-form-seed20260731.json；发现首轮 form.json 被覆盖，按 seed 存档并重跑 seed 20260730 恢复（420 场，榜与 V0.6.7 一致）。
- 两 seed 合并（每阵 28 场）积分榜存 artifacts/unity-v05-balance-15s-form-two-seeds-standings.json。前三并列 50：tango_bloom、samba_flow、wheel_corner；doha_lion_claw 48、tango_rose 46、lions_lunar_siege 46、shen_dun_high_ball 44。
- 赤足三阵型 32/30/26（diamond 最高），柏亚斯 baiyasi_iron 14 分仍垫底集团；单 seed 排序波动大（demon_dragon 首 seed 28 → 两 seed 38；tango_bloom 首 26 → 两 seed 50），需合并多 seed 判断。未调参。

## 2026-12-24 V0.7.0 阶段7 正式版本号/主菜单版本显示与玩家操作说明
- PlayerSettings.bundleVersion 1.0 → 0.7.0（GGOArena_Data/app.info 实测 version 0.7.0）；主菜单副标题显示 `单机版 · 选择入口 · V0.7.0`（Application.version）。
- 新增 docs/GGO_Player_Manual.md：启动/主菜单/赛事/剧情/任务说明、对局热键（通用/未接管教练指令/接管实时操控）、流程要点与已知限制；热键逐条核对 GGOApp.cs 输入段。
- Windows 构建 0 errors，71,106,656 bytes（V0.7.0）；正常启动 8 秒无异常；多球队演示 8/8；端到端演示 6/6。

## 2026-12-24 V0.7.0 阶段7 发布文档补充（操作/配置/存档位置/发布说明）
- 新增 docs/GGO_Player_Manual.md、docs/GGO_Configuration_Guide.md、docs/GGO_Save_Location.md；GGO_Release_Notes.md 追加 V0.7.0 候选版条目（版本号/bundleVersion/app.info 实测、构建 126 文件 71,106,656 bytes、测试、内容摘要、已知问题、候选声明）。
- 确认 `%USERPROFILE%\AppData\LocalLow\GGO Prototype\GGO 超智能足球\` 实际存档目录存在 ggo_save_slot1.json/.bak、ggo_growth.json、reports/。

## 2026-12-24 V0.7.0 阶段7 验收文档同步 + 构建产物核对
- GGO_Final_Feature_Acceptance.md 更新为 V0.7.0 候选状态；GGO_Release_Notes.md 重写为 V0.7.0 候选版；GGO_Final_Release_Checklist.md 勾选平衡基准/候选构建/说明文档，保留“最终人工点击全流程验收/最终回归与正式发布签字”未完成。
- 核对构建目录：126 文件、71,106,656 bytes；app.info 为 GGO Prototype / GGO 超智能足球（bundleVersion 0.7.0 已在 ProjectSettings 中）。

## V0.7.1（2026-12-24）V0.7.0 构建上完整演示回归（全部在当前候选版构建上实跑）
- `-autodemo -capture -half=30`：15/15 ok（3:0；射门14/6、传球25/22、扑救3/4、绝招20/8、战阵4、进球3）——50s 完成。
- `-featuredemo -capture`：14 项 ok / `feature_demo_complete => ok`（日志含一行非 ok 正文属正常输出，非失败项）——22s 完成。
- `-controldemo -capture`：9/9 ok（接管→前进→冲刺→传球→蓄力射门→跟随镜头→**主动抢断成功夺回球权**→释放 AI→完成）——36s 完成。
- `-namedemo -capture`：8/8 ok（比赛可见/暂停隐藏/恢复可见/中场覆盖层/下半场可见/报告覆盖层/重开可见/完成）。
- `-teamdemo -capture`：8/8 ok（球队选择覆盖层/森巴/三狮作对手/森巴vs三狮/三狮vs森巴/锁定球队展示/完成）。
- `-e2edemo`：6/6 ok（新游戏/存读档/赛事流程/剧情任务流程/进度持久化/完成）。
- `-e2erestart=write/read`（真实两次进程退出重启）：2/2 ok（write_saved + read_restored；两次日志均 `GGO_GROWTH loaded entries=79`、退出 `GGO_GROWTH saved player count=12`）。
- `-perfdemo`（V0.7.0 构建）：3 场 2×5s 连续赛全部完成——match_1 avgMs=16.78 gcDelta=42 peakMemMB=11.9；match_2 avgMs=16.72 gcDelta=76 peakMemMB=16.4；match_3 avgMs=16.73 gcDelta=111 peakMemMB=16.4；maxMs=3496.56（首帧）；`perf_demo_complete => ok`。
- `-camerademo`（V0.7.0 构建）：12 次镜头切换完成——avgMs=25.21 maxMs=3503.98 samples=424 gcDelta=17 peakMemMB=11.3；camera_demo_complete ok。
- `-longperfdemo`（2×45s，V0.7.0 构建）：avgMs=16.75 maxMs=3504.89 samples=600 gcDelta=198 peakMemMB=11.8；long_perf_complete ok（约 110s）。
- `-longperfdemo90`（2×90s，V0.7.0 构建）：avgMs=16.80 maxMs=3493.60 samples=600 gcDelta=378 peakMemMB=11.4；long_perf90_complete ok（约 200s）。
- 正常主菜单启动 8 秒：无异常；`GGO_GROWTH loaded entries=79`；构建 0 errors，71,106,656 bytes；核心测试沿用 302/302（本轮未改运行时逻辑，仅文档/回归记录）。
- 结论：V0.7.0 候选构建上所有演示与性能脚本均已**在当前构建实跑通过**（不再引用旧版本数据）；阶段7 仍未完成的是“真人在桌面 UI 上逐步点击”的人工验收与发布签字（API 会话无交互桌面人工验收条件，已记录为待办）。

## 2026-12-25 V0.7.2 阶段7 UI 按钮驱动全流程验收（真实 Button.onClick）+ 发现并修复 3 项缺陷
- 新增 GGOAppUiFlow.cs：`-uiflowdemo`（写阶段）与 `-uiflowdemo=read`（独立进程读阶段），通过 GameObject 查找活性按钮并调用真实 Button.onClick（不绕过 UI 校验/路由；注意并非真人桌面鼠标操作）。
- 写阶段 35/35 ok（约 81s）：主菜单 9 入口可见且显示版本；点击开始新游戏→创建 slot1；球队选择覆盖层→点选森巴队卡（5 首发 samba_siege）；点守门员战卡看资料；ToggleBox 卸下/装回；点阵型 samba_flow；点领队高迅；点时长 2×30s；战箱库开/关；点 StartMatch 进入比赛（samba vs baiyasi）；点 Cmd_shoot 发教练射门指令；个人指令面板开/关；阵型按钮；切换战术 AllAttack→Standard；暂停→继续；点 TakeoverBtn 接管（samba_wuji/wuji）→W/Shift 移动冲刺（0.314m/stamina 78.9）→盘带→传球给无极（1.1m）→蓄力 85% 射门→释放控制权；点 UI 释放绝招成功；中场覆盖层→开始下半场→终场报告→点导出 JSON→返回部署界面。结算：玩家档案 matches=1（胜/平/负与字段一致）、成长 10 名球员有记录、球队档案 samba:1 + baiyasi:1；两进程真实退出后 read 读取 `uiflow_slot`：matches/W-D-L/GF-GA、球队档案 samba=1/all=2、成长 entries=79（10 人成长值恢复）均还原。
- read 阶段 13/13 ok：主菜单→设置/赛事/剧情/任务/档案 5 个菜单按钮均可打开并返回；点击「继续游戏」→部署界面；读取 UI 验收槽记录一致（随后清理）。
- **发现并修复的缺陷**：
  1. `GGOMatchEngine.IssueCommand(0,null,Shoot)` 全队指令因 `HumanMachine.AddSync(targetId=null, 1.5f)` → Dictionary 空 key 抛 ArgumentNullException（被 GGOApp 日志/UI 静默）→ 修复：GGOHumanMachineSystem.AddSync 对空 playerId 直接返回；新增核心回归测试「全队射门指令不抛空引用并下发成功」306/306。
  2. 正常游玩（非演示）终场从未调用 `GGOSaveSystem.RecordMatch`，档案 matches/胜平负/进球/失球/时长与「首胜/累计 3 球」任务不更新 → 新增 `RecordActiveProfileResult` 于终场写入档案并 RefreshQuests+保存；UI 流程实测 matches=1、W/D/L 一致、首胜/进球任务可解锁。
  3. 脚本化演示模式结束后仍把演示比赛写入 slot1 档案/任务/球队档案，污染真实存档（实测 slot1 matches 0→1、任务 3 项）→ 终场记录用 `ScriptedDemoActive` 门控（仅 uiFlowDemo 写）；重新验证 `-controldemo`/`-autodemo` 后 slot1 保持 matches=0/金币100/仅解锁探戈任务。演示写 slot1 的临时记录已从备份还原（slot1 当前 matches=0, coins=100, quests=unlock_tango, archives=2）。
  4. `-autodemo` 组合绝招步骤在前一段动作硬直未结束时就尝试释放 → 偶发 `combo_twin_star_shot => fail:动作硬直中`；添加 waits up to 2.5s for real actionLock/possession（不绕过校验）→ 复跑 15/15 通过。
- 最终构建 V0.7.2：Succeeded，0 errors，71,131,232 bytes；bundleVersion 0.7.2，主菜单显示 V0.7.2。
- V0.7.2 构建复跑：核心 306/306；autodemo 15/15；featuredemo 14/14+complete；controldemo 9/9（主动抢断成功）；namedemo 8/8；teamdemo 8/8；e2edemo 6/6；真实退出重启 2/2（GGO_GROWTH saved player count=17）；uiflow write 35/35、read 13/13；正常主菜单启动 8 秒无异常、无空引用。
- 说明：此验收由 API 会话以真实 UI 按钮的 onClick 驱动，覆盖所有可点击控件路径与状态/存档校验；不等同于真人在交互桌面上的鼠标操作，最终「人工点击」签字项仍保留在发布清单。

## 2026-12-25 V0.7.3 阶段4 曲坠弹地射球真实弹道（drop/bounce）+ 运行时演示
- 新增 `GGOSkillDef.dropGravity/bounceDamp/bounceSideKick/bounceVYScale` 与 `GGOActiveShot` 弹道快照；`StepBall` 实现飞行中额外下坠、首次触地水平衰减(1-bounceDamp)、一次性横向偏折及唯一 `skillTrajectoryChange` 事件；仅该技能射门生效，普通射门/传球不受影响。`GGODatabaseSeeder` 曲坠弹地射球改为 `Implemented`（参数 5.5/0.2/0.22/0.82，非官方游戏设计建议，待动画核对），无极可用绝招由 2 增至 3，AI 自动对局实测出脚。
- 专项 `GGOV073CurveDropRunner`（`artifacts/unity-v073-curvedrop.log`）**11/11 PASS**：A/B 同种子同起脚：曲坠首次触地 t=0.225s vs 对照 0.267s；apex 0.0618 vs 0.0671m；触地水平速度 3.681 vs 4.554 m/s（触地前 5.044）；vz -0.442 vs -0.850；事件恰一次；普通射门不启用不写事件；带曲坠的森巴自动对局 2:1 完赛且曲坠出脚 1 次。
- 核心测试 **312/312**（新增 6 项 V0.7.3 回归，原 306 全过）；BuildAll 重建 ScriptableObject 资产成功（79 卡/96 技能/30 阵型/25 战阵/15 队）。`bundleVersion=0.7.3`，Windows 构建 Succeeded 0 errors 71,140,096 bytes。
- 新增 `-curvedropdemo` 运行时演示（真实构建，`GGOAppCurveDropDemo.cs`）：`artifacts/unity-curvedrop-smoke.log` **9/9 ok**（setup samba/siege/高迅；UI 路径选中并 CastSelectedSkill cast；离地飞行速度 5.19m/s、apex 0.062m；出脚后 167ms 首次弹地 `skillTrajectoryChange=1`；自然完赛 2×15s 3:0）。
- V0.7.3 构建回归：autodemo 15/15、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2e 6/6、真实 e2erestart 2/2。全部演示不写用户存档：slot1 matches=0/金币100/仅 unlock_tango/档案2条 保持。
- 剩余 `EffectPendingVerification` 技能 **11 项**；报告 `docs/GGO_CurveDropBounceShot_V073.md`；`docs/GGO_Player_Manual.md`、`docs/GGO_Configuration_Guide.md` 更新至 V0.7.3 并登记 `-curvedropdemo`。

## 2026-12-25 V0.7.4 阶段4 第二批技能效果实现（待核实 11 → 5）
- 极地急转 Implemented：`GGOSkillDef.sharpCutDegrees=120`；`GGOSkillSystem.Activate` Dribble 分支按速度方向生成 ±120° 两候选、选择离最近对手更远的空当侧真实改写 `player.vel`（上限 maxSpeed×1.25），写 `rapidTurn` 事件；沿用 1.8s 盘带速度×1.25/抗抢断 0.25/转向+95（turnRate×1.95）与到期恢复。实测 vel (1.2,0)→(-0.750,-1.299)，偏转 120°。
- 全弯月扫堂/弯月扫堂腿 Implemented：把原先只存不用的防守字段接入真实判定——`GGOSkillDef` 新增 `defenseAutoTackleSeconds`（全弯月 0.6/扫堂腿 0.4）、`defenseInterceptCatchBonus`（0.08/0.05）、`defenseReachMeters`（0.08/0.05）；`GGOMatchEngine` 来球触及半径用 `ActiveInterceptReachBonus`、拦截传球接球概率用 `AutoInterceptCatchChance`、无球自动抢断概率用 `AutoTackleAttemptChance`、`DeflectBall` 在激活技能带 knockback 时加甩出球速、`ExecuteSkillTackle` 范围加 defenseReachMeters。实测（穿云箭）：全弯月 触及 0→0.240m、自动抢断概率 0.07345→0.11752(×1.60)、接球概率 0.232→0.309、抢断范围+0.192、成功率+0.300；扫堂腿 触及 0→0.146m、×1.40、0.232→0.280、+0.160/+0.250。
- 狙击轨迹 Implemented：`GGOSkillDef.sniperTrajectory=true, sniperAccuracyBonus=16, sniperRouteSeconds=3.0`；释放后为队友设置 3.0s 精度辅助（`sniperAccuracyUntil/Bonus`），`ExecuteShot` σ 减 `bonus×0.004` 并写 `sniperAssist` 事件，`Skills.Update` 到期清除。实测 4 名队友 +16/约 3000ms；受辅助导弹真实起脚有 sniperAssist、对照组无；首脚横向 vel −0.011 vs −0.086；到期清零。
- 熔岩封阻/铁甲流星锤 状态由 EffectPendingVerification 升为 Implemented（核验既有真实消费链：Block 前摇→TryBlockShots 真实封阻判定/成功后 counterBoostUntil 4s 反击窗口；双人组合同步 85/前摇 0.6s/力量×1.8/失败失衡）。升级后进入潜龙/流星的可用列表（分别 9 项含 lava_block 与 titan_meteor_hammer）。
- 更新旧核心断言（V0.5 复制术/复刻术/狙击轨迹）：复制/复刻保留待核实，狙击轨迹改为已实现真实路线辅助参数校验。
- 核心 **326/326 PASS**（V0.7.4 新增 14 项）；BuildAll OK；V0.7.4 Windows 构建 Succeeded 0 errors 71,146,744 bytes（bundleVersion 0.7.4）。V0.7.4 构建回归：autodemo 15/15、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9。全部演示后 slot1 未被写入（matches=0/金币100/仅 unlock_tango/档案2条）。
- 剩余 `EffectPendingVerification` **5 项**：剑道连击波（二刀流）、火狮爪阵、三人蜂群迭影射球、复制术、复刻术。报告 `docs/GGO_SkillEffects_V074.md`。

## 2026-12-25 V0.7.5 阶段4 第三批技能效果实现：剩余 5 项待核实 → 0
- **剑道连击波（飞鸟·隼）/火狮爪阵（多哈哥 3 人）/三人蜂群迭影射球（大黄蜂 3 人）** 均 Implemented：新增通用真实参数 `launchVY`（覆盖默认升力给自定义垂直初速）、`launchHorizontalScale`（水平速度缩放）、`launchExtraGravity`（`StepBall` 消费的额外飞行重力）、`multiHitFollowUps`/`multiHitIntervalSeconds`/`comboSequencer`。实测调校后：剑道 launchVY=4.4/水平×0.92/额外重力2.6（轨迹顶点 0.812m > 门框 0.5m，为越顶下坠弧线）；火狮爪阵 launchVY=4.5/水平×0.90/额外重力3.0（核心实测前摇后出脚 vy≈4.39、follow=1、comboUses=1；汉雷远离时组合校验拒绝）；蜂群 launchVY=0.9/水平×0.95/额外重力2.5、follow=2、间隔0.14s（核心实测出脚 vy≈0.80、follow=2）。
- **真实后续波**（`GGOMatchEngine.ProcessComboFollowUps`，每 Tick 在 `ResolveBallInteractions` 前调度）：首波只排队，`ComboWaveArmed` 初始 false，仅在 ①门将扑出脱手（SaveByKeeper deflect 分支）或 ②固定射门/技能射门被封阻改变方向（TryBlockShots 成功分支）置 true；门将抱住、神盾完美挡出、进球、开球/重启、有人重新控制球（GainLooseBall/GainFromInterception/ExecutePass）都 `CancelComboFollowUps`。到间隔且无人控球时由原射手在门前（距底线约 0.72–1.02m）用同技能真实重新起脚并进入正常 TryKeeperSaves/TryBlockShots/CheckGoal 判定（非直接加分），写 `comboWave` 事件、累计 shots/shotsOnTarget；第二/三波威力逐波 ×0.93。修复了初版在 ExecuteShot 排队时误置 armed=true 导致未经扑救即触发的缺陷（核心用例曾捕获 comboWave 无 save 事件；修复后同 seed 如实无 comboWave/无 save、仅到门线/边框正常事件）。
- **复制术（修罗·复刻）/复刻术（飞轮·复刻）** Implemented：`learnsOpponentSkill=true`、`learnRadiusMeters=1.8`（×AiDistanceScale 2.5 ≈ 4.5m）、`learnedSkillSeconds=12`、`learnedSkillPower=0.8`、`learnedSkillCooldownSeconds=5`。引擎 `LastObservedCast` 记录每次真实 Activate 的 skillId/playerId/team/clockMs（复制类先读取旧记录再按需更新）；`GGOSkillSystem.LearnFromOpponent`：仅对方、未超龄、来源在观察半径内、且为射门/盘带类时写入学习者 `learnedSkillId/learnerFrom/learnedSkillUntil/learnedSkillPower` + `skillLearned` 事件。`ReuseLearnedSkill`（玩家 UI 按钮 `ReuseLearned`/K 键 `TryReuseLearnedSkill`；AI `GGOBrainRequest.LearnedReuse` 请求，射门 0.20×shotAppetite/盘带 0.14×dribbleFlair 概率）经 `CheckReuseEligibility`（记录有效/未冷却/比赛中/持球/能量≥10）后：射门类 `learnedShotScale=0.8` 使 `ExecuteShot` power×0.8、speedMult×(0.6+0.4×0.8) 并真实出脚，写 `skillReused`；盘带类进入 activeDribble 并按 power 缩放速度/抗抢断；消耗一次记录与 10 能量并施加 5s 复刻冷却；复刻不更新 LastObservedCast 避免互学循环。原盘带强化（2.0s、×1.25、抗抢断 0.25、转弯85）保留。UI 底栏新增复刻按钮，每帧按己方是否有学会者/是否就绪显示技能名或“未就绪”并设 interactable。
- 核心 **345/345 PASS**（新增 19 项 V0.7.5；更新旧的 V0.5/V0.7.4 pending 断言两条）；实测：五招进入各自可用列表；复制术学习 fire_shot（范围内 learn、远处不 learn、自身盘带仍生效）；cobra_shot 复刻出脚 power=1.040、speed 4.53m/s、skillReused 事件、仅一次后拒绝、飞轮复刻术学习 cobra_dribble。
- BuildAll OK；V0.7.5 Windows 构建 Succeeded 0 errors 71,160,240 bytes（bundleVersion 0.7.5）。V0.7.5 构建回归：autodemo 15/15（5:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.5）。用户存档 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。
- 技能库 96 项全部 Implemented（EffectPendingVerification=0、DocumentedPending=0）。报告 `docs/GGO_SkillEffects_V075.md`。

## 2026-12-25 V0.7.6 阶段4 运行时演示（-combodemo / -learnedsdemo）+ UI 文字溢出修复
- 新增 `GGOAppSkillV076Demo.cs`：`-combodemo`（飞鸟队真实部署/开赛，真实底栏按钮释放剑道连击波：skillCast 0→1、出脚时后续波排队 queueAtLaunch=1/total=1、轨迹最高 0.811m（门框 0.5m）、最大垂直速度 4.30m/s；真实判定下本场 1:0，门将未触碰→后续波按规则取消，无凭空追加攻门）8/8 ok；`-learnedsdemo`（修罗门真实部署/开赛，对手眼镜蛇真实释放 cobra_shot；真实底栏按钮释放复制术→learnedSkillId=cobra_shot/来源 baiyasi_cobra/有效至 13629ms/skillLearned 事件；约 0.45s 后底栏“复刻”按钮 label=`复刻:魔蛇射球 (K)` interactable=True；真实点击 `ReuseLearned` 按钮→skillReused 0→1、ActiveShot.skillId=cobra_shot、power=1.040、记录消耗；按钮随后 label=`复刻 (K)` interactable=False）10/10 ok。两演示均纳入 ScriptedDemoActive 门控，不写用户存档。
- 修复截图发现的 UI 缺陷：V0.7.5 把复制术/复刻术长说明写进 `sourceStatus`（技能卡底部显示），1600×900 下文字溢出压到“释放选中绝招（R）”按钮；改为短 sourceStatus + 长说明移入 verificationNote，BuildAll 重建资产并重建后截图确认不再溢出。
- 核心 **345/345**（未改核心规则）；V0.7.6 构建 Succeeded 0 errors 71,170,456 bytes（bundleVersion 0.7.6）。V0.7.6 构建回归：autodemo 15/15、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:out_of_range（抢断距离窗口抖动）复跑 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.6）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。报告 `docs/GGO_SkillEffects_V076_Runtime.md`。

## 2026-12-25 V0.7.7 阶段4 运行时补证：门将脱手 → 剑道连击波第二波（-combodropdemo）+ autodemo 稳定性修复
- 新增 `-combodropdemo`（`GGOAppSkillV076Demo.cs` RunComboDropDemo，纳入 ScriptedDemoActive 门控）：Time.timeScale=0 手动确定性 Advance，逐 seed 重开真实比赛（飞鸟 vs 柏亚斯，autoSkills=false，DebugHoldAll，门将默认站位），engine.CastSkill 真实释放剑道连击波。实测 9/9 ok：多数 seed 门将未触碰/未进球→无 comboWave；**seed 20260817 save=True hold=True → wave=False pending=0（抱住即取消）**；**seed 20260866 save=True drop=True hold=False → wave=True waveCount=1，saveTick=162、waveTick=184，间隔 22 ticks≈0.18s，comboWaveEvents=1、skillLaunchEvents=1、wavesDone=1、pending=0、比分 0:0**。首次在真实构建运行时实证“脱手→第二波 / 抱住→取消”正反两例。截图 `artifacts/unity-combodrop-shots/01-drop-followup-wave.png`；日志 `artifacts/unity-v077-combodropdemo.log`。
- 修复 `-autodemo` 组合绝招步骤时序抖动：V0.7.7 构建上连续两次 `combo_twin_star_shot => fail:动作硬直中`（V0.7.6 曾 15/15）。根因为 CastSelectedSkill 后固定等 0.12s 检查 ActiveShot，而 twin_star_shot 有前摇，0.12s 时 ActiveShot 尚未生成，日志转而读取 GetSkillEligibility 得到前摇动作锁。修复：改为等待真实 ActiveShot 出现（最多 0.9s，每 0.03s 检查，不绕过校验）。修复后最终 V0.7.7 构建 `-autodemo -half=30` 连续两次 **15/15 ok**（5:0 与 2:1；combo_twin_star_shot 均 ok）。
- 核心 **345/345**（未改核心规则）；V0.7.7 构建 Succeeded 0 errors 71,174,552 bytes（bundleVersion 0.7.7）。最终构建回归：combodropdemo 9/9、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15×2、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.7）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。报告 `docs/GGO_SkillEffects_V077_DropFollowUp.md`。

## 2026-12-25 V0.7.7 阶段6 性能复测 + 阶段4 平衡两 seed 复测（只测量不调参）
- **阶段6 性能（V0.7.7 构建 71,174,552 bytes）**：`-perfdemo` 3 场连续 2×5s：avgMs 16.73/16.72/16.71、maxMs 3482.49、samples 600×3、gcDelta 36/69/94、peakMemMB 12.1/16.5/17.1，complete ok；`-camerademo`（每 0.5s 切镜头×12）：avgMs 25.25、maxMs 3490.36、samples 421、gcDelta 19、peakMem 11.5，complete ok；`-longperfdemo` 2×45s：avgMs 16.75、maxMs 3489.16、samples 600、gcDelta 192、peakMem 11.6，complete ok；`-longperfdemo90` 2×90s：avgMs 16.76、maxMs 3533.78、samples 600、gcDelta 382、peakMem 11.6，complete ok。解读：常规/长时对局平均≈16.7ms（60fps）；镜头频繁切换 25.25ms（≈40fps）为已知较重负载未优化；maxMs≈3.5s 为启动/首帧加载峰值（监控从启动即采样，未剔除首帧），如实保留。报告 `docs/GGO_Performance_V077_Acceptance.md`；日志 `artifacts/unity-perf-smoke-v077.log`、`unity-camera-smoke-v077.log`、`unity-longperf-smoke-v077.log`、`unity-longperf90-smoke-v077.log` 及对应 `unity-player-*-v077.log`。
- **阶段4 平衡复测（15s 半场 × 全战阵 × 两 seed 20260730/20260731 = 840 场，420/420 完赛 ×2）**：旧基线备份 `artifacts/pre-v077-unity-v05-balance-15s-form-seed*.json`；新数据 `artifacts/unity-v05-balance-15s-form-seed20260730.json`、`...20260731.json`；积分榜 `artifacts/unity-v05-balance-15s-form-v077-two-seeds-standings.json`。两 seed 合并积分（新 vs 旧）：tango 232/226、shura 198/182、demon 177/200、samba 174/187、lions 174/172、shen_dun 172/175、chizu 154/153、hornet 153/150、doha 146/161、wheel 128/164、flying_bird 120/128、wolf 119/94、yiqing 106/99、baiyasi 84/74、phantom 59/54。行为计数：wheel 绝招 0→192（`wheel_copy_technique` 升级 Implemented 后进入 AI 自动释放），射门 605→574、射正 532→489、被扑救 210→226，积分 −36；shura 射正 574→622、积分 +16；doha 组合 0→35、hornet 组合 0→69；demon 行为计数接近（射门 976→951、射正 586→585）积分 −23 更可能为 RNG/相对强弱变化。**本轮未调任何平衡数值**；wheel 的 AI 复制技释放收益列为下一轮优先 A/B 项。报告 `docs/GGO_Balance_V077_TwoSeed.md`。

## 2026-12-25 V0.7.8 阶段4 平衡 A/B：AI 复制术/复刻术释放规则（三臂各 840 场）+ 落地 purposeful 规则
- 新增 `GGOMatchConfig.aiSkipsCopySkills`（默认 false，仅 A/B/调试；`GGOV05BalanceRunner` 读 `GGO_BALANCE_NO_COPY_AI=1` 输出 `-nocopyai` 后缀）；新增 `GGOSkillSystem.HasLearnableOpponentCast(engine,player,skill)`（与 LearnFromOpponent 同一套条件：对方、未超龄、来源在观察半径内、射门/盘带类）；`GGOBrain.OnBall` 对 `learnsOpponentSkill` 技能改为：仅当 `learnedSkillId` 为空且 `HasLearnableOpponentCast` 为真时才由 AI 主动释放（已学会后不再空放；仍可自动复刻已学招式；玩家手动不受限）。
- 三臂 A/B（15s 全战阵 × 两 seed 20260730/20260731，每臂 840 场）：on（V0.7.7 原行为）/ off（AI 跳过复制+自动复刻）/ purposeful（V0.7.8 新规则）。两 seed 合并积分 purposeful/on/off：tango 233/232/232、demon 179/177/176、shura 178/198/191、lions 176/174/174、samba 175/174/179、hornet 163/153/162、shen_dun 158/172/158、wheel 157/128/161、chizu 154/154/155、doha 147/146/148、flying_bird 121/120/122、wolf 116/119/115、yiqing 112/106/108、baiyasi 83/84/81、phantom 55/59/56；合计 2207/2196/2218。行为计数：wheel 绝招 67/192/0、射门 564/574、射正 459/489、进/失 75/55 vs on 62/53；shura 绝招 900/894/920、射正 548/622、进/失 73/26 vs on 80/24。
- 结论：wheel 下滑与 AI 释放 `wheel_copy_technique` 强相关（off 161、purposeful 157、on 128；purposeful 相对 on +29、接近 off −4）；shura 在 purposeful 下降 20 分（198→178），与其复制术同时是强力盘带技、限制释放后盘带收益减少一致（off 191 说明 198 可能含 RNG 偏高）；整体三臂 ±1% 属小样本/RNG 量级。落地 purposeful 规则为 V0.7.8 默认 AI 行为；**未改任何技能数值/概率**；shura 盘带收益权衡列为下一轮 A/B 项。报告 `docs/GGO_Balance_V078_AiCopyAB.md`；三臂合并 `artifacts/unity-v05-balance-15s-form-v078-ab-copyai.json`。
- 核心新增 4 项 `V078AiCopyRuleTests` → **349/349 PASS**（`artifacts/unity-tests-v078c.log`）。V0.7.8 构建 Succeeded 0 errors 71,175,068 bytes（bundleVersion 0.7.8）。V0.7.8 构建回归：combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15（3:0）、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.8）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。

## 2026-12-25 V0.7.9 阶段4 平衡 A/B（阴性结果，已回退）：已学会后把复制术/复刻术当盘带技释放的概率缩放无效
- 假设：V0.7.8 purposeful 规则使 shura 少了复制术的盘带收益（−20），放宽“已学会后仍可当盘带技释放”的概率可恢复 shura。临时实现 `GGOMatchConfig.aiCopyDribbleAfterLearnScale`（默认 0.35）+ `GGOBrain` 分支 + runner `GGO_BALANCE_COPY_DRIBBLE_SCALE` 环境变量；核心新增 1 项断言 → 350/350 PASS（`artifacts/unity-tests-v079.log`）。
- 实测：scale 0.35 两 seed 840 场（420/420 完赛 ×2）输出与 purposeful 基线 **SHA256 完全相同**（seed 20260730 `0B6F137F558C…`、seed 20260731 `D9332998E45C…`）；scale 1.0 单 seed 420 场同样与 purposeful **SHA256 完全相同**。wheel 157、shura 178、合计 2207 逐队全部一致。
- 原因：AI 学会后 `learnedSkillId` 很快被 `LearnedReuse`（0.20×shotAppetite / 0.14×dribbleFlair）消耗清空，等不到下一次“把复制术当盘带技释放”的决策；该分支在自动对局中是死分支。
- 处理：**全部临时改动已 `git checkout --` 回退到 V0.7.8 提交（a60379d）**，工作区干净；V0.7.8 构建（71,175,068 bytes）与代码一致，无需重建；未改任何技能数值。shura −20 仍未有定论（可能 RNG 或首次学习释放次数减少），在缺少更强信号前不继续调参。报告 `docs/GGO_Balance_V079_CopyDribbleScale.md`。

## 2026-12-25 V0.7.8 阶段4 平衡 30s 半场两 seed 复测（全战阵 840 场，只测量未调参）
- 运行 `GGO_BALANCE_FORMATIONS=1 GGO_BALANCE_HALF=30 GGO_BALANCE_SEED=20260730/20260731`（V0.7.8 代码 purposeful 规则），各 420 场完赛，共 840 场。新数据 `artifacts/unity-v05-balance-30s-form-seed20260730.json`、`...20260731.json`；合并积分榜 `artifacts/unity-v05-balance-30s-form-v078-two-seeds-standings.json`；PPG 表 `artifacts/unity-v05-balance-30s-form-v078-ppg-table.json`；旧 30s 基线备份 `artifacts/pre-v078-unity-v05-balance-30s-form.json`（单 seed 420 场，pre-V0.7.3）。
- 30s 两 seed 合并积分：tango 266（PPG 2.375）、shen_dun 204（1.821）、demon 199（1.777）、lions 199（1.777）、shura 181（1.616）、samba 175（1.562）、chizu 164（1.188）、hornet 163（1.455）、wheel 156（1.393）、doha 149（1.330）、wolf 132（1.179）、yiqing 125（1.116）、flying_bird 122（1.089）、baiyasi 57（0.663）、phantom 38（0.339）。
- 对比旧 30s 基线 PPG：tango 2.25→2.375、shen_dun 1.714→1.821、demon 1.982→1.777、lions 1.25→1.777、shura 1.732→1.616、samba 1.804→1.562、chizu 1.029→1.188、hornet 1.304→1.455、wheel 1.571→1.393、doha 1.393→1.330、wolf 1.071→1.179、yiqing 1.214→1.116、flying_bird 1.25→1.089、baiyasi 0.395→0.663、phantom 0.357→0.339。
- 观察：wheel 30s PPG 1.393（156 分，第 9）仍略低于旧基线（−0.179）但远没有 15s on 臂（PPG 1.143）严重；shura 30s 1.616（181 分，第 5）略低于旧基线（−0.116），15s 的 198 分（1.768）明显偏高，V0.7.8 的 shura −20 更可能是短样本/RNG 波动；15s 与 30s 排序差异明显（shen_dun 第7→第2、lions 第5→并列第3、demon 第2→并列第3、baiyasi PPG 0.965→0.663），短半场两 seed 排序噪声大，不宜据此精细调参。**未调任何数值**；结合 V0.7.9 阴性结果暂不再对复制术调参，建议后续以 30s/更多 seed 为平衡判断基准。报告 `docs/GGO_Balance_V078_30s_TwoSeed.md`。

## 2026-12-25 V0.7.8 阶段7 验收文档收尾：最终验收汇总报告 + 旧报告更新到当前状态
- 新增 `docs/GGO_Final_Acceptance_Report_V078.md`：V0.7.8 候选版交付物/版本信息、阶段0–7 状态总表、自动化验证汇总（核心 349/349；V0.7.8 构建 12 项运行时演示/UI 流程结果；V0.7.7 构建性能复测；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、已知残余项与阻塞（人工桌面验收/签字、阶段3 资料 BLOCKERS、非官方参数、平衡/性能观察项、push 待重试）、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 更新陈旧文档到当前状态：`docs/GGO_Release_Notes.md`（顶部新增 V0.7.8 候选版说明，保留 V0.7.0 历史）；`docs/GGO_Final_KnownIssues.md`（顶部新增“当前状态（V0.7.8）”，旧条目保留为历史）；`docs/GGO_Final_Regression_TestReport.md`（顶部新增 V0.7.8 回归汇总，V0.7.1 记录保留为历史）；`docs/GGO_Final_Release_Checklist.md`（重写为 V0.7.8 准确状态：已完成项逐条勾选并附证据，未完成/阻塞项保持未勾选：阶段3 资料 BLOCKERS、非官方参数/无专属动画、平衡/性能观察项、更多赛事/官方剧情、最终人工点击验收、正式发布签字、push 待重试）。
- 本轮未改代码/数值/构建；当前构建仍为 V0.7.8（71,175,068 bytes，bundleVersion 0.7.8）。用户存档 slot1 未变（领队/matches=0/coins=100/仅 unlock_tango/archives=2）。

## 2026-12-25 V0.7.9 阶段6 性能采样增强：稳态帧时间指标（剔除启动/首帧长帧）+ 复测
- 代码：`GGOPerformanceMonitor` 新增 `steadyAverageMs/steadyMaxMs/steadySamples/hitchCount`（自上次 Reset 起仅统计 `frameMs<=100ms` 的帧；>100ms 计为 hitch；原始 avgMs/maxMs/samples 保留）；`GGOApp` 5 处性能日志追加 `steadyAvgMs/steadyMaxMs/steadySamples/hitches`；`V05Stage6PerformanceTests` 新增 3 项断言（16/20/12ms→steadyAvg=16/steadyMax=20/n=3/hitches=0；加入 3500ms 长帧后 avgMs 被拉高但 steadyAvg 仍 16、hitches=1；Reset 清空稳态指标与长帧计数）。核心 **352/352 PASS**（`artifacts/unity-tests-v079b.log`）。
- 版本：bundleVersion **0.7.9**；Windows 构建 Succeeded 0 errors **71,176,092 bytes**（`artifacts/unity-buildwin-v079.log`）。说明：此前 V0.7.9 同名阴性 A/B 实验代码已回退，当前 V0.7.9 构建只含本轮性能采样增强。
- V0.7.9 构建性能复测（真实构建 1600×900）：`-perfdemo` 3 场 avgMs 16.73/16.72/16.70、maxMs 3747.75、steadyAvgMs **16.82/16.78/16.77**、steadyMaxMs 80.19、steadySamples 770/1396/2019、hitches 2/2/2、gcDelta 32/63/93、peakMem 11.9/16.4/16.4MB，complete ok；`-camerademo`（每 0.5s 切镜头×12）avgMs 25.36、maxMs 3545.59、samples 423、**steadyAvgMs 17.02**、steadyMaxMs 94.81、steadySamples 422、hitches 1、gcDelta 19、peakMem 11.4MB，complete ok；`-longperfdemo` 2×45s avgMs 16.78、maxMs 3529.02、steadyAvgMs **16.70**、steadyMaxMs 90.41、steadySamples 6313、hitches 1、gcDelta 198、peakMem 11.5MB，complete ok；`-longperfdemo90` 2×90s avgMs 16.79、maxMs 3498.35、steadyAvgMs **16.69**、steadyMaxMs 88.21、steadySamples 12333、hitches 1、gcDelta 372、peakMem 11.5MB，complete ok。
- 关键发现：此前 V0.7.7 的 `-camerademo` avgMs 25.25（≈40fps）主要是启动/首帧长帧（≈3.5s）被较短采样窗口（423 帧）摊薄所致；**镜头切换稳态平均帧时间 17.02ms（≈59fps）**，相对常规对局仅 +0.2–0.3ms，并非持续重负载。启动/首帧约 3.5s 长帧仍存在（未优化，列为残余观察项）；对局中稳态最大帧 80–95ms 偶发尖峰；长时对局 gcDelta 198/372 未优化。报告 `docs/GGO_Performance_V079_SteadyState.md`。
- V0.7.9 构建回归：combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、autodemo 15/15（4:0；shots 16/3、passes 47/50、saves 1/8、skills 20/8、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4）、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.9）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。

## 2026-12-25 V0.7.10 阶段6 启动/首帧耗时定位（GGO_STARTUP 日志）+ 全量运行时回归
- 代码（仅日志，不改行为/数值）：`GGOApp.Awake` 记录 `awakeStartRealtime/awakeEndRealtime/awakeDurationMs` 与 9 个阶段 `GGO_STARTUP_PHASE`（uiKit、dbLoadIndexSnapshot、loadGrowth、buildCanvas、buildView、loadSlot1Audio、ensureMusic、buildSetup、showMainMenu）；`Update` 首帧打印一次 `GGO_STARTUP firstUpdateRealtimeMs/firstFrameDeltaMs`（`startupLogged`）。bundleVersion **0.7.10**；Windows 构建 Succeeded 0 errors **71,177,628 bytes**（`artifacts/unity-buildwin-v0710b.log`）。核心未改逻辑，沿用 V0.7.9 **352/352**（`artifacts/unity-tests-v079b.log`）。
- 启动拆解（正常启动 / perfdemo / camerademo 三次一致）：引擎初始化→Awake 开始 **2012/2008/2009 ms**；Awake 自身 **967/968/962 ms**，其中 **buildView 823/821/822 ms**（占 Awake 85%、首帧约 24%），其余 uiKit 38ms、db 8ms、loadGrowth 14ms、buildCanvas 5ms、loadSlot1Audio 3ms、ensureMusic 14ms、buildSetup 54ms、showMainMenu 2ms；Awake 结束→首次 Update 约 511/511/510 ms；首次 Update 实时 **3490/3487/3481 ms**；首帧 delta（监控 maxMs）**3481/3478/3473 ms**。结论：首帧≈3.48s = 引擎初始化≈2.01s（58%）+ Awake≈0.97s（28%）+ 场景启动/首帧准备≈0.51s（15%）；即使 Awake 全优化，首帧也只能降到≈2.5s；最有价值的可优化项是 `buildView`≈0.82s（延迟/分帧构建，本轮未实施，列为下一轮优先项）。正常启动 9s 后进程存活、主菜单正常、无异常日志。报告 `docs/GGO_Startup_V0710_Breakdown.md`。
- V0.7.10 构建全量运行时回归：autodemo 15/15（3:1；shots 15/8、passes 23/28、saves 2/6、skills 19/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.10）；性能：perfdemo 3 场 avgMs 16.76/16.71/16.68、steadyAvgMs 16.91/16.83/16.79、steadyMaxMs 84.76、steadySamples 771/1397/2016、hitches 1/1/1、gcDelta 34/64/96、peakMem 11.5/16.4/16.5MB；camerademo avgMs 25.16、maxMs 3473.01、samples 423、steadyAvgMs 16.99、steadyMaxMs 86.27、steadySamples 422、hitches 1、gcDelta 17、peakMem 11.5MB；均 complete ok。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。

## 2026-12-25 V0.7.11 阶段6 启动优化：3D 视图延迟构建（EnsureView）——主菜单首帧 3.48s → 2.63–2.82s
- 代码：`GGOApp.buildView()` 改为调用新 `EnsureView()`（`view==null` 时创建 GGOView 并 `view.Build(db)`，已构建直接返回）；`Awake` 不再无条件 `buildView()/BuildSetup()`，新增 `demoLike` 判定（demoMode/headlessSmoke/featureDemo/controlDemo/teamDemo/nameDemo/e2eDemo/perfDemo/cameraDemo/longPerfDemo/longPerfDemo90/curveDropDemo/comboDemo/learnedsDemo/comboDropDemo/e2eRestartPhase）仅这些演示/自动化模式在 Awake 预构建部署 UI（含视图）；正常启动与 `-uiflowdemo` 先只构建 UI 并显示主菜单，点击入口后 `RebuildSetup→BuildSetup→EnsureView`；`StartMatch` 开头与 `GGOAppSetup.BuildSetup` 开头调用 `EnsureView()`；启动日志新增 `buildViewDeferred` 与 `buildSetup … deferred=True/False`。未改玩法/数值/核心规则。bundleVersion **0.7.11**；Windows 构建 Succeeded 0 errors **71,178,140 bytes**（`artifacts/unity-buildwin-v0711b.log`）；核心沿用 V0.7.9 **352/352**（`artifacts/unity-tests-v079b.log`）。
- 实测（真实构建 1600×900）：正常启动 V0.7.10 基线 awakeDurationMs 967（buildView 823+buildSetup 54+其余 90）、firstUpdateRealtimeMs 3490、firstFrameDeltaMs 3481 → **V0.7.11 awakeDurationMs 290**（uiKit 194、db 13、loadGrowth 19、buildCanvas 8、buildViewDeferred 0、loadSlot1Audio 2、ensureMusic 17、buildSetup 0 deferred=True、showMainMenu 29）、firstUpdateRealtimeMs **2827**、firstFrameDeltaMs **2817**（−664ms，约 −19%）；9s 后进程存活、主菜单正常、无异常。`-uiflowdemo`（延迟路径，真实点击 NewGame→RebuildSetup→EnsureView）：awakeDurationMs **112**、firstUpdateRealtimeMs **2635**、firstFrameDeltaMs **2628**（−853ms，约 −24%），写 35/35 ok、读 13/13 ok（副标题 V0.7.11）。演示模式仍预构建（perfdemo buildSetup 872ms deferred=False、awakeDuration 961、firstFrameDelta 3472；camerademo buildSetup 870ms、awakeDuration 958、firstFrameDelta 3467）。
- 说明：`GGOView.Build`≈0.82s 只是延迟到首次进入部署/比赛时一次性发生，并未消除；主菜单阶段不再渲染 3D 球场背景（仅 UI 暗色遮罩），进入部署后正常显示；演示模式首帧仍≈3.47s（有意保留既有演示时序）。
- V0.7.11 构建全量运行时回归：autodemo 15/15（7:0；shots 20/1、passes 31/26、saves 0/4、skills 19/5、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.11）；性能：perfdemo 3 场 avgMs 16.72/16.70/16.72、steadyAvgMs 16.89/16.80/16.77、steadyMaxMs 86.05、steadySamples 776/1529/2287、hitches 1/1/1、gcDelta 39/71/103、peakMem 12.0/16.4/16.4MB；camerademo avgMs 25.16、maxMs 3467.34、samples 422、steadyAvgMs 16.99、steadyMaxMs 86.46、steadySamples 421、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。报告 `docs/GGO_Startup_V0711_LazyView.md`。

## 2026-12-25 V0.7.12 阶段6 启动优化（二）：草皮贴图生成优化——GGOView.Build 803ms → 194ms
- 定位：`GGOView.Build` 内新增 `GGO_VIEW_BUILD_PHASE` 子阶段计时日志；优化前子阶段：materialsRingTex 4ms、environment 4ms、arena 2ms、**pitch 783ms**、goals 2ms、boxes 2ms、ball 2ms、pools 2ms、cameras 2ms（合计≈803ms）。pitch 独占 783ms 的原因是 `MakePitchTexture(1024,640)` 对 655,360 像素逐像素计算 PerlinNoise + 约 20 次 SegDist（含 12 次禁区/球门区线段），绝大多数像素远离这些区域却仍全部计算。
- 优化：① `MakePitchTexture` 早退——禁区 6 条线段仅在 `ax > halfL - paDepth - 0.08f && az < paHalfW + 0.08f` 时计算，球门区 6 条线段仅在 `ax > halfL - gaDepth - 0.08f && az < gaHalfW + 0.08f` 时计算（0.08m 余量 > 线宽/2+0.012 描边范围）；② 贴图分辨率 1024×640 → 768×480（像素数 56%，RGBA32 内存 2.6MB→1.47MB，双线性过滤）。未改玩法/数值/核心规则。bundleVersion **0.7.12**；Windows 构建 Succeeded 0 errors **71,179,164 bytes**（`artifacts/unity-buildwin-v0712b.log`）；核心沿用 V0.7.9 **352/352**（`artifacts/unity-tests-v079b.log`）。
- 优化后实测：pitch **174ms（uiflowdemo 延迟路径）/178ms（perfdemo、teamdemo）**，GGOView.Build 合计 **≈194ms**（−约 609ms，约 −76%）。视觉检查：`artifacts/unity-team-shots/06-match-samba-vs-lions.png`（V0.7.12 `-teamdemo -capture`）草皮条纹、边线/中线、中圈、禁区、球门区、点球点、角球弧均正常清晰，无可见异常（仅截图目视）。
- 启动影响：正常启动 V0.7.12 awakeDurationMs 116、firstUpdateRealtimeMs 2636、firstFrameDeltaMs 2629（V0.7.11 为 290/2827/2817；差异主要来自 uiKit 首次 JIT 波动 194→约 40ms，单次测量）；`-uiflowdemo` 延迟路径 awakeDurationMs 111、firstUpdateRealtimeMs 2631、firstFrameDeltaMs 2623（写 35/35 ok）；**演示模式也受益**：perfdemo awakeDurationMs 350（V0.7.11 961）、firstFrameDeltaMs 2862（3472，−610ms）；camerademo awakeDurationMs 351（958）、firstFrameDeltaMs 2857（3467，−610ms）。首次进入部署/比赛的一次性视图构建卡顿从 ≈0.82s 降到 ≈0.19s（未消除）。
- V0.7.12 构建全量运行时回归：autodemo 15/15（3:1；shots 18/2、passes 29/42、saves 0/6、skills 20/6、combos 1/0、hm 1/0、arrayEvents 5、goalEvents 4）、featuredemo 14/14+complete、controldemo 9/9（无 retry）、namedemo 8/8、teamdemo 8/8（截图 11 张）、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.12）；性能：perfdemo 3 场 avgMs 16.72/16.70/16.71、steadyAvgMs 16.88/16.79/16.76、steadyMaxMs 85.88、steadySamples 775/1661/2421、hitches 1/1/1、gcDelta 39/66/98、peakMem 12.0/16.1/16.4MB；camerademo avgMs 23.71、maxMs 2856.85、samples 423、steadyAvgMs 16.99、steadyMaxMs 89.74、steadySamples 422、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。报告 `docs/GGO_Startup_V0712_PitchTexture.md`。

## 2026-12-25 V0.7.13 阶段5 内容扩展：第三项原创单机赛事“冠军联赛杯”（8 队淘汰赛）
- 赛事定义（`GGOEventSystem.BuildEvents`）：`champions_cup` 冠军联赛杯，format `knockout8`（复用既有 8 队淘汰赛状态机：QuarterFinal→Semifinal→Final→Completed，7 场），8 队 tango/demon/shen_dun/hornet/wheel/wolf/yiqing/flying_bird；rewardCoins **1200**（游戏设计建议）、rewardTeamId `demon`、rewardPlayerId `demon_heidi`（黑帝）、rewardSkillId `demon_dragon_shot`（鬼龙卷射球）；unlockCondition“完成群星挑战杯并领取奖励后开放”；description 明确“原创单机赛事（非官方原作赛事）”。门控：`StartEvent` 对 champions_cup 要求 `completedEventIds.Contains("challenge_cup")`（ClaimRewards 时写入，故必须完成并领取群星挑战杯奖励）。赛程：1/4 决赛 探戈vs恶魔之名、神盾vs大黄蜂、飞轮vs军狼、一清vs飞鸟 → 半决赛 2 场 → 决赛 1 场 → 冠军；平局不推进、已赛场次不可重复记录、奖励不可重复领取。
- 赛事菜单 UI（`GGOApp.ShowEventMenu`）：新增按钮 `PickChampions`（y=-244；未解锁灰显“冠军联赛杯：完成群星挑战杯后开放”并提示“需先完成群星挑战杯并领取奖励”；已解锁高亮“切换：冠军联赛杯（8 队）”，点击 selectedEventId="champions_cup" 并重建菜单）；为容纳第三入口，State -250→-296、PlayNext -292→-338、Start（有下一场 -352→-398 / 否则 -292→-338）、Claim -352→-398；Start 失败提示新增冠军联赛杯分支；Claim 成功提示新增“已领取：1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁”；`GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickChampions")`。
- 核心新增 `V086ChampionsCupTests` 12 项（配置/门控/新存档与仅新星杯均不能开始/开始生成 4 场 1/4 决赛/四场后生成半决赛/重复记录拒绝/半决赛后生成决赛/决赛冠军完成/奖励 1200 金币+解锁+完成记录/不可重复领取/存档恢复/RecordMatchResult 自动回写）→ 核心 **364/364 PASS**（`artifacts/unity-tests-v0713b.log`）。bundleVersion **0.7.13**；Windows 构建 Succeeded 0 errors **71,180,188 bytes**（`artifacts/unity-buildwin-v0713.log`）。
- V0.7.13 构建运行时回归：autodemo 15/15（5:1；shots 12/6、passes 25/22、saves 0/3、skills 17/9、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 6）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:out_of_range（抢断距离窗口抖动）复跑 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.13；赛事菜单检查含 PickChampions）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。报告 `docs/GGO_ChampionsCup_V0713.md`。

## 2026-12-25 V0.7.14 阶段5 运行时演示：冠军联赛杯 UI 全流程（-championsdemo）
- 新增 `GGOAppChampionsDemo.cs`（`-championsdemo`，纳入 demoLike/ScriptedDemoActive；终场回写条件 `!ScriptedDemoActive || uiFlowDemo || championsDemo`）。存档隔离：`GGOSaveSystem.RootOverride = Application.persistentDataPath/champions_demo_<guid>`（临时子目录，结束恢复并删除）；真实 UI 点击：Events → PickChampions（锁定态标签“冠军联赛杯：完成群星挑战杯后开放”，点击只提示、selectedEventId 仍 rookie_cup）→ Back；临时存档用核心 API 准备前置进度（完成并领取 rookie_cup + challenge_cup，coins=1300）→ 再次 Events → PickChampions 已解锁（标签“切换：冠军联赛杯（8 队）”）→ 点击选中 selectedEventId=champions_cup → Start（activeEvent champions_cup/QuarterFinal/4 场）→ PlayNext 启动真实比赛 tango vs demon（half=30）→ 为演示确定性 DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→真实 Update 终场回写（fixture[0] played=True 2:0、stage=QuarterFinal、fixtures=4）并显示报告 → 其余 6 场用 GGOEventSystem.RecordResult 核心 API 完成（stage=Completed、champion=tango、fixtures=7）→ 回主菜单 Events → Claim 按钮可见 → 点击领取（coins 2200→3400，+1200；rewardsClaimed=True；completed=rookie_cup,challenge_cup,champions_cup；解锁 demon/demon_heidi/demon_dragon_shot 校验通过）→ 恢复 RootOverride 后用户真实 slot1 仍为 领队/matches=0/coins=100（未被写入）。实测 **14/14 ok**（`artifacts/unity-v0714-championsdemo.log`、`unity-player-championsdemo-v0714.log`；截图 5 张 `artifacts/unity-champions-shots/`；目视 `02-events-unlocked.png` 三按钮纵向排列无重叠、标题/描述/参赛队/开始按钮正常；临时目录已删除无残留）。
- 说明：第一场比分为 DebugSetScore(2,0) 演示设定（非 AI 实战结果）；其余 6 场用核心 API 完成（混合路径，非 7 场全部运行时逐场点击）；`%TEMP%` 路径在本机 Save 被拒绝，故临时根目录改用 persistentDataPath 子目录。
- 版本：bundleVersion **0.7.14**；Windows 构建 Succeeded 0 errors **71,187,868 bytes**（`artifacts/unity-buildwin-v0714c.log`）。核心未改逻辑，沿用 V0.7.13 **364/364**（`artifacts/unity-tests-v0713b.log`）。
- V0.7.14 构建全量运行时回归：championsdemo 14/14、autodemo 15/15（5:0；shots 18/0、passes 53/73、saves 0/6、skills 20/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:持球时无法主动抢断（时机抖动）复跑 9/9（无 retry）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.14；赛事菜单检查含 PickChampions）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2。报告 `docs/GGO_ChampionsCup_V0714_Runtime.md`。

## 2026-12-25 V0.7.15 阶段5 内容扩展：冠军联赛杯任务“冠军联赛杯冠军”（+500 金币）与任务列表 UI 适配
- `GGOStorySystem.BuildQuests` 新增 `champions_champion`（title 冠军联赛杯冠军、description 完成冠军联赛杯赛事、condition `completedEventIds contains champions_cup`、rewardCoins **500** 游戏设计建议）；`RefreshQuests` 新增 `case "champions_champion": done = data.profile.completedEventIds.Contains("champions_cup"); break;`；任务总数 6→7，既有 6 项不变。`GGOApp.ShowQuestMenu` 面板高度 700→780（7 项按 86px 行距排列，原 700 会与返回按钮重叠；标题/信息/行距/返回按钮位置不变）。
- 核心：`V086ChampionsCupTests` 新增 1 项“V0.7.15 新任务：冠军联赛杯冠军（完成 champions_cup，奖励 500 金币，只发一次；任务总数 7）” PASS（`newly=champions_champion coins=3300->3800 again=0 total=7`）；`V06ChallengeCupTests` 任务总数断言 `Quests.Count == 6`→`== 7`；核心 **365/365 PASS**（`artifacts/unity-tests-v0715.log`）。
- 运行时演示扩展：`-championsdemo` 新增第 8b 步（Claim 后 Back→主菜单→真实点击 Quests→任务列表显示 7 个任务并结算冠军联赛杯冠军任务 +500 金币）：`quest_champions_champion_via_ui => ok :: open=True questUi=True coins=3400->3900 completedQuests=5/7 hasChampionsQuest=True`；总 **15/15 ok**（`artifacts/unity-v0715-championsdemo.log`、`unity-player-championsdemo-v0715.log`；截图 6 张 `artifacts/unity-champions-shots/`；目视 `06-quests.png`：标题“任务列表 / 成就”、信息“已完成 5/7 · 金币 3900”、7 项任务全部显示、最后一项“冠军联赛杯冠军 ✓ 已完成 · 完成冠军联赛杯赛事 · 奖励 500 金币”、返回按钮无遮挡）。说明：`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0715-championsdemo.log`。
- 版本：bundleVersion **0.7.15**；Windows 构建 Succeeded 0 errors **71,189,404 bytes**（`artifacts/unity-buildwin-v0715.log`）。
- V0.7.15 构建全量运行时回归：championsdemo 15/15、autodemo 15/15（4:0；shots 15/6、passes 20/20、saves 2/4、skills 15/8、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4）、featuredemo 14/14+complete、controldemo 首跑 8 ok+1 retry:主动抢断未成功，短暂动作僵直（时机抖动）复跑 9/9（无 retry，47s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.15；赛事菜单检查含 PickChampions）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_ChampionsQuest_V0715.md`。

## 2026-12-25 V0.7.16 阶段5 内容扩展：第三条原创支线「冠军之路」（4 节点）+ 任务“冠军之路”（+300 金币）
- `GGOStorySystem`：新增 `ChampionsRoadChapterId="champions_road"`、`ChampionsRoadNodes=BuildChampionsRoadNodes()`（4 节点，全部 isOriginalSideStory=true）：champions_01 启程·冠军之路（对话，高迅）；champions_02 强攻考验·探戈（对手 tango，奖励 200 金币）；champions_03 铁壁考验·神盾（对手 shen_dun，奖励 300 金币）；champions_04 冠军之路·收官（对话，奖励 500 金币 + 解锁 demon/demon_heidi/demon_dragon_shot）。`NodesFor` 支持 champions_road；`FindNode` 搜索三条支线全部节点；`StartStory` 门控：champions_road 需 `IsStoryComplete(data, StarRoadChapterId)`（仅完成新星杯之路不够）；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 经 NodesFor 自动支持；storyChapters 三章节并存。新增任务 `champions_road_done`“冠军之路”（完成 champions_04，奖励 300 金币，游戏设计建议）；`RefreshQuests` 新增 case；任务总数 7→8。
- 剧情菜单 UI（`GGOApp.ShowStoryMenu`）：新增按钮 `PickChampionsStory`（y=-154；未解锁灰显“冠军之路：完成挑战之路后开放”并提示“需先完成原创支线「挑战之路」”；已解锁高亮“冠军之路（4 节点）”，点击 StartStory(champions_road) 并保存/重建菜单）；ChapterNow y -152→-196 支持三章节名称；完成态 Text -120→-240、GoStar -230→-330、新增 GoChampions（y=-390，“体验第三条原创支线：冠军之路”，当已解锁且当前不在冠军之路时显示）；进行态 NodeTitle -190→-236、Speaker -232→-278、Text -276→-322、Reward -380→-426、Next/Play -422→-468；Back 不变。`GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickChampionsStory")`。
- 核心新增 `V089ChampionsRoadTests` 14 项（配置/节点奖励/任务配置/新存档与仅新星杯之路均不能开始/完成挑战之路后开始 champions_01 三章节并存/对话推进 champions_02/失败不推进可重试/胜探戈→champions_03 +200/胜神盾→champions_04 +300/收官 +500 金币+解锁 demon·demon_heidi·demon_dragon_shot/新任务 champions_road_done +300 只发一次/存档恢复三章节与节点 4/旧存档兼容）→ 核心 **379/379 PASS**（`artifacts/unity-tests-v0716.log`；V06ChallengeCupTests/V086ChampionsCupTests 任务总数断言 7→8）。
- 运行时演示扩展：`-championsdemo` 新增第 8c 步（临时存档完成前两条支线后真实点击 Story → PickChampionsStory → Next）：`story_champions_unlocked_button => ok :: open=True label=冠军之路（4 节点）`；`story_pick_champions_road => ok :: chapter=champions_road node=champions_01`；`story_next_to_tango_match_node => ok :: node=champions_02 opp=tango playLabel=进行剧情比赛：赤足 vs 探戈`；总 **18/18 ok**（`artifacts/unity-v0716-championsdemo.log`、`unity-player-championsdemo-v0716.log`；截图 8 张 `artifacts/unity-champions-shots/`；目视 `08-story-tango-node.png` 三章节按钮纵向排列无重叠、当前章节/节点标题/讲述/奖励/Play 按钮/返回按钮正常）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/8。
- 版本：bundleVersion **0.7.16**；Windows 构建 Succeeded 0 errors **71,193,500 bytes**（`artifacts/unity-buildwin-v0716.log`）。
- V0.7.16 构建全量运行时回归：championsdemo 18/18、autodemo 15/15（5:0；shots 20/2、passes 23/20、saves 0/7、skills 16/4、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5）、featuredemo 14/14+complete、controldemo 9/9（无 retry，32s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.16；剧情菜单检查含 PickChampionsStory）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_ChampionsRoad_V0716.md`。

## 2026-12-25 V0.7.17 阶段5 运行时演示：第三条原创支线「冠军之路」完整 UI 流程 + 8 任务列表布局修复
- 运行时演示扩展（`GGOAppChampionsDemo.cs`）：新增辅助协程 `PlayDeterministicStoryMatch(oppId, tag)`（真实点击 Play→等待 1.4s→检查 chizu vs oppId、half=30→DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→Time.timeScale=1→等待 0.6s→检查 FullTime/reportShown→ClearOverlay(); ShowMainMenu()）。在 V0.7.16 的 18 步基础上新增第 8d 步（共 **26 步**）：`story_champions_02_play_real_match`（clicked=True chizu vs tango stage=Playing half=30）、`story_champions_02_fulltime_report`（FullTime reportShown=True 2:0）、`story_champions_02_won_to_shen_dun`（node=champions_03 opp=shen_dun coins=5850，真实终场回写 RecordActiveStoryResult 推进节点并发放 200 金币）、`story_champions_03_play_real_match`（chizu vs shen_dun）、`story_champions_03_fulltime_report`（2:0）、`story_champions_03_won_to_finale`（node=champions_04 coins=6150）、`story_champions_04_finale_rewards`（点击 Next 完成收官：coins 6150→6950，+500 节点奖励 + 解锁 demon/demon_heidi/demon_dragon_shot；RefreshQuests 同时结算 champions_road_done +300）、`quest_champions_road_done_via_ui`（回主菜单→真实点击 Quests→8 项任务显示、Q_champions_road_done 存在、coins 6950→6950 不二次增加、completedQuests=8/8）、`user_slot1_untouched`（领队/matches=0/coins=100）。实测 **26/26 ok**（`artifacts/unity-v0717-championsdemo.log`、`unity-player-championsdemo-v0717.log`；截图 10 张 `artifacts/unity-champions-shots/`）。
- 修复 UI 缺陷：8 个任务时任务列表第 8 项与返回按钮重叠（V0.7.15 面板 700→780 只适配 7 项；8 项按 86px 行距时第 8 项标题 -722、描述 -750，返回按钮顶部约 -710）。`GGOApp.ShowQuestMenu` 任务起始 y -120→-112、行距 86→76（面板高度保持 780）；修复后第 8 项标题 -644、描述 -672（底部约 -696），返回按钮顶部约 -710，不再重叠。修复后截图 `10-quests-8.png` 目视：已完成 8/8 · 金币 6950，8 项任务全部显示（首场胜利/进攻火力/新星杯冠军/探戈之约/群星挑战杯冠军/挑战之路/冠军联赛杯冠军/冠军之路），最后一项“冠军之路 ✓ 已完成 · 完成原创支线「冠军之路」· 奖励 300 金币”，返回按钮无遮挡。
- 版本：bundleVersion **0.7.17**；Windows 构建 Succeeded 0 errors **71,197,596 bytes**（`artifacts/unity-buildwin-v0717b.log`）。核心未改逻辑，沿用 V0.7.16 **379/379**（`artifacts/unity-tests-v0716.log`）。
- V0.7.17 构建全量运行时回归：championsdemo 26/26、autodemo 15/15（6:1；shots 20/4、passes 44/38、saves 2/2、skills 19/9、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7）、featuredemo 14/14+complete、controldemo 9/9（无 retry，30s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.17；剧情菜单检查含 PickChampionsStory）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_ChampionsRoad_V0717_Runtime.md`。

## 2026-12-25 V0.7.17 阶段6 性能验收复测（当前候选构建，真实 Windows 构建 1600×900）
- 本轮未改性能相关代码，仅对 V0.7.17 构建复测（含 V0.7.9 稳态指标、V0.7.11 延迟视图构建、V0.7.12 草皮贴图优化后的最终状态）。`-perfdemo` 3 场 avgMs 16.73/16.71/16.70、maxMs 2864.70、steadyAvgMs **16.85/16.79/16.77**、steadyMaxMs 82.63、steadySamples 908/1663/2289、hitches 1/1/1、gcDelta 40/65/90、peakMem 12.1/17.1/17.1MB，complete ok；`-camerademo` avgMs 23.71、maxMs 2863.07、samples 423、**steadyAvgMs 16.98**、steadyMaxMs 85.90、steadySamples 422、hitches 1、gcDelta 19、peakMem 11.5MB，complete ok；`-longperfdemo` 2×45s avgMs 16.73、maxMs 2861.68、steadyAvgMs **16.70**、steadyMaxMs 85.17、steadySamples 6143、hitches 1、gcDelta 203、peakMem 11.6MB，complete ok；`-longperfdemo90` 2×90s avgMs 16.76、maxMs 2866.95、steadyAvgMs **16.69**、steadyMaxMs 84.02、steadySamples 12598、hitches 1、gcDelta 385、peakMem 11.6MB，complete ok。
- 启动：正常启动 awakeDurationMs 113（uiKit 40、db 8、loadGrowth 14、buildCanvas 5、buildViewDeferred 0、loadSlot1Audio 3、ensureMusic 14、buildSetup 0 deferred=True、showMainMenu 24）、firstUpdateRealtimeMs 2638、firstFrameDeltaMs **2631**（9s 后进程存活、主菜单正常、无异常）；演示模式 perfdemo/camerademo/longperfdemo/longperfdemo90 awakeDurationMs 354/352/353/356、firstFrameDeltaMs 2865/2863/2862/2867、pitch 179/178/177/179ms。对比 V0.7.7 首帧≈3.48s → V0.7.17 演示模式 2862–2867ms（−约 610ms）；正常启动 2631ms（V0.7.10 基线 3481ms，−850ms）。
- 解读：稳态平均帧时间 16.69–16.98ms（≈59–60fps）；camerademo 原始 avgMs 23.71 仍受单个启动长帧在 423 帧窗口内摊薄影响，稳态 16.98ms 为真实对局帧时间；4 项演示各 1 次 hitch（>100ms）均为启动/首帧；对局中稳态最大帧 82.63–85.90ms 偶发尖峰；长时 gcDelta 203/385（V0.7.9 为 198/372，略有增加属波动量级）；峰值内存 11.5–17.1MB。启动/首帧长帧、偶发尖峰、长时 GC 次数列为残余观察项（未优化）。报告 `docs/GGO_Performance_V0717_Acceptance.md`；日志 `artifacts/unity-perf-smoke-v0717.log`、`unity-camera-smoke-v0717.log`、`unity-longperf-smoke-v0717.log`、`unity-longperf90-smoke-v0717.log`、`unity-player-normalstart-v0717.log` 及对应 `unity-player-*-v0717.log`。

## 2026-12-25 V0.7.18 阶段6 性能优化：UI 刷新节流 45ms→90ms（长时对局 GC 次数 −10–12%）
- 代码：`GGOApp.Update` 周期性 `RefreshGameUi()` 节流 `uiTick > 0.045f` → `0.09f`（约 22Hz→11Hz；动作触发的显式 RefreshGameUi 仍即时）。说明：曾尝试在 `GGOPerformanceMonitor` 增加 `GC.GetAllocatedBytesForCurrentThread()` 分配量指标，但 Unity Editor 运行时返回 0（核心断言 allocatedBytes=0 失败），不可靠，已回退该指标/日志/断言；最终 V0.7.18 只含 UI 刷新节流。bundleVersion **0.7.18**；Windows 构建 Succeeded 0 errors **71,197,596 bytes**（`artifacts/unity-buildwin-v0718b.log`）；核心沿用 V0.7.17 **379/379**（`artifacts/unity-tests-v0718b.log`）。
- 性能对比（V0.7.18 vs V0.7.17 基线）：`-perfdemo` 3 场 avgMs 16.76/16.69/16.72（基线 16.73/16.71/16.70）、steadyAvgMs 16.92/16.81/16.79（16.85/16.79/16.77）、steadyMaxMs 95.11（82.63）、hitches 1/1/1、gcDelta 37/68/97 合计 202（基线 40/65/90 合计 195，短场噪声无明确下降）、peakMem 12.2/16.6/16.8MB；`-camerademo` avgMs 23.70、maxMs 2867.09、samples 424、steadyAvgMs 16.98、steadyMaxMs 85.14、steadySamples 423、hitches 1、gcDelta 18（基线 19）、peakMem 11.6MB；`-longperfdemo` 2×45s avgMs 16.75、maxMs 2864.99、steadyAvgMs 16.70、steadyMaxMs 86.14、steadySamples 6013、hitches 1、**gcDelta 178（基线 203，−25，−12.3%）**、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.74、maxMs 2863.30、steadyAvgMs 16.68、steadyMaxMs 85.05、steadySamples 12200、hitches 1、**gcDelta 345（基线 385，−40，−10.4%）**、peakMem 11.7MB；4 项均 complete ok。
- 解读：长时对局 GC 次数下降约 10–12%，稳态平均帧时间保持≈16.68–16.98ms 未变差；短场 perfdemo gcDelta 略升属噪声；对局中 85–95ms 偶发尖峰与启动/首帧长帧（hitches=1）未优化；UI 周期刷新约 11Hz（动作触发显式刷新仍即时）。
- V0.7.18 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.18）、championsdemo 26/26（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入）、autodemo 15/15（4:0；shots 23/3、passes 23/44、saves 0/9、skills 19/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4）、featuredemo 14/14+complete、controldemo 9/9（无 retry，26s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0718_UiThrottle.md`。

## 2026-12-25 V0.7.18 验收文档收尾：V0.7.18 最终验收汇总报告 + 旧报告更新到当前状态 + 正常启动复测
- 正常启动复测（V0.7.18 构建，无演示参数）：9s 后进程存活、主菜单正常、无异常；`GGO_STARTUP_PHASE` uiKit 40、db 8、loadGrowth 14、buildCanvas 5、buildViewDeferred 0、loadSlot1Audio 3、ensureMusic 14、buildSetup 0 deferred=True、showMainMenu 24；awakeStartRealtimeMs 2011、awakeDurationMs 114、firstUpdateRealtimeMs 2638、firstFrameDeltaMs **2630**（`artifacts/unity-player-normalstart-v0718.log`）。
- 新增 `docs/GGO_Final_Acceptance_Report_V0718.md`：V0.7.18 候选版交付物/版本信息（71,197,596 bytes，0 errors，bundleVersion 0.7.18；本地最新 071bc0e，代码/构建对应 36a7e4f；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 379/379；V0.7.18 构建 13 项运行时演示/UI 流程结果 + 正常启动；V0.7.18 vs V0.7.17 性能对比；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（3 赛事/3 原创支线/8 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞（人工桌面验收/签字、阶段3 资料 BLOCKERS、非官方参数、原创内容声明、平衡/性能观察项、push 待重试）、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 更新陈旧文档到当前状态：`docs/GGO_Final_KnownIssues.md`（顶部新增“当前状态（V0.7.18，2026-12-25）”，旧条目保留为历史）；`docs/GGO_Final_Regression_TestReport.md`（顶部新增 V0.7.18 回归汇总，V0.7.8/V0.7.1 记录保留为历史）；`docs/GGO_Final_Release_Checklist.md`（标题与顶部状态更新为 V0.7.18 候选版，指向 V0.7.18 汇总报告）。
- 本轮未改代码/数值/构建；当前构建仍为 V0.7.18（71,197,596 bytes，bundleVersion 0.7.18）。用户存档 slot1 未变（领队/matches=0/coins=100/仅 unlock_tango/archives=2）。

## 2026-12-25 V0.7.18 发布候选（RC）Windows x64 分发包
- 生成 `artifacts/GGOArena_V0.7.18_Windows_x64_RC.zip`：27,003,852 bytes，SHA256 `9DDA2D6B80452E457A37CE058DDD0488F80D9B2F63FCAC94AE09A8B0CA1B6296`，135 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 7 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0718/Release Checklist）。来源 `UnityProject/Build/`（V0.7.18，71,197,596 bytes，0 errors）。
- 验证：ZipFile 读取条目 135、Docs 7 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0718` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2017 awakeEndRealtimeMs=2127 awakeDurationMs=110 firstUpdateRealtimeMs=2639 firstFrameDeltaMs=2631`（`artifacts/unity-player-rcverify-v0718.log`）；验证后临时目录已删除。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0718_Package.md`。

## 2026-12-25 V0.7.18 RC 分发包端到端复验（解压后的可执行文件）
- 重新解压 `artifacts/GGOArena_V0.7.18_Windows_x64_RC.zip`（SHA256 复核一致 `9DDA2D6B80452E457A37CE058DDD0488F80D9B2F63FCAC94AE09A8B0CA1B6296`）到临时目录 `artifacts/_rc_verify_v0718b`，直接运行解压出的 `GGOArena.exe -championsdemo -capture` → **26/26 ok**（`artifacts/unity-v0718-rc-championsdemo.log`、`artifacts/unity-player-rcverify-champions-v0718.log`；24s 正常退出；无异常日志）：冠军联赛杯 UI 全流程（锁定→解锁→Start→PlayNext 真实比赛→终场回写→Claim→Quests 5/8）+ 冠军之路完整 UI 流程（真实点击 Play 完成 champions_02 chizu vs tango 2:0、champions_03 chizu vs shen_dun 2:0 → 终场回写节点推进/奖励 → champions_04 收官 +500 金币 + 解锁 demon/demon_heidi/demon_dragon_shot → Quests 8/8）+ 用户真实 slot1 未被写入（领队/matches=0/coins=100）。验证后临时目录已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0718_Package.md` 已追加该复验。

## 2026-12-25 V0.7.19 阶段6 性能诊断：稳态偶发尖峰（50–100ms）归因——全部与 GC 计数变化同帧
- 代码：`GGOPerformanceMonitor` 新增 `spikeCount`（50ms<frameMs≤100ms 的稳态尖峰帧数）与 `spikeWithGcCount`（其中采样时 gcCount 相对上一采样发生变化的帧数）；`Sample` 统计、`Reset` 清零；`hitchCount`（>100ms）语义不变。`GGOApp` 5 处性能日志追加 `spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount}`。核心新增 1 项断言（60/70/80ms 三帧计入尖峰、120ms 长帧不计、GC 计数变化 2 帧计入 spikeWithGc）→ PASS（spikes=3 spikeGc=2 hitches=1）；Reset 断言追加 spikeCount/spikeWithGcCount==0。核心 **380/380 PASS**（`artifacts/unity-tests-v0719.log`）。bundleVersion **0.7.19**；Windows 构建 Succeeded 0 errors **71,198,108 bytes**（`artifacts/unity-buildwin-v0719.log`）。
- 归因结果（V0.7.19 构建）：`-perfdemo` 3 场 avgMs 16.73/16.72/16.69、maxMs 2885.68、steadyAvgMs 16.89/16.83/16.79、steadyMaxMs 87.35、steadySamples 779/1405/2027、hitches 1/1/1、**spikes 3/3/3、spikeGc 3/3/3**、gcDelta 37/66/91、peakMem 12.0/16.6/16.6MB，complete ok；`-camerademo` avgMs 23.74、maxMs 2875.00、samples 423、steadyAvgMs 16.99、steadyMaxMs 87.99、steadySamples 422、hitches 1、**spikes 2、spikeGc 2**、gcDelta 17、peakMem 11.6MB，complete ok；`-longperfdemo` 2×45s avgMs 16.76、maxMs 2864.55、steadyAvgMs 16.70、steadyMaxMs 86.07、steadySamples 6100、hitches 1、**spikes 3、spikeGc 3**、gcDelta 184、peakMem 11.6MB，complete ok；`-longperfdemo90` 2×90s avgMs 16.74、maxMs 2866.84、steadyAvgMs 16.68、steadyMaxMs 86.62、steadySamples 12372、hitches 1、**spikes 3、spikeGc 3**、gcDelta 348、peakMem 11.6MB，complete ok。
- 结论：4 项演示共 11 个稳态尖峰（50–100ms），11 个全部与 GC 计数变化同帧（3/3、2/2、3/3、3/3）→ 对局中偶发 85–95ms 稳态最大帧来自 GC 暂停，而非渲染/逻辑计算尖峰。稳态平均帧时间仍为 16.68–16.99ms（≈59–60fps）；gcDelta 184/348 与 V0.7.18 的 178/345 基本一致（本轮未改分配行为，差异属运行波动）；hitches=1 为启动/首帧长帧（>100ms，不计入尖峰归因）。本轮只做归因，未进一步减少托管分配/未降低尖峰次数。
- V0.7.19 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.19）、championsdemo 26/26（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入）、autodemo 15/15（2:0；shots 15/2、passes 45/56、saves 0/9、skills 19/6、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 2）、featuredemo 14/14+complete、controldemo 9/9（无 retry，32s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0719_SpikeAttribution.md`。

## 2026-12-25 V0.7.20 阶段6 性能优化尝试：比赛 UI 文本引用缓存（GC 次数/尖峰无显著变化，如实记录）
- 代码：`GGOApp` 新增比赛 UI 文本引用缓存字段（`uiTextCacheRoot` 以 gameRoot 引用为键自动失效；`uiHomeName/uiAwayName/uiLeftTitle/uiLeaderBadgeText/uiBannerRoot/uiBannerText/uiAceLabel/uiTakeoverLabel/uiFollowLabel/uiTeamAllLabel/uiSkillMainLabel/uiReuseLabel/uiRosterDot[]/uiRosterMeta[]`）；`RefreshGameUiInner` 开头惰性建立缓存，随后刷新改用缓存引用（主/客队名、左侧标题、领队徽章、名单 RowDot/RowMeta、王牌按钮标签、接管/跟随/全队/释放/复刻按钮标签、横幅根与 BannerText）；移除未使用的 RowName/extra Find。行为不变（文本内容/颜色/显隐逻辑一致），仅引用获取方式由每次 Find 改为缓存。bundleVersion **0.7.20**；Windows 构建 Succeeded 0 errors **71,199,132 bytes**（`artifacts/unity-buildwin-v0720.log`）；核心沿用 **380/380**（`artifacts/unity-tests-v0720.log`）。
- 性能对比（V0.7.20 vs V0.7.19 基线）：`-perfdemo` 3 场 avgMs 16.73/16.73/16.75（基线 16.73/16.72/16.69）、maxMs 2870.88、steadyAvgMs 16.93/16.82/16.79（16.89/16.83/16.79）、steadyMaxMs 86.68（87.35）、hitches 1/1/1、spikes 3/3/4、spikeGc 3/3/4（基线 3/3/3、3/3/3）、gcDelta 36/60/91 合计 187（基线 37/66/91 合计 194）、peakMem 12.2/17.1/17.1MB；`-camerademo` avgMs 23.79、maxMs 2868.95、samples 420、steadyAvgMs 17.00、steadyMaxMs 87.74、hitches 1、spikes 2、spikeGc 2、gcDelta 17、peakMem 11.5MB；`-longperfdemo` 2×45s avgMs 16.76、maxMs 2861.35、steadyAvgMs 16.70、steadyMaxMs 86.36、hitches 1、spikes 3、spikeGc 3、gcDelta 190（基线 184）、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.73、maxMs 2865.35、steadyAvgMs 16.68、steadyMaxMs 84.24、hitches 1、spikes 3、spikeGc 3、gcDelta 348（基线 348）、peakMem 11.6MB；4 项均 complete ok。
- 结论（如实）：缓存消除了周期刷新中的 Transform.Find/GetComponentInChildren 调用（CPU 侧清理），但 **GC 次数与尖峰没有显著下降**（长时 184→190、348→348；短场 194→187；尖峰 3/3/3→3/3/4、2→2、3→3、3→3，差异均在噪声范围），不能声称 GC 优化收益；稳态平均帧时间保持 16.68–17.00ms 未变差；V0.7.20 共 18 个稳态尖峰，18/18 仍与 GC 计数变化同帧（spikeGc=spikes），与 V0.7.19 归因结论一致。GC 分配主要来自每帧字符串插值/Text.text 赋值/引擎事件等，而非 Transform.Find；要显著降低 GC 需文本脏检查/StringBuilder 复用/减少事件对象分配等更大改动，本轮未做。该缓存作为低风险 CPU 侧清理保留（所有 UI 流程/运行时演示通过）。
- V0.7.20 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.20）、championsdemo 26/26（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入）、autodemo 15/15（5:2；shots 26/6、passes 21/25、saves 0/13、skills 21/9、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7）、featuredemo 14/14+complete、controldemo 9/9（无 retry，45s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0720_UiTextCache.md`。

## 2026-12-25 V0.7.21 阶段5 内容扩展：第四项原创单机赛事「世界冠军杯」（8 队 knockout8）+ 任务“世界冠军杯冠军”（+800 金币）+ 9 任务列表布局
- `GGOEventSystem.BuildEvents` 新增 `world_cup`：name 世界冠军杯，format `knockout8`（复用 8 队淘汰赛状态机 7 场），teamIds = tango、shura、demon、shen_dun、hornet、wheel、wolf、flying_bird；rewardCoins **2000**（游戏设计建议）、rewardTeamId `phantom`（魔法幻影闪闪队）、rewardPlayerId `phantom_huoshi`（火石）、rewardSkillId `starlight_shot`（闪星射球）；unlockCondition“完成冠军联赛杯并领取奖励后开放”；description 明确“原创单机赛事（非官方原作赛事）”。`StartEvent` 门控：`if (eventId == "world_cup" && !data.profile.completedEventIds.Contains("champions_cup")) return false;`（仅完成冠军联赛杯但未领取奖励仍锁定）。赛程：1/4 决赛 探戈vs修罗门、恶魔之名vs神盾、大黄蜂vs飞轮、军狼vs飞鸟 → 半决赛 2 场 → 决赛 1 场 → 冠军；平局不推进、已赛场次不可重复记录、奖励不可重复领取（复用既有 knockout8 状态机与 ClaimRewards 通用奖励逻辑）。
- `GGOStorySystem.BuildQuests` 新增 `world_champion`“世界冠军杯冠军”（完成世界冠军杯赛事，condition `completedEventIds contains world_cup`，rewardCoins **800** 游戏设计建议）；`RefreshQuests` 新增 case；任务总数 8→9，既有 8 项不变。
- 赛事菜单 UI（`GGOApp.ShowEventMenu`）：新增按钮 `PickWorldCup`（y=-278；未解锁灰显“世界冠军杯：完成冠军联赛杯后开放”并提示“需先完成冠军联赛杯并领取奖励”；已解锁高亮“切换：世界冠军杯（8 队）”，点击 `selectedEventId="world_cup"` 并重建菜单）；布局调整：PickRookie -198→-194、PickChampions -244→-236、State -296→-322、PlayNext -338→-360、Start（有下一场 -398→-414 / 否则 -338→-360）、Claim -398→-414、Back 不变；Start 失败提示新增 world_cup 分支；Claim 成功提示新增“已领取：2000 金币 + 魔法幻影/火石/闪星射球解锁”。`GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickWorldCup")`。
- 任务列表 UI 适配 9 项：`ShowQuestMenu` 面板高度 780→860（起始 -112、行距 76 不变；第 9 项标题 -720、描述 -748 底部约 -772，返回按钮顶部约 -790，不再重叠）。截图 `10-quests-8.png` 目视：已完成 8/9 · 金币 6950，9 项任务全部显示（含“世界冠军杯冠军 ○ 未完成 · 完成世界冠军杯赛事 · 奖励 800 金币”），返回按钮无遮挡。
- 核心新增 `V090WorldCupTests` 14 项（配置/任务配置/新存档不能开始/仅完成前序未领取仍锁定·领取冠军联赛杯后可开始/开始生成 4 场 1/4 决赛/四场后生成半决赛/重复记录拒绝/半决赛后生成决赛/决赛冠军完成/奖励 2000 金币+解锁 phantom·phantom_huoshi·starlight_shot/不可重复领取/新任务 world_champion +800 只发一次/存档恢复/RecordMatchResult 自动回写）→ 核心 **394/394 PASS**（`artifacts/unity-tests-v0721b.log`；V06ChallengeCupTests/V086ChampionsCupTests/V089ChampionsRoadTests 任务总数断言 8→9）。
- 运行时演示扩展：`-championsdemo` 新增第 8b2 步（完成并领取冠军联赛杯后真实点击 Events → PickWorldCup → Start）：`events_world_cup_unlocked_button => ok :: open=True label=切换：世界冠军杯（8 队）`；`pick_world_cup_selected => ok :: selected=world_cup`；`start_world_cup_via_ui => ok :: event=world_cup stage=QuarterFinal n=4`；总 **29/29 ok**（`artifacts/unity-v0721-championsdemo.log`、`unity-player-championsdemo-v0721.log`；截图 11 张 `artifacts/unity-champions-shots/`；目视 `11-world-cup.png` 四切换按钮纵向排列无重叠、标题/描述/参赛队/当前进度/PlayNext/Start/Back 正常）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/9；`quest_champions_road_done_via_ui` 现显示 completedQuests=8/9。
- 版本：bundleVersion **0.7.21**；Windows 构建 Succeeded 0 errors **71,201,180 bytes**（`artifacts/unity-buildwin-v0721.log`）。
- V0.7.21 构建全量运行时回归：championsdemo 29/29、autodemo 15/15（2:0；shots 22/0、passes 20/26、saves 0/10、skills 17/4、combos 1/0、hm 1/0、arrayEvents 2、goalEvents 2）、featuredemo 14/14+complete、controldemo 3 次运行均 8 ok + 1 retry（out_of_range、out_of_range、主动抢断未成功，短暂动作僵直），每次 complete ok（本构建未取得无 retry 的 9/9，属既有主动抢断时机抖动）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.21；赛事菜单检查含 PickWorldCup）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_WorldCup_V0721.md`。

## 2026-12-25 V0.7.22 阶段5 运行时演示：第四项原创单机赛事「世界冠军杯」完整 UI 流程（真实 PlayNext→终场回写→Claim 领奖→Quests 结算）
- 运行时演示扩展（`GGOAppChampionsDemo.cs`）：在 V0.7.21 的 29 步基础上新增第 8b3 步（共 **35 步**）：`world_cup_play_next_real_match`（真实点击 PlayNext 启动 tango vs shura stage=Playing half=30）；`world_cup_match_fulltime_report`（DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→Time.timeScale=1→等待 0.6s→FullTime reportShown=True 2:0）；`world_cup_result_recorded_on_fulltime`（真实 Update 终场回写 RecordActiveEventResult 写入 fixture[0] 2:0 played=True、stage=QuarterFinal、fixtures=4）；`world_cup_bracket_completed_core_api`（其余 6 场核心 API：恶魔之名 1:0 神盾、大黄蜂 3:1 飞轮、军狼 0:2 飞鸟、探戈 1:0 恶魔之名、大黄蜂 2:1 飞鸟、探戈 2:1 大黄蜂 → Completed champion=tango fixtures=7）；`world_cup_claim_rewards_via_ui`（回主菜单→真实点击 Events→Claim 按钮可见→点击领取：coins 4050→6050 +2000、rewardsClaimed=True、解锁 phantom/phantom_huoshi/starlight_shot 校验通过、completedEventIds 含 world_cup）；`quest_world_champion_via_ui`（Back→主菜单→真实点击 Quests→9 项任务显示、Q_world_champion 存在、world_champion 结算 +800 金币 coins 6050→6850、completedQuests=7/9、金币不二次增加）；随后继续 8c 冠军之路完整 UI 流程：`story_champions_04_finale_rewards`（coins 8950→9750）、`quest_champions_road_done_via_ui`（completedQuests=9/9、coins 9750→9750）、`user_slot1_untouched`（领队/matches=0/coins=100）、`champions_demo_complete`。实测 **35/35 ok**（`artifacts/unity-v0722-championsdemo.log`、`unity-player-championsdemo-v0722.log`；截图 15 张 `artifacts/unity-champions-shots/`；目视 `15-quests-9.png`：已完成 7/9 · 金币 6850，9 项任务全部显示，世界冠军杯冠军 ✓ 已完成 · 奖励 800 金币，返回按钮无遮挡）。
- 说明：第一场 1/4 决赛比分为 DebugSetScore(2,0) 演示设定（非 AI 实战结果）；其余 6 场用核心 API RecordResult 完成（混合路径，非 7 场全部运行时逐场点击）；`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0722-championsdemo.log`。
- 版本：bundleVersion **0.7.22**；Windows 构建 Succeeded 0 errors **71,205,276 bytes**（`artifacts/unity-buildwin-v0722.log`）。核心未改逻辑，沿用 V0.7.21 **394/394**（`artifacts/unity-tests-v0721b.log`）。
- V0.7.22 构建全量运行时回归：championsdemo 35/35、autodemo 15/15（2:0；shots 15/5、passes 47/32、saves 1/7、skills 16/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 2）、featuredemo 14/14+complete、controldemo 2 次运行均 8 ok + 1 retry:out_of_range（每次 complete ok；本构建未取得无 retry 的 9/9，属既有主动抢断时机抖动）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.22；赛事菜单检查含 PickWorldCup）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_WorldCup_V0722_Runtime.md`。

## 2026-12-25 V0.7.22 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0722.md`：V0.7.22 候选版交付物/版本信息（71,205,276 bytes，0 errors，bundleVersion 0.7.22；本地最新 41f6568，代码/构建对应 27e0dec；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 394/394；V0.7.22 构建 13 项运行时演示/UI 流程结果；V0.7.20 性能复测与 V0.7.18/19/20 优化/归因结论；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（4 赛事/3 原创支线/9 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.22_Windows_x64_RC.zip`：**27,023,058 bytes**，SHA256 `C0F98596A8DF76B078BE397E58AE75305CAC6FBDD3D61F7B7359EC98AA3F767F`，138 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 10 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0722/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/Performance V0720）。来源 `UnityProject/Build/`（V0.7.22，71,205,276 bytes，0 errors）。
- 验证：ZipFile 读取条目 138、Docs 10 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0722` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2009 awakeEndRealtimeMs=2130 awakeDurationMs=122 firstUpdateRealtimeMs=2642 firstFrameDeltaMs=2635`（`artifacts/unity-player-rcverify-v0722.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **35/35 ok**（`artifacts/unity-v0722-rc-championsdemo.log`、`unity-player-rcverify-champions-v0722.log`；27s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9 + 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0722_Package.md`。

## 2026-12-25 V0.7.23 阶段6 性能优化：比赛 UI 文本脏检查（长时 GC 次数较 V0.7.20 再降约 5–9%）
- 代码：`GGOApp` 新增脏检查缓存字段（`uiLastScoreHome/Away`、`uiLastClockKey`、`uiLastPossHome/Away`、`uiLastShotsHome/Away`、`uiLastSotHome/Away`、`uiLastSkillHome/Away`、`uiLastComboHome`、`uiLastHmHome`、`uiLastSavesHome/Away`、`uiLastFeedCount`、`uiLastRosterMode[]`、`uiLastRosterHold[]`、`uiLastRosterLabel[]`、`uiLastHomeDef`、`uiLastAwayDef`、`uiLastLeaderName`、`uiLastLeaderStyle`），在 `uiTextCacheRoot != gameRoot` 缓存重建块中全部重置；`RefreshGameUiInner` 对比分/时钟（Stage+Half+显示秒 key）/控球率/射门射正/领队徽章/统计行/主客队名与左侧标题/名单状态（mode+holding+slot.label）/战报流（Feed.Count）做脏检查，仅当显示值变化时才做字符串插值并赋值 `Text.text`。未改技能卡/战术摘要/人机合一/对手分析等仍每刷新重建。bundleVersion **0.7.23**；Windows 构建 Succeeded 0 errors **71,206,812 bytes**（`artifacts/unity-buildwin-v0723.log`）；核心沿用 **394/394**（`artifacts/unity-tests-v0723.log`）。
- 性能对比（V0.7.23 vs V0.7.20 基线）：`-perfdemo` 3 场 avgMs 16.75/16.68/16.71（基线 16.73/16.73/16.75）、maxMs 2881.61、steadyAvgMs 16.91/16.81/16.78（16.93/16.82/16.79）、steadyMaxMs 87.13（86.68）、hitches 1/1/1、spikes 3/3/3、spikeGc 3/3/3、gcDelta 36/65/93 合计 194（基线 36/60/91 合计 187，短场噪声无明确下降）、peakMem 12.2/16.6/16.6MB；`-camerademo` avgMs 23.69、maxMs 2861.11、samples 424、steadyAvgMs 16.98、steadyMaxMs 86.62、hitches 1、spikes 2、spikeGc 2、gcDelta 15（基线 17）、peakMem 11.6MB；`-longperfdemo` 2×45s avgMs 16.73、maxMs 2868.21、steadyAvgMs 16.70、steadyMaxMs 86.20、hitches 1、spikes 3、spikeGc 3、**gcDelta 173（基线 190，−17，−8.9%）**、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.76、maxMs 2865.01、steadyAvgMs 16.69、steadyMaxMs 85.30、hitches 1、spikes 3、spikeGc 3、**gcDelta 331（基线 348，−17，−4.9%）**、peakMem 11.6MB；4 项均 complete ok。
- 结论（如实）：长时对局 GC 次数进一步下降（2×45s 190→173、2×90s 348→331；相对 V0.7.17 基线 203/385 累计下降约 14.8%/14.0%）；短场 perfdemo gcDelta 187→194 略升属噪声；camerademo 17→15；稳态平均帧时间保持 16.69–16.98ms 未变差；稳态尖峰次数未变（3/3/3、2、3、3），全部仍与 GC 计数变化同帧（spikeGc=spikes）；对局中 85–87ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项；脏检查仅覆盖部分高频文本，技能卡/战术摘要/人机合一/对手分析等仍每刷新重建。
- V0.7.23 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.23）、championsdemo 35/35（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入）、autodemo 15/15（5:0；shots 20/3、passes 25/21、saves 2/7、skills 19/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 5）、featuredemo 14/14+complete、controldemo 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0723_UiDirtyChecks.md`。

## 2026-12-25 V0.7.24 阶段6 性能优化：扩大 UI 文本脏检查范围 + 人机合一/对手分析节流 0.45s（长时 GC 次数较 V0.7.23 再降约 3.6–4.0%）
- 代码：`GGOApp` 新增缓存字段（`uiLastSelTargetId`、`uiLastSelSkillId`、`uiLastSelWhy`、`uiLastSelSkillIndex`、`uiLastSelControlled`、`uiLastTacticId`、`uiLastTacticRemain`、`uiLastArrayId`、`uiLastArrayTenths`、`uiLastSlowTime`、`uiLastSkillMainName`、`uiLastAceId`），在 `uiTextCacheRoot != gameRoot` 缓存重建块中全部重置；`RefreshGameUiInner` 扩大脏检查：选中详情/技能卡（target.Id、selectedSkillIndex、controlledTarget、skill.skillId、why 任一变化才重建 selectedText/skillCardTitle/skillCardBody 含 StringBuilder；无目标时仅在从有目标切到全队时写一次全队提示）、战术摘要（tactic.id + 剩余秒四舍五入）、战阵状态（arr.arrayId + 剩余时间十分之一秒）、王牌按钮标签（王牌球员 Id）、释放按钮标签（SkillShortName 变化）；人机合一 `hmText` 与对手分析 `intelText` 由每 90ms 重建改为约 0.45s 重建一次（`Time.unscaledTime - uiLastSlowTime > 0.45f`，hmSyncFill 随该节流更新约 2.2Hz）。未改复刻按钮标签/阵型按钮/战术按钮颜色/镜头按钮等。bundleVersion **0.7.24**；Windows 构建 Succeeded 0 errors **71,207,836 bytes**（`artifacts/unity-buildwin-v0724.log`）；核心沿用 **394/394**（`artifacts/unity-tests-v0724.log`）。
- 性能对比（V0.7.24 vs V0.7.23 基线）：`-perfdemo` 3 场 avgMs 16.72/16.71/16.70（基线 16.75/16.68/16.71）、maxMs 3075.92、steadyAvgMs 16.95/16.84/16.79（16.91/16.81/16.78）、steadyMaxMs 96.37（87.13）、hitches 1/1/1、spikes 2/2/2、spikeGc 2/2/2（基线 3/3/3、3/3/3）、gcDelta 35/62/91 合计 188（基线 36/65/93 合计 194，−6，约 −3.1%）、peakMem 12.2/16.6/16.6MB；`-camerademo` avgMs 23.74、maxMs 2869.23、samples 422、steadyAvgMs 16.98、steadyMaxMs 84.69、hitches 1、spikes 2、spikeGc 2、gcDelta 15（基线 15）、peakMem 11.6MB；`-longperfdemo` 2×45s avgMs 16.74、maxMs 2864.71、steadyAvgMs 16.70、steadyMaxMs 86.49、hitches 1、spikes 3、spikeGc 3、**gcDelta 166（基线 173，−7，−4.0%）**、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.73、maxMs 2882.75、steadyAvgMs 16.68、steadyMaxMs 86.12、hitches 1、spikes 3、spikeGc 3、**gcDelta 319（基线 331，−12，−3.6%）**、peakMem 11.6MB；4 项均 complete ok。
- 结论（如实）：长时对局 GC 次数进一步小幅下降（2×45s 173→166、2×90s 331→319；相对 V0.7.17 基线 203/385 累计下降约 18.2%/17.1%）；短场 perfdemo gcDelta 194→188（−6）、尖峰次数 3/3/3→2/2/2（减少 1 次）但单次 steadyMaxMs 87.13→96.37（仍在 50–100ms 尖峰带内，属 GC 暂停波动）；camerademo gcDelta 15→15 持平、尖峰 2→2；稳态平均帧时间保持 16.68–16.98ms 未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、3）；对局中 84–96ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项；人机合一/对手分析文本更新频率降至约 2.2Hz（0.45s）。
- V0.7.24 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.24）、championsdemo 35/35（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入）、autodemo 15/15（1:0；shots 11/4、passes 48/58、saves 1/6、skills 20/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 1）、featuredemo 14/14+complete、controldemo 首跑 8 ok + 1 retry:out_of_range（complete ok）复跑 9/9（无 retry，32s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0724_UiDirtyChecks2.md`。

## 2026-12-25 V0.7.25 阶段6 性能优化：名单行 RowStatus 引用缓存 + 复刻按钮标签脏检查（短场 GC 次数下降约 5%，长时与 V0.7.24 持平/噪声）
- 代码：`GGOApp` 新增 `rowStatusRects` 字典（`Dictionary<string, RectTransform>`），在 UI 重建清空 `rowNames` 时一并 `rowStatusRects.Clear()`；`PlaceRowName` 中 `RowStatus` 的 RectTransform 仅首次 `Find`/`GetComponent` 并缓存，同时设置一次 `anchoredPosition=(44,-12)`、`sizeDelta=(190,16)`，后续刷新不再 Find/GetComponent/重复设置布局；名字文本改为 `if (t.text != p.Name) t.text = p.Name;`。复刻按钮标签新增 `uiLastReuseSkillId`、`uiLastReuseReady`、`uiLastReuseHasLearned`（随 gameRoot 重建重置）；每刷新仍计算 hasLearned/learnedId/reuseReady（CheckReuseEligibility），但仅当三者任一变化时才重建 `复刻:技能名 (K)`/`未就绪`/`复刻 (K)` 字符串并赋值 `uiReuseLabel.text`；`GGOUiKit.SetBtn` 仍每刷新更新按钮可交互/颜色。bundleVersion **0.7.25**；Windows 构建 Succeeded 0 errors **71,207,836 bytes**（`artifacts/unity-buildwin-v0725.log`）；核心沿用 **394/394**（`artifacts/unity-tests-v0725.log`）。
- 性能对比（V0.7.25 vs V0.7.24 基线）：`-perfdemo` 3 场 avgMs 16.70/16.69/16.68（基线 16.72/16.71/16.70）、maxMs 2873.21、steadyAvgMs 16.90/16.81/16.77（16.95/16.84/16.79）、steadyMaxMs 86.45（96.37）、hitches 1/1/1、spikes 2/2/2、spikeGc 2/2/2、**gcDelta 31/59/88 合计 178（基线 35/62/91 合计 188，−10，约 −5.3%）**、peakMem 11.5/16.6/16.6MB；`-camerademo` avgMs 23.73、maxMs 2868.86、samples 423、steadyAvgMs 16.99、steadyMaxMs 87.35、hitches 1、spikes 2、spikeGc 2、gcDelta 15（基线 15）、peakMem 11.6MB；`-longperfdemo` 2×45s avgMs 16.74、maxMs 2867.09、steadyAvgMs 16.70、steadyMaxMs 86.96、hitches 1、spikes 3、spikeGc 3、gcDelta 171（基线 166，+5，噪声范围无明确改善）、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.71、maxMs 2866.20、steadyAvgMs 16.68、steadyMaxMs 88.25、hitches 1、spikes 2、spikeGc 2（基线 3/3）、gcDelta 329（基线 319，+10，噪声范围无明确改善）、peakMem 11.6MB；4 项均 complete ok。
- 结论（如实）：短场 perfdemo gcDelta 188→178（−10，约 −5.3%）、steadyMaxMs 96.37→86.45；长时对局 166→171（+5）、319→329（+10）均在运行波动范围，相对 V0.7.24 无明确改善；相对 V0.7.17 基线 203/385 累计下降约 15.8%/14.5%（V0.7.24 为 18.2%/17.1%）；camerademo gcDelta 15→15 持平；稳态平均帧时间保持 16.68–16.99ms 未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、2）；对局中 86–88ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。本轮改动作为低风险 CPU 侧清理保留（每刷新减少 5 次 Transform.Find("RowStatus") + 10 次 GetComponent<RectTransform>() 及重复布局设置，复刻标签仅状态变化时重建），但 GC 收益仅在短场可见，长时未复现。
- V0.7.25 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.25）、championsdemo 35/35（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入）、autodemo 首跑 14 ok + 1 fail（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）复跑 15/15 ok（5:0；shots 19/0、passes 20/26、saves 0/6、skills 14/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 5）、featuredemo 14/14+complete、controldemo 9/9（无 retry，19s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0725_UiRowReuseCache.md`。

## 2026-12-25 V0.7.26 阶段6 性能优化：绝招列表按球员缓存（`GGOSkillSystem.SkillsForPlayer`）——GC 次数无显著变化（噪声范围）
- 代码：`GGOSkillSystem` 新增 `skillCache`（Implemented）与 `skillCachePending`（includePending=true）两个 `Dictionary<string, List<GGOSkillDef>>`；`SkillsForPlayer` 先查对应缓存，命中直接返回同一 List 实例；未命中按原逻辑构建（db.Card → skillIds/comboSkillIds/humanMachineSkillIds → 去重/过滤 Implemented）并写入缓存；未知球员返回空列表并缓存（playerId==null 不缓存）。安全性：db 不可变；全部调用点（GGOBrain 4 处、GGOApp 选中/技能按钮/演示、测试）均为只读遍历/Exists/FindIndex/ConvertAll，无修改返回列表的调用。核心新增 `V091SkillListCacheTests` 1 项（同一球员重复查询返回同一列表实例、Implemented 与 includePending 分开缓存、未知球员返回空列表并缓存）→ PASS（a=9 p=9 none=0）；核心 **395/395 PASS**（`artifacts/unity-tests-v0726.log`）。bundleVersion **0.7.26**；Windows 构建 Succeeded 0 errors **71,208,348 bytes**（`artifacts/unity-buildwin-v0726.log`）。
- 性能对比（V0.7.26 vs V0.7.25 基线）：`-perfdemo` 3 场 avgMs 16.71/16.68/16.70（基线 16.70/16.69/16.68）、maxMs 3082.98、steadyAvgMs 16.94/16.82/16.78（16.90/16.81/16.77）、steadyMaxMs 95.84（86.45）、hitches 1/1/1、spikes 2/2/2、spikeGc 2/2/2、gcDelta 31/61/85 合计 177（基线 31/59/88 合计 178，−1，噪声）、peakMem 12.6/16.6/16.6MB；`-camerademo` avgMs 23.72、maxMs 2866.47、samples 423、steadyAvgMs 16.99、steadyMaxMs 86.88、hitches 1、spikes 2、spikeGc 2、gcDelta 16（基线 15，+1）、peakMem 11.6MB；`-longperfdemo` 2×45s avgMs 16.77、maxMs 2862.51、steadyAvgMs 16.70、steadyMaxMs 87.65、hitches 1、spikes 3、spikeGc 3、gcDelta 166（基线 171，−5，约 −2.9%，噪声范围）、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.77、maxMs 2854.80、steadyAvgMs 16.69、steadyMaxMs 87.84、hitches 1、spikes 3、spikeGc 3（基线 2/2）、gcDelta 325（基线 329，−4，约 −1.2%，噪声范围）、peakMem 11.6MB；4 项均 complete ok。
- 结论（如实）：性能演示 GC 次数无显著变化（−1/+1/−5/−4，均在运行波动范围）；相对 V0.7.24（166/319）长时 166/325 亦无明确改善；相对 V0.7.17 基线 203/385 累计下降约 18.2%/15.6%；稳态平均帧时间保持 16.68–16.99ms 未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、3）；对局中 86–96ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。本轮改动作为低风险分配清理保留（`SkillsForPlayer` 不再每次调用分配 List<GGOSkillDef>/List<string>/AddRange；AI 决策与 UI 选中详情/SkillShortName 热路径），核心测试确认同一球员重复查询返回同一实例；性能演示可能未充分覆盖 AI 技能查询密集场景，故 GC 收益未在本次数据中体现。
- V0.7.26 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.26）、championsdemo 35/35（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入）、autodemo 首跑 14 ok + 1 fail（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）复跑 15/15 ok（3:2；shots 14/6、passes 33/32、saves 0/5、skills 19/6、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5）、featuredemo 14/14+complete、controldemo 9/9（无 retry，20s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0726_SkillListCache.md`。

## 2026-12-25 V0.7.26 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0726.md`：V0.7.26 候选版交付物/版本信息（71,208,348 bytes，0 errors，bundleVersion 0.7.26；本地最新 c8324f6，代码/构建对应 64a1bf8；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 395/395；V0.7.26 构建 13 项运行时演示/UI 流程结果；V0.7.26 性能复测与 V0.7.18/19/20/23/24/25/26 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（4 赛事/3 原创支线/9 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.26_Windows_x64_RC.zip`：**27,040,314 bytes**，SHA256 `2EDA98C3F4033E2F797BBD6F91C5DA4B2287C9DA55A3B3A2B344F4830FC34EB8`，141 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 13 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0726/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/Performance V0723/V0724/V0725/V0726）。来源 `UnityProject/Build/`（V0.7.26，71,208,348 bytes，0 errors）。
- 验证：ZipFile 读取条目 141、Docs 13 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0726` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2010 awakeEndRealtimeMs=2121 awakeDurationMs=111 firstUpdateRealtimeMs=2633 firstFrameDeltaMs=2626`（`artifacts/unity-player-rcverify-v0726.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **35/35 ok**（`artifacts/unity-v0726-rc-championsdemo.log`、`unity-player-rcverify-champions-v0726.log`；27s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9 + 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0726_Package.md`。

## 2026-12-25 V0.7.26 RC 分发包扩展复验（解压后可执行文件的 UI 全流程与自动对局）
- 重新解压 `artifacts/GGOArena_V0.7.26_Windows_x64_RC.zip`（SHA256 复核一致 `2EDA98C3F4033E2F797BBD6F91C5DA4B2287C9DA55A3B3A2B344F4830FC34EB8`）到临时目录 `artifacts/_rc_verify_v0726b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0726-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0726.log`；副标题 `单机版 · 选择入口 · V0.7.26`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0726-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0726.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0726c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0726-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0726.log`；2:0；shots 9/6、passes 37/27、saves 0/2、skills 16/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 2；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0726_Package.md` 已追加该复验。

## 2026-12-25 V0.7.27 阶段5 内容扩展：第四条原创支线「世界之路」（4 节点）+ 任务“世界之路”（+400 金币）+ 10 任务列表布局
- `GGOStorySystem`：新增 `WorldRoadChapterId="world_road"`、`WorldRoadNodes=BuildWorldRoadNodes()`（4 节点，全部 isOriginalSideStory=true）：world_01 启程·世界之路（对话，高迅）；world_02 幻影考验·魔法幻影（对手 phantom，奖励 300 金币）；world_03 修罗考验·修罗门（对手 shura，奖励 400 金币）；world_04 世界之路·收官（对话，奖励 600 金币 + 解锁 phantom/phantom_huohua/starlight_shot）。`NodesFor` 支持 world_road；`FindNode` 搜索四条支线全部节点；`StartStory` 门控：world_road 需 `IsStoryComplete(data, ChampionsRoadChapterId)`（仅完成新星杯之路与挑战之路不够）；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 经 NodesFor 自动支持；storyChapters 四章节并存。新增任务 `world_road_done`“世界之路”（完成 world_04，奖励 400 金币，游戏设计建议）；`RefreshQuests` 新增 case；任务总数 9→10。
- 剧情菜单 UI（`GGOApp.ShowStoryMenu`）：新增按钮 `PickWorldRoad`（y=-196；未解锁灰显“世界之路：完成冠军之路后开放”并提示“需先完成原创支线「冠军之路」”；已解锁高亮“世界之路（4 节点）”，点击 StartStory(world_road) 并保存/重建菜单）；面板高度 620→660；ChapterNow y -196→-238 支持四章节名称；完成态 Text -240→-282、GoStar -330→-372、GoChampions -390→-432、新增 GoWorld（y=-492，“体验第四条原创支线：世界之路”，当已解锁且当前不在世界之路时显示）；进行态 NodeTitle -236→-278、Speaker -278→-320、Text -322→-364、Reward -426→-468、Next/Play -468→-510；Back 不变。`GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickWorldRoad")`。
- 任务列表 UI 适配 10 项：`ShowQuestMenu` 起始 y -112→-108、行距 76→68（面板保持 860）；第 10 项标题 -720、描述 -748（底部约 -772），返回按钮顶部约 -790，不再重叠。截图 `15-quests-9.png` 目视：已完成 9/10 · 金币 9750，10 项任务全部显示（含“世界之路 ○ 未完成 · 完成原创支线「世界之路」· 奖励 400 金币”），返回按钮无遮挡。
- 核心新增 `V092WorldRoadTests` 14 项（配置/节点奖励/任务配置/新存档与仅完成新星杯+挑战之路均不能开始/完成冠军之路后开始 world_01 四章节并存/对话推进 world_02/失败不推进可重试/胜魔法幻影→world_03 +300/胜修罗门→world_04 +400/收官 +600 金币+解锁 phantom·phantom_huohua·starlight_shot/新任务 world_road_done +400 只发一次/存档恢复四章节与节点 4/旧存档兼容）→ 核心 **409/409 PASS**（`artifacts/unity-tests-v0727.log`；V06ChallengeCupTests/V086ChampionsCupTests/V089ChampionsRoadTests/V090WorldCupTests/V091SkillListCacheTests 任务总数断言 9→10）。
- 运行时演示扩展：`-championsdemo` 新增第 8e 步（完成冠军之路后真实点击 Story → PickWorldRoad → Next）：`story_world_unlocked_button => ok :: open=True label=世界之路（4 节点）`；`story_pick_world_road => ok :: chapter=world_road node=world_01`；`story_next_to_phantom_match_node => ok :: node=world_02 opp=phantom playLabel=进行剧情比赛：赤足 vs 魔法幻影`；总 **38/38 ok**（`artifacts/unity-v0727-championsdemo.log`、`unity-player-championsdemo-v0727.log`；截图 17 张 `artifacts/unity-champions-shots/`；目视 `17-story-phantom-node.png` 四章节按钮纵向排列无重叠、当前章节世界之路、节点标题/讲述/奖励 300 金币/Play 按钮/返回按钮正常）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/10；`quest_world_champion_via_ui` 7/10；`quest_champions_road_done_via_ui` 9/10。
- 版本：bundleVersion **0.7.27**；Windows 构建 Succeeded 0 errors **71,211,932 bytes**（`artifacts/unity-buildwin-v0727.log`）。
- V0.7.27 构建全量运行时回归：championsdemo 38/38、autodemo 15/15（4:1；shots 22/8、passes 21/33、saves 6/8、skills 17/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 5）、featuredemo 14/14+complete、controldemo 2 次运行均 8 ok + 1 retry:out_of_range（每次 complete ok；本构建未取得无 retry 的 9/9，属既有主动抢断时机抖动）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.812m、maxVy 4.19m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.27；剧情菜单检查含 PickWorldRoad）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_WorldRoad_V0727.md`。

## 2026-12-25 V0.7.28 阶段5 运行时演示：第四条原创支线「世界之路」完整 UI 流程（两场剧情比赛→收官→任务结算）
- 运行时演示扩展（`GGOAppChampionsDemo.cs`）：在 V0.7.27 的 38 步基础上新增第 8f 步（共 **46 步**），复用 `PlayDeterministicStoryMatch(oppId, tag)`：`story_world_02_play_real_match`（clicked=True chizu vs phantom stage=Playing half=30）；`story_world_02_fulltime_report`（FullTime reportShown=True 2:0）；`story_world_02_won_to_shura`（node=world_03 opp=shura coins=10050，真实终场回写 RecordActiveStoryResult 推进节点并发放 300 金币）；`story_world_03_play_real_match`（chizu vs shura）；`story_world_03_fulltime_report`（2:0）；`story_world_03_won_to_finale`（node=world_04 coins=10450）；`story_world_04_finale_rewards`（点击 Next 完成收官：coins 10450→11450，+600 节点奖励 + 解锁 phantom/phantom_huohua/starlight_shot；RefreshQuests 同时结算 world_road_done +400）；`quest_world_road_done_via_ui`（回主菜单→真实点击 Quests→10 项任务显示、Q_world_road_done 存在、coins 11450→11450 不二次增加、completedQuests=10/10）；`user_slot1_untouched`（领队/matches=0/coins=100）；`champions_demo_complete`。实测 **46/46 ok**（`artifacts/unity-v0728-championsdemo.log`、`unity-player-championsdemo-v0728.log`；截图 19 张 `artifacts/unity-champions-shots/`；目视 `19-quests-10.png`：已完成 10/10 · 金币 11450，10 项任务全部显示，世界之路 ✓ 已完成 · 奖励 400 金币，返回按钮无遮挡）。
- 说明：两场剧情比赛比分为 DebugSetScore(2,0) 演示设定（非 AI 实战结果）；真实流程覆盖 Play 启动、半场/全场推进、终场报告、节点推进/奖励/解锁与任务结算；`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0728-championsdemo.log`。
- 版本：bundleVersion **0.7.28**；Windows 构建 Succeeded 0 errors **71,214,492 bytes**（`artifacts/unity-buildwin-v0728.log`）。核心未改逻辑，沿用 V0.7.27 **409/409**（`artifacts/unity-tests-v0727.log`）。
- V0.7.28 构建全量运行时回归：championsdemo 46/46、autodemo 15/15（3:0；shots 10/5、passes 35/32、saves 2/3、skills 17/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 3）、featuredemo 14/14+complete、controldemo 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.811m、maxVy 4.29m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.28；剧情菜单检查含 PickWorldRoad）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_WorldRoad_V0728_Runtime.md`。

## 2026-12-25 V0.7.28 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0728.md`：V0.7.28 候选版交付物/版本信息（71,214,492 bytes，0 errors，bundleVersion 0.7.28；本地最新 7334e64，代码/构建对应 6efb202；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 409/409；V0.7.28 构建 13 项运行时演示/UI 流程结果；V0.7.26 性能复测与 V0.7.18/19/20/23/24/25/26 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（4 赛事/4 原创支线/10 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.28_Windows_x64_RC.zip`：**27,051,339 bytes**，SHA256 `E0D5D33F7047A3570596BCBCD32FE28AE4E6D6D78E2E8ADEF01C58C68EAC1CC2`，143 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 15 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0728/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/WorldRoad V0727/WorldRoad V0728 Runtime/Performance V0723/V0724/V0725/V0726）。来源 `UnityProject/Build/`（V0.7.28，71,214,492 bytes，0 errors）。
- 验证：ZipFile 读取条目 143、Docs 15 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0728` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2009 awakeEndRealtimeMs=2121 awakeDurationMs=111 firstUpdateRealtimeMs=2633 firstFrameDeltaMs=2625`（`artifacts/unity-player-rcverify-v0728.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **46/46 ok**（`artifacts/unity-v0728-rc-championsdemo.log`、`unity-player-rcverify-champions-v0728.log`；35s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + Quests 10/10 + 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0728_Package.md`。

## 2026-12-25 V0.7.29 阶段6 性能优化：缓存按钮背景 Image 与阵型 id（GC 次数无显著变化，噪声范围）
- 代码：`GGOApp` 新增缓存字段 `uiTacticBg[]`、`uiFormationBg[]`、`uiCamBg[]`、`uiTakeoverBg`、`uiTeamAllBg`、`uiReuseBg`、`uiFormationIds[]`；在 `uiTextCacheRoot != gameRoot` 缓存重建块中一次性建立（战术按钮 9 个背景 Image、阵型按钮 3 个背景 Image 与阵型 id（`name.Replace("Formation_", "")` 只做一次）、镜头按钮 3 个背景 Image、接管/全队/复刻按钮背景 Image）；`RefreshGameUiInner` 改用缓存引用（战术按钮颜色、阵型按钮颜色与阵型查找、接管/全队/镜头按钮颜色；复刻按钮改为直接设置 `btnReuseSkill.interactable`、`uiReuseBg.color`、`uiReuseLabel.color`，不再调用 `GGOUiKit.SetBtn` 的 Bg+LabelOf）。bundleVersion **0.7.29**；Windows 构建 Succeeded 0 errors **71,215,004 bytes**（`artifacts/unity-buildwin-v0729.log`）；核心沿用 **409/409**（`artifacts/unity-tests-v0729.log`）。
- 性能对比（V0.7.29 vs V0.7.26 基线）：`-perfdemo` 3 场 avgMs 16.71/16.68/16.72（基线 16.71/16.68/16.70）、maxMs 3072.83、steadyAvgMs 16.89/16.79/16.77（16.94/16.82/16.78）、steadyMaxMs 94.19（95.84）、hitches 1/1/1、spikes 2/2/2、spikeGc 2/2/2、gcDelta 32/57/85 合计 174（基线 31/61/85 合计 177，−3，噪声）、peakMem 11.6/16.2/16.5MB；`-camerademo` avgMs 23.72、maxMs 2871.73、samples 424、steadyAvgMs 16.99、steadyMaxMs 87.13、hitches 1、spikes 2、spikeGc 2、gcDelta 16（基线 16）、peakMem 11.6MB；`-longperfdemo` 2×45s avgMs 16.73、maxMs 2870.08、steadyAvgMs 16.70、steadyMaxMs 88.26、hitches 1、spikes 3、spikeGc 3、gcDelta 167（基线 166，+1，噪声）、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.71、maxMs 2863.66、steadyAvgMs 16.68、steadyMaxMs 87.24、hitches 1、spikes 2、spikeGc 2（基线 3/3）、gcDelta 318（基线 325，−7，约 −2.2%，噪声范围）、peakMem 11.6MB；4 项均 complete ok。
- 结论（如实）：性能演示 GC 次数无显著变化（−3/0/+1/−7，均在运行波动范围）；相对 V0.7.17 基线 203/385 累计下降约 17.7%/17.4%；稳态平均帧时间保持 16.68–16.99ms 未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、2）；对局中 87–94ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。本轮改动作为低风险 CPU 侧清理保留（每刷新减少约 20 次 GetComponent<Image>() 与 3 次 name.Replace("Formation_", "") 字符串分配），GC 收益未在本次数据中显著体现。
- V0.7.29 构建全量运行时回归：uiflowdemo 写 35/35 读 13/13（副标题 V0.7.29）、championsdemo 46/46（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + Quests 10/10；用户 slot1 未写入）、autodemo 首跑 14 ok + 1 fail（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）复跑 15/15 ok（4:0；shots 14/2、passes 44/51、saves 1/3、skills 15/9、combos 1/0、hm 1/0、arrayEvents 2、goalEvents 4）、featuredemo 14/14+complete、controldemo 2 次运行均 8 ok + 1 retry（out_of_range、距离持球者过远（需 ≤0.20m）），每次 complete ok（本构建未取得无 retry 的 9/9，属既有主动抢断时机抖动）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.811m、maxVy 4.30m/s）、learnedsdemo 10/10。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_Performance_V0729_UiBgCache.md`。

## 2026-12-25 V0.7.29 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0729.md`：V0.7.29 候选版交付物/版本信息（71,215,004 bytes，0 errors，bundleVersion 0.7.29；本地最新 94d698d，代码/构建对应 eace1a6；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 409/409；V0.7.29 构建 13 项运行时演示/UI 流程结果；V0.7.29 性能复测与 V0.7.18/19/20/23/24/25/26/29 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（4 赛事/4 原创支线/10 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.29_Windows_x64_RC.zip`：**27,056,449 bytes**，SHA256 `6D08715533911864DDA8FC1A28E8F67D2938F36ADB91CA42A3C594E4C2299951`，144 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 16 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0729/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/WorldRoad V0727/WorldRoad V0728 Runtime/Performance V0723/V0724/V0725/V0726/V0729）。来源 `UnityProject/Build/`（V0.7.29，71,215,004 bytes，0 errors）。
- 验证：ZipFile 读取条目 144、Docs 16 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0729` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2013 awakeEndRealtimeMs=2125 awakeDurationMs=112 firstUpdateRealtimeMs=2637 firstFrameDeltaMs=2630`（`artifacts/unity-player-rcverify-v0729.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **46/46 ok**（`artifacts/unity-v0729-rc-championsdemo.log`、`unity-player-rcverify-champions-v0729.log`；35s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + Quests 10/10 + 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0729_Package.md`。

## 2026-12-25 V0.7.29 RC 分发包扩展复验（解压后可执行文件的 UI 全流程与自动对局）
- 重新解压 `artifacts/GGOArena_V0.7.29_Windows_x64_RC.zip`（SHA256 复核一致 `6D08715533911864DDA8FC1A28E8F67D2938F36ADB91CA42A3C594E4C2299951`）到临时目录 `artifacts/_rc_verify_v0729b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0729-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0729.log`；副标题 `单机版 · 选择入口 · V0.7.29`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0729-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0729.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0729c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0729-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0729.log`；1:2；shots 23/7、passes 13/25、saves 3/4、skills 16/7、combos 1/0、hm 1/0、arrayEvents 2、goalEvents 3；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0729_Package.md` 已追加该复验。

## 2026-12-25 V0.7.30 阶段5 内容扩展：第五项原创单机赛事「精英联赛」（8 队 knockout8）+ 任务“精英联赛冠军”（+1000 金币）+ 11 任务列表布局
- `GGOEventSystem`：新增 `GGOEventDef` `elite_league`（name 精英联赛，format knockout8，teamIds tango/shura/demon/shen_dun/hornet/wheel/wolf/phantom，rewardCoins 3000，rewardTeamId phantom，rewardPlayerId phantom_wushi，rewardSkillId phantom_save，unlockCondition 完成世界冠军杯并领取奖励后开放（原创单机赛事））；`StartEvent` 门控：`eventId == "elite_league" && !completedEventIds.Contains("world_cup")` → false。赛程沿用 knockout8：QF1 探戈 vs 修罗门、QF2 恶魔之名 vs 神盾、QF3 大黄蜂 vs 飞轮、QF4 军狼 vs 魔法幻影 → 半决赛（探戈 vs 恶魔之名、大黄蜂 vs 军狼）→ 决赛（探戈 vs 大黄蜂）→ 冠军探戈（核心测试以主队全胜路径验证）。
- `GGOStorySystem`：新增任务 `elite_champion`“精英联赛冠军”（完成 elite_league，奖励 1000 金币，游戏设计建议）；`RefreshQuests` 新增 case；任务总数 10→11。
- 赛事菜单 UI（`GGOApp.ShowEventMenu`）：新增按钮 `PickElite`（y=-320；未解锁灰显“精英联赛：完成世界冠军杯后开放”并提示“需先完成世界冠军杯并领取奖励”；已解锁高亮“切换：精英联赛（8 队）”，点击 selectedEventId="elite_league" 并重建菜单）；布局下移：State -322→-364、PlayNext -360→-402、Start hasNext ? -414 : -360 → -456 : -402、Claim -414→-456；Back 不变（面板 760；Claim 底部 -510，Back 顶部约 -702，无重叠）；Start 失败提示新增 elite_league 分支；Claim 成功 Toast 新增“已领取：3000 金币 + 魔法幻影/巫师/魅影扑救解锁”。`GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickElite")`。
- 任务列表 UI 适配 11 项：`ShowQuestMenu` 起始 y -108→-104、行距 68→62（面板保持 860）；第 11 项标题 -724、描述 -752（底部约 -776），返回按钮顶部约 -790，不再重叠。截图 `15-quests-9.png` 目视：已完成 7/11 · 金币 6850，11 项任务全部显示（含“精英联赛冠军 ○ 未完成 · 完成精英联赛赛事 · 奖励 1000 金币”），返回按钮无遮挡。
- 核心新增 `V093EliteLeagueTests` 15 项（配置/任务配置/新存档与仅完成新星杯+群星挑战杯+冠军联赛杯均不能开始/完成世界冠军杯后开始 QuarterFinal 4 场/赛程 QF1-QF4/QF1 回写 next=1/四分之一决赛完成→Semifinal 6 场/半决赛完成→Final 7 场/决赛完成 Completed champion=tango/冠军奖励 3000 金币+解锁 phantom·phantom_wushi·phantom_save/不可重复领取/新任务 elite_champion +1000 只发一次/存档恢复/旧存档兼容）→ 核心 **424/424 PASS**（`artifacts/unity-tests-v0730.log`；V06ChallengeCupTests/V086ChampionsCupTests/V089ChampionsRoadTests/V090WorldCupTests/V091SkillListCacheTests/V092WorldRoadTests 任务总数断言 10→11；V090WorldCupTests 赛事总数断言 >=4→>=5）。
- 运行时演示扩展：`-championsdemo` 新增第 8b4 步（完成世界冠军杯并领取奖励后真实点击 Events → 检查 PickElite 解锁标签 → Back）：`elite_league_unlocked_button => ok :: open=True label=切换：精英联赛（8 队）`；总 **47/47 ok**（`artifacts/unity-v0730-championsdemo.log`、`unity-player-championsdemo-v0730.log`；截图 20 张 `artifacts/unity-champions-shots/`；目视 `15b-elite-league.png` 五个切换按钮纵向排列无重叠、当前进度 Completed · 第 4 轮 · 冠军 tango、继续赛事按钮/返回按钮正常）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/11；`quest_world_champion_via_ui` 7/11；`quest_champions_road_done_via_ui` 9/11；`quest_world_road_done_via_ui` 10/11。
- 版本：bundleVersion **0.7.30**；Windows 构建 Succeeded 0 errors **71,217,052 bytes**（`artifacts/unity-buildwin-v0730.log`）。
- V0.7.30 构建全量运行时回归：championsdemo 47/47、autodemo 首跑 14 ok + 1 fail（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）复跑 15/15 ok（2:0；shots 14/5、passes 34/37、saves 3/5、skills 17/5、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 2）、featuredemo 14/14+complete、controldemo 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.811m、maxVy 4.30m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.30；赛事菜单检查含 PickElite）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_EliteLeague_V0730.md`。

## 2026-12-25 V0.7.31 阶段5 运行时演示：第五项原创单机赛事「精英联赛」完整 UI 流程（PickElite→Start→PlayNext→终场回写→Claim→Quests 11/11）
- 运行时演示扩展（`GGOAppChampionsDemo.cs`）：在 V0.7.30 的 47 步基础上扩展第 8b4 步（共 **55 步**）：`elite_league_unlocked_button`（open=True label=切换：精英联赛（8 队））；`elite_league_selected_via_ui`（selected=elite_league startVisible=True）；`start_elite_league_via_ui`（event=elite_league stage=QuarterFinal n=4）；`elite_league_play_next_real_match`（tango vs shura stage=Playing half=30）；`elite_league_match_fulltime_report`（stage=FullTime reportShown=True score=2:0）；`elite_league_result_recorded_on_fulltime`（stage=QuarterFinal f0=2:0 played=True n=4）；`elite_league_bracket_completed_core_api`（stage=Completed champion=tango fixtures=7；其余 6 场核心 API：恶魔之名 1:0 神盾、大黄蜂 2:0 飞轮、军狼 1:0 魔法幻影、探戈 2:0 恶魔之名、大黄蜂 2:0 军狼、探戈 2:0 大黄蜂）；`elite_league_claim_rewards_via_ui`（claimVisible=True coins=6850→9850 claimed=True completed=rookie_cup,challenge_cup,champions_cup,world_cup,elite_league；解锁 phantom/phantom_wushi/phantom_save）；`quest_elite_champion_via_ui`（open=True questUi=True coins=9850→10850 completedQuests=8/11 hasEliteQuest=True）；后续既有步骤继续通过：`story_champions_04_finale_rewards`（coins=12950→13750）、`quest_champions_road_done_via_ui`（completedQuests=10/11）、`story_world_04_finale_rewards`（coins=14450→15450）、`quest_world_road_done_via_ui`（completedQuests=11/11）、`user_slot1_untouched`（领队/matches=0/coins=100）、`champions_demo_complete`。实测 **55/55 ok**（`artifacts/unity-v0731-championsdemo.log`、`unity-player-championsdemo-v0731.log`；截图 24 张 `artifacts/unity-champions-shots/`；目视 `15g-quests-11.png`：已完成 8/11 · 金币 10850，11 项任务全部显示，精英联赛冠军 ✓ 已完成 · 奖励 1000 金币，返回按钮无遮挡；`19-quests-10.png`：已完成 11/11 · 金币 15450，11 项全部完成）。
- 说明：第一场精英联赛比分为 DebugSetScore(2,0) 演示设定（非 AI 实战结果）；真实流程覆盖 PickElite→Start→PlayNext 启动、半场/全场推进、终场报告、RecordActiveEventResult 回写、其余 6 场核心 API、Claim 奖励/解锁与 Quests 结算；`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0731-championsdemo.log`。
- 版本：bundleVersion **0.7.31**；Windows 构建 Succeeded 0 errors **71,221,660 bytes**（`artifacts/unity-buildwin-v0731.log`）。核心未改逻辑，沿用 V0.7.30 **424/424**（`artifacts/unity-tests-v0730.log`）。
- V0.7.31 构建全量运行时回归：championsdemo 55/55、autodemo 15/15（3:1；shots 20/3、passes 60/70、saves 0/7、skills 15/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4）、featuredemo 14/14+complete、controldemo 9/9（无 retry，15s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.811m、maxVy 4.30m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.31；赛事菜单检查含 PickElite）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_EliteLeague_V0731_Runtime.md`。

## 2026-12-25 V0.7.31 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0731.md`：V0.7.31 候选版交付物/版本信息（71,221,660 bytes，0 errors，bundleVersion 0.7.31；本地最新 2a8ed8d，代码/构建对应 7dcd8b9；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 424/424；V0.7.31 构建 13 项运行时演示/UI 流程结果；V0.7.29 性能复测与 V0.7.18/19/20/23/24/25/26/29 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（5 赛事/4 原创支线/11 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.31_Windows_x64_RC.zip`：**27,067,329 bytes**，SHA256 `A270C2160BB0CB56194DF7ADE0B79A489C5DAA8C2C4643DC102DA9042CC64E88`，146 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 18 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0731/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/WorldRoad V0727/WorldRoad V0728 Runtime/EliteLeague V0730/EliteLeague V0731 Runtime/Performance V0723/V0724/V0725/V0726/V0729）。来源 `UnityProject/Build/`（V0.7.31，71,221,660 bytes，0 errors）。
- 验证：ZipFile 读取条目 146、Docs 18 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0731` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2011 awakeEndRealtimeMs=2123 awakeDurationMs=112 firstUpdateRealtimeMs=2635 firstFrameDeltaMs=2628`（`artifacts/unity-player-rcverify-v0731.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **55/55 ok**（`artifacts/unity-v0731-rc-championsdemo.log`、`unity-player-rcverify-champions-v0731.log`；42s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + Quests 11/11 + 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0731_Package.md`。

## 2026-12-25 V0.7.31 RC 分发包扩展复验（解压后可执行文件的 UI 全流程与自动对局）
- 重新解压 `artifacts/GGOArena_V0.7.31_Windows_x64_RC.zip`（SHA256 复核一致 `A270C2160BB0CB56194DF7ADE0B79A489C5DAA8C2C4643DC102DA9042CC64E88`）到临时目录 `artifacts/_rc_verify_v0731b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0731-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0731.log`；副标题 `单机版 · 选择入口 · V0.7.31`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0731-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0731.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0731c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0731-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0731.log`；4:0；shots 15/2、passes 34/31、saves 0/7、skills 18/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0731_Package.md` 已追加该复验。

## 2026-12-25 V0.7.32 阶段5 内容扩展：完成全部四条原创支线的收官任务「传奇领队」（+1000 金币）+ 12 任务列表布局
- `GGOStorySystem`：新增任务 `legend_leader`“传奇领队”（description 完成全部四条原创支线；condition completedStoryNodeIds contains rookie_04, star_04, champions_04, world_04；rewardCoins 1000，游戏设计建议）；`RefreshQuests` 新增 case：四条支线完成标记全部存在才结算；任务总数 11→12。仅完成前三条支线时不结算；完成 world_04 后与 world_road_done 一并结算（world_04 节点 +600、world_road_done +400、legend_leader +1000，共 +2000 金币），只发一次。
- 任务列表 UI 适配 12 项：`ShowQuestMenu` 起始 y -104→-98、行距 62→56（面板保持 860）；第 12 项标题 -714、描述 -742（底部约 -766），返回按钮顶部约 -790，不再重叠。截图 `19-quests-10.png` 目视：已完成 12/12 · 金币 16450，12 项任务全部显示（含“传奇领队 ✓ 已完成 · 完成全部四条原创支线 · 奖励 1000 金币”），返回按钮无遮挡。
- 核心新增 `V094LegendLeaderTests` 6 项（任务配置/新存档不满足/仅完成前三条支线不结算/完成四条支线后结算 legend_leader +1000 同时 world_road_done +400 与 world_04 +600 共 +2000 只发一次/存档恢复/旧存档兼容）→ 核心 **430/430 PASS**（`artifacts/unity-tests-v0732.log`；V06ChallengeCupTests/V086ChampionsCupTests/V089ChampionsRoadTests/V090WorldCupTests/V091SkillListCacheTests/V092WorldRoadTests/V093EliteLeagueTests 任务总数断言 11→12；V092WorldRoadTests 世界之路任务断言更新为同时结算 legend_leader：newly 含 world_road_done 与 legend_leader、count=2、coins +2000）。
- 运行时演示扩展：`-championsdemo` 在 V0.7.31 的 55 步基础上新增 1 步（共 **56 步**）：`story_world_04_finale_rewards => ok :: coins=14450->16450 complete=True unlocked=True roadQuest=True`（+600 节点 +400 world_road_done +1000 legend_leader）；`quest_world_road_done_via_ui => ok :: open=True coins=16450->16450 hasWorldRoadQuest=True completedQuests=12/12`；新增 `quest_legend_leader_via_ui => ok :: questUi=True hasLegendQuest=True completedQuests=12/12`；`user_slot1_untouched`（领队/matches=0/coins=100）；`champions_demo_complete`。实测 **56/56 ok**（`artifacts/unity-v0732-championsdemo.log`、`unity-player-championsdemo-v0732.log`；截图 24 张 `artifacts/unity-champions-shots/`；目视 `19-quests-10.png` 12 项全部完成、无重叠）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/12；`quest_world_champion_via_ui` 7/12；`quest_elite_champion_via_ui` 8/12；`quest_champions_road_done_via_ui` 10/12；`quest_world_road_done_via_ui` 12/12。
- 版本：bundleVersion **0.7.32**；Windows 构建 Succeeded 0 errors **71,222,172 bytes**（`artifacts/unity-buildwin-v0732.log`）。
- V0.7.32 构建全量运行时回归：championsdemo 56/56、autodemo 15/15（6:0；shots 15/0、passes 94/101、saves 0/2、skills 12/6、combos 1/0、hm 1/0、arrayEvents 5、goalEvents 6）、featuredemo 14/14+complete、controldemo 首跑 8 ok + 1 retry:out_of_range（complete ok）复跑 9/9（无 retry，20s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.811m、maxVy 4.30m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.32；赛事菜单检查含 PickElite）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_LegendLeader_V0732.md`。

## 2026-12-25 V0.7.32 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0732.md`：V0.7.32 候选版交付物/版本信息（71,222,172 bytes，0 errors，bundleVersion 0.7.32；本地最新 74e8765，代码/构建对应 7854d48；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 430/430；V0.7.32 构建 13 项运行时演示/UI 流程结果；V0.7.29 性能复测与 V0.7.18/19/20/23/24/25/26/29 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（5 赛事/4 原创支线/12 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.32_Windows_x64_RC.zip`：**27,071,890 bytes**，SHA256 `0CACC988A8CB9505D5D94A1BE234B7FBBE9E9F1E9D55DEEEC5C32A0BC71B4E41`，147 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 19 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0732/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/WorldRoad V0727/WorldRoad V0728 Runtime/EliteLeague V0730/EliteLeague V0731 Runtime/LegendLeader V0732/Performance V0723/V0724/V0725/V0726/V0729）。来源 `UnityProject/Build/`（V0.7.32，71,222,172 bytes，0 errors）。
- 验证：ZipFile 读取条目 147、Docs 19 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0732` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2003 awakeEndRealtimeMs=2113 awakeDurationMs=111 firstUpdateRealtimeMs=2626 firstFrameDeltaMs=2619`（`artifacts/unity-player-rcverify-v0732.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **56/56 ok**（`artifacts/unity-v0732-rc-championsdemo.log`、`unity-player-rcverify-champions-v0732.log`；42s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + Quests 12/12（含传奇领队）+ 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0732_Package.md`。

## 2026-12-25 V0.7.32 RC 分发包扩展复验（解压后可执行文件的 UI 全流程与自动对局）
- 重新解压 `artifacts/GGOArena_V0.7.32_Windows_x64_RC.zip`（SHA256 复核一致 `0CACC988A8CB9505D5D94A1BE234B7FBBE9E9F1E9D55DEEEC5C32A0BC71B4E41`）到临时目录 `artifacts/_rc_verify_v0732b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0732-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0732.log`；副标题 `单机版 · 选择入口 · V0.7.32`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0732-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0732.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0732c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0732-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0732.log`；4:0；shots 13/1、passes 33/36、saves 0/3、skills 19/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0732_Package.md` 已追加该复验。

## 2026-12-25 V0.7.33 阶段5 内容扩展：完成全部五项原创单机赛事的收官任务「全赛事制霸」（+1500 金币）+ 13 任务列表布局
- `GGOStorySystem`：新增任务 `all_events_master`“全赛事制霸”（description 完成全部五项单机赛事；condition completedEventIds contains rookie_cup, challenge_cup, champions_cup, world_cup, elite_league；rewardCoins 1500，游戏设计建议）；`RefreshQuests` 新增 case：五项赛事完成标记全部存在才结算；任务总数 12→13。仅完成前四项赛事时不结算；完成精英联赛并领取奖励后与 elite_champion 一并结算（elite_champion +1000、all_events_master +1500，共 +2500 金币），只发一次。
- 任务列表 UI 适配 13 项：`ShowQuestMenu` 起始 y -98→-96、行距 56→52（面板保持 860）；第 13 项标题 -720、描述 -748（底部约 -772），返回按钮顶部约 -790，不再重叠。截图 `15g-quests-11.png` 目视：已完成 9/13 · 金币 12350，13 项任务全部显示（含“全赛事制霸 ✓ 已完成 · 完成全部五项单机赛事 · 奖励 1500 金币”），返回按钮无遮挡。
- 核心新增 `V095AllEventsMasterTests` 6 项（任务配置/新存档不满足/仅完成前四项赛事不结算/完成五项赛事后结算 all_events_master +1500 同时 elite_champion +1000 共 +2500 只发一次/存档恢复/旧存档兼容）→ 核心 **436/436 PASS**（`artifacts/unity-tests-v0733.log`；V06ChallengeCupTests/V086ChampionsCupTests/V089ChampionsRoadTests/V090WorldCupTests/V091SkillListCacheTests/V092WorldRoadTests/V093EliteLeagueTests/V094LegendLeaderTests 任务总数断言 12→13；V093EliteLeagueTests 精英联赛任务断言更新为同时结算 all_events_master：newly 含 elite_champion 与 all_events_master、count=2、coins +2500）。
- 运行时演示扩展：`-championsdemo` 在 V0.7.32 的 56 步基础上新增 1 步（共 **57 步**）：`quest_elite_champion_via_ui => ok :: open=True questUi=True coins=9850->12350 completedQuests=9/13 hasEliteQuest=True`（+1000 elite_champion +1500 all_events_master）；新增 `quest_all_events_master_via_ui => ok :: questUi=True hasAllEventsQuest=True completedQuests=9/13`；后续既有步骤继续通过：`story_champions_04_finale_rewards`（coins=14450→15250）、`quest_champions_road_done_via_ui`（completedQuests=11/13）、`story_world_04_finale_rewards`（coins=15950→17950）、`quest_world_road_done_via_ui`（completedQuests=13/13）、`quest_legend_leader_via_ui`（completedQuests=13/13）、`user_slot1_untouched`（领队/matches=0/coins=100）、`champions_demo_complete`。实测 **57/57 ok**（`artifacts/unity-v0733-championsdemo.log`、`unity-player-championsdemo-v0733.log`；截图 24 张 `artifacts/unity-champions-shots/`；目视 `15g-quests-11.png` 13 项全部显示、无重叠）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/13；`quest_world_champion_via_ui` 7/13；`quest_elite_champion_via_ui` 9/13；`quest_champions_road_done_via_ui` 11/13；`quest_world_road_done_via_ui` 13/13。
- 版本：bundleVersion **0.7.33**；Windows 构建 Succeeded 0 errors **71,223,196 bytes**（`artifacts/unity-buildwin-v0733.log`）。
- V0.7.33 构建全量运行时回归：championsdemo 57/57、autodemo 15/15（5:0；shots 23/0、passes 28/47、saves 0/9、skills 18/5、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5）、featuredemo 14/14+complete、controldemo 2 次运行均 8 ok + 1 retry:out_of_range（每次 complete ok；本构建未取得无 retry 的 9/9，属既有主动抢断时机抖动）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.811m、maxVy 4.30m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.33；赛事菜单检查含 PickElite）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_AllEventsMaster_V0733.md`。

## 2026-12-25 V0.7.33 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0733.md`：V0.7.33 候选版交付物/版本信息（71,223,196 bytes，0 errors，bundleVersion 0.7.33；本地最新 0ae47d9，代码/构建对应 7a3d975；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 436/436；V0.7.33 构建 13 项运行时演示/UI 流程结果；V0.7.29 性能复测与 V0.7.18/19/20/23/24/25/26/29 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（5 赛事/4 原创支线/13 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.33_Windows_x64_RC.zip`：**27,076,461 bytes**，SHA256 `E5F50DC8D7F1686A27343CE168A96A9844B23E9B29503BAC550439EEC10682AE`，148 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 20 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0733/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/WorldRoad V0727/WorldRoad V0728 Runtime/EliteLeague V0730/EliteLeague V0731 Runtime/LegendLeader V0732/AllEventsMaster V0733/Performance V0723/V0724/V0725/V0726/V0729）。来源 `UnityProject/Build/`（V0.7.33，71,223,196 bytes，0 errors）。
- 验证：ZipFile 读取条目 148、Docs 20 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0733` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2012 awakeEndRealtimeMs=2126 awakeDurationMs=114 firstUpdateRealtimeMs=2639 firstFrameDeltaMs=2631`（`artifacts/unity-player-rcverify-v0733.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **57/57 ok**（`artifacts/unity-v0733-rc-championsdemo.log`、`unity-player-rcverify-champions-v0733.log`；42s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + Quests 13/13（含传奇领队、全赛事制霸）+ 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0733_Package.md`。

## 2026-12-25 V0.7.33 RC 分发包扩展复验（解压后可执行文件的 UI 全流程与自动对局）
- 重新解压 `artifacts/GGOArena_V0.7.33_Windows_x64_RC.zip`（SHA256 复核一致 `E5F50DC8D7F1686A27343CE168A96A9844B23E9B29503BAC550439EEC10682AE`）到临时目录 `artifacts/_rc_verify_v0733b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0733-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0733.log`；副标题 `单机版 · 选择入口 · V0.7.33`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0733-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0733.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0733c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0733-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0733.log`；5:0；shots 11/0、passes 52/29、saves 0/3、skills 17/5、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0733_Package.md` 已追加该复验。

## 2026-12-25 V0.7.34 阶段5 内容扩展：第五条原创支线「传奇之路」（4 节点）+ 任务“传奇之路”（+500 金币）+ 14 任务列表布局
- `GGOStorySystem`：新增 `LegendRoadChapterId="legend_road"`、`LegendRoadNodes=BuildLegendRoadNodes()`（4 节点，全部 isOriginalSideStory=true）：legend_01 启程·传奇之路（对话，高迅）；legend_02 王者考验·探戈（对手 tango，奖励 400 金币）；legend_03 铁壁考验·神盾（对手 shen_dun，奖励 500 金币）；legend_04 传奇之路·收官（对话，奖励 800 金币 + 解锁 phantom/phantom_wushi/phantom_save）。`NodesFor` 支持 legend_road；`FindNode` 搜索五条支线全部节点；`StartStory` 门控：legend_road 需 `IsStoryComplete(data, WorldRoadChapterId)`（仅完成新星杯之路/挑战之路/冠军之路不够）；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 经 NodesFor 自动支持；storyChapters 五章节并存。新增任务 `legend_road_done`“传奇之路”（完成 legend_04，奖励 500 金币，游戏设计建议）；`RefreshQuests` 新增 case；任务总数 13→14；既有 `legend_leader`“传奇领队”描述更新为“完成前四条原创支线（新星杯之路/挑战之路/冠军之路/世界之路）”（条件/奖励不变）。
- 剧情菜单 UI（`GGOApp.ShowStoryMenu`）：新增按钮 `PickLegendRoad`（y=-238；未解锁灰显“传奇之路：完成世界之路后开放”并提示“需先完成原创支线「世界之路」”；已解锁高亮“传奇之路（4 节点）”，点击 StartStory(legend_road) 并保存/重建菜单）；面板高度 660→740；ChapterNow y -238→-280 支持五章节名称；完成态 Text -282→-324、GoStar -372→-414、GoChampions -432→-474、GoWorld -492→-534、新增 GoLegend（y=-594，“体验第五条原创支线：传奇之路”，当已解锁且当前不在传奇之路时显示）；进行态 NodeTitle -278→-320、Speaker -320→-362、Text -364→-406、Reward -468→-510、Next/Play -510→-552；Back 不变。`GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickLegendRoad")`。
- 任务列表 UI 适配 14 项：`ShowQuestMenu` V0.7.34 初版沿用 13 项布局（起始 -96、行距 52），第 14 项与返回按钮重叠；V0.7.35 修正为起始 -84、行距 48（面板保持 860），第 14 项标题 -708、描述 -736（底部约 -760），返回按钮顶部约 -790，留约 30px 间距。截图 `15g-quests-11.png` 目视：已完成 9/14 · 金币 12350，14 项任务全部显示（含“传奇之路 ○ 未完成 · 完成原创支线「传奇之路」· 奖励 500 金币”），返回按钮无遮挡。
- 核心新增 `V096LegendRoadTests` 14 项（配置/节点奖励/任务配置/新存档与仅完成前三条支线均不能开始/完成世界之路后开始 legend_01 五章节并存/对话推进 legend_02/失败不推进可重试/胜探戈→legend_03 +400/胜神盾→legend_04 +500/收官 +800 金币+解锁 phantom·phantom_wushi·phantom_save/新任务 legend_road_done +500 只发一次/存档恢复五章节与节点 4/旧存档兼容）→ 核心 **450/450 PASS**（`artifacts/unity-tests-v0734.log`；V06ChallengeCupTests/V086ChampionsCupTests/V089ChampionsRoadTests/V090WorldCupTests/V091SkillListCacheTests/V092WorldRoadTests/V093EliteLeagueTests/V094LegendLeaderTests/V095AllEventsMasterTests 任务总数断言 13→14）。
- 运行时演示扩展：`-championsdemo` 新增第 8g 步（完成世界之路后真实点击 Story → PickLegendRoad → Next）：`story_legend_unlocked_button => ok :: open=True label=传奇之路（4 节点）`；`story_pick_legend_road => ok :: chapter=legend_road node=legend_01`；`story_next_to_legend_tango_node => ok :: node=legend_02 opp=tango playLabel=进行剧情比赛：赤足 vs 探戈`；总 **60/60 ok**（`artifacts/unity-v0734-championsdemo.log`、`unity-player-championsdemo-v0734.log`；截图 26 张 `artifacts/unity-champions-shots/`；目视 `21-story-tango-node.png` 五章节按钮纵向排列无重叠、当前章节传奇之路、节点标题/讲述/奖励 400 金币/Play 按钮/返回按钮正常）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/14；`quest_world_champion_via_ui` 7/14；`quest_elite_champion_via_ui` 9/14；`quest_champions_road_done_via_ui` 11/14；`quest_world_road_done_via_ui` 13/14；`quest_legend_leader_via_ui` 13/14。
- 版本：bundleVersion **0.7.34**；Windows 构建 Succeeded 0 errors **71,226,780 bytes**（`artifacts/unity-buildwin-v0734.log`）。
- V0.7.34 构建全量运行时回归：championsdemo 60/60、autodemo 15/15（2:2；shots 10/9、passes 29/29、saves 2/3、skills 20/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4）、featuredemo 14/14+complete、controldemo 首跑 8 ok + 1 retry:主动抢断未成功，短暂动作僵直（complete ok）复跑 9/9（无 retry，29s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.812m、maxVy 4.19m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.34；剧情菜单检查含 PickLegendRoad）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_LegendRoad_V0734.md`。

## 2026-12-25 V0.7.35 阶段5 运行时演示：第五条原创支线「传奇之路」完整 UI 流程（两场剧情比赛→收官→任务结算）+ 14 任务列表布局修正
- 运行时演示扩展（`GGOAppChampionsDemo.cs`）：在 V0.7.34 的 60 步基础上新增第 8h 步（共 **68 步**），复用 `PlayDeterministicStoryMatch(oppId, tag)`：`story_legend_02_play_real_match`（clicked=True chizu vs tango stage=Playing half=30）；`story_legend_02_fulltime_report`（FullTime reportShown=True 2:0）；`story_legend_02_won_to_shen_dun`（node=legend_03 opp=shen_dun coins=18350，真实终场回写 RecordActiveStoryResult 推进节点并发放 400 金币）；`story_legend_03_play_real_match`（chizu vs shen_dun）；`story_legend_03_fulltime_report`（2:0）；`story_legend_03_won_to_finale`（node=legend_04 coins=18850，+500 金币）；`story_legend_04_finale_rewards`（点击 Next 完成收官：coins 18850→20150，+800 节点奖励 + 解锁 phantom/phantom_wushi/phantom_save；RefreshQuests 同时结算 legend_road_done +500）；`quest_legend_road_done_via_ui`（回主菜单→真实点击 Quests→14 项任务显示、Q_legend_road_done 存在、coins 20150→20150 不二次增加、completedQuests=14/14）；`user_slot1_untouched`（领队/matches=0/coins=100）；`champions_demo_complete`。实测 **68/68 ok**（`artifacts/unity-v0735-championsdemo.log`、`unity-player-championsdemo-v0735.log`；截图 29 张 `artifacts/unity-champions-shots/`；目视 `23-quests-14.png`：已完成 14/14 · 金币 20150，14 项任务全部显示，传奇之路 ✓ 已完成 · 奖励 500 金币，返回按钮无遮挡）。
- 14 任务列表布局修正：V0.7.34 初版沿用 13 项布局（起始 -96、行距 52），第 14 项与返回按钮重叠；V0.7.35 修正为起始 y=-84、行距 48（面板保持 860）：第 14 项标题 -708、描述 -736（底部约 -760），返回按钮顶部约 -790，留约 30px 间距。截图 `23-quests-14.png`、`15g-quests-11.png` 目视无重叠。已同步更正 V0.7.34 报告/验收/发布说明中的布局描述。
- 说明：两场剧情比赛比分为 DebugSetScore(2,0) 演示设定（非 AI 实战结果）；真实流程覆盖 Play 启动、半场/全场推进、终场报告、节点推进/奖励/解锁与任务结算；`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0735-championsdemo.log`。
- 版本：bundleVersion **0.7.35**；Windows 构建 Succeeded 0 errors **71,229,340 bytes**（`artifacts/unity-buildwin-v0735.log`）。核心未改逻辑，沿用 V0.7.34 **450/450**（`artifacts/unity-tests-v0734.log`）。
- V0.7.35 构建全量运行时回归：championsdemo 68/68、autodemo 15/15（3:0；shots 10/0、passes 75/67、saves 0/2、skills 17/5、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 3）、featuredemo 14/14+complete、controldemo 9/9（无 retry，20s）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.812m、maxVy 4.19m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.35；剧情菜单检查含 PickLegendRoad）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_LegendRoad_V0735_Runtime.md`。

## 2026-12-25 V0.7.35 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0735.md`：V0.7.35 候选版交付物/版本信息（71,229,340 bytes，0 errors，bundleVersion 0.7.35；本地最新 15cb885，代码/构建对应 d3afd6e；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 450/450；V0.7.35 构建 13 项运行时演示/UI 流程结果；V0.7.29 性能复测与 V0.7.18/19/20/23/24/25/26/29 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（5 赛事/5 原创支线/14 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.35_Windows_x64_RC.zip`：**27,087,687 bytes**，SHA256 `3CA5213092BDE6292648AD01FDB65B0C1A3EC9BCEEE961FE55945914699D1227`，150 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 22 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0735/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/WorldRoad V0727/WorldRoad V0728 Runtime/EliteLeague V0730/EliteLeague V0731 Runtime/LegendLeader V0732/AllEventsMaster V0733/LegendRoad V0734/LegendRoad V0735 Runtime/Performance V0723/V0724/V0725/V0726/V0729）。来源 `UnityProject/Build/`（V0.7.35，71,229,340 bytes，0 errors）。
- 验证：ZipFile 读取条目 150、Docs 22 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0735` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2013 awakeEndRealtimeMs=2122 awakeDurationMs=109 firstUpdateRealtimeMs=2635 firstFrameDeltaMs=2627`（`artifacts/unity-player-rcverify-v0735.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **68/68 ok**（`artifacts/unity-v0735-rc-championsdemo.log`、`unity-player-rcverify-champions-v0735.log`；50s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + 传奇之路完整 UI 流程 + Quests 14/14 + 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0735_Package.md`。

## 2026-12-25 V0.7.35 RC 分发包扩展复验（解压后可执行文件的 UI 全流程与自动对局）
- 重新解压 `artifacts/GGOArena_V0.7.35_Windows_x64_RC.zip`（SHA256 复核一致 `3CA5213092BDE6292648AD01FDB65B0C1A3EC9BCEEE961FE55945914699D1227`）到临时目录 `artifacts/_rc_verify_v0735b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0735-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0735.log`；副标题 `单机版 · 选择入口 · V0.7.35`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0735-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0735.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0735c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0735-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0735.log`；2:0；shots 17/4、passes 37/27、saves 2/9、skills 16/4、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 2；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0735_Package.md` 已追加该复验。

## 2026-12-25 V0.7.36 阶段5 内容扩展：完成全部 14 项前置任务的终极收官任务「全任务达成」（+2000 金币）+ 15 任务列表布局
- `GGOStorySystem`：新增任务 `all_quests_master`“全任务达成”（description 完成全部 14 项前置任务；condition completedQuestIds contains first_win, score_three, rookie_champion, unlock_tango, challenge_champion, star_road_done, champions_champion, champions_road_done, world_champion, world_road_done, elite_champion, legend_leader, all_events_master, legend_road_done；rewardCoins 2000，游戏设计建议）；`RefreshQuests` 新增 case：仅当 completedQuestIds 同时包含全部 14 项前置任务时结算；任务总数 14→15。仅完成 13 项前置任务（缺传奇之路）时不结算；完成全部 14 项后与最后一项任务同次结算（legend_road_done +500、all_quests_master +2000），只发一次。
- 任务列表 UI 适配 15 项：`ShowQuestMenu` 面板高度 860→900；15 项任务按起始 y=-84、行距 48 排列：第 15 项标题 -756、描述 -784（底部约 -808）；返回按钮顶部约 -830，留约 22px 间距。截图 `23-quests-14.png` 目视：已完成 15/15 · 金币 22150，15 项任务全部显示（含“全任务达成 ✓ 已完成 · 完成全部 14 项前置任务 · 奖励 2000 金币”），返回按钮无遮挡。
- 核心新增 `V097AllQuestsMasterTests` 6 项（任务配置/新存档不满足/仅完成 13 项前置任务不结算/完成全部 14 项后结算 all_quests_master +2000 只发一次/存档恢复/旧存档兼容）→ 核心 **456/456 PASS**（`artifacts/unity-tests-v0736.log`；V06ChallengeCupTests/V086ChampionsCupTests/V089ChampionsRoadTests/V090WorldCupTests/V091SkillListCacheTests/V092WorldRoadTests/V093EliteLeagueTests/V094LegendLeaderTests/V095AllEventsMasterTests/V096LegendRoadTests 任务总数断言 14→15）。
- 运行时演示扩展：`-championsdemo` 在 V0.7.35 的 68 步基础上新增 1 步（共 **69 步**）：`story_legend_04_finale_rewards => ok :: coins=18850->22150 complete=True unlocked=True roadQuest=True`（+800 节点 +500 legend_road_done +2000 all_quests_master）；`quest_legend_road_done_via_ui => ok :: open=True coins=22150->22150 hasLegendRoadQuest=True completedQuests=15/15`；新增 `quest_all_quests_master_via_ui => ok :: questUi=True hasAllQuestsMaster=True completedQuests=15/15`；`user_slot1_untouched`（领队/matches=0/coins=100）；`champions_demo_complete`。实测 **69/69 ok**（`artifacts/unity-v0736-championsdemo.log`、`unity-player-championsdemo-v0736.log`；截图 29 张 `artifacts/unity-champions-shots/`；目视 `23-quests-14.png` 15 项全部显示、无重叠）。`quest_champions_champion_via_ui` 现显示 completedQuests=5/15；`quest_world_champion_via_ui` 7/15；`quest_elite_champion_via_ui` 9/15；`quest_champions_road_done_via_ui` 11/15；`quest_world_road_done_via_ui` 13/15；`quest_legend_leader_via_ui` 13/15；`quest_legend_road_done_via_ui` 15/15。
- 版本：bundleVersion **0.7.36**；Windows 构建 Succeeded 0 errors **71,230,876 bytes**（`artifacts/unity-buildwin-v0736.log`）。
- V0.7.36 构建全量运行时回归：championsdemo 69/69、autodemo 15/15（6:1；shots 14/2、passes 41/35、saves 1/5、skills 17/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7）、featuredemo 14/14+complete、controldemo 2 次运行均 8 ok + 1 retry:out_of_range（每次 complete ok；本构建未取得无 retry 的 9/9，属既有主动抢断时机抖动）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9、combodropdemo 9/9（seed 20260866 脱手→第二波 gapTicks=22）、combodemo 8/8（高弧线 0.811m、maxVy 4.30m/s）、learnedsdemo 10/10、uiflowdemo 写 35/35 读 13/13（副标题 V0.7.36；剧情菜单检查含 PickLegendRoad）。全部演示后 slot1 保持 player=领队/matches=0/coins=100/仅 unlock_tango/archives=2；无 champions_demo_* 残留目录。报告 `docs/GGO_AllQuestsMaster_V0736.md`。

## 2026-12-25 V0.7.36 最终验收汇总报告 + 发布候选（RC）Windows x64 分发包
- 新增 `docs/GGO_Final_Acceptance_Report_V0736.md`：V0.7.36 候选版交付物/版本信息（71,230,876 bytes，0 errors，bundleVersion 0.7.36；本地最新 3fdc300，代码/构建对应 c4ef964；远端仍 b6d0626，push 待重试）、阶段0–7 状态总表、自动化验证汇总（核心 456/456；V0.7.36 构建 13 项运行时演示/UI 流程结果；V0.7.29 性能复测与 V0.7.18/19/20/23/24/25/26/29 优化/归因历程；15s/30s 平衡与三臂 A/B、V0.7.9 阴性结果）、内容规模（5 赛事/5 原创支线/15 任务/25 战阵/96 技能全部 Implemented）、已知残余项与阻塞、人工验收清单、证据索引、最终结论（候选版可独立游玩；最终正式发布未完成，目标保持 active）。
- 生成 `artifacts/GGOArena_V0.7.36_Windows_x64_RC.zip`：**27,092,338 bytes**，SHA256 `A02FBAAD335B72CF3453ABA8A247CA0F820F0D14905D0842CEB48F95DB6958FC`，151 条目（126 个构建文件 + `README_RC.txt` + `Docs/` 23 份文档：Player Manual/Configuration Guide/Save Location/Release Notes/Known Issues/Final Acceptance Report V0736/Release Checklist/WorldCup V0721/WorldCup V0722 Runtime/WorldRoad V0727/WorldRoad V0728 Runtime/EliteLeague V0730/EliteLeague V0731 Runtime/LegendLeader V0732/AllEventsMaster V0733/LegendRoad V0734/LegendRoad V0735 Runtime/AllQuestsMaster V0736/Performance V0723/V0724/V0725/V0726/V0729）。来源 `UnityProject/Build/`（V0.7.36，71,230,876 bytes，0 errors）。
- 验证：ZipFile 读取条目 151、Docs 23 份均在包内；解压到临时目录 `artifacts/_rc_verify_v0736` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常；`GGO_STARTUP awakeStartRealtimeMs=2009 awakeEndRealtimeMs=2119 awakeDurationMs=110 firstUpdateRealtimeMs=2631 firstFrameDeltaMs=2624`（`artifacts/unity-player-rcverify-v0736.log`）；同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **69/69 ok**（`artifacts/unity-v0736-rc-championsdemo.log`、`unity-player-rcverify-champions-v0736.log`；50s 正常退出；无异常日志；冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + 传奇之路完整 UI 流程 + Quests 15/15（含全任务达成）+ 用户真实 slot1 未被写入）；验证后临时目录已删除（无 `_rc_*` 残留）。分发包为候选版（非最终正式发布），未签名/未做安装器/未做多硬件兼容性测试。报告 `docs/GGO_ReleaseCandidate_V0736_Package.md`。

## 2026-12-25 V0.7.36 RC 分发包扩展复验（解压后可执行文件的 UI 全流程与自动对局）
- 重新解压 `artifacts/GGOArena_V0.7.36_Windows_x64_RC.zip`（SHA256 复核一致 `A02FBAAD335B72CF3453ABA8A247CA0F820F0D14905D0842CEB48F95DB6958FC`）到临时目录 `artifacts/_rc_verify_v0736b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0736-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0736.log`；副标题 `单机版 · 选择入口 · V0.7.36`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0736-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0736.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0736c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0736-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0736.log`；3:1；shots 13/7、passes 21/26、saves 3/5、skills 16/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。报告 `docs/GGO_ReleaseCandidate_V0736_Package.md` 已追加该复验。
