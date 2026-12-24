# 数据结构与统计口径

> 对应需求书 §2.3 战箱、§2.4 战卡、§4 感知/经验、§6 绝招、§7 成长、§8 比赛数据。所有类型定义在 `src/config/types.ts`、`src/sim/player.ts`、`src/sim/ball.ts`、`src/sim/match.ts`、`src/sim/events.ts`。

## 1. 配置数据结构（`src/config`）

### 1.1 战卡 `PlayerCardData`

| 字段 | 类型 | 说明 |
|---|---|---|
| `id` | string | 全局唯一，如 `ember_9` |
| `teamId` | string | `ember` / `aurora` |
| `number` | number | 球衣号（队内唯一） |
| `name` | string | 中文名（原创） |
| `avatar` | `{ monogram: string; hue: number }` | 程序化头像：纹章字 + HSL 色相；不依赖外部图片 |
| `position` | `'GK' \| 'DEF' \| 'MID' \| 'FWD'` | 位置 |
| `personality` | `{ archetype, title, description, traits }` | 个性：原型（进攻型/组织型/防守型/守门员）、称号、描述、5 项行为倍率 |
| `base` | `Record<BaseAttr, number>` | 基础能力：`speed, accel, agility, stamina, strength, reflexes`（0–100） |
| `technical` | `Record<TechAttr, number>` | 技术能力：`control, passing, shooting, dribbling, tackling, interception, positioning`（0–100） |
| `growthRate` | number | 成长速度（预留，本期不执行跨场养成） |
| `signatureSkillId` | string \| null | 专属绝招引用（`coronaArc` / `auroraSwoop`） |
| `growthLog` | `GrowthRecord[]` | 成长记录（预留，初始为空） |
| `lastMatch` | `Record<string, number> \| null` | 最近一场数据回写（会话内，赛后由 `renderPostMatchCardNote` 写入） |

`PlayerTraits`：`shotAppetite`（射门欲望）、`passFocus`（组织倾向）、`dribbleFlair`（盘带冒险）、`pressDrive`（上抢积极性）、`riskTolerance`（风险容忍）。

### 1.2 球队 `TeamData`

`id, name, epithet, motto, colors { primary, secondary, glow, chassis, dark }, defaultFormationId, defaultTacticId, players: PlayerCardData[6]`。

当前原创球队：

- **赤焰隼 EMBER FALCONS**：`#FF6A2B / #FFD27A / #FF8A3D / #2B1D19 / #120B09`；默认阵型 `spear`（双锋破阵 1-1-2）；默认首发顺序 `[1 焰盾 GK, 2 赤砾 DEF, 6 炎策 MID, 7 跃焰 FWD, 9 赤羽 FWD]`，替补 `3 锻锋 DEF`。
- **极光鲸 AURORA LEVIATHANS**：`#2FD4E0 / #D6FBFF / #67E8F9 / #12232B / #07161C`；默认阵型 `diamond`（菱钻阵 1-2-1）；默认首发 `[1 霜盾 GK, 3 澜壁 DEF, 5 深蓝 DEF, 8 潮汐 MID, 10 极星 FWD]`，替补 `7 银梭 FWD`。

### 1.3 阵型 `FormationDef`

`id, name, shape, style, description, slots: FormationSlot[5]`。

`FormationSlot`：`key`（`GK/DEF_L/DEF_R/DEF_C/MID_C/MID_L/MID_R/FWD_C/FWD_L/FWD_R`）、`label`、`role`（`GK/DEF/MID/FWD`）、`x`（归一化进攻坐标 0 本方门线→1 对方门线）、`z`（-1..1，负值为该队视角左路）、`duty`（`keeper/defend/anchor/support/striker`）、`side`（`L/R/C`）。

| 阵型 | shape | 槽位（x,z） |
|---|---|---|
| 菱钻阵 `diamond` | 1-2-1 | GK(0.035,0)；DEF_L(0.25,-0.44)；DEF_R(0.25,0.44)；MID_C(0.51,0)；FWD_C(0.72,0) |
| 铁壁阵 `wall` | 2-1-1 | GK(0.035,0)；DEF_L(0.21,-0.3)；DEF_R(0.21,0.3)；MID_C(0.37,0)；FWD_C(0.66,0) |
| 双锋破阵 `spear` | 1-1-2 | GK(0.035,0)；DEF_C(0.23,0)；MID_C(0.47,0)；FWD_L(0.68,-0.35)；FWD_R(0.68,0.35) |

### 1.4 战术 `TacticDef` / `TacticalParams`

`TacticDef { id, name, summary, durationMs, params }`；`standard` 的 `durationMs = Infinity`，其余 28,000ms。

