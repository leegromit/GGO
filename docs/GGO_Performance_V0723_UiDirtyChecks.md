# V0.7.23 阶段6 性能优化：比赛 UI 文本脏检查（仅显示值变化时重建字符串/赋值 Text.text）——长时 GC 次数较 V0.7.20 再降约 5–9%

> 背景：V0.7.19 归因确认稳态偶发尖峰全部与 GC 计数变化同帧；V0.7.20 UI 文本引用缓存消除了 Transform.Find/GetComponentInChildren，但 GC 次数/尖峰无显著下降。本轮进一步对周期刷新中的高频文本做**脏检查**：缓存上次显示值，仅当值变化时才做字符串插值并赋值 `Text.text`，减少每 90ms 一次的冗余字符串分配。**未改玩法/数值/核心规则。**

## 1. 代码改动（V0.7.23）
- `GGOApp` 新增脏检查缓存字段：`uiLastScoreHome/Away`、`uiLastClockKey`、`uiLastPossHome/Away`、`uiLastShotsHome/Away`、`uiLastSotHome/Away`、`uiLastSkillHome/Away`、`uiLastComboHome`、`uiLastHmHome`、`uiLastSavesHome/Away`、`uiLastFeedCount`、`uiLastRosterMode[]`、`uiLastRosterHold[]`、`uiLastRosterLabel[]`、`uiLastHomeDef`、`uiLastAwayDef`、`uiLastLeaderName`、`uiLastLeaderStyle`；在 `uiTextCacheRoot != gameRoot` 缓存重建块中全部重置（确保新比赛首帧全部刷新）。
- `RefreshGameUiInner` 脏检查范围：
  - 比分 `scoreText`：仅当 `me.score/opp.score` 变化时重建 `"{home} : {away}"`。
  - 时钟 `clockText`：以 `(Stage, Half, 显示秒)` 组成 `clockKey`，仅当 key 变化时重建（练习模式按整秒、比赛按剩余秒；HT/FT 仅阶段变化时更新）。
  - 控球率 `possText`：按四舍五入后的主/客百分比比较，仅变化时重建。
  - 射门/射正 `shotsText`：仅当 shots/shotsOnTarget 任一变化时重建。
  - 领队徽章 `uiLeaderBadgeText`：仅当 `ActiveLeader.displayName/style` 变化时重建。
  - 统计行 `leaderText`：仅当 skillUses/comboUses/humanMachineUses/saves 任一变化时重建。
  - 主/客队名与左侧标题：仅当 `me.def/opp.def` 引用变化时重建。
  - 名单状态 `rosterStatus[i]`：按行缓存 `(mode, holding, slot.label)`，仅变化时重建带颜色标签的字符串。
  - 战报流 `feedItems[0..2]`：仅当 `engine.Feed.Count` 变化时重建 3 行。
- 未改：技能卡/战术摘要/人机合一/对手分析等仍按原逻辑每刷新重建（本轮未纳入脏检查）。
- 版本：bundleVersion **0.7.23**；Windows 构建 **71,206,812 bytes，0 errors**（`artifacts/unity-buildwin-v0723.log`）。核心未改逻辑，沿用 **394/394 PASS**（`artifacts/unity-tests-v0723.log`）。

## 2. 性能对比（V0.7.23 脏检查后 vs V0.7.20 基线，同一 1600×900 本机环境）
| 演示 | 指标 | V0.7.20 基线 | **V0.7.23（文本脏检查）** | 变化 |
|---|---|---|---|---|
| `-perfdemo` 3 场 2×5s | avgMs | 16.73 / 16.73 / 16.75 | 16.75 / 16.68 / 16.71 | 持平 |
| | steadyAvgMs | 16.93 / 16.82 / 16.79 | 16.91 / 16.81 / 16.78 | 持平 |
| | steadyMaxMs | 86.68 | 87.13 | 持平 |
| | spikes / spikeGc | 3/3/4 / 3/3/4 | 3/3/3 / 3/3/3 | 持平（噪声） |
| | gcDelta | 36 / 60 / 91（合计 187） | 36 / 65 / 93（合计 194） | +7（短场噪声，无明确下降） |
| | peakMemMB | 12.2 / 17.1 / 17.1 | 12.2 / 16.6 / 16.6 | 持平 |
| `-camerademo` 12 次切镜头 | avgMs / steadyAvgMs | 23.79 / 17.00 | 23.69 / 16.98 | 持平 |
| | steadyMaxMs | 87.74 | 86.62 | 持平 |
| | spikes / spikeGc | 2 / 2 | 2 / 2 | 持平 |
| | gcDelta | 17 | 15 | −2 |
| | peakMemMB | 11.5 | 11.6 | 持平 |
| `-longperfdemo` 2×45s | avgMs / steadyAvgMs | 16.76 / 16.70 | 16.73 / 16.70 | 持平 |
| | steadyMaxMs | 86.36 | 86.20 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | **gcDelta** | **190** | **173** | **−17（约 −8.9%）** |
| | peakMemMB | 11.6 | 11.6 | 持平 |
| `-longperfdemo90` 2×90s | avgMs / steadyAvgMs | 16.73 / 16.68 | 16.76 / 16.69 | 持平 |
| | steadyMaxMs | 84.24 | 85.30 | 持平 |
| | spikes / spikeGc | 3 / 3 | 3 / 3 | 持平 |
| | **gcDelta** | **348** | **331** | **−17（约 −4.9%）** |
| | peakMemMB | 11.6 | 11.6 | 持平 |

