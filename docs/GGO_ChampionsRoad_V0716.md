# V0.7.16 阶段5 内容扩展：第三条原创支线「冠军之路」（4 节点）+ 任务“冠军之路”（+300 金币）

> 状态：候选实现。**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 第三条原创支线「冠军之路」（`GGOStorySystem`）
- 新常量 `ChampionsRoadChapterId = "champions_road"`；新列表 `ChampionsRoadNodes = BuildChampionsRoadNodes()`（4 节点，全部 `isOriginalSideStory=true`，`chapterId="champions_road"`）。
- 解锁门控（`StartStory`）：`chapterId == ChampionsRoadChapterId && !IsStoryComplete(data, StarRoadChapterId)` → 返回 false（需先完成原创支线「挑战之路」；仅完成新星杯之路不够）。
- `NodesFor` 支持 `champions_road`；`FindNode` 现在搜索三条支线全部节点；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 通过 `NodesFor` 自动支持第三章节；`storyChapters` 进度列表可并存三章节。

| 节点 | 标题 | 类型 | 奖励/解锁 |
|---|---|---|---|
| `champions_01` | 启程 · 冠军之路 | 对话（高迅） | 无（对话节点） |
| `champions_02` | 强攻考验 · 探戈 | 比赛：对手 `tango` | 200 金币 |
| `champions_03` | 铁壁考验 · 神盾 | 比赛：对手 `shen_dun` | 300 金币 |
| `champions_04` | 冠军之路 · 收官 | 对话（高迅） | 500 金币 + 解锁 `demon`（恶魔之名）/`demon_heidi`（黑帝）/`demon_dragon_shot`（鬼龙卷射球） |

- 文本均标注“【原创支线·非官方剧情】”；比赛节点只有获胜才推进并发放奖励，失败保留当前节点可重试（沿用既有规则）。

## 2. 新任务“冠军之路”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `champions_road_done` |
| title | 冠军之路 |
| description | 完成原创支线「冠军之路」 |
| condition | `completedStoryNodeIds contains champions_04` |
| rewardCoins | **300**（游戏设计建议） |

- `RefreshQuests` 新增 `case "champions_road_done": done = data.profile.completedStoryNodeIds.Contains("champions_04"); break;`；任务总数 7 → **8**；既有 7 项任务不变。

## 3. 剧情菜单 UI（`GGOApp.ShowStoryMenu`）
- 新增按钮 **`PickChampionsStory`**（y=-154）：未解锁显示“冠军之路：完成挑战之路后开放”（灰显，点击提示“需先完成原创支线「挑战之路」”）；已解锁显示“冠军之路（4 节点）”（高亮），点击后 `StartStory(data, champions_road)` 并保存/重建菜单。
- `ChapterNow` 文本 y -152→-196，支持三章节名称（新星杯之路/挑战之路/冠军之路）；`chap` 三路判定。
- 完成态：`Text` y -120→-240；`GoStar` y -230→-330；新增 `GoChampions`（“体验第三条原创支线：冠军之路”，y=-390，当冠军之路已解锁且当前不在冠军之路时显示）；`Back` 不变。
- 进行态：`NodeTitle` -190→-236、`Speaker` -232→-278、`Text` -276→-322、`Reward` -380→-426、`Next`/`Play` -422→-468；`Back` 不变。
- `GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickChampionsStory")`（写阶段 35/35 仍通过）。

## 4. 核心测试（新增 `V089ChampionsRoadTests`，14 项）
| 检查 | 结果 |
|---|---|
| 剧情配置：第三条原创支线「冠军之路」4 节点均为原创支线，章节 id=champions_road，节点 champions_01..04；NodesFor/FindNode 可查 | PASS |
| 剧情节点：champions_02 对手探戈（奖励 200）、champions_03 对手神盾（奖励 300）、champions_04 收官奖励 500 金币并解锁恶魔之名/黑帝/鬼龙卷射球 | PASS |
| 任务配置：champions_road_done（完成 champions_04，奖励 300 金币；任务总数 8） | PASS |
| 解锁条件：新存档不能直接开始冠军之路 | PASS |
| 解锁条件：仅完成新星杯之路仍不能开始冠军之路（需先完成挑战之路） | PASS |
| 完成挑战之路后开始冠军之路：当前节点 champions_01、章节切换、三章节进度并存（storyChapters.Count=3） | PASS |
| champions_01 对话完成→champions_02（对手探戈） | PASS |
| 比赛节点失败不推进（仍为 champions_02，可重试） | PASS |
| champions_02 战胜探戈→champions_03（对手神盾），奖励 200 金币（coins 1700→1900） | PASS |
| champions_03 战胜神盾→champions_04，奖励 300 金币（coins 2200） | PASS |
| champions_04 收官：完成标记/奖励 500 金币/解锁恶魔之名·黑帝·鬼龙卷射球（coins 2200→2700） | PASS |
| 新任务：冠军之路（完成 champions_04，奖励 300 金币，只发一次；newly=champions_road_done coins=3000） | PASS |
| 剧情进度持久化：三章节状态/冠军之路节点 4/金币/解锁随存档恢复 | PASS |
| 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始冠军之路 | PASS |
- 核心合计 **379 / 379 PASS**（`artifacts/unity-tests-v0716.log`；原 365 项全部通过 + 新增 14 项；`V06ChallengeCupTests`/`V086ChampionsCupTests` 中任务总数断言由 7 更新为 8）。

