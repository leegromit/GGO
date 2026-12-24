# Unity 版交付总览 · GGO 超智能足球（第一阶段）

> **V0.4.1.1 比赛 AI 与攻防机制专项优化 + 姓名牌回归修复（2026-12-23）**：在 V0.3.4（多球队/节奏/固定号码）基础上，新增短传/直塞/长传类型与类型化提前量/误差/评分；接球者按类型迎球、接球后快速再决策；射门按门将反侧/远角选择目标并计入封堵/移动误差；门将扩大基础覆盖/出击扑救线并按高度选择扑救；防守 AI 接入防守风格/阵型纪律/反击倾向、危险球员盯防、禁区保护、失败后回位；四队 AI 风格多轮调参；新增 36 场四队多随机种子矩阵。**姓名牌修复**：`UpdateNameplates` 改为检查覆盖层实际激活状态，`RestartMatch` 补全球队/模式配置，新增 `-namedemo` 8/8。核心测试 **193/193**、自动演示 **15/15（2:0）**、补充演示 **14/14**、操控演示 **9/9（抢断成功）**、多球队演示 **8/8**、姓名牌演示 **8/8**。详见 [UNITY_V041_AI_AUDIT.md](UNITY_V041_AI_AUDIT.md)、[UNITY_V041_AI_OPTIMIZATION.md](UNITY_V041_AI_OPTIMIZATION.md)。以下 V0.2.1 记录保留为历史。

> 依据《超智能足球》GGO 角色、球员及技能完整设定文档 + 用户补充资料，在已安装的 Unity 中实现的第一阶段可运行 3D 游戏。
> 本次更新已补全战盾/眼镜蛇/野马/滑翔资料，按建议参数实现滑浪移动、鲤鱼直体全旋、熔岩封阻、铁甲流星锤、神盾，并加入杨聪信心机制、失明惩罚、对手主教练 AI、战中换人、等级属性成长/技能成长/战卡历史/战箱库、自由练习 5v1。
> 主工程：`D:\DHS\football\UnityProject`；可执行文件：`D:\DHS\football\UnityProject\Build\GGOArena.exe`。

![Unity 实机 · 赤足队 vs 柏亚斯队](artifacts/unity-final-02-match-tactical.png)

## 1. 环境与交付形态

| 项 | 实际值 |
|---|---|
| Unity Editor | **Unity 2022.3.62f3c1**（安装于 `E:\Program Files\Unity\Hub\2022.3.62f3c1\Editor\Unity.exe`；本机安装的是 2022.3 LTS，不是 Unity 6） |
| 构建模块 | Windows Standalone Support（x64） |
| 语言 | C#（Unity 2022.3 支持版本） |
| 渲染 | Unity 内置前向渲染管线（Standard shader、实时方向光阴影、点光源、程序化材质/粒子/TrailRenderer）。说明：曾尝试脚本生成 URP 14 RendererData，但其内部 ShaderResources/PostProcessData 无法由脚本可靠初始化，会导致默认 Renderer 缺失；为保证可运行性改用内置管线，详见 `UNITY_KNOWN_ISSUES.md`。 |
| UI | 运行时程序化 uGUI（Canvas + CanvasScaler 1600×900 + 动态 OS 中文字体 Microsoft YaHei UI） |
| 场景 | `Assets/Scenes/GGOArena.unity`（单入口 `GGOApp`，运行时构建战台/机器人/UI） |
| 配置 | ScriptableObject 资产：`Assets/Config/Generated/*.asset`（12 战卡 / 37 技能 / 6 领队 / 4 阵型 / 9 战阵 / 2 球队）；总库 `Assets/Resources/GGOConfigDatabase.asset` |
| 可执行文件 | `UnityProject/Build/GGOArena.exe`（约 70.8 MB，构建 0 errors） |
| 测试 | Unity 批处理自研断言运行器（非 Unity Test Framework 包）：核心测试 **159 项**（原有 117 项 + 9 项场地配置检查 + 33 项 V0.2 控制测试）；构建版自动演示 **15 项**；补充资料/新机制实机演示 **13 项** |

## 2. 如何运行

### 2.1 直接玩构建版

双击 `D:\DHS\football\UnityProject\Build\GGOArena.exe`。默认 1600×900 窗口；需要独立显卡/可用 D3D11（本机实测 NVIDIA GeForce RTX 2060 SUPER，Direct3D 11）。

### 2.2 在 Unity Editor 中打开

