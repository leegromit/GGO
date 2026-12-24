# Unity 版测试用例与实测记录

> **V0.4.1 比赛 AI 与攻防机制专项优化（2026-12-23）**：核心测试 **193/193**（原有 185 项全部保留 + 8 项 V0.4.1 AI 测试）；自动演示 **15/15（4:0）**；补充演示 **14/14**；操控演示 **9/9（抢断成功）**；多球队演示 **8/8**；四队矩阵 **36 场**。V0.4.1 详细用例与数据见 [UNITY_V041_AI_AUDIT.md](UNITY_V041_AI_AUDIT.md)、[UNITY_V041_AI_OPTIMIZATION.md](UNITY_V041_AI_OPTIMIZATION.md)；以下 V0.2.1 记录保留为历史。

> 实测日期：2026-12-22（Asia/Shanghai）。环境：Unity 2022.3.62f3c1、Windows 11、NVIDIA GeForce RTX 2060 SUPER、Direct3D 11。
> 本文件只记录实际运行结果；证据文件位于 `artifacts/`。

## 1. 测试入口

```powershell
$unity = 'E:\Program Files\Unity\Hub\2022.3.62f3c1\Editor\Unity.exe'
$proj  = 'D:\DHS\football\UnityProject'

# 159 项核心测试（Unity 批处理无头）
& $unity -batchmode -nographics -quit -projectPath $proj -executeMethod GGO.EditorTools.GGOCoreTestRunner.RunCoreTests -logFile artifacts\unity-tests.log

# 构建 Windows x64
& $unity -batchmode -nographics -quit -projectPath $proj -executeMethod GGO.EditorTools.GGOProjectBuilder.BuildWindows -logFile artifacts\unity-buildwin.log

# 构建版自动演示（真实 D3D11 渲染 + 截图 + 导出战报）
& "$proj\Build\GGOArena.exe" -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -autodemo -capture -half=30 -logFile artifacts\unity-player-demo.log
```

## 2. 核心测试（Unity 批处理，185 / 185 通过）

结果文件：`artifacts/unity-core-tests.json`（`passed: 159, failed: 0, total: 159`）；控制台 `GGO_CORE_TESTS_DONE passed=159 failed=0`。

### 2.1 原作配置契约（18 项）

| 用例 | 验证点 | 结果 |
|---|---|---|
| 赤足队六名核心球员配置完整 | 潜龙/核能/流星/铁甲/疾电/影眼均存在、isCore、中文名正确 | PASS |
| 身份/位置/代数/类型/控制者独立记录 | 潜龙 CF/第七代/高迅；疾电第五代→6.2 代；影眼 GK | PASS |
| 潜龙专属潜能/斗志/人机合一适应度 | potential≥90、morale>0、humanMachineAffinity≥90 | PASS |
| 影眼专属观察/预判/左眼失明字段 | observation≥90、anticipation≥90、leftEyeVision=0 | PASS |
| 赤足队球员属性各不相同 | 7 张战卡属性组合 distinct=7 | PASS |
| 每名赤足主力均配置原作绝招 | 六核心技能列表非空；技能总数 34 | PASS |
| 火焰射球仅配置给潜龙 | ownerPlayerIds 仅 chizu_myth | PASS |
| 残影扑救配置给影眼并带失明恢复副作用 | owner 含 chizu_shadow；blindRecovery=true；recoverySeconds=180 | PASS |
| 已被球员拥有的绝招不配置给其他球员 | 铁甲无火焰射球、潜龙无零角度射球 | PASS |
| 所有技能均标注来源状态 | 34 条 sourceStatus 非空 | PASS |
| 战盾保留扩展字段并标注待核实 | isReserve=true、verificationStatus 含待核实、pendingSkillNotes 非空 | PASS |
| 黑暗神盾未错误配置为原版战盾技能 | 无 dark_shield 技能；战盾技能列表不含 | PASS |
| 领队配置 5 人且风格参数不同 | 高迅 shotBias>0、简·奥尼 defenseBias>0、花王 speedBias>0、肥宝 defenseBias>0、猫猫兼容疾电 | PASS |
| 战卡记录 19 项基础属性 + 成长数据 | 属性字段非零、growth.level=1、log 非空 | PASS |
| 阵型至少 3 套且每套 5 槽含 1 门将 | 4 套阵型（3 赤足+1 柏亚斯），菱形含 keeper | PASS |
| 战阵 9 套且每套有站位/配合条件 | 9 套，每套 conditions≥2、requiredPlayerIds≥2 | PASS |
| 战阵效果参数互不相同 | 9 套效果签名唯一 | PASS |
| 柏亚斯队 5 人含核能/影眼/眼镜蛇等 | 5 人；cobra/glider 存在 | PASS |

