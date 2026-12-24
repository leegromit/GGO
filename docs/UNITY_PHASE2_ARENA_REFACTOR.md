> **V0.2.1 更新**：按用户反馈，场地已进一步放大为草皮 **10.0×6.25m**、台体 **10.80×7.05m**，机器人缩小为高 **0.24m**/宽 **0.18m**，足球直径 **0.10m**；AI/技能/摄像机同步缩放。本文以下 8.0×5.0m/0.30m/0.11m 为第二阶段首次交付记录，最新值见 `UNITY_V02_CONTROL.md` §1.4。

# GGO Unity 第二阶段：球场尺寸与球员比例重构交付记录

> 依据《GGO Unity 第二阶段：球场尺寸与球员比例重构.md》执行。先审计旧尺寸依赖，再建立统一 `GGOArenaConfig`，同步调整场景、物理、AI、技能空间参数与摄像机，最后重跑测试、构建与实机演示。

## 1. 旧尺寸依赖清单（修改前审计）

修改前场地/比例常量分散在以下位置（均为旧值）：

| 模块 | 旧值/依赖 | 问题 |
|---|---|---|
| `GGOMatchEngine` | `FieldHalfL=1.97`、`FieldHalfW=0.72`、`GoalHalfWidth=0.21`、`GoalHeight=0.16`、`GoalDepth=0.16`、`BallRadius=0.025`、`PostRadius=0.012`、`CrossbarRadius=0.010`、`PlayerBoundX=1.935`、`PlayerBoundZ=0.685` | 场地/球门/球/球员边界全部写死在引擎；球门宽仅 0.42m、高 0.16m |
| `GGOView` | 台体 4.0×1.5×0.70m、草皮 3.6×1.2m、贴图按 ±1.8/±0.6 绘制、球门柱半径 0.024/0.020、战箱槽 xs=±1.24/±0.62/0、z=±0.757、机器人模型约 0.21m 高、足球视觉半径 0.061m、战术/追球/场边/预览镜头全部写死 | 场景与引擎各用一套尺寸；机器人相对球场过大；镜头按 4m 场地取景 |
| `GGOBrain` | 大量以米为单位的硬编码距离（0.085/0.15/0.22/0.42/0.52/0.85/0.125/0.3/0.5/0.55/0.4/0.16/0.25/0.32/0.075 等） | 场地放大后 AI 仍按旧距离逼抢/接应/盯人，会扎堆或无效追球 |
| `GGOBattleArraySystem` | `PairDistance`、`PlayerNearOpponentCarrier` 直接比较旧米制距离 | 新场地上战阵条件过严，难以触发 |
| `GGOSkillSystem` | `maxRange`、`comboRange`、`blockRadius`、`coverageRadius`、`orbitRadius`、`controlRadiusBonus`、`tackleRangeBonus`、`interceptRadiusBonus`、`saveReachBonus` 直接使用旧米制值 | 新场地上射程/封阻/神盾覆盖相对变小 |
| `GGOCoreTestRunner` | 引用 `GGOMatchEngine.FieldHalfL/BallRadius`；三角突击/零角度等夹具按旧场地坐标摆放 | 需要改为读取 `Arena` 并按新场地重新标定 |

## 2. 统一配置：`GGOArenaConfig`

新增 `Assets/Scripts/Config/GGOArenaConfig.cs`（ScriptableObject）与资产 `Assets/Resources/GGOArenaConfig.asset`（由 `GGOProjectBuilder.BuildAll` 生成）。场景构建、比赛引擎、AI、技能、摄像机统一读取该配置。

### 2.1 第一轮测试基准（已落实）

| 对象 | 目标值 | 实际配置 |
|---|---|---|
| 球场长度 | 8.0m | `FieldLength=8.0`（草皮/边线/中线/禁区/中圈均按此生成） |
| 球场宽度 | 5.0m | `FieldWidth=5.0` |
| 长宽比 | 1.6:1 | 8.0/5.0=1.6 |
| 机器人高度 | 0.30m | `RobotHeight=0.30`（模型 Y 向缩放 0.30/0.21≈1.428） |
| 机器人宽度 | 0.18–0.24m | `RobotWidth=0.21`（模型 Z 向保持 0.21m；碰撞半径 `RobotCollisionRadius=0.085`） |
| 足球直径 | 0.10–0.12m | `BallDiameter=0.11`（`BallRadius=0.055`） |
| 球门宽度 | 1.20–1.50m | `GoalWidth=1.40`（`GoalHalfWidth=0.70`） |
| 球门高度 | 0.45–0.60m | `GoalHeight=0.50` |
| 场地边界缓冲区 | 0.35m | `BoundaryMargin=0.35`（围挡半长 4.35 / 半宽 2.85；台体 8.80×5.80m） |

