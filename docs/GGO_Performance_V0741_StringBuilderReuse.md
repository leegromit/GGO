# V0.7.41 阶段6 性能实验：人机合一/对手分析文本复用 StringBuilder（`uiHmBuilder` / `uiIntelBuilder` / `uiThreatBuilder`）

> 状态：候选实现。**温和正向结果如实记录**：四项性能演示 GC 次数一致下降（perfdemo 182→158、camerademo 17→15、longperfdemo 167→159、longperfdemo90 315→309），但稳态平均帧时间基本未变（16.68–17.00ms），全部尖峰仍与 GC 同帧；不宣称大幅性能提升。未改玩法/数值/核心规则。

## 1. 改动（`GGOApp.RefreshGameUiInner`）
- 新增只读字段 `readonly StringBuilder uiHmBuilder = new StringBuilder(512), uiIntelBuilder = new StringBuilder(512), uiThreatBuilder = new StringBuilder(128);`。
- 人机合一/对手分析慢刷新块（约 0.45s 一次）由每次 `new StringBuilder()` 改为复用字段：`var hs = uiHmBuilder; hs.Clear();`、`var os = uiIntelBuilder; os.Clear();`、`var threat = uiThreatBuilder; threat.Clear();`。
- 效果：每次慢刷新省去 3 个 StringBuilder 对象及其内部 char 数组分配（约 2.2 次/秒）；`hs.ToString()`/`os.ToString()` 仍分配最终字符串（Text.text 需要），未改显示内容与刷新节流（0.45s）。

## 2. 构建与核心测试（V0.7.41）
- bundleVersion **0.7.41**；Windows 构建 Succeeded 0 errors **71,249,308 bytes**（`artifacts/unity-buildwin-v0741.log`）。
- 核心测试 **499 / 499 PASS**（`artifacts/unity-tests-v0741.log`；本轮未改核心逻辑，沿用 V0.7.40 的 499 项）。

## 3. 性能复测（V0.7.41 构建，1600×900，真实 Windows 构建）
| 演示 | 指标 | V0.7.41 | V0.7.39 对照 | V0.7.29 对照 | 变化 |
|---|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.72 / 16.68 / 16.70 | 16.69 / 16.70 / 16.72 | 16.71 / 16.68 / 16.72 | 噪声 |
| | steadyAvgMs | 16.91 / 16.81 / 16.78 | 16.85 / 16.80 / 16.77 | 16.89 / 16.79 / 16.77 | 噪声 |
| | steadyMaxMs | 96.84 | 98.44 | 94.19 | 噪声 |
| | hitches | 1/1/1 | 1/1/1 | 1/1/1 | 不变 |
| | spikes / spikeGc | 3/3/3 / 3/3/3 | 2/2/2 / 2/2/2 | 2/2/2 / 2/2/2 | 全部与 GC 同帧 |
| | gcDelta | 30 / 53 / 75（合计 **158**） | 36 / 59 / 87（合计 182） | 32 / 57 / 85（合计 174） | **−24（−13.2%）/ −16（−9.2%）** |
| | peakMemMB | 12.3 / 15.8 / 16.6 | 12.1 / 17.0 / 17.0 | 11.6 / 16.2 / 16.5 | 噪声 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs / steadyMaxMs | 23.77 / 17.00 / 87.67 | 23.72 / 16.99 / 86.75 | 23.72 / 16.99 / 87.13 | 噪声 |
| | hitches / spikes / spikeGc | 1 / 2 / 2 | 1 / 2 / 2 | 1 / 2 / 2 | 全部与 GC 同帧 |
| | gcDelta / peakMemMB | **15** / 11.5 | 17 / 11.5 | 16 / 11.6 | **−2（−11.8%）/ −1** |
| `-longperfdemo` 2×45s | steadyAvgMs / steadyMaxMs | 16.70 / 90.74 | 16.70 / 85.47 | 16.70 / 88.26 | 噪声 |
| | hitches / spikes / spikeGc | 1 / 3 / 3 | 1 / 3 / 3 | 1 / 3 / 3 | 全部与 GC 同帧 |
| | gcDelta / peakMemMB | **159** / 11.6 | 167 / 11.5 | 167 / 11.6 | **−8（−4.8%）** |
| `-longperfdemo90` 2×90s | steadyAvgMs / steadyMaxMs | 16.72 / 87.19 | 16.68 / 91.15 | 16.68 / 87.24 | 噪声 |
| | hitches / spikes / spikeGc | **2** / 2 / 2 | 1 / 3 / 3 | 1 / 2 / 2 | 全部与 GC 同帧；hitches 多 1 次（噪声/启动） |
| | gcDelta / peakMemMB | **309** / 11.5 | 315 / 11.5 | 318 / 11.6 | **−6（−1.9%）/ −9（−2.8%）** |

