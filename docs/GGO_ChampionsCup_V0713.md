# V0.7.13 阶段5 内容扩展：第三项原创单机赛事“冠军联赛杯”（8 队淘汰赛）

> 状态：候选实现。**原创单机赛事（非官方原作赛事）**；奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值，仅新增赛事定义、解锁门控、赛事菜单入口与核心测试。

## 1. 赛事定义（`GGOEventSystem.BuildEvents`）
| 字段 | 值 |
|---|---|
| eventId | `champions_cup` |
| name | 冠军联赛杯 |
| description | 八支球队单场淘汰赛：四分之一决赛→半决赛→决赛。完成群星挑战杯后开放；原创单机赛事（非官方原作赛事），奖励为游戏设计建议。 |
| format | `knockout8`（复用既有 8 队淘汰赛状态机：QuarterFinal→Semifinal→Final→Completed，7 场） |
| teamIds（8 队） | tango、demon、shen_dun、hornet、wheel、wolf、yiqing、flying_bird |
| rewardCoins | **1200**（游戏设计建议） |
| rewardTeamId / rewardPlayerId / rewardSkillId | `demon` / `demon_heidi`（黑帝）/ `demon_dragon_shot`（鬼龙卷射球） |
| unlockCondition | 完成群星挑战杯并领取奖励后开放 |

- 解锁门控（`StartEvent`）：`eventId == "champions_cup" && !data.profile.completedEventIds.Contains("challenge_cup")` → 返回 false。`completedEventIds` 在 `ClaimRewards` 时写入，因此必须**完成群星挑战杯并领取奖励**后才开放（仅完成新星杯不够）。
- 赛程（`StartEvent` 生成 4 场 1/4 决赛）：探戈 vs 恶魔之名、神盾 vs 大黄蜂、飞轮 vs 军狼、一清 vs 飞鸟；胜者按既有 `Advance` 规则进入半决赛（2 场）→决赛（1 场）→冠军；平局不产生胜者/不推进；已赛场次不可重复记录；奖励不可重复领取。
- 奖励：`ClaimRewards` 增加 1200 金币、把 `demon`/`demon_heidi`/`demon_dragon_shot` 写入解锁列表、把 `champions_cup` 写入 `completedEventIds`；`rewardsClaimed=true` 防重复。

## 2. 赛事菜单 UI（`GGOApp.ShowEventMenu`）
- 新增按钮 **`PickChampions`**（位于 `PickRookie` 下方 y=-244）：未解锁时显示“冠军联赛杯：完成群星挑战杯后开放”（灰显，点击提示“需先完成群星挑战杯并领取奖励”）；已解锁时显示“切换：冠军联赛杯（8 队）”（高亮），点击后 `selectedEventId="champions_cup"` 并重建赛事菜单。
- 为容纳第三个入口，`State` 文本 y -250→-296、`PlayNext` y -292→-338、`Start` y（有下一场时 -352→-398，否则 -292→-338）、`Claim` y -352→-398；`Back` 不变。
- `Start` 失败提示新增冠军联赛杯分支“需先完成群星挑战杯并领取奖励”；`Claim` 成功提示新增“已领取：1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁”。
- `GGOAppUiFlow` 赛事菜单检查新增 `UiActive("PickChampions")`（写阶段 35/35 仍通过）。

## 3. 核心测试（新增 `V086ChampionsCupTests`，12 项）
| 检查 | 结果 |
|---|---|
| 赛事配置：冠军联赛杯 8 队淘汰赛（原创单机赛事）/奖励 1200 金币 + 恶魔之名·黑帝·鬼龙卷射球/解锁条件；8 队 id 均存在、`demon_heidi` 卡与 `demon_dragon_shot` 技能存在 | PASS |
| 新存档不能直接开始冠军联赛杯 | PASS |
| 仅完成并领取新星杯仍不能开始冠军联赛杯（activeEvent 仍为已完成的 rookie_cup） | PASS |
| 完成并领取群星挑战杯后开始冠军联赛杯：生成 4 场 1/4 决赛（探戈vs恶魔之名、神盾vs大黄蜂、飞轮vs军狼、一清vs飞鸟）并写入档案 | PASS |
| 四场 1/4 决赛完成→半决赛 2 场生成（探戈vs神盾、飞轮vs飞鸟） | PASS |
| 已赛场次不可重复记录（比分不变） | PASS |
| 半决赛完成→决赛生成（探戈vs飞轮，第 7 场） | PASS |
| 决赛结果→冠军/完成（探戈 2:1 飞轮，round=4） | PASS |
| 冠军奖励：1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁，完成记录写入（coins 1300→2500） | PASS |
| 奖励不可重复领取（金币不二次增加） | PASS |
| 赛事进度持久化：冠军联赛杯冠军/7 场记录/奖励/解锁随存档恢复 | PASS |
| 自动回写：不匹配当前场次的球队组合被拒绝；探戈 2:0 恶魔之名写入第 1 场 | PASS |
- 核心合计 **364 / 364 PASS**（`artifacts/unity-tests-v0713b.log`；原 352 项全部通过 + 新增 12 项）。

## 4. 构建与运行时回归（V0.7.13，71,180,188 bytes，0 errors，bundleVersion 0.7.13）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-autodemo -half=30` | **15/15 ok**（5:1；shots 12/6、passes 25/22、saves 0/3、skills 17/9、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 6） | `artifacts/unity-player-autodemo-v0713.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0713.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 8 ok + 1 `retry:out_of_range`（主动抢断距离窗口抖动，非失败）；复跑 **9/9**（无 retry） | `artifacts/unity-player-control-v0713.log`、`unity-player-control-v0713b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0713.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0713.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0713.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0713.log`、`-read-v0713.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0713.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0713-combodropdemo.log`、`unity-player-combodropdemo-v0713.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0713-combodemo.log`、`unity-player-combodemo-v0713.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0713-learnedsdemo.log`、`unity-player-learnedsdemo-v0713.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.13**；赛事菜单检查含 `PickChampions` | `artifacts/unity-uiflow-write-v0713.log`、`unity-uiflow-read-v0713.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入） | 实测 |

## 5. 局限
- 冠军联赛杯为**原创单机赛事**（非官方原作赛事），名称/参赛队/奖励数值均为游戏设计建议；未编造原作赛事资料。
- 本轮运行时验证覆盖：核心 12 项赛事状态机/门控/奖励/持久化/自动回写测试 + `-uiflowdemo` 赛事菜单按钮存在性（`PickChampions`）；**尚未做冠军联赛杯的运行时 UI 全流程演示**（点击 PickChampions→Start→PlayNext→真实比赛→终场回写→Claim 的端到端运行时路径），列为下一轮候选。
- 赛事奖励的 `unlockedTeamIds/unlockedPlayerIds/unlockedSkillIds` 为档案解锁记录；15 队默认均可选，奖励的“解锁”更多是收集/记录意义（与既有新星杯/群星挑战杯一致）。
- 未新增冠军联赛杯专属任务/剧情节点；现有 6 任务/两条原创支线不变。
