# Unity 版架构与模块设计

> 工程：`D:\DHS\football\UnityProject`；Unity 2022.3.62f3c1；C#；内置前向渲染管线；运行时程序化 uGUI。

## 1. 分层

```
Assets/
  Scenes/GGOArena.unity          单入口场景：GGOApp
  Scripts/
    Config/                      ScriptableObject 数据层
      GGOCard.cs                 战卡：身份/19属性/特殊属性/技能引用/成长
      GGOSkillDef.cs             绝招：归属/类型/效果参数/条件/来源状态
      GGOLeaderDef.cs            领队：风格参数/兼容球员/人机合一技能
      GGOFormationDef.cs         阵型：槽位/职责/坐标
      GGOBattleArrayDef.cs       战阵：条件谓词/效果参数
      GGOTeamDef.cs              球队：阵容/配色/战阵列表
      GGOConfigDatabase.cs       总库 + 索引
    Core/                        纯 C# 比赛模拟（不依赖场景/UI）
      GGOMath.cs                 V2/V3/确定性 RNG(mulberry32)
      GGOTypes.cs                运行态：PlayerRuntime/TeamRuntime/Ball/Event/Summary/Box/Growth
      GGOTactics.cs              8 战术 + 均衡参数表
      GGOFormationSystem.cs      5! 最佳适配（位置适配 + 属性适配）
      GGOHumanMachineSystem.cs   人机合一：同步率/压力/斗志/领队兼容/逆境条件
      GGOBattleArraySystem.cs    战阵：条件求值/自动触发/失效/能量/冷却
      GGOSkillSystem.cs          绝招：资格校验/消耗/真实效果/组合参与者校验/人机合一校验
      GGOBrain.cs                每名球员独立 AI：感知→效用→行为模式→移动/动作请求
      GGOMatchEngine.cs          固定步长 1/120s 比赛引擎：物理/触球/传射/抢断/扑救/进球/统计/成长
    Game/                        Unity 表现与交互
      GGOApp.cs / GGOAppSetup.cs 总入口：部署界面、比赛 HUD、暂停/中场/终场、输入、自动演示
      GGOView.cs                 3D 战台/球门/围挡/战箱/掌上机器人/球/VFX/镜头/预览相机
      GGOUiKit.cs                运行时 uGUI 构建工具（字体/配色/按钮/文本/进度条）
    Editor/
      GGODatabaseSeeder.cs       原作设定数据种子（战卡/技能/领队/阵型/战阵/球队）
      GGOProjectBuilder.cs       生成 ScriptableObject 资产/场景/构建 Windows
      GGOCoreTestRunner.cs       批处理无头测试（69 项）
  Config/Generated/             生成的 ScriptableObject 资产（12 战卡/34 技能/5 领队/4 阵型/9 战阵/2 球队）
  Resources/GGOConfigDatabase.asset + 材质桥接（GGO_StdBridge/GGO_UnlitBridge）
  Settings/                     旧 URP 资产已不引用（内置管线）
Build/GGOArena.exe              Windows x64 可执行文件
```

## 2. 数据流

```
部署界面（GGOAppSetup）
  选择领队/战卡/战箱/阵型 → GGOMatchConfig
        │ StartMatch
        ▼
GGOMatchEngine（Core）
  Tick(dt=1/120s):
   停表/庆祝/任意球 → 时钟/战术到期 → HumanMachine.Update → Skills.Update → BattleArrays.Update
   → 每名球员 GGOBrain.Think → 应用移动目标/动作请求（Pass/Shoot/Skill）
   → IntegratePlayer（加减速/转向/体力/能量/边界/软碰撞）
   → 持球贴脚或 StepBall（重力/阻力/弧线/围挡/门柱/横梁/球网）
   → ResolveBallInteractions（门将扑救/接球/拦截/折射/抢断/犯规）
   → CheckGoal（门线/门框内判定 → 比分/庆祝/重新开球）
   → 控球时间统计
        │ Events / Feed / 状态
        ▼
GGOView（只读状态 + 消费事件）→ 3D 位置/朝向/球/拖尾/粒子/光环/镜头/音效
GGOApp（HUD 刷新 0.045s）→ 记分牌/名单/战卡/战术/战阵/人机合一/对手分析/战报流/覆盖层
```

## 3. 原作数据层（ScriptableObject）

