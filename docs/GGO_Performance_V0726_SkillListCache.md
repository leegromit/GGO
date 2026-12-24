# V0.7.26 阶段6 性能优化：绝招列表按球员缓存（`GGOSkillSystem.SkillsForPlayer`）——AI/UI 热路径不再每次 new List/AddRange；性能演示 GC 次数无显著变化（噪声范围）

> 背景：V0.7.25 清理了 RowStatus 引用与复刻标签重建。本轮定位到 `GGOSkillSystem.SkillsForPlayer(playerId, includePending)` 每次调用都会 `new List<GGOSkillDef>()` + `new List<string>()` + 三次 `AddRange`，而 AI 决策（GGOBrain 多处）与 UI 刷新（选中详情、SkillShortName）会频繁调用它。本轮按球员缓存结果。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.26）
- `GGOSkillSystem` 新增 `skillCache`（Implemented）与 `skillCachePending`（includePending=true）两个 `Dictionary<string, List<GGOSkillDef>>`。
- `SkillsForPlayer`：先查对应缓存，命中直接返回同一 `List` 实例；未命中时按原逻辑构建（`db.Card` → `skillIds/comboSkillIds/humanMachineSkillIds` → 去重/过滤 Implemented），并写入缓存；未知球员返回空列表并缓存（`playerId == null` 不缓存）。
- 安全性：`db` 不可变；全部调用点（GGOBrain 4 处、GGOApp 选中/技能按钮/演示、测试）均为只读遍历/`Exists`/`FindIndex`/`ConvertAll`，无修改返回列表的调用。
- 核心新增 `V091SkillListCacheTests` 1 项：同一球员重复查询返回同一列表实例（Implemented 与 includePending 分开缓存）、未知球员返回空列表并缓存 → PASS（`a=9 p=9 none=0`）。核心合计 **395 / 395 PASS**（`artifacts/unity-tests-v0726.log`）。
- 版本：bundleVersion **0.7.26**；Windows 构建 **71,208,348 bytes，0 errors**（`artifacts/unity-buildwin-v0726.log`）。

## 2. 性能对比（V0.7.26 缓存后 vs V0.7.25 基线，同一 1600×900 本机环境）
| 演示 | 指标 | V0.7.25 基线 | **V0.7.26（绝招列表缓存）** | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.70 / 16.69 / 16.68 | 16.71 / 16.68 / 16.70 | 持平 |
| | steadyAvgMs | 16.90 / 16.81 / 16.77 | 16.94 / 16.82 / 16.78 | 持平 |
| | steadyMaxMs | 86.45 | 95.84 | 单次尖峰略高（仍在 50–100ms 尖峰带内） |
| | spikes / spikeGc | 2/2/2 / 2/2/2 | 2/2/2 / 2/2/2 | 持平 |
| | gcDelta | 31 / 59 / 88（合计 178） | 31 / 61 / 85（合计 177） | −1（噪声） |
| | peakMemMB | 11.5 / 16.6 / 16.6 | 12.6 / 16.6 / 16.6 | 持平 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs | 23.73 / 16.99 | 23.72 / 16.99 | 持平 |
| | steadyMaxMs | 87.35 | 86.88 | 持平 |
| | spikes / spikeGc | 2 / 2 | 2 / 2 | 持平 |
| | gcDelta | 15 | 16 | +1（噪声） |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo` 2×45s | avgMs / steadyAvgMs | 16.74 / 16.70 | 16.77 / 16.70 | 持平 |
| | steadyMaxMs | 86.96 | 87.65 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | gcDelta | 171 | 166 | −5（约 −2.9%，噪声范围） |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo90` 2×90s | avgMs / steadyAvgMs | 16.71 / 16.68 | 16.77 / 16.69 | 持平 |
| | steadyMaxMs | 88.25 | 87.84 | 持平 |
| | spikes / spikeGc | 2 / 2 | 3 / 3 | 尖峰 2→3 |
| | gcDelta | 329 | 325 | −4（约 −1.2%，噪声范围） |
| | peakMemMB | 11.6 | 11.6 | 持平 |

- 4 项演示均 `complete ok`；hitches 均为 1（启动/首帧长帧，未变化）；`-perfdemo` maxMs 3082.98（启动长帧波动）、`-camerademo` maxMs 2866.47、`-longperfdemo` maxMs 2862.51、`-longperfdemo90` maxMs 2854.80。
- 日志：`artifacts/unity-perf-smoke-v0726.log`、`unity-camera-smoke-v0726.log`、`unity-longperf-smoke-v0726.log`、`unity-longperf90-smoke-v0726.log` 及对应 `artifacts/unity-player-*-v0726.log`。

## 3. 结论（如实）
- **性能演示 GC 次数无显著变化**：perfdemo 178→177（−1）、camerademo 15→16（+1）、longperfdemo 171→166（−5，−2.9%）、longperfdemo90 329→325（−4，−1.2%），均在运行波动范围；相对 V0.7.24（166/319）长时 166/325 亦无明确改善。相对 V0.7.17 基线（203/385）累计下降约 18.2%/15.6%。
- 稳态平均帧时间保持 16.68–16.99ms（≈59–60fps）未变差；全部稳态尖峰仍与 GC 计数变化同帧（spikeGc=spikes：2/2/2、2、3、3）；对局中 86–96ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。
- 本轮改动作为低风险分配清理保留：`SkillsForPlayer` 不再每次调用分配 `List<GGOSkillDef>`/`List<string>`/`AddRange`（AI 决策与 UI 选中详情/SkillShortName 热路径）；核心测试确认同一球员重复查询返回同一实例。性能演示可能未充分覆盖 AI 技能查询密集场景，故 GC 收益未在本次数据中体现。

## 4. V0.7.26 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.26** | `artifacts/unity-uiflow-write-v0726.log`、`unity-uiflow-read-v0726.log` |
| `-championsdemo -capture` | **35/35 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入） | `artifacts/unity-v0726-championsdemo.log`、`unity-player-championsdemo-v0726.log`、`artifacts/unity-champions-shots/`（15 张） |
| `-autodemo -half=30` | 首跑 **14 ok + 1 fail**（`manual_fire_shot_cast => fail:动作硬直中`，时机抖动）；复跑 **15/15 ok**（3:2；shots 14/6、passes 33/32、saves 0/5、skills 19/6、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 5） | `artifacts/unity-player-autodemo-v0726.log`、`unity-player-autodemo-v0726b.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0726.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，20s） | `artifacts/unity-player-control-v0726.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0726.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0726.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0726.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0726.log`、`-read-v0726.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0726.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0726-combodropdemo.log`、`unity-player-combodropdemo-v0726.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0726-combodemo.log`、`unity-player-combodemo-v0726.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0726-learnedsdemo.log`、`unity-player-learnedsdemo-v0726.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**395/395 PASS**（`artifacts/unity-tests-v0726.log`；新增 1 项绝招列表缓存断言）。

## 5. 局限
- 性能演示 GC 次数无显著变化（−1/+1/−5/−4，噪声范围）；可能未充分覆盖 AI 技能查询密集场景；未做技能查询次数计数/分配量精确测量。
- 缓存假设 `db` 不可变且调用方不修改返回列表（已核对全部调用点）；若未来新增修改返回列表的调用方需改为返回副本。
- `-autodemo` 首跑出现 1 次 `manual_fire_shot_cast` 时机失败（动作硬直中），复跑 15/15 通过；属既有偶发抖动。
- 对局中 86–96ms 偶发尖峰（2×90s 约 3 次）与启动/首帧长帧（hitches=1）仍为残余观察项。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
