# GGO Match State Machine Design（阶段1）

## 状态
`GGOStage`：Playing / HalfTime / FullTime；`PauseReason`：null / goal / foul / halfTime / fullTime；`PauseUserPaused` 独立于死球。
- 开球：`PlaceForKickoff(kickoffTeam)` → Playing。
- 进球：`CheckGoal` → `RestartTimerMs=Config.goalRestartMs`、`PauseReason="goal"`、`KickoffTeam=1-scoringTeam`；计时结束 `PlaceForKickoff` → Playing。
- 犯规：`ResolveTackle` → `freeKick.untilMs=Config.freeKickMs`、`PauseReason="foul"`；到期发球 → Playing。
- 中场：`HandleClockExpired` Half==1 → HalfTime；`StartSecondHalf` → Half=2、Playing。
- 终场：Half==2 → FullTime；`FinalizeMatch` 只执行一次（Stage 不再 Playing）。
- 用户暂停：`PauseUserPaused` 冻结 Tick，不改变 Stage/PauseReason；恢复后继续。
- 加时/点球：`allowExtraTime`/`allowPenaltyShootout` 仅配置位，`GGOMatchRules.Validate` 明确警告未实现；`halfCount!=2` 警告。
- 终场后 `Tick` 不推进；输入/接管在 Stage!=Playing 时释放。
