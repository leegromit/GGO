# V0.7.29 阶段6 性能优化：缓存按钮背景 Image 与阵型 id（消除周期刷新中的 GetComponent<Image>() 与 name.Replace 字符串分配）——GC 次数无显著变化（噪声范围）

> 背景：V0.7.26 缓存绝招列表后，本轮继续清理 `RefreshGameUiInner` 周期刷新中的剩余查找/分配：战术按钮 9 个、阵型按钮 3 个、镜头按钮 3 个、接管/全队/复刻按钮每刷新调用 `GGOUiKit.Bg(btn)`（`GetComponent<Image>()`）；阵型按钮每刷新 `name.Replace("Formation_", "")` 分配字符串；复刻按钮 `GGOUiKit.SetBtn` 每刷新再调用 `Bg` + `LabelOf`。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.29）
- `GGOApp` 新增缓存字段：`uiTacticBg[]`、`uiFormationBg[]`、`uiCamBg[]`、`uiTakeoverBg`、`uiTeamAllBg`、`uiReuseBg`、`uiFormationIds[]`。
- 在 `uiTextCacheRoot != gameRoot` 缓存重建块中一次性建立：战术按钮 9 个背景 Image、阵型按钮 3 个背景 Image 与阵型 id（`name.Replace("Formation_", "")` 只做一次）、镜头按钮 3 个背景 Image、接管/全队/复刻按钮背景 Image。
- `RefreshGameUiInner` 改用缓存引用：战术按钮颜色（`uiTacticBg[i].color`）、阵型按钮颜色（`uiFormationBg[i].color`，阵型查找用 `uiFormationIds[i]`）、接管按钮（`uiTakeoverBg.color`）、全队按钮（`uiTeamAllBg.color`）、镜头按钮（`uiCamBg[i].color`）；复刻按钮改为直接设置 `btnReuseSkill.interactable`、`uiReuseBg.color`、`uiReuseLabel.color`（不再调用 `GGOUiKit.SetBtn` 的 `Bg`+`LabelOf`）。
- 版本：bundleVersion **0.7.29**；Windows 构建 **71,215,004 bytes，0 errors**（`artifacts/unity-buildwin-v0729.log`）。核心未改逻辑，沿用 **409/409 PASS**（`artifacts/unity-tests-v0729.log`）。

## 2. 性能对比（V0.7.29 缓存后 vs V0.7.26 基线，同一 1600×900 本机环境）
| 演示 | 指标 | V0.7.26 基线 | **V0.7.29（按钮背景/阵型 id 缓存）** | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.71 / 16.68 / 16.70 | 16.71 / 16.68 / 16.72 | 持平 |
| | steadyAvgMs | 16.94 / 16.82 / 16.78 | 16.89 / 16.79 / 16.77 | 持平 |
| | steadyMaxMs | 95.84 | 94.19 | 持平 |
| | spikes / spikeGc | 2/2/2 / 2/2/2 | 2/2/2 / 2/2/2 | 持平 |
| | gcDelta | 31 / 61 / 85（合计 177） | 32 / 57 / 85（合计 174） | −3（噪声） |
| | peakMemMB | 12.6 / 16.6 / 16.6 | 11.6 / 16.2 / 16.5 | 持平 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs | 23.72 / 16.99 | 23.72 / 16.99 | 持平 |
| | steadyMaxMs | 86.88 | 87.13 | 持平 |
| | spikes / spikeGc | 2 / 2 | 2 / 2 | 持平 |
| | gcDelta | 16 | 16 | 持平 |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo` 2×45s | avgMs / steadyAvgMs | 16.77 / 16.70 | 16.73 / 16.70 | 持平 |
| | steadyMaxMs | 87.65 | 88.26 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | gcDelta | 166 | 167 | +1（噪声） |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo90` 2×90s | avgMs / steadyAvgMs | 16.77 / 16.69 | 16.71 / 16.68 | 持平 |
| | steadyMaxMs | 87.84 | 87.24 | 持平 |
| | spikes / spikeGc | 3 / 3 | 2 / 2 | 尖峰 3→2 |
| | gcDelta | 325 | 318 | −7（约 −2.2%，噪声范围） |
| | peakMemMB | 11.6 | 11.6 | 持平 |