- 所有球员/技能/领队/阵型/战阵/球队均为 ScriptableObject 资产，由 `GGODatabaseSeeder` 生成；运行时通过 `Resources.Load<GGOConfigDatabase>("GGOConfigDatabase")` 加载并建立索引。
- 战卡 `GGOCard`：`playerId/displayName/englishName/teamId/jerseyNumber/position/generation/playerType/controllerId/personalityTitle/personalityDescription/isCore/isReserve/verificationStatus/sourceNote`；19 项基础属性（speed, acceleration, strength, agility, ballControl, dribbling, shooting, shotAccuracy, passing, passAccuracy, defense, tackling, interception, jumping, reaction, goalkeeping, stamina, recovery, tacticalAwareness）；`specialAttributes`（潜龙 potential/morale/humanMachineAffinity；影眼 observation/anticipation/specialSaveAffinity/leftEyeVision；疾电 energyCapacity/energyConsumption/burstSpeed/zeroAngleShot；核能 tacticalAwareness/teamwork/interceptionJudgment；铁甲 strength/penaltyAreaProtection/interceptionJudgment；流星 footUpgrade/burstSpeed；战盾 barrierAffinity/verificationPending）；`skillIds/comboSkillIds/humanMachineSkillIds/pendingSkillNotes`；`growth`（level/xp/xpToNext/growthRate/potential/log）。
- 技能 `GGOSkillDef`：`skillId/skillName/skillType/effectKind/ownerPlayerIds/comboParticipants/requiredLeaderId/requiredLeaderIds/sourceStatus/implementationStatus/verificationNote/description/animation/effectPrefab/soundEffect/specialCamera`；消耗与条件（energyCost/cooldown/duration/successProbability/recoverySeconds/syncCost/moraleCost/comebackOnly/pressureThreshold/minAttackX/maxRange/minAngle/maxAngle/comboRange/triggerCondition/hitCondition）；真实效果参数（speedMultiplier/powerMultiplier/curveAccel/lift/accuracyBonus/tackleRangeBonus/interceptRadiusBonus/tackleSuccessBonus/saveReachBonus/saveSuccessBonus/dribbleSpeedMultiplier/tackleResistance/controlRadiusBonus/orbitRadius/feintInvulnerable/blockRadius/knockback/keeperReactionPenalty/passSpeedBonus/passAccuracyBonus/afterimage/blindRecovery/autoIntercept/omnidirectional/movementEffect/ballPhysicsEffect）。
- 领队 `GGOLeaderDef`：`leaderId/displayName/title/style/description/colorHex`；`shotBias/passBias/dribbleBias/pressBias/defenseBias/speedBias/riskBias/comebackBias/discipline/syncGain`；`compatiblePlayerIds/humanMachineSkillIds`。
- 阵型 `GGOFormationDef`：`formationId/displayName/shape/style/description/slots[5]`（key/label/role/x/z/duty/side）。
- 战阵 `GGOBattleArrayDef`：`arrayId/displayName/teamId/arrayNumber/requiredPlayerIds/conditions[]/duration/energyCost/cooldown/sourceStatus/description/effectDescription/visualColorHex/actionPattern`；条件类型 `PlayerInZone/PairDistance/LineAlignment/BallInZone/TeamPossession/PlayerNearOpponentCarrier/PlayerCountInZone`；效果参数 `passAccuracyBonus/passSpeedBonus/shotPowerBonus/shotAccuracyBonus/supportRunBonus/interceptionRadiusBonus/pressSpeedBonus/tackleSuccessBonus/tackleRangeBonus/keeperReactionBonus/opponentShotAccuracyPenalty/defenseCompactness/wingRunBonus/crossAccuracyBonus/energyRegenBonus`。
- 球队 `GGOTeamDef`：`teamId/displayName/englishName/colorHex/secondaryColorHex/description/isOpponent/playerIds/defaultFormationId/battleArrayIds`。

## 4. 比赛引擎（GGOMatchEngine）

