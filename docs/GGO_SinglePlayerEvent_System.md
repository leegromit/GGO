# GGO SinglePlayer Event System（阶段5，部分）

- 配置：`GGOEventDef`（eventId/name/description/format/teamIds/rewardCoins/rewardTeamId/rewardPlayerId/rewardSkillId/unlockCondition）。
- 状态：`GGOEventState`（eventId/stage/round/fixtures/championTeamId/rewardsClaimed）；`GGOEventFixture`（home/away/round/label/homeGoals/awayGoals/played）。
- 流程：`StartEvent` 生成半决赛 2 场 → `RecordResult` 记录比分并自动 `Advance` → 半决赛胜者进入决赛 → 决赛胜者为冠军 → `ClaimRewards` 发放金币/解锁球队/球员/技能并写完成记录。
- 当前内置赛事：`rookie_cup` 新星杯（赤足/柏亚斯/森巴/三狮，4 队淘汰赛；奖励 500 金币 + 探戈队/核心/玫瑰盘球解锁）。
- 已接入存档：`GGOSaveData.activeEvent` 随统一存档校验/备份/恢复；`GGOPlayerProfile.coins/completedEventIds` 持久化。
- 尚未接入：赛事选择/赛程/结果 UI、实际比赛结果自动回写、更多赛事/小组赛/主客场/剧情任务。