用 Unity 2022.3.62f3c1 打开 `D:\DHS\football\UnityProject`，打开 `Assets/Scenes/GGOArena.unity`，点击 Play。首次打开会导入 Library（已生成）。

### 2.3 命令行重建/测试

```powershell
$unity = 'E:\Program Files\Unity\Hub\2022.3.62f3c1\Editor\Unity.exe'
$proj  = 'D:\DHS\football\UnityProject'

# 重新生成原作配置资产 + 场景（一般不需要，除非修改了 Seeder）
& $unity -batchmode -nographics -quit -projectPath $proj -executeMethod GGO.EditorTools.GGOProjectBuilder.BuildAll -logFile artifacts\unity-buildall.log

# 核心测试（69 项）
& $unity -batchmode -nographics -quit -projectPath $proj -executeMethod GGO.EditorTools.GGOCoreTestRunner.RunCoreTests -logFile artifacts\unity-tests.log

# 构建 Windows x64
& $unity -batchmode -nographics -quit -projectPath $proj -executeMethod GGO.EditorTools.GGOProjectBuilder.BuildWindows -logFile artifacts\unity-buildwin.log

# 构建版自动演示（真实 D3D11 渲染 + 截图 + 导出战报；约 50 秒）
& "$proj\Build\GGOArena.exe" -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -autodemo -capture -half=30 -logFile artifacts\unity-player-demo.log
```

## 3. 游戏流程（全部可实际操作）

1. **选择领队**：高迅（强攻/临场奇招/逆境反击，兼容潜龙）、简·奥尼（防守/稳定/冷静，兼容核能、影眼）、花王（高速进攻/冒险/机会主义，兼容流星）、肥宝（稳健/后防部署，兼容铁甲）、猫猫（组织/支援/能源管理，兼容疾电）、**杨聪**（战盾控制者，独立「领队信心」机制：信心影响战盾判断稳定性、普通扑救与神盾成功率）。领队影响 AI 倾向、耳机指令效果与人机合一同步。
2. **配置球员**：赤足队 7 张战卡（六名核心 + 后期加入的战盾，战盾现可正常选用）。点击战卡查看身份、位置、代数、类型、控制者、个性、19 项属性、原作绝招、成长信息与资料状态；点击「装入战箱 / 从战箱卸下」完成 6 选 5（必须含 1 名门将）。默认首发：影眼、铁甲、核能、流星、潜龙；疾电、战盾为候补，可替换首发。战盾显示固定 12 号；眼镜蛇号码显示「6」并标注待核实。
3. **将战箱插入战台**：5 个战箱插槽（BOX 1–5）与球员实体一一对应；右侧 3D 战台实景预览实时显示战箱插入台边插槽、掌上机器人按阵型落位。点击「插入战箱完成 · 进入战台」开赛。
4. **配置阵型**：赤足·菱形 1-2-1、赤足·双翼 1-1-2、赤足·稳守 2-1-1；外场按位置适配 + 属性最佳适配自动落位（枚举 5! 种分配）。
5. **开始比赛**：3D 战台 4.0×1.5×0.70m，双方各 5 名掌上微型机器人（约 0.21m 高），真实足球物理、计时、比分、进球判定、中场/终场。部署界面可选择「自由练习 · 5v1 训练」：赤足队 5 人 vs 1 名 AI 陪练门将，不计时、不自动终场，可重置练习/结束训练进入训练结算。
6. **耳机指令**：底部「耳机指令」面板 12 条基础指令（前进/后退/左移/右移/加速/减速/传球/射门/抢断/拦截/回防/守门）+ 右侧 8 条战术（全面进攻/稳守反击/高位压迫/快速传递/边路突破/中路渗透/集中防守/全员压上）+ 均衡重置；支持热键与点击，顶部显示「◉ 耳机：领队…」，战报流显示耳机回执与 AI 理解文本。
7. **球员自主 AI**：每名球员独立 `GGOBrain` 档案（强攻/组织/边路突破/防守/极速自由人/观察反应门将等），根据场上局势、个性、领队、战术、战阵、人机合一自行决策移动/传球/射门/盘带/抢断/拦截/扑救。
8. **专属绝招**：选中球员（点击左侧名单/场上机器人或按 T 选潜龙）→ 底部「释放绝招（R）」或「换绝招」选择；不满足条件时明确提示原因（未持球/能量不足/冷却/射程/角度/领队不匹配/同步率不足/组合缺员或过远/神盾需对方射门或高速来球等）。新增/更新：滑浪移动、鲤鱼直体全旋、熔岩封阻、铁甲流星锤、神盾、逆转传球、眼镜蛇盘球、魔蛇射球。
9. **组合绝招**：必须校验全部参与者同时在场、彼此靠近且各自能量/冷却满足；缺员或过远会点名拒绝。
10. **人机合一**：独立同步率/压力/斗志系统；领队兼容 + 同步率阈值 + 逆境/关键阶段条件；潜龙熔岩封阻/真空零点射球、核能强化版、影眼魅影扑救、铁甲流星锤。
11. **战阵**：9 套赤足队原作战阵按站位/距离/球权/控球条件自动触发，效果为真实参数（传球精度/球速、射门力量/精度、无球跑动、拦截半径、抢断成功率、门将反应、对手射门精度压制、边路跑动/传中、能量恢复等），条件失效或到期自动解除。AI 会主动向战阵站位靠拢并轮换优先战阵，实战中可触发炮台三攻阵、三角突击、捕鸟行动等多套战阵。
12. **结算与成长**：中场复盘面板 → 下半场 → 全场结算报告（团队数据对比、10 名球员表现表、评分、XP/等级、MVP、链路核验计数）；可导出 JSON 战报；战卡等级/XP/成长记录回写并保存到 `Application.persistentDataPath/ggo_growth.json`；升级时 19 项属性按成长率提升；技能按使用次数累计经验/等级；战卡记录比赛历史；部署界面「战箱库 / 战卡历史」可查看全部战卡的战箱编号、绑定状态、成长/技能成长/历史；「再来一场」「返回部署界面」。
13. **对手主教练 AI**：柏亚斯主教练每 7 秒根据比分、剩余时间、控球、传球成功率调整战术（高位压迫/全面进攻/全员压上/集中防守/稳守反击/中路渗透等），写入事件与战报流。
14. **战中换人**：比赛中点击右下「换人调整」，选择场上球员与替补席球员确认换人；门将只能与门将互换，保持阵型槽位，战箱绑定同步更新。