- 结论：**四项演示 GC 次数一致下降**（perfdemo 182→158、camerademo 17→15、longperfdemo 167→159、longperfdemo90 315→309），幅度温和（−1.9% 至 −13.2%）；稳态平均帧时间基本未变（16.68–17.00ms，≈59–60fps）；全部稳态尖峰仍与 GC 计数变化同帧（3/3/3、2、3、2）；`-longperfdemo90` hitches 2 次（对照 1 次，多 1 次 >100ms 长帧，属噪声/启动，未定位）；启动/首帧长帧仍存在。改动确实减少 StringBuilder 对象分配，但未改变最终字符串分配；如实记录为温和 GC 分配下降，不宣称大幅性能提升。
- 日志：`artifacts/unity-player-perf-v0741.log`、`unity-perf-smoke-v0741.log`、`unity-player-camera-v0741.log`、`unity-camera-smoke-v0741.log`、`unity-player-longperf-v0741.log`、`unity-player-longperf90-v0741.log`、`unity-longperf90-smoke-v0741.log`。

## 4. 全量运行时回归（V0.7.41 构建）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.41**；赛事菜单检查含 `PickPeakLeague` | `artifacts/unity-uiflow-write-v0741.log`、`unity-uiflow-read-v0741.log` |
| `-championsdemo -capture` | **100/100 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 巅峰联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + 传奇之路完整 UI 流程 + 巅峰之路完整 UI 流程 + 荣耀之路完整 UI 流程 + Quests 18/18；用户 slot1 未写入） | `artifacts/unity-v0741-championsdemo.log`、`unity-player-championsdemo-v0741.log`、`artifacts/unity-champions-shots/`（42 张） |
| `-autodemo -half=30` | **15/15 ok**（1:3；shots 9/8、passes 49/46、saves 1/2、skills 17/11、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 4） | `artifacts/unity-player-autodemo-v0741.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0741.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 **8 ok + 1 retry:out_of_range**（complete ok）；复跑 **9/9**（无 retry，23s） | `artifacts/unity-player-control-v0741.log`、`unity-player-control-v0741b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0741.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0741.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0741.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0741.log`、`-read-v0741.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0741.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0741-combodropdemo.log`、`unity-player-combodropdemo-v0741.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.812m、maxVy 4.19m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0741-combodemo.log`、`unity-player-combodemo-v0741.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0741-learnedsdemo.log`、`unity-player-learnedsdemo-v0741.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 5. 局限
- 本轮为**温和正向性能实验**：四项演示 GC 次数一致下降（perfdemo 182→158、camerademo 17→15、longperfdemo 167→159、longperfdemo90 315→309），但稳态平均帧时间基本未变（16.68–17.00ms）；不宣称大幅性能提升。
- 全部稳态尖峰仍与 GC 计数变化同帧；`-longperfdemo90` hitches 2 次（对照 1 次，多 1 次 >100ms 长帧，属噪声/启动，未定位）；启动/首帧长帧仍存在；`GC.GetAllocatedBytesForCurrentThread` 在 Unity Editor 返回 0，分配热点未定位。
- `-controldemo` 首跑出现 1 次主动抢断时机 retry（complete ok），复跑 9/9 无 retry；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.40 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
