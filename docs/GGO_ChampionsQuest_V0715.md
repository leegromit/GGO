# V0.7.15 阶段5 内容扩展：冠军联赛杯任务“冠军联赛杯冠军”（+500 金币）与任务列表 UI 适配

> 状态：候选实现。**原创单机赛事配套任务（非官方原作任务）**；奖励数值为游戏设计建议（非官方）。本轮未改核心规则/技能数值。

## 1. 新任务定义（`GGOStorySystem.BuildQuests` / `RefreshQuests`）
| 字段 | 值 |
|---|---|
| questId | `champions_champion` |
| title | 冠军联赛杯冠军 |
| description | 完成冠军联赛杯赛事 |
| condition | `completedEventIds contains champions_cup` |
| rewardCoins | **500**（游戏设计建议） |

- `RefreshQuests` 新增 `case "champions_champion": done = data.profile.completedEventIds.Contains("champions_cup"); break;`；完成冠军联赛杯并领取赛事奖励后（`ClaimRewards` 把 `champions_cup` 写入 `completedEventIds`），打开任务列表/终场刷新时自动结算并发放 500 金币一次（`completedQuestIds` 去重）。
- 任务总数 6 → **7**；既有 6 项任务（首场胜利/进攻火力/新星杯冠军/探戈之约/群星挑战杯冠军/挑战之路）不变。

## 2. 任务列表 UI 适配（`GGOApp.ShowQuestMenu`）
- 7 个任务按 86px 行距从 y=-120 排列，第 7 项描述会到 -664；原面板高 700 时返回按钮（底部 24、高 46 → 顶部约 -630）会与第 7 项重叠。本轮将任务面板高度 **700 → 780**（标题/信息/行距/返回按钮位置不变），7 项与返回按钮不再重叠。
- 截图 `artifacts/unity-champions-shots/06-quests.png`（V0.7.15 构建 `-championsdemo -capture`）：标题“任务列表 / 成就”、信息“已完成 5/7 · 金币 3900”，7 项任务全部显示，最后一项“冠军联赛杯冠军 ✓ 已完成 · 完成冠军联赛杯赛事 · 奖励 500 金币”，返回主菜单按钮无遮挡。

## 3. 核心测试（V0.7.15）
- `V086ChampionsCupTests` 新增 1 项：**“V0.7.15 新任务：冠军联赛杯冠军（完成 champions_cup，奖励 500 金币，只发一次；任务总数 7）”** → PASS（`newly=champions_champion coins=3300->3800 again=0 total=7`）。
- 既有 `V06ChallengeCupTests` 中任务总数断言由 `Quests.Count == 6` 更新为 `== 7`（其余断言不变，仍通过）。
- 核心合计 **365 / 365 PASS**（`artifacts/unity-tests-v0715.log`；原 364 项全部通过 + 新增 1 项）。

## 4. 运行时演示扩展（`-championsdemo`，V0.7.15 构建）
在 V0.7.14 的 14 步基础上新增第 8b 步：Claim 领奖后 `Back` → 主菜单 → 真实点击 `Quests` → 任务列表应显示 7 个任务并结算“冠军联赛杯冠军”任务（+500 金币）。
- 实测（`artifacts/unity-v0715-championsdemo.log`、`artifacts/unity-player-championsdemo-v0715.log`；截图 6 张 `artifacts/unity-champions-shots/`）：**15 / 15 ok**
  - `quest_champions_champion_via_ui => ok :: open=True questUi=True coins=3400->3900 completedQuests=5/7 hasChampionsQuest=True`
  - 其余 14 步同 V0.7.14（临时存档隔离、锁定→解锁→选中→Start→PlayNext 真实比赛 tango vs demon→DebugSetScore(2,0) 推进到终场→真实终场回写 fixture[0] 2:0 played=True→其余 6 场核心 API 完成→Claim 真实点击 +1200 金币 2200→3400→用户真实 slot1 未被写入）。
- 说明：`LogChamp` 日志文件名仍为 `unity-v0714-championsdemo.log`（历史固定名）；本轮已复制为 `artifacts/unity-v0715-championsdemo.log` 作为 V0.7.15 证据。

## 5. 构建与全量运行时回归（V0.7.15，71,189,404 bytes，0 errors，bundleVersion 0.7.15）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **15 / 15 ok**（含新任务步骤） | `artifacts/unity-v0715-championsdemo.log`、`unity-player-championsdemo-v0715.log`、`artifacts/unity-champions-shots/`（6 张） |
| `-autodemo -half=30` | **15/15 ok**（4:0；shots 15/6、passes 20/20、saves 2/4、skills 15/8、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4） | `artifacts/unity-player-autodemo-v0715.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0715.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 8 ok + 1 `retry:主动抢断未成功，短暂动作僵直`（时机抖动，非失败）；复跑 **9/9**（无 retry，47s） | `artifacts/unity-player-control-v0715.log`、`unity-player-control-v0715c.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0715.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0715.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0715.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0715.log`、`-read-v0715.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0715.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0715-combodropdemo.log`、`unity-player-combodropdemo-v0715.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0715-combodemo.log`、`unity-player-combodemo-v0715.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0715-learnedsdemo.log`、`unity-player-learnedsdemo-v0715.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.15**；赛事菜单检查含 `PickChampions` | `artifacts/unity-uiflow-write-v0715.log`、`unity-uiflow-read-v0715.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 6. 局限
- 冠军联赛杯任务为**原创单机赛事配套任务**（非官方原作任务），奖励 500 金币为游戏设计建议。
- 任务结算时机：`RefreshQuests` 在打开任务列表/终场等既有调用点执行；Claim 领奖后不会立即弹出任务完成提示，需打开任务列表或下一场终场刷新（与既有任务一致）。
- 未新增冠军联赛杯专属剧情节点；两条原创支线（各 4 节点）不变。
- 其余局限同 V0.7.13/V0.7.14 报告（第一场比分为 DebugSetScore 演示设定、其余 6 场核心 API 完成、未做真人桌面验收）。
