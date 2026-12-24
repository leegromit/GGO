# V0.7.38 阶段5 内容扩展：第七条原创支线「荣耀之路」（4 节点）+ 任务“荣耀之路”（+700 金币）+ 17 任务列表布局 + 完整运行时 UI 流程

> 状态：候选实现。**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 第七条原创支线「荣耀之路」（`GGOStorySystem`）
- 新常量 `GloryRoadChapterId = "glory_road"`；新列表 `GloryRoadNodes = BuildGloryRoadNodes()`（4 节点，全部 `isOriginalSideStory=true`，`chapterId="glory_road"`）。
- 解锁门控（`StartStory`）：`chapterId == GloryRoadChapterId && !IsStoryComplete(data, PeakRoadChapterId)` → 返回 false（需先完成原创支线「巅峰之路」；仅完成前五条支线不够）。
- `NodesFor` 支持 `glory_road`；`FindNode` 搜索七条支线全部节点；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 通过 `NodesFor` 自动支持第七章节；`storyChapters` 进度列表可并存七章节。

| 节点 | 标题 | 类型 | 奖励/解锁 |
|---|---|---|---|
| `glory_01` | 启程 · 荣耀之路 | 对话（高迅） | 无（对话节点） |
| `glory_02` | 王者考验 · 探戈 | 比赛：对手 `tango` | 600 金币 |
| `glory_03` | 铁壁考验 · 神盾 | 比赛：对手 `shen_dun` | 700 金币 |
| `glory_04` | 荣耀之路 · 收官 | 对话（高迅） | 1200 金币 + 解锁 `phantom`（魔法幻影闪闪队）/`phantom_wushi`（巫师）/`phantom_save`（魅影扑救，图鉴解锁） |

- 文本均标注“【原创支线·非官方剧情】”；比赛节点只有获胜才推进并发放奖励，失败保留当前节点可重试（沿用既有规则）。

## 2. 新任务“荣耀之路”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `glory_road_done` |
| title | 荣耀之路 |
| description | 完成原创支线「荣耀之路」 |
| condition | `completedStoryNodeIds contains glory_04` |
| rewardCoins | **700**（游戏设计建议） |

- `RefreshQuests` 新增 `case "glory_road_done": done = data.profile.completedStoryNodeIds.Contains("glory_04"); break;`；任务总数 16 → **17**；既有 16 项任务不变。
- 说明：`all_quests_master`“全任务达成”的前置条件仍为原 14 项任务（不含 `peak_road_done`/`glory_road_done`），因此在完成传奇之路时仍与 `legend_road_done` 一并结算；`peak_road_done`、`glory_road_done` 是其后新增的第 16、17 项任务。

## 3. 剧情菜单 UI（`GGOApp.ShowStoryMenu`）
- 新增按钮 **`PickGloryRoad`**（y=-322）：未解锁显示“荣耀之路：完成巅峰之路后开放”（灰显，点击提示“需先完成原创支线「巅峰之路」”）；已解锁显示“荣耀之路（4 节点）”（高亮），点击后 `StartStory(data, glory_road)` 并保存/重建菜单。
- 面板高度 840 → **900**；`ChapterNow` y -322→-364，支持七章节名称（新星杯之路/挑战之路/冠军之路/世界之路/传奇之路/巅峰之路/荣耀之路）；`chap` 七路判定。
- 完成态：`Text` y -366→-408；`GoStar` -456→-498；`GoChampions` -516→-552；`GoWorld` -576→-606；`GoLegend` -636→-660；`GoPeak` -696→-714；新增 `GoGlory`（“体验第七条原创支线：荣耀之路”，y=-768，当荣耀之路已解锁且当前不在荣耀之路时显示）；`Back` 不变。
- 进行态：`NodeTitle` -362→-408、`Speaker` -404→-450、`Text` -448→-494、`Reward` -552→-598、`Next`/`Play` -594→-640；`Back` 不变。
- `GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickGloryRoad")`（写阶段 35/35 仍通过）。

