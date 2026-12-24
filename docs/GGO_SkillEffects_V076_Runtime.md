# V0.7.6 阶段4 运行时演示与 UI 实测报告（-combodemo / -learnedsdemo）

> 状态：候选实现。本轮未改核心数值/规则（核心仍 345/345），新增真实 Windows 构建内的运行时演示，验证 V0.7.5 的连击/学习机制在真实 UI 与真实比赛循环中可用；并修复了截图中发现的技能卡文字溢出。

## 1. 新增运行时演示（`GGOAppSkillV076Demo.cs`，`-combodemo` / `-learnedsdemo`）
- 两者均为脚本化演示：`ScriptedDemoActive` 门控，不写玩家档案/任务/球队档案；走真实部署入口 `SelectPlayerTeam → RebuildSetup → StartMatchFromSetup`、真实 `CastSelectedSkill`（底栏“释放绝招”按钮回调）与真实 `ReuseLearned` 按钮 `onClick`；仅用 `DebugHoldAll/DebugGiveBall/DebugPlacePlayer` 布置球权/位置（与既有演示一致）。
- 日志：`artifacts/unity-v076-combodemo.log`、`artifacts/unity-v076-learnedsdemo.log`；截图：`artifacts/unity-combo-shots/`、`artifacts/unity-learneds-shots/`。

### 1.1 `-combodemo`（V0.7.6 构建，约 9s，8/8 ok）
| 步骤 | 结果 |
|---|---|
| 部署：选择飞鸟队（默认阵型 flying_bird_swift，5 首发含隼，ValidateStarters=ok） | ok |
| 开赛：flying_bird vs baiyasi | ok |
| 隼的可用绝招列表含剑道连击波（index=2/4：sky_bird_spread, sky_bird_glide, kendo_combo_wave, sky_bird_slash） | ok |
| 通过真实底栏按钮释放（skillCast 0→1，launched=True） | ok |
| 出脚时后续波排队：queueAtLaunch=1、totalAtLaunch=1；真实比赛循环中球最高 **0.811m**（门框 0.5m）、最大垂直速度 4.30 m/s | ok |
| 高弧线：maxBallY 0.811m > 0.3m 或 maxVy>2.5 | ok |
| 结果自洽：真实判定下本场 **1:0**（飞鸟进球）；门将未触碰（save=False）→ 后续波按规则取消（waveEvent=False, wavesDone=0），没有凭空追加攻门 | ok |
- 说明：本次真实对局中首波直接入网（1:0），因此后续波被“进球即取消”规则正确终止；后续波“脱手/封阻改变方向→下一波”的分支由核心状态机与代码门控覆盖（见 V0.7.5 报告），本轮运行时演示未观察到该分支触发（如实记录）。

### 1.2 `-learnedsdemo`（V0.7.6 构建，约 9s，10/10 ok）
| 步骤 | 结果 |
|---|---|
| 部署：选择修罗门（默认阵型 shura_ghost，首发含复刻 shura_fuke 与门将，ValidateStarters=ok） | ok |
| 开赛：shura vs baiyasi | ok |
| 对手柏亚斯·眼镜蛇真实释放 `cobra_shot`（魔蛇射球） | ok |
| 复刻的可用绝招列表含复制术（index=0/4） | ok |
| 通过真实底栏“释放绝招”按钮释放复制术 → 观察学习：`learnedSkillId=cobra_shot`、来源 `baiyasi_cobra`、有效至 13629ms、`skillLearned` 事件 | ok |
| 约 0.45s 后底栏“复刻”按钮就绪：label=`复刻:魔蛇射球 (K)`、interactable=True、持球、无动作锁、CheckReuseEligibility=ok | ok |
| **真实点击 `ReuseLearned` 按钮** → `skillReused` 事件 0→1、`ActiveShot.skillId=cobra_shot`、**power=1.040**（1.3×0.8）、学习记录被消耗 | ok |
| 复刻后按钮状态：label=`复刻 (K)`、interactable=False（记录已消耗，不能再次复刻） | ok |
| 比分/阶段自洽：stage=Playing、0:0 | ok |
- 截图 `artifacts/unity-learneds-shots/02-reuse-button-ready.png` 可见：底栏紫色高亮“复刻:魔蛇射球 (K)”、战报流“复刻的「复制术」学会了对手招式「魔蛇射球」：只有一次复刻机会，威力 80%”、技能卡显示复制术说明与冷却。

## 2. 本轮发现并修复的 UI 缺陷
- **技能卡文字溢出**：V0.7.5 把复制术/复刻术的长说明写进了 `sourceStatus`（技能卡底部会显示该字段），导致 1600×900 下文字溢出并压到“释放选中绝招（R）”按钮上（见修复前截图）。
- 修复：`GGODatabaseSeeder` 中把复制术/复刻术的 `sourceStatus` 恢复为短句“原作明确（…）；效果参数为游戏设计建议非官方”，长说明移入 `verificationNote`（不显示在技能卡正文）；重新 BuildAll 生成资产并重建。修复后截图确认文字不再溢出、按钮不再被遮挡。

## 3. 验证汇总（V0.7.6，71,170,456 bytes，0 errors，bundleVersion 0.7.6）
| 项 | 结果 |
|---|---|
| 核心测试（最终构建同源） | **345 / 345 PASS**（`artifacts/unity-tests-v076b.log`；本轮未改核心规则） |
| `-combodemo -capture` | **8 / 8 ok**（见上） |
| `-learnedsdemo -capture` | **10 / 10 ok**（见上） |
| `-autodemo -half=30` | **15 / 15** |
| `-featuredemo -capture` | **14 / 14 + complete** |
| `-controldemo -capture` | 首跑 8 ok + 1 `retry:out_of_range`（主动抢断距离窗口抖动，非失败）；复跑 **9 / 9**（主动抢断成功夺回球权） |
| `-namedemo -capture` | **8 / 8** |
| `-teamdemo -capture` | **8 / 8** |
| `-e2edemo` | **6 / 6** |
| `-e2erestart=write/read` | **2 / 2**（两个真实进程） |
| `-curvedropdemo` | **9 / 9** |
| `-uiflowdemo` / `=read` | **35 / 35** / **13 / 13**；主菜单副标题显示 **V0.7.6** |
| 用户存档保护 | 全部演示/回归后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条 |

## 4. 局限
- 运行时演示中剑道首波直接进球，未观察到“门将脱手→后续波”分支；该分支目前由核心状态机/门控测试与代码覆盖，后续可在运行时演示中通过多 seed 或专门布置门将脱手场景补证。
- K 键复刻与按钮共用 `TryReuseLearnedSkill`，但运行时演示只点击了按钮（未模拟系统键盘 K 键）；K 键绑定在 `HandleHotkeys` 中已接入。
- 其余局限同 V0.7.5 报告（非官方参数、无专属动画、复制仅限本场进攻招式等）。
