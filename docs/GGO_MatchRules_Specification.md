# GGO Match Rules Specification（阶段1）

| 规则 | 配置 | 当前实现 |
|---|---|---|
| 比赛时长 | `halfSeconds` | 每半场秒数；2 半场 |
| 半场数量 | `halfCount`（默认2） | 仅支持 2；其他值警告 |
| 中场休息 | `Stage=HalfTime` | 手动开始下半场 |
| 开球权 | `KickoffTeam` | 开场 0；进球后对方开球 |
| 进球判定 | 球门线/门宽/门高 | `CheckGoal`；`goalRestartMs` 恢复 |
| 球出界 | 围挡回弹 | 无正式界外球/角球 |
| 犯规/任意球 | `freeKickMs` | 抢断失败概率犯规；任意球发球 |
| 点球 | `allowPenaltyShootout` | 仅配置位，未实现 |
| 加时 | `allowExtraTime` | 仅配置位，未实现 |
| 换人 | `maxSubstitutions`（默认3） | 统一接口 teamIndex 0/1；死球/停表不可换 |
| 结束条件 | 2 半场时间到 | FullTime + 结算一次 |

未实现/未核实规则明确标记，不伪装完整：越位、界外球、角球、点球、黄红牌、补时、加时、点球大战。
