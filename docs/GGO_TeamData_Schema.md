# GGO TeamData Schema（阶段2）

`GGOTeamDef`：teamId/displayName/shortName/englishName/teamLogoText/colorHex/secondaryColorHex/description/coachId/playStyle/unlockCondition/sourceStatus/isUnlocked/playerIds/defaultFormationId/formationIds/tacticIds/skillIds/comboSkillIds/battleArrayIds + 8 项 AI 风格参数（attackAggression/defenseAggression/passingPreference/shootingPreference/dribblePreference/pressingPreference/formationDiscipline/counterAttackPreference）。
- 稳定唯一 teamId；4 可玩 + 5 锁定；锁定队 playerIds/skillIds/formationIds 为空。
- 校验：`GGOTeamDataValidator.Validate(db)`；导出：`GGOTeamDataTools.ExportTeamData`。