派生属性：`PitchHalfL=4.0`、`PitchHalfW=2.5`、`ContainmentHalfL=4.35`、`ContainmentHalfW=2.85`、`PlayerBoundX=4.265`、`PlayerBoundZ=2.765`、`RobotScale=1.428`、`BallVisualScale=2.2`。**V0.2 修正：球门位于底线 `GoalLineX=PitchHalfL=4.0m`，球网后沿 `GoalBackX=4.30m`，球门深度 `GoalDepth=0.30m`**（位于 0.35m 边界缓冲区内）；门柱半径 `PostRadius=0.025`、横梁半径 `CrossbarRadius=0.020`、台体高度 `ArenaHeight=0.70`。

### 2.2 物理/移动参数（游戏设计建议，非官方）

- 足球：`BallMass=0.12`、`BallLinearDrag=0.19`、`BallAngularDrag=0.9`、`BallRollFriction=0.58`、`BallDragK=0.19`、`BallGravity=9.81`、`BallBounceRestitution=0.46`、`BallSpinDecay=0.9`、`WallRestitution=0.56`、`WallTangentDamping=0.82`、`PostRestitution=0.66`、`CrossbarRestitution=0.62`、`NetRestitution=0.18`。
- 球速：射门/传球/反弹速度按 `BallSpeedScale=1.65`、`PassSpeedScale=1.65`、`ShotSpeedScale=1.65` 放大；射门抬升 `ShotLiftScale=1.4`、弧线 `CurveScale=1.5`、传球距离误差 `PassErrorDistanceScale=1.5`。
- 球员：`PlayerSpeedScale=1.8`、`KeeperSpeedScale=2.0`、`PlayerAccelScale=2.0`、`PlayerTurnScale=1.15`；软碰撞间距 `PlayerSeparation=0.17`；控球偏移 `BallControlOffset=0.085`；触球半径 `BallTouchRadius=0.115`；抢断范围 `TackleRange=0.14`；门将扑救范围 `KeeperReachBase=0.075`、`KeeperReachReaction=0.035`、`KeeperReachAgility=0.020`、`KeeperReachBonus=0.010`、`KeeperReachScale=2.0`；门将噪声 `KeeperNoiseScale=2.0`。
- **重要说明**：本原型足球/机器人使用自研确定性物理（固定步长 1/120s），没有 Unity `Rigidbody`/`SphereCollider` 组件；因此不存在“只改 Transform.localScale 而忽略 Rigidbody/Collider”的问题。`BallMass/BallLinearDrag/BallAngularDrag` 作为配置元数据保留，实际积分使用对应阻力/摩擦/弹性系数；碰撞半径、触球半径、抢断范围、门将范围全部由 `GGOArenaConfig` 派生并实际参与判定。

### 2.3 技能空间参数（区分固定时间参数与空间参数）

**时间/能量/冷却/倍率/概率参数保持原值**（如滑浪移动 1.8s/0.15s/0.3s/×1.45/18/8s；鲤鱼直体全旋 1.2s/360°/0.1s/0.2s/15/6s；熔岩封阻 0.5s/2.5s/45/30s/70%；铁甲流星锤 0.6s/2.0s/35/35s/×1.8；神盾 0.8m 起跳/150°/1.1s/0.15s/0.4s/20/10s/75%）。

**空间参数按新场地重新标定**（运行时由 `Arena` 缩放，配置资产保留用户建议基准值）：