- 固定步长 `Dt=1/120s`；`Step(dt)` 将帧时间切分为固定步；`Advance(seconds)` 用于无头测试/自动演示快进。
- 场地常量：`FieldHalfL=1.97, FieldHalfW=0.72, GoalHalfWidth=0.21, GoalHeight=0.16, GoalDepth=0.16, BallRadius=0.025, PostRadius=0.012, CrossbarRadius=0.010, RollFriction=0.58, DragK=0.19, Gravity=9.81, BounceRestitution=0.46, SpinDecay=0.9`。
- 阶段：`Playing → HalfTime → Playing → FullTime`；内部 `PauseReason`：`goal`（庆祝 2.2s）、`foul`（任意球停表 0.65s）、`halfTime`、`fullTime`；`PauseUserPaused` 独立。
- 球物理：重力/空气阻力/滚动摩擦/弹跳；`spin` 横向弧线加速度并指数衰减；围挡回弹（法向 0.56、切向 0.82）；门柱/横梁圆柱碰撞；球网兜底；`PredictBallAtX` 纯弹道外推用于射正/门将预判/绝招瞄准。
- 持球：`CarrierId` 存在时球贴脚（偏移 0.058m + 控球半径加成；环绕盘带按 `orbitRadius` 绕脚）；`UpdatePossessionState` 在球离脚/飞行时清除持球。
- 传球：`EvaluatePassOptions` 对每名队友评分（向前推进、接应空间、线路通畅、受盯防、距离、战术/领队/战阵修正、门将回传惩罚）；`ExecutePass` 按传球精度加角度误差、球速、领先量、弧线；`PendingPass` 记录；队友接到 → `passComplete`；对手拦截/破坏 → `passLost` + `intercept`。
- 射门：`ExecuteShot` 选远角、球速（射门/力量/技能倍率/距离衰减）、抬升、弧线、精度误差；`PredictBallAtX` 判射正；`ActiveShot` 记录技能/组合/人机合一/门将压制；门将反应延迟与识破概率（普通射门 vs 绝招弧线）。
- 抢断：`ResolveTackle` 按抢断/力量/盘带/控球/抗抢断/技能加成/战阵/领队计算成功率；成功可夺球或捅开（击退）；失败按战术侵略性与纪律性概率判简化犯规（任意球停表 0.65s，被犯规方最近外场发球）；假身无敌期间抢断失败。
- 接球/拦截/折射：`ResolvePlayerBallTouch` 按门将/队友/对手/传球/射门/技能分别处理；拦截概率由拦截/战术意识/灵活/球速决定；折射改变球速方向并记 `passLost`。
- 门将：`TryKeeperSaves` 按反应/灵活/扑救范围加成/高度/距离判定；`SaveByKeeper` 记录扑救并决定没收或扑出；`残影扑救` 激活即设置 `blindUntil = now + recoverySeconds*recoveryScale*1000`（默认 180s），失明期间无法再次释放守门绝招（并降低扑救能力，见已知问题）。
- 进球：`CheckGoal` 球心越过 ±1.97 门线、|z|<0.21、y<0.16 → 得分；记射手/助攻/乌龙；庆祝停表 2.2s；重新开球。
- 统计：控球时间（持球 + 己方传球在途 + 己方射门/绝招在途）、传球/成功、射门/射正、抢断/成功、拦截、扑救、绝招/组合/人机合一使用、球员评分、XP/等级/成长记录。
- 确定性：`GGORng` mulberry32；同 seed + 同输入 → 同演化（核心测试验证）。

## 5. 独立 AI（GGOBrain）

- 每名球员 `Profile`：`shotAppetite/passFocus/dribbleFlair/pressDrive/riskTolerance/supportRun/holdBack/comebackBoost/keeperAggression/comboAffinity/humanMachineAffinity/style`。
- 显式行为模式：`Kickoff/Chase/Support/Carry/Pass/Shoot/Tackle/Intercept/Cover/Keeper/Skill/Stunned`。
- 持球：领队明确指令（传球/射门）优先 → 自动绝招（资格校验通过后按个性/机会概率）→ 射门欲望评估（距离/角度/门将离位/压迫/属性/个性/战术/领队/战阵/逆境）→ 最佳传球评估 → 盘带推进（避开对手、边/中路战术、战阵边路加成）。
- 无球进攻：接应传球落点；`SupportSpot` 按阵型槽位、球位置、战术、个性、战阵、领队、避开防守者计算；前锋抢点/翼锋拉边/中场串联/后卫保护。
- 防守：按距离/职责/逼抢个性选第一/第二上抢者；持球者压迫；其余按防守站位/盯人（卡在对手与球门之间）/收缩；自动防守绝招（靠近持球者且资格满足）。
- 无主球：按落点、职责、反应排名争抢；其余按球区域选择攻/守/均势站位。
- 门将：持球出球评估；来球预测落点 + 反应延迟 + 识破误差；射门在途自动守门绝招；危险区域无人保护时出击；领队指令（守门/回防/拦截/前进/左/右）影响站位。
- 领队指令融合 `FinalizeIntent`：前进/后退/左移/右移/加速/减速/抢断/拦截/回防/守门/传球/射门对无球/持球者产生不同移动目标与模式变化，并写入 `reason` 供 HUD 显示「AI 理解」。

