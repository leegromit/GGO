# V0.7.27 阶段5 内容扩展：第四条原创支线「世界之路」（4 节点）+ 任务“世界之路”（+400 金币）+ 10 任务列表布局

> 状态：候选实现。**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 第四条原创支线「世界之路」（`GGOStorySystem`）
- 新常量 `WorldRoadChapterId = "world_road"`；新列表 `WorldRoadNodes = BuildWorldRoadNodes()`（4 节点，全部 `isOriginalSideStory=true`，`chapterId="world_road"`）。
- 解锁门控（`StartStory`）：`chapterId == WorldRoadChapterId && !IsStoryComplete(data, ChampionsRoadChapterId)` → 返回 false（需先完成原创支线「冠军之路」；仅完成新星杯之路与挑战之路不够）。
- `NodesFor` 支持 `world_road`；`FindNode` 搜索四条支线全部节点；`CurrentNode/CompleteDialogueNode/CompleteMatchNode/IsStoryComplete` 通过 `NodesFor` 自动支持第四章节；`storyChapters` 进度列表可并存四章节。

| 节点 | 标题 | 类型 | 奖励/解锁 |
|---|---|---|---|
| `world_01` | 启程 · 世界之路 | 对话（高迅） | 无（对话节点） |
| `world_02` | 幻影考验 · 魔法幻影 | 比赛：对手 `phantom` | 300 金币 |
| `world_03` | 修罗考验 · 修罗门 | 比赛：对手 `shura` | 400 金币 |
| `world_04` | 世界之路 · 收官 | 对话（高迅） | 600 金币 + 解锁 `phantom`（魔法幻影闪闪队）/`phantom_huohua`（火花）/`starlight_shot`（闪星射球） |

- 文本均标注“【原创支线·非官方剧情】”；比赛节点只有获胜才推进并发放奖励，失败保留当前节点可重试（沿用既有规则）。

## 2. 新任务“世界之路”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `world_road_done` |
| title | 世界之路 |
| description | 完成原创支线「世界之路」 |
| condition | `completedStoryNodeIds contains world_04` |
| rewardCoins | **400**（游戏设计建议） |

- `RefreshQuests` 新增 `case "world_road_done": done = data.profile.completedStoryNodeIds.Contains("world_04"); break;`；任务总数 9 → **10**；既有 9 项任务不变。

## 3. 剧情菜单 UI（`GGOApp.ShowStoryMenu`）
- 新增按钮 **`PickWorldRoad`**（y=-196）：未解锁显示“世界之路：完成冠军之路后开放”（灰显，点击提示“需先完成原创支线「冠军之路」”）；已解锁显示“世界之路（4 节点）”（高亮），点击后 `StartStory(data, world_road)` 并保存/重建菜单。
- 面板高度 620 → **660**；`ChapterNow` y -196→-238，支持四章节名称（新星杯之路/挑战之路/冠军之路/世界之路）；`chap` 四路判定。
- 完成态：`Text` y -240→-282；`GoStar` -330→-372；`GoChampions` -390→-432；新增 `GoWorld`（“体验第四条原创支线：世界之路”，y=-492，当世界之路已解锁且当前不在世界之路时显示）；`Back` 不变。
- 进行态：`NodeTitle` -236→-278、`Speaker` -278→-320、`Text` -322→-364、`Reward` -426→-468、`Next`/`Play` -468→-510；`Back` 不变。
- `GGOAppUiFlow` 剧情菜单检查新增 `UiActive("PickWorldRoad")`（写阶段 35/35 仍通过）。

## 4. 任务列表 UI 适配 10 项（`GGOApp.ShowQuestMenu`）
- 10 项任务按起始 y=-108、行距 68 排列（面板保持 860）：第 10 项标题 -720、描述 -748（底部约 -772）；返回按钮顶部约 -790，不再重叠。
- 截图 `artifacts/unity-champions-shots/15-quests-9.png`（V0.7.27 构建，此时世界之路尚未完成）：信息“已完成 9/10 · 金币 9750”，10 项任务全部显示（含“世界之路 ○ 未完成 · 完成原创支线「世界之路」· 奖励 400 金币”），返回按钮无遮挡。

