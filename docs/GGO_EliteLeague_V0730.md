# V0.7.30 阶段5 内容扩展：第五项原创单机赛事「精英联赛」（8 队 knockout8）+ 任务“精英联赛冠军”（+1000 金币）+ 11 任务列表布局

> 状态：候选实现。**原创单机赛事（非官方原作赛事）**；参赛队/奖励/解锁/任务奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 第五项原创单机赛事「精英联赛」（`GGOEventSystem`）
- 新 `GGOEventDef`：`eventId="elite_league"`，`name="精英联赛"`，`format="knockout8"`，`description` 明确“完成世界冠军杯并领取奖励后开放；原创单机赛事（非官方原作赛事），奖励为游戏设计建议”。
- 参赛 8 队：`tango`（探戈）、`shura`（修罗门）、`demon`（恶魔之名）、`shen_dun`（神盾）、`hornet`（大黄蜂）、`wheel`（飞轮）、`wolf`（军狼）、`phantom`（魔法幻影）。
- 奖励：**3000 金币** + 解锁 `phantom`（魔法幻影闪闪队，已由世界冠军杯解锁时去重）/`phantom_wushi`（巫师）/`phantom_save`（魅影扑救，图鉴解锁）；`unlockCondition="完成世界冠军杯并领取奖励后开放（原创单机赛事）"`。
- 解锁门控（`StartEvent`）：`eventId == "elite_league" && !data.profile.completedEventIds.Contains("world_cup")` → 返回 false（需先完成世界冠军杯并领取奖励；仅完成新星杯/群星挑战杯/冠军联赛杯不够）。
- 赛程沿用 knockout8：QF1 探戈 vs 修罗门、QF2 恶魔之名 vs 神盾、QF3 大黄蜂 vs 飞轮、QF4 军狼 vs 魔法幻影 → 半决赛（探戈 vs 恶魔之名、大黄蜂 vs 军狼）→ 决赛（探戈 vs 大黄蜂）→ 冠军探戈（核心测试以主队全胜路径验证；实际结果由 `RecordResult` 回写决定）。

## 2. 新任务“精英联赛冠军”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `elite_champion` |
| title | 精英联赛冠军 |
| description | 完成精英联赛赛事 |
| condition | `completedEventIds contains elite_league` |
| rewardCoins | **1000**（游戏设计建议） |

- `RefreshQuests` 新增 `case "elite_champion": done = data.profile.completedEventIds.Contains("elite_league"); break;`；任务总数 10 → **11**；既有 10 项任务不变。

## 3. 赛事菜单 UI（`GGOApp.ShowEventMenu`）
- 新增按钮 **`PickElite`**（y=-320）：未解锁显示“精英联赛：完成世界冠军杯后开放”（灰显，点击提示“需先完成世界冠军杯并领取奖励”）；已解锁显示“切换：精英联赛（8 队）”（高亮），点击后 `selectedEventId="elite_league"` 并重建菜单。
- 布局下移：`State` y -322→-364；`PlayNext` -360→-402；`Start` hasNext ? -414 : -360 → **-456 : -402**；`Claim` -414→-456；`Back` 不变（面板 760；Claim 底部 -510，Back 顶部约 -702，无重叠）。
- `Start` 失败提示新增 `elite_league` 分支“需先完成世界冠军杯并领取奖励”；`Claim` 成功 Toast 新增“已领取：3000 金币 + 魔法幻影/巫师/魅影扑救解锁”。
- `GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickElite")`（写阶段 35/35 仍通过）。

## 4. 任务列表 UI 适配 11 项（`GGOApp.ShowQuestMenu`）
- 11 项任务按起始 y=-104、行距 62 排列（面板保持 860）：第 11 项标题 -724、描述 -752（底部约 -776）；返回按钮顶部约 -790，不再重叠。
- 截图 `artifacts/unity-champions-shots/15-quests-9.png`（V0.7.30 构建，此时精英联赛尚未完成）：信息“已完成 7/11 · 金币 6850”，11 项任务全部显示（含“精英联赛冠军 ○ 未完成 · 完成精英联赛赛事 · 奖励 1000 金币”），返回按钮无遮挡。

