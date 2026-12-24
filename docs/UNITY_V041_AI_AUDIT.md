# GGO V0.4.1 比赛 AI 与攻防机制审计报告

**审计基线：** V0.3.4（Unity 2022.3.62f3c1，内置前向管线，自研确定性物理）
**审计范围：** 仅现有比赛 AI 与攻防机制；不涉及赛事/剧情/在线/新球队/抽卡。
**审计方式：** 以当前工程源码为准，逐项核对调用链、参数与实测表现；未假设不存在的类/字段。

## 0. 基线数据（V0.3.4 最终构建）

| 项目 | 结果 |
|---|---|
| 核心测试 | 185/185 |
| 自动演示 | 15/15；赤足 5:0 柏亚斯；射门 19/1、射正 17/1、传球 17/24、成功 7/5、扑救 0/8、绝招 14/6、组合 1/0、人机合一 1/0、战阵 4 次、进球事件 5 |
| 补充演示 | 14/14；神盾 save 成功 confidence=53.3 |
| 实时操控演示 | 9/9；真实主动抢断成功夺回球权 |
| 多球队演示 | 8/8 |
| 核心整场（AI 对 AI，2×30s） | 赤足 3:0 柏亚斯；射门 18/0、射正 15/0、传球 10/26 vs 7/44、扑救 0/3、绝招 19/6、战阵 5 次、进球事件 3 |

**基线主要问题：**
1. 传球成功率仍偏低（自动演示赤足 7/17、柏亚斯 5/24；核心 10/26 vs 7/44），且缺少短传/直塞/长传的行为区分。
2. 射门/射正偏多、门将扑救偏少（自动演示扑救 0/8、核心 0/3），门将站位/扑救判定偏窄。
3. 防守 AI 有第一/第二防守人与盯人，但区域保护、禁区保护、危险球员盯防、失败后恢复仍偏简化。
4. 球队风格参数中 `formationDiscipline`、`counterAttackPreference` 基本未接入行为；`defenseAggression` 只用于绝招概率。
5. 缺少四球队多随机种子、主客场/攻守交换的完整对战矩阵与风格行为指标。

---

## 1. 持球决策

**调用链：** `GGOMatchEngine.RunBrainsAndPhysics` → `GGOBrain.Think` → `carrier == p` → `GGOBrain.OnBall` → 返回 `GGOBrainRequest.Pass/Shoot/Skill/None` → `RunBrainsAndPhysics` 执行 `ExecutePass/ExecuteShot/Skills.Activate`。

**现有参数/逻辑：**
- 领队明确 `Pass/Shoot` 指令优先；
- `autoSkills` 下按 `GGOSkillEffectKind` 概率释放绝招：射门 `0.26×shotAppetite×shootingPreference`、盘带 `0.16×dribbleFlair×dribblePreference`、传球 `0.16×passFocus×passingPreference`、防守 `0.22×defenseAggression`；人机合一 ×0.75、组合 ×0.8；
- `EvaluateShotDesire` 与 `EvaluatePassOptions` 比较：`shootVal > 1.18 - 0.2×riskTolerance` 且 `passScore < shootVal×1.22 - 0.22` 或 `Ball.sinceTouch > 0.55` → 射门；否则 `bestPass.score > (sinceTouch<0.26 ? 0.62 : 0.4)` 且 `risk < 0.86` → 传球；否则 `CarryTarget` 盘带。
- `nextThinkAt` 间隔 180ms；`actionLock`/`foulLock`/`debugHold` 时不做决策。

**问题：**
- 传球选项只有统一评分，没有短传/直塞/长传类型；`bestPass.score` 受 `forward` 权重影响大，容易优先冒险向前传球。
- 接球后下一步决策没有显式“接球后立即观察射门/回做/继续带球”的状态；依赖下一次 180ms `OnBall` 重新计算。
- 持球决策对球队 `passingPreference` 只作用于绝招概率，未作用于普通传球评分。

**建议修改位置：** `GGOBrain.OnBall`、`GGOMatchEngine.EvaluatePassOptions`、`ExecutePass`、`GainFromPassTouch`。

---

## 2. 盘带决策

**调用链：** `OnBall` 无传球/射门机会 → `CarryTarget`；`IntegratePlayer` 按 `moveTarget` 加速/转向/碰撞；`DribbleBallWithHolder` 把球保持在持球者前方。

