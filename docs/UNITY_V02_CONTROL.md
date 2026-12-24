# GGO V0.2：智能教练与实时竞技版本交付记录

> **V0.3 多球队扩展（2026-12-23）**：已新增巴西森巴队、英格兰三狮队、球队选择/动态部署/HUD 与多球队测试；最新交付见 [UNITY_V03_MULTITEAM.md](UNITY_V03_MULTITEAM.md)。本文以下 V0.2.1 数据保留为历史记录。

> 依据《GGO V0.2：智能教练与实时竞技版本.md》实施；同时修正用户指出的球门位置问题：**球门位于底线上（±4.0m），不再位于围挡边界（±4.35m）**。

## 1. 球门位置修正（本次先完成）

- `GGOArenaConfig` 新增 `GoalLineX => PitchHalfL = 4.0m`、`GoalBackX => PitchHalfL + GoalDepth = 4.30m`；`GoalDepth` 由 0.45m 调整为 **0.30m**，球网后沿位于 0.35m 边界缓冲区内。
- `GGOMatchEngine`：球门柱/横梁/球网后沿、射门目标 `gx`、门将站位 `ownX`、`CheckGoal` 进球判定全部改用 `GoalLineX`；围挡/边界仍为 `ContainmentHalfL=4.35m`。同时修正 `TryKeeperSaves` 对客队射门的 `ownX` 符号（`dir * GoalLineX`）。
- `GGOView`：球门柱/横梁/球网/门后灯条/球门柱装饰全部生成在底线 `±4.0m`；草皮底线/禁区/球门区/中圈/点球点/角球弧仍按 8×5m 绘制。
- `GGOBrain` / `GGOSkillSystem`：射门目标、门将站位、前锋抢点、禁区站位、技能射程判定全部改用 `GoalLineX`。
- 阵型门将槽 `x=0.035→0.056`（约在底线前 0.14m）；`GGOTactics.keeperLine` 各战术 +0.02（门将不再站在底线后/球门内）。
- 实机截图：[球门位于底线](artifacts/unity-v02-goal-baseline.png)。

### 1.1 用户反馈补充修复（本次）

- **场上球员姓名牌**：新增屏幕空间中文姓名牌（`GGOApp.BuildNameplates/UpdateNameplates`），每名在场球员头顶显示 `号码 + 中文名`（如 `11 潜龙`、`6 眼镜蛇`）；己方金色、柏亚斯淡紫、当前接管球员青色并带 `▶`、当前选中带 `◆`；带黑色描边/阴影；球员扎堆时按屏幕位置排序并向上错位避让；被侧边 HUD 面板/底部操作栏遮挡的区域自动隐藏；暂停/换人/个人指令/结算覆盖层打开时隐藏。实机截图见 [姓名牌与接管](artifacts/unity-v02-control-takeover.png)。
- **接管入口修复**：此前 `E`/「接管(E)」按钮要求先选中球员，默认选中为「全队」时点击会提示“先点选一名赤足队球员”，容易被认为无法接管。现在 `ToggleTakeover` 在未选中球员时自动选择 `RecommendSwitchId()`（持球者/最近防守者/门将），若选中球员不可接管则回退到推荐球员；`E` 键与右侧「接管(E)」按钮走同一入口。HUD 提示改为“按 E 自动接管持球者/最近球员；点选后 E 接管；Tab 智能切换 / Q 手动切换”。
- **死球/进球期间接管**：`TakeControl` 与 `Tick` 不再因 `PauseReason=="goal"/"foul"` 强制释放控制权；进球/死球停表期间可接管并保留到重新开球；用户暂停（Esc）、中场、终场、换下、失能仍自动释放。控制测试已更新为“进球/死球停表期间可接管并保留控制权（重新开球后继续接管）”。
- **控制演示验证**：`-controldemo` 第一步改为 `SelectTarget(null); ToggleTakeover();`，验证不预选球员也能自动接管（V0.2.1 本次自动接管 `chizu_dynamo`）；随后真实传球、射门、追球镜头跟随、主动抢断（本次未成功但产生真实动作/僵直/冷却）、释放恢复 AI 全部 ok。

### 1.2 移动方向修复（用户反馈）

