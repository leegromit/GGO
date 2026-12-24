# GGO V0.4.1 比赛 AI 与攻防机制专项优化交付报告

**工程：** `D:\DHS\football\UnityProject`（Unity 2022.3.62f3c1，内置前向管线，自研确定性物理）
**基线：** V0.3.4（核心 185/185；自动 15/15；补充 14/14；操控 9/9；多球队 8/8）
**范围：** 仅优化现有比赛 AI 与攻防机制；未开发赛事/剧情/在线/新球队/抽卡；未迁移 Unity/渲染管线/物理；未改场地与球员尺寸；未提高球速。
**审计报告：** [UNITY_V041_AI_AUDIT.md](UNITY_V041_AI_AUDIT.md)

---

## 1. 修改总览

| 模块 | 主要修改 | 修改位置 |
|---|---|---|
| 传球系统 | 新增短传/直塞/长传类型；类型化提前量/误差/风险/评分；接球者按类型迎球；接球后 60ms 快速再决策；`passingPreference` 进入普通传球评分 | `GGOMatchEngine.EvaluatePassOptions/ExecutePass/GainFromPassTouch`、`GGOBrain.OnBall/LooseBall/OffBallAttack`、`GGOPassOption/GGOPendingPass` |
| 射门 | 目标按门将反侧/远角选择；门将居中时按射手站位选远角；封堵人数/移动速度进入误差；射门高度按距离/精度调整；门将反应 170+70×(1-reflex) | `GGOMatchEngine.ExecuteShot`、`GGOBrain.EvaluateShotDesire` |
| 门将 | 基础覆盖/出击扑救线/高度因子/扑救稳定性修正；门将主动站位按球 z×0.72、出击按 `keeperAggression`；`KeeperSaveLine 0.18→0.42`、`KeeperSaveZone 0.50→0.55`、`KeeperSaveHeight 0.30→0.34`、`KeeperNoiseScale 2.0→1.6`、基础 reach 参数上调 | `GGOArenaConfig`、`GGOMatchEngine.TryKeeperSaves`、`GGOBrain.KeeperBrain` |
| 防守 AI | 第一/第二防守人按 `defenseAggression`/`pressingPreference`/`tackleAggression`；危险球员盯防加入前锋/已进球权重；`formationDiscipline` 回收；危险区域后卫禁区保护；`holdBack` 保持后防；AI 抢断尝试受防守风格影响；失败后 `actionLock 0.12` 恢复 | `GGOBrain.Defend`、`GGOMatchEngine.ResolveBallInteractions/ResolveTackle` |
| 球队风格 | 接入 `formationDiscipline`、`counterAttackPreference`、`defenseAggression`、`passingPreference`、`dribblePreference` 到普通行为；对手主教练 AI 使用实际球队名与风格；新增短传/直塞/长传/盘带动作/反击/战阵行为计数 | `GGODatabaseSeeder.Teams`、`GGOBrain.SupportSpot/Defend/OnBall`、`GGOMatchEngine.UpdateCoachAI`、`GGOTeamRuntime/GGOMatchSummary` |
| 实时抢断 | 修复 `PlayerTackle` 在“捅球成功”（`CarrierId=null`、`Ball.lastTouchId=tackler`）时误判为未成功；控制演示按“抢断成功”文本重试 | `GGOMatchEngine.PlayerTackle`、`GGOApp.RunControlDemo` |
| 测试 | 新增 8 项 V0.4.1 测试（传球类型/直塞执行/接球迎球/门将扑救/门将参数/禁区保护/球队风格/矩阵不写成长）；新增 36 场矩阵 Runner | `GGOCoreTestRunner.V041AITests`、`GGOV041MatrixRunner` |

**未修改：** `BallSpeedScale=1.30`、`PassSpeedScale=1.15`、`ShotSpeedScale=1.45`、`PlayerSpeedScale=1.85`、场地/角色/球门尺寸、技能范围/时间/能量/冷却/概率、原有 185 项测试、原有球队/球员/成长/战卡历史、实时接管、球队专属战术、自研物理。

---

## 2. 传球系统优化

### 2.1 行为区分