| 参数 | 含义 | standard | all_attack | counter | high_press | quick_pass | wing_break | central_break | packed_defense | all_out |
|---|---|---|---|---|---|---|---|---|---|---|
| lineShift | 整体阵线前压(+)/回收(-) | 0 | .14 | -.10 | .12 | .035 | .05 | .04 | -.16 | .22 |
| attackWidth | 进攻横向宽度倍率 | 1 | 1 | .92 | 1 | 1 | 1.46 | .60 | .86 | 1 |
| defendWidth | 防守横向紧凑倍率 | 1 | 1 | .82 | .90 | .97 | .92 | .88 | .66 | 1 |
| pressHeight | 开始主动压迫的球位置阈值（越小越靠前） | .42 | .32 | .55 | .08 | .42 | .42 | .42 | .22 | .06 |
| pressIntensity | 压迫人数/速度强度 | .65 | .90 | .55 | 1.28 | .76 | .80 | .80 | .48 | 1.20 |
| tackleAggression | 抢断投入/犯规风险倍率 | 1 | 1 | 1 | 1.25 | 1 | 1.05 | 1.05 | 1.10 | 1.30 |
| passBias | 传球倾向倍率 | 1 | 1 | 1 | 1 | 1.45 | 1.10 | 1.28 | 1 | 1.10 |
| passForward | 向前传球权重 | 1 | 1.30 | 1.40 | 1.06 | 1.16 | 1.16 | 1.20 | .64 | 1.35 |
| passRisk | 冒险传球容忍度 | 1 | 1.25 | 1.12 | 1.06 | 1.10 | 1.18 | 1.06 | .72 | 1.35 |
| quickPass | 快速出球/球速倍率 | 1 | 1.10 | 1.38 | 1 | 1.62 | 1.15 | 1.18 | 1.10 | 1.16 |
| shotBias | 射门倾向/射程倍率 | 1 | 1.35 | .95 | 1.06 | 1.02 | 1.05 | 1.06 | .72 | 1.45 |
| dribbleBias | 盘带倾向倍率 | 1 | 1.08 | .86 | .96 | .62 | 1.32 | 1.08 | .70 | 1.10 |
| keeperLine | 门将站位高度（归一化 x） | .05 | .06 | .035 | .075 | .052 | .05 | .05 | .035 | .17 |
| counter | 反击倾向 0..1 | 0 | .35 | .95 | .25 | .35 | .38 | .20 | .18 | .40 |
| wideFocus | 边路倾向 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 |
| centralFocus | 中路倾向 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 0 |

### 1.5 绝招 `SkillDef`

| 字段 | 日冕弧光 `coronaArc` | 极光弯刀 `auroraSwoop` |
|---|---|---|
| 持有者 | 赤焰隼 #9 赤羽 | 极光鲸 #10 极星 |
| type | `specialShot` | `specialShot` |
| energyCost / cooldownMs | 40 / 12,000ms | 40 / 12,000ms |
| minAttackX / maxRange | 0.05 / 1.72m | 0.05 / 1.72m |
| speed / lift | 3.75 m/s / 0.52 m/s | 3.72 m/s / 0.50 m/s |
| curveAccel / curveDecay | +2.55 m/s² / 0.95 | -2.50 m/s² / 0.95 |
| targetMargin / castMs | 0.062 / 260ms | 0.062 / 260ms |
| keeperRead / power | 0.24 / 0.8 | 0.24 / 0.8 |
| fx | colorA `#FFC26B`, colorB `#FF6B2C`, trail true, sfx `corona` | colorA `#8AFBFF`, colorB `#2A9DFF`, trail true, sfx `aurora` |

### 1.6 场地/物理常量（`src/config/arena.ts`）

`ARENA { length:4.0, width:1.5, height:0.7, halfLength:2.0, halfWidth:0.75, rimThickness:0.03, rimHeight:0.045, slotCountPerSide:5 }`

`PITCH { halfL:1.8, halfW:0.6, lineWidth:0.016, centerCircleR:0.3137, penaltyAreaDepth:0.5657, penaltyAreaHalfW:0.3558, goalAreaDepth:0.1886, goalAreaHalfW:0.1616, penaltySpot:0.3771, cornerArcR:0.0343 }`（按真实 105m×68m 球场两轴分别缩放）

`CONTAINMENT { halfL:1.97, halfW:0.72, restitution:0.56, tangentDamping:0.82 }`

`GOAL { halfWidth:0.21, height:0.16, depth:0.16, postRadius:0.012, crossbarRadius:0.010 }`

`BALL { radius:0.025, rollFriction:0.58, dragK:0.19, gravity:9.81, bounceRestitution:0.46, spinDecay:0.9 }`

`PLAYER_LIMITS { maxBoundX:1.935, maxBoundZ:0.685, baseSpeedMin:0.62, baseSpeedMax:0.96, sprintFactor:1.18, slowFactor:0.78, baseAccel:2.4 }`

## 2. 运行态数据结构（`src/sim`）