## 5. 核心测试（新增 `V093EliteLeagueTests`，15 项）
| 检查 | 结果 |
|---|---|
| 赛事配置：精英联赛 8 队淘汰赛（原创单机赛事）/奖励 3000 金币 + 魔法幻影·巫师·魅影扑救/解锁条件（n=8 coins=3000） | PASS |
| 任务配置：elite_champion（完成 elite_league，奖励 1000 金币；任务总数 11） | PASS |
| 解锁条件：新存档不能直接开始精英联赛 | PASS |
| 解锁条件：完成新星杯/群星挑战杯/冠军联赛杯仍不能开始精英联赛（需先完成世界冠军杯并领取奖励） | PASS |
| 完成世界冠军杯后开始精英联赛：activeEvent=elite_league、QuarterFinal、4 场四分之一决赛 | PASS |
| 精英联赛赛程：QF1 探戈 vs 修罗门、QF2 恶魔之名 vs 神盾、QF3 大黄蜂 vs 飞轮、QF4 军狼 vs 魔法幻影 | PASS |
| QF1 回写：fixtures[0] 2:0 played、stage 仍 QuarterFinal、下一场为 QF2（next=1） | PASS |
| 四分之一决赛全部完成→Semifinal（6 场）：SF1 探戈 vs 恶魔之名、SF2 大黄蜂 vs 军狼 | PASS |
| 半决赛完成→Final（7 场）：探戈 vs 大黄蜂 | PASS |
| 决赛完成：stage=Completed、champion=tango、fixtures=7 | PASS |
| 冠军奖励：3000 金币 + 魔法幻影/巫师/魅影扑救解锁，完成记录写入（coins 2100→5100） | PASS |
| 奖励不可重复领取（coins=5100） | PASS |
| 新任务：精英联赛冠军（完成 elite_league，奖励 1000 金币，只发一次；newly=elite_champion coins=6100 again=0） | PASS |
| 进度持久化：冠军/7 场记录/奖励/解锁/任务随存档恢复 | PASS |
| 旧存档兼容：仅记录 completedEventIds 含 world_cup 的存档可开始精英联赛 | PASS |
- 核心合计 **424 / 424 PASS**（`artifacts/unity-tests-v0730.log`；原 409 项全部通过 + 新增 15 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests`/`V092WorldRoadTests` 中任务总数断言由 10 更新为 11；`V090WorldCupTests` 赛事总数断言 `>=4` 更新为 `>=5`）。

## 6. 运行时演示扩展（`-championsdemo`，V0.7.30 构建）
在 V0.7.28 的 46 步基础上新增第 8b4 步（完成世界冠军杯并领取奖励后，真实点击 Events → 检查 PickElite 解锁标签 → Back）：
- `elite_league_unlocked_button => ok :: open=True label=切换：精英联赛（8 队）`
- 总 **47 / 47 ok**（`artifacts/unity-v0730-championsdemo.log`、`unity-player-championsdemo-v0730.log`；截图 20 张 `artifacts/unity-champions-shots/`；目视 `15b-elite-league.png`：赛事模式面板五个切换按钮（群星挑战杯/新星杯/冠军联赛杯/世界冠军杯/精英联赛）纵向排列无重叠，“当前进度：Completed · 第 4 轮 · 冠军 tango”，按钮“继续赛事（查看进度）”，返回主菜单无遮挡）。
- 说明：`quest_champions_champion_via_ui` 现显示 `completedQuests=5/11`；`quest_world_champion_via_ui` 7/11；`quest_champions_road_done_via_ui` 9/11；`quest_world_road_done_via_ui` 10/11（精英联赛尚未完成，故 elite_champion 未完成）。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0730-championsdemo.log`。

## 7. 构建与全量运行时回归（V0.7.30，71,217,052 bytes，0 errors，bundleVersion 0.7.30）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **47 / 47 ok**（含精英联赛解锁按钮检查） | `artifacts/unity-v0730-championsdemo.log`、`unity-player-championsdemo-v0730.log`、`artifacts/unity-champions-shots/`（20 张） |
| `-autodemo -half=30` | 首跑 **14 ok + 1 fail**（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）；复跑 **15/15 ok**（2:0；shots 14/5、passes 34/37、saves 3/5、skills 17/5、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 2） | `artifacts/unity-player-autodemo-v0730.log`、`unity-player-autodemo-v0730b.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0730.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，29s） | `artifacts/unity-player-control-v0730.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0730.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0730.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0730.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0730.log`、`-read-v0730.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0730.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0730-combodropdemo.log`、`unity-player-combodropdemo-v0730.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0730-combodemo.log`、`unity-player-combodemo-v0730.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0730-learnedsdemo.log`、`unity-player-learnedsdemo-v0730.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.30**；赛事菜单检查含 `PickElite` | `artifacts/unity-uiflow-write-v0730.log`、`unity-uiflow-read-v0730.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 8. 局限
- 「精英联赛」为**原创单机赛事（非官方原作赛事）**；参赛队/奖励/解锁/任务奖励数值为游戏设计建议；未编造原作资料。
- 运行时 UI 验证覆盖：赛事菜单 `PickElite` 解锁标签（“切换：精英联赛（8 队）”）与五按钮布局；**未在运行时点击 PickElite → Start → PlayNext → Claim 完成精英联赛 UI 全流程**（赛程/奖励/解锁/任务/持久化由核心 15 项测试覆盖；运行时只验证解锁按钮）。
- 任务列表 11 项布局仅通过 `15-quests-9.png` 截图目视检查；未做真人视觉验收/多分辨率对比。
- `-autodemo` 首跑出现 1 次 `manual_fire_shot_cast` 时机失败（动作硬直中），复跑 15/15 通过；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.29 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