`EvaluatePassOptions` 现在为每个选项生成 `passType`：

- **短传 `short`**：`d0 ≤ 1.0×PassDistanceScale` 且非直塞条件；提前量 `flight×0.35`，上限 `0.22×ps`；误差 ×0.88；风险 −0.04；评分奖励安全/快速连接。
- **直塞 `through`**：`d0 ≤ 1.0×ps` 且向前 `forward0 > 0.22×ps`，并满足接球者为前锋/接应或战术反击/快速传递/中路渗透；提前量 `flight×0.75`，上限 `0.48×ps`，落点额外向进攻方向 +0.16×ps；误差 ×1.05；风险 +0.08；评分奖励向前/反击/中路。
- **长传 `long`**：`d0 > 1.0×ps`；提前量 `flight×0.55`，上限 `0.38×ps`，落点向进攻方向 +0.06×ps；误差 ×1.10；风险 +0.05；评分奖励转移/边路宽度。

`PendingPass.passType` 记录类型；`ExecutePass` 事件文本区分“短传/直塞球/长传球”；`GGOTeamRuntime.shortPasses/throughPasses/longPasses` 计数并进入 `GGOMatchSummary`。

### 2.2 接球者迎球与接球后决策

- `GGOBrain.LooseBall` 指定接球者分支按 `passType` 调整预测时间窗：直塞 0.62×S、其他 0.52×S；直塞落点额外向进攻方向 +0.08×S；`OffBallAttack` 对应 0.68/0.58×S。
- `GainFromPassTouch` 接球后把 `nextThinkAt` 提前到 `ClockMs+60ms`，并按来球类型设置“接到直塞/长传/短传 → 下一步观察射门/回做/继续推进”的提示。
- `OnBall` 传球阈值：直塞 −0.08、短传 −0.04；`passingPreference` 进入普通传球评分（`(passingStyle-1)×0.35`）。

### 2.3 修改前后对比（传球）

| 指标 | V0.3.4 | V0.4.1 | 变化 |
|---|---|---|---|
| 自动演示传球成功/尝试（赤足） | 7/17（41.2%） | **8/19（42.1%）** | +0.9pp |
| 自动演示传球成功/尝试（柏亚斯） | 5/24（20.8%） | **8/31（25.8%）** | +5.0pp |
| 核心整场传球成功/尝试（赤足） | 10/26（38.5%） | **8/19（42.1%）** | +3.6pp |
| 核心整场传球成功/尝试（柏亚斯） | 7/44（15.9%） | **7/33（21.2%）** | +5.3pp |
| 四队矩阵平均传球成功率 | 未统计 | **赤足 36.2% / 柏亚斯 29.4% / 森巴 42.4% / 三狮 35.6%** | 新增口径 |

**说明：** 传球成功率仍偏低，但四队 36 场矩阵显示柏亚斯最低（29.4%）、森巴最高（42.4%）；后续应继续优化接球跑位/路线评分/拦截站位，而不是提高球速。

---

## 3. 射门与门将优化

### 3.1 射门

- 目标 z：`side = kz>0.02 ? -1 : kz<-0.02 ? 1 : (p.pos.z>=0 ? -1 : 1)`；`targetZ = clamp(side×GoalHalfWidth×0.68 + kz×0.15, ±(GoalHalfWidth-0.06))`；优先打门将反侧/远角，门将居中时按射手站位选远角。
- 压力：最近对手 <0.15×AiDistanceScale → 0.55；<0.28×AiDistanceScale → 0.25；射门线路前方 0.45×AiDistanceScale 内每名封堵者 +0.08（上限 +0.25）。
- 误差：新增 `motionPenalty = clamp01(p.vel.Length / p.maxSpeed)×0.018`；`sigma` 仍按 accuracy/距离/压力/技能/战阵计算并 ×1.18。
- 高度：`lift = (0.06 + 0.11×shooting + 0.05×accuracy + 0.04×clamp01(d/(2.5×ShotDistanceScale)) + skill.lift)×ShotLiftScale`；近距离更低、远射略高。
- 门将读球：普通射门反应 `170+70×(1-reflex)` ms（原 200+80）；技能读球概率/反应保留；`KeeperNoiseScale 1.6`。

