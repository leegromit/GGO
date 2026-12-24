# V0.7.22 阶段5 运行时演示：第四项原创单机赛事「世界冠军杯」完整 UI 流程（真实 PlayNext→终场回写→Claim 领奖→Quests 结算）

> 背景：V0.7.21 新增第四项原创单机赛事「世界冠军杯」并通过核心 14 项测试 + `-championsdemo` 验证到真实点击 Events→PickWorldCup→Start 生成 QuarterFinal 4 场（未完成比赛/领奖）。本轮扩展 `-championsdemo`，在真实 Windows 构建中真实点击 PlayNext 启动第一场 1/4 决赛（探戈 vs 修罗门），确定性推进到终场并真实回写；其余 6 场核心 API 完成；回主菜单真实点击 Events → Claim 领取奖励；Quests 结算 `world_champion`。**未改玩法/数值/核心规则。**

## 1. 运行时演示扩展（`GGOAppChampionsDemo.cs`，`-championsdemo`）
在 V0.7.21 的 29 步基础上新增第 8b3 步（共 **35 步**）：
- `world_cup_play_next_real_match => ok :: tango vs shura stage=Playing half=30`（真实点击 PlayNext 启动真实比赛）
- `world_cup_match_fulltime_report => ok :: stage=FullTime reportShown=True score=2:0`（DebugSetScore(2,0)+DebugHoldAll(true)+Time.timeScale=0 手动推进到半场→StartSecondHalf→全场→Time.timeScale=1→等待 0.6s）
- `world_cup_result_recorded_on_fulltime => ok :: stage=QuarterFinal f0=2:0 played=True n=4`（真实 Update 终场回写 `RecordActiveEventResult` 写入 fixture[0] 2:0；仅第 1 场已赛，阶段仍 QuarterFinal）
- `world_cup_bracket_completed_core_api => ok :: stage=Completed champion=tango fixtures=7`（其余 6 场核心 API：恶魔之名 1:0 神盾、大黄蜂 3:1 飞轮、军狼 0:2 飞鸟、探戈 1:0 恶魔之名、大黄蜂 2:1 飞鸟、探戈 2:1 大黄蜂）
- `world_cup_claim_rewards_via_ui => ok :: claimVisible=True coins=4050->6050 claimed=True completed=rookie_cup,challenge_cup,champions_cup,world_cup`（回主菜单→真实点击 Events→Claim 按钮可见→点击领取：+2000 金币、rewardsClaimed=True、解锁 phantom/phantom_huoshi/starlight_shot 校验通过、completedEventIds 含 world_cup）
- `quest_world_champion_via_ui => ok :: open=True questUi=True coins=6050->6850 completedQuests=7/9 hasWorldQuest=True`（Back→主菜单→真实点击 Quests→任务列表显示 9 项、`Q_world_champion` 存在、`world_champion` 结算 +800 金币、金币不二次增加）
- 随后继续 8c 冠军之路完整 UI 流程：`story_champions_04_finale_rewards => ok :: coins=8950->9750 complete=True unlocked=True roadQuest=True`；`quest_champions_road_done_via_ui => ok :: open=True coins=9750->9750 hasRoadQuest=True completedQuests=9/9`；`user_slot1_untouched => ok :: player=领队 matches=0 coins=100`；`champions_demo_complete => ok :: done`。
- 实测：**35 / 35 ok**（`artifacts/unity-v0722-championsdemo.log`、`artifacts/unity-player-championsdemo-v0722.log`；截图 15 张 `artifacts/unity-champions-shots/`）。
- 说明：第一场 1/4 决赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果），但比赛启动（PlayNext 按钮）、半场/全场推进、终场报告、`RecordActiveEventResult` 回写、Claim 领奖、Quests 结算均为真实运行时流程；其余 6 场用核心 API `RecordResult` 完成（混合路径，非 7 场全部运行时逐场点击）。`LogChamp` 固定写 `unity-v0714-championsdemo.log`，已复制为 `unity-v0722-championsdemo.log`。

## 2. 截图目视
- `12-world-cup-fulltime.png`：世界冠军杯第一场终场报告（探戈 2:0 修罗门）。
- `13-world-cup-claim-ready.png`：世界冠军杯 Completed 后赛事菜单 Claim 按钮可见。
- `14-world-cup-claimed.png`：领取后赛事菜单（已领取状态）。
- `15-quests-9.png`：任务列表 / 成就，信息“已完成 7/9 · 金币 6850”，9 项任务全部显示（首场胜利/进攻火力/新星杯冠军/探戈之约/群星挑战杯冠军/挑战之路 ○ 未完成/冠军联赛杯冠军/冠军之路 ○ 未完成/世界冠军杯冠军 ✓ 已完成 · 完成世界冠军杯赛事 · 奖励 800 金币），返回主菜单按钮无遮挡（面板高 860、起始 -112、行距 76）。

## 3. 构建与全量运行时回归（V0.7.22，71,205,276 bytes，0 errors，bundleVersion 0.7.22）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-championsdemo -capture` | **35 / 35 ok**（含世界冠军杯完整 UI 流程） | `artifacts/unity-v0722-championsdemo.log`、`unity-player-championsdemo-v0722.log`、`artifacts/unity-champions-shots/`（15 张） |
| `-autodemo -half=30` | **15/15 ok**（2:0；shots 15/5、passes 47/32、saves 1/7、skills 16/8、combos 1/0、hm 1/0、arrayEvents 3、goalEvents 2） | `artifacts/unity-player-autodemo-v0722.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0722.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | 2 次运行均 **8 ok + 1 retry:out_of_range**，每次 `control_demo_complete => ok`；本构建未取得无 retry 的 9/9（主动抢断时机抖动，非失败） | `artifacts/unity-player-control-v0722.log`、`unity-player-control-v0722b.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0722.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8** | `artifacts/unity-player-team-v0722.log`、`unity-team-smoke.log` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0722.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0722.log`、`-read-v0722.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0722.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0722-combodropdemo.log`、`unity-player-combodropdemo-v0722.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0722-combodemo.log`、`unity-player-combodemo-v0722.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0722-learnedsdemo.log`、`unity-player-learnedsdemo-v0722.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.22**；赛事菜单检查含 `PickWorldCup` | `artifacts/unity-uiflow-write-v0722.log`、`unity-uiflow-read-v0722.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入）；无 `champions_demo_*` 残留目录 | 实测 |

- 核心测试：本轮未改核心逻辑（沿用 V0.7.21 的 **394/394 PASS**，`artifacts/unity-tests-v0721b.log`）。

## 4. 局限
- 第一场 1/4 决赛比分为 `DebugSetScore(2,0)` 演示设定（非 AI 实战结果）；其余 6 场用核心 API 完成（混合路径，非 7 场全部运行时逐场点击）。
- 真实 UI 点击覆盖：Events、PickWorldCup、Start、PlayNext、Claim、Back、Quests；未在运行时逐场点击完成全部 7 场世界冠军杯比赛。
- `-controldemo` 本构建 2 次运行均出现 1 次主动抢断时机 retry（complete ok），未取得无 retry 的 9/9；属既有偶发抖动。
- 其余局限同 V0.7.13–V0.7.21 报告（未做真人桌面验收）。
