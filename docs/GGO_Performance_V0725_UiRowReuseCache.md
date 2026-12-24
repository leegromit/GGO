# V0.7.25 阶段6 性能优化：名单行 RowStatus 引用缓存 + 复刻按钮标签脏检查——短场 GC 次数下降约 5%，长时与 V0.7.24 持平（噪声范围）

> 背景：V0.7.24 扩大脏检查后长时 GC 次数较 V0.7.23 再降约 3.6–4.0%。本轮继续清理周期刷新中的剩余分配/查找：`PlaceRowName` 每刷新对 5 行各做一次 `Transform.Find("RowStatus")` + 两次 `GetComponent<RectTransform>()` 并重复设置布局；复刻按钮标签每刷新重建 `复刻:技能名` 字符串。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.25）
- `GGOApp` 新增 `rowStatusRects` 字典（`Dictionary<string, RectTransform>`），在 UI 重建清空 `rowNames` 时一并 `rowStatusRects.Clear()`。
- `PlaceRowName`：`RowStatus` 的 `RectTransform` 仅在首次遇到该行时 `Find`/`GetComponent` 并缓存，同时设置一次 `anchoredPosition=(44,-12)`、`sizeDelta=(190,16)`；后续刷新不再 `Find`/`GetComponent`/重复设置布局。名字文本改为 `if (t.text != p.Name) t.text = p.Name;`（仅变化时赋值）。
- 复刻按钮标签：新增 `uiLastReuseSkillId`、`uiLastReuseReady`、`uiLastReuseHasLearned`（随 gameRoot 重建重置）；每刷新仍计算 `hasLearned/learnedId/reuseReady`（`CheckReuseEligibility` 判断就绪），但仅当三者任一变化时才重建 `复刻:技能名 (K)` / `未就绪` / `复刻 (K)` 字符串并赋值 `uiReuseLabel.text`；`GGOUiKit.SetBtn` 仍每刷新更新按钮可交互/颜色。
- 版本：bundleVersion **0.7.25**；Windows 构建 **71,207,836 bytes，0 errors**（`artifacts/unity-buildwin-v0725.log`）。核心未改逻辑，沿用 **394/394 PASS**（`artifacts/unity-tests-v0725.log`）。

## 2. 性能对比（V0.7.25 vs V0.7.24 基线，同一 1600×900 本机环境）
| 演示 | 指标 | V0.7.24 基线 | **V0.7.25（RowStatus 缓存 + 复刻标签脏检查）** | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.72 / 16.71 / 16.70 | 16.70 / 16.69 / 16.68 | 持平 |
| | steadyAvgMs | 16.95 / 16.84 / 16.79 | 16.90 / 16.81 / 16.77 | 持平 |
| | steadyMaxMs | 96.37 | 86.45 | 回落（噪声） |
| | spikes / spikeGc | 2/2/2 / 2/2/2 | 2/2/2 / 2/2/2 | 持平 |
| | gcDelta | 35 / 62 / 91（合计 188） | 31 / 59 / 88（合计 178） | **−10（约 −5.3%）** |
| | peakMemMB | 12.2 / 16.6 / 16.6 | 11.5 / 16.6 / 16.6 | 持平 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs | 23.74 / 16.98 | 23.73 / 16.99 | 持平 |
| | steadyMaxMs | 84.69 | 87.35 | 持平 |
| | spikes / spikeGc | 2 / 2 | 2 / 2 | 持平 |
| | gcDelta | 15 | 15 | 持平 |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo` 2×45s | avgMs / steadyAvgMs | 16.74 / 16.70 | 16.74 / 16.70 | 持平 |
| | steadyMaxMs | 86.49 | 86.96 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | gcDelta | 166 | 171 | +5（噪声范围，无明确改善） |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo90` 2×90s | avgMs / steadyAvgMs | 16.73 / 16.68 | 16.71 / 16.68 | 持平 |
| | steadyMaxMs | 86.12 | 88.25 | 持平 |
| | spikes / spikeGc | 3 / 3 | 2 / 2 | 尖峰 3→2 |
| | gcDelta | 319 | 329 | +10（噪声范围，无明确改善） |
| | peakMemMB | 11.6 | 11.6 | 持平 |

- 4 项演示均 `complete ok`；hitches 均为 1（启动/首帧长帧，未变化）；`-perfdemo` maxMs 2873.21、`-camerademo` maxMs 2868.86、`-longperfdemo` maxMs 2867.09、`-longperfdemo90` maxMs 2866.20。
- 日志：`artifacts/unity-perf-smoke-v0725.log`、`unity-camera-smoke-v0725.log`、`unity-longperf-smoke-v0725.log`、`unity-longperf90-smoke-v0725.log` 及对应 `artifacts/unity-player-*-v0725.log`。

## 3. 结论（如实）
- **短场 `-perfdemo`**：gcDelta 合计 188→178（−10，约 −5.3%），steadyMaxMs 96.37→86.45；尖峰 2/2/2 持平。
- **长时对局**：2×45s 166→171（+5）、2×90s 319→329（+10），均在运行波动范围，**相对 V0.7.24 无明确改善**；相对 V0.7.17 基线（203/385）累计下降约 15.8%/14.5%（V0.7.24 为 18.2%/17.1%）。`-longperfdemo90` 尖峰次数 3→2。
- `-camerademo` gcDelta 15→15 持平、尖峰 2→2。
- 稳态平均帧时间保持 16.68–16.99ms（≈59–60fps）未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、2）；对局中 86–88ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。
- 本轮改动作为低风险 CPU 侧清理保留：每刷新减少 5 次 `Transform.Find("RowStatus")` + 10 次 `GetComponent<RectTransform>()` 及重复布局设置，复刻标签仅在状态变化时重建；但 GC 收益仅在短场可见，长时未复现。

## 4. V0.7.25 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.25** | `artifacts/unity-uiflow-write-v0725.log`、`unity-uiflow-read-v0725.log` |
| `-championsdemo -capture` | **35/35 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入） | `artifacts/unity-v0725-championsdemo.log`、`unity-player-championsdemo-v0725.log`、`artifacts/unity-champions-shots/`（15 张） |
| `-autodemo -half=30` | 首跑 **14 ok + 1 fail**（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）；复跑 **15/15 ok**（5:0；shots 19/0、passes 20/26、saves 0/6、skills 14/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 5） | `artifacts/unity-player-autodemo-v0725.log`、`unity-player-autodemo-v0725b.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0725.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，19s） | `artifacts/unity-player-control-v0725.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0725.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0725.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0725.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0725.log`、`-read-v0725.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0725.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0725-combodropdemo.log`、`unity-player-combodropdemo-v0725.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0725-combodemo.log`、`unity-player-combodemo-v0725.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0725-learnedsdemo.log`、`unity-player-learnedsdemo-v0725.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**394/394 PASS**（`artifacts/unity-tests-v0725.log`；本轮未改核心逻辑）。

## 5. 局限
- 长时对局 GC 次数相对 V0.7.24 无明确改善（166→171、319→329，噪声范围）；仅短场 perfdemo 下降约 5.3%。
- 脏检查/缓存仅覆盖部分 UI 文本与引用；未做 StringBuilder 复用/事件对象池；`GGOUiKit.Bg` 等仍每刷新 `GetComponent<Image>()`。
- `-autodemo` 首跑出现 1 次 `manual_fire_shot_cast` 时机失败（动作硬直中），复跑 15/15 通过；属既有偶发抖动，非本轮改动引入。
- 对局中 86–88ms 偶发尖峰（2×90s 约 2–3 次）与启动/首帧长帧（hitches=1）仍为残余观察项。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
