# GGO Final Regression Test Report（当前：V0.7.8 候选构建；下方保留 V0.7.1 历史记录）

## V0.7.8（2026-12-25，当前最新）
- 构建：Windows **V0.7.8**，Succeeded，0 errors，**71,175,068 bytes**（`artifacts/unity-buildwin-v078.log`）。
- 核心测试：**349/349 PASS**（`artifacts/unity-tests-v078c.log`；含 V0.7.8 新增 4 项 `V078AiCopyRuleTests`）。
- 运行时演示（V0.7.8 构建）：`-autodemo -half=30` **15/15**（3:0；shots 11/5、passes 45/34、saves 0/1、skills 19/7、combos 1/0、hm 1/0、arrayEvents 4、goalEvents 3）；`-featuredemo -capture` **14/14 + complete**；`-controldemo -capture` **9/9**（无 retry）；`-namedemo -capture` **8/8**；`-teamdemo -capture` **8/8**；`-e2edemo` **6/6**；`-e2erestart=write/read` **2/2**；`-curvedropdemo` **9/9**；`-uiflowdemo` 写 **35/35** / 读 **13/13**（副标题 V0.7.8）；`-combodemo -capture` **8/8**；`-learnedsdemo -capture` **10/10**；`-combodropdemo -capture` **9/9**（seed 20260866 门将脱手→0.18s 后第二波 comboWave；seed 20260817 抱住→取消）。
- 性能复测（V0.7.7 构建；V0.7.8 未改渲染/物理/音频）：`-perfdemo` 3 场 avgMs 16.73/16.72/16.71、maxMs 3482.49、peakMem 12.1/16.5/17.1MB；`-camerademo` avgMs 25.25、maxMs 3490.36；`-longperfdemo` 2×45s avgMs 16.75、gcDelta 192、peakMem 11.6MB；`-longperfdemo90` 2×90s avgMs 16.76、gcDelta 382、peakMem 11.6MB；全部 complete ok。
- 平衡复测（只测量未调参）：V0.7.7 15s 两 seed 840 场；V0.7.8 三臂 A/B 各 840 场（purposeful/on/off 合计 2207/2196/2218；wheel 157/128/161、shura 178/198/191）；V0.7.8 30s 两 seed 840 场（tango 266/PPG 2.375 居首、phantom 38/0.339 垫底；wheel 156/1.393、shura 181/1.616）；V0.7.9 阴性 A/B 已回退（0.35/1.0 与 purposeful 基线 SHA256 完全相同）。
- 用户存档保护：全部演示后 slot1 仍为玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条。
- **未完成**：真人在桌面 UI 上逐步人工点击的全流程验收与正式发布签字；阶段3 资料 BLOCKERS（6 队无独立战阵、领队/控制者/替补待核实）；本地提交领先 origin（代理不可达，push 待重试）。详见 `docs/GGO_Final_Acceptance_Report_V078.md`。
## 历史：V0.7.1 · 全部在当前 V0.7.0 候选构建上实跑

- 构建：Windows **V0.7.0**，Succeeded，0 errors，71,106,656 bytes（126 文件）。
- 核心测试：**302/302**（`artifacts/unity-core-tests.json`，V0.6.5 运行时起）。
- 演示（V0.7.0 构建）：
  - 自动演示 `-autodemo -capture -half=30`：**15/15 ok**（3:0；`unity-runtime-smoke.log`、`unity-player-autodemo-v070.log`）。
  - 补充演示 `-featuredemo -capture`：**14 项 ok + feature_demo_complete**（`unity-feature-smoke.log`、`unity-player-feature-v070.log`）。
  - 实时操控 `-controldemo -capture`：**9/9 ok**，主动抢断成功夺回球权（`unity-control-smoke.log`）。
  - 多球队 `-teamdemo -capture`：**8/8 ok**。
  - 姓名牌 `-namedemo -capture`：**8/8 ok**。
  - 端到端 `-e2edemo`：**6/6 ok**。
  - 真实退出重启 `-e2erestart=write/read`：**2/2 ok**（write_saved/read_restored；两次 `GGO_GROWTH loaded entries=79`、退出 `saved player count=12`）。
- 性能（V0.7.0 构建）：
  - 多场连续 `-perfdemo` 3 场 2×5s：match_1 16.78ms/gc42/11.9MB、match_2 16.72/gc76/16.4MB、match_3 16.73/gc111/16.4MB；`perf_demo_complete ok`；maxMs 3496.56 首帧。
  - 镜头切换 `-camerademo` 12 次：avgMs=25.21、maxMs=3503.98、gcDelta=17、peakMemMB=11.3；`camera_demo_complete ok`。
  - 2×45s `-longperfdemo`：avgMs=16.75、maxMs=3504.89、gcDelta=198、peakMemMB=11.8；`long_perf_complete ok`。
  - 2×90s `-longperfdemo90`：avgMs=16.80、maxMs=3493.60、gcDelta=378、peakMemMB=11.4；`long_perf90_complete ok`。
- 专项：技能熟练度 12/12（V0.6.1）；新队战阵 24/24（V0.6.5）；神盾射正率探测（V0.6.8）；抢断转化率探测（V0.6.9）；平衡矩阵（V0.6.6–V0.6.10）。
- 正常启动主菜单 8 秒无异常；数据校验 errors=[]（15 队/79 卡/96 技能/30 阵型/25 战阵/9 队带战阵）。
- **未完成**：真人在桌面 UI 上逐步人工点击的全流程验收（新游戏→选队→配置→比赛→指令/接管/释放→绝招→终场→成长→解锁→赛事→剧情→存档→退出→重启恢复）与正式发布签字；由 API 会话执行，无交互桌面人工条件。