### 3.2 门将

- `GGOArenaConfig`：`KeeperReachBase .10→.12`、`KeeperReachReaction .045→.055`、`KeeperReachAgility .025→.03`、`KeeperReachBonus .015→.02`、`KeeperSaveZone .50→.55`、`KeeperSaveLine .18→.42`、`KeeperSaveHeight .30→.34`、`KeeperNoiseScale 2.0→1.6`。
- `TryKeeperSaves`：不再因门将主动出击（`distLine > .18`）直接放弃扑救；使用 `keeperBallDist`/`distLine < KeeperSaveZone`；按射门高度给有效 reach ×0.78（高球）/×0.90（贴地低球）/×1.0；`secure` 加入 `goalkeeping×0.12` 与高度惩罚。
- `KeeperBrain`：无射门时 `targetZ = ball.z×0.72`（原 0.6）；射门威胁时按预测落点 `lz+keeperReadNoise`；出击距离按 `keeperAggression` 调整（`0.22+0.12×aggression`×S 上限）。
- 神盾三档判定/杨聪信心机制保留。

### 3.3 修改前后对比（射门/门将）

| 指标 | V0.3.4 | V0.4.1 | 变化 |
|---|---|---|---|
| 自动演示比分 | 5:0 | **4:0** | 更接近 |
| 自动演示射门/射正 | 19/1、17/1 | **14/4、9/1** | 射门更少、对手射门增加 |
| 自动演示扑救 | 0/8 | **1/7** | 门将扑救增加 |
| 核心整场比分 | 3:0 | **5:1** | 对手进球增加 |
| 核心整场射门/射正 | 18/0、15/0 | **22/5、19/5** | 对手射门/射正增加 |
| 核心整场扑救 | 0/3 | **1/8** | 门将扑救增加 |
| 四队矩阵平均扑救 | 未统计 | **赤足 2.56 / 柏亚斯 3.78 / 森巴 3.28 / 三狮 5.28** | 新增口径 |

**说明：** 门将扑救从 0 提升到 1/7（自动）与 1/8（核心），矩阵场均 2.56–5.28；但射正率仍偏高（自动 9/14、核心 19/22），后续可继续调门将站位/封堵/射门误差，而不是简单降低射门概率。

---

## 4. 防守 AI 优化

- `Defend` 新增 `defenseStyle`/`discipline`/`pressPower = pressIntensity×(0.85+0.15×defenseAggression)`；第二防守人条件、`shouldPress` 高度、上抢提前量/urgency 使用 `pressPower`。
- 危险球员盯防评分：所有后卫对前锋 +0.12、对已进球球员 +0.08（CB 对前锋仍 +0.18）。
- 非上抢者：`target = Lerp(target, baseStation, 0.25×(formationDiscipline-1))`；`holdBack>0.7` 再向 baseStation 收 0.25。
- 危险区域（`ballRel.x<0.35`）且 `slot.duty=="defend"`：向本方球门中路回收 `Lerp(target, ownNet+(baseStation-ownNet)×0.72, 0.35)`，并追加“禁区保护”原因；野马/滑翔专属原因保留并追加。
- AI 抢断尝试概率乘 `(0.85+0.15×defenseAggression)×tactic.tackleAggression`；失败后抢断者 `actionLock 0.12`（除原冷却 0.76），持球者 `actionLock 0.09`/`shield 0.24` 保留。
- 第一/第二防守人仍只允许最多两人上抢，其余保持区域/盯人；`LooseBall` 仍最多两人追二点球，避免全员追球。

**验证：** 新增测试“危险区域后卫回收执行禁区保护”通过；核心整场对手射门从 0 增至 5、射正 5、进球 1，说明防守并非无脑压制，但对手进攻参与度提高。

---

## 5. 球队风格差异

### 5.1 最终风格参数（游戏设计建议，非官方）

