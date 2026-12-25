# V0.7.39 发布候选（RC）Windows x64 分发包说明

> 状态：**候选版分发包（Release Candidate），非最终正式发布版**。最终人工桌面点击验收与正式发布签字未完成；阶段3 资料 BLOCKERS 未解除；本地提交领先 origin（代理不可达，push 待重试）。

## 1. 分发包
| 项 | 值 |
|---|---|
| 文件 | `artifacts/GGOArena_V0.7.39_Windows_x64_RC.zip` |
| 大小 | **27,111,924 bytes**（约 25.9 MB） |
| SHA256 | `7B9A35018693A1E2AC8F5C80A644E5B35A73C1A9626CF8E9DA54FFE6343F9AF4` |
| 条目数 | 154（126 个构建文件 + `README_RC.txt` + `Docs/` 26 份文档） |
| 构建来源 | `UnityProject/Build/`（V0.7.39，bundleVersion 0.7.39，71,243,164 bytes，0 errors，`artifacts/unity-buildwin-v0739.log`） |
| 压缩方式 | `Compress-Archive -CompressionLevel Optimal`（PowerShell） |

## 2. 包内内容
- **可执行文件与运行库**（来自 `UnityProject/Build/`）：`GGOArena.exe`、`UnityPlayer.dll`、`UnityCrashHandler64.exe`、`GGOArena_Data/`、`MonoBleedingEdge/`（共 126 个文件，解压后 71,243,164 bytes）。
- **`README_RC.txt`**：候选版说明（运行方式、bundleVersion、构建大小、存档位置、内容规模：15 队/79 卡/96 技能/6 领队/30 阵型/25 战阵/5 赛事/7 原创支线/17 任务、验证摘要、已知局限、文档索引；含 V0.7.39 性能实验阴性/中性结果说明）。
- **`Docs/`**（26 份）：`GGO_Player_Manual.md`、`GGO_Configuration_Guide.md`、`GGO_Save_Location.md`、`GGO_Release_Notes.md`、`GGO_Final_KnownIssues.md`、`GGO_Final_Acceptance_Report_V0739.md`、`GGO_Final_Release_Checklist.md`、`GGO_WorldCup_V0721.md`、`GGO_WorldCup_V0722_Runtime.md`、`GGO_WorldRoad_V0727.md`、`GGO_WorldRoad_V0728_Runtime.md`、`GGO_EliteLeague_V0730.md`、`GGO_EliteLeague_V0731_Runtime.md`、`GGO_LegendLeader_V0732.md`、`GGO_AllEventsMaster_V0733.md`、`GGO_LegendRoad_V0734.md`、`GGO_LegendRoad_V0735_Runtime.md`、`GGO_AllQuestsMaster_V0736.md`、`GGO_PeakRoad_V0737.md`、`GGO_GloryRoad_V0738.md`、`GGO_Performance_V0723_UiDirtyChecks.md`、`GGO_Performance_V0724_UiDirtyChecks2.md`、`GGO_Performance_V0725_UiRowReuseCache.md`、`GGO_Performance_V0726_SkillListCache.md`、`GGO_Performance_V0729_UiBgCache.md`、`GGO_Performance_V0739_RosterDirtyChecks.md`。

