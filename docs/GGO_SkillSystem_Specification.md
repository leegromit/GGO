# GGO Skill System Specification（阶段4，部分）

- 统一数据：`GGOSkillDef`（skillId/skillName/skillType/effectKind/ownerPlayerIds/energyCost/cooldown/description/sourceStatus/implementationStatus/effectConfig 字段/triggerCondition/movementEffect/ballPhysicsEffect）。
- 类型：Shot/Pass/Dribble/Defense/Keeper/HumanMachine/Combo；效果：Shot/Pass/Dribble/Defense/Keeper/Block/ComboShot/ComboTackle/ComboDribble。
- 消费：`GGOSkillSystem.CheckEligibility/Activate/Update/ExecutePending`；`GGOMatchEngine` 消费射门/传球/盘带/防守/门将/组合/人机合一参数。
- 当前 96 技能；`EffectPendingVerification` 仍保留：复制术、复刻术、狙击轨迹、剑道连击波（二刀流）、火狮爪阵、三人蜂群迭影射球等（工程近似，不宣称完整原作效果）。
- 已核实真实参数（V0.5.13 测试）：曲坠弹地射球（抬升/弧线/球速/射程）、极地急转（盘带速度/转向/抗抢断）、全弯月扫堂/弯月扫堂腿（范围/成功率/拦截半径）、黑暗神盾（覆盖/轨迹改变/非原版信心缩放）。
