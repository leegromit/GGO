# V0.7.28 阶段5 运行时演示：第四条原创支线「世界之路」完整 UI 流程（两场剧情比赛→收官→任务结算）

> 背景：V0.7.27 新增第四条原创支线「世界之路」并通过核心 14 项测试 + `-championsdemo` 验证到 world_02 节点（未点击 Play 完成两场剧情比赛）。本轮扩展 `-championsdemo`，在真实 Windows 构建中真实点击 Play 完成 world_02（vs 魔法幻影）与 world_03（vs 修罗门）两场剧情比赛，走到 world_04 收官并验证奖励/解锁/任务结算。**未改玩法/数值/核心规则。**

## 1. 运行时演示扩展（`GGOAppChampionsDemo.cs`，`-championsdemo`）
在 V0.7.27 的 38 步基础上新增第 8f 步（共 **46 步**），复用既有辅助协程 `PlayDeterministicStoryMatch(oppId, tag)`（真实点击 Play → 等待 1.4s → 检查 chizu vs oppId、half=30 → DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→Time.timeScale=1→等待 0.6s→检查 FullTime/reportShown→ClearOverlay(); ShowMainMenu()）：
- `story_world_02_play_real_match => ok :: clicked=True chizu vs phantom stage=Playing half=30`
- `story_world_02_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
- `story_world_02_won_to_shura => ok :: node=world_03 opp=shura coins=10050`（真实终场回写 `RecordActiveStoryResult` 推进节点并发放 300 金币；同时 `RecordActiveProfileResult`/`RefreshQuests` 结算比赛奖励与任务）
- `story_world_03_play_real_match => ok :: clicked=True chizu vs shura stage=Playing half=30`
- `story_world_03_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
- `story_world_03_won_to_finale => ok :: node=world_04 coins=10450`
- `story_world_04_finale_rewards => ok :: coins=10450->11450 complete=True unlocked=True roadQuest=True`（点击 Next 完成收官：+600 金币节点奖励 + 解锁 phantom/phantom_huohua/starlight_shot；`RefreshQuests` 同时结算 `world_road_done` +400 金币）
- `quest_world_road_done_via_ui => ok :: open=True coins=11450->11450 hasWorldRoadQuest=True completedQuests=10/10`（回主菜单→真实点击 Quests→任务列表显示 10 项，`Q_world_road_done` 存在；金币不二次增加）
- `user_slot1_untouched => ok :: player=领队 matches=0 coins=100`（临时存档根目录隔离，用户 slot1 未被写入）
- `champions_demo_complete => ok :: done`
- 实测：**46 / 46 ok**（`artifacts/unity-v0728-championsdemo.log`、`artifacts/unity-player-championsdemo-v0728.log`；截图 19 张 `artifacts/unity-champions-shots/`）。
- 说明：两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果），但比赛启动（Play 按钮）、半场/全场推进、终场报告、`RecordActiveStoryResult` 节点推进与奖励发放、任务结算均为真实运行时流程。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0728-championsdemo.log`。

## 2. 截图目视
- `18-story-world-complete.png`：世界之路收官后的剧情菜单完成态（世界之路已完成）。
- `19-quests-10.png`：任务列表 / 成就，信息“已完成 10/10 · 金币 11450”，10 项任务全部显示（首场胜利/进攻火力/新星杯冠军/探戈之约/群星挑战杯冠军/挑战之路/冠军联赛杯冠军/冠军之路/世界冠军杯冠军/世界之路 ✓ 已完成 · 完成原创支线「世界之路」· 奖励 400 金币），返回主菜单按钮无遮挡（面板高 860、起始 -108、行距 68）。

## 3. 构建与全量运行时回归（V0.7.28，71,214,492 bytes，0 errors，bundleVersion 0.7.28）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **46 / 46 ok**（含世界之路两场剧情比赛→收官→任务结算） | `artifacts/unity-v0728-championsdemo.log`、`unity-player-championsdemo-v0728.log`、`artifacts/unity-champions-shots/`（19 张） |
| `-autodemo -half=30` | **15/15 ok**（3:0；shots 10/5、passes 35/32、saves 2/3、skills 17/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 3） | `artifacts/unity-player-autodemo-v0728.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0728.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，29s） | `artifacts/unity-player-control-v0728.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0728.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0728.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0728.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0728.log`、`-read-v0728.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0728.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0728-combodropdemo.log`、`unity-player-combodropdemo-v0728.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.29m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0728-combodemo.log`、`unity-player-combodemo-v0728.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0728-learnedsdemo.log`、`unity-player-learnedsdemo-v0728.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.28**；剧情菜单检查含 `PickWorldRoad` | `artifacts/unity-uiflow-write-v0728.log`、`unity-uiflow-read-v0728.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：本轮未改核心逻辑（沿用 V0.7.27 的 **409/409 PASS**，`artifacts/unity-tests-v0727.log`）。

## 4. 局限
- 两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果）；真实流程覆盖 Play 启动、半场/全场推进、终场报告、节点推进/奖励/解锁与任务结算。
- 任务列表 10 项布局仅通过 `19-quests-10.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- 其余局限同 V0.7.13–V0.7.27 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