## 3. 分发包验证（2026-12-25）
- 用 `System.IO.Compression.ZipFile` 读取：条目 154，`Docs/` 26 份文档均在包内（`Docs\GGO_AllEventsMaster_V0733.md` 8304、`Docs\GGO_AllQuestsMaster_V0736.md` 7629、`Docs\GGO_Configuration_Guide.md` 3231、`Docs\GGO_EliteLeague_V0730.md` 10492、`Docs\GGO_EliteLeague_V0731_Runtime.md` 8103、`Docs\GGO_Final_Acceptance_Report_V0739.md` 27231、`Docs\GGO_Final_KnownIssues.md` 17213、`Docs\GGO_Final_Release_Checklist.md` 21847、`Docs\GGO_GloryRoad_V0738.md` 12614、`Docs\GGO_LegendLeader_V0732.md` 7522、`Docs\GGO_LegendRoad_V0734.md` 11456、`Docs\GGO_LegendRoad_V0735_Runtime.md` 7046、`Docs\GGO_PeakRoad_V0737.md` 12178、`Docs\GGO_Performance_V0723_UiDirtyChecks.md` 8709、`Docs\GGO_Performance_V0724_UiDirtyChecks2.md` 8794、`Docs\GGO_Performance_V0725_UiRowReuseCache.md` 8069、`Docs\GGO_Performance_V0726_SkillListCache.md` 8154、`Docs\GGO_Performance_V0729_UiBgCache.md` 8292、`Docs\GGO_Performance_V0739_RosterDirtyChecks.md` 7416、`Docs\GGO_Player_Manual.md` 5556、`Docs\GGO_Release_Notes.md` 138408、`Docs\GGO_Save_Location.md` 1446、`Docs\GGO_WorldCup_V0721.md` 11078、`Docs\GGO_WorldCup_V0722_Runtime.md` 7472、`Docs\GGO_WorldRoad_V0727.md` 10899、`Docs\GGO_WorldRoad_V0728_Runtime.md` 6642）。
- 解压到临时目录 `artifacts/_rc_verify_v0739` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常日志；`GGO_STARTUP awakeStartRealtimeMs=2011 awakeEndRealtimeMs=2128 awakeDurationMs=117 firstUpdateRealtimeMs=2640 firstFrameDeltaMs=2632`（`artifacts/unity-player-rcverify-v0739.log`）。
- **端到端复验**：同一解压目录直接运行 `GGOArena.exe -championsdemo -capture` → **91/91 ok**（`artifacts/unity-v0739-rc-championsdemo.log`、`artifacts/unity-player-rcverify-champions-v0739.log`；68s 正常退出；无异常日志）：冠军联赛杯 UI 全流程（锁定→解锁→Start→PlayNext 真实比赛→终场回写→Claim→Quests 5/17）+ 世界冠军杯完整 UI 流程（真实 PlayNext 第一场 tango vs shura→终场回写→其余 6 场核心 API→真实 Events→Claim +2000 金币/解锁→Quests 9 项并结算 world_champion +800→completedQuests=7/17）+ 精英联赛完整 UI 流程（真实 PickElite→Start→PlayNext 第一场探戈 vs 修罗门 2:0→终场回写→其余 6 场核心 API→真实 Events→Claim +3000 金币/解锁 phantom·phantom_wushi·phantom_save→Quests 结算 elite_champion +1000 与 all_events_master +1500→completedQuests=9/17）+ 冠军之路完整 UI 流程（两场剧情比赛→收官→Quests 11/17）+ 世界之路完整 UI 流程（真实 Play world_02 chizu vs phantom 2:0、world_03 chizu vs shura 2:0→终场回写→world_04 收官 +600 金币/解锁→Quests 13/17，含传奇领队 +1000）+ 传奇之路完整 UI 流程（真实 Play legend_02 chizu vs tango 2:0、legend_03 chizu vs shen_dun 2:0→终场回写→legend_04 收官 +800 金币/解锁→Quests 15/17，含传奇之路 +500 与全任务达成 +2000）+ 巅峰之路完整 UI 流程（真实 Play peak_02 chizu vs tango 2:0、peak_03 chizu vs shen_dun 2:0→终场回写→peak_04 收官 +1000 金币/解锁→Quests 16/17，含巅峰之路 +600）+ 荣耀之路完整 UI 流程（真实 Play glory_02 chizu vs tango 2:0、glory_03 chizu vs shen_dun 2:0→终场回写→glory_04 收官 +1200 金币/解锁→Quests 17/17，含荣耀之路 +700）+ 用户真实 slot1 未被写入（领队/matches=0/coins=100）。验证后临时目录已删除（无 `_rc_*` 残留）。
- 说明：分发包内为 V0.7.39 构建的完整拷贝；未重新签名/未做安装器；解压即可运行（Windows x64）。
- **分发包内可执行文件扩展复验（2026-12-25）**：重新解压 RC zip（SHA256 复核一致 `7B9A3501…9AF4`）到临时目录 `artifacts/_rc_verify_v0739b`，直接运行解压出的 `GGOArena.exe -uiflowdemo` → **35/35 ok**（`artifacts/unity-v0739-rc-uiflow-write.log`、`unity-player-rcverify-uiflow-write-v0739.log`；副标题 `单机版 · 选择入口 · V0.7.39`）；随后 `-uiflowdemo=read` → **13/13 ok**（`artifacts/unity-v0739-rc-uiflow-read.log`、`unity-player-rcverify-uiflow-read-v0739.log`；重启恢复验证通过）。再次解压到 `artifacts/_rc_verify_v0739c`，直接运行 `GGOArena.exe -autodemo -half=30` → **15/15 ok**（`artifacts/unity-v0739-rc-autodemo.log`、`unity-player-rcverify-autodemo-v0739.log`；2:2；shots 19/5、passes 19/23、saves 0/8、skills 20/6、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4；`manual_fire_shot_cast => ok`、`combo_twin_star_shot => ok`）。验证后临时目录均已删除（无 `_rc_*` 残留）。

## 4. 局限与声明
- **候选版分发包，不是最终正式发布版**：最终人工桌面点击全流程验收与正式发布签字未完成；阶段3 资料 BLOCKERS（6 队无独立战阵、领队/控制者/替补待核实）未解除；技能参数为游戏设计建议非官方；无专属动画/配音/解说；平衡/性能观察项未调优；push 待重试。
- V0.7.39 为阶段6 微优化（名单号码/状态原因脏检查），性能复测**无显著 GC 收益**（perfdemo 182 对照 174、camerademo 17 对照 16、longperfdemo 167 对照 167、longperfdemo90 315 对照 318，均噪声范围），如实记录，不宣称性能提升。
- 分发包未包含源码/Unity 工程（源码在仓库 `UnityProject/`）；未做数字签名/杀毒扫描/多硬件兼容性测试。
- 包内文档为 2026-12-25 快照；后续文档更新以仓库 `docs/` 为准。
