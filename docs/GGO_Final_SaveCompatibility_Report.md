# GGO Final Save Compatibility Report（阶段7，当前）

- 统一存档 `ggo_save_<slot>.json`：version=1、SHA256 校验、.bak 备份恢复、多存档、旧 `ggo_growth.json` 迁移。
- 核心测试：新游戏/保存读取/比赛结果写入/多存档/损坏恢复/防篡改/旧成长迁移 7 项通过。
- 真实退出重启：write/read 2/2 通过（赛事冠军/奖励/剧情/任务/金币恢复）。
- 未完成：跨版本迁移（当前仅 version=1）、更多旧版本样本、正式发布前多存档人工验收。

## V0.6.0 更新
- 成长/技能熟练度/战卡历史已进入统一存档 `GGOSaveData.growth`（经 `GGOProgressBridge`），终场/退出写回 slot1，继续游戏与启动时恢复；新游戏回到基线；旧 `ggo_growth.json` 仅迁移来源。V0.6 阶段4 6 项测试全部通过（核心 267/267）。