- **问题**：此前 `W/S/A/D` 直接映射为球场坐标 `+x/-x/-z/+z`。战术俯瞰镜头位于 `+z` 看向原点，屏幕上方是 `-z`、屏幕右方是 `+x`，所以按 `W` 会向右走、按 `A` 会向上走，与玩家看到的画面方向不一致。
- **修复**：新增 `GGOMatchEngine.SetPlayerMoveFromCamera(forwardInput, rightInput, camForward, camRight, sprint)`：把镜头 `forward/right` 投影到球场地面（去掉 y 分量并归一化），再按 `W/S/A/D` 输入合成球场坐标方向。`GGOApp.Update` 每帧用当前 `view.Cam.transform.forward/right` 调用；`F` 传球与 `G` 射门的方向输入也使用同一镜头相对方向。
- **效果**：战术俯瞰下 `W` = 屏幕上方（-z）、`S` = 屏幕下方（+z）、`A` = 屏幕左方（-x）、`D` = 屏幕右方（+x）；追球转播/场边直拍下同样按当前镜头方向移动；不再使用机器人自身局部坐标，也不直接改 Transform。
- **测试**：新增核心测试“镜头相对移动：战术俯瞰下 W 沿镜头前方投影(-z)、D 沿镜头右方投影(+x)，不按机器人局部坐标”；`-controldemo` 的 `move_forward` 改为通过真实镜头输入路径验证，本次 `ok`。
- **HUD 提示**：接管提示改为“WASD按镜头方向移动”。

### 1.3 自由练习姓名牌消失修复（用户反馈）

- **现象**：用户截图显示自由练习 5v1 中场上没有姓名牌；但补充演示的练习截图有姓名牌。
- **根因**：`UpdateNameplates` 的显示条件包含 `reportRoot == null`。`reportRoot` 是结算报告的子节点引用；`BuildGameUiInner` 只销毁了 `overlayRoot` 并把 `overlayRoot=null`，没有清空 `reportRoot`。当玩家在结算/重置练习等路径重新进入自由练习时，`reportRoot` 仍指向已销毁对象（非 null），导致姓名牌永久隐藏。
- **修复**：`StartMatch` 在重建 UI 前调用 `ClearOverlay()`；`BuildGameUiInner` 显式销毁并清空 `reportRoot`；`UpdateNameplates` 显示条件改为只检查 `overlayRoot == null && subRoot == null && personalRoot == null`（报告是 overlay 的子节点，不再单独依赖 `reportRoot` 引用）。
- **回归**：补充演示新增 `practice_reset_after_report_nameplates`：结束训练显示结算报告后直接 `ResetPractice()`，确认姓名牌仍显示（`ok`）；截图 [自由练习重置后姓名牌](artifacts/unity-v02-practice-nameplates.png)。

### 1.4 场上多出静止球员修复 + 场地再放大/角色再缩小（用户反馈）

