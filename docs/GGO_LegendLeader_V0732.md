# V0.7.32 阶段5 内容扩展：完成全部四条原创支线的收官任务「传奇领队」（+1000 金币）+ 12 任务列表布局

> 状态：候选实现。**原创任务（非官方原作任务）**；奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 新任务“传奇领队”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `legend_leader` |
| title | 传奇领队 |
| description | 完成全部四条原创支线 |
| condition | `completedStoryNodeIds contains rookie_04, star_04, champions_04, world_04` |
| rewardCoins | **1000**（游戏设计建议） |

- `RefreshQuests` 新增 `case "legend_leader": done = completedStoryNodeIds.Contains("rookie_04") && Contains("star_04") && Contains("champions_04") && Contains("world_04"); break;`；任务总数 11 → **12**；既有 11 项任务不变。
- 仅完成前三条支线（新星杯之路/挑战之路/冠军之路）时不结算；完成第四条「世界之路」world_04 后与 `world_road_done` 一并结算（world_04 节点 +600、world_road_done +400、legend_leader +1000，共 +2000 金币），只发一次。

## 2. 任务列表 UI 适配 12 项（`GGOApp.ShowQuestMenu`）
- 12 项任务按起始 y=-98、行距 56 排列（面板保持 860）：第 12 项标题 -714、描述 -742（底部约 -766）；返回按钮顶部约 -790，不再重叠。
- 截图 `artifacts/unity-champions-shots/19-quests-10.png`（V0.7.32 构建，全部支线完成后）：信息“已完成 12/12 · 金币 16450”，12 项任务全部显示（含“传奇领队 ✓ 已完成 · 完成全部四条原创支线 · 奖励 1000 金币”），返回按钮无遮挡。

## 3. 核心测试（新增 `V094LegendLeaderTests`，6 项）
| 检查 | 结果 |
|---|---|
| 任务配置：legend_leader（完成全部四条原创支线 rookie_04/star_04/champions_04/world_04，奖励 1000 金币；任务总数 12） | PASS |
| 新存档不满足传奇领队条件（newly=unlock_tango） | PASS |
| 仅完成新星杯之路/挑战之路/冠军之路三条支线时传奇领队不结算（newly 空） | PASS |
| 完成全部四条原创支线后结算传奇领队：奖励 1000 金币（同时结算世界之路 +400，world_04 节点 +600），只发一次（newly=world_road_done,legend_leader coins=3700→5700 again=0） | PASS |
| 传奇领队任务完成状态随存档恢复 | PASS |
| 旧存档兼容：仅凭 completedStoryNodeIds 四条支线完成标记即可结算传奇领队（before=unlock_tango,star_road_done,champions_road_done after=world_road_done,legend_leader） | PASS |
- 核心合计 **430 / 430 PASS**（`artifacts/unity-tests-v0732.log`；原 424 项全部通过 + 新增 6 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests`/`V092WorldRoadTests`/`V093EliteLeagueTests` 中任务总数断言由 11 更新为 12；`V092WorldRoadTests` 中世界之路任务断言更新为同时结算 legend_leader：newly 含 world_road_done 与 legend_leader、count=2、coins +2000）。

## 4. 运行时演示扩展（`-championsdemo`，V0.7.32 构建）
在 V0.7.31 的 55 步基础上新增 1 步（共 **56 步**）：世界之路收官后 `story_world_04_finale_rewards => ok :: coins=14450->16450 complete=True unlocked=True roadQuest=True`（+600 节点 +400 world_road_done +1000 legend_leader）；`quest_world_road_done_via_ui => ok :: open=True coins=16450->16450 hasWorldRoadQuest=True completedQuests=12/12`；新增 `quest_legend_leader_via_ui => ok :: questUi=True hasLegendQuest=True completedQuests=12/12`；`user_slot1_untouched => ok :: player=领队 matches=0 coins=100`；`champions_demo_complete => ok :: done`。
- 实测：**56 / 56 ok**（`artifacts/unity-v0732-championsdemo.log`、`artifacts/unity-player-championsdemo-v0732.log`；截图 24 张 `artifacts/unity-champions-shots/`）。
- 说明：`quest_champions_champion_via_ui` 现显示 completedQuests=5/12；`quest_world_champion_via_ui` 7/12；`quest_elite_champion_via_ui` 8/12；`quest_champions_road_done_via_ui` 10/12；`quest_world_road_done_via_ui` 12/12。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0732-championsdemo.log`。

## 5. 构建与全量运行时回归（V0.7.32，71,222,172 bytes，0 errors，bundleVersion 0.7.32）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **56 / 56 ok**（含传奇领队任务检查） | `artifacts/unity-v0732-championsdemo.log`、`unity-player-championsdemo-v0732.log`、`artifacts/unity-champions-shots/`（24 张） |
| `-autodemo -half=30` | **15/15 ok**（6:0；shots 15/0、passes 94/101、saves 0/2、skills 12/6、combos 1/0、hm 1/0、arrayEvents 5、goalEvents 6） | `artifacts/unity-player-autodemo-v0732.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0732.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 **8 ok + 1 retry:out_of_range**（complete ok）；复跑 **9/9**（无 retry，20s） | `artifacts/unity-player-control-v0732.log`、`unity-player-control-v0732b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0732.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0732.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0732.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0732.log`、`-read-v0732.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0732.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0732-combodropdemo.log`、`unity-player-combodropdemo-v0732.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0732-combodemo.log`、`unity-player-combodemo-v0732.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0732-learnedsdemo.log`、`unity-player-learnedsdemo-v0732.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.32**；赛事菜单检查含 `PickElite` | `artifacts/unity-uiflow-write-v0732.log`、`unity-uiflow-read-v0732.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 6. 局限
- 「传奇领队」为**原创任务（非官方原作任务）**；奖励数值为游戏设计建议；未编造原作资料。
- 运行时 UI 验证覆盖：`-championsdemo` 在世界之路收官后真实点击 Quests，检查 `Q_legend_leader` 存在与 completedQuests=12/12；未做真人视觉验收/多分辨率对比。
- 任务列表 12 项布局仅通过 `19-quests-10.png` 截图目视检查。
- `-controldemo` 首跑出现 1 次主动抢断时机 retry（complete ok），复跑 9/9 无 retry；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.31 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