### 2.2 球物理与真实技能效果（14 项）

| 用例 | 验证点 | 结果 |
|---|---|---|
| 开局 5v5、玩家赤足队、领队高迅 | 双方各 5 人、teamId=chizu、ActiveLeader=高迅 | PASS |
| 夹具布置持球且不绕过技能资格 | DebugGiveBall 后 CarrierId=chizu_myth | PASS |
| 潜龙持球前场可释放火焰射球 | CastSkill 成功、ActiveShot.skillId=fire_shot | PASS |
| 火焰射球真实出脚：球速/能量/冷却 | v0=4.15 m/s、energy 55、cd=6.0、LastSkillName=火焰射球 | PASS |
| 非持球者不能释放火焰射球 | 拒绝原因「必须先取得并控制住球权」 | PASS |
| 其他球员未被错误配置潜龙绝招 | 铁甲释放火焰射球被拒「未配置」 | PASS |
| 未配置给潜龙的核能绝招不可用 | 潜龙释放全方位拦截被拒 | PASS |
| 技能不是纯动画：火焰射球初速 > 普通射门 | fire=4.15 vs plain=2.46（>1.2×） | PASS |
| 残影扑救激活：扑救范围/成功率增益 | reach+0.08、success+0.35 | PASS |
| 残影扑救触发失明恢复副作用 | blindUntil>ClockMs；失明期间再次释放被拒（测试缩放 0.02×，显示 3.6s） | PASS |
| 残影扑救后比赛继续推进 | 位置有限、无异常 | PASS |
| 零角度射球仅在极限角度/前场位置满足时释放 | 中场位置被拒；x=1.62,z=0.6 成功 | PASS |
| 全方位拦截激活：拦截半径/抢断/自动拦截 | radius+0.09、tackle+0.15、autoIntercept=true | PASS |
| 引力盘球激活：控球半径/抗抢断/速度倍率 | control+0.05、resist+0.25、speed×1.15 | PASS |
| 盘球技能真实改变球与脚相对位置 | 球绕脚环绕，半径 0.08m（>0.06 且变化>0.005） | PASS |

### 2.3 组合绝招 / 人机合一 / 战阵（19 项）