| 空间参数 | 缩放 | 新场地有效值示例 |
|---|---|---|
| 射程 `maxRange` | ×2.0 | 火焰射球 2.2→4.4m；魔蛇射球 2.4→4.8m；零角度 1.3→2.6m |
| 组合范围 `comboRange` | ×2.0 | 铁甲流星锤 2.5→5.0m |
| 熔岩封阻 `blockRadius` | ×2.0 | 1.2→2.4m（有效半径；配置基准仍为 1.2m） |
| 神盾 `coverageRadius` | ×2.0 | 1.0→2.0m（HUD 提示显示有效半径 2.0m） |
| 神盾 `jumpHeight` | ×1.0 | 保持 0.8m（垂直方向，新门高 0.50m 仍可覆盖） |
| 盘带环绕 `orbitRadius` / 控球半径 `controlRadiusBonus` | ×1.6 | 局部控球/环绕范围随机器人/足球比例放大 |
| 抢断/拦截局部半径 `tackleRangeBonus` / `interceptRadiusBonus` | ×1.6 | 局部防守范围随机器人宽度放大 |
| 门将扑救范围 `saveReachBonus` | ×2.0 | 残影/魅影/神盾等门将范围随球门宽度放大 |
| 击退 `knockback` | ×1.65 | 与球速比例一致 |
| 战阵 `PairDistance` / `PlayerNearOpponentCarrier` | ×2.0 | 三角突击 0.28–0.95→0.56–1.90m 等 |

> 以上缩放为本次第二阶段“按新场地重新评估”的游戏设计建议，不是官方动画数据；`parametersAreOfficial=false` 保持不变。若后续动画核对发现某技能并非区域/范围效果，应改逻辑而非固化缩放。

### 2.4 AI 空间参数

`GGOBrain` 新增读取 `Arena`：`AiDistanceScale=2.0`、`SupportDistance=0.42`、`SupportAvoidRadius=0.25`、`MarkDistance=0.17`、`PressLead=0.14`、`PressGoalSide=0.10`、`SecondPressGoalSide=0.28`、`CarryAvoidRadius=0.60`、`CarryDangerBase=0.16`、`CarryDangerRange=0.60`、`LooseBallLead=0.32`、`KeeperSweepRadius=0.50`、`KeeperCoverageRadius=0.40`、`PressDistance=1.00`、`SecondPressDistance=1.10`、`SupportSpacing=0.40`、`TackleAttemptRange=0.16`、`MarkGoalSide=0.17`、`KeeperLineOffset=0.10`。阵型/战阵站位继续使用归一化攻击坐标（`ToAttackFrame/FromAttackFrame` 映射到 8.7×5.7m 围挡范围），不依赖旧世界坐标。

### 2.5 摄像机

| 模式 | 配置 | 说明 |
|---|---|---|
| 战术俯瞰 | `TacticalPosition=(0,8.0,11.0)`、`TacticalTarget=(0,0,0)`、`TacticalFov=38` | 完整看到 8.8×5.8m 台体、两端球门、禁区、中圈与战箱槽；机器人约 30px 高、足球约 11px，仍可辨认 |
| 追球转播 | `FollowOffset=(0.6,2.6,5.2)`、`FollowFov=40`，球位置平滑跟随 | 跟随足球且保留阻尼，避免抖动；球员约 70–80px 高 |
| 场边直拍 | `SidePosition=(0.8,2.2,8.2)`、`SideTarget=(0,0.15,0)`、`SideFov=36` | 球员比例合理（约 60px 高），可见球场宽度与围挡 |
| 赛前预览 | `PreviewPosition=(0,4.8,7.2)`、`PreviewTarget=(0,0.05,0)`、`PreviewFov=42` | 预览 3D 战台与首发站位 |

## 3. 修改文件清单

