# GGO Arena 自主开发 CHANGELOG

## V0.5.0（2026-12-24，阶段0-2）
- 新增 `GGOMatchRules`：半场数/死球恢复/换人上限/加时/点球规则位校验与明确警告。
- `GGOMatchConfig` 新增 halfCount/goalRestartMs/freeKickMs/maxSubstitutions/allowExtraTime/allowPenaltyShootout。
- `GGOMatchEngine.Substitute` 支持 teamIndex 0/1、换人次数上限、位置继承、控制权释放、球队统计。
- `GGOMatchEngine` 统计新增 fouls/freeKicks/assists/substitutions、球员 assists/minutesMs。
- 新增 `GGOTeamDataValidator`、`GGOTeamDataTools`（菜单 GGO/Data）。
- 新增 7 项 V0.5 核心测试；核心 200/200。
- 新增阶段0/1/2审计与规范报告；建立自主开发管理目录。

## V0.5.1（2026-12-24，阶段3 探戈接入）
- 新增阿根廷探戈队：5 战卡、5 技能、2 阵型、2 战术；球队选择覆盖层 5 可玩 + 4 锁定。
- 核心测试 202/202；构建 70,903,892 bytes。

## V0.5.2（2026-12-24）
- 修复实时操控演示抢断追击选择/接管硬直等待；操控演示 9/9。

## V0.5.3（2026-12-24）
- 新增日本飞鸟队：5 战卡/4 技能/2 阵型；可玩 6 支 + 锁定 3 支。
- 核心测试 204/204；构建 70,916,912 bytes。

## V0.5.4（2026-12-24）
- 新增新加坡多哈哥队：5 战卡/3 技能/2 阵型/火狮爪阵组合；可玩 7 支 + 锁定 2 支。
- 核心测试 206/206；构建 70,928,080 bytes。

## V0.5.5（2026-12-24）
- 新增浅三亚修罗门队：7 战卡/10 技能/2 阵型/幽灵战阵；可玩 8 支 + 锁定 1 支。
- 神盾判定泛化为 coverageRadius，支持黑暗神盾；复制术标记工程近似。
- 核心测试 208/208；构建 70,949,292 bytes。

## V0.5.6（2026-12-24）
- 新增神盾队：5 新战卡 + 共享战盾；神盾技能/2 阵型/精密防守/高空战术；9 支现有球队全部可玩。
- 数据校验支持共享战卡 originalTeamId 归属；核心 210/210；构建 70,957,856 bytes。