## 5. 核心测试（新增 `V092WorldRoadTests`，14 项）
| 检查 | 结果 |
|---|---|
| 剧情配置：第四条原创支线「世界之路」4 节点均为原创支线，章节 id=world_road，节点 world_01..04；NodesFor/FindNode 可查 | PASS |
| 剧情节点：world_02 对手魔法幻影（奖励 300）、world_03 对手修罗门（奖励 400）、world_04 收官奖励 600 金币并解锁 phantom/phantom_huohua/starlight_shot | PASS |
| 任务配置：world_road_done（完成 world_04，奖励 400 金币；任务总数 10） | PASS |
| 解锁条件：新存档不能直接开始世界之路 | PASS |
| 解锁条件：仅完成新星杯之路与挑战之路仍不能开始世界之路（需先完成冠军之路） | PASS |
| 完成冠军之路后开始世界之路：当前节点 world_01、章节切换、四章节进度并存（storyChapters.Count=4） | PASS |
| world_01 对话完成→world_02（对手魔法幻影） | PASS |
| 比赛节点失败不推进（仍为 world_02，可重试） | PASS |
| world_02 战胜魔法幻影→world_03（对手修罗门），奖励 300 金币（coins 3000→3300） | PASS |
| world_03 战胜修罗门→world_04，奖励 400 金币（coins 3700） | PASS |
| world_04 收官：完成标记/奖励 600 金币/解锁 phantom·phantom_huohua·starlight_shot（coins 3700→4300） | PASS |
| 新任务：世界之路（完成 world_04，奖励 400 金币，只发一次；newly=world_road_done coins=4700 again=0） | PASS |
| 剧情进度持久化：四章节状态/世界之路节点 4/金币/解锁随存档恢复 | PASS |
| 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始世界之路 | PASS |
- 核心合计 **409 / 409 PASS**（`artifacts/unity-tests-v0727.log`；原 395 项全部通过 + 新增 14 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests` 中任务总数断言由 9 更新为 10）。

## 6. 运行时演示扩展（`-championsdemo`，V0.7.27 构建）
在 V0.7.26 的 35 步基础上新增第 8e 步（完成冠军之路后，真实点击 Story → PickWorldRoad → Next）：
- `story_world_unlocked_button => ok :: open=True label=世界之路（4 节点）`
- `story_pick_world_road => ok :: chapter=world_road node=world_01`
- `story_next_to_phantom_match_node => ok :: node=world_02 opp=phantom playLabel=进行剧情比赛：赤足 vs 魔法幻影`
- 总 **38 / 38 ok**（`artifacts/unity-v0727-championsdemo.log`、`unity-player-championsdemo-v0727.log`；截图 17 张 `artifacts/unity-champions-shots/`；目视 `17-story-phantom-node.png`：剧情模式·原创支线，四个章节按钮（新星杯之路/挑战之路/冠军之路/世界之路）纵向排列无重叠，“当前章节：世界之路（原创支线，非官方剧情）”，节点标题“幻影考验 · 魔法幻影”、讲述：高迅、节点奖励 300 金币、按钮“进行剧情比赛：赤足 vs 魔法幻影”、返回主菜单无遮挡）。
- 说明：`quest_champions_champion_via_ui` 现显示 `completedQuests=5/10`；`quest_world_champion_via_ui` 现显示 `completedQuests=7/10`；`quest_champions_road_done_via_ui` 现显示 `completedQuests=9/10`（世界之路尚未完成，故 world_road_done 未完成）。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0727-championsdemo.log`。

## 7. 构建与全量运行时回归（V0.7.27，71,211,932 bytes，0 errors，bundleVersion 0.7.27）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **38 / 38 ok**（含世界之路 UI 解锁/选中/Next 步骤） | `artifacts/unity-v0727-championsdemo.log`、`unity-player-championsdemo-v0727.log`、`artifacts/unity-champions-shots/`（17 张） |
| `-autodemo -half=30` | **15/15 ok**（4:1；shots 22/8、passes 21/33、saves 6/8、skills 17/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 5） | `artifacts/unity-player-autodemo-v0727.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0727.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 2 次运行均 **8 ok + 1 retry:out_of_range**，每次 `control_demo_complete => ok`；本构建未取得无 retry 的 9/9（主动抢断时机抖动，非失败） | `artifacts/unity-player-control-v0727.log`、`unity-player-control-v0727b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0727.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0727.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0727.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0727.log`、`-read-v0727.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0727.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0727-combodropdemo.log`、`unity-player-combodropdemo-v0727.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.812m、maxVy 4.19m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0727-combodemo.log`、`unity-player-combodemo-v0727.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0727-learnedsdemo.log`、`unity-player-learnedsdemo-v0727.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.27**；剧情菜单检查含 `PickWorldRoad` | `artifacts/unity-uiflow-write-v0727.log`、`unity-uiflow-read-v0727.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 8. 局限
- 「世界之路」为**原创支线剧情（非官方剧情）**；节点奖励/解锁/任务奖励数值为游戏设计建议；未编造原作剧情资料。
- 运行时 UI 验证覆盖：Story 菜单 `PickWorldRoad` 解锁标签、点击选中 world_road、Next 推进到 world_02（魔法幻影比赛节点，Play 按钮标签正确）；**未在运行时点击 Play 完成 world_02/world_03 两场剧情比赛并走到收官**（章节状态机/奖励/持久化由核心 14 项测试覆盖；运行时只验证到 world_02 节点）。
- 任务列表 10 项布局仅通过 `15-quests-9.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- `-controldemo` 本构建 2 次运行均出现 1 次主动抢断时机 retry（complete ok），未取得无 retry 的 9/9；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.26 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