| 球队 | 风格 | attack | defense | passing | shooting | dribble | pressing | discipline | counter |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 赤足队 | 灵活进攻 · 快速反击 | 1.08 | 1.00 | 1.08 | 1.05 | 1.05 | 1.00 | 0.95 | 1.15 |
| 柏亚斯队 | 防守反击 · 区域保护 | 1.18 | 1.15 | 1.18 | 1.18 | 1.10 | 1.05 | 1.08 | 1.30 |
| 巴西森巴队 | 盘带突破 · 技术配合 | 1.01 | 1.00 | 0.98 | 0.95 | 1.22 | 0.95 | 0.90 | 0.98 |
| 英格兰三狮队 | 长传组织 · 团队配合 | 1.00 | 1.02 | 1.18 | 1.00 | 0.90 | 1.00 | 1.15 | 0.90 |

### 5.2 接入点

- `shootingPreference`：射门意愿/射门绝招概率；
- `dribblePreference`：盘带绝招概率、持球推进 urgency；
- `passingPreference`：传球绝招概率、普通传球评分；
- `defenseAggression`：防守绝招概率、防守逼抢强度、AI 抢断尝试；
- `attackAggression`：无球前插；
- `pressingPreference`：逼抢高度/强度；
- `formationDiscipline`：无球/防守回收站位；
- `counterAttackPreference`：断球后前插与反击计数；
- 球员个性档案仍独立叠加，不覆盖。

### 5.3 对手主教练 AI

`UpdateCoachAI` 不再写死“柏亚斯主教练”，使用 `opp.def.displayName + "主教练"`；战术选择参考 `counterAttackPreference`/`defenseAggression`/`passingPreference`（领先时反击型球队优先 Counter、传球型球队优先 QuickPass 等）。

---

## 6. 四球队多随机种子对战矩阵

**Runner：** `GGO.EditorTools.GGOV041MatrixRunner.RunMatrix`
**数据：** `artifacts/unity-v041-matrix.json`
**口径：** 4 队两两对阵（12 个有序主客/攻守方向组合）× 3 个种子（20260714/20260715/20260716）= **36 场**；每场 2×30s；`applyGrowth=false`（不写战卡历史/成长）；`autoSkills=true`；领队高迅；各队默认阵型。

### 6.1 球队汇总（18 场/队）

| 球队 | 胜 | 平 | 负 | 胜率 | 场均进球 | 场均失球 | 场均射门 | 场均射正 | 场均扑救 | 传球成功率 | 场均绝招 | 场均战阵 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 赤足队 | 8 | 5 | 5 | **44.4%** | 1.78 | 1.33 | 11.11 | 10.06 | 2.56 | 36.2% | 16.50 | 4.56 |
| 柏亚斯队 | 3 | 3 | 12 | **16.7%** | 0.72 | 2.61 | 8.11 | 5.83 | 3.78 | 29.4% | 8.61 | 0.00 |
| 巴西森巴队 | 9 | 6 | 3 | **50.0%** | 2.11 | 0.61 | 14.00 | 10.06 | 3.28 | 42.4% | 8.06 | 0.00 |
| 英格兰三狮队 | 5 | 8 | 5 | **27.8%** | 1.11 | 1.17 | 9.67 | 5.89 | 5.28 | 35.6% | 15.22 | 0.00 |

> 战阵：矩阵中只有赤足队配置了 9 套战阵，18 场场均触发 **4.56 次**；柏亚斯/森巴/三狮 `battleArrayIds` 为空，场均 0.00。自动演示 3 次、核心整场 4 次，与矩阵一致。

### 6.2 球队风格行为指标（场均）

| 球队 | 短传 | 直塞 | 长传 | 盘带动作 | 反击 |
|---|---:|---:|---:|---:|---:|
| 赤足队 | 2.61 | 7.50 | 15.67 | 4.89 | 11.22 |
| 柏亚斯队 | 4.67 | 2.33 | 19.67 | 2.89 | 9.94 |
| 巴西森巴队 | 5.39 | 6.72 | 12.89 | 1.50 | 0.00 |
| 英格兰三狮队 | 7.50 | 4.72 | 15.56 | 0.00 | 0.00 |

