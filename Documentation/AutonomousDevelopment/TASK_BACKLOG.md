# GGO Arena 自主开发 TASK_BACKLOG

| taskId | 阶段 | 任务 | 状态 | 证据/备注 |
|---|---|---|---|---|
| P0-01 | 0 | 工程/模块/引擎/AI/技能/数据/存档/UI 审计 | VERIFIED | 阶段0报告 |
| P0-02 | 0 | 测试基线、内容目录、技术债、路线图 | VERIFIED | 200/200 核心；36 场矩阵 |
| P1-01 | 1 | 可配置规则（半场/换人/死球恢复/加时点球警告） | VERIFIED | GGOMatchRules；测试通过 |
| P1-02 | 1 | 统一换人接口（双方球队/次数上限/位置继承） | VERIFIED | Substitute(teamIndex)；测试通过 |
| P1-03 | 1 | 统计扩展（犯规/任意球/助攻/换人/出场时间） | VERIFIED | summary 字段；测试通过 |
| P1-04 | 1 | 多球队多随机种子平衡矩阵 | VERIFIED（36 场） | artifacts/unity-v041-matrix.json |`n| P1-05 | 1 | 实时操控演示抢断追击修复 | VERIFIED | V0.5.2 操控演示 9/9 |
| P2-01 | 2 | 球队/球员统一数据校验 | VERIFIED | GGOTeamDataValidator；errors=0 |
| P2-02 | 2 | 数据编辑/导出工作流 | VERIFIED（菜单工具） | GGO/Data/Validate Team Database / Export Team Data JSON |
| P2-03 | 2 | 现有球队迁移审计 | VERIFIED（4 可玩 + 5 锁定统一结构） | GGO_Phase2_Migration_Report.md |
| P3-01 | 3 | 探戈/飞鸟/多哈哥/修罗门/神盾接入 | VERIFIED（15 队全部可玩；恶魔之名 L4；阶段4待继续） | 探戈 5 战卡/5 技能/2 阵型/2 战术；飞鸟 5 战卡/4 技能/2 阵型；多哈哥/修罗门/神盾待接入 |
| P3-02 | 3 | 新队替补/组合/战阵/领队 | TODO | 当前无已核实数据 |
| P4-01 | 4 | 4 个 EffectPendingVerification 技能效果 | TODO | 曲坠弹地/极地急转/全弯月扫堂/弯月扫堂腿 |
| P4-02 | 4 | 新队组合/战阵/成长收集 | TODO | 待阶段3 |
| P5-01 | 5 | 主菜单/玩家档案/新游戏/继续 | IN_PROGRESS（核心存档/档案已实现；UI TODO） | GGOSaveSystem；235/235 |
| P5-02 | 5 | 赛事/剧情/任务/解锁/存档 | TODO | 无 |
| P6-01 | 6 | 程序化动作/特效/镜头/音频/性能 | TODO | 现有基础表现 |
| P7-01 | 7 | 全流程验收/发布构建/报告 | TODO | 待阶段3-6 |
