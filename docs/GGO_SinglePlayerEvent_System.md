# GGO SinglePlayerEvent_System.md（阶段5，V0.6.3 更新）

## 已实现赛事（数据驱动，`GGOEventSystem.Events`）
| eventId | 名称 | 赛制 | 球队 | 奖励 | 解锁条件 |
|---|---|---|---|---|---|
| rookie_cup | 新星杯 | knockout（4 队：半决赛→决赛） | 赤足/柏亚斯/森巴/三狮 | 500 金币 + 探戈队/探戈核心/玫瑰盘球 | 新游戏默认开放 |
| challenge_cup | 群星挑战杯 | knockout8（8 队：四分之一→半决赛→决赛，7 场） | 赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门 | 800 金币 + 修罗门/复刻/复制术 | 先完成并领取新星杯奖励（`completedEventIds` 含 rookie_cup） |

## 通用流程（不写死在 UI）
- 配置：`GGOEventDef`（eventId/name/description/format/teamIds/rewardCoins/rewardTeamId/rewardPlayerId/rewardSkillId/unlockCondition）。
- 开始：`StartEvent(data, eventId)` 校验解锁条件；按 `format`/`teamIds.Count` 生成固定赛程（4 队→Semifinal 2 场；8 队→QuarterFinal 4 场）。
- 记录：`RecordResult` 拒绝已赛场（幂等/防重复）；`Advance` 依据已赛胜负推进：
  - QuarterFinal 4 场全赛→按顺序生成 Semifinal 1/2（w1 vs w2、w3 vs w4，`round=2`）；
  - Semifinal（4 队索引 0/1；8 队索引 4/5）全赛→生成 Final（8 队 `round=3`；4 队 `round=2`）；
  - Final 必须分胜负→冠军→`stage=Completed`（8 队 `round=4`；4 队 `round=3`）；平局拒绝推进。
- 实际比赛结果回写：`RecordMatchResult(data, summary, playerTeamId, opponentTeamId)` 匹配下一未赛场次。
- 奖励：`ClaimRewards` 发放金币/解锁球队/球员/技能/完成记录，`rewardsClaimed=true` 后不可重复领取。
- 持久化：`GGOSaveData.activeEvent`（`GGOEventState`：stage/round/fixtures/played/scores/champion/rewardsClaimed）随统一存档校验/备份/恢复。

## UI（主菜单→赛事模式）
- 显示当前选中赛事的名称/简介/参赛队/进度/冠军。
- 赛事切换按钮：新星杯（4 队）始终可选；群星挑战杯（8 队）在完成新星杯并领取后可选，否则提示“需先完成新星杯并领取奖励”。
- 进行下一场：按下一未赛场次自动设置双方球队/首发/阵型（2×30s），终场自动回写。
- 开始赛事 / 继续赛事（查看进度）/ 领取赛事奖励（新星杯 500 金币+探戈/核心/玫瑰盘球；挑战杯 800 金币+修罗门/复刻/复制术）。

## 测试（V0.6.3）
- 核心测试新增 14 项赛事测试（总 285/285）：配置/解锁条件/8 队 7 场完整流程/已赛场防重复/决赛平局拒绝/冠军奖励 800 金币+解锁/奖励不可重复/进度持久化/RecordMatchResult 自动回写/4 队回归/赛事独立配置。
- 端到端演示 6/6 通过（V0.6.3 构建）；多球队演示 8/8；正常启动无异常。
- 未完成：赛事仍为固定顺序赛程（未做种子/随机抽签/玩家选择对阵）；仅 2 项赛事；挑战杯未在最坏情况下逐场实机点击完赛（核心逻辑与自动回写已测）。