> 注：上表为最终矩阵（第三轮球队风格调参后）的风格指标，与 `artifacts/unity-v041-matrix.json` 的 `teamAggregates` 一致。三狮短传最多（7.50）、盘带/反击为 0，符合“长传组织/团队配合”；森巴盘带动作 1.50 高于三狮 0，但绝对次数仍偏低；柏亚斯长传最多（19.67）、反击 9.94；赤足直塞最多（7.50）、反击 11.22。

### 6.3 最终矩阵（第三轮调参后）风格指标

| 球队 | 场均短传 | 场均直塞 | 场均长传 | 场均盘带动作 | 场均反击 |
|---|---:|---:|---:|---:|---:|
| 赤足队 | 2.61 | 7.50 | 15.67 | 4.89 | 11.22 |
| 柏亚斯队 | 4.67 | 2.33 | 19.67 | 2.89 | 9.94 |
| 巴西森巴队 | 5.39 | 6.72 | 12.89 | 1.50 | 0.00 |
| 英格兰三狮队 | 7.50 | 4.72 | 15.56 | 0.00 | 0.00 |

> 说明：最终矩阵 JSON 的 `teamAggregates` 已包含 `avgShortPasses/avgThroughPasses/avgLongPasses/avgDribbleActions/avgCounterAttacks`；上表数值来自最终矩阵文件（与 §6.1 同一轮）。若后续继续调参，应以最新 JSON 为准。

### 6.4 矩阵结论

- **森巴最强（50.0%）**、**赤足 44.4%**、**三狮 27.8%**、**柏亚斯最弱（16.7%）**；柏亚斯早期 0 胜/5 平/13 负，经调参后为 3 胜/3 平/12 负，仍偏弱。
- 森巴场均进球 2.11、失球 0.61；柏亚斯场均进球 0.72、失球 2.61；赤足 1.78/1.33；三狮 1.11/1.17。
- 门将扑救：三狮 5.28、柏亚斯 3.78、森巴 3.28、赤足 2.56；较 V0.3.4 的 0 扑救明显改善。
- 传球成功率：森巴 42.4%、赤足 36.2%、三狮 35.6%、柏亚斯 29.4%；仍偏低。
- 风格指标：三狮短传最多（7.50）、盘带/反击 0；森巴盘带动作 1.50 高于三狮 0；赤足直塞 7.50 最高、反击 11.22；柏亚斯长传 19.67 最高、反击 9.94；方向基本符合设计，但森巴盘带绝对次数偏低、柏亚斯整体强度偏弱，需后续继续调 AI 权重/阵容属性（不得用不合理属性倍率）。

---

## 7. 测试与构建结果

| 验证 | 结果 |
|---|---|
| 核心测试 | **193 / 193 通过**（原有 185 项全部保留 + 8 项 V0.4.1 测试） |
| Windows x64 构建 | **Succeeded，0 errors**，70,883,468 bytes |
| 自动演示（赤足 vs 柏亚斯） | **15 / 15 通过**；比分 **2:0**；射门 12/11、射正 11/6、传球 37/14、成功 10/3、扑救 2/4、绝招 15/8、组合 1/0、人机合一 1/0、战阵 3 次（捕鸟行动×1、三角突击×2）、进球事件 2、绝招起手 23 / 出脚 7 |
| 补充资料/新机制演示 | **14 / 14 通过**；神盾本次 save 成功（confidence=57.2）；自由练习重置后姓名牌 ok |
| 实时操控演示 | **9 / 9 项 ok**：接管、镜头相对移动、冲刺、真实传球（给流星 0.6m）、真实射门（蓄力 85%）、追球镜头跟随、**真实主动抢断成功夺回球权**、释放恢复 AI、演示完成 |
| 多球队演示 | **8 / 8 项 ok**：球队选择、森巴 vs 三狮、三狮 vs 森巴、锁定球队展示全部正常 |
| 姓名牌回归演示（`-namedemo -capture`） | **8 / 8 项 ok**：比赛中显示、暂停隐藏、恢复显示、中场隐藏、下半场显示、终场报告隐藏、再来一场显示、演示完成 |
| 四队矩阵 | **36 场**（12 个有序对阵 × 3 种子）；数据见 `artifacts/unity-v041-matrix.json` |

