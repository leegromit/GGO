# 测试用例与验收记录

> 本文件记录实际执行过的测试、结果与证据，不把「计划」写成「通过」。所有测试均在当前工作区 `D:\DHS\football` 实跑。

## 1. 测试环境

| 项 | 值 |
|---|---|
| 日期 | 2026-12-22（Asia/Shanghai） |
| 系统 | Windows 11 |
| Node / pnpm | v22.23.2 / 11.7.0 |
| 关键依赖 | three 0.188.0、vite 7.3.8、typescript 5.9.3、vitest 4.1.12、playwright-core 1.66.1 |
| 浏览器 | Playwright 缓存 `chromium_headless_shell-1243`（SwiftShader 软件 WebGL，无 GPU） |
| 构建 | `pnpm build` 成功：`dist/index.html` + CSS 45.80 kB + JS 786.37 kB（gzip 212.89 kB） |

## 2. 单元/集成测试（Vitest）

命令：`pnpm test` → **3 个测试文件、37 个测试全部通过**（约 2s）。

### 2.1 `tests/config.test.ts`（9 项）

| 用例 | 验证点 |
|---|---|
| 战台尺寸符合需求 | 4.0×1.5×0.7m、每侧 5 插槽 |
| 球门/围挡/球比例 | 球门在围挡内、球半径 0.025、球门深度 0.16 |
| 两队各 6 张战卡 | 编号/ID 唯一、共 12 名球员 |
| 战卡字段完整 | 编号/名称/头像/位置/个性/基础 6 项/技术 7 项/成长速度/成长记录；属性 0–100 |
| 每队 1 GK + 1 绝招持有者 | 技能引用有效、能量/冷却/球速/音效配置存在 |
| 同队能力/个性有差异 | 速度集合 >1、称号唯一 |
| 阵型契约 | 3 套以上、每套 5 槽、1 门将、键唯一、坐标合法 |
| 战术不是换皮 | 9 条（含 standard）参数签名互不相同；关键参数方向正确 |
| 绝招机制镜像 | 两项绝招 curveAccel 正负相反、名称不同 |

### 2.2 `tests/ball.test.ts`（9 项）

| 用例 | 验证点 |
|---|---|
| 平踢进右上角 | 越过 +x 门线返回主队得分 |
| 镜像攻左门 | 客队得分 |
| 门柱外侧平射 | 撞柱反弹、不算进球、不进入球网 |
| 高出横梁 | 不进球、不穿透战台 |
| 正常射门入网 | 被后网兜住、位置有限、不飞出 |
| 侧边围挡 + 滚动摩擦 | 反弹保留部分能量、地滚球最终停下 |
| 弧线球 | 同初速不同 spin 落点横向偏移 >0.05m，spin 衰减 |
| `predictBallAtX` | 与真实步进到门线结果一致（容差内） |
| 常量 | 球半径/球门深度未被误改 |

### 2.3 `tests/sim.test.ts`（19 项）

| 用例 | 验证点 |
|---|---|
| 完整 2×30s 比赛 | 到 fullTime；有真实进球/射门/传球/扑救；统计守恒；全员参与；位置有限且在围挡内；大脑模式多样 |
| 两种子完赛且数据不同 | 不是固定脚本回放 |
| 相同种子+指令序列 | summary 完全一致（确定性） |
| 半场暂停/恢复/终场 | 中场冻结时钟；开始下半场后继续；终场后不再变化 |
| 门将范围 | 门将不离开安全范围、有真实移动 |
| 12 条基础指令 | 均可下达并收到 AI 理解反馈；错误球队/未激活席位被拒绝 |
| 前进/后退/左/右 | 真实改变移动目标方向（主队左路 -z） |
| 加速 vs 减速 | 实测峰值速度 sprint > slow×1.3 |
| 持球射门指令 | 真实产生 shot 事件 |
| 持球传球指令 | 真实产生 pass 事件 |
| 战术→站位映射 | 全面进攻防线更靠前、集中防守更靠后；边路更宽、中路更窄；全员压上门将线前移；集成下达生效 |
| 8 战术 + 均衡 | 全部可下达；到期自动回均衡 |
| 阵型切换 | 保持球员连续性（不瞬移）、门将唯一、槽位改变；只能调整己方 |
| 绝招拒绝 | 无球权/非持有者/错误球队被拒绝 |
| 手动绝招释放 | 起手即扣能量/进入冷却/计次数；蓄力锁定；出脚产生 skillLaunch；真实弧线 spin；可产生进球/扑救/门柱结果 |
| 绝招镜像 | 日冕弧光与极光弯刀 spin 符号相反、均真实出脚 |
| AI 自主绝招 | 多个种子中至少一个整场出现自然 skillLaunch |
| 个性差异 | 进攻型 shotAppetite > 组织型；组织型 passFocus > 进攻型 |
| 自由练习 | 5 人 vs 1 名门将；不自动终场；可重置 |