- **多出静止红队球员的根因**：部署界面的 3D 预览会创建 `PreviewRobot`（5 个红色预览机器人）。`GGOView.ActivateMatch` 只销毁 `Robot_` 前缀，未销毁 `PreviewRobot`；`StartMatch` 也没有先调用 `ClearMatchVisuals`。因此进入比赛/自由练习后，预览机器人仍留在场上且不参与 AI，看起来就是“赤足队多站了几个人，而且不动”。
- **修复**：`GGOView.ActivateMatch` 同时销毁 `Robot_` 与 `PreviewRobot`；`GGOApp.StartMatch` 在 `ActivateMatch` 前调用 `view.ClearMatchVisuals()`。自由练习截图现在只有 5 名赤足队员 + 1 名柏亚斯陪练门将。
- **场地再放大**：`FieldLength 8.0→10.0m`、`FieldWidth 5.0→6.25m`（仍 1.6:1）；台体 `ArenaLength 8.80→10.80m`、`ArenaWidth 5.80→7.05m`；边界缓冲区仍 0.35m；球门仍位于底线 `±5.0m`、网后沿 `±5.30m`、宽 1.40m、高 0.50m、深 0.30m。
- **角色再缩小**：`RobotHeight 0.30→0.24m`、`RobotWidth 0.21→0.18m`；`BallDiameter 0.11→0.10m`；`RobotCollisionRadius 0.085→0.075`、`PlayerSeparation 0.17→0.15`、`TackleRange 0.22→0.20`（仍大于软碰撞间距）；`BallTouchRadius 0.115→0.10`、`BallControlOffset 0.085→0.075`。
- **同步缩放**：球员速度 1.8→2.25×、门将 2.0→2.5×、加速 2.0→2.5×；球速/传球/射门 1.65→2.06×；AI 距离 2.0→2.5×（显式接应/逼抢/盯人/带球/门将距离同步 ×1.25）；技能射程/组合范围/封阻半径/神盾覆盖 2.0→2.5×，局部半径保持 1.6×，门将扑救范围保持 2.0×，击退 1.65→2.06×；战阵距离 2.0→2.5×。时间/能量/冷却/倍率/概率参数不变。
- **摄像机同步**：战术俯瞰 `(0,8.8,12.2)`、追球偏移 `(0.75,3.25,6.5)`、场边 `(1.0,2.75,10.25)`、预览 `(0,6.0,9.0)`；战术俯瞰仍完整显示 10.8×7.05m 台体与两端球门。
- **实机截图**：[新场地/小机器人](artifacts/unity-v021-field.png)、[自由练习 5v1（无多余预览机器人）](artifacts/unity-v021-practice.png)、[接管 HUD](artifacts/unity-v021-control.png)。

## 2. 新增系统：统一球员控制权

### 2.1 控制权状态设计

`GGOTypes.cs` 新增 `GGOControlState`：

| 状态 | 含义 | 行为 |
|---|---|---|
| `AIControlled` | AI 自主控制 | `GGOBrain.Think` 正常决策；默认状态 |
| `PlayerControlled` | 玩家实时接管 | 跳过普通 AI 决策；由 `SetPlayerMove`/`PlayerPass`/`PlayerShoot`/`PlayerTackle`/`PlayerIntercept`/`PlayerDribble` 驱动；仍走 `IntegratePlayer` 的加速/转向/碰撞/边界/球权物理 |
| `CommandControlled` | AI 执行玩家短期指令 | 保留 `GGOIntent`；AI 仍决策但按指令目标/优先级执行；指令到期自动回 `AIControlled` |
| `Disabled` | 失能/离场/不可操作 | `foulLock>0`、离场、门将失明等；自动释放玩家控制权 |

统一入口在 `GGOMatchEngine`：`TakeControl`、`ReleaseControl`、`SetPlayerMove`、`PlayerPass`、`PlayerShoot`、`PlayerTackle`、`PlayerIntercept`、`PlayerDribble`、`RecommendSwitchId`、`IsOperable`、`GetPassHint`、`GetShootHint`。UI/AI/引擎不各自修改控制状态。

### 2.2 控制权规则落实

- 同一时间最多接管一名己方球员；切换接管时旧球员恢复 `AIControlled`。
- 接管时取消该球员未执行的普通 AI 意图/移动目标，保留球权、物理、碰撞、技能持续效果、能量、冷却、属性、战术/战阵效果。
- 其他己方球员与对手 AI 继续运行（`RunBrainsAndPhysics` 仅对 `PlayerControlled` 跳过 `GGOBrain.Think`）。
- 不能接管对方球员（`TakeControl` 校验 `team==0`）。
- 暂停（`PauseUserPaused`）、进球/死球（`PauseReason`）、中场/终场（`HandleClockExpired`）、训练结束（`EndPractice`）、换下（`Substitute`）、失能/离场（`IsOperable=false`）均自动 `ReleaseControl`；`Tick` 首部兜底检查。
- 释放时清理玩家输入、保留当前速度/位置、设置 `aiResumeAt=ClockMs+120ms`，AI 重新决策；速度变化受 `accel*dt` 限制，不瞬移/不瞬间反向。
- 接管期间释放绝招仍调用原 `CastSkill`/`Skills.Activate`，保留归属、能量、冷却、距离/角度、领队兼容、人机同步、组合参与者校验。

## 3. 输入映射表

