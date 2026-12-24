# V0.7.10 阶段6 启动/首帧耗时定位（GGO_STARTUP 日志）+ 全量运行时回归

> 背景：V0.7.9 稳态指标显示对局中稳态平均帧时间≈16.7–17.0ms，但启动/首帧仍有约 3.5s 长帧（hitches）。本轮只加**启动耗时定位日志**（不改变任何行为/数值），拆解首帧 3.5s 的构成，为后续优化提供依据；并在 V0.7.10 构建上完成全量运行时回归。

## 1. 代码改动（仅日志）
- `GGOApp.Awake`：记录 `awakeStartRealtime`（引擎初始化到 Awake 开始的实时时间）与 `awakeEndRealtime`，输出 `GGO_STARTUP awakeStartRealtimeMs=… awakeEndRealtimeMs=… awakeDurationMs=…`；并用 `Stopwatch` 分阶段输出 `GGO_STARTUP_PHASE <阶段> ms=…`：`uiKit`（GGOUiKit.Init）、`dbLoadIndexSnapshot`（Resources.Load + BuildIndex + Snapshot）、`loadGrowth`、`buildCanvas`、`buildView`（GGOView.Build：环境/球场/球门/战箱/球/池等）、`loadSlot1Audio`、`ensureMusic`、`buildSetup`、`showMainMenu`。
- `GGOApp.Update` 首帧：输出 `GGO_STARTUP firstUpdateRealtimeMs=… firstFrameDeltaMs=…`（只打印一次，`startupLogged` 标志）。
- 版本：bundleVersion **0.7.10**；Windows 构建 **71,177,628 bytes，0 errors**（`artifacts/unity-buildwin-v0710b.log`）。
- 核心测试：本轮未改核心逻辑（沿用 V0.7.9 的 **352/352 PASS**，`artifacts/unity-tests-v079b.log`）。

## 2. 启动耗时拆解（V0.7.10 构建，1600×900，本机）
| 阶段 | 正常启动（`unity-player-normalstart-v0710.log`） | `-perfdemo`（`unity-player-perfdemo-v0710.log`） | `-camerademo`（`unity-player-camerademo-v0710.log`） |
|---|---|---|---|
| 引擎初始化 → Awake 开始（`awakeStartRealtimeMs`） | **2012 ms** | 2008 ms | 2009 ms |
| `uiKit`（GGOUiKit.Init） | 38 ms | 38 ms | 36 ms |
| `dbLoadIndexSnapshot`（Resources.Load + BuildIndex + Snapshot） | 8 ms | 8 ms | 8 ms |
| `loadGrowth` | 14 ms | 15 ms | 15 ms |
| `buildCanvas` | 5 ms | 5 ms | 6 ms |
| **`buildView`（GGOView.Build）** | **823 ms** | **821 ms** | **822 ms** |
| `loadSlot1Audio` | 3 ms | 3 ms | 4 ms |
| `ensureMusic` | 14 ms | 14 ms | 13 ms |
| `buildSetup` | 54 ms | 54 ms | 51 ms |
| `showMainMenu` | 2 ms | 1 ms | 1 ms |
| **Awake 自身合计（`awakeDurationMs`）** | **967 ms** | **968 ms** | **962 ms** |
| Awake 结束 → 首次 Update（差值） | 511 ms | 511 ms | 510 ms |
| **首次 Update 实时时间（`firstUpdateRealtimeMs`）** | **3490 ms** | **3487 ms** | **3481 ms** |
| **首帧 delta（`firstFrameDeltaMs`，即监控 maxMs）** | **3481 ms** | **3478 ms** | **3473 ms** |

## 3. 解读（如实）
- 首帧约 **3.48s** 的构成：**引擎初始化（Awake 之前）≈2.01s（约 58%）** + **我们 Awake 自身 ≈0.97s（约 28%）** + Awake 结束到首次 Update ≈0.51s（约 15%，引擎场景启动/首帧渲染准备）。
- 我们 Awake 的 0.97s 中，**`buildView`（GGOView.Build：环境/球场/球门/战箱/球/池等）≈0.82s，占 Awake 的 85%、占首帧的约 24%**；其余阶段合计约 0.15s（uiKit 38ms、buildSetup 54ms、ensureMusic 14ms、loadGrowth 14ms、db 8ms、canvas 5ms、save 3ms、menu 2ms）。
- 因此：**即使把 Awake 全部优化掉，首帧也只能从 3.48s 降到约 2.5s**（引擎初始化 2.0s + 场景启动 0.5s 不可由本脚本消除）；最有价值的可优化项是 `buildView`（约 0.82s），例如延迟到进入部署/比赛时再构建、或分帧/异步构建；本轮**未实施**该重构（涉及主菜单/部署预览/比赛视图的生命周期，需单独验证），列为下一轮优先项。
- 正常启动（无演示参数）9 秒后进程存活、主菜单正常、日志无异常；`GGO_STARTUP` 日志仅在启动时打印一次，不影响稳态性能。

## 4. V0.7.10 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-autodemo -half=30` | **15/15 ok**（3:1；shots 15/8、passes 23/28、saves 2/6、skills 19/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4） | `artifacts/unity-player-autodemo-v0710.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0710.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry） | `artifacts/unity-player-control-v0710.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0710.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0710.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0710.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0710.log`、`-read-v0710.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0710.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0710-combodropdemo.log`、`unity-player-combodropdemo-v0710.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0710-combodemo.log`、`unity-player-combodemo-v0710.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0710-learnedsdemo.log`、`unity-player-learnedsdemo-v0710.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.10** | `artifacts/unity-uiflow-write-v0710.log`、`unity-uiflow-read-v0710.log` |
| 性能（V0.7.10 构建） | `-perfdemo` 3 场 avgMs 16.76/16.71/16.68、steadyAvgMs **16.91/16.83/16.79**、steadyMaxMs 84.76、steadySamples 771/1397/2016、hitches 1/1/1、gcDelta 34/64/96、peakMem 11.5/16.4/16.5MB；`-camerademo` avgMs 25.16、maxMs 3473.01、samples 423、**steadyAvgMs 16.99**、steadyMaxMs 86.27、steadySamples 422、hitches 1、gcDelta 17、peakMem 11.5MB；均 complete ok | `artifacts/unity-perf-smoke-v0710.log`、`unity-camera-smoke-v0710.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入） | 实测 |

## 5. 局限
- 启动耗时为本机单次测量（正常启动/perfdemo/camerademo 各一次），未做多次统计/多硬件对比；阶段耗时由 `Stopwatch` 在 Awake 内顺序测量，未包含 GC 停顿的单独归因。
- `buildView` 优化（延迟/分帧构建）本轮未实施，仅定位；引擎初始化约 2.0s 与场景启动约 0.5s 不在本脚本控制内。
- 稳态指标阈值 100ms 为经验值；对局中稳态最大帧 84–97ms 偶发尖峰未进一步剔除。
