# V0.7.39 阶段6 性能实验：名单号码/状态原因脏检查（`uiLastRosterNumber` / `uiLastRosterReason`）

> 状态：候选实现。**阴性/中性结果如实记录**：本轮减少名单行每帧重复字符串赋值，但性能演示 GC 次数无显著下降（长时 2×90s 318→315，短场 174→182，均在噪声范围）；稳态平均帧时间保持 16.68–16.99ms。未改玩法/数值/核心规则。

## 1. 改动（`GGOApp.RefreshGameUiInner`）
- 新增字段 `string[] uiLastRosterNumber, uiLastRosterReason`（与既有 `uiLastRosterMode/uiLastRosterHold/uiLastRosterLabel` 并列）；新比赛 UI 重建时初始化为 `null`（首帧全部刷新）。
- 名单行号码（`uiRosterDot[i].text = $"#{p.card.NumberLabel}"`）：仅当 `uiLastRosterNumber[i] != p.card.NumberLabel` 时重建字符串并赋值；颜色 `dot.color = view.GetAccent(p.Id)` 仍每刷新更新（struct，无分配）。
- 名单行状态原因（`uiRosterMeta[i].text = p.reason`）：仅当 `uiLastRosterReason[i] != p.reason` 时赋值。
- 效果：每 90ms UI 刷新最多省去 5 次号码字符串插值 + 5 次原因字符串赋值（共 10 次/刷新，约 111 次/秒），前提是号码/原因未变化；不改变显示内容与刷新时机。

## 2. 构建与核心测试（V0.7.39）
- bundleVersion **0.7.39**；Windows 构建 Succeeded 0 errors **71,243,164 bytes**（`artifacts/unity-buildwin-v0739.log`）。
- 核心测试 **484 / 484 PASS**（`artifacts/unity-tests-v0739.log`；本轮未改核心逻辑，沿用 V0.7.38 的 484 项）。

## 3. 性能复测（V0.7.39 构建，1600×900，真实 Windows 构建）
| 演示 | 指标 | V0.7.39 | V0.7.29 对照 | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.69 / 16.70 / 16.72 | 16.71 / 16.68 / 16.72 | 噪声 |
| | steadyAvgMs | 16.85 / 16.80 / 16.77 | 16.89 / 16.79 / 16.77 | 噪声 |
| | steadyMaxMs | 98.44 | 94.19 | +4.25ms（噪声） |
| | hitches | 1/1/1 | 1/1/1 | 不变 |
| | spikes / spikeGc | 2/2/2 / 2/2/2 | 2/2/2 / 2/2/2 | 全部与 GC 同帧 |
| | gcDelta | 36 / 59 / 87（合计 **182**） | 32 / 57 / 85（合计 174） | **+8（+4.6%，噪声）** |
| | peakMemMB | 12.1 / 17.0 / 17.0 | 11.6 / 16.2 / 16.5 | 噪声 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs / steadyMaxMs | 23.72 / 16.99 / 86.75 | 23.72 / 16.99 / 87.13 | 噪声 |
| | hitches / spikes / spikeGc | 1 / 2 / 2 | 1 / 2 / 2 | 全部与 GC 同帧 |
| | gcDelta / peakMemMB | **17** / 11.5 | 16 / 11.6 | +1（噪声） |
| `-longperfdemo` 2×45s | steadyAvgMs / steadyMaxMs | 16.70 / 85.47 | 16.70 / 88.26 | 噪声 |
| | hitches / spikes / spikeGc | 1 / 3 / 3 | 1 / 3 / 3 | 全部与 GC 同帧 |
| | gcDelta / peakMemMB | **167** / 11.5 | 167 / 11.6 | 0 |
| `-longperfdemo90` 2×90s | steadyAvgMs / steadyMaxMs | 16.68 / 91.15 | 16.68 / 87.24 | 噪声 |
| | hitches / spikes / spikeGc | 1 / 3 / 3 | 1 / 2 / 2 | 全部与 GC 同帧 |
| | gcDelta / peakMemMB | **315** / 11.5 | 318 / 11.6 | **−3（−0.9%，噪声）** |

- 结论：**无显著 GC 收益**。长时 2×90s 318→315（−3，约 −0.9%）、2×45s 167→167、短场 174→182（+8，约 +4.6%）、切镜头 16→17（+1），均在噪声范围；稳态平均帧时间 16.68–16.99ms（≈59–60fps）未变；全部稳态尖峰仍与 GC 计数变化同帧（2/2/2、2、3、3）；启动/首帧长帧（hitches=1）仍存在。改动减少冗余字符串赋值，但未改变 GC 次数；保留为无害微优化，不宣称性能提升。
- 日志：`artifacts/unity-player-perf-v0739.log`、`unity-perf-smoke-v0739.log`、`unity-player-camera-v0739.log`、`unity-camera-smoke-v0739.log`、`unity-player-longperf-v0739.log`、`unity-player-longperf90-v0739.log`、`unity-longperf90-smoke-v0739.log`。

## 4. 全量运行时回归（V0.7.39 构建）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.39**；剧情菜单检查含 `PickGloryRoad` | `artifacts/unity-uiflow-write-v0739.log`、`unity-uiflow-read-v0739.log` |
| `-championsdemo -capture` | **91/91 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 精英联赛完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + 传奇之路完整 UI 流程 + 巅峰之路完整 UI 流程 + 荣耀之路完整 UI 流程 + Quests 17/17；用户 slot1 未写入） | `artifacts/unity-v0739-championsdemo.log`、`unity-player-championsdemo-v0739.log`、`artifacts/unity-champions-shots/`（37 张） |
| `-autodemo -half=30` | **15/15 ok**（5:0；shots 13/6、passes 45/40、saves 1/5、skills 19/8、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5） | `artifacts/unity-player-autodemo-v0739.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0739.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 2 次运行均 **8 ok + 1 retry**（首跑 `retry:out_of_range`；复跑 `retry:主动抢断未成功，短暂动作僵直`），每次 `control_demo_complete => ok`；本构建未取得无 retry 的 9/9（主动抢断时机抖动，非失败） | `artifacts/unity-player-control-v0739.log`、`unity-player-control-v0739b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0739.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0739.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0739.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0739.log`、`-read-v0739.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0739.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0739-combodropdemo.log`、`unity-player-combodropdemo-v0739.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0739-combodemo.log`、`unity-player-combodemo-v0739.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0739-learnedsdemo.log`、`unity-player-learnedsdemo-v0739.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

## 5. 局限
- 本轮为**阴性/中性性能实验**：GC 次数无显著下降（长时 2×90s 318→315、2×45s 167→167、短场 174→182、切镜头 16→17），稳态平均帧时间未变；不宣称性能提升。
- 启动/首帧长帧（hitches=1）与对局中稳态偶发尖峰（85–98ms，全部与 GC 同帧）仍为残余观察项；`GC.GetAllocatedBytesForCurrentThread` 在 Unity Editor 返回 0，分配热点未定位。
- `-controldemo` 本构建 2 次运行均出现 1 次主动抢断时机 retry（complete ok），未取得无 retry 的 9/9；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.38 报告（演示中部分比赛比分为 DebugSetScore 设定、未做真人桌面验收）。
