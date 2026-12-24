# V0.7.17 阶段6 性能验收复测（当前候选构建，真实 Windows 构建 1600×900）

> 构建：`UnityProject/Build/GGOArena.exe`，bundleVersion **0.7.17**，**71,197,596 bytes**，0 errors（`artifacts/unity-buildwin-v0717b.log`）。测试日期 2026-12-25。本轮未改性能相关代码，仅对当前候选构建复测（含 V0.7.9 稳态指标、V0.7.11 延迟视图构建、V0.7.12 草皮贴图优化后的最终状态）。

## 1. 性能演示结果（V0.7.17 构建）
| 演示 | 场景 | avgMs（原始） | maxMs（原始） | samples | **steadyAvgMs** | **steadyMaxMs** | **steadySamples** | **hitches** | gcDelta | peakMemMB | 结果 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| `-perfdemo` | 3 场连续 2×5s 比赛（赤足 vs 柏亚斯） | 16.73 / 16.71 / 16.70 | 2864.70 | 600×3 | **16.85 / 16.79 / 16.77** | 82.63 | 908 / 1663 / 2289 | 1 / 1 / 1 | 40 / 65 / 90 | 12.1 / 17.1 / 17.1 | `perf_demo_complete => ok` |
| `-camerademo` | 2×30s 比赛内每 0.5s 切换战术/追球/场边镜头（12 次） | 23.71 | 2863.07 | 423 | **16.98** | 85.90 | 422 | 1 | 19 | 11.5 | `camera_demo_complete => ok` |
| `-longperfdemo` | 单场 2×45s 完整比赛 | 16.73 | 2861.68 | 600 | **16.70** | 85.17 | 6143 | 1 | 203 | 11.6 | `long_perf_complete => ok` |
| `-longperfdemo90` | 单场 2×90s 完整比赛 | 16.76 | 2866.95 | 600 | **16.69** | 84.02 | 12598 | 1 | 385 | 11.6 | `long_perf90_complete => ok` |

日志：`artifacts/unity-perf-smoke-v0717.log`、`unity-camera-smoke-v0717.log`、`unity-longperf-smoke-v0717.log`、`unity-longperf90-smoke-v0717.log` 及对应 `artifacts/unity-player-*-v0717.log`。

## 2. 启动耗时（V0.7.17 构建）
| 场景 | awakeStartRealtimeMs（引擎初始化） | awakeDurationMs（Awake 自身） | firstUpdateRealtimeMs | firstFrameDeltaMs（首帧/maxMs） | 说明 |
|---|---|---|---|---|---|
| 正常启动（无演示参数） | 2013 | **113**（uiKit 40、db 8、loadGrowth 14、buildCanvas 5、buildViewDeferred 0、loadSlot1Audio 3、ensureMusic 14、buildSetup 0 deferred=True、showMainMenu 24） | **2638** | **2631** | `artifacts/unity-player-normalstart-v0717.log`；9s 后进程存活、主菜单正常、无异常 |
| `-perfdemo`（演示模式，Awake 预构建） | 2009 | 354（buildSetup 含 EnsureView；`GGO_VIEW_BUILD_PHASE pitch ms=179`） | 2873 | 2865 | `unity-player-perfdemo-v0717.log` |
| `-camerademo`（演示模式） | 2010 | 352（pitch 178） | 2872 | 2863 | `unity-player-camerademo-v0717.log` |
| `-longperfdemo`（演示模式） | 2007 | 353（pitch 177） | 2870 | 2862 | `unity-player-longperfdemo-v0717.log` |
| `-longperfdemo90`（演示模式） | 2009 | 356（pitch 179） | 2875 | 2867 | `unity-player-longperfdemo90-v0717.log` |

- 对比：V0.7.7 构建首帧≈3.48s（maxMs 3482–3534）→ V0.7.17 构建演示模式首帧 **2862–2867ms**（−约 610ms）；正常启动首帧 **2631ms**（V0.7.10 基线 3481ms，−850ms）。`GGOView.Build` 子阶段 pitch 从 783ms 降到 177–179ms（V0.7.12 优化保持有效）。

## 3. 解读（如实）
- **稳态平均帧时间**：常规对局 16.77–16.85ms、长时 2×45s 16.70ms、2×90s 16.69ms、镜头频繁切换 16.98ms——全部≈16.7–17.0ms（≈59–60fps）。镜头切换相对常规对局仅约 +0.2ms 稳态开销。
- **原始 avgMs**：`-camerademo` 23.71ms 仍受单个启动长帧（maxMs 2863.07ms）在 423 帧窗口内摊薄影响；稳态 16.98ms 才是对局真实帧时间。`-perfdemo` 原始 16.70–16.73 与稳态 16.77–16.85 接近；长时原始 16.73/16.76 与稳态 16.70/16.69 接近。
- **长帧（hitches）**：4 项演示各 1 次（>100ms），均为启动/首帧加载阶段；对局中稳态最大帧 82.63–85.90ms（偶发尖峰，未持续）。启动/首帧约 2.86s（演示模式）/2.63s（正常启动）仍存在，未进一步优化。
- **GC/内存**：长时对局 gcDelta 203（2×45s）/385（2×90s）为累计 GC 次数（V0.7.9 为 198/372，略有增加，属运行波动量级）；峰值内存 11.5–17.1MB；稳态平均帧时间未随 GC 次数上升。
- **结论**：V0.7.17 当前候选构建在常规/长时/镜头切换场景下稳态平均帧时间≈16.7–17.0ms，4 项性能演示全部 complete ok；启动/首帧长帧与对局中 82–86ms 偶发尖峰、长时 GC 次数列为残余观察项（未优化）。

## 4. 局限
- 稳态阈值 100ms 为经验值；82–86ms 的偶发尖峰被计入稳态最大帧（steadyMaxMs），未进一步剔除。
- 仅 Windows 1600×900 窗口、本机环境；未做多分辨率/多硬件复测。
- 启动耗时为本机单次测量；uiKit 首次 JIT 波动使正常启动 awakeDuration 113ms（V0.7.11 为 290ms）不宜直接比较。
- 未做 45s/90s 多场连续性能矩阵（仅单场）；未做 GC 分配热点定位/优化。
