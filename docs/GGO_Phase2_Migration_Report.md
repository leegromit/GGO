# GGO Phase2 Migration Report（阶段2）

- 现有球队已统一使用 `GGOTeamDef`/`GGOCard`/`GGOFormationDef`/`GGOSkillDef`/`GGOBattleArrayDef`；5 支可玩（赤足/柏亚斯/森巴/三狮/探戈）+ 4 支锁定（飞鸟/多哈哥/修罗门/神盾）。
- 迁移未丢失球员成长/历史：`ggo_growth.json` 按 playerId 读取；`applyGrowth=false` 矩阵不写成长；核心测试验证不同球队成长隔离。
- 数据校验 errors=0；导出工具生成 `artifacts/unity-team-data-export.json`。
- 未迁移/未接入：探戈/飞鸟/多哈哥/修罗门/神盾仍锁定；第一部其他球队未收录；新队领队/替补/组合/独立战阵待核实。