## 6. 绝招/组合/人机合一/战阵

### 6.1 绝招执行（GGOSkillSystem）

- `CheckEligibility`：球员在场、技能已实现、归属正确、比赛进行中无停表、无硬直、冷却/能量满足、失明检查；人机合一调用 `HumanMachine.CheckHumanMachine`；组合技校验全部 `comboParticipants` 同时在场、同队、彼此/距球在 `comboRange` 内、各自能量/冷却满足；按 `effectKind` 校验持球/射程/角度/门将身份。
- `Activate`：扣能量/冷却/计使用次数（组合参与者各自扣）；人机合一扣同步率；发 `skillCast` 事件与战报；按 `effectKind` 应用真实效果：
  - Shot/ComboShot → `ExecuteSkillShot` → `ExecuteShot`（球速/力量/抬升/弧线/精度/门将压制/识破概率）。
  - Pass → 设置下一脚传球增益并立即传球。
  - Dribble/ComboDribble → 设置 `activeDribble`、速度倍率、抗抢断、控球半径、环绕半径、假身无敌、全方向。
  - Defense/ComboTackle → 设置 `activeDefense`、铲球范围/成功率、拦截半径、自动拦截、击退；`ExecuteSkillTackle` 若目标在范围立即尝试抢断，否则保持防守姿态。
  - Keeper → 设置 `activeKeeper`、扑救范围/成功率、残影；`blindRecovery` 设置失明恢复；`TryImmediateKeeperSave` 若射门在途立即尝试扑救。
  - Block → 设置 `activeBlock`、封堵半径、抢断/拦截加成、抗抢断、速度。
- `Update` 到期清理持续效果。

### 6.2 人机合一（GGOHumanMachineSystem）

- 独立状态：`sync[playerId]`（仅当前领队兼容球员）、`Pressure`、`Morale`、`SyncGainMultiplier`。
- 同步率：兼容球员在场时随时间增长（基础 2.4/s + 落后 1.0/s + 末段 0.5/s，按领队 `syncGain/0.15` 缩放）；成功指令/传球/抢断/拦截/扑救/进球/绝招额外增加；人机合一释放消耗 `syncCost`。
- 压力：落后、时间紧迫、比分接近提高；斗志：基础 50 + 压力×0.35 + 落后 15。
- `CheckHumanMachine`：领队匹配（`requiredLeaderId` 或 `requiredLeaderIds`）、球员兼容、同步率 ≥ `syncCost`、`comebackOnly` 需落后/末段（剩余 ≤ 34% 半场）/压力 ≥ 55。
- 已接入：高迅+潜龙（熔岩封阻、真空零点射球）、简·奥尼+核能（全方位盘球/射球人机合一强化版）、简·奥尼+影眼（魅影扑救）、花王/肥宝+铁甲流星（铁甲流星锤，需铁甲+流星在场且靠近）。

### 6.3 战阵（GGOBattleArraySystem）

- 每 tick 对每队：能量恢复（3.2/s + 战阵加成）；已激活战阵若到期或条件不再满足 → 解除并发 `arrayEnd`；未激活且冷却结束且能量足够 → 按球队 `battleArrayIds` 顺序检查条件，满足则激活（扣能量、设持续时间/冷却、发 `arrayStart` 与战报）。
- 9 套赤足战阵：三角突击、菱形突击、一字长蛇阵、炮台三攻阵、炮台三攻战车阵、四路拦截、捕鸟行动、菱形防守阵、赤足展翅；每套有不同空间条件与效果参数（见 `GGODatabaseSeeder.BattleArrays`）。
- 效果在引擎中真实使用：传球精度/球速、射门力量/精度、无球跑动/接应、拦截半径、抢断成功率/范围、门将反应、对手射门精度压制、边路跑动/传中、能量恢复等（部分参数在 AI 评分/站位中使用，见已知问题）。

## 7. 表现层（GGOView）