### 2.1 `MatchSetup`（构造参数）

`mode?: 'exhibition'|'practice'`、`teamA/teamB`、`formationA/formationB`、`tacticA/tacticB`、`halfMs`、`seed`、`controlledTeam`、`rosterA/rosterB: number[]`、`coachAI`、`autoPilotPlayer`、`foulsEnabled`。

### 2.2 `PlayerState`

| 字段 | 说明 |
|---|---|
| `id, card, team, slotIndex, slot` | 身份与当前阵型槽位 |
| `pos, vel, heading` | 世界坐标（x,z）、速度、朝向弧度（0=+x） |
| `maxSpeed, accel, turnRate` | 由属性派生；门将单独调低横移速度（`0.28+0.1*reflexes/100`） |
| `stamina, energy` | 体力 0–100；绝招能量 0–100（有绝招者持球 2.9/s、无球 1.25/s；无绝招 1.8/s；事件额外加成） |
| `skillCooldownMs` | 绝招冷却剩余 |
| `actionLockMs, foulLockMs, tackleCooldownMs, shieldMs` | 动作硬直/犯规硬直/抢断冷却/护球时间 |
| `pendingSkillId, pendingSkillRemainingMs` | 绝招蓄力状态 |
| `brainMode, brainReason, moveTarget, urgency` | 大脑输出（表现/调试） |
| `intent` | 领队意图 `{ type, remainingMs, issuedAtMs, target?, refId? }` |
| `keeperReadNoise, reactUntilMs` | 门将预判偏差/反应延迟 |
| `debugHold?` | 仅验收夹具使用 |
| `stats` | `PlayerMatchStats` |

`PlayerMatchStats`：`goals, shots, shotsOnTarget, passes, passesCompleted, tackles, tacklesWon, interceptions, saves, skillUses, touches, distance, possessionMs`。

### 2.3 `BallState`

`pos {x,y,z}, vel {x,y,z}, spin, lastTouchId, lastTouchTeam, lastTouchKind ('dribble'|'pass'|'shot'|'clear'|'skill'|'deflect'|'keeper'|'loose'), sinceTouch, keeperNoise?`。

### 2.4 `TeamState`（Match.teams[i]）

`index, data, formation, tacticId, tacticUntilMs, players: PlayerState[], bench: PlayerCardData[], score, possessionMs, shots, shotsOnTarget, passes, passesCompleted, tackles, tacklesWon, interceptions, saves, skillUses, lastChangeFraction`。

### 2.5 `Match` 关键状态

`stage ('playing'|'halfTime'|'fullTime')`、`half (1|2)`、`halfClockMs`、`totalClockMs`、`halfRemainingMs`、`halfMs`、`seed`、`mode`、`controlledTeam`、`carrierId/carrierTeam`、`lastTouchId/lastTouchTeam`、`lastTurnoverMs`、`pendingPass/pendingShot`（private）、`lastPasserId/lastPassTeam`、`restartTimerMs/restartKind`、`kickoffTeam`、`freeKick`、`pauseReason`、`pauseUserPaused`、`activeSkill`、`celebrationRemainingMs`、`eventLog`、`feed`、`seq`、`tickCount`。

### 2.6 `MatchEvent`（`src/sim/events.ts`）

所有事件带 `clockMs` 与递增 `seq`。类型：`kickoff, halfEnd, fullTime, goal, shot, pass, passComplete, passLost, tackle, intercept, save, skillCast, skillLaunch, skillRejected, skillEnd, foul, post, wall, command, tactic, formation, substitution, looseBall, hit`。

关键字段示例：

- `goal { team, scorerId, assistId, ownGoal, score:[number,number], x, z }`
- `shot { playerId, team, onTarget, x0, z0, targetX, targetZ, special }`
- `skillLaunch { playerId, team, skillId, pos:{x,y,z}, goalX, goalZ }`
- `save { keeperId, team, skill }`
- `tackle { tacklerId, victimId, team, won }`
- `foul { offenderId, victimId, team, x, z }`
- `command { leaderId, command, targetId, team, understood }`

### 2.7 `MatchSummary`（`match.summary()`）

`score:[n,n]`、`winner:0|1|null`、`possessionMs:[n,n]`、`shots`、`shotsOnTarget`、`passes`、`passesCompleted`、`tackles`、`tacklesWon`、`interceptions`、`saves`、`skillUses`（均为 `[home, away]`）、`playerStats: Record<playerId, PlayerMatchSummary>`。

`PlayerMatchSummary`：`id, name, number, team, position, goals, shots, shotsOnTarget, passes, passesCompleted, tackles, tacklesWon, interceptions, saves, skillUses, touches, distance, rating`。

## 3. 统计口径（与需求书 §8 对齐）