## 4. 操作速查

| 操作 | 方式 |
|---|---|
| 选人 | 点击左侧名单行 / 点击场上己方机器人 / `T` 选潜龙 / `Tab` 或 `Q` 轮换 / 「全队」按钮 |
| 12 基础指令 | 点击底部指令坞，或 `W` 前进、`S` 后退、`A` 左移、`D` 右移、`Shift` 加速、`C` 减速、`F` 传球、`G` 射门、`V` 抢断、`B` 拦截、`H` 回防、`J` 守门 |
| 8 战术 + 均衡 | 点击右侧战术按钮，或 `1`–`8`、`0` |
| 阵型切换 | 点击右侧阵型按钮，或 `Z` 轮换 |
| 绝招 | 选中球员后点击「释放绝招（R）」/ 按 `R`；「换绝招 ▸」切换该球员的已实现绝招 |
| 镜头 | 右上角「战术俯瞰 / 追球转播 / 场边直拍」；战术/场边镜头下按住鼠标左键拖动环绕 |
| 音效 | 右上角「♪ 开/关」或 `M` |
| 暂停 | 右上角 `Ⅱ` 或 `Esc`；暂停面板可继续/重置本场/返回部署 |
| 中场/终场 | 中场面板「开始下半场」（`Space`/`Enter`）；终场报告「导出 JSON 战报」「返回部署界面」「再来一场（Enter）」 |

## 5. 原作角色与技能配置（第一阶段）

### 5.1 赤足队六名核心 + 战盾

