# GGO Arena 自主开发 DECISION_LOG

- 2026-12-24：工程无 Git 仓库；初始化本地 Git，分支 `feature/ggo-full-singleplayer`，基线提交 `ad530e8`；未删除/覆盖用户文件。
- 2026-12-24：保持 Unity 2022.3.62f3c1、内置前向管线、自研确定性物理；不迁移/不重写。
- 2026-12-24：阶段1采用渐进式规则配置与统一换人接口，不改比赛核心物理/AI。
- 2026-12-24：阶段2采用统一校验器 + Editor 菜单工具，不重写 Seeder/数据资产。
- 2026-12-24：阶段3-7未完成，不宣称最终完整单机版；继续按依赖推进。

## 2026-12-24 V0.6.10 平衡矩阵输出按 seed 命名（避免覆盖）
- 发现 GGOV05BalanceRunner 输出名只含 half/oppTag：第二次运行不同 seed 会覆盖同一文件（本轮 seed 20260731 覆盖了 seed 20260730 的 unity-v05-balance-15s-form.json）。已改为输出 `unity-v05-balance-{half}s{oppTag}-seed{seed}.json` 并按 seed 存档全部矩阵；seed 20260730 的 2×15s 阵型矩阵已按相同参数重跑恢复，榜与 V0.6.7 一致。artifacts/ 在 .gitignore 中，过去提交仅含汇总报告/索引，原始数据依赖本地；后续重要矩阵应同步纳入报告。
