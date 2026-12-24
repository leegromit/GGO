# V0.7.20 阶段6 性能优化尝试：比赛 UI 文本引用缓存（消除周期刷新中的 Transform.Find/GetComponentInChildren）——GC 次数/尖峰无显著变化（如实记录）

> 背景：V0.7.19 归因确认稳态偶发尖峰（50–100ms）全部与 GC 计数变化同帧。本轮尝试减少 `RefreshGameUiInner` 每次周期刷新中的 `Transform.Find`/`GetComponentInChildren` 调用（约 23 次 Find + 6 次 GetComponentInChildren/次），观察是否能降低 GC 次数与尖峰。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.20）
- `GGOApp` 新增比赛 UI 文本引用缓存字段：`uiTextCacheRoot`（以 `gameRoot` 引用为键，UI 重建后自动失效）、`uiHomeName`、`uiAwayName`、`uiLeftTitle`、`uiLeaderBadgeText`、`uiBannerRoot`、`uiBannerText`、`uiAceLabel`、`uiTakeoverLabel`、`uiFollowLabel`、`uiTeamAllLabel`、`uiSkillMainLabel`、`uiReuseLabel`、`uiRosterDot[]`、`uiRosterMeta[]`。
- `RefreshGameUiInner` 开头惰性建立缓存（`if (uiTextCacheRoot != gameRoot) { ... }`）；随后刷新改用缓存引用：主/客队名、左侧标题、领队徽章、名单 RowDot/RowMeta、王牌按钮标签、接管/跟随/全队/释放/复刻按钮标签、横幅根与 BannerText。移除未使用的 `RowName`/`extra` Find。
- 行为不变：所有文本内容/颜色/显隐逻辑与原实现一致；仅引用获取方式由每次 Find 改为缓存。
- 版本：bundleVersion **0.7.20**；Windows 构建 **71,199,132 bytes，0 errors**（`artifacts/unity-buildwin-v0720.log`）。核心未改逻辑，沿用 **380/380 PASS**（`artifacts/unity-tests-v0720.log`）。

## 2. 性能对比（V0.7.20 缓存后 vs V0.7.19 基线，同一 1600×900 本机环境）
| 演示 | 指标 | V0.7.19 基线 | **V0.7.20（UI 文本缓存）** | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.73 / 16.72 / 16.69 | 16.73 / 16.73 / 16.75 | 持平 |
| | steadyAvgMs | 16.89 / 16.83 / 16.79 | 16.93 / 16.82 / 16.79 | 持平（噪声） |
| | steadyMaxMs | 87.35 | 86.68 | 持平 |
| | spikes / spikeGc | 3/3/3 / 3/3/3 | 3/3/4 / 3/3/4 | 噪声 |
| | gcDelta | 37 / 66 / 91（合计 194） | 36 / 60 / 91（合计 187） | −7（噪声范围） |
| | peakMemMB | 12.0 / 16.6 / 16.6 | 12.2 / 17.1 / 17.1 | 持平 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs | 23.74 / 16.99 | 23.79 / 17.00 | 持平 |
| | steadyMaxMs | 87.99 | 87.74 | 持平 |
| | spikes / spikeGc | 2 / 2 | 2 / 2 | 持平 |
| | gcDelta | 17 | 17 | 持平 |
| | peakMemMB | 11.6 | 11.5 | 持平 |
| `-longperfdemo` 2×45s | avgMs / steadyAvgMs | 16.76 / 16.70 | 16.76 / 16.70 | 持平 |
| | steadyMaxMs | 86.07 | 86.36 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | gcDelta | 184 | 190 | +6（噪声） |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo90` 2×90s | avgMs / steadyAvgMs | 16.74 / 16.68 | 16.73 / 16.68 | 持平 |
| | steadyMaxMs | 86.62 | 84.24 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | gcDelta | 348 | 348 | 持平 |
| | peakMemMB | 11.6 | 11.6 | 持平 |

- 4 项演示均 `complete ok`；hitches 均为 1（启动/首帧长帧，未变化）；`-perfdemo` maxMs 2870.88、`-camerademo` maxMs 2868.95、`-longperfdemo` maxMs 2861.35、`-longperfdemo90` maxMs 2865.35。
- 日志：`artifacts/unity-perf-smoke-v0720.log`、`unity-camera-smoke-v0720.log`、`unity-longperf-smoke-v0720.log`、`unity-longperf90-smoke-v0720.log` 及对应 `artifacts/unity-player-*-v0720.log`。

## 3. 结论（如实）
- **缓存消除了周期刷新中的 Transform.Find/GetComponentInChildren 调用（CPU 侧清理），但 GC 次数与尖峰没有显著下降**：长时 gcDelta 184→190、348→348；短场 194→187（噪声）；尖峰 3/3/3→3/3/4、2→2、3→3、3→3。差异均在运行波动范围，不能声称 GC 优化收益。
- 稳态平均帧时间保持 16.68–17.00ms（≈59–60fps），未变差；V0.7.20 共 18 个稳态尖峰，18/18 仍与 GC 计数变化同帧（spikeGc=spikes），与 V0.7.19 归因结论一致。
- 说明：GC 分配主要来自每帧字符串插值/Text.text 赋值/引擎事件等，而非 Transform.Find；要显著降低 GC 需做文本脏检查/复用 StringBuilder/减少事件对象分配等更大改动，本轮未做。
- 该缓存作为低风险 CPU 侧清理保留（所有 UI 流程/运行时演示通过，见 §4）；若后续不需要可回退。

## 4. V0.7.20 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.20** | `artifacts/unity-uiflow-write-v0720.log`、`unity-uiflow-read-v0720.log` |
| `-championsdemo -capture` | **26/26 ok**（含两场剧情比赛→收官→Quests 8/8；用户 slot1 未写入） | `artifacts/unity-v0720-championsdemo.log`、`unity-player-championsdemo-v0720.log`、`artifacts/unity-champions-shots/`（10 张） |
| `-autodemo -half=30` | **15/15 ok**（5:2；shots 26/6、passes 21/25、saves 0/13、skills 21/9、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 7） | `artifacts/unity-player-autodemo-v0720.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0720.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，45s） | `artifacts/unity-player-control-v0720.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0720.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0720.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0720.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0720.log`、`-read-v0720.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0720.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0720-combodropdemo.log`、`unity-player-combodropdemo-v0720.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0720-combodemo.log`、`unity-player-combodemo-v0720.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0720-learnedsdemo.log`、`unity-player-learnedsdemo-v0720.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**380/380 PASS**（`artifacts/unity-tests-v0720.log`；本轮未改核心逻辑）。

## 5. 局限
- GC 次数/尖峰无显著下降（差异在噪声范围）；未做文本脏检查/StringBuilder 复用/事件对象池等更大改动。
- 对局中 85–95ms 偶发尖峰（2×90s 约 3 次）与启动/首帧长帧（hitches=1）仍为残余观察项。
- 缓存以 `gameRoot` 引用为键；若未来在比赛 UI 内动态销毁/重建单个文本节点而不重建 gameRoot，需同步失效缓存（当前代码无此路径）。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