- 战台：4.0×1.5×0.61m 台体 + 底座（总高 0.70m）；顶面 y=0；草皮 3.6×1.2m 程序化 1024×342 贴图（条纹、噪点、边线、中线、中圈、禁区、球门区、罚球点、禁区弧、角球弧）；玻璃围挡与发光顶轨；两端球门（门柱/横梁/后支撑/球网/门后灯条）；两端入场坡道；两侧各 5 个战箱插槽与战箱模型（插入动画/浮动/发光/号码）。
- 环境：深色实验室地面、同心光环、背墙灯条、方向主光（实时软阴影）+ 暖/冷/顶补光、环境光。
- 机器人：程序化掌上微型机器人（约 0.21m 高）：磁浮轮足、骨盆、躯干、胸甲/能量核心、肩臂/掌、头盔/面罩/发光目镜；按位置专属特征（门将宽护盾+双角、中锋后掠尾翼+鼻锥、翼锋侧掠翼刃、中场/自由人天线+信标+雷达盘、后卫厚肩甲+盾板）；球队配色 + 每名球员独立强调色；奔跑前倾/浮动/轮转/发光/光环/号码牌。
- 足球：白色球体 + 12 个深色贴片；TrailRenderer 拖尾（普通射门淡金、绝招按技能色）；球灯；真实位置来自引擎物理。
- VFX：池化粒子（140）、扩散环（18）、临时点光；事件驱动：进球彩带/冲击环/闪光/镜头震动、绝招起手/出脚、射门/传球/抢断/拦截/扑救/门柱/围挡、战阵触发、战箱插入火花；绝招飞行时沿真实球轨迹持续生成尾焰粒子。
- 镜头：战术俯瞰（默认，随球轻微平移）、追球转播、场边直拍；平滑阻尼、鼠标拖拽环绕、进球/绝招震动；赛前 3D 预览相机渲染到 RenderTexture 显示在部署界面右侧。

## 8. UI（GGOApp / GGOAppSetup / GGOUiKit）

- 运行时构建 uGUI；动态 OS 字体（Microsoft YaHei UI 等）；圆角 Sprite 程序化生成；配色与战台一致（深蓝黑面板、金色/青色强调、赤足橙、柏亚斯紫）。
- 部署界面：领队 5 选 1、模式/时长、7 张战卡、5 个战箱插槽、选中战卡详情（19 属性条/绝招/成长/资料状态/装入按钮）、3 阵型、3D 预览、对手情报、原作机制说明、校验与开赛按钮。
- 比赛 HUD：顶栏（品牌/耳机领队/记分牌/半场/时钟/时间条/镜头/音效/耳机/暂停）、控球射门条、左侧名单（号码/姓名/位置/模式/理由/能量/体力/持球点）、选中战卡（绝招详情/资格状态/能量/释放/换绝招）、右侧战术 8+均衡、阵型 3、战阵状态+能量、人机合一同步、对手分析、底部耳机指令坞（战报流/指挥对象/12 指令/提示）、横幅/提示。
- 覆盖层：暂停、中场复盘、全场结算报告（团队对比/球员表/链路核验/导出/返回/再来一场）。
- 输入：鼠标点击按钮/名单/场上机器人（屏幕射线近似拾取）、拖拽环绕、键盘热键。
- 自动演示：`-autodemo -capture -half=30` 驱动真实 UI 流程并截图/导出；`-smoke` 仅启动检查。

## 9. 编辑器工具

- `GGOProjectBuilder.BuildAll`：生成全部 ScriptableObject 资产、回填战卡技能引用、生成数据库、材质桥接、场景、项目设置。
- `GGOProjectBuilder.BuildWindows`：`BuildPipeline.BuildPlayer` 输出 `Build/GGOArena.exe`。
- `GGOCoreTestRunner.RunCoreTests`：无头运行 69 项断言，输出 `artifacts/unity-core-tests.json`。

## 10. 与 Unity 6 / URP 建议的差异

- 本机实际安装 Unity 2022.3.62f3c1；未安装 Unity 6。C# 代码使用 2022.3 兼容 API，迁移到 Unity 6 时主要需回归渲染/输入/包版本。
- 渲染使用内置前向管线而非 URP；原因见 `UNITY_KNOWN_ISSUES.md`。如需 URP，可在 Editor 中手动创建 URP Asset 并配置 Renderer，再把 `GGOView.Std/Unlit` 的 Shader.Find 改为 URP/Lit、URP/Unlit 并回归材质/阴影/后处理。
- 未使用 Cinemachine/Animator/ScriptableObject 动画控制器：镜头与机器人动画为程序化实现；数据层已使用 ScriptableObject。