| 球员 | 号码/位置/代数/类型/控制者 | 独立 AI 档案 | 原作绝招（全部来自设定文档） |
|---|---|---|---|
| 潜龙 Myth | #11 CF / 第七代 / 强攻型 / 高迅 | 强攻型：主动寻找射门、爆发突破、逆境潜能（落后/关键阶段加成） | 火焰射球、变速盘球、烈焰射球、倒挂火焰射球、亚音速盘球、滑浪移动、倒挂烈焰射球、熔岩封阻（人机合一）、真空零点射球（人机合一） |
| 核能 Dynamo | #10 DMF / 赤足队队长 / 攻守兼备 / 简·奥尼 | 组织型队长：连接前后场、拦截、团队协调、安全出球 | 全方位拦截、全方位盘球、全方位漂移拦截、全方位传球、全方位射球、全方位盘球（人机合一强化版）、全方位射球（人机合一强化版）；组合：引力全方位军舰铲球（+流星+铁甲） |
| 流星 Satellite | #7 WF / 强攻型 / 花王 | 边路突破型：高速盘带、边路空间、复杂动作摆脱 | 引力盘球、卫星盘球、流星轨迹；组合：双子星射球（+疾电）、引力战车铲球（+铁甲）、引力军舰铲球（+铁甲）、引力全方位军舰铲球（+核能+铁甲）、二极疾走（+疾电）、铁甲流星锤（+铁甲，人机合一） |
| 铁甲 Titan | #4 CB / 防守型 / 肥宝 | 防守型：保护禁区、卡位、抢断拦截、不轻易离开后防 | 战车铲球、军舰铲球；组合：引力战车铲球、引力军舰铲球、引力全方位军舰铲球、铁甲流星锤 |
| 疾电 Swift | #18 SW / 第五代→升级 6.2 代 / 攻守兼备 / 猫猫 | 极速自由人：高速移动、特殊角度射门、能源管理、与流星组合 | 零角度射球、极速疾走、疾风假身、鲤鱼直体全旋；组合：双子星射球、二极疾走 |
| 影眼 Shadow | #1 GK / 防守型 / 简·奥尼 | 观察反应型门将：判断射门方向、弹跳扑救、残影扑救 | 残影扑救（失明恢复 180 秒副作用）、魅影扑救（人机合一） |
| 战盾 Shield（神盾队→赤足队，后期加入） | 固定 12 号 / GK / 防守型 / 控制者杨聪 | 防御屏障型门将：扩大覆盖面积、改变来球轨迹；杨聪信心影响判断稳定性与神盾成功率 | 神盾（三档判定：完美/普通/失败；起跳0.8m/展开150°/覆盖1.0m/轨迹改变75%）、逆转传球（守门员特殊长传反击）；不配置克隆版黑暗神盾 |

### 5.2 对手：柏亚斯队（第一部其他球队）

领队简·奥尼 / 艾姆，曾 38 场连胜。阵容：影眼 GK（残影扑救）、野马 DF（5号，力量型后卫）、滑翔 DF（4号，移动补位型后卫）、核能 DMF（全方位拦截、全方位盘球）、眼镜蛇 WF（队长/进攻型，眼镜蛇盘球、魔蛇射球；号码 固定6号）。野马/滑翔目前没有可靠资料确认专属绝招，不配置未经证实的技能。

### 5.3 技能实现状态

- 共 **37 条**技能配置，全部名称来自设定文档或用户补充资料；每条标注 `sourceStatus`、`sourceAccuracy`、`implementationStatus`、`isOriginalSkill=true`、`parametersAreOfficial=false`（游戏设计参数不是官方动画数据）。
- 六名核心 + 战盾（神盾/逆转传球）+ 眼镜蛇（眼镜蛇盘球/魔蛇射球）+ 柏亚斯已知技能均为 `Implemented`，有真实比赛效果参数；熔岩封阻、铁甲流星锤标注 `EffectPendingVerification`（仍可释放并产生真实效果，但完整判定范围/最终效果以动画核对为准，参数为游戏设计建议非官方）。
- 真实效果类型：射门（球速/力量/抬升/弧线/精度/门将反应压制/门将识破概率）、传球（球速/精度/弧线）、盘带（速度倍率/抗抢断/控球半径/环绕/假身无敌）、防守（铲球范围/成功率/击退/拦截半径/自动拦截）、守门（扑救范围/成功率/残影/失明恢复）、封阻（熔岩护体/封堵半径/抗抢断）、组合（参与者校验+合击效果）、人机合一（同步率/领队/逆境条件+效果）。

## 6. 实测结果（2026-12-22）