| 指标 | 口径 |
|---|---|
| 控球时间 possessionMs | 某队球员持球时间 + 该队传球在途时间 + 该队射门/绝招在途时间；停表/庆祝/无主球不计；两队之和 ≤ 总进行时间 |
| 传球次数 passes | 每次 `doPass` 成功踢出计 1 次（含门将出球）；解围不计 |
| 传球成功率 | `passesCompleted / passes`；队友（含传球者本人回接）接到 → 完成；被对手碰到/拦截/球停无人 → 失败 |
| 射门次数 shots | 每次普通射门或绝招出脚计 1 次（含被封堵/中柱） |
| 射正次数 shotsOnTarget | 出脚瞬间按真实弹道外推到门线，落点在两门柱之间且低于横梁；不计之后折射；中柱/横梁不计射正 |
| 进球 goals | 球心越过门线且在门框内；乌龙球计入得分方团队进球，不计入任何球员 `goals` |
| 抢断 tackles / tacklesWon | 防守者贴近持球者发起的抢断尝试 / 成功夺走或捅开球权 |
| 拦截 interceptions | 对方传球飞行途中由本方取得球权（含门将没收传球）；折射后队友拿到不补记原传球成功 |
| 扑救 saves | 门将接触并没收/扑出对方射门或绝招（含绝招扑救） |
| 绝招使用 skillUses | 起手蓄力即计 1 次（含被识破/扑出/中柱；蓄力中被断球仍计，代价已付） |
| 球员评分 rating | 6.0 起：`+1.5*goals +0.18*shotsOnTarget +0.05*shots +0.12*passesCompleted +0.35*tacklesWon +0.28*interceptions +0.4*saves +0.12*skillUses -0.1*(shots-shotsOnTarget)`，限制 3.5–10.0，保留 1 位小数 |

## 4. 不变量与校验

- 每队 6 张战卡、编号/ID 唯一；每队恰好 1 名 GK；每队恰好 1 名绝招持有者且技能引用有效。
- 每套阵型 5 槽、1 门将、槽位键唯一、坐标合法。
- 9 条战术（含 standard）参数签名互不相同；8 条战术指令 + 均衡重置。
- 比赛：`passesCompleted ≤ passes`、`shotsOnTarget ≤ shots`、`tacklesWon ≤ tackles`、`possession[0]+possession[1] ≤ totalClockMs + 容差`；所有位置/速度有限且球员在围挡内。
- 确定性：同 seed + 同指令序列 → 相同 summary。
- 配置契约测试见 `tests/config.test.ts`；守恒/边界测试见 `tests/sim.test.ts`。

## 5. 持久化与导出

- **部署配置**：`localStorage['ggo-stage1-setup-v1']` 保存最近一次 `SetupState`（模式/球队/阵型/首发/战术/时长/犯规开关）；读取时校验球队与首发长度，异常回退默认。
- **战卡回写**：终场/训练结束时 `renderPostMatchCardNote(match)` 把本场 `PlayerMatchSummary` 写入 `card.lastMatch`（会话内有效；跨场成长/等级/技能成长/成长记录持久化属后续阶段，`growthLog` 字段已预留）。
- **JSON 战报**：`buildReportJson(match)` / `exportReportJson(match)`，schema `ggo.match-report/0.1`：

```json
{
  "schema": "ggo.match-report/0.1",
  "generatedAt": "ISO-8601",
  "engine": "GGO Stage-1 Prototype (TypeScript + Three.js)",
  "seed": 20260714,
  "mode": "exhibition",
  "halfMs": 30000,
  "totalClockMs": 60000,
  "teams": [
    { "name": "赤焰隼", "score": 4, "formation": "双锋破阵", "tactic": "均衡调度",
      "players": [{ "id": "ember_9", "name": "赤羽", "number": 9, "position": "FWD", "slot": "右路尖刀", "team": 0, "stats": {}, "energy": 41, "lastMatch": {} }],
      "teamStats": { "possessionMs": 0, "shots": 0, "shotsOnTarget": 0, "passes": 0, "passesCompleted": 0, "tackles": 0, "tacklesWon": 0, "interceptions": 0, "saves": 0, "skillUses": 0 } }
  ],
  "summary": {},
  "eventCounts": {}
}
```

实际导出样例见 `artifacts/e2e-report-export.json`。

## 6. 预留接口（本期不执行）

- `GrowthRecord { matchId, timestamp, note }` 与 `growthLog`：成长记录。
- `LEADER_SEATS`（`src/sim/command.ts`）：最多 5 名领队席位（0 总领队激活；1 进攻/2 中场/3 后防/4 门将未激活）。
- `TacticId` / `FormationDef` 可扩展；战阵（BattleArray）尚无运行态类型，HUD 明确标注预留。
- `SkillDef.type` 目前仅 `'specialShot'`；特殊传球/盘带/防守/扑救/团队组合绝招可扩展同一数据驱动结构。