## 4. 任务列表 UI 适配 17 项（`GGOApp.ShowQuestMenu`）
- 面板保持 900；17 项任务按起始 y=-70、行距 44 排列：第 17 项标题 -774、描述 -802（底部约 -826）；返回按钮顶部约 -830，留约 4px 间距。
- 截图 `artifacts/unity-champions-shots/31-quests-17.png`（V0.7.38 构建，全部支线完成后）：信息“已完成 17/17 · 金币 28050”，17 项任务全部显示（含“荣耀之路 ✓ 已完成 · 完成原创支线「荣耀之路」· 奖励 700 金币”），返回按钮无遮挡。

## 5. 核心测试（新增 `V099GloryRoadTests`，14 项）
| 检查 | 结果 |
|---|---|
| 剧情配置：第七条原创支线「荣耀之路」4 节点均为原创支线，章节 id=glory_road，节点 glory_01..04；NodesFor/FindNode 可查 | PASS |
| 剧情节点：glory_02 对手探戈（奖励 600）、glory_03 对手神盾（奖励 700）、glory_04 收官奖励 1200 金币并解锁 phantom/phantom_wushi/phantom_save | PASS |
| 任务配置：glory_road_done（完成 glory_04，奖励 700 金币；任务总数 17） | PASS |
| 解锁条件：新存档不能直接开始荣耀之路 | PASS |
| 解锁条件：仅完成前五条支线仍不能开始荣耀之路（需先完成巅峰之路） | PASS |
| 完成巅峰之路后开始荣耀之路：当前节点 glory_01、章节切换、七章节进度并存（storyChapters.Count=7） | PASS |
| glory_01 对话完成→glory_02（对手探戈） | PASS |
| 比赛节点失败不推进（仍为 glory_02，可重试） | PASS |
| glory_02 战胜探戈→glory_03（对手神盾），奖励 600 金币（coins 10600→11200） | PASS |
| glory_03 战胜神盾→glory_04，奖励 700 金币（coins 11900） | PASS |
| glory_04 收官：完成标记/奖励 1200 金币/解锁 phantom·phantom_wushi·phantom_save（coins 11900→13100） | PASS |
| 新任务：荣耀之路（完成 glory_04，奖励 700 金币，只发一次；newly=glory_road_done coins=13800 again=0） | PASS |
| 剧情进度持久化：七章节状态/荣耀之路节点 4/金币/解锁随存档恢复 | PASS |
| 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始荣耀之路 | PASS |
- 核心合计 **484 / 484 PASS**（`artifacts/unity-tests-v0738.log`；原 470 项全部通过 + 新增 14 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests`/`V092WorldRoadTests`/`V093EliteLeagueTests`/`V094LegendLeaderTests`/`V095AllEventsMasterTests`/`V096LegendRoadTests`/`V097AllQuestsMasterTests`/`V098PeakRoadTests` 中任务总数断言由 16 更新为 17）。

## 6. 运行时演示扩展（`-championsdemo`，V0.7.38 构建）
在 V0.7.37 的 80 步基础上新增第 8j 步（共 **91 步**）：完成巅峰之路后，真实点击 Story → PickGloryRoad → Next → Play glory_02（chizu vs tango，2:0）→ glory_03（chizu vs shen_dun，2:0）→ glory_04 点击 Next 收官 → Quests 17/17：
- `story_glory_unlocked_button => ok :: open=True label=荣耀之路（4 节点）`
- `story_pick_glory_road => ok :: chapter=glory_road node=glory_01`
- `story_next_to_glory_tango_node => ok :: node=glory_02 opp=tango playLabel=进行剧情比赛：赤足 vs 探戈`
- `story_glory_02_play_real_match => ok :: clicked=True chizu vs tango stage=Playing half=30`
- `story_glory_02_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
- `story_glory_02_won_to_shen_dun => ok :: node=glory_03 opp=shen_dun coins=25450`（+600 金币）
- `story_glory_03_play_real_match => ok :: clicked=True chizu vs shen_dun stage=Playing half=30`
- `story_glory_03_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
- `story_glory_03_won_to_finale => ok :: node=glory_04 coins=26150`（+700 金币）
- `story_glory_04_finale_rewards => ok :: coins=26150->28050 complete=True unlocked=True roadQuest=True`（+1200 节点奖励 + 解锁 phantom/phantom_wushi/phantom_save；`RefreshQuests` 结算 `glory_road_done` +700 金币）
- `quest_glory_road_done_via_ui => ok :: open=True coins=28050->28050 hasGloryRoadQuest=True completedQuests=17/17`（回主菜单→真实点击 Quests→17 项任务显示，`Q_glory_road_done` 存在；金币不二次增加）
- `user_slot1_untouched => ok :: player=领队 matches=0 coins=100`
- `champions_demo_complete => ok :: done`
- 实测：**91 / 91 ok**（`artifacts/unity-v0738-championsdemo.log`、`unity-player-championsdemo-v0738.log`；截图 37 张 `artifacts/unity-champions-shots/`）。
- 说明：两场剧情比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果），但比赛启动（Play 按钮）、半场/全场推进、终场报告、`RecordActiveStoryResult` 节点推进与奖励发放、任务结算均为真实运行时流程。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0738-championsdemo.log`。
- 说明：`quest_champions_champion_via_ui` 现显示 completedQuests=5/17；`quest_world_champion_via_ui` 7/17；`quest_elite_champion_via_ui` 9/17；`quest_champions_road_done_via_ui` 11/17；`quest_world_road_done_via_ui` 13/17；`quest_legend_leader_via_ui` 13/17；`quest_legend_road_done_via_ui` 15/17；`quest_all_quests_master_via_ui` 15/17；`quest_peak_road_done_via_ui` 16/17；`quest_glory_road_done_via_ui` 17/17。