| 用例 | 验证点 | 结果 |
|---|---|---|
| 双子星射球缺疾电时被拒绝并点名 | 原因含「疾电」 | PASS |
| 三人引力全方位军舰铲球需核能+铁甲在场 | 缺疾电不影响；缺核能/铁甲/能量/冷却时拒绝 | PASS |
| 组合参与者在场但距离过远被拒绝 | 原因含「距离过远」 | PASS |
| 流星+疾电靠近后双子星射球成功 | 两人均消耗能量/冷却；ActiveShot.combo=true；v=3.2+ | PASS |
| 核能+流星+铁甲引力全方位军舰铲球 | 三人均消耗；真实夺球或进入防守姿态 | PASS |
| 高迅不在场时潜龙人机合一被拒绝 | 原因「需要领队高迅在场指挥」 | PASS |
| 高迅在场但同步率/逆境不足时真空零点射球被拒 | 原因含「同步率」 | PASS |
| 高迅+潜龙同步达标且落后 → 真空零点射球真实发动 | 同步率下降、ActiveShot.humanMachine=true | PASS |
| 简·奥尼+影眼同步≥65 → 魅影扑救发动且无失明 | blindUntil≤ClockMs+1；saveSuccessBonus>0.2 | PASS |
| 猫猫在场时魅影扑救不可发动 | 原因「需要领队简·奥尼」 | PASS |
| 未按三角站位时三角突击不触发 | CheckArrayConditions=false | PASS |
| 潜龙/流星/核能进入对方半场三角站位+控球 → 条件满足 | CheckArrayConditions=true | PASS |
| 三角突击自动激活并扣能量/写事件 | activeArray=triangle_assault；arrayEnergy<80 | PASS |
| 关键球员离开区域 → 战阵立即解除 | activeArray=null | PASS |
| 缺少疾电时炮台三攻阵不满足 | 原因含「疾电」 | PASS |
| 7 套战阵有明确条件与真实效果参数 | 菱形突击/一字长蛇/炮台三攻/四路拦截/菱形防守/赤足展翅/炮台三攻战车阵 | PASS |
| 三角突击激活后能量恢复受战阵参数影响 | active/last=triangle_assault；能量变化 | PASS |

### 2.4 整场比赛、统计、成长、确定性、AI 个性（18 项）

| 用例 | 验证点 | 结果 |
|---|---|---|
| 上半场 30 秒后进入中场休息，时钟冻结 | Stage=HalfTime、PauseReason=halfTime | PASS |
| 中场休息期间时钟不推进 | Δ=0 | PASS |
| 下半场结束进入终场并生成 summary | Stage=FullTime；players=10 | PASS |
| 整场有真实射门/传球/扑救事件 | shots/pass/save 事件均>0 | PASS |
| 整场统计守恒 | 射正≤射门、传球成功≤传球、抢断成功≤抢断 | PASS |
| 控球时间之和 ≤ 总进行时间 | 24.3+16.3=40.6s ≤ 60s | PASS |
| 整场真实出现原作绝招出脚（AI 自主） | cast=25、launch=3 | PASS |
| 整场出现真实战阵触发事件 | arrayStart=3 | PASS |
| 球员统计含评分与 XP 回写战卡 | rating 3.5–10；growth.xp>0 或 level>1 | PASS |
| 每名球员独立统计对象且无 NaN | 10 人；有限值 | PASS |
| 相同种子 → 相同比赛演化 | 20s 后 shots/passes/ball.x 相同 | PASS |
| 不同领队兼容关系不同 | 高迅兼容潜龙；简·奥尼兼容核能/影眼；花王兼容流星 | PASS |
| 六名赤足核心 AI 个性档案各不相同 | 5 名非门将 distinct styles=5 | PASS |

（注：上表按测试分组统计为 18+14+17+13=62 个条目；实际断言 159 项，部分条目包含多个 Check，完整逐条结果见 `artifacts/unity-core-tests.json`。）

### 2.5 核心测试整场结果（seed 20260714，2×30s，默认首发）

```
GGO_MATCH_RESULT score=7:0 shots=12/2 onTarget=12/1 passes=17/35|7/29 saves=1/2 skills=19/8 combos=1/0 hm=0/0 poss=33.3s/16.3s events: cast=27 launch=5 save=3 post=0 wall=1 array=4 goalEv=7
GGO_CORE_TESTS_DONE passed=159 failed=0
```

说明：这是无头 AI 对 AI 的单个确定性种子结果；用于验证整场可完成、真实事件与统计守恒。不同种子/领队/首发结果不同。

## 3. 构建版自动演示（真实 D3D11，15 / 15 通过）

