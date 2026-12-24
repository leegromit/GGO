# V0.7.36 阶段5 内容扩展：完成全部 14 项前置任务的终极收官任务「全任务达成」（+2000 金币）+ 15 任务列表布局

> 状态：候选实现。**原创任务（非官方原作任务）**；奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 新任务“全任务达成”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `all_quests_master` |
| title | 全任务达成 |
| description | 完成全部 14 项前置任务 |
| condition | `completedQuestIds contains first_win, score_three, rookie_champion, unlock_tango, challenge_champion, star_road_done, champions_champion, champions_road_done, world_champion, world_road_done, elite_champion, legend_leader, all_events_master, legend_road_done` |
| rewardCoins | **2000**（游戏设计建议） |

- `RefreshQuests` 新增 `case "all_quests_master"`：仅当 `completedQuestIds` 同时包含全部 14 项前置任务时结算；任务总数 14 → **15**；既有 14 项任务不变。
- 仅完成 13 项前置任务（缺传奇之路）时不结算；完成全部 14 项后与最后一项任务同次结算（legend_road_done +500、all_quests_master +2000），只发一次。

## 2. 任务列表 UI 适配 15 项（`GGOApp.ShowQuestMenu`）
- 面板高度 860 → **900**；15 项任务按起始 y=-84、行距 48 排列：第 15 项标题 -756、描述 -784（底部约 -808）；返回按钮顶部约 -830，留约 22px 间距。
- 截图 `artifacts/unity-champions-shots/23-quests-14.png`（V0.7.36 构建，全部支线完成后）：信息“已完成 15/15 · 金币 22150”，15 项任务全部显示（含“全任务达成 ✓ 已完成 · 完成全部 14 项前置任务 · 奖励 2000 金币”），返回按钮无遮挡。

## 3. 核心测试（新增 `V097AllQuestsMasterTests`，6 项）
| 检查 | 结果 |
|---|---|
| 任务配置：all_quests_master（完成全部 14 项前置任务，奖励 2000 金币；任务总数 15） | PASS |
| 新存档不满足全任务达成条件（newly=unlock_tango） | PASS |
| 仅完成 13 项前置任务（缺传奇之路）时全任务达成不结算（newly 空） | PASS |
| 完成全部 14 项前置任务后结算全任务达成：奖励 2000 金币，只发一次（newly=all_quests_master coins=100→2100 again=0） | PASS |
| 全任务达成完成状态随存档恢复（saved=True loaded=True count=16 coins=2100/2100） | PASS |
| 旧存档兼容：仅凭 completedQuestIds 含全部 14 项前置任务即可结算全任务达成（newly=all_quests_master） | PASS |
- 核心合计 **456 / 456 PASS**（`artifacts/unity-tests-v0736.log`；原 450 项全部通过 + 新增 6 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests`/`V092WorldRoadTests`/`V093EliteLeagueTests`/`V094LegendLeaderTests`/`V095AllEventsMasterTests`/`V096LegendRoadTests` 中任务总数断言由 14 更新为 15）。

## 4. 运行时演示扩展（`-championsdemo`，V0.7.36 构建）
在 V0.7.35 的 68 步基础上新增 1 步（共 **69 步**）：`story_legend_04_finale_rewards => ok :: coins=18850->22150 complete=True unlocked=True roadQuest=True`（+800 节点 +500 legend_road_done +2000 all_quests_master）；`quest_legend_road_done_via_ui => ok :: open=True coins=22150->22150 hasLegendRoadQuest=True completedQuests=15/15`；新增 `quest_all_quests_master_via_ui => ok :: questUi=True hasAllQuestsMaster=True completedQuests=15/15`；`user_slot1_untouched => ok :: player=领队 matches=0 coins=100`；`champions_demo_complete => ok :: done`。
- 实测：**69 / 69 ok**（`artifacts/unity-v0736-championsdemo.log`、`unity-player-championsdemo-v0736.log`；截图 29 张 `artifacts/unity-champions-shots/`）。
- 说明：`quest_champions_champion_via_ui` 现显示 completedQuests=5/15；`quest_world_champion_via_ui` 7/15；`quest_elite_champion_via_ui` 9/15；`quest_champions_road_done_via_ui` 11/15；`quest_world_road_done_via_ui` 13/15；`quest_legend_leader_via_ui` 13/15；`quest_legend_road_done_via_ui` 15/15。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0736-championsdemo.log`。

## 5. 构建与全量运行时回归（V0.7.36，71,230,876 bytes，0 errors，bundleVersion 0.7.36）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **69 / 69 ok**（含全任务达成任务检查） | `artifacts/unity-v0736-championsdemo.log`、`unity-player-championsdemo-v0736.log`、`artifacts/unity-champions-shots/`（29 张） |
| `-autodemo -half=30` | **15/15 ok**（6:1；shots 14/2、passes 41/35、saves 1/5、skills 17/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7） | `artifacts/unity-player-autodemo-v0736.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0736.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 2 次运行均 **8 ok + 1 retry:out_of_range**，每次 `control_demo_complete => ok`；本构建未取得无 retry 的 9/9（主动抢断时机抖动，非失败） | `artifacts/unity-player-control-v0736.log`、`unity-player-control-v0736b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0736.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0736.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0736.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0736.log`、`-read-v0736.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0736.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0736-combodropdemo.log`、`unity-player-combodropdemo-v0736.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0736-combodemo.log`、`unity-player-combodemo-v0736.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0736-learnedsdemo.log`、`unity-player-learnedsdemo-v0736.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.36**；剧情菜单检查含 `PickLegendRoad` | `artifacts/unity-uiflow-write-v0736.log`、`unity-uiflow-read-v0736.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 6. 局限
- 「全任务达成」为**原创任务（非官方原作任务）**；奖励数值为游戏设计建议；未编造原作资料。
- 运行时 UI 验证覆盖：`-championsdemo` 在传奇之路收官后真实点击 Quests，检查 `Q_all_quests_master` 存在与 completedQuests=15/15；未做真人视觉验收/多分辨率对比。
- 任务列表 15 项布局仅通过 `23-quests-14.png` 截图目视检查（面板高度 900 填满 1600×900 画面高度）。
- `-controldemo` 本构建 2 次运行均出现 1 次主动抢断时机 retry（complete ok），未取得无 retry 的 9/9；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.35 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