## 5. 运行时演示扩展（`-championsdemo`，V0.7.16 构建）
在 V0.7.15 的 15 步基础上新增第 8c 步（临时存档完成前两条支线后，真实点击 Story → PickChampionsStory → Next）：
- `story_champions_unlocked_button => ok :: open=True label=冠军之路（4 节点）`
- `story_pick_champions_road => ok :: chapter=champions_road node=champions_01`
- `story_next_to_tango_match_node => ok :: node=champions_02 opp=tango playLabel=进行剧情比赛：赤足 vs 探戈`
- 总 **18 / 18 ok**（`artifacts/unity-v0716-championsdemo.log`、`unity-player-championsdemo-v0716.log`；截图 8 张 `artifacts/unity-champions-shots/`；目视 `08-story-tango-node.png`：剧情模式·原创支线，三个章节按钮（新星杯之路/挑战之路/冠军之路）纵向排列无重叠，“当前章节：冠军之路（原创支线，非官方剧情）”，节点标题“强攻考验 · 探戈”、讲述：高迅、节点奖励 200 金币、按钮“进行剧情比赛：赤足 vs 探戈”、返回主菜单无遮挡）。
- 说明：`LogChamp` 日志文件名仍为 `unity-v0714-championsdemo.log`（历史固定名）；本轮已复制为 `artifacts/unity-v0716-championsdemo.log` 作为 V0.7.16 证据。`quest_champions_champion_via_ui` 现显示 `completedQuests=5/8`（任务总数 8）。

## 6. 构建与全量运行时回归（V0.7.16，71,193,500 bytes，0 errors，bundleVersion 0.7.16）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **18 / 18 ok**（含冠军之路 UI 步骤） | `artifacts/unity-v0716-championsdemo.log`、`unity-player-championsdemo-v0716.log`、`artifacts/unity-champions-shots/`（8 张） |
| `-autodemo -half=30` | **15/15 ok**（5:0；shots 20/2、passes 23/20、saves 0/7、skills 16/4、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5） | `artifacts/unity-player-autodemo-v0716.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0716.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，32s） | `artifacts/unity-player-control-v0716.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0716.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0716.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0716.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0716.log`、`-read-v0716.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0716.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0716-combodropdemo.log`、`unity-player-combodropdemo-v0716.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0716-combodemo.log`、`unity-player-combodemo-v0716.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0716-learnedsdemo.log`、`unity-player-learnedsdemo-v0716.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.16**；剧情菜单检查含 `PickChampionsStory` | `artifacts/unity-uiflow-write-v0716.log`、`unity-uiflow-read-v0716.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 7. 局限
- 「冠军之路」为**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议；未编造原作剧情资料。
- 运行时 UI 验证覆盖：Story 菜单 `PickChampionsStory` 解锁标签、点击选中 champions_road、Next 推进到 champions_02（探戈比赛节点，Play 按钮标签正确）；**未在运行时点击 Play 完成 champions_02/champions_03 两场剧情比赛并走到收官**（章节状态机/奖励/持久化由核心 14 项测试覆盖；运行时只验证到 champions_02 节点）。
- 任务结算时机同既有任务（打开任务列表/终场等 RefreshQuests 调用点）；未新增冠军之路专属赛事/奖励界面。
- 其余局限同 V0.7.13–V0.7.15 报告（第一场赛事比分为 DebugSetScore 演示设定、其余 6 场核心 API 完成、未做真人桌面验收）。
