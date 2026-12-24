# V0.7.7 阶段4 运行时补证：门将脱手 → 剑道连击波第二波（-combodropdemo）+ 自动演示稳定性修复

> 状态：候选实现。本轮未改核心规则/数值（核心仍 345/345）；新增真实构建运行时演示 `-combodropdemo`，首次在运行时真实观察到“门将脱手扑出 → 0.18s 后第二波 comboWave”分支；并修复 `-autodemo` 组合绝招步骤的固定等待时间导致的误报。

## 1. `-combodropdemo`（`GGOAppSkillV076Demo.cs`，V0.7.7 构建，9/9 ok，约 8s）
- 目的：补证 V0.7.6 运行时未观察到的“门将脱手 → 后续波”分支（V0.7.6 的 `-combodemo` 首波直接进球，后续波按规则取消）。
- 方法：`Time.timeScale=0` 冻结实时循环，由演示手动 `engine.Advance(GGOMatchEngine.Dt)` 确定性推进；逐个 seed（20260810 起）用 `StartMatch(config)` 重开真实比赛（飞鸟 vs 柏亚斯，`autoSkills=false`，`DebugHoldAll(true)` 固定站位，门将保持开球默认站位）；`DebugGiveBall("flying_bird_hayabusa", 1.0, 0.05, 95)` 后调用 `engine.CastSkill(0,"flying_bird_hayabusa","kendo_combo_wave")`（与 UI 同一入口），随后由引擎真实计算飞行、门将扑救、脱手/抱住、后续波与进球。**不绕过任何判定**。
- 实测（`artifacts/unity-v077-combodropdemo.log`、`artifacts/unity-player-combodropdemo-v077.log`）：
  | seed | 结果 |
  |---|---|
  | 20260810–20260816、20260818–20260865 等多数 | 门将未触碰（save=False）、未进球（goal=False）→ 无 comboWave；如实记录（高弧线偏出/落地） |
  | **20260817** | `save=True drop=False hold=True`（门将稳稳抱住）→ `wave=False pending=0 wavesDone=0`：**抱住即取消后续波**（真实对照） |
  | **20260866** | `save=True drop=True hold=False`（门将扑出但脱手）→ `wave=True waveCount=1`：`saveTick=162`、`waveTick=184`，**间隔 22 ticks ≈ 0.18s**（与 `multiHitIntervalSeconds=0.18` 一致）；`comboWaveEvents=1`、`skillLaunchEvents=1`、`wavesDone=1`、`pending=0`、比分 0:0（第二波由正常判定继续，未直接加分） |
- 日志摘录：
  - `GGO_V076 drop_branch_found => ok :: seed=20260866 ... save=True drop=True hold=False goal=False wave=True waveCount=1 saveTick=162 waveTick=184 pending=0 wavesDone=1 score=0:0`
  - `GGO_V076 drop_save_then_wave => ok :: saveTick=162 waveTick=184 gapTicks=22 (0.18s≈22 ticks)`
  - `GGO_V076 second_wave_is_real_shot => ok :: comboWaveEvents=1 skillLaunchEvents=1 wavesDone=1`
  - `GGO_V076 drop_branch_summary => ok :: found at seed=20260866 ...`
- 截图：`artifacts/unity-combodrop-shots/01-drop-followup-wave.png`（第二波 comboWave 触发瞬间）。
- 结论：V0.7.5 的“仅门将脱手/封阻改变方向才触发后续波、抱住/进球即取消”规则在真实构建运行时得到正反两例实证（脱手→触发；抱住→取消）。

## 2. `-autodemo` 组合绝招步骤稳定性修复
- 现象：V0.7.7 构建上 `-autodemo -half=30` 连续两次在 `combo_twin_star_shot` 报 `fail:动作硬直中`（V0.7.6 构建曾 15/15 通过，属时序抖动）。
- 根因：该步骤在 `CastSelectedSkill()` 后固定等待 0.12s 就检查 `ActiveShot`；而组合绝招有前摇（windup），0.12s 时 `ActiveShot` 尚未生成，日志表达式转而读取 `GetSkillEligibility`，此时仍处于前摇动作锁 → 误报“动作硬直中”。并非技能校验/引擎失败。
- 修复（`GGOApp.cs` RunAutoDemo）：`CastSelectedSkill()` 后改为等待真实 `ActiveShot` 出现（最多 0.9s，每 0.03s 检查，不绕过任何校验），再判定 `ActiveShot.combo && skillId=="twin_star_shot"`。
- 修复后实测（最终 V0.7.7 构建）：`-autodemo -half=30` 连续两次 **15/15 ok**：
  - 第 1 次：`combo_twin_star_shot => ok`；`full_match_summary => ok score=5:0 shots=15/3 passes=22/20 saves=0/6 skills=15/7 combos=1/0 hm=1/0 arrayEvents=3 goalEvents=5`
  - 第 2 次：`combo_twin_star_shot => ok`；`full_match_summary => ok score=2:1 shots=12/6 passes=29/32 saves=1/5 skills=17/7 combos=1/0 hm=1/0 arrayEvents=3 goalEvents=3`
  - 日志：`artifacts/unity-player-autodemo-v077a.log`、`unity-player-autodemo-v077b.log`、`artifacts/unity-runtime-smoke-v077a.log`、`unity-runtime-smoke-v077b.log`。

## 3. 验证汇总（V0.7.7，71,174,552 bytes，0 errors，bundleVersion 0.7.7）
| 项 | 结果 |
|---|---|
| 核心测试 | **345 / 345 PASS**（`artifacts/unity-tests-v077.log`；本轮未改核心规则） |
| `-combodropdemo -capture` | **9 / 9 ok**（seed 20260866 脱手→第二波；seed 20260817 抱住→取消） |
| `-combodemo -capture` | **8 / 8 ok**（首波高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） |
| `-learnedsdemo -capture` | **10 / 10 ok**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） |
| `-autodemo -half=30` | **15 / 15 ok × 2 次**（修复前曾 14 ok + 1 fail:动作硬直中） |
| `-uiflowdemo` / `=read` | **35 / 35** / **13 / 13**；主菜单副标题显示 **V0.7.7** |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条 |
| 说明 | V0.7.6 构建上已通过的 featuredemo 14/14、controldemo 9/9（复跑）、namedemo 8/8、teamdemo 8/8、e2edemo 6/6、e2erestart 2/2、curvedropdemo 9/9 本轮未改相关代码；V0.7.7 仅新增 `-combodropdemo` 与 autodemo 等待逻辑、bundleVersion 变更 |

## 4. 局限
- `-combodropdemo` 通过逐 seed 重开比赛寻找脱手场景（seed 20260866），并非每次任意对局必然触发；脱手/抱住取决于真实门将判定与随机数。
- 运行时演示仍只点击“复刻”按钮，未模拟系统键盘 K 键（K 键与按钮共用 `TryReuseLearnedSkill`）。
- 其余局限同 V0.7.5/V0.7.6 报告（非官方参数、无专属动画、复制仅限本场进攻招式等）。
