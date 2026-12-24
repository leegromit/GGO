# V0.7.9 阶段4 平衡 A/B（阴性结果）：已学会后把复制术/复刻术当盘带技释放的概率缩放——无效果，已回退

> 结论先行：假设“V0.7.8 purposeful 规则让 shura 少了复制术的盘带收益（−20 分），放宽已学会后的释放概率可恢复 shura”**未得到支持**。0.35 与 1.0 两种缩放得到的对局结果与 purposeful 基线**逐字节相同**（SHA256 一致），说明该分支在自动对局中从未触发。相关代码改动已全部回退，**V0.7.8 保持为当前行为/构建**，未改任何技能数值。

## 1. 假设与临时实现（已回退）
- 假设：V0.7.8 的 purposeful 规则（AI 仅在尚未学会且确有可观察对手进攻招式时才主动释放复制/复刻类技能）使 shura 的复制术释放次数减少；而复制术同时是强力盘带技（速度×1.25、抗抢断 0.25、转弯 85），因此 shura 积分 198→178（−20）。若允许 AI 在已学会后仍按较低概率把它当盘带技释放，可能恢复 shura 的盘带收益而不让 wheel 回到“无目标空放”。
- 临时实现：`GGOMatchConfig.aiCopyDribbleAfterLearnScale`（默认 0.35；0=不释放，1=与原盘带概率相同）；`GGOBrain.OnBall` 对 `learnsOpponentSkill` 技能：未学会时仍要求 `HasLearnableOpponentCast`，已学会时允许进入原盘带概率计算并乘以该缩放；`GGOV05BalanceRunner` 支持 `GGO_BALANCE_COPY_DRIBBLE_SCALE` 环境变量并输出 `-copyscale{值}` 后缀；核心新增 1 项断言（默认 0.35）→ 350/350 PASS（`artifacts/unity-tests-v079.log`）。

## 2. 实测结果
| 臂 | 设置 | 场次 | 结果 |
|---|---|---|---|
| purposeful（V0.7.8 基线） | 已学会后不再释放复制/复刻类技能 | 两 seed 840 场 | 数据 `artifacts/unity-v05-balance-15s-form-seed*-v078-purposeful.json`；wheel 157、shura 178、合计 2207 |
| scale 0.35（默认） | 已学会后按原盘带概率 ×0.35 释放 | 两 seed 840 场（seed 20260730/20260731 各 420 场完赛） | 输出 `artifacts/unity-v05-balance-15s-form-seed20260730.json`、`...20260731.json`；与 purposeful 基线 **SHA256 完全相同**（seed 20260730：`0B6F137F558C…`；seed 20260731：`D9332998E45C…`）；wheel 157、shura 178、合计 2207，逐队积分/行为计数全部一致 |
| scale 1.0 | 已学会后按原盘带概率 ×1.0 释放 | 单 seed 420 场（seed 20260730） | 输出 `artifacts/unity-v05-balance-15s-form-seed20260730-copyscale1.json`；与 purposeful 基线 **SHA256 完全相同** |

## 3. 为什么没有效果
- 自动对局中，AI 一旦通过复制术学会对手招式（`learnedSkillId` 非空），下一次可决策时 `GGOBrain` 的 `LearnedReuse` 分支会以 0.20×shotAppetite（射门类）或 0.14×dribbleFlair（盘带类）的概率请求复刻；复刻成功后 `learnedSkillId` 被消耗清空。因此“已学会但尚未复刻”的状态通常只持续很短时间，等不到下一次“把复制术当盘带技释放”的决策；即使缩放为 1.0 也没有任何一次触发。
- 换言之，V0.7.8 的 purposeful 规则下，AI 的复制术释放几乎全部是“未学会且可学习”时的首次学习释放；已学会后的额外盘带释放路径在自动对局里是死分支。

## 4. 处理与后续
- **回退**：`GGOTypes.cs`、`GGOBrain.cs`、`GGOV05BalanceRunner.cs`、`GGOCoreTestRunner.cs` 的 V0.7.9 临时改动已用 `git checkout --` 恢复到 V0.7.8 提交（`a60379d`）；当前工作区干净，V0.7.8 构建（71,175,068 bytes）与代码一致，无需重建。
- **未调参**：shura 在 V0.7.8 A/B 中的 −20 分仍未有定论（可能是 RNG 波动，或首次学习释放次数减少带来的盘带收益下降）；在缺少更强信号前不继续调技能数值/概率。
- **下一轮可选**：30s 半场复测（更长样本降低 RNG 方差）；或对 shura 的复制术单独做“仅首次学习释放 vs 原行为”的更多 seed 复测；或接受 V0.7.8 现状并转向阶段6/阶段7 收尾项。

## 5. 证据文件
- `artifacts/unity-tests-v079.log`（350/350 PASS，含默认 0.35 断言；该断言随回退已不在当前代码中）
- `artifacts/unity-balance-v079-scale035-seed20260730.log`、`...seed20260731.log`（GGO_V05_BALANCE_DONE matches=420）
- `artifacts/unity-balance-v079-scale1-seed20260730.log`（GGO_V05_BALANCE_DONE matches=420）
- `artifacts/unity-v05-balance-15s-form-seed20260730.json`、`...20260731.json`（0.35 结果，与 purposeful 逐字节相同）
- `artifacts/unity-v05-balance-15s-form-seed20260730-copyscale1.json`（1.0 结果，与 purposeful 逐字节相同）
- `artifacts/unity-v05-balance-15s-form-seed*-v078-purposeful.json`（purposeful 基线备份）
