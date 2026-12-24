# V0.7.9 阶段6 性能采样增强：稳态帧时间指标（剔除启动/首帧长帧）与复测

> 背景：V0.7.7 构建复测中 `-camerademo`（每 0.5s 切镜头×12）avgMs=25.25、明显高于常规对局 16.7ms，当时列为“镜头频繁切换较重负载未优化”。本轮为 `GGOPerformanceMonitor` 增加**稳态指标**：自上次 Reset 起仅统计 `frameMs <= 100ms` 的帧（`steadyAvgMs/steadyMaxMs/steadySamples`），并单独计数 `>100ms` 的长帧（`hitches`）；原始 `avgMs/maxMs/samples` 保留不变。复测后发现：**镜头切换的 25.25ms 主要是启动/首帧长帧（≈3.5s）被较短采样窗口（423 帧）摊薄所致；镜头切换稳态平均帧时间为 17.02ms（≈59fps），并非 40fps 的持续重负载。**

## 1. 代码改动（V0.7.9）
- `GGOPerformanceMonitor.cs`：新增 `steadyAverageMs`、`steadyMaxMs`、`steadySamples`、`hitchCount`（内部字段 `hitchFrames`）；`Sample` 中 `frameMs <= 100f` 计入稳态，否则 `hitchFrames++`；`Reset` 同时清空稳态指标与长帧计数。原始环形缓冲/平均/最大/GC/内存峰值逻辑不变。
- `GGOApp.cs`：5 处性能日志（周期 `GGO_PERF`、`-perfdemo` match_1..3、`-camerademo` camera_switches、`-longperfdemo` long_match_45、`-longperfdemo90` long_match_90）追加 `steadyAvgMs=… steadyMaxMs=… steadySamples=… hitches=…`。
- `GGOCoreTestRunner.cs`：`V05Stage6PerformanceTests` 新增 3 项断言（16/20/12ms → steadyAvg=16、steadyMax=20、steadySamples=3、hitches=0；加入 3500ms 长帧后 avgMs 被拉高但 steadyAvg 仍 16、hitches=1；Reset 清空稳态指标与长帧计数）。核心 **352/352 PASS**（`artifacts/unity-tests-v079b.log`）。
- 版本：bundleVersion **0.7.9**；Windows 构建 **71,176,092 bytes，0 errors**（`artifacts/unity-buildwin-v079.log`）。
- 说明：此前 V0.7.9 曾用于“已学会后把复制/复刻当盘带技释放的概率缩放”阴性 A/B，该实验代码已回退（见 `GGO_Balance_V079_CopyDribbleScale.md`）；当前 V0.7.9 构建只包含本轮性能采样增强，不含该实验代码。

## 2. V0.7.9 构建性能复测（真实 Windows 构建，1600×900）
| 演示 | 场景 | avgMs（原始） | maxMs（原始） | samples | **steadyAvgMs** | **steadyMaxMs** | **steadySamples** | **hitches** | gcDelta | peakMemMB | 结果 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| `-perfdemo` | 3 场连续 2×5s 比赛 | 16.73 / 16.72 / 16.70 | 3747.75 | 600×3 | **16.82 / 16.78 / 16.77** | 80.19 | 770 / 1396 / 2019 | 2 / 2 / 2 | 32 / 63 / 93 | 11.9 / 16.4 / 16.4 | `perf_demo_complete => ok` |
| `-camerademo` | 2×30s 比赛内每 0.5s 切镜头×12 | 25.36 | 3545.59 | 423 | **17.02** | 94.81 | 422 | 1 | 19 | 11.4 | `camera_demo_complete => ok` |
| `-longperfdemo` | 单场 2×45s | 16.78 | 3529.02 | 600 | **16.70** | 90.41 | 6313 | 1 | 198 | 11.5 | `long_perf_complete => ok` |
| `-longperfdemo90` | 单场 2×90s | 16.79 | 3498.35 | 600 | **16.69** | 88.21 | 12333 | 1 | 372 | 11.5 | `long_perf90_complete => ok` |

日志：`artifacts/unity-perf-smoke-v079.log`、`unity-camera-smoke-v079.log`、`unity-longperf-smoke-v079.log`、`unity-longperf90-smoke-v079.log` 及对应 `artifacts/unity-player-*-v079.log`。

## 3. 解读（如实）
- **稳态平均帧时间**：常规对局 16.77–16.82ms、长时 2×45s 16.70ms、2×90s 16.69ms、**镜头频繁切换 17.02ms**——全部≈16.7–17.0ms（≈59–60fps）。镜头切换相对常规对局仅约 +0.2–0.3ms 的稳态开销，**不是此前担心的 40fps 持续重负载**。
- **原始 avgMs 的偏差来源**：`-camerademo` 采样窗口较短（423 帧），启动/首帧长帧（maxMs 3545.59ms）被计入平均，导致 avgMs=25.36；`steadyAvgMs=17.02`（422 个 ≤100ms 的帧）才是对局中的真实帧时间。`-perfdemo` 的 3 场原始 avgMs 16.70–16.73 与稳态 16.77–16.82 接近（窗口 600 帧、启动长帧被环形缓冲部分摊薄）；`-longperfdemo`/`-longperfdemo90` 原始 16.78/16.79 与稳态 16.70/16.69 接近。
- **长帧（hitches）**：`-perfdemo` 2 次、`-camerademo` 1 次、`-longperfdemo` 1 次、`-longperfdemo90` 1 次，均为启动/首帧加载阶段（>100ms）；对局中稳态最大帧 80–95ms（偶发尖峰，未持续）。**启动/首帧约 3.5s 的开销仍存在**（未优化），但不再污染稳态平均。
- **GC/内存**：长时对局 gcDelta 198（2×45s）/372（2×90s）为累计 GC 次数；峰值内存 11.4–16.4MB；稳态平均帧时间未随 GC 次数上升。
- **结论**：V0.7.9 稳态指标显示阶段6 性能在常规/长时/镜头切换场景下均≈16.7–17.0ms；此前“镜头切换 25.25ms≈40fps”的观察项应更正为“启动长帧摊薄造成的原始平均值偏差，稳态 17.02ms”。启动/首帧约 3.5s 长帧仍为残余观察项（未优化）。

## 4. 局限
- 稳态阈值 100ms 为经验值；80–95ms 的偶发尖峰被计入稳态最大帧（steadyMaxMs），未进一步剔除。
- 仅 Windows 1600×900 窗口、本机环境；未做多分辨率/多硬件复测。
- 启动/首帧约 3.5s 长帧未优化；未做 45s/90s 多场连续性能矩阵（仅单场）。
