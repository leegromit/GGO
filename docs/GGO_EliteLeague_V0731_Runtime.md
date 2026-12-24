# V0.7.31 阶段5 运行时演示：第五项原创单机赛事「精英联赛」完整 UI 流程（PickElite→Start→PlayNext→终场回写→Claim→Quests 11/11）

> 背景：V0.7.30 新增第五项原创单机赛事「精英联赛」并通过核心 15 项测试 + `-championsdemo` 验证 PickElite 解锁标签（未点击 Start/PlayNext/Claim）。本轮扩展 `-championsdemo`，在真实 Windows 构建中真实点击 PickElite → Start → PlayNext 完成第一场（探戈 vs 修罗门），确定性推进到终场并真实回写；其余 6 场核心 API 完成；回主菜单真实点击 Events → Claim 领取奖励；Quests 结算 elite_champion。**未改玩法/数值/核心规则。**

## 1. 运行时演示扩展（`GGOAppChampionsDemo.cs`，`-championsdemo`）
在 V0.7.30 的 47 步基础上扩展第 8b4 步（共 **55 步**）：
- `elite_league_unlocked_button => ok :: open=True label=切换：精英联赛（8 队）`（真实点击 Events 后检查 PickElite 解锁标签）
- `elite_league_selected_via_ui => ok :: selected=elite_league startVisible=True`（真实点击 PickElite 后检查选中赛事与 Start 按钮可见）
- `start_elite_league_via_ui => ok :: event=elite_league stage=QuarterFinal n=4`（真实点击 Start 后检查 activeEvent=elite_league、QuarterFinal、4 场四分之一决赛）
- `elite_league_play_next_real_match => ok :: tango vs shura stage=Playing half=30`（真实点击 PlayNext 启动第一场 1/4 决赛）
- `elite_league_match_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`（DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→Time.timeScale=1→等待 0.6s→检查 FullTime/reportShown）
- `elite_league_result_recorded_on_fulltime => ok :: stage=QuarterFinal f0=2:0 played=True n=4`（真实终场回写 `RecordActiveEventResult`：fixtures[0] 2:0 played、stage 仍 QuarterFinal、fixtures=4）
- `elite_league_bracket_completed_core_api => ok :: stage=Completed champion=tango fixtures=7`（其余 6 场核心 API：恶魔之名 1:0 神盾、大黄蜂 2:0 飞轮、军狼 1:0 魔法幻影、探戈 2:0 恶魔之名、大黄蜂 2:0 军狼、探戈 2:0 大黄蜂）
- `elite_league_claim_rewards_via_ui => ok :: claimVisible=True coins=6850->9850 claimed=True completed=rookie_cup,challenge_cup,champions_cup,world_cup,elite_league`（回主菜单真实点击 Events → Claim：+3000 金币、解锁 phantom/phantom_wushi/phantom_save、completedEventIds 含 elite_league）
- `quest_elite_champion_via_ui => ok :: open=True questUi=True coins=9850->10850 completedQuests=8/11 hasEliteQuest=True`（真实点击 Quests：结算 elite_champion +1000 金币，`Q_elite_champion` 存在）
- 后续既有步骤继续通过：`story_champions_04_finale_rewards => ok :: coins=12950->13750 complete=True unlocked=True roadQuest=True`；`quest_champions_road_done_via_ui => ok :: open=True coins=13750->13750 hasRoadQuest=True completedQuests=10/11`；`story_world_04_finale_rewards => ok :: coins=14450->15450 complete=True unlocked=True roadQuest=True`；`quest_world_road_done_via_ui => ok :: open=True coins=15450->15450 hasWorldRoadQuest=True completedQuests=11/11`；`user_slot1_untouched => ok :: player=领队 matches=0 coins=100`；`champions_demo_complete => ok :: done`。
- 实测：**55 / 55 ok**（`artifacts/unity-v0731-championsdemo.log`、`artifacts/unity-player-championsdemo-v0731.log`；截图 24 张 `artifacts/unity-champions-shots/`）。
- 说明：第一场精英联赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果），但比赛启动（PickElite→Start→PlayNext）、半场/全场推进、终场报告、`RecordActiveEventResult` 回写、其余 6 场核心 API、Claim 奖励/解锁、Quests 结算均为真实运行时流程。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0731-championsdemo.log`。

## 2. 截图目视
- `15b-elite-league.png`：赛事模式面板五个切换按钮（群星挑战杯/新星杯/冠军联赛杯/世界冠军杯/精英联赛）纵向排列无重叠，PickElite 显示“切换：精英联赛（8 队）”。
- `15c-elite-league-start.png`：选中精英联赛后的赛事面板（标题/描述/参赛队/State/Start）。
- `15d-elite-league-fulltime.png`：第一场终场报告（探戈 2:0 修罗门）。
- `15e-elite-league-claim-ready.png` / `15f-elite-league-claimed.png`：Claim 可领取/已领取状态。
- `15g-quests-11.png`：任务列表 / 成就，信息“已完成 8/11 · 金币 10850”，11 项任务全部显示（含“精英联赛冠军 ✓ 已完成 · 完成精英联赛赛事 · 奖励 1000 金币”），返回主菜单按钮无遮挡（面板高 860、起始 -104、行距 62）。
- `19-quests-10.png`（V0.7.31 构建，全部支线完成后）：信息“已完成 11/11 · 金币 15450”，11 项任务全部完成，返回按钮无遮挡。

## 3. 构建与全量运行时回归（V0.7.31，71,221,660 bytes，0 errors，bundleVersion 0.7.31）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **55 / 55 ok**（含精英联赛完整 UI 流程） | `artifacts/unity-v0731-championsdemo.log`、`unity-player-championsdemo-v0731.log`、`artifacts/unity-champions-shots/`（24 张） |
| `-autodemo -half=30` | **15/15 ok**（3:1；shots 20/3、passes 60/70、saves 0/7、skills 15/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4） | `artifacts/unity-player-autodemo-v0731.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0731.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，15s） | `artifacts/unity-player-control-v0731.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0731.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0731.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0731.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0731.log`、`-read-v0731.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0731.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0731-combodropdemo.log`、`unity-player-combodropdemo-v0731.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0731-combodemo.log`、`unity-player-combodemo-v0731.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0731-learnedsdemo.log`、`unity-player-learnedsdemo-v0731.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.31**；赛事菜单检查含 `PickElite` | `artifacts/unity-uiflow-write-v0731.log`、`unity-uiflow-read-v0731.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：本轮未改核心逻辑（沿用 V0.7.30 的 **424/424 PASS**，`artifacts/unity-tests-v0730.log`）。

## 4. 局限
- 第一场精英联赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果）；真实流程覆盖 PickElite→Start→PlayNext 启动、半场/全场推进、终场报告、`RecordActiveEventResult` 回写、其余 6 场核心 API、Claim 奖励/解锁与 Quests 结算。
- 任务列表 11 项布局仅通过 `15g-quests-11.png` / `19-quests-10.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- 其余局限同 V0.7.13–V0.7.30 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
