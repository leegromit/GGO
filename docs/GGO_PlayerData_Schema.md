# GGO PlayerData Schema（阶段2）

`GGOCard`：playerId/displayName/englishName/teamId/jerseyNumber/jerseyNumberText/position/generation/playerType/controllerId/personalityTitle/Description/isCore/isReserve/isLateJoin/verificationStatus/sourceNote/modelKey/animationSet/boxId/19 项属性/specialAttributes/skillIds/comboSkillIds/humanMachineSkillIds/growth/skillGrowth/matchHistory/originalTeamId/joinedTeamId/originalJerseyNumber/worldCupJerseyNumber/numberStatus/aiArchetype/confidenceNote。
- 球员归属 teamId；号码可配置（眼镜蛇固定6、战盾固定12）；属性与 AI 个性（GGOBrain.Profiles）独立；技能按 ID 关联；成长按 playerId 绑定。
- 校验：重复 playerId、归属、技能引用、号码重复、技能 owner 引用。
