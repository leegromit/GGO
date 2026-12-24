# V0.7.4 阶段4 第二批可核实技能效果实现与验证报告

> 状态：候选实现。技能名/归属为原作明确；新增数值（角度/加成/时长等）均为**游戏设计建议，非官方**（`parametersAreOfficial=false`），动作表现仍待原动画逐帧核对。

## 1. 本轮完成（剩余 11 → 5 项待核实）
### 1.1 极地急转（`polar_rapid_turn`，森巴·钢铁）→ Implemented
- 新增 `GGOSkillDef.sharpCutDegrees=120`。
- `GGOSkillSystem.Activate`（Dribble 分支）：持球者在高速带球时，按其速度方向向左右各偏 120° 生成两个候选方向，选择“未来 0.35m 处离最近对手更远”的空当侧，**真实改写速度矢量**（保留 ≥ maxSpeed×0.55 的速度，上限×1.25），写入 `rapidTurn` 事件；同时沿用原盘带效果：1.8s 内速度×1.25、抗抢断 0.25、转向能力 +95（`IntegratePlayer` 中 turnRate ×1.95）。
- 验证（核心）：钢铁持球 vel=(1.2,0)、技能 → 实际速度=(-0.750,-1.299)，偏转 120°，speedMult=1.25；持续结束后 `activeDribble` 清空、加速失效（clock 2050ms > dribbleUntil 1880ms 等）。
- 局限：当前只做“瞬间转向+短时盘带增强”，没有专属动画/残影，也不含“被抢断后自动急转回追”。

### 1.2 全弯月扫堂（`full_crescent_sweep`，三狮·狮吼/穿云箭）→ Implemented
### 1.3 弯月扫堂腿（`crescent_sweep_kick`，三狮·穿云箭/城堡）→ Implemented
- 这两个防守技能原来已设置 `tackleRangeBonus/tackleSuccessBonus/interceptRadiusBonus/autoIntercept`，但引擎只有**已读未用**的字段（`autoIntercept` 仅存储、拦截半径没有进入来球判定、自动抢断无频次增强）。本轮把它们接进真实判定：
  - `GGOMatchEngine.ResolveBallInteractions` 来球触及半径：`BallTouchRadius(+门将加成/战阵) + ActiveInterceptReachBonus(p)`，其中 `ActiveInterceptReachBonus = p.interceptRadiusBonus + 技能.defenseReachMeters`（新增字段 0.08m / 0.05m）。
  - 拦截传球接球概率 `AutoInterceptCatchChance(p,speed,arrInt)`：在旧公式上仅当 `activeDefense != null && autoIntercept` 时叠加 `defenseInterceptCatchBonus ×(0.6+0.4×interception/100)`（全弯月 0.08 / 扫堂腿 0.05），并将该状态下的上限由 0.32 提到 0.55；未发招时与旧版逐项相同。
  - 无球贴身自动抢断概率 `AutoTackleAttemptChance(o)`：仅在 `autoIntercept` 防守技能激活时乘以 `1 + defenseAutoTackleSeconds`（全弯月 ×1.6，扫堂腿 ×1.4）。
  - 防守成功后扫出的球速 `DeflectBall`：仅当激活技能带 `knockback>0` 时加 `knockback × SkillKnockbackScale ×0.5`（全弯月 0.2 → +0.165 m/s）。
  - 技能发动瞬间的 `ExecuteSkillTackle` 距离范围额外加 `defenseReachMeters`（贴合“可延伸触及”）。
- 验证（核心，`lions_chuanyunjian` 真实 CastSkill，同引擎前后对照）：
  - 全弯月扫堂：cast ok；触及半径 0→0.240m；自动抢断概率 0.07345→0.11752（×1.60）；拦截接球概率 0.232→0.309；`tackleRangeBonus +0.192`、`tackleSuccessBonus +0.300`、`autoIntercept=true`。
  - 弯月扫堂腿：cast ok；触及半径 0→0.146m；自动抢断概率 0.07345→0.10283（×1.40）；拦截接球概率 0.232→0.280；`tackleRangeBonus +0.160`、`tackleSuccessBonus +0.250`。