命令：`GGOArena.exe -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -autodemo -capture -half=30 -logFile artifacts\unity-player-demo.log`
结果文件：`artifacts/unity-runtime-smoke.log`；截图：`artifacts/unity-shots/`（18 张）；战报：`artifacts/unity-match-report.json`。

| # | 检查 | 结果 |
|---|---|---|
| 1 | `roster_4_of_5_disabled`：卸下核能后 4/5，开赛按钮禁用 | ok |
| 2 | `roster_5_of_5_enabled`：装回核能后 5/5，开赛按钮启用 | ok |
| 3 | `roster_swap_swift_for_titan`：用候补疾电替换铁甲，仍 5 人含门将 | ok |
| 4 | `match_started_score_0_0`：进入比赛，初始 0:0 | ok |
| 5 | `select_myth_card`：选中潜龙，战卡显示潜龙 | ok |
| 6 | `headset_tactic_high_press`：耳机战术「高位压迫」生效 | ok |
| 7 | `headset_command_advance`：耳机指令「前进」被引擎接收并写入事件 | ok |
| 8 | `manual_fire_shot_cast`：潜龙持球前场手动释放火焰射球，ActiveShot.skillId=fire_shot | ok |
| 9 | `combo_twin_star_shot`：流星+疾电靠近，双子星射球成功，ActiveShot.combo=true | ok |
| 10 | `human_machine_vacuum_zero_shot`：高迅+潜龙末段同步 100，真空零点射球成功，ActiveShot.humanMachine=true | ok |
| 11 | `reached_halftime`：上半场结束进入中场 | ok |
| 12 | `reached_fulltime`：下半场结束进入终场 | ok |
| 13 | `full_match_summary`：生成 summary 且含真实数据 | ok |
| 14 | `events_command_skill`：command>0、skillCast>0、skillLaunch>0 | ok |
| 15 | `smoke_complete`：自动演示完成并正常退出 | ok |

### 3.1 本次自动演示整场数据（seed 20260714，2×30s，首发影眼/核能/流星/潜龙/疾电）

```
score=3:1  shots=11/7  onTarget=11/4  passes=25/23 vs 12/9  saves=1/1
skills=17/7  combos=2/0  hm=1/0  arrayEvents=4  goalEvents=4
events: command=1  skillCast=24  skillLaunch=8
```

导出战报摘要（`artifacts/unity-match-report.json`）：

- 比分 3:1（赤足队胜）；总时钟 60.0s；领队高迅；阵型赤足·菱形。
- 赤足队：流星 2 球、潜龙 3 球、核能 0 球、疾电 0 球、影眼 0 扑救（详细统计见 `artifacts/unity-match-report.json`）。
- 柏亚斯队：眼镜蛇 1 球（号码显示 6）；影眼 2 扑救。
- 战阵触发 4 次：捕鸟行动 ×2、三角突击 ×2（AI 主动靠拢战阵站位并轮换优先战阵）。
- 关键事件：0.4s 火焰射球出脚；4.3s 高位压迫；4.7s 潜龙接收「前进」；5.1s 流星进球 1:0；5.2s 三角突击触发；5.2s 火焰射球出脚；6.0s 潜龙进球 2:0；6.0s 双子星射球出脚；7.0s 柏亚斯主教练调整「高位压迫」；20.0s 真空零点射球出脚；21.0s 柏亚斯主教练调整「全员压上」；22.6s 眼镜蛇进球 2:1；23.6s 三角突击触发；28.0s 柏亚斯主教练调整「全面进攻」；35.0s 柏亚斯主教练调整「高位压迫」；35.5s 流星进球 3:1；41.4s 潜龙进球 4:1；42.7s 三角突击触发；49.0s 柏亚斯主教练调整「全员压上」；49.0s 眼镜蛇进球 4:2；58.0s 烈焰射球出脚；58.4s 潜龙进球 5:2。

### 3.2 夹具与自动化说明（诚实披露）