**现有参数：**
- `CarryTarget`：朝对方球门、避开最近防守者、按 `tactic.wideFocus/centralFocus` 拉边/内切、按 `activeArray.wingRunBonus` 拉边；`urgency = clamp(0.52 + 0.24×dribbleFlair×tactic.dribbleBias, 0.35, 0.95)`。
- 盘带绝招：`dribbleSpeedMultiplier`、`tackleResistance`、`controlRadiusBonus`、`orbitRadius`、`turnAbility` 等由 `GGOSkillSystem` 生效。
- 球员个性 `dribbleFlair` 影响盘带绝招概率与 `urgency`。

**问题：**
- `CarryTarget` 只按“避开最近防守者”转向，没有按球队 `dribblePreference` 调整突破倾向；`dribblePreference` 只作用于绝招概率。
- 没有统计盘带行为指标，无法量化森巴“盘带突破”与三狮“长传组织”的差异。

**建议修改位置：** `GGOBrain.CarryTarget`、`OnBall`、`GGOMatchEngine.PlayerDribble`/`GGOSkillSystem.Activate`（行为计数）。

---

## 3. 传球目标评分

**调用链：** `OnBall`/`KeeperBrain`/`PlayerPass` → `GGOMatchEngine.EvaluatePassOptions` → 排序 → `ExecutePass`。

**现有参数：**
- `ps = Arena.PassDistanceScale`（当前 2.15）；
- 距离过滤 `d0 < 0.095×ps`；`speedBase = (1.25 + 0.5×passing/100)×PassSpeedScale`（当前 PassSpeedScale=1.15，未提高）；
- 提前量 `lead = clamp(flight×0.55, 0, 0.34×ps)`，有 `mate.moveTarget` 时按目标方向/速度预测；
- 评分：`forward/ps×1.72×passForward`、`(openness-0.5)×0.52`、`(laneScore-0.5)×0.8×passRisk`、`-markPressure×0.5/max(0.55,passRisk)`、距离惩罚、`toKeeper -1.4`、前锋 +0.1、反击/边路/中路/快速传递修正、领队 `passBias×0.15`、战阵 `passAccuracyBonus×0.8`；
- `risk = clamp01(1 - laneScore×0.72 - openness×0.28)`；
- `ExecutePass`：`sigma = max(0.004, (1-passing)×0.045 + distance×0.008×PassErrorDistanceScale - bonuses)`；`errAngle = Gaussian×sigma`；球速 `clamp((speedBase + d×0.45×PassSpeedScale)×quick×bonuses, 1.15×PassSpeedScale, 3.05×PassSpeedScale)`。

**问题：**
- 没有 `passType` 字段，短传/直塞/长传共用同一提前量、误差与风险模型。
- 评分对“安全短传”没有额外奖励，对“直塞/长传”没有类型化风险与收益。
- `passingPreference` 未进入普通传球评分。
- 接球者迎球已在 V0.3.3 修复（`LooseBall` 指定接球者分支），但接球后的下一步决策未显式化。

**建议修改位置：** `GGOPassOption`/`GGOPendingPass` 增加 `passType`；`EvaluatePassOptions` 分类与评分；`ExecutePass` 按类型调整提前量/误差/事件；`GainFromPassTouch` 设置接球后决策状态。

---

## 4. 接球者跑位

**调用链：** `Think` → `carrier == null` → `LooseBall`；`LooseBall` 开头检查 `PendingPass.toId == p.Id && Ball.lastTouchKind == "pass"` → 预测落点 → `Support` 高优先级；否则按最近两人追球/其余站位。

**现有参数：**
- 迎球 `horizon = clamp(dToBall / max(0.55×S, sp + 0.4×S), 0.06×S, 0.55×S)`，`meet = ball.pos + ball.vel×horizon×0.95`，`urgency=0.98`；
- `OffBallAttack` 中也有迎球分支（`horizon` 0.06–0.48×S，0.95 系数，urgency 0.86），但传球在途时 `CarrierId=null`，实际主要走 `LooseBall`；
- `SupportSpot` 负责无球接应站位，含前锋进禁区、边路/中路、反击前插、避开防守者、战阵提示。

**问题：**
- 迎球只按当前球速/距离预测，未按短传/直塞/长传类型区分跑位（直塞应更积极前插，长传应迎落点）。
- 接球者与持球者/其他接应者的跑位优先级没有按球队 `passingPreference`/`attackAggression` 调整。
- 接球后没有“下一步决策”标记。

**建议修改位置：** `GGOBrain.LooseBall`、`OffBallAttack`、`SupportSpot`；`GGOPendingPass.passType`。

---

## 5. 射门意愿

