# V0.7.24 阶段6 性能优化：扩大 UI 文本脏检查范围（选中详情/技能卡、战术摘要、战阵状态、王牌/释放标签）+ 人机合一/对手分析节流 0.45s——长时 GC 次数较 V0.7.23 再降约 3.6–4.0%

> 背景：V0.7.23 对高频文本做脏检查后长时 GC 次数较 V0.7.20 下降约 5–9%，但技能卡/战术摘要/战阵状态/人机合一/对手分析等仍每 90ms 重建。本轮继续扩大脏检查范围并节流低频信息文本。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.24）
- `GGOApp` 新增缓存字段：`uiLastSelTargetId`、`uiLastSelSkillId`、`uiLastSelWhy`、`uiLastSelSkillIndex`、`uiLastSelControlled`、`uiLastTacticId`、`uiLastTacticRemain`、`uiLastArrayId`、`uiLastArrayTenths`、`uiLastSlowTime`、`uiLastSkillMainName`、`uiLastAceId`；在 `uiTextCacheRoot != gameRoot` 缓存重建块中全部重置。
- `RefreshGameUiInner` 扩大脏检查：
  - **选中详情/技能卡**：仅当 `(target.Id, selectedSkillIndex, controlledTarget, skill.skillId, why)` 任一变化时重建 `selectedText`、`skillCardTitle`、`skillCardBody`（含 StringBuilder 与状态/组合/人机合一校验文本）；无选中目标时仅在从“有目标”切到“全队”时写一次全队提示。
  - **战术摘要** `tacticSummary`：仅当 `(tactic.id, 剩余秒四舍五入)` 变化时重建（含“（剩 Ns）”）。
  - **战阵状态** `arrayStatusText`：仅当 `(arr.arrayId, 剩余时间十分之一秒)` 变化时重建。
  - **王牌按钮标签** `uiAceLabel`：仅当王牌球员 Id 变化时重建。
  - **释放按钮标签** `uiSkillMainLabel`：仅当 `SkillShortName(target, selectedSkillIndex)` 变化时重建。
  - **人机合一 `hmText` 与对手分析 `intelText`**：由每 90ms 重建改为约 **0.45s** 重建一次（`Time.unscaledTime - uiLastSlowTime > 0.45f`），同步率条 `hmSyncFill` 随该节流更新（约 2.2Hz）。
- 未改：复刻按钮标签/阵型按钮/战术按钮颜色/镜头按钮等仍按原逻辑每刷新更新（多为枚举比较/颜色赋值，无字符串分配）。
- 版本：bundleVersion **0.7.24**；Windows 构建 **71,207,836 bytes，0 errors**（`artifacts/unity-buildwin-v0724.log`）。核心未改逻辑，沿用 **394/394 PASS**（`artifacts/unity-tests-v0724.log`）。

## 2. 性能对比（V0.7.24 扩大脏检查后 vs V0.7.23 基线，同一 1600×900 本机环境）
| 演示 | 指标 | V0.7.23 基线 | **V0.7.24（扩大脏检查 + 0.45s 节流）** | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.75 / 16.68 / 16.71 | 16.72 / 16.71 / 16.70 | 持平 |
| | steadyAvgMs | 16.91 / 16.81 / 16.78 | 16.95 / 16.84 / 16.79 | 持平 |
| | steadyMaxMs | 87.13 | 96.37 | 单次尖峰略高（仍在 50–100ms 尖峰带内） |
| | spikes / spikeGc | 3/3/3 / 3/3/3 | 2/2/2 / 2/2/2 | 尖峰次数 3→2 |
| | gcDelta | 36 / 65 / 93（合计 194） | 35 / 62 / 91（合计 188） | −6（约 −3.1%） |
| | peakMemMB | 12.2 / 16.6 / 16.6 | 12.2 / 16.6 / 16.6 | 持平 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs | 23.69 / 16.98 | 23.74 / 16.98 | 持平 |
| | steadyMaxMs | 86.62 | 84.69 | 持平 |
| | spikes / spikeGc | 2 / 2 | 2 / 2 | 持平 |
| | gcDelta | 15 | 15 | 持平 |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo` 2×45s | avgMs / steadyAvgMs | 16.73 / 16.70 | 16.74 / 16.70 | 持平 |
| | steadyMaxMs | 86.20 | 86.49 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | **gcDelta** | **173** | **166** | **−7（约 −4.0%）** |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo90` 2×90s | avgMs / steadyAvgMs | 16.76 / 16.69 | 16.73 / 16.68 | 持平 |
| | steadyMaxMs | 85.30 | 86.12 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | **gcDelta** | **331** | **319** | **−12（约 −3.6%）** |
| | peakMemMB | 11.6 | 11.6 | 持平 |