| 按键 | 教练指挥模式（未接管） | 实时接管模式（PlayerControlled） |
|---|---|---|
| `E` | 接管当前选中己方球员 | 释放控制权，AI 恢复控制 |
| `Tab` | 智能推荐切换选中（持球者/最近防守者/门将） | 智能切换并接管推荐球员 |
| `Q` | 手动切换下一名己方球员 | 手动切换接管下一名己方球员 |
| `W/S/A/D` | 耳机指令：前进/后退/左移/右移 | 实时移动：按当前镜头方向投影到球场（战术俯瞰：W=屏幕上方 -z、S=下方 +z、A=左方 -x、D=右方 +x；追球/场边镜头同理） |
| `Shift` | 耳机指令：加速 | 加速（持续消耗体力，额外消耗能量；不无限加速） |
| `Space` | — | 持球：主动盘带变向（短时提速/护球）；无球：防守变向 |
| `F` | 耳机指令：传球 | 实时传球（按输入方向选最优队友，走原 `EvaluatePassOptions/ExecutePass`） |
| `G` | 耳机指令：射门 | 按住蓄力，松开射门（方向/力度/蓄力/误差/门将/封堵判定） |
| `V` | 耳机指令：抢断 | 主动抢断（距离/冷却/体力/方向判定，失败短暂僵直） |
| `B` | 耳机指令：拦截 | 主动拦截（短时扩大触球范围，进入冷却） |
| `R` | 释放选中球员绝招 | 释放当前接管球员绝招（原资格校验） |
| `C` | 耳机指令：减速 | 切换追球转播是否跟随接管球员 |
| `1-8 / 0` | 全队 8 战术 / 均衡 | 同左（其他球员仍服从全队战术） |
| `Z` | 轮换阵型 | 同左 |
| `T` | 选中潜龙 | 同左 |
| `M` | 静音切换 | 同左 |
| `Esc` | 暂停/继续 | 暂停并自动释放控制权 |
| 鼠标左键 | 点选己方球员/拖动镜头 | 点选其他己方球员会切换接管；拖动镜头 |

个人指令面板（右侧「个人指令」按钮）：前插、回防、接应、拉边、盯防、压迫持球人、原地保持位置；目标为当前选中球员，由 AI 执行（`CommandControlled`），不等同于实时接管；实时接管中不生效并提示先按 `E` 释放。

## 4. 玩家操控与 AI 协同逻辑

### 4.1 实时移动

- `SetPlayerMove(x,z,sprint)` 写入球场坐标方向；`RunBrainsAndPhysics` 为接管球员设置 `moveTarget = pos + dir*2.0`，由现有 `IntegratePlayer` 计算目标速度、加速度、转向、边界钳制、球员软碰撞、球权物理。
- 速度上限由球员 `maxSpeed`（属性换算×场地比例）决定；加速 `accel`、转向 `turnRate` 保留；`Shift` 时 `urgency=1`，`IntegratePlayer` 以 ×1.18 速度上限并消耗体力，接管冲刺额外消耗能量；松开方向键 `moveTarget=null`，按指数阻尼自然减速。
- 持球/无球状态在 HUD 与 `mode` 中区分（Carry/Support）；`actionLock` 期间移动目标被现有物理系统停止/限制，不绕过技能硬直。

### 4.2 实时传球

- `PlayerPass(dirX,dirZ)` 调用 `EvaluatePassOptions`（队友距离、空位、线路拦截、跑动提前量、战术/个性评分）；有方向输入时按 `align*1.25 + score*0.18` 选最优队友；最终调用 `ExecutePass`，保留传球误差、拦截、接球、出界/球权转换。
- HUD 提示：接管持球时显示推荐接应目标/方向（`GetPassHint` 可用；当前 HUD 在接管提示与战报流中反馈传球目标）。

### 4.3 实时射门

- `PlayerShoot(dirX,dirZ,charge)` 设置 `playerShootUseAim/playerShotAimZ/playerShotPower/playerShotCharge`，调用原 `ExecuteShot`：方向由输入/球门决定，蓄力 0.35–1.0 映射力度 0.8–1.2×；误差受射门属性、距离、移动速度、防守干扰、蓄力、门将状态、技能/战阵加成影响；不保证必进。
- 消耗能量 3、体力 2；`G` 按住蓄力、松开出脚；HUD 显示接管提示与战报流反馈。

