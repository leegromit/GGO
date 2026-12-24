# V0.7.3 曲坠弹地射球：真实弹道实现与验证报告（阶段4）

> 状态：候选实现（参数为游戏设计建议，非官方数值；技能名/归属为原作明确，表现细节待动画核对）。

## 1. 实现内容
- `GGOSkillDef` 新增真实弹道参数：`dropGravity`（飞行中段额外下坠加速度）、`bounceDamp`（首次触地水平速度额外衰减）、`bounceSideKick`（首次触地一次性横向速度偏折，按进攻方向）、`bounceVYScale`（首次触地垂直弹跳保留比例）。
- `GGOActiveShot` 快照本次射门的弹道参数与 `bounceDone`；仅带 `dropGravity>0` 的技能射门生效，不影响普通射门/传球/盘带。
- `GGOMatchEngine.StepBall`：
  - 飞行中且尚未弹地时，重力 = `BallGravity + dropGravity`（曲坠：飞行中改变高度、下坠更早）。
  - 首次触地时，垂直反弹速度 = `-v.y * BallBounceRestitution * bounceVYScale`；水平速度乘以 `(1 - bounceDamp)` 并叠加一次性 `bounceSideKick * AttackDir(team)`（弹地改变轨迹）；写入一次 `skillTrajectoryChange` 事件（`skillId="curve_drop_bounce_shot"`）。
- `GGODatabaseSeeder`：`curve_drop_bounce_shot` 状态由 `EffectPendingVerification` 改为 `Implemented`；参数 `dropGravity=5.5, bounceDamp=0.2, bounceSideKick=0.22, bounceVYScale=0.82`；源码说明与 `verificationNote` 更新为“V0.7.3 公式化弹道，具体幅度为游戏设计建议，待动画逐帧核对”。
- 因状态为 Implemented，曲坠弹地射球进入无极的 AI/UI 可用绝招列表（之前只有 2 个，现 3 个）。

## 2. 验证证据（`artifacts/unity-v073-curvedrop.log`，V0.7.3 资产重建后）
| 检查 | 结果 |
|---|---|
| 参数/状态 Implemented、非官方参数标注 | PASS：dropG=5.5 damp=0.2 side=0.22 vyScale=0.82 |
| 无极绝招可用列表含曲坠弹地射球 | PASS：wujiSkills=3 |
| 同种子同起脚 A/B：均能飞行并触地 | PASS：曲坠首次触地 t=0.225s，对照 t=0.267s |
| 曲坠下坠更早（额外下坠可见） | PASS：t 0.225s < 控制 0.267s（提前 42ms） |
| 飞行最高点更低 | PASS：apex 0.0618m < 控制 0.0671m |
| 首次触地水平速度额外衰减 | PASS：vAfter 3.681 vs 对照 4.554 m/s（触地前 5.044 m/s；曲坠保留约 80%） |
| 首次触地侧向一次偏折 | PASS：vzAfter -0.442 vs 对照 -0.850（+0.408 m/s 朝一侧） |
| `skillTrajectoryChange` 事件恰好一次且带技能 id | PASS：events=1 |
| 对照：普通玩家射门不启用、不写事件 | PASS：takeover=ok shoot=ok normalFlags=true，事件 0 |
| 带曲坠的森巴自动对局 2×15s 正常完赛 | PASS：stage=FullTime 2:1，曲坠弹地射球实测出脚 1 次 |
| 核心测试（全量） | **312/312 PASS**（新增 6 项 V0.7.3；原 306 项全部通过） |
| V0.7.3 Windows 构建 `-curvedropdemo`（真实构建运行时） | **9/9 ok**（见下） |
| V0.7.3 构建回归 | autodemo 15/15、featuredemo 14/14+complete、controldemo 9/9、namedemo 8/8、teamdemo 8/8、e2e 6/6、真实 e2erestart 2/2 |
| 用户存档保护 | 所有 V0.7.3 演示结束后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入） |

### `-curvedropdemo`（`artifacts/unity-curvedrop-smoke.log`，V0.7.3 构建，约 44s）
- `setup_samba_leader ok`：SelectPlayerTeam("samba") 后 starters=5、阵型 samba_siege、领队高迅、ValidateStarters()=ok
- `match_started_samba ok`：samba vs baiyasi
- `skill_offered_in_wuji_list ok`：index=2/3（Curve skill 在选择列表）
- `cast_via_ui_success ok`：真实 CastSelectedSkill 触发 skillCast 0→1，ball flight speed start 5.19m/s，离地
- `active_shot_has_drop_bounce_params ok`：apex=0.062m、leftGround=true、ActiveShot 带曲坠/弹地参数
- `bounce_trajectory_event_once ok`：出脚后 167ms 首次弹地，skillTrajectoryChange=1
- `match_still_running ok`：stage=Playing
- `full_time_reached ok`：自然打完 2×15s，终场 3:0 到 FullTime 并显示报告
- `curvedrop_demo_complete ok`
- 截图：`artifacts/unity-curvedrop-shots/01-setup-samba.png`、`02-wuji-skill-selected.png`

## 3. 局限与待核实
- 具体下坠加速度/弹地衰减/侧偏/弹跳幅度为工程可玩参数（`parametersAreOfficial=false`），非原作数值。
- 原作动画中球速、落点、弹地次数和侧偏方向/幅度仍需逐帧核对；当前仅一次触地偏折，无“多次弹地/折射门将”等更复杂机制。
- 视觉/音效仍为程序化通用特效，无专属动画资源（项目一贯范围）。
- 剩余 `EffectPendingVerification` 技能 11 项（复刻术、复制术、狙击轨迹、剑道连击波、火狮爪阵、三人蜂群迭影射球、极地急转、全弯月扫堂、弯月扫堂腿、熔岩封阻、双子流星组合），仍待继续。
