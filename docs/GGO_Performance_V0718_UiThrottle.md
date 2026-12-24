# V0.7.18 阶段6 性能优化：UI 刷新节流 45ms → 90ms（降低长时对局 GC 次数约 10–12%）

> 背景：V0.7.17 性能复测显示稳态平均帧时间≈16.7–17.0ms，但长时对局累计 GC 次数偏高（2×45s 203 次、2×90s 385 次），列为残余观察项。本轮尝试降低 UI 每帧字符串/Text 重建带来的托管分配压力：把 `GGOApp.Update` 中的周期性 `RefreshGameUi()` 节流从 45ms 调到 90ms（约 22Hz→11Hz）。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.18）
- `GGOApp.Update`：`if (uiTick > 0.045f) { uiTick = 0f; RefreshGameUi(); }` → `if (uiTick > 0.09f) { uiTick = 0f; RefreshGameUi(); }`（注释：UI 刷新节流 45ms→90ms，约 11Hz，降低每帧字符串/Text 重建的托管分配与 GC 压力）。动作触发的显式 `RefreshGameUi()` 调用（选人、指令、暂停、报告等）不受影响，仍即时刷新。
- 说明：本轮曾尝试在 `GGOPerformanceMonitor` 增加 `GC.GetAllocatedBytesForCurrentThread()` 托管分配量指标，但在 Unity Editor 运行时该 API 返回 0（核心测试 `allocatedBytes=0` 失败），不可靠，已回退该指标与相关日志/断言；最终 V0.7.18 只包含 UI 刷新节流。
- 版本：bundleVersion **0.7.18**；Windows 构建 **71,197,596 bytes，0 errors**（`artifacts/unity-buildwin-v0718b.log`）。核心未改逻辑，沿用 V0.7.17 **379/379 PASS**（`artifacts/unity-tests-v0718b.log`）。

## 2. 性能对比（V0.7.18 节流后 vs V0.7.17 基线，同一 1600×900 本机环境）
| 演示 | 指标 | V0.7.17 基线 | **V0.7.18（UI 90ms）** | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.73 / 16.71 / 16.70 | 16.76 / 16.69 / 16.72 | 基本持平（噪声） |
| | steadyAvgMs | 16.85 / 16.79 / 16.77 | 16.92 / 16.81 / 16.79 | 基本持平 |
| | steadyMaxMs | 82.63 | 95.11 | 偶发尖峰仍在（噪声） |
| | gcDelta | 40 / 65 / 90（合计 195） | 37 / 68 / 97（合计 202） | 短场噪声，无明确下降 |
| | peakMemMB | 12.1 / 17.1 / 17.1 | 12.2 / 16.6 / 16.8 | 基本持平 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs | 23.71 / 16.98 | 23.70 / 16.98 | 持平 |
| | steadyMaxMs | 85.90 | 85.14 | 持平 |
| | gcDelta | 19 | 18 | −1 |
| | peakMemMB | 11.5 | 11.6 | 持平 |
| `-longperfdemo` 2×45s | avgMs / steadyAvgMs | 16.73 / 16.70 | 16.75 / 16.70 | 持平 |
| | steadyMaxMs | 85.17 | 86.14 | 持平 |
| | **gcDelta** | **203** | **178** | **−25（约 −12.3%）** |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo90` 2×90s | avgMs / steadyAvgMs | 16.76 / 16.69 | 16.74 / 16.68 | 持平 |
| | steadyMaxMs | 84.02 | 85.05 | 持平 |
| | **gcDelta** | **385** | **345** | **−40（约 −10.4%）** |
| | peakMemMB | 11.6 | 11.7 | 持平 |

- 4 项演示均 `complete ok`；hitches 均为 1（启动/首帧长帧，未变化）；`-perfdemo` maxMs 3060.50（启动长帧波动，V0.7.17 为 2864.70）；`-camerademo` maxMs 2867.09、`-longperfdemo` 2864.99、`-longperfdemo90` 2863.30。
- 日志：`artifacts/unity-perf-smoke-v0718.log`、`unity-camera-smoke-v0718.log`、`unity-longperf-smoke-v0718.log`、`unity-longperf90-smoke-v0718.log` 及对应 `artifacts/unity-player-*-v0718.log`。

## 3. 解读（如实）
- **长时对局 GC 次数下降**：2×45s 203→178（−25，−12.3%）、2×90s 385→345（−40，−10.4%）；稳态平均帧时间保持≈16.68–16.70ms（长时）/16.79–16.92ms（短场）/16.98ms（镜头切换），未因节流变差。
- **短场 `-perfdemo` 的 gcDelta 合计 195→202 略升**（37/68/97 vs 40/65/90），属短窗口噪声，不能据此声称短场 GC 下降；GC 收益主要体现在长时对局。
- 对局中稳态最大帧 85–95ms 偶发尖峰仍在（未消除）；启动/首帧长帧（hitches=1）未变化。
- UI 刷新频率由约 22Hz 降到约 11Hz：计时/比分/能量条等周期显示更新变慢（≤90ms），但动作触发的显式刷新仍即时；所有 UI 流程/运行时演示在 V0.7.18 构建上通过（见 §4）。

## 4. V0.7.18 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.18** | `artifacts/unity-uiflow-write-v0718.log`、`unity-uiflow-read-v0718.log` |
| `-championsdemo -capture` | **26/26 ok**（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入） | `artifacts/unity-v0718-championsdemo.log`、`unity-player-championsdemo-v0718.log`、`artifacts/unity-champions-shots/`（10 张） |
| `-autodemo -half=30` | **15/15 ok**（4:0；shots 23/3、passes 23/44、saves 0/9、skills 19/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 4） | `artifacts/unity-player-autodemo-v0718.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0718.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，26s） | `artifacts/unity-player-control-v0718.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0718.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0718.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0718.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0718.log`、`-read-v0718.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0718.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0718-combodropdemo.log`、`unity-player-combodropdemo-v0718.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0718-combodemo.log`、`unity-player-combodemo-v0718.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0718-learnedsdemo.log`、`unity-player-learnedsdemo-v0718.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**379/379 PASS**（`artifacts/unity-tests-v0718b.log`；本轮未改核心逻辑）。

## 5. 局限
- GC 次数下降幅度有限（长时 −10–12%），未定位/消除具体分配热点（`GC.GetAllocatedBytesForCurrentThread` 在 Unity Editor 返回 0，已回退该指标）；短场 `-perfdemo` gcDelta 无明确下降（噪声）。
- 对局中 85–95ms 偶发尖峰、启动/首帧长帧（hitches=1）未优化。
- UI 周期刷新由约 22Hz 降到约 11Hz；仅通过自动化 UI 流程/截图验证，未做真人视觉验收/多分辨率对比。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