**调用链：** `OnBall` → `EvaluateShotDesire` → 与 `bestPass.score` 比较 → `GGOBrainRequest.Shoot` → `ExecuteShot`。

**现有参数：**
- `rel.x < 0.4` 返回 -1；
- `range = (1.22 + 0.42×shotAppetite×tactic.shotBias + 0.1×shooting/100)×AiDistanceScale×shootingPreference`；
- `value = -0.42 + distanceQuality×1.2 + angleQuality×0.6 + keeperOpen + attrBoost + (shootingPreference-1)×0.25 + (shotAppetite-0.75)×0.55 + (riskTolerance-0.8)×0.22`；
- `× (0.74 + 0.26×tactic.shotBias)`；压力惩罚：最近对手 < MarkDistance 0.55、< SupportDistance×0.7 0.28；门将离门越远 `keeperOpen` 越高；领队 `shotBias×0.25`；战阵射门加成；落后/压力加成。
- 阈值 `1.18 - 0.2×riskTolerance`。

**问题：**
- 射门意愿只看最近一名对手距离，没有考虑射门线路上的封堵人数/角度遮挡。
- 没有考虑球员当前速度/动作状态对射门意愿的影响（`ExecuteShot` 只在玩家蓄力时考虑速度）。
- 射门意愿与门将站位/射门角度已有，但门将 `keeperOpen` 只按离门距离，未按门将横向站位。

**建议修改位置：** `EvaluateShotDesire`、`ExecuteShot`。

---

## 6. 射门目标选择

**调用链：** `ExecuteShot` → 计算 `targetZ`/`speed`/`sigma`/`lift`/`spin` → 设置 `Ball.vel` → `PredictBallAtX` 判 onTarget → `ActiveShot` → `TryKeeperSaves`/`CheckGoal`。

**现有参数：**
- `side = kz > 0.015 ? -1 : kz < -0.015 ? 1 : random`；`targetZ = clamp(side×0.162×goalScale + kz×0.1×goalScale, ±(GoalHalfWidth-0.038×goalScale))`；
- `speed = (1.95 + 0.74×shooting + 0.4×strength/100)×power×speedMult×(1.06 - clamp(d/(3.2×ShotDistanceScale),0,0.24))×arrayBonus×ShotSpeedScale`（ShotSpeedScale=1.45，未提高）；
- `pressure = NearestOppDist < 0.15×AiDistanceScale ? 0.55 : 0`；
- `sigma = max(0.004, (1-accuracy)×0.102 + d×0.036×ShotDistanceScale + pressure×0.05 - skillAccuracy - shotAccuracyBonus)`；玩家蓄力时 `× (1.18 - 0.28×charge)`，移动时 ×1.12；`sigma×1.18`；`err = Gaussian×sigma×0.55`；
- `lift = (0.07 + 0.12×shooting + skill.lift)×ShotLiftScale`；`spin` 仅技能弧线；
- 门将读球：普通射门 `reads=true`，`reactUntil = 200 + 80×(1-reflex)`；技能 `readProb = clamp(0.12+0.22×reflex+0.12×pos+0.35×0.24, 0.08,0.72)`；`keeperReadNoise` 普通 `0.12×(1-reflex)×KeeperNoiseScale`，技能 `0.065×KeeperNoiseScale`。

**问题：**
- 目标选择只按门将 z 的符号选边，没有按门将横向站位/射门角度/距离选择近角/远角/中路；`targetZ` 固定 0.162×goalScale，缺少“打门将反侧/远角”的明确逻辑。
- 射门误差没有考虑球员当前移动速度（AI 射门）与射门线路上的封堵人数；`pressure` 只看最近一人。
- 射门高度 `lift` 只依赖 shooting 与技能，没有按距离/门将位置选择低平/高球。
- 射门意愿与射门目标选择之间没有“射门类型/目标区域”的显式数据。

**建议修改位置：** `ExecuteShot`（目标 z、lift、sigma、pressure、motion penalty）；`EvaluateShotDesire`（封堵人数/角度）。

---

## 7. 防守站位

**调用链：** `Think` → `carrier != null && carrier.team != p.team` → `Defend` → 返回 `Tackle/Cover/Intercept` 目标；`IntegratePlayer` 执行移动。

