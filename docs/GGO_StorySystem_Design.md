# GGO_StorySystem_Design.md（阶段5，V0.6.4 更新）

## 两条原创支线（均明确标记 `isOriginalSideStory=true`，非官方剧情）
### 1. 新星杯之路 `rookie_road`（V0.5 起，4 节点）
| nodeId | 类型 | 标题 | 奖励/解锁 |
|---|---|---|---|
| rookie_01 | 对话 | 启程 · 新星杯 | — |
| rookie_02 | 比赛 vs 柏亚斯 | 首战 · 柏亚斯 | 100 金币 |
| rookie_03 | 比赛 vs 森巴 | 决战 · 森巴 | 200 金币 |
| rookie_04 | 对话 | 新星杯 · 冠军之路 | 300 金币 + 解锁探戈 |

### 2. 挑战之路 `star_road`（V0.6.4 新增，4 节点；需先完成 rookie_road）
| nodeId | 类型 | 标题 | 奖励/解锁 |
|---|---|---|---|
| star_01 | 对话 | 启程 · 挑战之路 | — |
| star_02 | 比赛 vs 飞鸟 | 快攻考验 · 飞鸟 | 150 金币 |
| star_03 | 比赛 vs 修罗门 | 镜像考验 · 修罗门 | 250 金币 |
| star_04 | 对话 | 挑战之路 · 收官 | 400 金币 + 解锁飞轮队/复刻/复刻术 |

## 数据模型
- `GGOStoryNode`：nodeId/chapterId/title/speaker/text/nextNodeId/matchOpponentTeamId/rewardCoins/rewardUnlockTeamId/rewardUnlockPlayerId/rewardUnlockSkillId/isOriginalSideStory。
- `GGOStoryChapterProgress`：chapterId/nodeIndex；`GGOSaveData.profile.storyChapters` 按章节保存进度；兼容旧字段 `storyChapterId/storyNodeIndex`。
- `GGOStorySystem.Nodes`（第一章）与 `StarRoadNodes`（第二章）；`NodesFor(chapterId)` 返回章节节点列表。

## 核心规则
- `StartStory(data, chapterId=null)`：默认第一章；`star_road` 需 `IsStoryComplete(data, "rookie_road")` 为真，否则拒绝；切章保留各章节已存进度，不会因重开章节清空完成记录。
- `CurrentNode(data)` 取当前章节节点（越界/章节未知返回 null）。
- `CompleteDialogueNode`：对话节点奖励入账（`GrantNodeReward`；`completedStoryNodeIds` 去重防重复发放）→ 推进。
- `CompleteMatchNode(data, opponentTeamId, won)`：仅当前节点要求该对手且获胜才推进发奖；错误对手/失败不推进可重试。
- `GrantNodeReward`：金币 + 球队解锁 + 球员/技能解锁（同时写入 `GGOCollectionSystem` 与 `profile.unlockedPlayerIds/unlockedSkillIds`）。
- `IsStoryComplete(data, chapterId)`：优先读 `storyChapters`；旧存档无列表时对当前章节用 `storyNodeIndex >= 节点数` 判定。
- `RefreshQuests(data)`：新任务 `challenge_champion`（completedEventIds 含 challenge_cup → 400 金币）、`star_road_done`（completedStoryNodeIds 含 star_04 → 200 金币）；共 6 任务，奖励只发一次。

## UI（主菜单→剧情模式）
- 顶部赛事/章节切换按钮：新星杯之路（4 节点）/挑战之路（4 节点，需先完成新星杯之路才可选，否则提示）。
- 显示当前章节、节点标题/讲述人/文本/奖励（含解锁说明）、继续对话或进行剧情比赛（赤足 vs 对手，30s 半场，自动回写）。
- 完成章节后可切换另一章；第一章完成后“体验第二条原创支线”按钮。

## 测试（V0.6.4）
- 核心新增 15 项剧情测试（总 299/299）：解锁条件/第一章完成/章节切换并存/错误对手失败不推进/对话节点推进/飞鸟节点 150 金币/修罗门节点 250 金币/挑战之路完成 400 金币+解锁飞轮/复刻/复刻术/重复完成不重复奖励/切章保留进度/两新任务只发一次/旧存档兼容/存档恢复/实战节点对手回写。
- 端到端演示 6/6（V0.6.4 构建）；多球队演示 8/8；正常启动无异常。

## 未完成
- 更多原创章节/官方剧情资料（不编造）；剧情对话分支/选项；剧情专属 CG/配音；任务条件进一步配置化（当前 switch 实现，新增任务需改代码）。