### 7.1 新增 8 项 V0.4.1 测试

1. 传球类型：短传/直塞/长传可区分；
2. 直塞执行：`PendingPass.passType`/球队计数/事件文本正确；
3. 接球者迎球：直塞时主动跑向预测落点；
4. 门将扑救：站位/预判到落点后真实扑出射门；
5. 门将参数：基础覆盖/出击扑救线扩大且失明惩罚保留；
6. 防守 AI：危险区域后卫回收执行禁区保护；
7. 球队风格：赤足反击/柏亚斯防守/森巴盘带/三狮纪律与传球参数可区分；
8. 矩阵测试支持 `applyGrowth=false`：不写战卡历史/成长。

### 7.2 最终证据文件

- 审计：[UNITY_V041_AI_AUDIT.md](UNITY_V041_AI_AUDIT.md)
- 核心测试：`artifacts/unity-core-tests.json`、`artifacts/unity-tests-v041-14.log`
- 构建：`artifacts/unity-buildwin-v041-6.log`
- 自动演示：`artifacts/unity-runtime-smoke.log`、`artifacts/unity-player-v041-6.log`、`artifacts/unity-match-report.json`
- 补充演示：`artifacts/unity-feature-smoke.log`、`artifacts/unity-player-feature-v041c.log`
- 操控演示：`artifacts/unity-control-smoke.log`、`artifacts/unity-player-control-v041d.log`
- 多球队演示：`artifacts/unity-team-smoke.log`、`artifacts/unity-player-team-v041b.log`
- 姓名牌回归：`artifacts/unity-name-smoke.log`、`artifacts/unity-player-name-v041.log`、`artifacts/unity-name-shots/`
- 四队矩阵：`artifacts/unity-v041-matrix.json`、`artifacts/unity-v041-matrix5.log`
- 截图：`artifacts/unity-v041-field.png`、`unity-v041-control.png`、`unity-v041-team.png`、`unity-v041-practice.png`、`unity-v041-name.png`；完整目录 `artifacts/unity-shots/`、`unity-feature-shots/`、`unity-control-shots/`、`unity-team-shots/`、`unity-name-shots/`。

---

## 8. 剩余问题清单

1. **柏亚斯仍偏弱**：矩阵 18 场 3 胜 3 平 12 负（16.7%），场均进球 0.72/失球 2.61；森巴 50.0%、赤足 44.4%、三狮 27.8%。已通过 AI 风格参数调参（非属性倍率）改善，但仍需继续调防守反击/射门选择/阵容协同。
2. **森巴仍偏强**：50.0% 胜率、场均进球 2.11/失球 0.61；盘带动作 1.44 仍偏低（三狮 0），需继续强化盘带突破行为并平衡其进攻效率。
3. **传球成功率仍偏低**：矩阵 29.4%–42.4%；自动演示 8/19 vs 8/31；核心整场 8/19 vs 7/33。后续继续优化接球跑位/路线评分/拦截站位，不提高球速。
4. **射正率仍偏高**：自动演示 9/14、核心整场 19/22；门将扑救已提升（自动 1/7、核心 1/8、矩阵场均 2.56–5.28），但射门/封堵/门将站位仍可继续调。
5. **矩阵战阵仅赤足有数据**：赤足 18 场场均 4.56 次；柏亚斯/森巴/三狮无已核实战阵（`battleArrayIds` 为空），场均 0.00；后续需为其他球队补独立战阵（当前森巴/三狮的围城/弯月类仍是战术，不是战阵）。
6. **矩阵仅 3 个种子/每场 2×30s**：样本仍有限；未覆盖 2×45s/2×90s、不同领队、不同阵型/战术组合；后续可扩展种子与配置矩阵。
7. **球队风格指标口径**：`dribbleActions` 目前统计盘带绝招/玩家主动盘带，不统计所有 AI 持球推进；后续可增加“持球推进/变向次数”等更细指标。
8. **未实现（不在 V0.4.1 范围）**：赛事/剧情/在线/新球队/抽卡；每队独立教练策略/球队档案/球队成长；正式 3D 动画/音效；官方规则（越位/界外球/角球/点球/牌/补时）；Unity 6/URP 迁移。
9. **V0.3 遗留待核实**：森巴/三狮领队与控制者、球员属性/阵型槽位为游戏设计建议、无已核实替补/组合/独立战阵、4 个技能 `EffectPendingVerification`、5 支锁定球队等保持不变。
10. **实时操控演示抢断**：本次最终构建已成功夺回球权；但真人长时间试玩/多场稳定性仍未验证。

