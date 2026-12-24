# V0.7.21 阶段5 内容扩展：第四项原创单机赛事「世界冠军杯」（8 队 knockout8）+ 任务“世界冠军杯冠军”（+800 金币）+ 9 任务列表布局

> 状态：候选实现。**原创单机赛事（非官方原作赛事）**；名称/参赛队/奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 第四项原创单机赛事「世界冠军杯」（`GGOEventSystem.BuildEvents`）
| 字段 | 值 |
|---|---|
| eventId | `world_cup` |
| name | 世界冠军杯 |
| format | `knockout8`（复用 8 队淘汰赛状态机 7 场） |
| teamIds | tango、shura、demon、shen_dun、hornet、wheel、wolf、flying_bird |
| rewardCoins | **2000**（游戏设计建议） |
| rewardTeamId | `phantom`（魔法幻影闪闪队） |
| rewardPlayerId | `phantom_huoshi`（火石） |
| rewardSkillId | `starlight_shot`（闪星射球） |
| unlockCondition | “完成冠军联赛杯并领取奖励后开放” |
| description | “八支球队单场淘汰赛：四分之一决赛→半决赛→决赛。完成冠军联赛杯后开放；原创单机赛事（非官方原作赛事），奖励为游戏设计建议。” |

- `StartEvent` 门控：`if (eventId == "world_cup" && !data.profile.completedEventIds.Contains("champions_cup")) return false;`（`completedEventIds` 在 `ClaimRewards` 时写入；仅完成冠军联赛杯但未领取奖励仍锁定）。
- 赛程：1/4 决赛 探戈vs修罗门、恶魔之名vs神盾、大黄蜂vs飞轮、军狼vs飞鸟 → 半决赛 2 场 → 决赛 1 场 → 冠军；平局不推进、已赛场次不可重复记录、奖励不可重复领取（复用既有 knockout8 状态机与 `ClaimRewards` 通用奖励逻辑）。
- 奖励解锁：`phantom`（魔法幻影闪闪队）、`phantom_huoshi`（火石）、`starlight_shot`（闪星射球）——均为既有数据资产（`GGODatabaseSeeder` 中已定义）。

## 2. 新任务“世界冠军杯冠军”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `world_champion` |
| title | 世界冠军杯冠军 |
| description | 完成世界冠军杯赛事 |
| condition | `completedEventIds contains world_cup` |
| rewardCoins | **800**（游戏设计建议） |

- `RefreshQuests` 新增 `case "world_champion": done = data.profile.completedEventIds.Contains("world_cup"); break;`；任务总数 8 → **9**；既有 8 项任务不变。

## 3. 赛事菜单 UI（`GGOApp.ShowEventMenu`）
- 新增按钮 **`PickWorldCup`**（y=-278）：未解锁显示“世界冠军杯：完成冠军联赛杯后开放”（灰显，点击提示“需先完成冠军联赛杯并领取奖励”）；已解锁显示“切换：世界冠军杯（8 队）”（高亮），点击后 `selectedEventId="world_cup"` 并重建菜单。
- 为容纳第四入口调整布局：`PickRookie` y -198→-194；`PickChampions` y -244→-236；`State` y -296→-322；`PlayNext` y -338→-360；`Start` y（有下一场 -398→-414 / 否则 -338→-360）；`Claim` y -398→-414；`Back` 不变；`Desc`/`Teams` 不变。
- `Start` 失败提示新增 world_cup 分支“需先完成冠军联赛杯并领取奖励”；`Claim` 成功提示新增“已领取：2000 金币 + 魔法幻影/火石/闪星射球解锁”。
- `GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickWorldCup")`（写阶段 35/35 仍通过）。

## 4. 任务列表 UI 适配 9 项（`GGOApp.ShowQuestMenu`）
- 9 项任务按起始 y=-112、行距 76 排列：第 9 项标题 -720、描述 -748（底部约 -772）；原面板高 780 时返回按钮顶部约 -710 会重叠。本轮将任务面板高度 **780 → 860**（标题/信息/起始/行距/返回按钮位置不变）；返回按钮顶部约 -790，第 9 项描述底部约 -772，不再重叠。
- 截图 `artifacts/unity-champions-shots/10-quests-8.png`（V0.7.21 构建）：标题“任务列表 / 成就”、信息“已完成 8/9 · 金币 6950”，9 项任务全部显示（首场胜利/进攻火力/新星杯冠军/探戈之约/群星挑战杯冠军/挑战之路/冠军联赛杯冠军/冠军之路/世界冠军杯冠军 ○ 未完成 · 完成世界冠军杯赛事 · 奖励 800 金币），返回主菜单按钮无遮挡。