## 3. 无头整场模拟（`pnpm sim`）

命令：`pnpm sim`（默认 `halfMs=45000`、`seed=20260714`、2 半场、犯规开启）。

实际输出摘要：

```
seed=20260714 halfMs=45000 halves=2 fouls=true realMs≈366 simTicks=12781
stage=fullTime half=2 halfRemaining=0 totalClock=90.0s
score=[4, 3] winner=0 tactics=[standard, all_attack]
赤焰隼: shots=35 onTarget=27 passes=46 completed=27 tackles=6 won=4 intercepts=7 saves=12 skills=5 poss=29.6s
极光鲸: shots=40 onTarget=34 passes=55 completed=22 tackles=1 won=1 intercepts=7 saves=12 skills=1 poss=39.8s
event counts: kickoff 2, shot 75, hit 20, pass 101, passLost 52, save 24, passComplete 49, intercept 14, tactic 2, wall 11, skillCast 6, skillLaunch 6, tackle 7, halfEnd 1, post 1, fullTime 1
```

说明：这是单个确定性种子的结果，用于证明整场可完成、有进球/扑救/绝招/战术变化；不同种子结果不同（单测覆盖两种子）。整场无头模拟约 0.3–0.4s 完成 90 秒比赛。

## 4. 浏览器端到端验收（`pnpm test:e2e`）

命令：先启动 `pnpm dev`，再执行 `pnpm test:e2e`。
实际配置：URL `/?halfMs=30000&lowfx=1`，1600×900，Chromium headless shell + SwiftShader。
**结果：60 项检查全部通过，console.error / pageerror = 0，warning = 0。** 证据：`artifacts/e2e-results.json`、`artifacts/e2e-*.png`、`artifacts/e2e-report-export.json`。

### 4.1 检查分组（60 项）

1. **赛前部署（12 项）**：初始部署界面；默认 AI 对战赤焰隼 vs 极光鲸；双方各 5 张战卡；开始按钮可用；撤下已装入战卡 → 4/5 且按钮禁用；装入候补 → 5/5 且按钮可用；恢复默认首发；赛前切换阵型（铁壁阵）；赛前选择初始战术（高位压迫）；切换自由练习；自由练习对手仅 1 名守门员；切回 AI 对战。
2. **进入战台（7 项）**：WebGL 正常进入比赛；时钟推进；HUD 5 名我方球员；12 条基础指令按钮；8 条战术 + 均衡重置；3 套阵型；10 名球员球场标记。
3. **选人/镜头/指令（24 项）**：点击名单选中赤羽；战卡展示「日冕弧光」；指挥对象显示赤羽；切换追球转播镜头；12 条基础指令逐条点击后引擎收到意图（advance/retreat/left/right/sprint/slow/tackle/intercept/recover/keeper 等）；持球射门产生真实 shot；持球传球产生真实 pass；切换全队目标；王牌快捷按钮选中持有者。
4. **战术/阵型/绝招（8 项）**：高位压迫生效；恢复均衡；临场切铁壁阵；切回双锋破阵；不满足条件时绝招被明确拒绝并反馈原因；合法持球时手动释放产生 skillCast/skillLaunch；整场自然出现 AI 自主绝招出脚。
5. **暂停/中场/终场结算（13 项）**：暂停冻结时钟（Δ=0.00ms）；继续后恢复推进；上半场结束显示中场复盘面板；点击开始下半场进入第 2 半场；终场自动显示赛后结算报告；报告包含团队数据对比与球员表现表（≥10 行）；包含控球/传球成功率/射门/射正/抢断/拦截/绝招等统计；导出 JSON 战报（schema/seed/teams/summary 校验）；再来一场重置比分/时钟并重新开球；暂停菜单返回部署界面。
6. **自由练习（5 项）**：5 人 vs 1 名 AI 守门员；不计时、不自动终场；重置练习；结束训练进入训练结算；返回部署界面。
7. **控制台健康（1 项）**：无 console.error / pageerror。

### 4.2 本次 E2E 导出的战报摘要

`artifacts/e2e-report-export.json`（seed 20260714，mode exhibition，halfMs 30000，totalClock 60015.8ms）：