## 11. 补充资料更新（本次实现）

### 11.1 数据层新增字段

- `GGOCard`：`boxId`、`originalTeamId/originalTeamName/joinedTeamId`、`originalJerseyNumber/worldCupJerseyNumber/jerseyNumberText/numberStatus`、`aiArchetype`、`isLateJoin`、`confidenceNote`、`skillGrowth`（技能成长：skillId/skillName/level/uses/xp）、`matchHistory`（比赛历史：对手/比分/进球/评分/XP/备注）；`NumberLabel` 用于号码显示（眼镜蛇「6/11?」）。
- `GGOSkillDef`：`controllerId`、`sourceAccuracy`、`isOriginalSkill`、`parametersAreOfficial`（全部为 false）；`windup/recovery`（前摇/后摇，秒）；`turnAbility/frontalEvasion/rotationDegrees/rotationSpeed/controlRetention/closeEvasion`；`jumpHeight/bodySpreadAngle/coverageRadius/trajectoryChangeProbability`；`successRate/speedPenalty/fatiguePenalty/crowdPenalty/syncBonusMax/impactStrength/failurePenalty/range`；`reversePass`；`confidenceScaling`。
- `GGOLeaderDef`：`confidenceMechanic/confidenceBase/confidenceGain/confidenceMax/confidenceNote`（杨聪）。
- `GGOTeamRuntime`：`bench`（替补席）、`counterBoostUntil`（熔岩封阻成功后的反击窗口）。
- `GGOPlayerRuntime`：`pendingSkillId/pendingSkillAt`（前摇蓄力）、`blockActiveAt/blockSuccessChance`、`keeperActiveAt/shieldSuccessChance`、`rotationAngle`。
- `GGOGrowthEntry`：`attributes`（19 项属性快照）、`skillGrowth`、`matchHistory`，随 `ggo_growth.json` 持久化。

### 11.2 新机制

