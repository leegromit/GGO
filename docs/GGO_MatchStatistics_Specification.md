# GGO Match Statistics Specification（阶段1）

| 统计 | 归属 | 触发 |
|---|---|---|
| 射门/射正 | 球队+球员 | `ExecuteShot`；`PredictBallAtX` 判 onTarget |
| 进球/助攻 | 球队+球员 | `CheckGoal`；助攻来自 `LastPasserId` |
| 传球/成功 | 球队+球员 | `ExecutePass`/`GainFromPassTouch` |
| 短传/直塞/长传 | 球队 | `ExecutePass` 按 `passType` |
| 抢断/成功 | 球队+球员 | `ResolveTackle` |
| 拦截 | 球队+球员 | `GainFromInterception` |
| 扑救 | 球队+球员 | `SaveByKeeper`/`ResolveShieldSave` |
| 犯规/任意球 | 球队 | `ResolveTackle` 犯规分支 |
| 绝招/组合/人机 | 球队+球员 | 技能系统/ExecuteShot |
| 战阵触发 | 球队 | `GGOBattleArraySystem` |
| 换人 | 球队 | `Substitute` |
| 出场时间 | 球员 | `Tick` 对 `isOnField` 累加 `minutesMs` |
| 控球时间 | 球队/球员 | `Tick` 持球/传球在途/射门在途 |

`GGOMatchSummary` 统一汇总；`BuildSummary` 只读 runtime 统计，避免 UI 重复计数。