**现有参数：**
- `pressStyle = team.def.pressingPreference`；`pressIntensity = tactic.pressIntensity×pressStyle`；
- 战阵防守提示优先（`four_lane_intercept/diamond_defense/snake_line/diamond_assault/triangle_assault/three_cannon/three_cannon_chariot/chizu_wings`）；
- 自动防守绝招：距持球者 < 0.42×S 时按 `0.28×pressDrive` 概率释放；
- 第一防守人：按距离、职责、`pressDrive`、赤足卫星/核能硬编码加成排序；第二防守人：剩余最近者，距离 < 0.52×S 或 `pressIntensity>1.1` 且 < 0.85×S；
- `shouldPress = !carrier.IsKeeper && ballRel.x >= tactic.pressHeight / max(0.6, pressStyle)`；
- 上抢目标：`carrier.pos + carrier.vel×lead + goalSide×(0.05/0.14)×S`；`lead = clamp(0.07+0.05×pressIntensity, 0.06,0.14)`；
- 非上抢者：`StationFor(defend)`；若 `ballRel.x < 0.56` 且位置 CB/DF/DMF/SW → 选择威胁最大对手（距离本方球门近、横向匹配、CB 对前锋加成）→ 卡在对手与球门之间 `0.085×S`，与站位 Lerp 0.62；否则回收站位 + 球侧偏移；野马/滑翔有专属修正；战阵提示 Lerp 0.95。

**问题：**
- 区域保护/禁区保护只通过 `StationFor` + 盯人 Lerp 实现，缺少明确的“球在危险区域时后卫回收禁区、中场收缩”的规则。
- 危险球员盯人只按距离本方球门 + 横向匹配，未按对手角色/威胁类型/持球者分球线路细化。
- 防守失败后的恢复：`ResolveTackle` 失败只给持球者 `actionLock 0.09`/`shield 0.24`、抢断者 `tackleCooldown 0.76`；没有显式“失位后回位”状态。
- 第一/第二防守人排序含赤足球员硬编码加成；其他球队没有对应个性化逼抢权重（虽然 `pressDrive` 有）。
- `defenseAggression` 未进入防守站位/逼抢强度；`formationDiscipline` 未进入回收站位。

**建议修改位置：** `GGOBrain.Defend`、`StationFor`、`GGOMatchEngine.ResolveTackle`（失败恢复/失位）。

---

## 8. 抢断和拦截

**调用链：** AI：`Defend` 返回 `Tackle` 目标 → `IntegratePlayer` 移动 → `ResolveBallInteractions` 持球者分支：对方在 `TackleRange + tackleRangeBonus` 内按 `attempt = clamp01((0.34+0.55×tackling/100+0.25×防守型加成)×0.085×intentTackle1.3)` 概率 → `ResolveTackle`。玩家：`PlayerTackle` → 距离/冷却/硬直/体力校验 → `ResolveTackle`；`PlayerIntercept` 扩大 `interceptRadiusBonus` 650ms。

**现有参数：**
- `ResolveTackle` 成功率：`0.18 + 0.55×tackling/100 + 0.25×strength/100 - 0.45×holder.dribbling/100 - 0.2×holder.ballControl/100 + tackleSuccessBonus - holder.tackleResistance + skill/activeDefense/array/leader`；玩家接管 +0.18；clamp 0.05–0.95；
- 失败：`foulChance = 0.06×tactic.tackleAggression×(1-leader.discipline)`（0.02–0.2）→ 犯规任意球；否则持球者 `actionLock 0.09`/`shield 0.24`、抢断者 `tackleCooldown 0.76`；
- 拦截：`ResolvePlayerBallTouch` 对传球 `catchP = clamp(0.03 + 0.16×interceptSkill + (speed < 1.7×BallSpeedScale ? 0.08 : 0) - speed×0.012 + arrayBonus, 0.02, 0.32)`；失败 `DeflectBall` 并 `FailPass`。

**问题：**
- AI 抢断尝试概率与 `tackleAggression`/`defenseAggression`/`pressingPreference` 关联弱；`attempt` 只受 `intent Tackle` 1.3 影响。
- 抢断失败后没有明确的“失位/回位”状态，只有冷却；防守 AI 可能继续按原目标追。
- 拦截概率已下调，但拦截后的二点球/保护站位仍主要靠 `LooseBall` 最近两人。

**建议修改位置：** `ResolveTackle`、`ResolveBallInteractions`、`Defend`、`LooseBall`。

---

## 9. 门将站位与扑救

**调用链：** `Think` → `p.IsKeeper` → `KeeperBrain`；`TryKeeperSaves` 在 `ResolveBallInteractions` 中每帧调用；`SaveByKeeper`/`ResolveShieldSave` 结算。

