# GGO Quest And Unlock System（阶段5，部分）

- 任务配置：`GGOQuestDef`（questId/title/description/condition/rewardCoins）。
- 当前 4 个任务：首场胜利（wins>=1，100 金币）、进攻火力（goalsFor>=3，150）、新星杯冠军（completedEventIds 含 rookie_cup，300）、探戈之约（unlockedTeamIds 含 tango，100）。
- `RefreshQuests(data)` 根据档案统计/赛事/解锁状态自动完成并发放奖励；已完成任务不重复发奖。
- 已接入存档：`completedQuestIds/coins/unlockedTeamIds`。
- 尚未接入：任务 UI/任务列表/领取提示；更多任务/球员/技能解锁任务；官方剧情任务。

## V0.6.4 任务/解锁扩展
- 任务总数 6：first_win(100)/score_three(150)/rookie_champion(300)/unlock_tango(100)/challenge_champion(400，需 completedEventIds 含 challenge_cup)/star_road_done(200，需 completedStoryNodeIds 含 star_04)。
- 剧情解锁奖励：star_04 解锁飞轮队(wheel)、复刻(wheel_fuke)、复刻术(wheel_copy_technique)，并写入球队档案收集（GGOCollectionSystem.UnlockPlayer/UnlockSkill）。
- 奖励只发一次：`completedStoryNodeIds` / `completedQuestIds` 去重；`RefreshQuests` 返回本次新完成任务列表。