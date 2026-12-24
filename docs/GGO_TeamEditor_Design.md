# GGO Team Editor Design（阶段2）

- 当前工作流：`GGODatabaseSeeder`（Editor 种子）→ `GGOProjectBuilder.BuildAll` 生成 `Assets/Resources/GGOConfigDatabase.asset` 等。
- 已提供 Editor 菜单 `GGO/Data/Validate Team Database`（校验并写 `artifacts/unity-team-data-validation.json`）与 `GGO/Data/Export Team Data JSON`（导出 `artifacts/unity-team-data-export.json`）。
- 校验覆盖：重复 teamId/playerId/skillId/formationId/arrayId、球员归属、阵型/战术/技能/组合/战阵/领队引用、可玩队 5 人含门将、锁定队无球员、号码重复、技能 owner/participant 引用、技能来源状态/非官方参数。
- 后续可扩展为可视化 EditorWindow/JSON 导入；当前不重写 Seeder。