- 比分 **2 : 2**（赤焰隼 : 极光鲸）
- 射门/射正：17/15 vs 22/18
- 传球完成/尝试：13/30 vs 7/26（本场玩家频繁切换战术/阵型并下达指令，传球成功率偏低，见已知问题）
- 门将扑救：7 vs 6
- 绝招使用：2 vs 3
- 控球时间：25.1s vs 23.8s

### 4.3 验收夹具与低特效说明（诚实披露）

- E2E 在 headless SwiftShader 下运行，使用 `?lowfx=1` 关闭 Bloom 与实时阴影以接近实时推进；规则/物理/UI 逻辑不变。全特效截图（`artifacts/final-01..04.png`）由开发期同流程的全特效 headless 运行生成（临时探针脚本已清理，不随交付保留）。
- 为消除「等待自然球权」的不确定性，E2E 在测试射门/传球/绝招前调用 `window.__GGO__.debugGiveBall(playerId, {x,z,energy})`：仅把球布置给指定我方球员并暂挂其自主决策（`debugHold`），随后仍通过真实 DOM 点击按钮 → `issueCommand`/`castSkill` → 大脑 → 物理/事件。该夹具不绕过指令校验、不直接加分/改结果；正常对局不会调用。
- 12 条基础指令的 E2E 检查验证「引擎收到意图」，其真实运动/决策效果由单测（方向、速度、射门/传球事件、战术站位等）与整场模拟覆盖。
- 由于无头环境帧率波动，E2E 对瞬时死球拒绝、暂停恢复、中场/终场覆盖层使用轮询/重试；最终一次运行 60/60 通过。

## 5. 需求验收矩阵（对照需求书）

| 编号 | 验收点 | 状态 | 证据 |
|---|---|---|---|
| R1 | 3D 实时战术竞技、可玩整场 | ✅ 原型范围 | 3D 截图、E2E 完整比赛、`pnpm sim` |
| R2 | 微型机器人独立模型/非大型人形/比例/独立 AI/个性 | ✅（学习经验预留） | `RobotFactory.ts`、`brain.ts`、截图；`growthLog` 预留 |
| R3 | 战台 4×1.5×0.7m、5+5 插槽、入场通道、线标、球门、高科技感 | ✅ | `arena.ts`、`GGOView.buildArena`、`final-02/04` |
| R4 | 独立战箱身份/编号/状态/存储/激活；赛前插箱 | ✅ 基础（收集库后续） | `DeploymentScreen.ts` 6 选 5、5 槽；E2E 部署检查 |
| R5 | 战卡 11 类字段；数据管理核心 | ✅ 结构/展示/本场回写；跨场成长后续 | `types.ts`、`Hud.renderSelectedCard`、`renderPostMatchCardNote`、JSON 导出 |
| R6 | 12 条基础指令 | ✅ | 单测 + E2E 逐条点击 |
| R7 | 8 条战术指令 | ✅ | 单测参数/到期/站位；E2E 高位压迫/均衡；整场教练换战术 |
| R8 | 选人/球队→面板→接令→AI 理解→自主执行→环境变时调整 | ✅ | `issueCommand`→intent→`think`/`finalizeOutfieldIntent`；单测方向/速度/事件；E2E 反馈 |
| R9 | 多领队最多 5 席 | 🟡 架构预留 | `LEADER_SEATS`（仅 0 激活）；未做多人协同 UI |
| R10 | 球/队友/对手/战术感知 | ✅ | `BrainContext` |
| R11 | 状态机/行为树/效用 AI 可扩展，非随机移动 | ✅ | `think` 效用评分 + 显式 BrainMode；确定性测试 |
| R12 | 自主移动/跑位/传射/防守；四类个性 | ✅ | 整场模拟、单测、截图 |
| R13 | 阵型/站位/切换；攻防阵型/编辑 | ✅ 基础 3 套+赛中切换；编辑/双阵型后续 | `formations.ts`、`formation.ts`、单测、E2E |
| R14 | 战阵条件判定与加成 | ⛔ 预留 | HUD 明确标注「预留」；无虚假按钮 |
| R15 | 绝招数据/条件/能量/冷却/效果/动作/球运动/特效/音效；团队配合重点 | ✅ 一项特殊射门机制（两队各一实例）；其余类型/团队绝招后续 | `skills.ts`、`skill.ts`、`launchSkill`、单测、`final-05-skill.png` |
| R16 | 成长：等级/属性/经验/技能成长/记录/战卡更新 | 🟡 字段预留 + 本场数据回写；跨场成长后续 | `growthRate/growthLog/lastMatch`；未做升级曲线/持久化 |
| R17 | 选球队→选球员→配战箱→阵型战术→入台→开赛→指挥→AI→事件→结算 | ✅ | E2E 全流程；`DeploymentScreen`、`Hud` |
| R18 | 控球/传球/成功率/射门/射正/进球/抢断/拦截/表现/绝招次数 | ✅ | `summary()`、报告截图、JSON 导出、单测守恒 |
| R19 | 一期自由练习 + AI 对战；后续赛事/养成/管理/在线 | ✅ AI 对战 + 自由练习（5v1 训练）；其余后续 | E2E 两模式；`mode='practice'` |
| R20 | 推荐 Unity6/C#/URP 等模块化 | 🟡 模块化对齐，技术栈为 TypeScript/Three.js 原型 | 本文件 §1、ARCHITECTURE §10 迁移映射 |
| R21 | 第一阶段 Demo 清单 | ✅ 全部可运行验证 | 见 §6 逐项 |
| R22 | 一次一模块实跑；每阶段交付源码/架构/数据/场景/操作/测试/已知问题 | ✅ | 源码 + 本 docs 全套 + 测试记录 |

