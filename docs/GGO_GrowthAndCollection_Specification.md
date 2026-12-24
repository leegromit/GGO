# GGO Growth And Collection Specification（阶段4，部分）

- 球队档案：`GGOTeamArchive`（teamId/matches/wins/draws/losses/goalsFor/goalsAgainst/trophies/unlockedPlayerIds/unlockedSkillIds/history）。
- `GGOCollectionSystem`：GetArchive/RecordTeamMatch/UnlockPlayer/UnlockSkill/AddTrophy；按球队隔离，历史最多保留 50 条。
- 收集/解锁：球员/技能解锁去重，写入 `GGOPlayerProfile.unlockedPlayerIds/unlockedSkillIds` 与对应球队档案；奖杯计入 trophies/history。
- 持久化：`GGOSaveData.teamArchives` 随统一存档校验/备份/恢复。
- 已接入：终场 RecordActiveTeamArchive 自动把双方比赛结果写入球队档案（场次/胜平负/进失球/历史）；新星杯冠军自动为冠军球队添加奖杯。已接入：主菜单“球队档案 / 资料库”显示金币/解锁球员/技能/任务进度，以及各球队档案（场次/胜平负/进失球/奖杯/解锁/历史条数）。已接入：球队档案界面新增“球员成长 / 技能熟练度”区，显示有成长记录球员的等级/XP/技能成长项数（最多 3 名）。已接入（V0.6.2）：档案界面在成长球员列表下方显示首个成长球员的逐技能熟练度明细（技能名/等级/熟练加成百分比/使用次数，最多 3 项，空则提示 Lv1 无加成）。尚未完成：更多收集内容/完整成长曲线展示/可翻页球员明细。
# GGO Growth And Collection Specification（阶段4，部分）

- 球队档案：`GGOTeamArchive`（teamId/matches/wins/draws/losses/goalsFor/goalsAgainst/trophies/unlockedPlayerIds/unlockedSkillIds/history）。
- `GGOCollectionSystem`：GetArchive/RecordTeamMatch/UnlockPlayer/UnlockSkill/AddTrophy；按球队隔离，历史最多保留 50 条。
- 收集/解锁：球员/技能解锁去重，写入 `GGOPlayerProfile.unlockedPlayerIds/unlockedSkillIds` 与对应球队档案；奖杯计入 trophies/history。
- 持久化：`GGOSaveData.teamArchives` 随统一存档校验/备份/恢复。
- 已接入：终场 RecordActiveTeamArchive 自动把双方比赛结果写入球队档案（场次/胜平负/进失球/历史）；新星杯冠军自动为冠军球队添加奖杯。已接入：主菜单“球队档案 / 资料库”显示金币/解锁球员/技能/任务进度，以及各球队档案（场次/胜平负/进失球/奖杯/解锁/历史条数）。已接入：球队档案界面新增“球员成长 / 技能熟练度”区，显示有成长记录球员的等级/XP/技能成长项数（最多 3 名）。已接入（V0.6.2）：档案界面在成长球员列表下方显示首个成长球员的逐技能熟练度明细（技能名/等级/熟练加成百分比/使用次数，最多 3 项，空则提示 Lv1 无加成）。尚未完成：更多收集内容/完整成长曲线展示/可翻页球员明细。

## V0.6.0 成长持久化接入（统一存档）
- 新增 `GGOProgressBridge`：Snapshot/Apply/CaptureInto/ResetTo；把战卡等级、XP、19 项属性快照、技能熟练度（SkillGrowthData: skillId/skillName/level/xp/uses）、战卡比赛历史、成长日志与 `GGOSaveData.growth` 统一读写。
- GGOApp：启动快照 `baselineGrowth`；`LoadGrowth` 改为从统一存档 slot1 读取（旧 `ggo_growth.json` 仅作为迁移来源）；终场 `SaveGrowth` 与退出 `OnApplicationQuit` 把成长写回统一存档 slot1（不再只写日志）；`继续游戏` 读档后 `GGOProgressBridge.Apply` 恢复成长；`开始新游戏` 先 `ResetTo(baselineGrowth)` 避免上一存档成长泄漏。
- 新增 6 项 V0.6 阶段4测试：成长快照写入统一存档含技能熟练度/历史/属性；重置回初始值；读档恢复潜龙 Lv/技能 fire_shot/历史；球队成长隔离（森巴无极不被赤足覆盖）；新游戏重置成长到基线；旧版成长迁移后统一存档可恢复（森巴无极 Lv4/技能 Lv3/历史）。
- 核心测试 267/267；Windows 构建 71,078,056 bytes 0 errors；真实退出重启 write/read 2/2；分项成长恢复仍待更多界面/实战验收（如球员技能等级在比赛中的数值效果）。
# GGO Growth And Collection Specification（阶段4，部分）