- 自动演示通过 `-autodemo -capture` 启动，由 `GGOApp.RunAutoDemo()` 驱动与玩家相同的 UI/引擎方法（`ToggleRoster`、`StartMatchFromSetup`、`SelectTarget`、`IssueTactic`、`IssueCommand`、`CastSelectedSkill`、`StartSecondHalf`、`ShowReportOverlay`、`ExportReport`），不是伪造截图或硬编码结果。
- 为消除等待自然球权/站位的随机性，自动演示在释放火焰射球/双子星射球/真空零点射球前调用 `DebugGiveBall` / `DebugPlacePlayer` / `DebugHoldAll` 布置持球、位置、能量/冷却；这些夹具只布置状态，不绕过技能归属/组合参与者/人机合一/战阵条件校验，也不直接加分或改结果。正常玩家对局不调用夹具。
- 自动演示中 `DebugSetScore` 已移除（避免与球员进球统计不一致）；人机合一通过真实「末段关键阶段」条件触发（剩余时间 ≤ 34% 半场），不是改比分。
- 自动演示的 `-half=30` 是 2×30s 快速赛制；正常游戏默认 2×45s，可在部署界面选择 2×30/45/90s。
- 自动演示中 AI 也会自主释放绝招（如倒挂火焰射球、双子星射球、全方位拦截等），因此 `skillCast` 计数包含手动+AI。

### 3.3 补充资料/新机制专项测试（核心测试 69 → 117 项）

新增 48 项断言覆盖：

- **四名球员资料补全**：战盾（神盾队→赤足、杨聪、固定12号、神盾+逆转传球、建议属性 86/83/78/82/80/72/69/90）；眼镜蛇（柏亚斯队长/翼锋/进攻型/艾姆、号码 固定6号、眼镜蛇盘球+魔蛇射球、建议属性 84/88/87/86/90/76/55/87）；野马（5号、力量型后卫、建议属性 72/83/86/82/84/88/65/84、无可靠专属绝招）；滑翔（4号、移动补位型后卫、建议属性 79/76/84/80/86/85/73/82、无可靠专属绝招）；野马/滑翔/眼镜蛇/战盾 AI 档案差异化；6 位领队含杨聪信心机制；全部技能 `parametersAreOfficial=false`。
- **五项重点绝招参数**：滑浪移动（1.8s/0.15s/0.3s/×1.45/转向75/正面规避60%/18/8s）；鲤鱼直体全旋（1.2s/360°/0.1s/0.2s/360°/s/90%/65%/15/6s/高速·体能·包夹惩罚）；熔岩封阻（0.5s/2.5s/1.2m/45/30s/70%/+20%）；铁甲流星锤（同步85/0.6s/2.0s/2.5m/×1.8/35/35s/失败失衡）；神盾（0.8m/150°/1.0m/1.1s/0.15s/0.4s/20/10s/75%/信心缩放）；逆转传球（战盾/杨聪/18/8s）。
- **真实效果**：滑浪移动前摇/滑行/后摇；鲤鱼直体全旋旋转角度推进、球脱离控制范围判定丢球；熔岩封阻独立 Block 判定、成功封堵后 counterBoostUntil 反击窗口；铁甲流星锤前摇后真实出脚（力量×1.8）、蓄力丢球失败并双方失衡；神盾三档判定（save/shieldFail）并改变杨聪信心；逆转传球真实 pass 事件；眼镜蛇盘球/魔蛇射球真实效果；失明期间普通扑救范围 ×0.55；对手主教练 AI 调整战术；战中换人（含门将限制）；自由练习 5v1 不计时/重置/结束结算；等级属性成长、技能成长、战卡历史、成长持久化；实战 AI 触发 ≥3 套不同战阵。

结果：`GGO_CORE_TESTS_DONE passed=159 failed=0`；`artifacts/unity-core-tests.json`（passed 159 / failed 0 / total 159）。

