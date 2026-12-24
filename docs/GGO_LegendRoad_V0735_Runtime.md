# V0.7.35 阶段5 运行时演示：第五条原创支线「传奇之路」完整 UI 流程（两场剧情比赛→收官→任务结算）+ 14 任务列表布局修正

> 背景：V0.7.34 新增第五条原创支线「传奇之路」并通过核心 14 项测试 + `-championsdemo` 验证到 legend_02 节点（未点击 Play 完成两场剧情比赛）。本轮扩展 `-championsdemo`，在真实 Windows 构建中真实点击 Play 完成 legend_02（vs 探戈）与 legend_03（vs 神盾）两场剧情比赛，走到 legend_04 收官并验证奖励/解锁/任务结算；同时修正 V0.7.34 中 14 项任务列表沿用 13 项布局导致第 14 项与返回按钮重叠的问题。**未改玩法/数值/核心规则。**

## 1. 运行时演示扩展（`GGOAppChampionsDemo.cs`，`-championsdemo`）
在 V0.7.34 的 60 步基础上新增第 8h 步（共 **68 步**），复用既有辅助协程 `PlayDeterministicStoryMatch(oppId, tag)`（真实点击 Play → 等待 1.4s → 检查 chizu vs oppId、half=30 → DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→Time.timeScale=1→等待 0.6s→检查 FullTime/reportShown→ClearOverlay(); ShowMainMenu()）：
- `story_legend_02_play_real_match => ok :: clicked=True chizu vs tango stage=Playing half=30`
- `story_legend_02_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
- `story_legend_02_won_to_shen_dun => ok :: node=legend_03 opp=shen_dun coins=18350`（真实终场回写 `RecordActiveStoryResult` 推进节点并发放 400 金币）
- `story_legend_03_play_real_match => ok :: clicked=True chizu vs shen_dun stage=Playing half=30`
- `story_legend_03_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
- `story_legend_03_won_to_finale => ok :: node=legend_04 coins=18850`（+500 金币）
- `story_legend_04_finale_rewards => ok :: coins=18850->20150 complete=True unlocked=True roadQuest=True`（点击 Next 完成收官：+800 金币节点奖励 + 解锁 phantom/phantom_wushi/phantom_save；`RefreshQuests` 同时结算 `legend_road_done` +500 金币）
- `quest_legend_road_done_via_ui => ok :: open=True coins=20150->20150 hasLegendRoadQuest=True completedQuests=14/14`（回主菜单→真实点击 Quests→任务列表显示 14 项，`Q_legend_road_done` 存在；金币不二次增加）
- `user_slot1_untouched => ok :: player=领队 matches=0 coins=100`（临时存档根目录隔离，用户 slot1 未被写入）
- `champions_demo_complete => ok :: done`
- 实测：**68 / 68 ok**（`artifacts/unity-v0735-championsdemo.log`、`artifacts/unity-player-championsdemo-v0735.log`；截图 29 张 `artifacts/unity-champions-shots/`）。
- 说明：两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果），但比赛启动（Play 按钮）、半场/全场推进、终场报告、`RecordActiveStoryResult` 节点推进与奖励发放、任务结算均为真实运行时流程。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0735-championsdemo.log`。

## 2. 14 任务列表布局修正（`GGOApp.ShowQuestMenu`）
- V0.7.34 初版沿用 13 项布局（起始 y=-96、行距 52），第 14 项标题 -772、描述 -800，与返回按钮（顶部约 -790）重叠；V0.7.35 修正为起始 y=**-84**、行距 **48**（面板保持 860）：第 14 项标题 -708、描述 -736（底部约 -760），返回按钮顶部约 -790，留约 30px 间距。
- 截图 `artifacts/unity-champions-shots/23-quests-14.png`（V0.7.35 构建，全部支线完成后）：信息“已完成 14/14 · 金币 20150”，14 项任务全部显示（含“传奇之路 ✓ 已完成 · 完成原创支线「传奇之路」· 奖励 500 金币”），返回按钮无遮挡。
- 截图 `15g-quests-11.png`（V0.7.35 构建，精英联赛领取后）：已完成 9/14 · 金币 12350，14 项任务全部显示，返回按钮无遮挡。

## 3. 构建与全量运行时回归（V0.7.35，71,229,340 bytes，0 errors，bundleVersion 0.7.35）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **68 / 68 ok**（含传奇之路两场剧情比赛→收官→任务结算） | `artifacts/unity-v0735-championsdemo.log`、`unity-player-championsdemo-v0735.log`、`artifacts/unity-champions-shots/`（29 张） |
| `-autodemo -half=30` | **15/15 ok**（3:0；shots 10/0、passes 75/67、saves 0/2、skills 17/5、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 3） | `artifacts/unity-player-autodemo-v0735.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0735.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，20s） | `artifacts/unity-player-control-v0735.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0735.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0735.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0735.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0735.log`、`-read-v0735.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0735.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0735-combodropdemo.log`、`unity-player-combodropdemo-v0735.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.812m、maxVy 4.19m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0735-combodemo.log`、`unity-player-combodemo-v0735.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0735-learnedsdemo.log`、`unity-player-learnedsdemo-v0735.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.35**；剧情菜单检查含 `PickLegendRoad` | `artifacts/unity-uiflow-write-v0735.log`、`unity-uiflow-read-v0735.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：本轮未改核心逻辑（沿用 V0.7.34 的 **450/450 PASS**，`artifacts/unity-tests-v0734.log`）。

## 4. 局限
- 两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果）；真实流程覆盖 Play 启动、半场/全场推进、终场报告、节点推进/奖励/解锁与任务结算。
- 任务列表 14 项布局仅通过 `23-quests-14.png` / `15g-quests-11.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- 其余局限同 V0.7.13–V0.7.34 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