**现有参数：**
- `KeeperBrain`：`lineX = FromAttackFrame(tactic.keeperLine)`；无射门时 `targetZ = clamp(Ball.pos.z×0.6, ±GoalHalfWidth×0.8)`；射门威胁 `towardOwn && speed > 0.85×BallSpeedScale && sinceTouch<4 && ballRel.x<0.52` → `PredictBallAtX(ownX)` → `targetZ = clamp(lz + keeperReadNoise, ±(GoalHalfWidth+0.05×S))`，`targetX = ownX + dir×min(0.3×S, 0.032×S + tHit×0.075×S)`；`reactUntil` 前只准备不移动；`keeperReadNoise` 由 `ExecuteShot` 设置；`reactUntil` 普通 200+80×(1-reflex)，技能 110 - penalty×1000；`readProb` 技能 0.12+0.22×reflex+0.12×pos+0.35×0.24；`KeeperReachBase=.10, Reaction=.045, Agility=.025, Bonus=.015`；`KeeperSaveZone=.50, KeeperSaveLine=.18, KeeperSaveHeight=.30`；`KeeperReachScale=2.0` 仅用于技能 `saveReachBonus`；
- `TryKeeperSaves`：`reach = (base + reaction×reaction/100 + agility×agility/100 + bonus + activeSaveReachBonus)×(blind?0.55:1)`；`if (distLine > KeeperSaveZone && V2.Dist(keeper.pos, ball) > KeeperSaveLine) return;`；`if (dz < reach && dy < KeeperSaveHeight && distLine < KeeperSaveLine)` → `SaveByKeeper`；`secure = clamp(0.62 - speed×0.06/BallSpeedScale - (skill?0.22:0) + 0.25×ballControl/100 + 0.1×reaction/100 + activeSaveSuccessBonus - (blind?0.25:0) + confidence, 0.05,0.95)`；`SaveByKeeper` 若 `secure>0.55` 抱住，否则扑出。
- 神盾：`ResolveShieldSave` 三档（完美/普通/失败），`shieldSuccessChance` 由技能/信心决定。

**问题：**
- `KeeperSaveLine=0.18` 与 `KeeperBrain` 主动出击 `targetX` 可达 `0.3×S=0.75m` 矛盾：门将离开门线后 `distLine > 0.18`，`TryKeeperSaves` 直接 return，导致主动出击反而无法扑救。
- `reach` 约 0.18m，而球门半宽 0.70m；门将横向预测/移动后仍常因 `dz` 超出 reach 而无法扑救；实测扑救 0/8、0/3。
- `KeeperSaveHeight` 用 `dy = |Ball.y - GoalHeight×0.5|`，实际允许范围覆盖整个球门高度，未真正按射门高度选择扑救方式。
- `KeeperReachScale` 未用于基础 reach；`KeeperNoiseScale` 对普通射门噪声较小，但门将站位/反应仍偏弱。
- 门将主动站位只按球 z×0.6，没有按对手射门角度/近远角/球门中心线做更合理封堵。

**建议修改位置：** `GGOMatchEngine.TryKeeperSaves`（SaveLine/SaveZone/reach/height）、`KeeperBrain`（站位/预判/出击）、`GGOArenaConfig`（门将参数，保持球速不变）、`ExecuteShot`（射门目标/高度/门将读球）。

---

## 10. 球队阵型纪律

**调用链：** `GGOFormationSystem.Assign` 分配槽位；`GGOBrain.StationFor` 按槽位/球权/战术计算站位；`SupportSpot`/`Defend`/`LooseBall` 使用；`FinalizeIntent` 叠加个人指令。

**现有参数：**
- `StationFor` 使用 `slot.x/z`、`tactic.lineShift/attackWidth/defendWidth`、球权/球位置；`SupportSpot` 有前锋进禁区、边路/中路、反击前插、避开防守者、战阵提示；`Defend` 有回收/盯人/战阵提示。
- `GGOTeamDef.formationDiscipline` 字段存在，但**当前源码未读取**。

**问题：**
- 阵型纪律参数未接入；球队无法通过 `formationDiscipline` 表现“三狮更守阵型/森巴更自由换位”。
- `StationFor` 与 `SupportSpot` 的站位偏移主要按战术/个性，缺少按球队纪律的回收/保持权重。

**建议修改位置：** `GGOBrain.StationFor`、`SupportSpot`、`Defend`、`LooseBall`。

---

## 11. 球队 AI 风格参数

