# GGO SaveSystem Audit（阶段0）

## 现状
- 唯一持久化：`Application.persistentDataPath/ggo_growth.json`，由 `GGOMatchEngine.SaveGrowth` 写入；`GGOApp.LoadGrowth` 读取；`GGOApp.SaveGrowth` 仅 Debug.Log。
- 内容：每张战卡 level/xp/xpToNext/log/attributes(19)/skillGrowth/matchHistory；按 playerId 绑定，不同球队球员不覆盖。
- 报告：`persistentDataPath/reports/report_seed*.json` 与 `artifacts/unity-match-report.json`（导出）。
- 无：玩家档案、球队选择、赛事进度、剧情进度、解锁状态、设置、多存档、备份、校验和、版本号/迁移、原子写入。
- 读取异常仅 `catch` 警告并跳过；损坏文件无备份恢复；写入中断可能损坏。

## 风险
- 阶段5 需要新增统一存档（profile/events/story/unlocks/settings）并兼容 `ggo_growth.json`；建议版本字段 + 备份 + 临时文件原子替换 + 校验。
- 现有成长存档必须保留；不得覆盖用户数据。
