# V0.7.34 阶段5 内容扩展：第五条原创支线「传奇之路」（4 节点）+ 任务“传奇之路”（+500 金币）+ 14 任务列表布局

> 状态：候选实现。**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 第五条原创支线「传奇之路」（`GGOStorySystem`）
- 新常量 `LegendRoadChapterId = "legend_road"`；新列表 `LegendRoadNodes = BuildLegendRoadNodes()`（4 节点，全部 `isOriginalSideStory=true`，`chapterId="legend_road"`）。
- 解锁门控（`StartStory`）：`chapterId == LegendRoadChapterId && !IsStoryComplete(data, WorldRoadChapterId)` → 返回 false（需先完成原创支线「世界之路」；仅完成新星杯之路/挑战之路/冠军之路不够）。
- `NodesFor` 支持 `legend_road`；`FindNode` 搜索五条支线全部节点；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 通过 `NodesFor` 自动支持第五章节；`storyChapters` 进度列表可并存五章节。

| 节点 | 标题 | 类型 | 奖励/解锁 |
|---|---|---|---|
| `legend_01` | 启程 · 传奇之路 | 对话（高迅） | 无（对话节点） |
| `legend_02` | 王者考验 · 探戈 | 比赛：对手 `tango` | 400 金币 |
| `legend_03` | 铁壁考验 · 神盾 | 比赛：对手 `shen_dun` | 500 金币 |
| `legend_04` | 传奇之路 · 收官 | 对话（高迅） | 800 金币 + 解锁 `phantom`（魔法幻影闪闪队）/`phantom_wushi`（巫师）/`phantom_save`（魅影扑救，图鉴解锁） |

- 文本均标注“【原创支线·非官方剧情】”；比赛节点只有获胜才推进并发放奖励，失败保留当前节点可重试（沿用既有规则）。

## 2. 新任务“传奇之路”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `legend_road_done` |
| title | 传奇之路 |
| description | 完成原创支线「传奇之路」 |
| condition | `completedStoryNodeIds contains legend_04` |
| rewardCoins | **500**（游戏设计建议） |

- `RefreshQuests` 新增 `case "legend_road_done": done = data.profile.completedStoryNodeIds.Contains("legend_04"); break;`；任务总数 13 → **14**；既有 13 项任务不变。
- 既有任务 `legend_leader`“传奇领队”的描述更新为“完成前四条原创支线（新星杯之路/挑战之路/冠军之路/世界之路）”（条件仍为 rookie_04/star_04/champions_04/world_04，奖励 1000 金币不变），避免与第五条支线混淆。

## 3. 剧情菜单 UI（`GGOApp.ShowStoryMenu`）
- 新增按钮 **`PickLegendRoad`**（y=-238）：未解锁显示“传奇之路：完成世界之路后开放”（灰显，点击提示“需先完成原创支线「世界之路」”）；已解锁显示“传奇之路（4 节点）”（高亮），点击后 `StartStory(data, legend_road)` 并保存/重建菜单。
- 面板高度 660 → **740**；`ChapterNow` y -238→-280，支持五章节名称（新星杯之路/挑战之路/冠军之路/世界之路/传奇之路）；`chap` 五路判定。
- 完成态：`Text` y -282→-324；`GoStar` -372→-414；`GoChampions` -432→-474；`GoWorld` -492→-534；新增 `GoLegend`（“体验第五条原创支线：传奇之路”，y=-594，当传奇之路已解锁且当前不在传奇之路时显示）；`Back` 不变。
- 进行态：`NodeTitle` -278→-320、`Speaker` -320→-362、`Text` -364→-406、`Reward` -468→-510、`Next`/`Play` -510→-552；`Back` 不变。
- `GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickLegendRoad")`（写阶段 35/35 仍通过）。

## 4. 任务列表 UI 适配 14 项（`GGOApp.ShowQuestMenu`）
- 14 项任务：V0.7.34 初版沿用 13 项布局（起始 -96、行距 52），第 14 项与返回按钮重叠；V0.7.35 修正为起始 y=-84、行距 48（面板保持 860）：第 14 项标题 -708、描述 -736（底部约 -760）；返回按钮顶部约 -790，留约 30px 间距。
- 截图 `artifacts/unity-champions-shots/15g-quests-11.png`（V0.7.34 构建，精英联赛领取后）：信息“已完成 9/14 · 金币 12350”，14 项任务全部显示（含“传奇之路 ○ 未完成 · 完成原创支线「传奇之路」· 奖励 500 金币”），返回按钮无遮挡。