**调用链：** `GGOTeamDef` 字段 → `GGOBrain.OnBall`（shooting/dribble/passing/defense 绝招概率）、`EvaluateShotDesire`（shooting）、`SupportSpot`（attackAggression）、`Defend`（pressingPreference）。

**现有参数：**
- 赤足：全 1.0；柏亚斯：attack .95/defense 1.1/passing 1.0/shooting .95/dribble 1.05/pressing .95/discipline 1.1/counter 1.15；森巴：1.15/.9/1.05/1.1/1.25/.95/.9/1.05；三狮：1.0/1.05/1.2/1.0/.9/1.0/1.15/.95。
- 已接入：`shootingPreference`（射门意愿/绝招）、`dribblePreference`（盘带绝招）、`passingPreference`（传球绝招）、`defenseAggression`（防守绝招）、`attackAggression`（无球前插）、`pressingPreference`（逼抢强度/高度）。
- **未接入/弱接入：** `formationDiscipline`（未读取）、`counterAttackPreference`（未读取）；`passingPreference` 未进入普通传球评分；`dribblePreference` 未进入 `CarryTarget`；`defenseAggression` 未进入 `Defend` 逼抢/站位。

**问题：**
- 四队风格差异主要靠绝招概率和少量站位偏移，普通传球/盘带/防守行为差异不够可观察。
- 缺少风格行为指标（短传/直塞/长传次数、盘带动作、反击次数等）用于验证。

**建议修改位置：** `GGOBrain.OnBall/CarryTarget/SupportSpot/Defend/StationFor`、`EvaluatePassOptions`、`GGOMatchSummary`/`GGOTeamRuntime` 行为计数。

---

## 12. 球员个性档案

**调用链：** `GGOBrain.GetProfile(p)` → `Profiles` 字典（按 playerId）→ `OnBall`（shotAppetite/passFocus/dribbleFlair/riskTolerance）、`EvaluateShotDesire`、`CarryTarget`、`SupportSpot`（supportRun）、`Defend`（pressDrive）、`KeeperBrain` 无个性参数（门将主要按属性/技能）。

**现有参数：**
- 赤足 7 人、柏亚斯 5 人、森巴 5 人、三狮 5 人共 22 个档案；字段：`shotAppetite/passFocus/dribbleFlair/pressDrive/riskTolerance/supportRun/holdBack/comebackBoost/keeperAggression/comboAffinity/humanMachineAffinity/style`。
- 已接入：射门意愿、绝招概率、无球前插、逼抢排序、盘带 urgency；`holdBack`/`keeperAggression`/`comboAffinity`/`humanMachineAffinity` 在 Brain 中读取较少或未读取。

**问题：**
- `holdBack`、`keeperAggression`、`comboAffinity`、`humanMachineAffinity` 未充分进入行为；门将没有个性差异（`KeeperBrain` 未读取 `keeperAggression`）。
- 球员个性与球队风格叠加存在，但部分字段只影响概率，缺少可观察行为差异。

**建议修改位置：** `GGOBrain.Defend`（holdBack）、`KeeperBrain`（keeperAggression）、`OnBall`（comboAffinity/humanMachineAffinity 可保留）、`SupportSpot`（holdBack）。

---

## 13. 审计结论与 V0.4.1 修改优先级

1. **P0 传球系统**：增加短传/直塞/长传类型；按类型调整提前量/误差/风险/评分；接球者按类型迎球；接球后下一步决策；不提高球速。
2. **P0 射门与门将**：射门目标按门将站位/角度/距离选择近远角；射门误差加入移动/封堵；门将主动站位、预判、SaveLine/SaveZone/reach/height 修正；不通过简单降低射门概率解决进球偏多。
3. **P1 防守 AI**：第一/第二防守人职责、区域/禁区保护、危险球员盯防、失败后回位；避免全员追球。
4. **P1 球队风格**：接入 `formationDiscipline`/`counterAttackPreference`/`defenseAggression`/`passingPreference`/`dribblePreference` 到普通行为；增加行为指标。
5. **P1 数据测试**：四球队多随机种子、主客场/攻守交换矩阵；统计胜平负、进失球、射门/射正、扑救、传球成功率、抢断/拦截、绝招、战阵、风格指标。
6. **约束**：保留 185 项核心测试、现有球队/球员/成长/战卡历史、实时接管、球队专属战术、自研确定性物理、原有演示；不改场地/球员尺寸；不提高球速。

> 本报告为 V0.4.1 第一步审计；后续每个模块修改后分别运行核心测试与相关演示，并记录修改前后对比。