### 4.4 抢断/拦截/盘带

- `PlayerTackle`：无球、对方持球、距离 ≤ `Arena.TackleRange(0.22m)+tackleRangeBonus`、冷却/硬直/体力校验；调用原 `ResolveTackle`（属性、方向、技能规避、犯规/击退）；设置 0.52s 冷却、消耗能量 4/体力 3；失败短暂 `actionLock=0.22s`。
- `PlayerIntercept`：无球、冷却/硬直/能量校验；短时 `interceptRadiusBonus += BallTouchRadius*0.6`（650ms），进入 0.35s 冷却、消耗能量 3/体力 2；由原触球/拦截判定生效。
- `PlayerDribble`：持球时短时 `speedBoostMult=1.15`（260ms）、`actionLock=0.08s`、0.60s 冷却、消耗能量 2/体力 1.5；无球时防守变向（短硬直/冷却）。
- 重要修正：`TackleRange` 从 0.14m 调整为 **0.22m**，必须大于球员软碰撞间距 `PlayerSeparation=0.17m`，否则球员被软碰撞挡住永远无法进入抢断范围（本次实测发现并修复）。

### 4.5 AI 协同

- 接管球员持球时，`GGOBrain.OffBallAttack` 对队友提高接应 urgency 至 ≥0.78，并按职责给出“前锋主动前插抢点 / 中场主动接应出球线路 / 边路拉开宽度并保护身后”的行为；`SupportSpot` 继续按阵型/战术/战阵提示跑位。
- 接管球员无球时，其他队友仍按 `Defend` 选第一/第二上抢者、盯人、保护禁区；`ArrayHint` 让全队向战阵站位靠拢（含防守战阵 override）。
- 全队 8 战术仍通过 `GGOTactics` 影响 `lineShift/pressHeight/pressIntensity/attackWidth/defendWidth/passForward/shotBias/dribbleBias/keeperLine` 等，接管球员按玩家输入行动，其他球员继续服从战术。
- 个人指令 `Support/Wide/Mark/Press/Hold` 已加入 `GGOCommandType`、`CommandLabel`、`DescribeUnderstanding`、`FinalizeIntent`；`IssueCommand` 设置 `CommandControlled`，到期自动回 `AIControlled`。

### 4.6 智能切换与摄像机

- `RecommendSwitchId`：对方射门在途 → 优先门将；己方持球 → 持球者；对方持球 → 距对方持球者最近的己方非门将；否则距球最近的非门将。`Tab` 智能切换，`Q` 手动切换；玩家仍可点选任意己方球员。
- 追球转播（CameraMode=1）在 `FollowControlled=true` 且存在接管球员时，以接管球员为跟随目标；位置/目标平滑阻尼，`wantPos` 钳制在台体范围内避免越界；`C` 或右侧「镜头跟随」按钮切换开关。战术俯瞰/场边直拍保持原全场景取景。

### 4.7 HUD

- 左侧选中卡：`● 实时接管` / `○ AI/教练` 状态、球员名/号码/位置、能量/体力条、当前绝招/冷却/能量消耗、接管操作提示。
- 右侧底部：`接管(E)/释放(E)`、`个人指令`、`镜头跟随：开/关`、`换人调整`；自由练习时保留重置/结束训练。
- 战报流：接管/释放/个人指令/传球/射门/抢断/拦截/盘带/绝招均写入事件与反馈；接管时显示操作提示。

## 5. 比赛节奏与平衡调整（本次）

- AI 射门倾向：决策阈值 1.02→1.18；射程系数 1.38→1.22；防守干扰惩罚 0.4/0.18→0.55/0.28。
- 射门误差：`ExecuteShot` 统一 `sigma×1.18`；玩家射门再按蓄力/移动速度修正，避免接管必进。
- 门将：`KeeperReachBase/Reaction/Agility/Bonus` 提高（0.10/0.045/0.025/0.015），改善扑救。
- 传球：降低拦截概率（基础 0.12→0.08、系数 0.36→0.28、速度惩罚 0.04→0.03、上限 0.75→0.60），慢球阈值按球速比例缩放。
- 实测结果见 §6；传球成功率仍偏低，需后续继续调（见 §8）。

