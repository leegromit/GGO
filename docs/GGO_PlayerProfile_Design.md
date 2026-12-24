# GGO Player Profile Design（阶段5，部分）

`GGOPlayerProfile`：playerId/playerName/currentTeamId/matches/wins/draws/losses/goalsFor/goalsAgainst/playSeconds/createdAt/updatedAt；解锁列表 unlockedTeamIds/unlockedPlayerIds/unlockedSkillIds/collectedCardIds；任务/剧情/赛事进度 completedQuestIds/completedStoryNodeIds/completedEventIds/activeEventId/activeEventRound/storyChapterId/storyNodeIndex。
- 新游戏：`GGOSaveSystem.CreateNew(db, slot, playerName, teamId)` 创建档案并写入当前可玩球队解锁列表。
- 比赛结果：`RecordMatch(data, summary, playerTeamIndex)` 更新场次/胜平负/进失球/时长。
- 当前仅核心数据/存档已实现；主菜单/继续游戏/赛事/剧情/任务 UI 尚未接入。
