# V0.7.17 阶段5 运行时演示：第三条原创支线「冠军之路」完整 UI 流程（两场剧情比赛→收官→任务结算）+ 8 任务列表布局修复

> 背景：V0.7.16 新增第三条原创支线「冠军之路」并通过核心 14 项测试 + `-championsdemo` 验证到 champions_02 节点（未点击 Play 完成两场剧情比赛）。本轮扩展 `-championsdemo`，在真实 Windows 构建中真实点击 Play 完成 champions_02（vs 探戈）与 champions_03（vs 神盾）两场剧情比赛，走到 champions_04 收官并验证奖励/解锁/任务结算；同时修复 8 个任务时任务列表第 8 项与返回按钮重叠的 UI 缺陷。**未改玩法/数值/核心规则。**

## 1. 运行时演示扩展（`GGOAppChampionsDemo.cs`，`-championsdemo`）
- 新增辅助协程 `PlayDeterministicStoryMatch(oppId, tag)`：真实点击 `Play` → 等待 1.4s → 检查 `engine.Stage=Playing`、`chizu vs oppId`、`half=30` → 为演示确定性 `DebugSetScore(2,0)` + `DebugHoldAll(true)` + `Time.timeScale=0` 手动推进到半场 → `StartSecondHalf()` → 全场 → `Time.timeScale=1` → 等待 0.6s → 检查 `FullTime` 且 `reportShown=True` → `ClearOverlay(); ShowMainMenu()`。
- 在 V0.7.16 的 18 步基础上新增第 8d 步（共 **26 步**）：
  - `story_champions_02_play_real_match => ok :: clicked=True chizu vs tango stage=Playing half=30`
  - `story_champions_02_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
  - `story_champions_02_won_to_shen_dun => ok :: node=champions_03 opp=shen_dun coins=5850`（真实终场回写 `RecordActiveStoryResult` 推进节点并发放 200 金币；同时 `RecordActiveProfileResult`/`RefreshQuests` 结算比赛奖励与任务）
  - `story_champions_03_play_real_match => ok :: clicked=True chizu vs shen_dun stage=Playing half=30`
  - `story_champions_03_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
  - `story_champions_03_won_to_finale => ok :: node=champions_04 coins=6150`
  - `story_champions_04_finale_rewards => ok :: coins=6150->6950 complete=True unlocked=True roadQuest=True`（点击 Next 完成收官：+500 金币节点奖励 + 解锁 demon/demon_heidi/demon_dragon_shot；`RefreshQuests` 同时结算 `champions_road_done` +300 金币）
  - `quest_champions_road_done_via_ui => ok :: open=True coins=6950->6950 hasRoadQuest=True completedQuests=8/8`（回主菜单→真实点击 Quests→任务列表显示 8 项，`Q_champions_road_done` 存在；金币不二次增加）
  - `user_slot1_untouched => ok :: player=领队 matches=0 coins=100`（临时存档根目录隔离，用户 slot1 未被写入）
  - `champions_demo_complete => ok :: done`
- 实测：**26 / 26 ok**（`artifacts/unity-v0717-championsdemo.log`、`artifacts/unity-player-championsdemo-v0717.log`；截图 10 张 `artifacts/unity-champions-shots/`）。
- 说明：两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果），但比赛启动（Play 按钮）、半场/全场推进、终场报告、`RecordActiveStoryResult` 节点推进与奖励发放、任务结算均为真实运行时流程。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0717-championsdemo.log`。

## 2. 修复 UI 缺陷：8 个任务时任务列表第 8 项与返回按钮重叠
- 现象：V0.7.17 首次运行截图 `10-quests-8.png` 显示第 8 项“冠军之路 ✓ 已完成”与“返回主菜单”按钮重叠（V0.7.15 将面板高度 700→780 只适配了 7 项；8 项按 86px 行距时第 8 项标题在 -722、描述在 -750，而返回按钮顶部约 -710）。
- 修复（`GGOApp.ShowQuestMenu`）：任务起始 y **-120 → -112**、行距 **86 → 76**（面板高度保持 780）。8 项时第 8 项标题 -644、描述 -672（底部约 -696），返回按钮顶部约 -710，不再重叠。
- 修复后截图 `10-quests-8.png`（V0.7.17 最终构建）：标题“任务列表 / 成就”、信息“已完成 8/8 · 金币 6950”，8 项任务全部显示（首场胜利/进攻火力/新星杯冠军/探戈之约/群星挑战杯冠军/挑战之路/冠军联赛杯冠军/冠军之路），最后一项“冠军之路 ✓ 已完成 · 完成原创支线「冠军之路」· 奖励 300 金币”，返回主菜单按钮无遮挡。

## 3. 构建与全量运行时回归（V0.7.17，71,197,596 bytes，0 errors，bundleVersion 0.7.17）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **26 / 26 ok**（含两场剧情比赛→收官→任务结算） | `artifacts/unity-v0717-championsdemo.log`、`unity-player-championsdemo-v0717.log`、`artifacts/unity-champions-shots/`（10 张） |
| `-autodemo -half=30` | **15/15 ok**（6:1；shots 20/4、passes 44/38、saves 2/2、skills 19/9、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7） | `artifacts/unity-player-autodemo-v0717.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0717.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，30s） | `artifacts/unity-player-control-v0717.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0717.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0717.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0717.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0717.log`、`-read-v0717.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0717.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0717-combodropdemo.log`、`unity-player-combodropdemo-v0717.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0717-combodemo.log`、`unity-player-combodemo-v0717.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0717-learnedsdemo.log`、`unity-player-learnedsdemo-v0717.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.17**；剧情菜单检查含 `PickChampionsStory` | `artifacts/unity-uiflow-write-v0717.log`、`unity-uiflow-read-v0717.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：本轮未改核心逻辑（沿用 V0.7.16 的 **379/379 PASS**，`artifacts/unity-tests-v0716.log`）。

## 4. 局限
- 两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果）；真实流程覆盖 Play 启动、半场/全场推进、终场报告、节点推进/奖励/解锁与任务结算。
- 任务列表 8 项布局仅通过 `10-quests-8.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- 其余局限同 V0.7.13–V0.7.16 报告（冠军联赛杯第一场比分为演示设定、其余 6 场核心 API 完成、未做真人桌面验收）。
