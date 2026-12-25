# V0.7.40 阶段5 内容扩展：第六项原创单机赛事「巅峰联赛」（8 队 knockout8）+ 任务“巅峰联赛冠军”（+1200 金币）+ 18 任务列表布局 + 完整运行时 UI 流程

> 状态：候选实现。**原创单机赛事（非官方原作赛事）**；奖励/解锁/任务奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 第六项原创单机赛事「巅峰联赛」（`GGOEventSystem`）
- 新 `GGOEventDef`：`eventId="peak_league"`、`name="巅峰联赛"`、`format="knockout8"`、`teamIds = tango/shura/demon/shen_dun/hornet/wheel/wolf/phantom`（8 队）、`rewardCoins=4000`、`rewardTeamId="phantom"`、`rewardPlayerId="phantom_wushi"`、`rewardSkillId="phantom_save"`、`unlockCondition="完成精英联赛并领取奖励后开放（原创单机赛事）"`；`description` 标注“原创单机赛事（非官方原作赛事），奖励为游戏设计建议”。
- 解锁门控（`StartEvent`）：`eventId == "peak_league" && !data.profile.completedEventIds.Contains("elite_league")` → 返回 false（需先完成精英联赛并领取奖励；仅完成前四项赛事不够）。
- 赛程（沿用 knockout8 数据驱动）：QF1 探戈 vs 修罗门、QF2 恶魔之名 vs 神盾、QF3 大黄蜂 vs 飞轮、QF4 军狼 vs 魔法幻影；半决赛 SF1 探戈 vs 恶魔之名、SF2 大黄蜂 vs 军狼；决赛 探戈 vs 大黄蜂（以 2:0/1:0 等测试比分推进）。

## 2. 新任务“巅峰联赛冠军”（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `peak_champion` |
| title | 巅峰联赛冠军 |
| description | 完成巅峰联赛赛事 |
| condition | `completedEventIds contains peak_league` |
| rewardCoins | **1200**（游戏设计建议） |

- `RefreshQuests` 新增 `case "peak_champion": done = data.profile.completedEventIds.Contains("peak_league"); break;`；任务总数 17 → **18**；既有 17 项任务不变。
- 说明：`all_events_master`“全赛事制霸”的前置条件仍为原五项赛事（rookie_cup/challenge_cup/champions_cup/world_cup/elite_league，不含 peak_league）；`all_quests_master`“全任务达成”的前置条件仍为原 14 项任务（不含 peak_champion）。因此完成精英联赛时仍结算 elite_champion +1000 与 all_events_master +1500；完成巅峰联赛并领取奖励后结算 peak_champion +1200。

## 3. 赛事菜单 UI（`GGOApp.ShowEventMenu`）
- 新增按钮 **`PickPeakLeague`**（y=-362）：未解锁显示“巅峰联赛：完成精英联赛后开放”（灰显，点击提示“需先完成精英联赛并领取奖励”）；已解锁显示“切换：巅峰联赛（8 队）”（高亮），点击后 `selectedEventId="peak_league"` 并重建菜单。
- 面板高度 760 → **800**；`State` y -364→-406；`PlayNext` -402→-444；`Start` `hasNext ? -456 : -402` → `hasNext ? -498 : -444`；`Claim` -456→-498；`Back` 不变。
- `Start` 失败提示新增 `peak_league` → “需先完成精英联赛并领取奖励”；`Claim` 成功提示新增 `peak_league` → “已领取：4000 金币 + 魔法幻影/巫师/魅影扑救解锁”。
- `GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickPeakLeague")`（写阶段 35/35 仍通过）。

## 4. 任务列表 UI 适配 18 项（`GGOApp.ShowQuestMenu`）
- 面板保持 900；18 项任务按起始 y=-62、行距 42 排列：第 18 项标题 -776、描述 -804（底部约 -828）；返回按钮高度 46→42（顶部约 -834），留约 6px 间距。
- 截图 `artifacts/unity-champions-shots/36-quests-18.png`（V0.7.40 构建，巅峰联赛领取后）：信息“已完成 10/18 · 金币 17550”，18 项任务全部显示（含“巅峰联赛冠军 ✓ 已完成 · 完成巅峰联赛赛事 · 奖励 1200 金币”），返回按钮无遮挡。

## 5. 核心测试（新增 `V100PeakLeagueTests`，15 项）
| 检查 | 结果 |
|---|---|
| 赛事配置：巅峰联赛 8 队淘汰赛（原创单机赛事）/奖励 4000 金币 + 魔法幻影·巫师·魅影扑救/解锁条件（events=6 def=巅峰联赛） | PASS |
| 任务配置：peak_champion（完成 peak_league，奖励 1200 金币；任务总数 18） | PASS |
| 解锁条件：新存档不能直接开始巅峰联赛 | PASS |
| 解锁条件：完成新星杯/群星挑战杯/冠军联赛杯/世界冠军杯仍不能开始巅峰联赛（需先完成精英联赛并领取奖励） | PASS |
| 完成精英联赛后开始巅峰联赛：activeEvent=peak_league、QuarterFinal、4 场四分之一决赛 | PASS |
| 巅峰联赛赛程：QF1 探戈 vs 修罗门、QF2 恶魔之名 vs 神盾、QF3 大黄蜂 vs 飞轮、QF4 军狼 vs 魔法幻影 | PASS |
| QF1 回写：fixtures[0] 2:0 played、stage 仍 QuarterFinal、下一场为 QF2 | PASS |
| 四分之一决赛全部完成→Semifinal（6 场）：SF1 探戈 vs 恶魔之名、SF2 大黄蜂 vs 军狼 | PASS |
| 半决赛完成→Final（7 场）：探戈 vs 大黄蜂 | PASS |
| 决赛完成：stage=Completed、champion=tango、fixtures=7 | PASS |
| 冠军奖励：4000 金币 + 魔法幻影/巫师/魅影扑救解锁，完成记录写入（coins 4600→8600） | PASS |
| 奖励不可重复领取（coins=8600） | PASS |
| 新任务：巅峰联赛冠军（完成 peak_league，奖励 1200 金币，只发一次；newly=peak_champion coins=9800 again=0；任务总数 18） | PASS |
| 进度持久化：冠军/7 场记录/奖励/解锁/任务随存档恢复 | PASS |
| 旧存档兼容：仅记录 completedEventIds 含 elite_league 的存档可开始巅峰联赛 | PASS |
- 核心合计 **499 / 499 PASS**（`artifacts/unity-tests-v0740.log`；原 484 项全部通过 + 新增 15 项；`V06ChallengeCupTests`/`V086ChampionsCupTests`/`V089ChampionsRoadTests`/`V090WorldCupTests`/`V091SkillListCacheTests`/`V092WorldRoadTests`/`V093EliteLeagueTests`/`V094LegendLeaderTests`/`V095AllEventsMasterTests`/`V096LegendRoadTests`/`V097AllQuestsMasterTests`/`V098PeakRoadTests`/`V099GloryRoadTests` 中任务总数断言由 17 更新为 18）。