- 4 项演示均 `complete ok`；hitches 均为 1（启动/首帧长帧，未变化）；`-perfdemo` maxMs 3072.83（启动长帧波动）、`-camerademo` maxMs 2871.73、`-longperfdemo` maxMs 2870.08、`-longperfdemo90` maxMs 2863.66。
- 日志：`artifacts/unity-perf-smoke-v0729.log`、`unity-camera-smoke-v0729.log`、`unity-longperf-smoke-v0729.log`、`unity-longperf90-smoke-v0729.log` 及对应 `artifacts/unity-player-*-v0729.log`。

## 3. 结论（如实）
- **性能演示 GC 次数无显著变化**：perfdemo 177→174（−3）、camerademo 16→16、longperfdemo 166→167（+1）、longperfdemo90 325→318（−7，约 −2.2%），均在运行波动范围；相对 V0.7.17 基线（203/385）累计下降约 17.7%/17.4%。
- 稳态平均帧时间保持 16.68–16.99ms（≈59–60fps）未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、2）；对局中 87–94ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。
- 本轮改动作为低风险 CPU 侧清理保留：每刷新减少约 20 次 `GetComponent<Image>()`（战术 9 + 阵型 3 + 镜头 3 + 接管/全队/复刻 3 + SetBtn 内 Bg/LabelOf）与 3 次 `name.Replace("Formation_", "")` 字符串分配；GC 收益未在本次数据中显著体现。

## 4. V0.7.29 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.29** | `artifacts/unity-uiflow-write-v0729.log`、`unity-uiflow-read-v0729.log` |
| `-championsdemo -capture` | **46/46 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + 世界之路完整 UI 流程 + Quests 10/10；用户 slot1 未写入） | `artifacts/unity-v0729-championsdemo.log`、`unity-player-championsdemo-v0729.log`、`artifacts/unity-champions-shots/`（19 张） |
| `-autodemo -half=30` | 首跑 **14 ok + 1 fail**（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）；复跑 **15/15 ok**（4:0；shots 14/2、passes 44/51、saves 1/3、skills 15/9、combos 1/0、hm 1/0、arrayEvents 2、goalEvents 4） | `artifacts/unity-player-autodemo-v0729.log`、`unity-player-autodemo-v0729b.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0729.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 2 次运行均 **8 ok + 1 retry**（`retry:out_of_range`、`retry:距离持球者过远（需 ≤0.20m）`），每次 `control_demo_complete => ok`；本构建未取得无 retry 的 9/9（主动抢断时机抖动，非失败） | `artifacts/unity-player-control-v0729.log`、`unity-player-control-v0729b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0729.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0729.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0729.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0729.log`、`-read-v0729.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0729.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0729-combodropdemo.log`、`unity-player-combodropdemo-v0729.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、maxVy 4.30m/s、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0729-combodemo.log`、`unity-player-combodemo-v0729.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0729-learnedsdemo.log`、`unity-player-learnedsdemo-v0729.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**409/409 PASS**（`artifacts/unity-tests-v0729.log`；本轮未改核心逻辑）。

## 5. 局限
- 性能演示 GC 次数无显著变化（−3/0/+1/−7，噪声范围）；未做分配量精确测量。
- 缓存以 `gameRoot` 引用为键；若未来在比赛 UI 内动态替换按钮节点而不重建 gameRoot，需同步失效缓存（当前代码无此路径）。
- `-autodemo` 首跑出现 1 次 `manual_fire_shot_cast` 时机失败（动作硬直中），复跑 15/15 通过；`-controldemo` 2 次运行均出现 1 次主动抢断时机 retry（complete ok）；均属既有偶发抖动。
- 对局中 87–94ms 偶发尖峰（2×90s 约 2–3 次）与启动/首帧长帧（hitches=1）仍为残余观察项。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
