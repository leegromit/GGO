# GGO Story System Design（阶段5，部分）

- 原创支线章节 `rookie_road`（明确 `isOriginalSideStory=true`，不冒充官方剧情）：4 节点。
- 节点：nodeId/chapterId/title/speaker/text/nextNodeId/matchOpponentTeamId/rewardCoins/rewardUnlockTeamId。
- 流程：`StartStory` → `CurrentNode` → 对话节点 `CompleteDialogueNode` / 比赛节点 `CompleteMatchNode(data, opponentTeamId, won)`；失败不推进可重试；获胜推进并发放奖励；`IsStoryComplete`。
- 当前节点：启程→首战柏亚斯→决战森巴→冠军之路；奖励 100/200/300 金币，最终解锁探戈队。
- 已接入存档：`GGOPlayerProfile.storyChapterId/storyNodeIndex/completedStoryNodeIds/coins/unlockedTeamIds` 随统一存档恢复。
- 尚未接入：剧情 UI/对话演出/实际比赛自动触发剧情节点/官方剧情资料。
