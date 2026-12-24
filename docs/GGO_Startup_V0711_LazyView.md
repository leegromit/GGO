# V0.7.11 阶段6 启动优化：3D 视图延迟构建（EnsureView）——主菜单首帧 3.48s → 2.63–2.82s

> 背景：V0.7.10 启动拆解显示首帧≈3.48s = 引擎初始化≈2.01s + Awake≈0.97s（其中 `GGOView.Build`≈0.82s）+ 场景启动≈0.51s。本轮把 3D 视图构建从 Awake 延迟到**首次进入部署/比赛**时按需执行（`EnsureView`），让正常启动先显示主菜单，不再在首帧承担 `GGOView.Build` 的 ≈0.82s。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.11）
- `GGOApp.cs`：
  - `buildView()` 改为调用新的 `EnsureView()`；`EnsureView()` 在 `view == null` 时创建 `GGOView` 并执行 `view.Build(db)`（设置 `HighFx`、`OnEventForApp`），已构建则直接返回。
  - `Awake`：不再无条件调用 `buildView()`/`BuildSetup()`；新增 `demoLike` 判定（`demoMode/headlessSmoke/featureDemo/controlDemo/teamDemo/nameDemo/e2eDemo/perfDemo/cameraDemo/longPerfDemo/longPerfDemo90/curveDropDemo/comboDemo/learnedsDemo/comboDropDemo/e2eRestartPhase`）——仅这些演示/自动化模式在 Awake 预构建部署 UI（含视图）；**正常启动与 `-uiflowdemo` 先只构建 UI 并显示主菜单**，点击入口后再 `RebuildSetup → BuildSetup → EnsureView`。启动日志新增 `GGO_STARTUP_PHASE buildViewDeferred` 与 `buildSetup … deferred=True/False`。
  - `StartMatch` 开头调用 `EnsureView()`（覆盖从赛事/剧情等入口直接开赛的情况）。
- `GGOAppSetup.cs`：`BuildSetup()` 开头调用 `EnsureView()`（进入部署时按需构建视图）。
- 版本：bundleVersion **0.7.11**；Windows 构建 **71,178,140 bytes，0 errors**（`artifacts/unity-buildwin-v0711b.log`）。核心未改逻辑，沿用 V0.7.9 **352/352 PASS**（`artifacts/unity-tests-v079b.log`）。

## 2. 实测对比（真实 Windows 构建，1600×900，本机）
| 场景 | 版本 | awakeStartRealtimeMs（引擎初始化） | awakeDurationMs（Awake 自身） | firstUpdateRealtimeMs | firstFrameDeltaMs（首帧/maxMs） | 说明 |
|---|---|---|---|---|---|---|
| 正常启动（无演示参数） | V0.7.10 基线 | 2012 | **967**（buildView 823 + buildSetup 54 + 其余 90） | 3490 | **3481** | `unity-player-normalstart-v0710.log` |
| 正常启动（无演示参数） | **V0.7.11** | 2018 | **290**（uiKit 194、db 13、loadGrowth 19、buildCanvas 8、buildViewDeferred 0、loadSlot1Audio 2、ensureMusic 17、buildSetup 0 deferred=True、showMainMenu 29） | **2827** | **2817** | `unity-player-normalstart-v0711.log`；9s 后进程存活、主菜单正常、无异常 |
| `-uiflowdemo`（真实点击主菜单入口，验证延迟路径） | **V0.7.11** | 2011 | **112** | **2635** | **2628** | `unity-player-uiflow-write-v0711.log`：`buildSetup ms=0 deferred=True`；随后点击 NewGame → RebuildSetup → EnsureView 构建视图，全流程 **35/35 ok** |
| `-perfdemo`（演示模式，Awake 预构建） | V0.7.11 | 2010 | 961（buildSetup 872 deferred=False） | 3481 | 3472 | 演示模式保持原行为（`unity-player-perfdemo-v0711.log`） |
| `-camerademo`（演示模式，Awake 预构建） | V0.7.11 | 2007 | 958（buildSetup 870 deferred=False） | 3476 | 3467 | `unity-player-camerademo-v0711.log` |

- **正常启动首帧：3481ms → 2817ms（−664ms，约 −19%）**；`-uiflowdemo` 延迟路径首帧 **2628ms（−853ms，约 −24%）**。Awake 自身 967ms → 290ms（正常启动）/112ms（uiflowdemo）。
- 首帧剩余构成（V0.7.11 正常启动）：引擎初始化≈2.02s + Awake≈0.29s + 场景启动/首帧准备≈0.52s ≈ 2.82s；其中引擎初始化与场景启动约 2.5s 不在本脚本控制内。
- **`GGOView.Build` 的 ≈0.82s 并未消除，而是延迟到首次进入部署/比赛时一次性发生**（`RebuildSetup → BuildSetup → EnsureView` 或 `StartMatch → EnsureView`）；主菜单阶段不再显示 3D 球场背景（仅 UI 暗色遮罩），进入部署后正常显示球场/战箱/预览。
- 演示/自动化模式（autodemo、featuredemo、perfdemo 等）仍在 Awake 预构建（`deferred=False`），因此其首帧仍≈3.47s；这是为保持既有演示时序稳定而有意保留。

## 3. V0.7.11 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-autodemo -half=30` | **15/15 ok**（7:0；shots 20/1、passes 31/26、saves 0/4、skills 19/5、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7） | `artifacts/unity-player-autodemo-v0711.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0711.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry） | `artifacts/unity-player-control-v0711.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0711.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0711.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0711.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0711.log`、`-read-v0711.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0711.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0711-combodropdemo.log`、`unity-player-combodropdemo-v0711.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0711-combodemo.log`、`unity-player-combodemo-v0711.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0711-learnedsdemo.log`、`unity-player-learnedsdemo-v0711.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.11**；写阶段走延迟视图路径（deferred=True） | `artifacts/unity-uiflow-write-v0711.log`、`unity-uiflow-read-v0711.log` |
| 性能（V0.7.11 构建） | `-perfdemo` 3 场 avgMs 16.72/16.70/16.72、steadyAvgMs **16.89/16.80/16.77**、steadyMaxMs 86.05、steadySamples 776/1529/2287、hitches 1/1/1、gcDelta 39/71/103、peakMem 12.0/16.4/16.4MB；`-camerademo` avgMs 25.16、maxMs 3467.34、samples 422、**steadyAvgMs 16.99**、steadyMaxMs 86.46、steadySamples 421、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok | `artifacts/unity-perf-smoke-v0711.log`、`unity-camera-smoke-v0711.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入） | 实测 |

## 4. 局限与风险
- `GGOView.Build` 的 ≈0.82s 只是**延迟**到首次进入部署/比赛时发生（一次性卡顿），并未消除；若需进一步优化可考虑分帧/异步构建或减少 Build 内同步创建的对象。
- 主菜单阶段不再渲染 3D 球场背景（仅 UI 暗色遮罩）；进入部署后正常显示。未做真人视觉验收（桌面 Computer Use 此前未获准）。
- 正常启动/`-uiflowdemo` 的启动耗时为本机单次测量（V0.7.10 基线 1 次、V0.7.11 正常启动 1 次、uiflowdemo 1 次）；`uiKit` 本次 194ms（V0.7.10 为 38ms）可能含首次 JIT/环境波动，未做多次统计。
- 演示模式仍预构建视图（首帧≈3.47s），未改变其启动行为；引擎初始化≈2.0s 与场景启动≈0.5s 不在本脚本控制内。
