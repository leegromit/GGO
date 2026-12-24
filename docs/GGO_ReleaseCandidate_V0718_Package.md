# V0.7.18 发布候选（RC）Windows x64 分发包说明

> 状态：**候选版分发包（Release Candidate），非最终正式发布版**。最终人工桌面点击验收与正式发布签字未完成；阶段3 资料 BLOCKERS 未解除；本地提交领先 origin（代理不可达，push 待重试）。

## 1. 分发包
| 项 | 值 |
|---|---|
| 文件 | `artifacts/GGOArena_V0.7.18_Windows_x64_RC.zip` |
| 大小 | **27,003,852 bytes**（约 25.8 MB） |
| SHA256 | `9DDA2D6B80452E457A37CE058DDD0488F80D9B2F63FCAC94AE09A8B0CA1B6296` |
| 条目数 | 135（126 个构建文件 + `README_RC.txt` + `Docs/` 7 份文档） |
| 构建来源 | `UnityProject/Build/`（V0.7.18，bundleVersion 0.7.18，71,197,596 bytes，0 errors，`artifacts/unity-buildwin-v0718b.log`） |
| 压缩方式 | `Compress-Archive -CompressionLevel Optimal`（PowerShell） |

## 2. 包内内容
- **可执行文件与运行库**（来自 `UnityProject/Build/`）：`GGOArena.exe`、`UnityPlayer.dll`、`UnityCrashHandler64.exe`、`GGOArena_Data/`、`MonoBleedingEdge/`（共 126 个文件，解压后 71,197,596 bytes）。
- **`README_RC.txt`**：候选版说明（运行方式、bundleVersion、构建大小、存档位置、内容规模、验证摘要、已知局限、文档索引）。
- **`Docs/`**（7 份）：`GGO_Player_Manual.md`、`GGO_Configuration_Guide.md`、`GGO_Save_Location.md`、`GGO_Release_Notes.md`、`GGO_Final_KnownIssues.md`、`GGO_Final_Acceptance_Report_V0718.md`、`GGO_Final_Release_Checklist.md`。

## 3. 分发包验证（2026-12-25）
- 用 `System.IO.Compression.ZipFile` 读取：条目 135，`Docs/` 7 份文档均在包内（`Docs\GGO_Configuration_Guide.md` 3231、`Docs\GGO_Final_Acceptance_Report_V0718.md` 18822、`Docs\GGO_Final_KnownIssues.md` 17213、`Docs\GGO_Final_Release_Checklist.md` 15548、`Docs\GGO_Player_Manual.md` 5556、`Docs\GGO_Release_Notes.md` 35249、`Docs\GGO_Save_Location.md` 1446）。
- 解压到临时目录 `artifacts/_rc_verify_v0718` → `GGOArena.exe` 存在 → 正常启动（无演示参数，1600×900）9 秒后进程存活、主菜单正常、无异常日志；`GGO_STARTUP awakeStartRealtimeMs=2017 awakeEndRealtimeMs=2127 awakeDurationMs=110 firstUpdateRealtimeMs=2639 firstFrameDeltaMs=2631`（`artifacts/unity-player-rcverify-v0718.log`）。验证后临时目录已删除。
- 说明：分发包内为 V0.7.18 构建的完整拷贝；未重新签名/未做安装器；解压即可运行（Windows x64）。
- **分发包内可执行文件端到端复验（2026-12-25）**：重新解压 RC zip（SHA256 复核一致 `9DDA2D6B…6296`）到临时目录 `artifacts/_rc_verify_v0718b`，直接运行解压出的 `GGOArena.exe -championsdemo -capture` → **26/26 ok**（`artifacts/unity-v0718-rc-championsdemo.log`、`artifacts/unity-player-rcverify-champions-v0718.log`；24s 正常退出；无异常日志）：冠军联赛杯 UI 全流程（锁定→解锁→Start→PlayNext 真实比赛→终场回写→Claim→Quests 5/8）+ 冠军之路完整 UI 流程（真实点击 Play 完成 champions_02 chizu vs tango 2:0、champions_03 chizu vs shen_dun 2:0 → 终场回写节点推进/奖励 → champions_04 收官 +500 金币 + 解锁 demon/demon_heidi/demon_dragon_shot → Quests 8/8）+ 用户真实 slot1 未被写入（领队/matches=0/coins=100）。验证后临时目录已删除。

## 4. 局限与声明
- **候选版分发包，不是最终正式发布版**：最终人工桌面点击全流程验收与正式发布签字未完成；阶段3 资料 BLOCKERS（6 队无独立战阵、领队/控制者/替补待核实）未解除；技能参数为游戏设计建议非官方；无专属动画/配音/解说；平衡/性能观察项未调优；push 待重试。
- 分发包未包含源码/Unity 工程（源码在仓库 `UnityProject/`）；未做数字签名/杀毒扫描/多硬件兼容性测试。
- 包内文档为 2026-12-25 快照；后续文档更新以仓库 `docs/` 为准。