- 球队档案：`GGOTeamArchive`（teamId/matches/wins/draws/losses/goalsFor/goalsAgainst/trophies/unlockedPlayerIds/unlockedSkillIds/history）。
- `GGOCollectionSystem`：GetArchive/RecordTeamMatch/UnlockPlayer/UnlockSkill/AddTrophy；按球队隔离，历史最多保留 50 条。
- 收集/解锁：球员/技能解锁去重，写入 `GGOPlayerProfile.unlockedPlayerIds/unlockedSkillIds` 与对应球队档案；奖杯计入 trophies/history。
- 持久化：`GGOSaveData.teamArchives` 随统一存档校验/备份/恢复。
- 已接入：终场 RecordActiveTeamArchive 自动把双方比赛结果写入球队档案（场次/胜平负/进失球/历史）；新星杯冠军自动为冠军球队添加奖杯。已接入：主菜单“球队档案 / 资料库”显示金币/解锁球员/技能/任务进度，以及各球队档案（场次/胜平负/进失球/奖杯/解锁/历史条数）。已接入：球队档案界面新增“球员成长 / 技能熟练度”区，显示有成长记录球员的等级/XP/技能成长项数（最多 3 名）。已接入（V0.6.2）：档案界面在成长球员列表下方显示首个成长球员的逐技能熟练度明细（技能名/等级/熟练加成百分比/使用次数，最多 3 项，空则提示 Lv1 无加成）。尚未完成：更多收集内容/完整成长曲线展示/可翻页球员明细。
# GGO Growth And Collection Specification（阶段4，部分）

- 球队档案：`GGOTeamArchive`（teamId/matches/wins/draws/losses/goalsFor/goalsAgainst/trophies/unlockedPlayerIds/unlockedSkillIds/history）。
- `GGOCollectionSystem`：GetArchive/RecordTeamMatch/UnlockPlayer/UnlockSkill/AddTrophy；按球队隔离，历史最多保留 50 条。
- 收集/解锁：球员/技能解锁去重，写入 `GGOPlayerProfile.unlockedPlayerIds/unlockedSkillIds` 与对应球队档案；奖杯计入 trophies/history。
- 持久化：`GGOSaveData.teamArchives` 随统一存档校验/备份/恢复。
- 已接入：终场 RecordActiveTeamArchive 自动把双方比赛结果写入球队档案（场次/胜平负/进失球/历史）；新星杯冠军自动为冠军球队添加奖杯。已接入：主菜单“球队档案 / 资料库”显示金币/解锁球员/技能/任务进度，以及各球队档案（场次/胜平负/进失球/奖杯/解锁/历史条数）。已接入：球队档案界面新增“球员成长 / 技能熟练度”区，显示有成长记录球员的等级/XP/技能成长项数（最多 3 名）。已接入（V0.6.2）：档案界面在成长球员列表下方显示首个成长球员的逐技能熟练度明细（技能名/等级/熟练加成百分比/使用次数，最多 3 项，空则提示 Lv1 无加成）。尚未完成：更多收集内容/完整成长曲线展示/可翻页球员明细。

## V0.6.0 成长持久化接入（统一存档）
- 新增 `GGOProgressBridge`：Snapshot/Apply/CaptureInto/ResetTo；把战卡等级、XP、19 项属性快照、技能熟练度（SkillGrowthData: skillId/skillName/level/xp/uses）、战卡比赛历史、成长日志与 `GGOSaveData.growth` 统一读写。
- GGOApp：启动快照 `baselineGrowth`；`LoadGrowth` 改为从统一存档 slot1 读取（旧 `ggo_growth.json` 仅作为迁移来源）；终场 `SaveGrowth` 与退出 `OnApplicationQuit` 把成长写回统一存档 slot1（不再只写日志）；`继续游戏` 读档后 `GGOProgressBridge.Apply` 恢复成长；`开始新游戏` 先 `ResetTo(baselineGrowth)` 避免上一存档成长泄漏。
- 新增 6 项 V0.6 阶段4测试：成长快照写入统一存档含技能熟练度/历史/属性；重置回初始值；读档恢复潜龙 Lv/技能 fire_shot/历史；球队成长隔离（森巴无极不被赤足覆盖）；新游戏重置成长到基线；旧版成长迁移后统一存档可恢复（森巴无极 Lv4/技能 Lv3/历史）。
- 核心测试 267/267；Windows 构建 71,078,056 bytes 0 errors；真实退出重启 write/read 2/2；分项成长恢复仍待更多界面/实战验收（如球员技能等级在比赛中的数值效果）。

## V0.6.1 技能熟练度进入真实比赛数值
- 新增 `GGOProficiency`：熟练度等级 1..10（每级 +4% 效果，上限 +36%）；无记录按 Lv1（加成 0）。
- 接入点：
  - 技能冷却：`GGOSkillSystem.Activate` 对主参与者与组合参与者按熟练度缩短冷却（×1 - bonus×0.375，最低 0.7×）；
  - 射门（`GGOMatchEngine.ExecuteShot`）：球速 ×(1+bonus×0.5)；命中 sigma 减 `ShotAccuracyBonus`（bonus×10）；弧线 spin ×(1+bonus×0.3)；
  - 盘带：基础成功率 + `DribbleChanceBonus`（bonus×0.5，封顶 0.98）；抢断/拦截加成 + `TackleBonus`（bonus×0.25）；
  - 传球：passAccuracy/passSpeed 加 `PassAccuracyBonus`/bonus×0.4；
  - 守门：activeSaveSuccessBonus + `SaveBonus`（bonus×0.5）；护盾扑救概率 +bonus×0.4（封顶 0.98）；扑救范围 `saveReachBonus` 沿用；
  - 封阻：blockSuccessChance + `BlockChanceBonus`（bonus×0.5）。
- 验证：`GGOV06ProficiencyRunner` 12/12 通过；核心测试新增 4 项（271/271）；实测火焰射球 Lv1 球速 5.990 → Lv10 7.064（+17.9%），冷却 6.00s → 5.19s；弯月长传精度 0.200→0.416、速度 0.350→0.494；弯月拦截抢断加成 0.200→0.290；十字架扑救 0.250→0.430。
- 未完成：技能熟练度 UI（球员个人页/档案中逐技能等级展示）、熟练度对新队战术的进一步平衡验证。