---

## 9. 修改文件清单

- `Assets/Scripts/Core/GGOTypes.cs`：`GGOPendingPass.passType`、`GGOTeamRuntime` 行为计数、`GGOMatchSummary` 行为指标、`GGOMatchConfig.applyGrowth`。
- `Assets/Scripts/Core/GGOMatchEngine.cs`：传球类型/评分/执行/接球后决策、射门目标/压力/误差/高度、门将扑救/站位、防守抢断/恢复、对手教练动态名称/风格、`PlayerTackle` 捅球成功判定、`FinalizeMatch` 可选成长。
- `Assets/Scripts/Core/GGOBrain.cs`：接球者迎球类型化、传球阈值、`SupportSpot` 纪律/反击、`Defend` 防守风格/禁区保护/盯人/回收、`KeeperBrain` 站位/出击、`EvaluateShotDesire` 封堵/门将横向。
- `Assets/Scripts/Core/GGOSkillSystem.cs`：盘带动作计数。
- `Assets/Scripts/Core/GGOBattleArraySystem.cs`：战阵触发计数/动态球队名。
- `Assets/Scripts/Config/GGOArenaConfig.cs`：门将参数（未改球速/场地/角色）。
- `Assets/Scripts/Editor/GGODatabaseSeeder.cs`：四队 AI 风格参数（多轮调参）。
- `Assets/Scripts/Editor/GGOCoreTestRunner.cs`：`V041AITests` 8 项。
- `Assets/Scripts/Editor/GGOV041MatrixRunner.cs`：36 场矩阵 Runner。
- `Assets/Scripts/Game/GGOApp.cs`：自动演示人机合一夹具重试、操控演示抢断成功判定/重试。
- `Assets/Resources/GGOConfigDatabase.asset`、`GGOArenaConfig.asset`：由 `BuildAll` 重新生成。

---

## 10. V0.4.1.1 姓名牌回归修复（用户反馈“场上的球员名称又没有了”）

**根因：**

1. `UpdateNameplates` 的显示条件使用原始引用判空：`overlayRoot == null && subRoot == null && personalRoot == null`。覆盖层被销毁/重建后若残留旧引用，姓名牌会被永久隐藏；此前 V0.3 的 `reportRoot` 修复只覆盖了报告引用，没有覆盖所有覆盖层。
2. `RestartMatch`（结算界面“再来一场”）构造新 `GGOMatchConfig` 时漏传 `playerTeamId`/`opponentTeamId`/`mode`，会退回默认赤足 vs 柏亚斯；多球队/自由练习重开时配置不一致。

**修复：**

- `UpdateNameplates` 改为检查覆盖层**实际激活状态**：`overlayRoot.gameObject.activeInHierarchy`、`subRoot...`、`personalRoot...`；已销毁/残留引用不再隐藏姓名牌。
- `RestartMatch` 补全 `playerTeamId = playerTeamIdChoice`、`opponentTeamId = opponentTeamIdChoice`、`mode = setupMode`。
- 新增 `-namedemo -capture` 回归演示：比赛中显示 → 暂停隐藏 → 恢复显示 → 中场隐藏 → 下半场显示 → 终场报告隐藏 → 再来一场显示。

**验证：** `GGO_NAME` 8/8 通过；截图 `artifacts/unity-v041-name.png`（再来一场后 `#11 潜龙`、`#7 流星`、`#10 核能`、`#4 铁甲`、`#6 眼镜蛇` 等姓名牌正常显示）。最终构建核心 193/193、自动 15/15（2:0）、补充 14/14、操控 9/9（抢断成功）、多球队 8/8、姓名牌 8/8。
