# GGO Attribute System Specification（阶段2）

- 19 项基础属性（0-100）：speed/acceleration/strength/agility/ballControl/dribbling/shooting/shotAccuracy/passing/passAccuracy/defense/tackling/interception/jumping/reaction/goalkeeping/stamina/recovery/tacticalAwareness。
- 特殊属性：`SpecialAttribute { key,label,value,note }`（潜能/斗志/观察/预判/稳定性/团队协作/拦截判断/单手守门等）。
- 成长：`GrowthData { level,xp,xpToNext,growthRate,potential,log }`；`ApplyLevelAttributeGrowth` 对 8 项属性按 growthRate 增长；`SnapshotAttributes` 19 项快照；`skillGrowth` 记录技能使用/等级；`matchHistory` 记录比赛。
- 来源：原作等级建议换算/游戏设计建议；`verificationStatus`/`sourceNote` 标注；`parametersAreOfficial=false` 技能参数。
