# GGO Test Baseline Report（阶段0/当前 V0.5）

- 核心测试：**200/200 通过**（原 193 + 7 项 V0.5 阶段1/2测试）；日志 `artifacts/unity-tests-v05-1.log`。
- Windows 构建：**Succeeded，0 errors**，70,890,468 bytes；日志 `artifacts/unity-buildwin-v05-1.log`。
- 自动演示：**15/15**；比分 3:1；射门 9/5、传球 23/17、扑救 0/4、绝招 17/7、战阵 3、进球事件 4；日志 `artifacts/unity-player-v05-1.log`。
- 补充演示：**14/14**；神盾本次失败神盾 confidence=43.9；日志 `artifacts/unity-player-feature-v05.log`。
- 姓名牌回归：**8/8**；日志 `artifacts/unity-player-name-v05.log`。
- 实时操控演示：**8/9**（抢断 `retry:out_of_range`；其余 ok）；日志 `artifacts/unity-player-control-v05b.log`。
- 多球队演示：V0.4.1.1 基线 8/8；V0.5 未重跑。
- 四队矩阵：36 场（12 有序对阵 × 3 种子）；`artifacts/unity-v041-matrix.json`。
- 数据校验：`GGO_TEAM_DATA_VALIDATION_OK teams=9 cards=22 skills=52`；`artifacts/unity-team-data-validation.json`。
- 自动演示/夹具与自然比赛数据分开记录；矩阵为自然 AI 对战（applyGrowth=false）。
