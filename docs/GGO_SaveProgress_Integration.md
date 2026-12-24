# GGO Save Progress Integration（阶段5，部分）

- 新统一存档：`ggo_save_<slot>.json`，`GGOSaveData` 包含 version/slot/profile/settings/growth/checksum。
- 版本：`CurrentVersion=1`；高于当前版本拒绝读取。
- 校验：SHA256（排除 checksum 字段后计算）；篡改内容不被接受。
- 备份：保存前将旧主文件复制为 `.bak`；主文件损坏时 `Load` 自动从 `.bak` 恢复并回写。
- 多存档：`ListSlots()` 列出 `ggo_save_*.json`；slot1/slot2 互不干扰。
- 旧版迁移：`MigrateLegacyGrowth` 在 growth 为空时读取 `ggo_growth.json`，不删除旧文件。
- 尚未接入：主菜单/继续游戏 UI、赛事/剧情/任务/解锁 UI、设置 UI、自动保存触发点。
