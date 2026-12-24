# V0.7.14 阶段5 运行时演示：冠军联赛杯 UI 全流程（-championsdemo）

> 背景：V0.7.13 新增第三项原创单机赛事“冠军联赛杯”并通过核心 12 项测试 + UiFlow 按钮存在性检查，但尚未做运行时 UI 全流程演示。本轮新增 `-championsdemo`（`GGOAppChampionsDemo.cs`），在真实 Windows 构建中点击真实 UI 按钮验证：锁定态 → 解锁 → 选择 → 开始 → PlayNext 真实比赛 → 终场回写 → 完成 → Claim 领奖 → 用户存档未被污染。**未改玩法/数值/核心规则。**

## 1. 演示方法（如实）
- **存档隔离**：演示开始时把 `GGOSaveSystem.RootOverride` 设为 `Application.persistentDataPath` 下的临时子目录 `champions_demo_<guid>`（可写；与用户 `slot1` 隔离），结束时恢复 `RootOverride` 并删除临时目录。
- **真实 UI 路径**：`ClickUi("Events")` → 检查 `PickChampions` 锁定态（标签“冠军联赛杯：完成群星挑战杯后开放”，点击只提示、`selectedEventId` 仍为 `rookie_cup`）→ `Back`；在临时存档上用核心 API 准备前置进度（完成并领取新星杯 + 群星挑战杯）→ 再次 `Events` → `PickChampions` 已解锁（标签“切换：冠军联赛杯（8 队）”）→ 点击选中（`selectedEventId=champions_cup`）→ `Start` 开始赛事 → `PlayNext` 启动真实比赛（探戈 vs 恶魔之名，2×30s）→ 终场报告 → 回到主菜单 `Events` → `Claim` 领取奖励。
- **第一场 1/4 决赛**：由真实 `PlayNext` 启动真实比赛（`engine.Stage=Playing`，`tango vs demon`，`half=30`）；为演示确定性，开局后调用 `DebugSetScore(2,0)` + `DebugHoldAll(true)`，`Time.timeScale=0` 手动推进到半场 → `StartSecondHalf()` → 全场；终场由真实 `Update` 流程执行 `RecordActiveProfileResult/RecordActiveEventResult/...` 并显示报告。**比分为演示设定，非 AI 实战结果**（如实标注）。
- **其余 6 场**：用 `GGOEventSystem.RecordResult` 核心 API 在临时存档上完成（神盾>大黄蜂、飞轮>军狼、飞鸟>一清、探戈>神盾、飞轮>飞鸟、探戈>飞轮），使赛事到达 Completed/冠军探戈；随后 `Claim` 仍通过真实 UI 按钮点击。**属混合路径（第一场真实 UI+引擎，其余核心 API）**，不是 7 场全部真人/运行时逐场点击。

## 2. 实测结果（V0.7.14 构建，71,187,868 bytes，0 errors，bundleVersion 0.7.14）
日志：`artifacts/unity-v0714-championsdemo.log`、`artifacts/unity-player-championsdemo-v0714.log`；截图：`artifacts/unity-champions-shots/`（5 张）。