| 文件 | 修改 |
|---|---|
| `Assets/Scripts/Config/GGOArenaConfig.cs` | **新增**统一场地配置（尺寸/物理/AI/技能缩放/摄像机） |
| `Assets/Resources/GGOArenaConfig.asset` | **新增**配置资产（BuildAll 生成） |
| `Assets/Scripts/Editor/GGOProjectBuilder.cs` | BuildAll 生成 `GGOArenaConfig.asset` |
| `Assets/Scripts/Core/GGOMatchEngine.cs` | 移除旧尺寸常量；全部改用 `Arena`；球员速度/加速/转向、球物理、球门、边界、触球/抢断/门将范围、传球/射门速度与抬升/弧线、击退、AI 传球距离、调试夹具按配置缩放 |
| `Assets/Scripts/Core/GGOSkillSystem.cs` | 技能射程/组合范围/封阻半径/神盾覆盖/环绕/控球/抢断/拦截/门将范围/击退按 `Arena` 缩放；时间/能量/冷却不变 |
| `Assets/Scripts/Core/GGOBattleArraySystem.cs` | `PairDistance`/`PlayerNearOpponentCarrier` 按 `Arena.ArrayDistanceScale` 缩放 |
| `Assets/Scripts/Core/GGOBrain.cs` | 所有旧 `GGOMatchEngine.FieldHalfL/...` 改为 `e.Arena.*`；`ClampField` 读取配置；关键 AI 距离按 `AiDistanceScale`/显式配置重新标定；门将/传球/带球/接应/防守/指令偏移同步放大 |
| `Assets/Scripts/Game/GGOView.cs` | 台体/围挡/灯带/坡道/草皮/贴图线条/球门/战箱槽/足球/机器人比例/光环/名牌/镜头全部读取 `Arena`；重写 `BuildArena/BuildPitch/MakePitchTexture/BuildBoxes`；机器人高度 0.30m、宽度 0.21m；足球直径 0.11m |
| `Assets/Scripts/Editor/GGOCoreTestRunner.cs` | 更新旧常量引用与夹具坐标；新增 9 项 `ArenaConfigTests`（尺寸/派生/技能缩放/摄像机/引擎读取） |
| `Assets/Scripts/Game/GGOApp.cs` | `-featuredemo` 增加追球/场边镜头截图（`04b-follow-camera.png`、`04c-side-camera.png`） |

## 4. 实测结果

| 验证 | 结果 |
|---|---|
| Unity 批处理核心测试 | **126 / 126 通过**（原有 117 项全部重跑通过 + 新增 9 项场地配置/比例/摄像机/引擎读取检查） |
| Windows x64 构建 | **Succeeded，0 errors**，约 70.8 MB |
| 构建版自动演示（真实 D3D11，1600×900，2×30s） | **15 / 15 项检查通过**；比分 **5 : 0**；射门 16/1、射正 14/1、传球尝试 31/35、成功 16/8、扑救 1/7、绝招 15/4、组合 2/0、人机合一 1/0、战阵 4 次（捕鸟行动×2、三角突击×2）、进球事件 5、耳机指令 1、绝招起手 19 / 出脚 7 |
| 补充资料/新机制实机演示（`-featuredemo -capture`） | **13 / 13 项检查通过**；杨聪/战盾首发、战箱库、神盾（本次三档结算为失败神盾，信心 50→44.5，仍真实结算）、逆转传球、战中换人、眼镜蛇盘球、魔蛇射球、自由练习 5v1/重置/结束结算全部 ok；新增追球/场边镜头截图 |
| 核心测试整场（AI 对 AI，2×30s） | 5 : 2；射门 22/4、射正 20/2、传球 9/21 vs 11/33、扑救 0/9、绝招 20/8、组合 0/0、人机合一 0/0、控球 29.6s/17.3s、战阵 4 次、进球事件 7 |

证据：
- `artifacts/unity-core-tests.json`（126/126）
- `artifacts/unity-tests-phase2-4.log`
- `artifacts/unity-buildwin-phase2-3.log`
- `artifacts/unity-runtime-smoke.log`（15/15）
- `artifacts/unity-feature-smoke.log`（13/13）
- `artifacts/unity-match-report.json`
- `artifacts/unity-shots/`（18 张）、`artifacts/unity-feature-shots/`（15 张）

## 5. 修改前后截图

修改前（旧 4.0×1.5m 台体 / 3.6×1.2m 草皮 / 机器人约 0.21m）：

![修改前 · 战术俯瞰](artifacts/unity-phase2-before-tactical.png)

修改后（8.0×5.0m 草皮 / 8.8×5.8m 台体 / 机器人 0.30m / 足球 0.11m）：

![修改后 · 战术俯瞰](artifacts/unity-phase2-after-tactical.png)
![修改后 · 追球转播](artifacts/unity-phase2-follow.png)
![修改后 · 场边直拍](artifacts/unity-phase2-side.png)
![修改后 · 战盾神盾（有效覆盖半径 2.0m）](artifacts/unity-phase2-shield.png)
![修改后 · 自由练习 5v1](artifacts/unity-phase2-practice.png)