| 验证 | 结果 |
|---|---|
| Unity 批处理核心测试 | **185 / 185 通过**（配置契约、四名球员补全、五项重点绝招参数、真实技能效果、组合参与校验、人机合一、战阵条件、整场 2×30s、统计守恒、成长回写、确定性、AI 个性、对手主教练 AI、战中换人、自由练习 5v1、失明惩罚、等级属性成长/技能成长/战卡历史） |
| Windows x64 构建 | **Succeeded**，0 errors，约 70.8 MB |
| 构建版自动演示（真实 D3D11，1600×900，2×30s） | **15 / 15 项检查通过**：部署 6 选 5 禁用/启用、换疾电、开赛、选潜龙、耳机战术高位压迫、耳机指令前进、手动火焰射球、双子星射球（流星+疾电）、真空零点射球（高迅+潜龙，同步 100）、中场、终场、链路事件、导出战报 |
| 自动演示整场数据（seed 20260714） | 比分 **3 : 1**；射门 11/7、射正 11/4、传球尝试 25/23、成功 12/9、扑救 1/1、绝招 17/7、组合 2/0、人机合一 1/0、战阵触发 4 次（捕鸟行动 ×2、三角突击 ×2）、进球事件 4、耳机指令 1、绝招起手 24 / 出脚 8 |
| 补充资料/新机制实机演示（`-featuredemo -capture`） | **14 / 14 项检查通过**：杨聪可选、战箱库、战盾首发配置、杨聪信心机制、神盾（本次三档结算为 save 成功，信心 50→52.9）、逆转传球、战中换人、眼镜蛇盘球、魔蛇射球、自由练习 5v1、重置练习、结束训练结算、演示完成；15 张截图（含追球/场边镜头） |
| 导出战报 | `artifacts/unity-match-report.json`（schema `ggo.unity-match-report/1.0`，含领队、阵型、比分、团队统计、10 名球员统计/评分/XP/等级/成长/技能列表/技能成长/比赛历史/19 项属性快照、战阵触发、关键事件） |
| 实机截图 | `artifacts/unity-shots/`（18 张）、`artifacts/unity-feature-shots/`（13 张）、`artifacts/unity-final-*.png`（8 张精选）、`artifacts/unity-feature-*.png`（10 张精选） |

> 自动演示使用与核心测试相同的测试夹具 `DebugGiveBall` / `DebugHoldAll` 来稳定布置持球、位置与能量（例如让流星+疾电靠近释放双子星射球、让潜龙在末段释放真空零点射球）；所有技能/组合/人机合一/战阵仍走真实资格校验与真实物理/判定，正常玩家对局不使用夹具。详见 `UNITY_TEST_CASES.md`。

## 7. 截图

![赛前部署 · 领队/战卡/战箱/阵型/3D 预览](artifacts/unity-final-01-setup.png)
![比赛 · 战术俯瞰与耳机指令 HUD](artifacts/unity-final-02-match-tactical.png)
![潜龙 · 火焰射球（真实球速/火焰尾迹/门将识破）](artifacts/unity-final-03-fire-shot.png)
![流星+疾电 · 双子星射球（组合参与者校验）](artifacts/unity-final-04-combo-twin-star.png)
![高迅+潜龙 · 真空零点射球（人机合一）](artifacts/unity-final-05-human-machine-vacuum.png)
![终场结算报告 · 统计/评分/成长回写](artifacts/unity-final-07-report.png)

### 补充资料与新机制实机截图

![杨聪领队 + 战盾首发配置](artifacts/unity-feature-01-setup-yangcong.png)
![战箱库 / 战卡历史](artifacts/unity-feature-02-box-library.png)
![战盾 · 神盾（杨聪信心 50/100，覆盖半径 1.0m）](artifacts/unity-feature-04-shield-cast.png)
![战中换人面板](artifacts/unity-feature-07-sub-overlay.png)
![自由练习 5v1（赤足队 5 人 vs AI 陪练门将）](artifacts/unity-feature-09-practice-5v1.png)

## 8. 文档索引

- [UNITY_ARCHITECTURE.md](UNITY_ARCHITECTURE.md)：Unity 工程结构、模块、数据流、AI/技能/组合/人机合一/战阵/成长设计。
- [UNITY_REQUIREMENTS_TRACE.md](UNITY_REQUIREMENTS_TRACE.md)：14 条原则逐条核验、第一阶段清单、设定文档章节对照、待核实项。
- [UNITY_TEST_CASES.md](UNITY_TEST_CASES.md)：69 项核心测试与 15 项构建版自动演示的实测记录、复现命令、证据。
- [UNITY_KNOWN_ISSUES.md](UNITY_KNOWN_ISSUES.md)：已知问题、平衡观察、范围边界、下一阶段建议。

## 第二阶段：球场尺寸与球员比例重构（本次更新）