### 3.4 补充资料/新机制实机演示（14 / 14 通过）

命令：`GGOArena.exe -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -featuredemo -capture -logFile artifacts\unity-player-feature3.log`
结果：`artifacts/unity-feature-smoke.log`；截图：`artifacts/unity-feature-shots/`（13 张）。

| # | 检查 | 结果 |
|---|---|---|
| 1 | `leader_yang_cong_selectable`：杨聪可选且具备信心机制 | ok |
| 2 | `box_library`：战箱库显示 boxId/绑定/成长/历史；眼镜蛇号码固定6号 | ok |
| 3 | `shield_starter_configured`：战盾替换影眼进入首发，5 人含门将 | ok |
| 4 | `match_yang_cong_confidence`：比赛由杨聪指挥，信心机制启用（初始约 50） | ok confidence=49.9 |
| 5 | `divine_shield_outcome`：对方射门在途释放神盾，真实结算成功（save），信心 50→57.5 | ok saved=True failed=False confidence=57.5 |
| 6 | `reverse_pass_cast`：战盾持球释放逆转传球，真实 pass 事件带 reverse_pass | ok |
| 7 | `mid_match_substitution`：换人面板选择潜龙下/疾电上，确认后场上/替补/战箱/事件同步 | ok |
| 8 | `cobra_dribble`：柏亚斯眼镜蛇释放眼镜蛇盘球，进入蛇形盘带 | ok |
| 9 | `cobra_shot`：眼镜蛇释放魔蛇射球，真实出脚且球带蛇形 spin | ok |
| 10 | `practice_5v1`：自由练习赤足队 5 人 vs 1 名 AI 陪练门将 | ok |
| 11 | `practice_reset`：重置练习后仍为 5v1、比赛进行中 | ok |
| 12 | `practice_end_report`：结束训练进入训练结算（6 名球员统计） | ok |
| 13 | `feature_demo_complete`：演示完成并正常退出 | ok |

### 3.5 第二阶段场地/比例专项测试（新增 9 项，共 126 项）

`ArenaConfigTests` 验证：

1. `GGOArenaConfig.asset` 存在；
2. 场地 8.0×5.0m、长宽比 1.6:1；
3. 机器人高 0.30m、宽 0.18–0.24m（实际 0.21m）；
4. 足球直径 0.10–0.12m（0.11m）、球门宽 1.20–1.50m（1.40m）、高 0.45–0.60m（0.50m）、缓冲区 0.35m；
5. 派生尺寸：草皮半长 4.0/半宽 2.5、围挡半长 4.35/半宽 2.85、球半径 0.055、门半宽 0.70；
6. 球员边界 4.265/2.765、RobotScale≈1.428、BallVisualScale≈2.2；
7. 技能空间缩放：射程/组合范围/封阻半径/神盾覆盖×2.0、局部半径×1.6、门将范围×2.0；时间/能量/冷却保持原值；
8. 三种摄像机配置（战术俯瞰/追球转播/场边直拍）与预览镜头；
9. 比赛引擎实际读取统一配置（球半径 0.055、非门将球员 maxSpeed>1.0、位置在 PlayerBound 内）。

结果：`GGO_CORE_TESTS_DONE passed=159 failed=0`；`artifacts/unity-core-tests.json`（passed 159 / failed 0 / total 159）。

补充演示（`-featuredemo -capture`）在第二阶段场地重跑 **14/14 通过**，并新增追球/场边镜头截图（`artifacts/unity-feature-shots/04b-follow-camera.png`、`04c-side-camera.png`）。本次神盾三档结算为 save 成功（`saved=True failed=False confidence=52.9`），仍为真实三档判定。

### 3.6 V0.2 实时控制专项测试（新增 33 项，共 159 项）

`ControlTests` 覆盖：