- 4 项演示均 `complete ok`；hitches 均为 1（启动/首帧长帧，未变化）；`-perfdemo` maxMs 2881.61、`-camerademo` maxMs 2861.11、`-longperfdemo` maxMs 2868.21、`-longperfdemo90` maxMs 2865.01。
- 日志：`artifacts/unity-perf-smoke-v0723.log`、`unity-camera-smoke-v0723.log`、`unity-longperf-smoke-v0723.log`、`unity-longperf90-smoke-v0723.log` 及对应 `artifacts/unity-player-*-v0723.log`。

## 3. 结论（如实）
- **长时对局 GC 次数进一步下降**：2×45s 190→173（−17，−8.9%）、2×90s 348→331（−17，−4.9%）；相对 V0.7.17 基线（203/385）累计下降约 14.8%/14.0%（V0.7.18 节流 + V0.7.23 脏检查）。
- **短场 `-perfdemo` gcDelta 合计 187→194 略升**（36/65/93 vs 36/60/91），属短窗口噪声，不能据此声称短场 GC 下降；`-camerademo` 17→15（−2）。
- 稳态平均帧时间保持 16.69–16.98ms（≈59–60fps）未变差；稳态尖峰次数未变（3/3/3、2、3、3），全部仍与 GC 计数变化同帧（spikeGc=spikes），与 V0.7.19 归因一致；对局中 85–87ms 偶发尖峰与启动/首帧长帧（hitches=1）仍为残余观察项。
- 脏检查仅覆盖比分/时钟/控球/射门/领队徽章/统计行/队名标题/名单状态/战报流；技能卡、战术摘要、人机合一、对手分析等仍每刷新重建，进一步降低 GC 需继续扩大脏检查范围或复用 StringBuilder。

## 4. V0.7.23 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.23** | `artifacts/unity-uiflow-write-v0723.log`、`unity-uiflow-read-v0723.log` |
| `-championsdemo -capture` | **35/35 ok**（冠军联赛杯 UI 全流程 + 世界冠军杯完整 UI 流程 + 冠军之路完整 UI 流程 + Quests 9/9；用户 slot1 未写入） | `artifacts/unity-v0723-championsdemo.log`、`unity-player-championsdemo-v0723.log`、`artifacts/unity-champions-shots/`（15 张） |
| `-autodemo -half=30` | **15/15 ok**（5:0；shots 20/3、passes 25/21、saves 2/7、skills 19/7、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 5） | `artifacts/unity-player-autodemo-v0723.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0723.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry，29s） | `artifacts/unity-player-control-v0723.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0723.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0723.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0723.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0723.log`、`-read-v0723.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0723.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0723-combodropdemo.log`、`unity-player-combodropdemo-v0723.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0723-combodemo.log`、`unity-player-combodemo-v0723.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0723-learnedsdemo.log`、`unity-player-learnedsdemo-v0723.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：**394/394 PASS**（`artifacts/unity-tests-v0723.log`；本轮未改核心逻辑）。

## 5. 局限
- GC 次数下降幅度有限（长时较 V0.7.20 −4.9%～−8.9%）；短场 `-perfdemo` gcDelta 无明确下降（噪声）。
- 脏检查仅覆盖部分高频文本；技能卡/战术摘要/人机合一/对手分析等仍每刷新重建；未做 StringBuilder 复用/事件对象池。
- 对局中 85–87ms 偶发尖峰（2×90s 约 3 次）与启动/首帧长帧（hitches=1）仍为残余观察项。
- 文本更新仍受 90ms 周期刷新节流；动作触发的显式 RefreshGameUi 仍即时；仅通过自动化 UI 流程/截图验证，未做真人视觉验收/多分辨率对比。
- 性能数据为本机单次测量；未做多硬件/多分辨率复测。