- 统一配置：`Assets/Scripts/Config/GGOArenaConfig.cs` + `Assets/Resources/GGOArenaConfig.asset`。
- 新尺寸：草皮 8.0×5.0m（1.6:1）、台体 8.80×5.80m、机器人高 0.30m/宽 0.21m、足球直径 0.11m、球门 1.40×0.50m、边界缓冲区 0.35m。
- 场景/引擎/AI/技能空间参数/摄像机统一读取配置；时间/能量/冷却等固定参数不变；技能射程/封阻/神盾覆盖/组合范围×2.0，局部半径×1.6，门将范围×2.0（游戏设计建议，非官方）。
- 核心测试 **126/126 通过**（原有 117 项 + 9 项场地配置检查）；自动演示 **15/15**（5:0）；补充演示 **14/14**；Windows 构建 0 errors。
- 详细审计、修改文件清单、参数与验收对照见 [UNITY_PHASE2_ARENA_REFACTOR.md](UNITY_PHASE2_ARENA_REFACTOR.md)。

修改前（旧 4.0×1.5m 台体）：

![修改前 · 战术俯瞰](artifacts/unity-phase2-before-tactical.png)

修改后（8.0×5.0m 草皮 / 8.8×5.8m 台体）：

![修改后 · 战术俯瞰](artifacts/unity-phase2-after-tactical.png)
![修改后 · 追球转播](artifacts/unity-phase2-follow.png)
![修改后 · 场边直拍](artifacts/unity-phase2-side.png)
## V0.2：智能教练与实时竞技（本次更新）

- **球门位置修正**：球门位于底线 ±4.0m（不是围挡 ±4.35m）；球网后沿 ±4.30m、门深 0.30m；门将槽/门将线移到球门线前；引擎进球判定/门将/射门目标/技能/AI 全部同步。
- **统一控制权**：`GGOControlState`（AIControlled / PlayerControlled / CommandControlled / Disabled）；`GGOMatchEngine.TakeControl/ReleaseControl/SetPlayerMove/PlayerPass/PlayerShoot/PlayerTackle/PlayerIntercept/PlayerDribble/RecommendSwitchId` 统一入口。
- **实时操作**：WASD 移动、Shift 加速、空格盘带/防守变向、F 传球、G 按住蓄力射门、V 抢断、B 拦截、R 绝招、E 接管/释放、Tab 智能切换、Q 手动切换、C 镜头跟随开关；全部走现有物理/传球/射门/抢断/技能判定，不直接改 Transform、不绕过资格校验。
- **AI 协同**：接管持球时队友主动接应/前插/拉边；个人指令（前插/回防/接应/拉边/盯防/压迫持球人/原地保持位置）由 AI 执行（CommandControlled）；8 战术继续生效。
- **HUD/镜头**：选中卡显示实时接管/AI 状态与操作提示；右侧新增接管/释放、个人指令、镜头跟随按钮；追球转播跟随接管球员并钳制范围。
- **补充修复**：场上每名球员头顶显示中文姓名牌（号码+姓名、颜色区分、扎堆避让、被面板遮挡自动隐藏）；`E`/「接管(E)」未预选时自动接管持球者/最近球员，进球/死球停表期间也可接管并保留到重新开球；WASD 改为按当前镜头方向投影到球场（战术俯瞰 W=屏幕上方 -z、D=屏幕右方 +x），F/G 方向同步；修复自由练习重置后姓名牌被旧 reportRoot 引用隐藏的问题；修复部署预览 PreviewRobot 残留导致赤足队场上多出静止球员；场地再放大到 10.0×6.25m、机器人缩小到高 0.24m/宽 0.18m、足球直径 0.10m，AI/技能/摄像机同步缩放。
- **实测**：核心测试 **185/185**（原有 117 项全部回归 + 9 项场地配置 + 33 项 V0.2 控制测试）；自动演示 **15/15**（5:2）；补充演示 **14/14**；实时操控演示 **9/9**（真实比赛状态，8 张截图；本次抢断未成功但产生真实动作/僵直/冷却）；Windows 构建 0 errors。
- 详细设计、输入映射、测试与已知问题见 [UNITY_V02_CONTROL.md](UNITY_V02_CONTROL.md)。

![球门位于底线（±4.0m）](artifacts/unity-v02-goal-baseline.png)
![实时接管 HUD](artifacts/unity-v02-control-takeover.png)
![实时传球](artifacts/unity-v02-control-pass.png)
![实时射门](artifacts/unity-v02-control-shoot.png)
![追球镜头跟随接管球员](artifacts/unity-v02-control-follow.png)