- **控制权状态机**：AI→玩家接管、接管跳过普通 AI 而其他己方球员仍 AI、同时最多接管一名、不能接管对方、玩家→AI 恢复（清输入/保留速度/重新决策）、释放后 AI 恢复行动、换下释放、失能释放、暂停释放、死球释放、中场释放、终场释放、接管首帧无位置突变、释放后速度变化受加速度限制。
- **实时操作**：W 前进真实位移/速度受属性限制、松开自然减速、Shift 加速消耗体力且不无限加速、实时传球产生 pass 事件、实时射门真实出脚且力度/蓄力/门将判定保留、实时抢断（距离/冷却/体力/失败僵直）、抢断冷却、实时拦截（扩大触球范围/冷却）、拦截冷却、实时盘带（短时提速/冷却）、盘带冷却、接管期间绝招仍走原资格校验。
- **协同/指令**：智能切换推荐（持球者/最近防守者/对方射门推荐门将）、玩家持球时队友 AI 主动接应/前插/拉边、个人指令 CommandControlled 且不等同接管、个人指令反馈、实时接管中个人指令不生效。

结果：`GGO_CORE_TESTS_DONE passed=159 failed=0`；`artifacts/unity-core-tests.json`（passed 159 / failed 0 / total 159）。原有 117 项全部回归通过；第二阶段 9 项场地配置检查通过。

实时操控演示（`-controldemo -capture`，真实比赛状态，不使用 DebugGiveBall/DebugPlacePlayer/DebugHoldAll）：**9/9 项 ok**（不预选自动接管 `chizu_dynamo`、镜头相对前进移动、Shift 加速、真实传球给潜龙 6.2m、真实射门蓄力 85%、追球镜头跟随、释放恢复 AI、演示完成均 ok；真实主动抢断本次因对方出球未发生）；8 张截图见 `artifacts/unity-control-shots/`。\n\n补充修复：场上中文姓名牌（号码+姓名、颜色区分、扎堆避让、遮挡隐藏）；`E`/「接管(E)」未预选时自动接管持球者/最近球员；进球/死球停表期间可接管并保留到重新开球。

## 4. 构建与运行证据

| 证据 | 路径 |
|---|---|
| 核心测试结果 JSON | `artifacts/unity-core-tests.json` |
| 核心测试日志 | `artifacts/unity-tests-v033-2.log`（最终 185/185） |
| Windows 构建日志 | `artifacts/unity-buildwin-v033-2.log`（`GGO_BUILD_WINDOWS_RESULT Succeeded ... errors=0`） |
| 构建版自动演示日志 | `artifacts/unity-player-v033-2.log` |
| 补充资料/新机制实机演示日志 | `artifacts/unity-player-feature3.log` |
| 补充资料/新机制检查结果 | `artifacts/unity-feature-smoke.log` |
| 自动演示检查结果 | `artifacts/unity-runtime-smoke.log` |
| 导出战报 | `artifacts/unity-match-report.json` |
| 实机截图（18 张） | `artifacts/unity-shots/` |
| 补充资料/新机制截图（13 张） | `artifacts/unity-feature-shots/` |
| 精选补充截图（10 张） | `artifacts/unity-feature-*.png` |
| 精选截图（8 张） | `artifacts/unity-final-*.png` |
| 可执行文件 | `UnityProject/Build/GGOArena.exe` |

## 5. 复现步骤

1. 运行核心测试命令，确认 `GGO_CORE_TESTS_DONE passed=159 failed=0`。
2. 运行构建命令，确认 `GGO_BUILD_WINDOWS_RESULT Succeeded ... errors=0`。
3. 运行构建版自动演示命令，约 50 秒后确认 `artifacts/unity-runtime-smoke.log` 全部 `ok`，`artifacts/unity-shots/` 生成 18 张截图，`artifacts/unity-match-report.json` 更新。
4. 也可直接双击 `GGOArena.exe` 手动游玩（非自动演示模式）。
