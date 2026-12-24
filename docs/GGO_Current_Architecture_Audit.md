# GGO Current Architecture Audit（阶段0）

## 工程
- Unity 2022.3.62f3c1；内置前向管线；自研确定性物理（无 Unity Rigidbody/Collider）；Windows x64。
- 入口：`GGOApp`（MonoBehaviour，部署/比赛 HUD/覆盖层/演示）；`GGOView`（程序化场景/机器人/球/VFX/相机）；`GGOMatchEngine`（比赛状态/物理/AI 调度/技能/统计/成长）；`GGOBrain`（球员 AI）；`GGOSkillSystem`/`GGOBattleArraySystem`/`GGOHumanMachineSystem`；`GGOConfigDatabase` + Seeder 生成 ScriptableObject。

## 核心数据流
`GGOApp.StartMatch` → `GGOMatchEngine` 构造（按 `playerTeamId`/`opponentTeamId` 建队）→ `Tick`：`HumanMachine.Update`/`Skills.Update`/`UpdateCoachAI`/`BattleArrays.Update` → `RunBrainsAndPhysics`（`GGOBrain.Think` → 请求 Pass/Shoot/Skill）→ `UpdateBallPhysics` → `ResolveBallInteractions`（触球/拦截/抢断/门将）→ `CheckGoal` → 统计/控球时间；`FinalizeMatch` → `BuildSummary` → `ApplyGrowth`/`SaveGrowth`。

## 模块职责与风险
- `GGOApp.cs` 1755 行：部署/比赛 HUD/覆盖层/自动演示/存档入口混合，职责过重；`GGOMatchEngine.cs` 1858 行：规则/物理/AI 调度/统计/成长混合；`GGOView.cs` 937 行：场景/模型/VFX/相机混合。
- `GGODatabaseSeeder.cs` 595 行：数据硬编码在 Editor 种子；新增球队需改 Seeder 并 `BuildAll`。
- 存档：仅 `ggo_growth.json`（球员成长/技能成长/历史）；无玩家档案/赛事/剧情/解锁/设置；无备份/校验/版本迁移；`GGOApp.SaveGrowth` 仅日志，实际写入在 `GGOMatchEngine.SaveGrowth`。
- 测试：`GGOCoreTestRunner` 200 项；`GGOV041MatrixRunner` 36 场矩阵；演示 `-autodemo/-featuredemo/-controldemo/-teamdemo/-namedemo`。
- 无主菜单/赛事/剧情/任务/在线；无正式 3D 动画/音频管理；无球队档案/球队成长/每队独立教练。