## 5. 核心测试（新增 `V090WorldCupTests`，14 项）
| 检查 | 结果 |
|---|---|
| 赛事配置：世界冠军杯 8 队淘汰赛（原创单机赛事）/奖励 2000 金币 + 魔法幻影·火石·闪星射球/解锁条件（teams=8 coins=2000） | PASS |
| 任务配置：world_champion（完成 world_cup，奖励 800 金币；任务总数 9） | PASS |
| 解锁条件：新存档不能直接开始世界冠军杯 | PASS |
| 解锁条件：仅完成前序赛事未领取奖励仍锁定；完成并领取冠军联赛杯奖励后可开始世界冠军杯（b1=False b2=False b3=False started=True） | PASS |
| 开始世界冠军杯：生成四分之一决赛 4 场（探戈vs修罗门、恶魔之名vs神盾、大黄蜂vs飞轮、军狼vs飞鸟） | PASS |
| 四场 1/4 决赛完成→半决赛 2 场生成（探戈vs恶魔之名、大黄蜂vs飞鸟） | PASS |
| 已赛场次不可重复记录（比分不变） | PASS |
| 半决赛完成→决赛生成（探戈vs大黄蜂，第 7 场） | PASS |
| 决赛结果→冠军/完成（探戈 2:1 大黄蜂，round=4） | PASS |
| 冠军奖励：2000 金币 + 魔法幻影/火石/闪星射球解锁，完成记录写入（coins 3800→5800） | PASS |
| 奖励不可重复领取（金币不二次增加） | PASS |
| 新任务：世界冠军杯冠军（完成 world_cup，奖励 800 金币，只发一次；newly=world_champion coins=5800→6600 again=0 total=9） | PASS |
| 赛事进度持久化：世界冠军杯冠军/7 场记录/奖励/解锁随存档恢复 | PASS |
| 自动回写：不匹配当前场次的球队组合被拒绝；探戈 2:1 修罗门写入第 1 场 | PASS |
- 核心合计 **394 / 394 PASS**（`artifacts/unity-tests-v0721b.log`；原 380 项全部通过 + 新增 14 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests` 中任务总数断言由 8 更新为 9）。

## 6. 运行时演示扩展（`-championsdemo`，V0.7.21 构建）
在 V0.7.20 的 26 步基础上新增第 8b2 步（完成并领取冠军联赛杯后，真实点击 Events → PickWorldCup → Start）：
- `events_world_cup_unlocked_button => ok :: open=True label=切换：世界冠军杯（8 队）`
- `pick_world_cup_selected => ok :: selected=world_cup`
- `start_world_cup_via_ui => ok :: event=world_cup stage=QuarterFinal n=4`
- 总 **29 / 29 ok**（`artifacts/unity-v0721-championsdemo.log`、`unity-player-championsdemo-v0721.log`；截图 11 张 `artifacts/unity-champions-shots/`；目视 `11-world-cup.png`：标题“赛事模式 · 世界冠军杯”，描述/参赛队正常，四个切换按钮（群星挑战杯/新星杯/冠军联赛杯/世界冠军杯）纵向排列无重叠，“当前进度：QuarterFinal · 第 1 轮 · 冠军 未决出”，按钮“进行下一场：探戈 vs 修罗门”“继续赛事（查看进度）”“返回主菜单”布局正常）。
- 说明：`quest_champions_champion_via_ui` 现显示 `completedQuests=5/9`；`quest_champions_road_done_via_ui` 现显示 `completedQuests=8/9`（世界冠军杯已开始但未完成，故 world_champion 未完成）。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0721-championsdemo.log`。

## 7. 构建与全量运行时回归（V0.7.21，71,201,180 bytes，0 errors，bundleVersion 0.7.21）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **29 / 29 ok**（含世界冠军杯 UI 解锁/选中/开始步骤） | `artifacts/unity-v0721-championsdemo.log`、`unity-player-championsdemo-v0721.log`、`artifacts/unity-champions-shots/`（11 张） |
| `-autodemo -half=30` | **15/15 ok**（2:0；shots 22/0、passes 20/26、saves 0/10、skills 17/4、combos 1/0、hm 1/0、arrayEvents 2、goalEvents 2） | `artifacts/unity-player-autodemo-v0721.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0721.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 3 次运行均 **8 ok + 1 retry**（`retry:out_of_range`、`retry:out_of_range`、`retry:主动抢断未成功，短暂动作僵直`），每次 `control_demo_complete => ok`；本构建未取得无 retry 的 9/9（主动抢断时机抖动，非失败） | `artifacts/unity-player-control-v0721.log`、`unity-player-control-v0721b.log`、`unity-player-control-v0721c.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0721.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0721.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0721.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0721.log`、`-read-v0721.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0721.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0721-combodropdemo.log`、`unity-player-combodropdemo-v0721.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0721-combodemo.log`、`unity-player-combodemo-v0721.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0721-learnedsdemo.log`、`unity-player-learnedsdemo-v0721.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.21**；赛事菜单检查含 `PickWorldCup` | `artifacts/unity-uiflow-write-v0721.log`、`unity-uiflow-read-v0721.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 8. 局限
- 「世界冠军杯」为**原创单机赛事（非官方原作赛事）**；名称/参赛队/奖励数值为游戏设计建议；未编造原作资料。
- 运行时 UI 验证覆盖：Events 菜单 `PickWorldCup` 解锁标签、点击选中 world_cup、点击 Start 生成 QuarterFinal 4 场；**未在运行时逐场点击完成世界冠军杯 7 场比赛并领取奖励**（赛程推进/奖励/解锁/持久化由核心 14 项测试覆盖）。
- 任务列表 9 项布局仅通过 `10-quests-8.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- `-controldemo` 本构建 3 次运行均出现 1 次主动抢断时机 retry（complete ok），未取得无 retry 的 9/9；属既有偶发抖动，非本轮改动引入。
- 其余局限同 V0.7.13–V0.7.20 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