## 6. 测试、构建与实机结果

| 验证 | 结果 |
|---|---|
| 核心测试 | **159 / 159 通过**：原有 117 项全部回归通过；第二阶段 9 项场地配置检查通过；新增 **33 项 V0.2 控制测试**全部通过（含镜头相对移动） |
| Windows x64 构建 | **Succeeded，0 errors**，约 70.8 MB |
| 自动演示（`-autodemo -capture -half=30`） | **15 / 15 通过**；比分 **2 : 3**；射门 13/4、射正 13/4、传球尝试 22/32、成功 8/15、扑救 0/7、绝招 18/5、组合 1/0、人机合一 1/0、战阵 3 次（三角突击×1、捕鸟行动×2）、进球事件 5、耳机指令 1、绝招起手 23 / 出脚 6 |
| 补充资料/新机制演示（`-featuredemo -capture`） | **14 / 14 通过**；`practice_reset_after_report_nameplates` ok；神盾本次 save 成功，信心 50→52.6；杨聪/战盾/逆转传球/换人/眼镜蛇/自由练习全部 ok；16 张截图 |
| 实时操控演示（`-controldemo -capture`，真实比赛状态，不使用 DebugGiveBall/DebugPlacePlayer/DebugHoldAll） | **9 / 9 项 ok**：不预选自动接管（`chizu_dynamo`）、镜头相对前进移动、Shift 加速、真实传球（传给潜龙 6.2m）、真实射门（蓄力 85%）、追球镜头跟随接管球员（`chizu_titan`）、真实主动抢断（本次未成功但产生真实动作/僵直/冷却）、释放恢复 AI、演示完成；8 张截图 |
| 核心测试整场（AI 对 AI，2×30s） | 2 : 0；射门 7/12、射正 6、传球 7/18 vs 13/29、扑救 9/2、绝招 14/8、组合 0/0、战阵 3 次、进球事件 2 |

证据：
- `artifacts/unity-core-tests.json`（159/159）
- `artifacts/unity-tests-v021-2.log`
- `artifacts/unity-buildwin-v021-1.log`
- `artifacts/unity-runtime-smoke.log`（15/15）
- `artifacts/unity-feature-smoke.log`（14/14）
- `artifacts/unity-control-smoke.log`（9/9；本次抢断因对方出球未发生）
- `artifacts/unity-match-report.json`
- `artifacts/unity-shots/`（18 张）、`artifacts/unity-feature-shots/`（15 张）、`artifacts/unity-control-shots/`（8 张）

### 6.1 新增 33 项控制测试覆盖

控制权：AI→玩家接管、接管跳过普通 AI 而其他球员仍 AI、同时最多一名、不能接管对方、玩家→AI 恢复（清输入/保留速度/重新决策）、释放后 AI 恢复行动、换下释放、失能释放、暂停释放、死球释放、中场释放、终场释放、接管首帧无位置突变、释放后速度变化受加速度限制。

操作：W 前进真实位移/速度受属性限制、松开自然减速、Shift 加速消耗体力且不无限加速、实时传球产生 pass 事件、实时射门真实出脚且力度/蓄力/门将判定保留、实时抢断（距离/冷却/体力/失败僵直）、抢断冷却、实时拦截（扩大触球范围/冷却）、拦截冷却、实时盘带（短时提速/冷却）、盘带冷却、接管期间绝招仍走原资格校验。

协同/指令：智能切换推荐（持球者/最近防守者/对方射门推荐门将）、玩家持球时队友 AI 主动接应/前插/拉边、个人指令 CommandControlled 且不等同接管、个人指令反馈、实时接管中个人指令不生效。

## 7. 修改文件清单