## 6. §11 第一阶段清单逐项核对

| 清单项 | 状态 | 证据 |
|---|---|---|
| 完整微缩足球战台 | ✅ | `final-02-match-tactical.png`、`final-04-follow.png` |
| 两支 AI 足球队 | ✅ | 赤焰隼/极光鲸，整场模拟与 E2E |
| 每队 5 名 GGO 球员 | ✅ | 部署 5 槽、HUD 5 行、场上 10 个模型 |
| 每名球员不同属性 | ✅ | 12 张战卡属性/个性各异；配置单测 |
| 球员自主 AI | ✅ | 无头整场 4:3、52+ 射门、24 扑救、6 绝招；E2E 自然绝招 |
| 指令面板指挥 | ✅ | 12 基础 + 8 战术 + 阵型 + 绝招按钮；E2E 逐项 |
| 移动/传球/射门/抢断/守门 | ✅ | 单测方向/速度/传射事件；整场抢断/扑救；E2E 指令 |
| 自动合理站位 | ✅ | `computeStation`/`supportSpot`/`stationFor`；战术站位单测；截图 |
| 基础阵型 | ✅ | 3 套阵型、赛前/赛中切换；单测/E2E |
| 一项特殊射门绝招 | ✅ | 日冕弧光/极光弯刀（同一机制两实例）；真实弧线物理、能量/冷却/条件/扑救/中柱；单测/E2E/截图 |
| 正常判断进球 | ✅ | 门线/门框/门柱/横梁/球网物理单测；整场进球事件 |
| 完成一场完整比赛 | ✅ | 2 半场→中场→终场；E2E 完整流程；无头整场 |
| 比赛计时与比分显示 | ✅ | 记分牌/倒计时/半场标签；E2E 时钟冻结/恢复/推进 |

## 7. 证据文件

| 文件 | 内容 |
|---|---|
| `artifacts/final-01-setup.png` | 全特效赛前部署界面 |
| `artifacts/final-02-match-tactical.png` | 全特效比赛战术俯瞰 |
| `artifacts/final-03-selected.png` | 全特效选中赤羽战卡 |
| `artifacts/final-04-follow.png` | 全特效追球转播镜头 |
| `artifacts/final-05-skill.png` | 绝招出脚 VFX/反馈（lowfx E2E） |
| `artifacts/final-06-halftime.png` | 中场复盘面板 |
| `artifacts/final-07-report.png` | 赛后结算报告（全部 10 名球员） |
| `artifacts/final-08-practice.png` | 自由练习 5v1 |
| `artifacts/e2e-results.json` | 60 项 E2E 检查结果、控制台错误/警告计数 |
| `artifacts/e2e-report-export.json` | 实际导出的 JSON 战报 |
| `artifacts/e2e-*.png` | E2E 各阶段截图（低特效模式） |

## 8. 复现步骤

```powershell
pnpm install
pnpm test
pnpm build
pnpm sim
# 终端 A
pnpm dev
# 终端 B
pnpm test:e2e
```

若 E2E 因机器性能出现偶发超时，可设置 `GGO_HALF_MS=30000`（默认）或更长等待；E2E 已内置对瞬时死球、暂停恢复、中场/终场覆盖层的轮询与重试。