## 6. 验收对照与已知限制

| 验收项 | 状态 |
|---|---|
| 场地尺寸和机器人比例协调 | 已落实；8×5m 草皮、0.30m 高/0.21m 宽机器人、0.11m 足球；见修改后截图 |
| 双方五名球员均有充分活动空间 | 已落实；场地面积约为旧场地 6.7 倍，AI 距离按 2× 重新标定 |
| 球员不扎堆，能执行边路突破和中路进攻 | 已改善；AI 接应/逼抢/盯人距离放大，自动演示与核心测试均正常产生边路/中路进攻与多套战阵；仍需真人长时间试玩调平衡 |
| 足球物理正常，无明显穿模/异常弹跳 | 自研确定性物理按新球半径/球门/围挡/弹性系数运行；自动演示与核心测试无异常；未做逐帧穿模压力测试 |
| 球门、禁区、中圈、边界位置正确 | 草皮贴图按 8×5m 重绘：边线/中线/中圈/禁区/球门区/点球点/角球弧；**V0.2 修正：球门位于底线 ±4.0m（不是围挡 ±4.35m），宽 1.40m、高 0.50m、深 0.30m，网后沿 ±4.30m** |
| 三种摄像机模式正常 | 战术俯瞰/追球转播/场边直拍均实机截图；战术俯瞰完整显示台体与两端球门（两侧面板半透明覆盖台体最外沿少量区域） |
| 全部现有技能和组合技能仍可释放 | 核心测试 126/126；自动演示火焰射球/双子星射球/真空零点射球；补充演示神盾/逆转传球/眼镜蛇盘球/魔蛇射球；熔岩封阻/铁甲流星锤/滑浪移动/鲤鱼直体全旋核心测试通过 |
| 所有阵型和战阵在新场地有效 | 4 套阵型归一化站位；9 套战阵条件按新场地缩放；自动演示触发捕鸟行动/三角突击；补充演示触发一字长蛇阵；核心测试三角突击/菱形突击/多套战阵通过 |
| 完整比赛正常开始、结束、结算 | 自动演示 15/15、核心整场 2×30s 正常终场并结算 |
| 原有 117 项核心测试和自动演示重新执行并记录 | 117 项全部通过；新增 9 项场地配置检查，共 126/126；自动演示 15/15 |

**已知限制/待核实：**

1. 本原型没有 Unity `Rigidbody`/`Collider` 组件，足球/机器人物理为自研确定性积分；`BallMass` 等为配置元数据，实际效果由阻力/摩擦/弹性/半径系数决定。若未来迁移到 Unity 物理引擎，需要重新映射这些参数。
2. 机器人模型为程序化模型，仅通过 `bob.localScale` 做高度/宽度比例校准；碰撞/触球/抢断/技能范围由 `GGOArenaConfig` 派生并参与判定，不是只改视觉缩放。模型没有正式骨骼动画/逐帧动作。
3. 技能空间缩放（射程/封阻/神盾覆盖/组合范围×2.0、局部半径×1.6、门将范围×2.0）是本次按新场地重新评估的游戏设计建议，非官方动画数据；`parametersAreOfficial=false`。熔岩封阻/铁甲流星锤仍为 `EffectPendingVerification`。
4. 新场地后平衡发生变化：自动演示 5:0、核心整场 5:2；赤足队进攻仍偏强，传球成功率偏低（自动演示 16/31 vs 8/35；核心 9/21 vs 11/33）。后续需继续调射门/传球/门将/拦截参数。
5. 战术俯瞰为完整显示 8.8×5.8m 台体，镜头较远，机器人约 30px 高、足球约 11px；两侧 HUD 面板会半透明覆盖台体最外沿少量区域。追球/场边镜头下比例清晰。
6. 赛事/剧情/在线模式仍未实现；Unity 仍为 2022.3.62f3c1 + 内置前向管线，不是 Unity 6/URP。
7. 自动演示/补充演示仍使用 `DebugGiveBall/DebugPlacePlayer/DebugHoldAll` 夹具稳定演示；不绕过资格校验、不直接加分。