| 文件 | 修改 |
|---|---|
| `Assets/Scripts/Core/GGOTypes.cs` | 新增 `GGOControlState`、`GGOCommandType` 新个人指令、玩家输入/控制状态/冷却字段 |
| `Assets/Scripts/Core/GGOMatchEngine.cs` | 球门底线修正；统一控制权入口与 33 项测试对应方法；`SetPlayerMoveFromCamera` 镜头相对移动；`RunBrainsAndPhysics` 接管分支；`IntegratePlayer` 接管冲刺能量消耗；`ExecutePass` 支持方向优选；`ExecuteShot` 玩家瞄准/蓄力/误差；`IssueCommand` 新指令/CommandControlled/拒绝接管球员；`Substitute`/`HandleClockExpired`/`EndPractice`/`Tick` 释放控制权；平衡调整 |
| `Assets/Scripts/Core/GGOBrain.cs` | 球门底线修正；`FinalizeIntent` 新个人指令；接管持球时队友接应 urgency/文案；`ArrayHint` 输出战阵 id 与防守战阵 override；射门倾向/干扰调整 |
| `Assets/Scripts/Core/GGOSkillSystem.cs` | 球门底线修正 |
| `Assets/Scripts/Config/GGOArenaConfig.cs` | `GoalDepth=0.30`、`GoalLineX/GoalBackX`；`TackleRange=0.22`；门将范围/平衡参数 |
| `Assets/Scripts/Game/GGOApp.cs` | 接管/释放/智能切换/手动切换/移动/加速/蓄力射门/传球/抢断/拦截/盘带/镜头跟随热键；WASD 按当前镜头方向投影到球场；HUD 接管状态/按钮/个人指令面板/中文姓名牌；`-controldemo` 真实比赛演示 |
| `Assets/Scripts/Game/GGOView.cs` | 球门/门柱/球网/装饰生成在底线；追球镜头跟随接管球员并钳制范围 |
| `Assets/Scripts/Editor/GGODatabaseSeeder.cs` | 门将槽 x=0.056（底线前） |
| `Assets/Scripts/Core/GGOTactics.cs` | `keeperLine` 各战术 +0.02（门将站在底线前） |
| `Assets/Scripts/Editor/GGOCoreTestRunner.cs` | 新增 33 项控制测试；场地配置检查加入球门底线/网后沿；全场比赛 guard 放宽以容纳进球停表 |
| `docs/UNITY_V02_CONTROL.md` | 本文件 |

## 8. 已知问题与下一阶段建议

1. **平衡变化**：新场地/小角色后自动演示 2:3（柏亚斯胜）、核心整场 2:0；射门 13/4 与 7/12，扑救 0/7 与 9/2；传球成功率仍低（自动演示 8/22 vs 15/32；核心 7/18 vs 13/29）。赤足队不再一边倒，但传球成功率仍需继续优化接球跑位/提前量/拦截概率。
2. **实时操控演示的抢断**：本次真实比赛抢断未成功但产生真实动作/僵直/冷却；控制测试中抢断成功/失败路径均覆盖。真人试玩可继续调抢断成功率/范围。
3. **物理组件**：仍为自研确定性物理，无 Unity Rigidbody/Collider；`BallMass` 等为配置元数据；若迁移 Unity 物理需重新映射。
4. **表现**：程序化模型/合成音效，无正式骨骼动画/配音/BGM；接管时机器人没有独立带球/射门动作动画，使用现有移动/倾斜/VFX/球物理表现。
5. **HUD 提示**：场上中文姓名牌已加入（号码+姓名、颜色区分、避让、遮挡隐藏）；接管提示/传球目标/射门蓄力通过选中卡、战报流、Toast 反馈；尚未绘制球场上的传球路线/射门目标区域 3D 指示线（`GetPassHint/GetShootHint` 已提供数据，可后续接入）。
6. **镜头**：接管跟随仅在追球转播模式生效；战术俯瞰/场边直拍保持全场景取景；`C` 可切换跟随开关。
7. **个人指令**：7 条新指令已接入 AI 意图与反馈；部分指令（盯防/压迫）为简化行为，后续可继续细化。
8. **未实现**：赛事/剧情/在线模式仍未实现；Unity 仍为 2022.3.62f3c1 + 内置前向管线，不是 Unity 6/URP。
9. **自动演示夹具**：`-autodemo`/`-featuredemo` 仍使用 `DebugGiveBall/DebugPlacePlayer/DebugHoldAll` 稳定演示；`-controldemo` 使用真实比赛状态，不使用这些夹具；正常玩家操作实现不依赖夹具。