### 1.4 狙击轨迹（`sniper_trajectory`，军狼·司令）→ Implemented
- 新增 `GGOSkillDef.sniperTrajectory=true, sniperAccuracyBonus=16, sniperRouteSeconds=3.0`；`GGOPlayerRuntime.sniperAccuracyUntil/sniperAccuracyBonus`。
- `GGOSkillSystem.Activate` Pass 分支：除原有高精度传球（`passSpeedBonus/passAccuracyBonus`）外，为同队全部在场队友标记辅助 3.0s（精度 +16），写 `sniperTrajectory` 事件（含受辅助人数）。
- `GGOMatchEngine.ExecuteShot`：误差项 σ 减去 `sniperAccuracyBonus × 0.004`（与技能精度同量纲），受辅助起脚写 `sniperAssist` 事件；`Skills.Update` 到期清除加成；开球重置清除。
- 验证（核心）：4 名队友获得 +16 / 约 3.0s；受辅助的导弹真实起脚写 `sniperAssist`，未受辅助的对照组无该事件（同种子同起脚）；更快瞄准：受辅助首脚 vel 方向 (−0.011) vs 对照 (−0.086)，横向误差更小；3.2s 后到期加成为 0。

### 1.5 熔岩封阻（`lava_block`）、铁甲流星锤（`titan_meteor_hammer`）→ 状态核验升级为 Implemented
- 两者此前已具真实消费链，仅因历史标注未列入自动/UI 可用列表：
  - 熔岩封阻：`Activate`（Block）→ `blockActiveAt` 前摇 0.5s → `TryBlockShots` 对进入 `blockRadius=1.2m×空间缩放` 的对方射门掷 `blockSuccessChance`（0.7 + 同步加成 ≤0.2）→ 成功真实改变球速方向、写 `block` 事件并给 `counterBoostUntil=+4s` 反击窗口；失败写 `blockFail` 并消耗。核心测试以真实出脚+判定循环验证，成功/失败二分支均有事件；成功路径的 `counterBoostUntil > ClockMs` 已验证。
  - 铁甲流星锤：`CheckEligibility` 校验花王/肥宝领队、流星与铁甲同队在场、彼此靠近 ≤2.5m×空间缩放、同步率 ≥85、双方能量 ≥35 且冷却结束；`Activate` 进入 0.6s 前摇（双方动作硬直、双方扣能量/冷却）；`ExecutePending` 成功真实出脚（`ActiveShot.combo/skillId/power≥1.8`、同步率被消耗）；蓄力期间丢球→`skillFail`+双方失衡硬直。
- 升级后：`SkillsForPlayer("chizu_myth")` 9 项含 `lava_block`；`SkillsForPlayer("chizu_satellite")` 9 项含 `titan_meteor_hammer`；AI 可在资格满足时选用。

## 2. 未实现（保持 `EffectPendingVerification`，不虚报）
剩余 **5 项**：
- 剑道连击波（二刀流，飞鸟·隼）——连击多段射门波编排待核实；
- 火狮爪阵（多哈哥·电极/青石/汉雷）——三人高空组合射门编排待核实；
- 三人蜂群迭影射球（大黄蜂·冲锋/冷锋/破锋）——连续跑位/多点传球/终结编排待核实；
- 复制术（修罗门·复刻）、复刻术（飞轮·复刻）——观察并学习/复制对手技能的机制未完整实现（当前为技术模仿盘带近似）。

## 3. 验证汇总（V0.7.4，71,146,744 bytes，0 errors，bundleVersion 0.7.4）
| 项 | 结果 |
|---|---|
| 核心测试 | **326 / 326 PASS**（新增 14 项 V0.7.4；原 V0.5 关于狙击轨迹待核实的旧断言更新为“已升级真实辅助”，复制/复刻仍保留待核实） |
| `-autodemo -half=30` | 15/15（2:0；shots 15/0、passes 25/37、saves 0/6、skills 19/6、combos 1/0） |
| `-featuredemo -capture` | 14/14 + complete |
| `-controldemo -capture` | 9/9 |
| `-namedemo -capture` | 8/8 |
| `-teamdemo -capture` | 8/8 |
| `-e2edemo` | 6/6 |
| `-e2erestart=write/read` | 2/2（两个真实进程） |
| `-curvedropdemo` | 9/9（V0.7.3 曲坠弹地在 V0.7.4 上保持） |
| 用户存档保护 | 全部演示结束后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条 |
| BuildAll | `GGO_BUILD_ALL_OK cards=79 skills=96 leaders=6 formations=30 arrays=25 teams=15` |

## 4. 局限
- 所有新数值/时长/角度是工程可玩参数（游戏设计建议，非官方），表现幅度待原动画核对。
- 剑道连击波/火狮爪阵/蜂群的三段连招编排、复制/复刻的真实学习机制仍未实现，保持待核实。
- 无专属动画/特效资源；技能视觉仍是程序化通用特效。