## 5. 核心测试（新增 `V096LegendRoadTests`，14 项）
| 检查 | 结果 |
|---|---|
| 剧情配置：第五条原创支线「传奇之路」4 节点均为原创支线，章节 id=legend_road，节点 legend_01..04；NodesFor/FindNode 可查 | PASS |
| 剧情节点：legend_02 对手探戈（奖励 400）、legend_03 对手神盾（奖励 500）、legend_04 收官奖励 800 金币并解锁 phantom/phantom_wushi/phantom_save | PASS |
| 任务配置：legend_road_done（完成 legend_04，奖励 500 金币；任务总数 14） | PASS |
| 解锁条件：新存档不能直接开始传奇之路 | PASS |
| 解锁条件：仅完成新星杯之路/挑战之路/冠军之路仍不能开始传奇之路（需先完成世界之路） | PASS |
| 完成世界之路后开始传奇之路：当前节点 legend_01、章节切换、五章节进度并存（storyChapters.Count=5） | PASS |
| legend_01 对话完成→legend_02（对手探戈） | PASS |
| 比赛节点失败不推进（仍为 legend_02，可重试） | PASS |
| legend_02 战胜探戈→legend_03（对手神盾），奖励 400 金币（coins 5700→6100） | PASS |
| legend_03 战胜神盾→legend_04，奖励 500 金币（coins 6600） | PASS |
| legend_04 收官：完成标记/奖励 800 金币/解锁 phantom·phantom_wushi·phantom_save（coins 6600→7400） | PASS |
| 新任务：传奇之路（完成 legend_04，奖励 500 金币，只发一次；newly=legend_road_done coins=7900 again=0） | PASS |
| 剧情进度持久化：五章节状态/传奇之路节点 4/金币/解锁随存档恢复 | PASS |
| 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始传奇之路 | PASS |
- 核心合计 **450 / 450 PASS**（`artifacts/unity-tests-v0734.log`；原 436 项全部通过 + 新增 14 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests`/`V092WorldRoadTests`/`V093EliteLeagueTests`/`V094LegendLeaderTests`/`V095AllEventsMasterTests` 中任务总数断言由 13 更新为 14）。

## 6. 运行时演示扩展（`-championsdemo`，V0.7.34 构建）
在 V0.7.33 的 57 步基础上新增第 8g 步（共 **60 步**）：完成世界之路后，真实点击 Story → PickLegendRoad → Next：
- `story_legend_unlocked_button => ok :: open=True label=传奇之路（4 节点）`
- `story_pick_legend_road => ok :: chapter=legend_road node=legend_01`
- `story_next_to_legend_tango_node => ok :: node=legend_02 opp=tango playLabel=进行剧情比赛：赤足 vs 探戈`
- 总 **60 / 60 ok**（`artifacts/unity-v0734-championsdemo.log`、`unity-player-championsdemo-v0734.log`；截图 26 张 `artifacts/unity-champions-shots/`；目视 `21-story-tango-node.png`：剧情模式·原创支线，五个章节按钮（新星杯之路/挑战之路/冠军之路/世界之路/传奇之路）纵向排列无重叠，“当前章节：传奇之路（原创支线，非官方剧情）”，节点标题“王者考验 · 探戈”、讲述：高迅、节点奖励 400 金币、按钮“进行剧情比赛：赤足 vs 探戈”、返回主菜单无遮挡）。
- 说明：`quest_champions_champion_via_ui` 现显示 completedQuests=5/14；`quest_world_champion_via_ui` 7/14；`quest_elite_champion_via_ui` 9/14；`quest_champions_road_done_via_ui` 11/14；`quest_world_road_done_via_ui` 13/14；`quest_legend_leader_via_ui` 13/14（传奇之路尚未完成，故 legend_road_done 未完成）。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0734-championsdemo.log`。

## 7. 构建与全量运行时回归（V0.7.34，71,226,780 bytes，0 errors，bundleVersion 0.7.34）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **60 / 60 ok**（含传奇之路 UI 解锁/选中/Next 步骤） | `artifacts/unity-v0734-championsdemo.log`、`unity-player-championsdemo-v0734.log`、`artifacts/unity-champions-shots/`（26 张） |
| `-autodemo -half=30` | **15/15 ok**（2:2；shots 10/9、passes 29/29、saves 2/3、skills 20/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4） | `artifacts/unity-player-autodemo-v0734.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0734.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 **8 ok + 1 retry:主动抢断未成功，短暂动作僵直**（complete ok）；复跑 **9/9**（无 retry，29s） | `artifacts/unity-player-control-v0734.log`、`unity-player-control-v0734b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0734.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0734.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0734.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0734.log`、`-read-v0734.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0734.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0734-combodropdemo.log`、`unity-player-combodropdemo-v0734.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.812m、maxVy 4.19m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0734-combodemo.log`、`unity-player-combodemo-v0734.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0734-learnedsdemo.log`、`unity-player-learnedsdemo-v0734.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.34**；剧情菜单检查含 `PickLegendRoad` | `artifacts/unity-uiflow-write-v0734.log`、`unity-uiflow-read-v0734.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 8. 局限
- 「传奇之路」为**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议；未编造原作剧情资料。
- 运行时 UI 验证覆盖：Story 菜单 `PickLegendRoad` 解锁标签、点击选中 legend_road、Next 推进到 legend_02（探戈比赛节点，Play 按钮标签正确）；**未在运行时点击 Play 完成 legend_02/legend_03 两场剧情比赛并走到收官**（章节状态机/奖励/持久化由核心 14 项测试覆盖；运行时只验证到 legend_02 节点）。
- 任务列表 14 项布局仅通过 `15g-quests-11.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- `-controldemo` 首跑出现 1 次主动抢断时机 retry（complete ok），复跑 9/9 无 retry；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.33 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
