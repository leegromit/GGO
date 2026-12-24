# GGO Growth And Collection Specification（阶段4，部分）

- 球队档案：`GGOTeamArchive`（teamId/matches/wins/draws/losses/goalsFor/goalsAgainst/trophies/unlockedPlayerIds/unlockedSkillIds/history）。
- `GGOCollectionSystem`：GetArchive/RecordTeamMatch/UnlockPlayer/UnlockSkill/AddTrophy；按球队隔离，历史最多保留 50 条。
- 收集/解锁：球员/技能解锁去重，写入 `GGOPlayerProfile.unlockedPlayerIds/unlockedSkillIds` 与对应球队档案；奖杯计入 trophies/history。
- 持久化：`GGOSaveData.teamArchives` 随统一存档校验/备份/恢复。
- 已接入：终场 RecordActiveTeamArchive 自动把双方比赛结果写入球队档案（场次/胜平负/进失球/历史）；新星杯冠军自动为冠军球队添加奖杯。尚未完成：球队档案/收藏 UI、球员成长/技能等级展示、更多收集内容。
