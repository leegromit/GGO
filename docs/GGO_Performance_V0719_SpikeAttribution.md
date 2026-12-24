# V0.7.19 阶段6 性能诊断：稳态偶发尖峰（50–100ms）归因——全部与 GC 计数变化同帧

> 背景：V0.7.17/V0.7.18 性能复测显示稳态平均帧时间≈16.7–17.0ms，但对局中偶发 85–95ms 的稳态最大帧（steadyMaxMs），原因未定位。本轮在 `GGOPerformanceMonitor` 增加尖峰归因计数并在性能日志输出，确认这些尖峰是否与 GC 同帧发生。**未改玩法/数值/核心规则；未改帧率行为。**

## 1. 代码改动（V0.7.19）
- `GGOPerformanceMonitor`：新增 `spikeCount`（50ms < frameMs ≤ 100ms 的稳态尖峰帧数）与 `spikeWithGcCount`（其中采样时 `gcCount` 相对上一采样发生变化的帧数）；`Sample` 中统计，`Reset` 清零。`hitchCount`（>100ms 长帧）语义不变，尖峰不计入 hitch。
- `GGOApp` 性能日志（`GGO_PERF`/`GGO_PERF_DEMO`/`GGO_CAMERA_DEMO` 共 5 处）追加 `spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount}`。
- 核心新增 1 项断言：`V0.7.19 性能采样尖峰归因：60/70/80ms 三帧计入尖峰（120ms 长帧不计），其中 GC 计数变化的 2 帧计入 spikeWithGc` → PASS（`spikes=3 spikeGc=2 hitches=1`）；Reset 断言追加 `spikeCount==0 && spikeWithGcCount==0`。核心合计 **380 / 380 PASS**（`artifacts/unity-tests-v0719.log`）。
- 版本：bundleVersion **0.7.19**；Windows 构建 **71,198,108 bytes，0 errors**（`artifacts/unity-buildwin-v0719.log`）。

## 2. 归因结果（V0.7.19 构建，1600×900 本机环境）
| 演示 | avgMs（原始） | steadyAvgMs | steadyMaxMs | steadySamples | hitches | **spikes** | **spikeGc** | gcDelta | peakMemMB | 结果 |
|---|---|---|---|---|---|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | 16.73 / 16.72 / 16.69 | 16.89 / 16.83 / 16.79 | 87.35 | 779 / 1405 / 2027 | 1 / 1 / 1 | **3 / 3 / 3** | **3 / 3 / 3** | 37 / 66 / 91 | 12.0 / 16.6 / 16.6 | complete ok |
| `-camerademo` 12 次切镜头 | 23.74 | 16.99 | 87.99 | 422 | 1 | **2** | **2** | 17 | 11.6 | complete ok |
| `-longperfdemo` 2×45s | 16.76 | 16.70 | 86.07 | 6100 | 1 | **3** | **3** | 184 | 11.6 | complete ok |
| `-longperfdemo90` 2×90s | 16.74 | 16.68 | 86.62 | 12372 | 1 | **3** | **3** | 348 | 11.6 | complete ok |

- 日志：`artifacts/unity-perf-smoke-v0719.log`、`unity-camera-smoke-v0719.log`、`unity-longperf-smoke-v0719.log`、`unity-longperf90-smoke-v0719.log` 及对应 `artifacts/unity-player-*-v0719.log`。
- **结论：4 项演示共 11 个稳态尖峰（50–100ms），11 个全部与 GC 计数变化同帧（spikes=spikeGc：3/3、2/2、3/3、3/3）。** 即对局中偶发的 85–95ms 稳态最大帧来自 GC 暂停，而非渲染/逻辑计算尖峰。
- 稳态平均帧时间仍为 16.68–16.99ms（≈59–60fps）；gcDelta 184/348 与 V0.7.18 的 178/345 基本一致（本轮未改分配行为，差异属运行波动）；hitches=1 为启动/首帧长帧（>100ms，不计入尖峰归因）。

## 3. 解读与后续方向（如实）
- 尖峰归因是粗粒度：只判断采样时 GC 计数是否变化，不测量单次 GC 暂停的精确时长，也不区分 Gen0/Gen1/Gen2；>100ms 的启动/首帧长帧不计入尖峰统计。
- 结合 V0.7.18（UI 周期刷新 45ms→90ms 后长时 gcDelta 203→178、385→345），进一步降低尖峰的方向是继续减少托管分配（UI 字符串/Text 重建、引擎事件对象等）；本轮只做归因，未做进一步分配优化。
- 对局中 85–95ms 偶发尖峰（每次 2×90s 对局约 3 次）与启动/首帧长帧仍列为残余观察项。

## 4. V0.7.19 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.19** | `artifacts/unity-uiflow-write-v0719.log`、`unity-uiflow-read-v0719.log` |
| `-championsdemo -capture` | **26/26 ok**（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入） | `artifacts/unity-v0719-championsdemo.log`、`unity-player-championsdemo-v0719.log`、`artifacts/unity-champions-shots/`（10 张） |
| `-autodemo -half=30` | **15/15 ok**（2:0；shots 15/2、passes 45/56、saves 0/9、skills 19/6、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 2） | `artifacts/unity-player-autodemo-v0719.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0719.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，32s） | `artifacts/unity-player-control-v0719.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0719.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0719.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0719.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0719.log`、`-read-v0719.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0719.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0719-combodropdemo.log`、`unity-player-combodropdemo-v0719.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0719-combodemo.log`、`unity-player-combodemo-v0719.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0719-learnedsdemo.log`、`unity-player-learnedsdemo-v0719.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**380/380 PASS**（`artifacts/unity-tests-v0719.log`；新增 1 项尖峰归因断言）。

## 5. 局限
- 尖峰归因粗粒度（GC 计数变化同帧，不测精确暂停时长/不分代）；>100ms 启动/首帧长帧不计入尖峰统计。
- 本轮只做归因，未进一步减少托管分配/未降低尖峰次数；对局中 85–95ms 偶发尖峰（2×90s 约 3 次）与启动/首帧长帧仍为残余观察项。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
