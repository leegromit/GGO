# V0.7.7 阶段6 性能验收复测（真实 Windows 构建，1600×900 窗口）

> 构建：`UnityProject/Build/GGOArena.exe`，bundleVersion 0.7.7，71,174,552 bytes，0 errors。测试日期 2026-12-25。所有数据来自真实构建的 `GGO_PERF_DEMO` / `GGO_CAMERA_DEMO` 日志（`GGOPerformanceMonitor` 采样 `Time.unscaledDeltaTime`、GC 次数、内存峰值）。

| 演示 | 场景 | avgMs | maxMs | samples | gcDelta | peakMemMB | 结果 | 日志 |
|---|---|---|---|---|---|---|---|---|
| `-perfdemo` | 3 场连续 2×5s 比赛（赤足 vs 柏亚斯） | 16.73 / 16.72 / 16.71 | 3482.49 | 600×3 | 36 / 69 / 94 | 12.1 / 16.5 / 17.1 | `perf_demo_complete => ok` | `artifacts/unity-perf-smoke-v077.log`、`artifacts/unity-player-perfdemo-v077.log` |
| `-camerademo` | 2×30s 比赛内每 0.5s 切换战术/追球/场边镜头（12 次） | 25.25 | 3490.36 | 421 | 19 | 11.5 | `camera_demo_complete => ok` | `artifacts/unity-camera-smoke-v077.log`、`artifacts/unity-player-camerademo-v077.log` |
| `-longperfdemo` | 单场 2×45s 完整比赛 | 16.75 | 3489.16 | 600 | 192 | 11.6 | `long_perf_complete => ok` | `artifacts/unity-longperf-smoke-v077.log`、`artifacts/unity-player-longperfdemo-v077.log` |
| `-longperfdemo90` | 单场 2×90s 完整比赛 | 16.76 | 3533.78 | 600 | 382 | 11.6 | `long_perf90_complete => ok` | `artifacts/unity-longperf90-smoke-v077.log`、`artifacts/unity-player-longperfdemo90-v077.log` |

## 解读（如实）
- 常规对局平均帧时间 **16.71–16.76 ms**（≈60 fps，垂直同步上限附近）；三场连续 5s 比赛平均帧时间稳定（16.73→16.71），峰值内存 12.1→17.1 MB 随场次增长。
- 长时比赛 2×45s / 2×90s 平均帧时间 **16.75 / 16.76 ms**，峰值内存均 11.6 MB；`gcDelta` 192 / 382 为采样期间 GC 次数累计（长时对局 GC 次数增加，但未造成平均帧时间上升）。
- **镜头频繁切换**（每 0.5s 切一次，共 12 次）平均帧时间 **25.25 ms**（≈40 fps），明显高于常规对局；这是阶段6 镜头切换专项的已知较重负载，本轮未优化。
- **maxMs ≈ 3.48–3.53 s** 出现在启动/首帧加载阶段（`GGOPerformanceMonitor` 从启动即开始采样，包含场景/资源初始化），不是对局中持续卡顿；本轮未单独剔除首帧样本，如实保留原始值。
- 结论：阶段6 性能在 V0.7.7 构建上复测通过（4 项演示全部 complete ok）；常规/长时对局平均帧时间达标（≈16.7ms），镜头频繁切换与首帧峰值列为残余观察项，不宣称“零卡顿/全部达标”。
