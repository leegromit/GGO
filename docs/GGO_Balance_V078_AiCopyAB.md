# V0.7.8 阶段4 平衡 A/B：AI 复制术/复刻术释放规则（三臂实验，各 840 场）

> 背景：V0.7.7 两 seed 复测发现 wheel 积分 164→128（−36），同时 `wheel_copy_technique` 升级 Implemented 后 AI 绝招次数 0→192。本轮做三臂 A/B 验证“AI 释放复制/复刻类技能”对 wheel/shura 的影响，并落地一条更合理的 AI 规则。**只改了 AI 决策规则，未改任何技能数值/概率参数。**

## 1. 三臂设计（15s 半场 × 全战阵 × 两 seed 20260730/20260731，每臂 840 场）
| 臂 | 代码/开关 | 说明 |
|---|---|---|
| **on**（V0.7.7 基线） | `aiSkipsCopySkills=false`，AI 按原概率释放复制/复刻类技能并可自动复刻已学招式 | 数据 `artifacts/unity-v05-balance-15s-form-seed*-v077-copyai-on.json` |
| **off**（A/B 对照） | `GGO_BALANCE_NO_COPY_AI=1` → `GGOMatchConfig.aiSkipsCopySkills=true`：AI 不主动释放 `learnsOpponentSkill` 技能，也不自动复刻已学招式（玩家手动不受影响） | 数据 `artifacts/unity-v05-balance-15s-form-seed*-nocopyai.json` |
| **purposeful**（V0.7.8 新规则） | AI 仅在“尚未学会任何招式（`learnedSkillId` 为空）且当前确有可观察的对手进攻招式（`GGOSkillSystem.HasLearnableOpponentCast`：对方、未超龄、来源在观察半径内、射门/盘带类）”时才主动释放复制术/复刻术；已学会后不再空放（仍可自动复刻已学招式） | 数据 `artifacts/unity-v05-balance-15s-form-seed20260730.json`、`...20260731.json`（V0.7.8 重跑） |

- 三臂合并结果：`artifacts/unity-v05-balance-15s-form-v078-ab-copyai.json`。
- 新增配置开关 `GGOMatchConfig.aiSkipsCopySkills`（默认 **false**，不改变默认玩家/AI 行为；仅用于平衡 A/B 与调试）；`GGOV05BalanceRunner` 读取 `GGO_BALANCE_NO_COPY_AI=1` 并输出 `-nocopyai` 后缀文件。
- 新增核心测试 4 项（`V078AiCopyRuleTests`）：无记录时 `HasLearnableOpponentCast=false`；对手真实释放 `cobra_shot` 且来源在半径内 → true；来源约 5.7m（>4.5m 半径）→ false；`aiSkipsCopySkills` 默认 false。核心 **349/349 PASS**（`artifacts/unity-tests-v078c.log`）。

## 2. 三臂两 seed 合并积分（每臂 840 场）
| 队伍 | purposeful（V0.7.8） | on（V0.7.7） | off（AI 跳过） | purposeful−on | purposeful−off |
|---|---|---|---|---|---|
| tango | **233** | 232 | 232 | +1 | +1 |
| demon | **179** | 177 | 176 | +2 | +3 |
| shura | **178** | 198 | 191 | **−20** | −13 |
| lions | **176** | 174 | 174 | +2 | +2 |
| samba | **175** | 174 | 179 | +1 | −4 |
| hornet | **163** | 153 | 162 | +10 | +1 |
| shen_dun | **158** | 172 | 158 | −14 | 0 |
| wheel | **157** | 128 | 161 | **+29** | −4 |
| chizu | **154** | 154 | 155 | 0 | −1 |
| doha | **147** | 146 | 148 | +1 | −1 |
| flying_bird | **121** | 120 | 122 | +1 | −1 |
| wolf | **116** | 119 | 115 | −3 | +1 |
| yiqing | **112** | 106 | 108 | +6 | +4 |
| baiyasi | **83** | 84 | 81 | −1 | +2 |
| phantom | **55** | 59 | 56 | −4 | −1 |
| **合计** | **2207** | 2196 | 2218 | +11 | −11 |

行为计数（两 seed 合计）：
| 队伍 | 绝招 purposeful / on / off | 射门 purposeful / on | 射正 purposeful / on | 进/失 purposeful | 进/失 on |
|---|---|---|---|---|---|
| wheel | **67 / 192 / 0** | 564 / 574 | 459 / 489 | 75/55 | 62/53 |
| shura | 900 / 894 / 920 | 759 / 756 | 548 / 622 | 73/26 | 80/24 |
| hornet | 528 / 535 / 524 | 739 / 747 | 398 / 404 | 83/53 | 81/60 |
| doha | 551 / 562 / 554 | 545 / 583 | 420 / 447 | 64/67 | 67/65 |
| flying_bird | 575 / 567 / 573 | 760 / 753 | 369 / 363 | 58/75 | 57/78 |

## 3. 结论（如实）
- **wheel 的下滑与 AI 释放 `wheel_copy_technique` 强相关**：off 臂（AI 完全不释放）wheel 161 分、绝招 0 次；on 臂 128 分、绝招 192 次；purposeful 臂 157 分、绝招 67 次（仅在可学习时释放）。purposeful 相对 on **+29 分**，接近 off（−4 分），说明“无目标空放复制术”是 wheel 下滑的主要可解释因素（不是唯一因素，仍含 RNG）。
- **shura 在 purposeful 臂下降 20 分（198→178）**：shura 的复制术同时是强力盘带技（速度×1.25、抗抢断 0.25、转弯 85），限制 AI 释放次数后其盘带收益减少（射正 622→548、进球 80→73）；off 臂 191 分说明即使完全不释放 shura 仍不差，198 分可能包含 RNG 偏高成分。purposeful 相对 off 仍低 13 分，需下一轮进一步验证（例如允许已学会后仍可按较低概率作为盘带技释放，或对 shura 单独放宽）。
- **整体**：purposeful 合计 2207 分，比 on 高 11 分、比 off 低 11 分；三臂差异约 ±1%，属于小样本/RNG 量级，但 wheel 的 +29 与 shura 的 −20 是明确的结构性信号。
- **落地决定**：保留 purposeful 规则作为 V0.7.8 默认 AI 行为（逻辑上避免“没有可学招式却空放复制术”的浪费；玩家手动释放与复刻不受影响）；`aiSkipsCopySkills` 默认 false 保留为 A/B 开关。**未改任何技能数值**；shura 的盘带收益权衡列为下一轮 A/B 项。

## 4. 局限
- 15s 半场、两 seed、每臂 840 场；RNG 方差仍可能造成 ±10–20 分波动（如 shen_dun −14、hornet +10 与复制技无直接关系，属 RNG 序列变化）。
- 三臂的 RNG 序列因 AI 决策不同而分叉，跨队比较只能看大方向；wheel/shura 的自身前后对比更有意义。
- 未做 30s 半场复测；未调技能数值/概率。
