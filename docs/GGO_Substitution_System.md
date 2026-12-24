# GGO Substitution System（阶段1）

- 统一入口：`GGOMatchEngine.Substitute(int teamIndex, string outPlayerId, string inPlayerId)`；teamIndex 0/1 均支持。
- 校验：Stage==Playing 且 PauseReason==null；`team.substitutionsUsed < Config.maxSubstitutions`；换下者在场；换上者在 `team.bench`；门将只能换门将。
- 执行：继承 `slotIndex/slot/pos/heading`；重建 runtime 属性；释放被换下球员控制权；球权清理；`team.bench` 交换；team0 更新战箱；`substitutionsUsed++`；Emit `substitution`。
- 替补来源：`BuildTeam` 为双方球队从 `def.playerIds` 中未首发者建立 bench；赤足 7 人可换 2 人；柏亚斯/森巴/三狮 5 人无已核实替补（请求被拒绝）。
- 测试：V0.5 新增对手换人成功、次数上限拒绝、位置/控制权/统计验证；原 `mid_match_substitution` 仍通过。