## 6. 运行时演示扩展（`-championsdemo`，V0.7.40 构建）
在 V0.7.39 的 91 步基础上新增第 8b2 步（共 **100 步**）：完成精英联赛并领取奖励后，真实点击 Events → PickPeakLeague → Start → PlayNext 第一场（探戈 vs 修罗门 2:0）→ 终场回写 → 其余 6 场核心 API → Claim +4000 金币 → Quests 18/18：
- `peak_league_unlocked_button => ok :: open=True label=切换：巅峰联赛（8 队）`
- `peak_league_selected_via_ui => ok :: selected=peak_league startVisible=True`
- `start_peak_league_via_ui => ok :: event=peak_league stage=QuarterFinal n=4`
- `peak_league_play_next_real_match => ok :: tango vs shura stage=Playing half=30`
- `peak_league_match_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`
- `peak_league_result_recorded_on_fulltime => ok :: stage=QuarterFinal f0=2:0 played=True n=4`
- `peak_league_bracket_completed_core_api => ok :: stage=Completed champion=tango fixtures=7`
- `peak_league_claim_rewards_via_ui => ok :: claimVisible=True coins=12350->16350 claimed=True completed=rookie_cup,challenge_cup,champions_cup,world_cup,elite_league,peak_league`
- `quest_peak_champion_via_ui => ok :: open=True questUi=True coins=16350->17550 completedQuests=10/18 hasPeakChampionQuest=True`
- `user_slot1_untouched => ok :: player=领队 matches=0 coins=100`
- `champions_demo_complete => ok :: done`
- 实测：**100 / 100 ok**（`artifacts/unity-v0740-championsdemo.log`、`unity-player-championsdemo-v0740.log`；截图 42 张 `artifacts/unity-champions-shots/`）。
- 说明：第一场剧情/赛事比赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果），但比赛启动（PlayNext 按钮）、半场/全场推进、终场报告、`RecordResult` 回写、其余 6 场核心 API、Claim 与任务结算均为真实运行时流程。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0740-championsdemo.log`。
- 说明：因巅峰联赛在精英联赛之后插入，后续支线流程金币整体 +5200（如 `story_champions_04_finale_rewards` coins=19650->20450、`story_world_04_finale_rewards` 21150->23150、`story_legend_04_finale_rewards` 24050->27350、`story_peak_04_finale_rewards` 28450->30050、`story_glory_04_finale_rewards` 31350->33250）；所有相对断言通过，最终 completedQuests=18/18。

## 7. 构建与全量运行时回归（V0.7.40，71,249,308 bytes，0 errors，bundleVersion 0.7.40）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **100 / 100 ok**（含巅峰联赛完整 UI 流程） | `artifacts/unity-v0740-championsdemo.log`、`unity-player-championsdemo-v0740.log`、`artifacts/unity-champions-shots/`（42 张） |
| `-autodemo -half=30` | **15/15 ok**（5:0；shots 23/3、passes 38/48、saves 2/10、skills 18/4、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5） | `artifacts/unity-player-autodemo-v0740.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0740.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，16s） | `artifacts/unity-player-control-v0740.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0740.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0740.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0740.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0740.log`、`-read-v0740.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0740.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0740-combodropdemo.log`、`unity-player-combodropdemo-v0740.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.812m、maxVy 4.19m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0740-combodemo.log`、`unity-player-combodemo-v0740.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0740-learnedsdemo.log`、`unity-player-learnedsdemo-v0740.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.40**；赛事菜单检查含 `PickPeakLeague` | `artifacts/unity-uiflow-write-v0740.log`、`unity-uiflow-read-v0740.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 8. 局限
- 「巅峰联赛」为**原创单机赛事（非官方原作赛事）**；奖励/解锁/任务奖励数值为游戏设计建议；未编造原作资料。
- 运行时 UI 验证覆盖：Events 菜单 `PickPeakLeague` 解锁标签、点击选中 peak_league、Start 开始赛事、PlayNext 第一场真实比赛（探戈 vs 修罗门 2:0，DebugSetScore 演示设定）→ 终场回写 → 其余 6 场核心 API → Claim +4000 金币/解锁 → Quests 18/18；未做真人视觉验收/多分辨率对比。
- 任务列表 18 项布局仅通过 `36-quests-18.png` 截图目视检查（面板高度 900 填满 1600×900 画面高度；起始 -62、行距 42、返回按钮高度 42）。
- 其余局限同 V0.7.13–V0.7.39 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
