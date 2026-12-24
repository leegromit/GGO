# GGO Quest And Unlock System（阶段5，部分）

- 任务配置：`GGOQuestDef`（questId/title/description/condition/rewardCoins）。
- 当前 4 个任务：首场胜利（wins>=1，100 金币）、进攻火力（goalsFor>=3，150）、新星杯冠军（completedEventIds 含 rookie_cup，300）、探戈之约（unlockedTeamIds 含 tango，100）。
- `RefreshQuests(data)` 根据档案统计/赛事/解锁状态自动完成并发放奖励；已完成任务不重复发奖。
- 已接入存档：`completedQuestIds/coins/unlockedTeamIds`。
- 尚未接入：任务 UI/任务列表/领取提示；更多任务/球员/技能解锁任务；官方剧情任务。
