# GGO Data Validation Report（阶段2）

- 工具：`GGO.EditorTools.GGOTeamDataTools.ValidateAndLog`；结果 `GGO_TEAM_DATA_VALIDATION_OK teams=10 cards=54 skills=76`；`artifacts/unity-team-data-validation.json` errors=[]。
- 核心测试 `V0.5 阶段2 球队/球员资料库校验：无重复 ID/无效引用/归属错误` 通过。
- 校验项：9 队（5 可玩 + 4 锁定）、54 战卡、76 技能、20 阵型、9 战阵；可玩队 5 人含门将；锁定队无虚构球员；眼镜蛇 6/战盾 12 无号码重复；技能 owner/participant 引用有效；技能来源状态非空且 parametersAreOfficial=false。