- **前摇/后摇**：`GGOSkillSystem.Activate` 对带 `windup` 的射门/组合射门设置 `pendingSkillId/pendingSkillAt` 与 `actionLock`（秒）；引擎 `UpdatePendingSkills` 在时间到达后调用 `ExecutePending` 真实出脚；若蓄力期间丢球则 `skillFail` 并施加 `failurePenalty` 硬直。盘带技能前摇写入 `actionLock`，到期后 `Skills.Update` 施加 `recovery` 后摇。神盾/熔岩封阻使用 `keeperActiveAt/blockActiveAt` 在 windup 后生效。
- **滑浪移动**：`activeDribble` 提供速度×1.45、转向能力 +75%、正面拦截规避 60%（`ResolveTackle` 按持球者朝向与抢断者方向判定）；仍受边界/软碰撞限制，不能穿越球门/场地边界。
- **鲤鱼直体全旋**：释放时按高速/低体能/多人包夹计算成功率；成功后 `rotationAngle` 以 360°/秒推进、近身抢断规避 65%；`DribbleBallWithHolder`/`UpdatePossessionState` 检查球与持球者距离，脱离控制范围即判定丢球并清除技能。
- **熔岩封阻**：独立 `Block` 效果；`TryBlockShots` 在有效半径 1.2m 内对进入区域的对方射门按 `blockSuccessChance = 70% + 20%×同步率` 判定；成功则改变球速方向、清除 ActiveShot、设置 `counterBoostUntil` 反击窗口；失败则记录 `blockFail`。
- **铁甲流星锤**：`ComboShot` + `HumanMachine`；`CheckHumanMachine` 对组合人机技能校验领队匹配、任一参与者兼容且同步率 ≥85；`Activate` 扣同步率（兼容参与者）并进入 0.6s 前摇；`ExecutePending` 真实出脚（力量×1.8、范围 2.5m）；蓄力丢球失败并双方失衡。
- **神盾**：`Keeper` 特殊扑救；触发条件为对方射门在途或高速来球；`TryKeeperSaves` 在覆盖半径 1.0m 内调用 `ResolveShieldSave`：完美（挡出危险区域 + 反击窗口 + 信心+8）、普通（改变方向落门前/侧方 + 信心+3）、失败（未完全改变来球 + 信心-6）；`shieldSuccessChance = 75% × (0.7 + 0.3×信心)`。
- **逆转传球**：`reversePass` 传球；`ExecutePass` 使用非门将模式评估前场出球点，球速+30%、精度+25%，真实形成 `PendingPass`。
- **眼镜蛇盘球/魔蛇射球**：眼镜蛇专属盘带（速度×1.3/抗抢断0.3/弧线2.2/转向80）与射门（速度×1.4/力量×1.3/弧线2.8/抬升0.12/精度+12/门将压制0.12s）。
- **杨聪信心**：`GGOHumanMachineSystem.Confidence`（0–100，初始 50）；战盾扑救 +6、神盾完美 +8/普通 +3/失败 -6、失球 -8、对战盾下达耳机指令 +2；`ExecuteShot` 对位战盾时按信心缩放门将预判噪声/反应延迟；`SaveByKeeper` 按信心调整扑救稳定性；`ResolveShieldSave` 按信心缩放成功率；HUD 显示信心条。
- **失明惩罚**：`TryKeeperSaves` 中失明守门员普通扑救范围 ×0.55、扑救稳定性 -0.25；`ExecuteShot` 对失明门将增加 250ms 反应延迟并放大预判噪声；失明期间仍禁止再次释放守门绝招。
- **对手主教练 AI**：`UpdateCoachAI` 每 7 秒按比分/剩余时间/控球/传球成功率选择战术（高位压迫/全面进攻/全员压上/集中防守/稳守反击/中路渗透等），写入 `tactic` 事件与战报流。
- **战中换人**：`Substitute` 校验进行中/无停表/替补席/门将只能换门将；替换同槽位球员，保留位置/朝向，重置新上场球员体能/能量；更新 `bench`、`Boxes` 绑定与 `substitution` 事件；HUD「换人调整」面板。
- **自由练习 5v1**：`GGOMatchConfig.mode=Practice`；`BuildTeam` 对手仅生成 1 名门将；`Tick` 不计时/不自动终场；`EndPractice` 进入训练结算（6 名球员统计）；HUD 显示「自由练习」、重置练习/结束训练按钮。
- **等级属性成长/技能成长/战卡历史**：`ApplyGrowth` 升级时按成长率提升 19 项属性中的 10 项关键属性；按 `skillCast` 事件累计技能经验（每 50×等级 XP 升 1 级）；写入 `matchHistory`；`SaveGrowth` 保存属性快照/技能成长/历史；`LoadGrowth` 恢复。
- **战箱库**：部署界面「战箱库 / 战卡历史」展示 12 张战卡的 `boxId`、首发/候补/对手状态、等级/XP、技能成长、最近比赛历史。
- **战阵 AI 提示**：`GGOBrain.ArrayHint` 在战阵能量/冷却允许且所需球员在场时，按 `lastArrayId` 轮换优先顺序，把球员目标位置向 9 套战阵的站位靠拢（SupportSpot/Defend/LooseBall 混合 0.75–0.82）；捕鸟行动优先让流星/核能上抢；实战中可触发炮台三攻阵、三角突击、捕鸟行动等多套战阵。

## 12. 第二阶段：统一场地配置与比例重构