## 7. 构建与全量运行时回归（V0.7.38，71,242,652 bytes，0 errors，bundleVersion 0.7.38）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **91 / 91 ok**（含荣耀之路完整 UI 流程） | `artifacts/unity-v0738-championsdemo.log`、`unity-player-championsdemo-v0738.log`、`artifacts/unity-champions-shots/`（37 张） |
| `-autodemo -half=30` | **15/15 ok**（4:0；shots 12/0、passes 79/84、saves 0/6、skills 16/6、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4） | `artifacts/unity-player-autodemo-v0738.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0738.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 **8 ok + 1 retry:out_of_range**（complete ok）；复跑 **9/9**（无 retry，28s） | `artifacts/unity-player-control-v0738.log`、`unity-player-control-v0738b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0738.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0738.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0738.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0738.log`、`-read-v0738.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0738.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0738-combodropdemo.log`、`unity-player-combodropdemo-v0738.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0738-combodemo.log`、`unity-player-combodemo-v0738.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0738-learnedsdemo.log`、`unity-player-learnedsdemo-v0738.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.38**；剧情菜单检查含 `PickGloryRoad` | `artifacts/unity-uiflow-write-v0738.log`、`unity-uiflow-read-v0738.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 8. 局限
- 「荣耀之路」为**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议；未编造原作剧情资料。
- 运行时 UI 验证覆盖：Story 菜单 `PickGloryRoad` 解锁标签、点击选中 glory_road、Next 推进到 glory_02（探戈比赛节点，Play 按钮标签正确）、真实点击 Play 完成 glory_02/glory_03 两场剧情比赛（DebugSetScore(2,0) 演示设定）→终场回写→glory_04 收官→Quests 17/17；未做真人视觉验收/多分辨率对比。
- 任务列表 17 项布局仅通过 `31-quests-17.png` 截图目视检查（面板高度 900 填满 1600×900 画面高度；起始 -70、行距 44）。
- `-controldemo` 首跑出现 1 次主动抢断时机 retry（complete ok），复跑 9/9 无 retry；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.37 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