- 4 项演示均 `complete ok`；hitches 均为 1（启动/首帧长帧，未变化）；`-perfdemo` maxMs 3075.92（启动长帧波动）、`-camerademo` maxMs 2869.23、`-longperfdemo` maxMs 2864.71、`-longperfdemo90` maxMs 2882.75。
- 日志：`artifacts/unity-perf-smoke-v0724.log`、`unity-camera-smoke-v0724.log`、`unity-longperf-smoke-v0724.log`、`unity-longperf90-smoke-v0724.log` 及对应 `artifacts/unity-player-*-v0724.log`。

## 3. 结论（如实）
- **长时对局 GC 次数进一步小幅下降**：2×45s 173→166（−7，−4.0%）、2×90s 331→319（−12，−3.6%）；相对 V0.7.17 基线（203/385）累计下降约 **18.2%/17.1%**（V0.7.18 节流 + V0.7.23/V0.7.24 脏检查）。
- **短场 `-perfdemo`**：gcDelta 合计 194→188（−6，约 −3.1%）；尖峰次数 3/3/3→2/2/2（减少 1 次），但单次 steadyMaxMs 87.13→96.37（仍在 50–100ms 尖峰带内，属 GC 暂停波动）；`-camerademo` gcDelta 15→15 持平、尖峰 2→2。
- 稳态平均帧时间保持 16.68–16.98ms（≈59–60fps）未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、3）；对局中 84–96ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。
- 人机合一/对手分析文本更新频率由约 11Hz 降到约 2.2Hz（0.45s）；技能卡/战术摘要/战阵状态仅在相关值变化时更新（≤90ms 周期内）；动作触发的显式 RefreshGameUi 仍即时。

## 4. V0.7.24 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.24** | `artifacts/unity-uiflow-write-v0724.log`、`unity-uiflow-read-v0724.log` |
| `-championsdemo -capture` | **35/35 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入） | `artifacts/unity-v0724-championsdemo.log`、`unity-player-championsdemo-v0724.log`、`artifacts/unity-champions-shots/`（15 张） |
| `-autodemo -half=30` | **15/15 ok**（1:0；shots 11/4、passes 48/58、saves 1/6、skills 20/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 1） | `artifacts/unity-player-autodemo-v0724.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0724.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 首跑 8 ok + 1 `retry:out_of_range`（complete ok）；复跑 **9/9**（无 retry，32s） | `artifacts/unity-player-control-v0724.log`、`unity-player-control-v0724b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0724.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0724.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0724.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0724.log`、`-read-v0724.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0724.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0724-combodropdemo.log`、`unity-player-combodropdemo-v0724.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0724-combodemo.log`、`unity-player-combodemo-v0724.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0724-learnedsdemo.log`、`unity-player-learnedsdemo-v0724.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**394/394 PASS**（`artifacts/unity-tests-v0724.log`；本轮未改核心逻辑）。

## 5. 局限
- GC 次数下降幅度有限（长时较 V0.7.23 −3.6%～−4.0%）；短场 `-perfdemo` 单次 steadyMaxMs 96.37 略高（尖峰次数 3→2，仍属 GC 暂停波动）。
- 脏检查/节流仅覆盖部分文本；复刻按钮标签/阵型按钮/战术按钮颜色/镜头按钮等仍每刷新更新；未做 StringBuilder 复用/事件对象池。
- 人机合一/对手分析文本更新频率降至约 2.2Hz（0.45s）；仅通过自动化 UI 流程/截图验证，未做真人视觉验收/多分辨率对比。
- 对局中 84–96ms 偶发尖峰（2×90s 约 3 次）与启动/首帧长帧（hitches=1）仍为残余观察项。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