- 新增 `GGOArenaConfig`（ScriptableObject，资产 `Assets/Resources/GGOArenaConfig.asset`）：集中管理 `FieldLength=8.0`、`FieldWidth=5.0`、`RobotHeight=0.30`、`RobotWidth=0.21`、`BallDiameter=0.11`、`GoalWidth=1.40`、`GoalHeight=0.50`、`BoundaryMargin=0.35`，以及派生尺寸、物理系数、AI 距离、技能空间缩放、摄像机参数。
- `GGOMatchEngine` 不再保留旧尺寸常量；`Arena` 为只读配置引用。`ToAttackFrame/FromAttackFrame` 使用 `ContainmentHalfL/W`（4.35/2.85）归一化映射；**V0.2 修正：球门位于底线 `GoalLineX=PitchHalfL=4.0m`，球网后沿 `GoalBackX=4.30m`，球门宽 1.40m、高 0.50m、深 0.30m**；球半径 0.055m；球员边界 4.265/2.765。
- 物理：自研确定性积分（非 Rigidbody/Collider）；球速/传球/射门按 1.65×，球员速度 1.8×、门将 2.0×、加速 2.0×、转向 1.15×；触球半径 0.115、控球偏移 0.085、抢断范围 0.14、门将范围按配置；墙/门柱/横梁/网弹性与摩擦统一读取配置。
- 技能：时间/能量/冷却/倍率/概率不变；射程/组合范围/封阻半径/神盾覆盖×2.0，局部控球/环绕/抢断/拦截半径×1.6，门将扑救范围×2.0，击退×1.65；运行时由 `Arena` 缩放，配置资产保留用户建议基准值。
- AI：`GGOBrain` 全部旧静态常量改为 `e.Arena.*`；`ClampField` 读取配置；接应/逼抢/盯人/带球/门将/指令偏移按 `AiDistanceScale=2.0` 与显式配置重新标定；战阵 `PairDistance`/`PlayerNearOpponentCarrier` 按 `ArrayDistanceScale=2.0` 缩放。
- 场景：`GGOView` 的台体/围挡/灯带/坡道/草皮/贴图线条/球门/战箱槽/足球/机器人/名牌/光环/镜头全部读取 `Arena`；机器人 `bob.localScale` 高度 0.30m、宽度 0.21m；足球直径 0.11m；战术俯瞰/追球转播/场边直拍/预览镜头参数集中在配置。
- 测试：新增 `ArenaConfigTests` 9 项；核心测试 126/126；自动演示 15/15；补充演示 13/13。详见 `UNITY_PHASE2_ARENA_REFACTOR.md`。

## 13. V0.2：智能教练与实时竞技\n\n> **V0.2.1 更新**：场地再放大为草皮 10.0×6.25m、台体 10.80×7.05m，机器人高 0.24m/宽 0.18m，足球直径 0.10m；AI/技能/摄像机同步缩放；修复部署预览 PreviewRobot 残留导致场上多出静止球员。

- **球门位置**：`GGOArenaConfig.GoalLineX=PitchHalfL=4.0m`、`GoalBackX=4.30m`、`GoalDepth=0.30m`；引擎/场景/AI/技能/门将全部改用 `GoalLineX`；围挡仍为 `ContainmentHalfL=4.35m`。
- **控制权**：`GGOControlState` 四态；`GGOMatchEngine` 统一入口 `TakeControl/ReleaseControl/SetPlayerMove/PlayerPass/PlayerShoot/PlayerTackle/PlayerIntercept/PlayerDribble/RecommendSwitchId/IsOperable/GetPassHint/GetShootHint`；`RunBrainsAndPhysics` 对 `PlayerControlled` 跳过 `GGOBrain.Think`，其余球员继续 AI；`IntegratePlayer` 继续负责加速/转向/碰撞/边界/球权物理。
- **实时操作**：`PlayerPass` 用 `EvaluatePassOptions` 方向优选 + `ExecutePass`；`PlayerShoot` 通过 `playerShootUseAim/playerShotAimZ/playerShotPower/playerShotCharge` 进入 `ExecuteShot`；`PlayerTackle` 调 `ResolveTackle`；`PlayerIntercept` 临时 `interceptRadiusBonus`；`PlayerDribble` 短时 `speedBoostMult`；`CastSkill` 原资格校验不变。
- **AI 协同/指令**：`GGOCommandType` 新增 Support/Wide/Mark/Press/Hold；`IssueCommand` 设置 `CommandControlled` 并拒绝接管球员；`FinalizeIntent` 实现新指令；`OffBallAttack` 在接管持球时提高队友接应 urgency；`ArrayHint` 输出战阵 id 并支持防守战阵 override。
- **HUD/镜头**：`GGOApp` 接管/释放/智能切换/手动切换/移动/加速/蓄力射门/传球/抢断/拦截/盘带/镜头跟随热键；选中卡显示实时接管/AI 状态与操作提示；右侧新增接管/释放、个人指令、镜头跟随按钮；`GGOView.FollowControlled` 让追球转播跟随接管球员并钳制范围。
- **平衡**：AI 射门阈值/射程/干扰调整、`ExecuteShot` sigma×1.18、门将范围提高、传球拦截概率降低；`TackleRange=0.22m`（必须大于 `PlayerSeparation=0.17m`）。
- **测试**：新增 `ControlTests` 33 项；核心测试 159/159；自动演示 15/15；补充演示 13/13；实时操控演示 8/9（本次抢断因对方出球未发生）。详见 `UNITY_V02_CONTROL.md`。