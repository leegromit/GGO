# GGO Growth And Collection Specification（阶段4，部分）

- 球队档案：`GGOTeamArchive`（teamId/matches/wins/draws/losses/goalsFor/goalsAgainst/trophies/unlockedPlayerIds/unlockedSkillIds/history）。
- `GGOCollectionSystem`：GetArchive/RecordTeamMatch/UnlockPlayer/UnlockSkill/AddTrophy；按球队隔离，历史最多保留 50 条。
- 收集/解锁：球员/技能解锁去重，写入 `GGOPlayerProfile.unlockedPlayerIds/unlockedSkillIds` 与对应球队档案；奖杯计入 trophies/history。
- 持久化：`GGOSaveData.teamArchives` 随统一存档校验/备份/恢复。
- 已接入：终场 RecordActiveTeamArchive 自动把双方比赛结果写入球队档案（场次/胜平负/进失球/历史）；新星杯冠军自动为冠军球队添加奖杯。已接入：主菜单“球队档案 / 资料库”显示金币/解锁球员/技能/任务进度，以及各球队档案（场次/胜平负/进失球/奖杯/解锁/历史条数）。已接入：球队档案界面新增“球员成长 / 技能熟练度”区，显示有成长记录球员的等级/XP/技能成长项数（最多 3 名）。尚未完成：更多收集内容/完整成长曲线展示。
