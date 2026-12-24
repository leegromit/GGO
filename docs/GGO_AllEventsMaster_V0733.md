# V0.7.33 阶段5 内容扩展：完成全部五项原创单机赛事的收官任务「全赛事制霸」（+1500 金币）+ 13 任务列表布局

> 状态：候选实现。**原创任务（非官方原作任务）**；奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 新任务“全赛事制霸”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `all_events_master` |
| title | 全赛事制霸 |
| description | 完成全部五项单机赛事 |
| condition | `completedEventIds contains rookie_cup, challenge_cup, champions_cup, world_cup, elite_league` |
| rewardCoins | **1500**（游戏设计建议） |

- `RefreshQuests` 新增 `case "all_events_master": done = completedEventIds.Contains("rookie_cup") && Contains("challenge_cup") && Contains("champions_cup") && Contains("world_cup") && Contains("elite_league"); break;`；任务总数 12 → **13**；既有 12 项任务不变。
- 仅完成前四项赛事（新星杯/群星挑战杯/冠军联赛杯/世界冠军杯）时不结算；完成精英联赛并领取奖励（completedEventIds 含 elite_league）后与 `elite_champion` 一并结算（elite_champion +1000、all_events_master +1500，共 +2500 金币），只发一次。

## 2. 任务列表 UI 适配 13 项（`GGOApp.ShowQuestMenu`）
- 13 项任务按起始 y=-96、行距 52 排列（面板保持 860）：第 13 项标题 -720、描述 -748（底部约 -772）；返回按钮顶部约 -790，不再重叠。
- 截图 `artifacts/unity-champions-shots/15g-quests-11.png`（V0.7.33 构建，精英联赛领取后）：信息“已完成 9/13 · 金币 12350”，13 项任务全部显示（含“全赛事制霸 ✓ 已完成 · 完成全部五项单机赛事 · 奖励 1500 金币”），返回按钮无遮挡。

## 3. 核心测试（新增 `V095AllEventsMasterTests`，6 项）
| 检查 | 结果 |
|---|---|
| 任务配置：all_events_master（完成 rookie_cup/challenge_cup/champions_cup/world_cup/elite_league，奖励 1500 金币；任务总数 13） | PASS |
| 新存档不满足全赛事制霸条件（newly=unlock_tango） | PASS |
| 仅完成前四项赛事（新星杯/群星挑战杯/冠军联赛杯/世界冠军杯）时全赛事制霸不结算（newly 空） | PASS |
| 完成全部五项原创单机赛事后结算全赛事制霸：奖励 1500 金币（同时结算精英联赛冠军 +1000），只发一次（newly=elite_champion,all_events_master coins=2100→4600 again=0） | PASS |
| 全赛事制霸任务完成状态随存档恢复 | PASS |
| 旧存档兼容：仅凭 completedEventIds 五项赛事完成标记即可结算全赛事制霸（before=rookie_champion,unlock_tango,challenge_champion,champions_champion,world_champion after=elite_champion,all_events_master） | PASS |
- 核心合计 **436 / 436 PASS**（`artifacts/unity-tests-v0733.log`；原 430 项全部通过 + 新增 6 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests`/`V092WorldRoadTests`/`V093EliteLeagueTests`/`V094LegendLeaderTests` 中任务总数断言由 12 更新为 13；`V093EliteLeagueTests` 中精英联赛任务断言更新为同时结算 all_events_master：newly 含 elite_champion 与 all_events_master、count=2、coins +2500）。

## 4. 运行时演示扩展（`-championsdemo`，V0.7.33 构建）
在 V0.7.32 的 56 步基础上新增 1 步（共 **57 步**）：`quest_elite_champion_via_ui => ok :: open=True questUi=True coins=9850->12350 completedQuests=9/13 hasEliteQuest=True`（+1000 elite_champion +1500 all_events_master）；新增 `quest_all_events_master_via_ui => ok :: questUi=True hasAllEventsQuest=True completedQuests=9/13`；后续既有步骤继续通过：`story_champions_04_finale_rewards => ok :: coins=14450->15250 complete=True unlocked=True roadQuest=True`；`quest_champions_road_done_via_ui => ok :: open=True coins=15250->15250 hasRoadQuest=True completedQuests=11/13`；`story_world_04_finale_rewards => ok :: coins=15950->17950 complete=True unlocked=True roadQuest=True`；`quest_world_road_done_via_ui => ok :: open=True coins=17950->17950 hasWorldRoadQuest=True completedQuests=13/13`；`quest_legend_leader_via_ui => ok :: questUi=True hasLegendQuest=True completedQuests=13/13`；`user_slot1_untouched => ok :: player=领队 matches=0 coins=100`；`champions_demo_complete => ok :: done`。
- 实测：**57 / 57 ok**（`artifacts/unity-v0733-championsdemo.log`、`artifacts/unity-player-championsdemo-v0733.log`；截图 24 张 `artifacts/unity-champions-shots/`）。
- 说明：`quest_champions_champion_via_ui` 现显示 completedQuests=5/13；`quest_world_champion_via_ui` 7/13；`quest_elite_champion_via_ui` 9/13；`quest_champions_road_done_via_ui` 11/13；`quest_world_road_done_via_ui` 13/13。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0733-championsdemo.log`。

## 5. 构建与全量运行时回归（V0.7.33，71,223,196 bytes，0 errors，bundleVersion 0.7.33）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **57 / 57 ok**（含全赛事制霸任务检查） | `artifacts/unity-v0733-championsdemo.log`、`unity-player-championsdemo-v0733.log`、`artifacts/unity-champions-shots/`（24 张） |
| `-autodemo -half=30` | **15/15 ok**（5:0；shots 23/0、passes 28/47、saves 0/9、skills 18/5、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5） | `artifacts/unity-player-autodemo-v0733.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0733.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 2 次运行均 **8 ok + 1 retry:out_of_range**，每次 `control_demo_complete => ok`；本构建未取得无 retry 的 9/9（主动抢断时机抖动，非失败） | `artifacts/unity-player-control-v0733.log`、`unity-player-control-v0733b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0733.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0733.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0733.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0733.log`、`-read-v0733.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0733.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0733-combodropdemo.log`、`unity-player-combodropdemo-v0733.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0733-combodemo.log`、`unity-player-combodemo-v0733.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0733-learnedsdemo.log`、`unity-player-learnedsdemo-v0733.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.33**；赛事菜单检查含 `PickElite` | `artifacts/unity-uiflow-write-v0733.log`、`unity-uiflow-read-v0733.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 6. 局限
- 「全赛事制霸」为**原创任务（非官方原作任务）**；奖励数值为游戏设计建议；未编造原作资料。
- 运行时 UI 验证覆盖：`-championsdemo` 在精英联赛领取后真实点击 Quests，检查 `Q_all_events_master` 存在与 completedQuests=9/13（最终 13/13）；未做真人视觉验收/多分辨率对比。
- 任务列表 13 项布局仅通过 `15g-quests-11.png` 截图目视检查。
- `-controldemo` 本构建 2 次运行均出现 1 次主动抢断时机 retry（complete ok），未取得无 retry 的 9/9；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.32 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
