# GGO Save Location Guide（V0.7.0 候选版）

- 默认存档目录：`%USERPROFILE%\AppData\LocalLow\GGO Prototype\GGO 超智能足球\`（Unity `Application.persistentDataPath`；本机实测存在 `ggo_save_slot1.json`、`ggo_save_slot1.json.bak`、`ggo_growth.json`、`reports/`）。
- 主存档：`ggo_save_slot1.json`（`ggo_save_<slot>.json` 命名，支持多存档；游戏当前主菜单仅使用 slot1）。
- 备份：保存时先把旧主文件复制为 `ggo_save_slot1.json.bak` 再原子替换（`.tmp` → 主文件）；主文件读取/校验失败时自动尝试 `.bak` 并恢复。
- 完整性：`checksum` 为去除 checksum 自身后的 SHA256（Base64）；加载时重算比对，防篡改/损坏；版本高于当前支持版本拒绝加载。
- 旧版迁移：`ggo_growth.json` 仅在统一存档 `growth.entries` 为空时迁移（保留旧文件）；`profile.storyChapters` 缺失的旧存档用 `storyChapterId/storyNodeIndex` 兼容判定。
- 存档内容：玩家档案/设置/成长（等级/XP/19 属性/技能熟练度/战卡历史）/赛事进度/球队档案与收集/剧情章节进度；金币、解锁、任务完成记录等。
- 备份建议：发布或更新前完整复制上述目录；不要手工编辑带校验和的 JSON。
- 回归：真实进程退出重启 write/read 2/2 通过（`artifacts/unity-e2e-restart.log`）；核心测试含损坏恢复/防篡改/多存档/旧成长迁移。