| 步骤 | 结果 | 详情 |
|---|---|---|
| `temp_save_created` | ok | 临时根目录 `…/GGO 超智能足球\champions_demo_<guid>`，save=True |
| `events_menu_locked_button` | ok | 真实点击 Events 打开赛事菜单；`PickChampions` 存在，标签“冠军联赛杯：完成群星挑战杯后开放”（锁定态按钮可点但回调只提示） |
| `locked_click_blocked` | ok | 点击锁定按钮后 `selectedEventId=rookie_cup`，菜单仍在 |
| `prereq_prepared` | ok | 临时存档完成并领取 rookie_cup + challenge_cup；completed=rookie_cup,challenge_cup；coins=1300 |
| `events_menu_unlocked_button` | ok | 再次打开赛事菜单；`PickChampions` 标签“切换：冠军联赛杯（8 队）” |
| `pick_champions_selected` | ok | 点击后 `selectedEventId=champions_cup`，菜单重建 |
| `start_event_via_ui` | ok | 点击 Start 后临时存档 `activeEvent.eventId=champions_cup`、stage=QuarterFinal、fixtures=4 |
| `play_next_real_match` | ok | 点击 PlayNext 启动真实比赛：`tango vs demon`、stage=Playing、half=30 |
| `match_fulltime_report` | ok | 手动推进到 FullTime，`reportShown=True`，比分 2:0（DebugSetScore 设定） |
| `event_result_recorded_on_fulltime` | ok | 终场回写：fixture[0] played=True、2:0、stage=QuarterFinal、fixtures=4（仅第 1 场已赛，需四场全赛完才生成半决赛） |
| `bracket_completed_core_api` | ok | 其余 6 场核心 API 完成：stage=Completed、champion=tango、fixtures=7 |
| `claim_rewards_via_ui` | ok | 回到主菜单→Events→`Claim` 按钮可见→点击领取：coins 2200→3400（+1200）、rewardsClaimed=True、completed=rookie_cup,challenge_cup,champions_cup（解锁 demon/demon_heidi/demon_dragon_shot 校验通过） |
| `user_slot1_untouched` | ok | 恢复 RootOverride 后读取用户真实 slot1：player=领队、matches=0、coins=100（未被写入） |
| `champions_demo_complete` | ok | done |

- 截图目视（`02-events-unlocked.png`）：赛事菜单标题“赛事模式 · 冠军联赛杯”，三个切换按钮（群星挑战杯/新星杯/冠军联赛杯）纵向排列无重叠，下方“尚未开始赛事”与“开始冠军联赛杯”按钮布局正常；描述/参赛队文本正常显示。
- 临时目录 `champions_demo_*` 在演示结束时已删除（实测无残留）。

## 3. V0.7.14 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **14 / 14 ok**（见上） | `artifacts/unity-v0714-championsdemo.log`、`unity-player-championsdemo-v0714.log`、`artifacts/unity-champions-shots/` |
| `-autodemo -half=30` | **15/15 ok**（5:0；shots 18/0、passes 53/73、saves 0/6、skills 20/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5） | `artifacts/unity-player-autodemo-v0714.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0714.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 8 ok + 1 `retry:持球时无法主动抢断`（时机抖动，非失败）；复跑 **9/9**（无 retry） | `artifacts/unity-player-control-v0714.log`、`unity-player-control-v0714b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0714.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0714.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0714.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0714.log`、`-read-v0714.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0714.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0714-combodropdemo.log`、`unity-player-combodropdemo-v0714.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0714-combodemo.log`、`unity-player-combodemo-v0714.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0714-learnedsdemo.log`、`unity-player-learnedsdemo-v0714.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.14**；赛事菜单检查含 `PickChampions` | `artifacts/unity-uiflow-write-v0714.log`、`unity-uiflow-read-v0714.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入） | 实测 |

- 核心测试：本轮未改核心逻辑（沿用 V0.7.13 的 **364/364 PASS**，`artifacts/unity-tests-v0713b.log`）。

## 4. 局限
- 第一场 1/4 决赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果）；其余 6 场用核心 API `RecordResult` 完成，不是 7 场全部运行时逐场点击。
- 真实 UI 点击覆盖：Events、PickChampions（锁定/解锁/选中）、Start、PlayNext、Claim、Back；未在运行时点击锁定态提示 Toast 的文本断言（仅验证 selectedEventId 未变）。
- 临时存档根目录位于 `Application.persistentDataPath/champions_demo_<guid>`（演示结束删除）；未测试 `%TEMP%` 路径（该路径在本机 Save 时被拒绝，故改用 persistentDataPath 子目录）。
- 未新增冠军联赛杯专属任务/剧情节点；其余局限同 V0.7.13 报告。
