# V0.7.12 阶段6 启动优化（二）：草皮贴图生成优化——GGOView.Build 803ms → 194ms（pitch 783ms → 174–178ms）

> 背景：V0.7.11 把 3D 视图构建延迟到首次进入部署/比赛（`EnsureView`），主菜单首帧 3.48s→2.63–2.82s；但 `GGOView.Build`≈0.82s 只是被延迟、未消除。本轮在 `GGOView.Build` 内加子阶段计时日志定位到 **`BuildPitch` 的 `MakePitchTexture(1024,640)` 独占 783ms**（其余子阶段各 1–4ms），并做了两项优化。**未改玩法/数值/核心规则。**

## 1. 定位：GGOView.Build 子阶段耗时（V0.7.12 优化前，`-uiflowdemo` 延迟路径首次进入部署时）
| 子阶段 | 耗时 |
|---|---|
| materialsRingTex（材质 + 环形贴图） | 4 ms |
| environment（灯光/地面/墙/地面环/品牌字） | 4 ms |
| arena | 2 ms |
| **pitch（`MakePitchTexture(1024,640)` + 草皮/地毯 Quad）** | **783 ms** |
| goals | 2 ms |
| boxes（10 个战箱 + TextMesh） | 2 ms |
| ball（球 + 拖尾 + 光 + 光环） | 2 ms |
| pools（140+18+8 对象池） | 2 ms |
| cameras（主/预览相机 + UpdateCamera） | 2 ms |
| **合计** | **≈803 ms** |

原因：`MakePitchTexture(1024,640)` 对 655,360 个像素逐像素计算 `Mathf.PerlinNoise` + 约 20 次 `SegDist`（含 `Mathf.Sqrt`），其中 12 次是禁区/球门区线段——绝大多数像素远离这些区域，却仍全部计算。

## 2. 优化（V0.7.12）
- **`MakePitchTexture` 早退**：禁区 6 条线段仅在 `ax > halfL - paDepth - 0.08f && az < paHalfW + 0.08f` 时计算；球门区 6 条线段仅在 `ax > halfL - gaDepth - 0.08f && az < gaHalfW + 0.08f` 时计算（0.08m 余量 > 线宽/2+0.012 的描边范围，远处线段不可能成为最小距离）。其余边界/中线/中圈/点球点/角球弧照常计算。
- **贴图分辨率 1024×640 → 768×480**（像素数 56%，RGBA32 内存 2.6MB→1.47MB；双线性过滤 + 10m 球场在 1600×900 下视觉差异小）。
- 新增 `GGO_VIEW_BUILD_PHASE <子阶段> ms=…` 日志（`GGOView.Build` 内 `Stopwatch`，仅日志）。
- 版本：bundleVersion **0.7.12**；Windows 构建 **71,179,164 bytes，0 errors**（`artifacts/unity-buildwin-v0712b.log`）。核心未改逻辑，沿用 V0.7.9 **352/352 PASS**（`artifacts/unity-tests-v079b.log`）。

## 3. 优化后实测（V0.7.12 构建，1600×900）
| 子阶段 | 优化前 | 优化后（uiflowdemo 延迟路径） | 优化后（perfdemo 演示模式） | 优化后（teamdemo） |
|---|---|---|---|---|
| materialsRingTex | 4 ms | 4 ms | — | — |
| environment | 4 ms | 4 ms | — | — |
| arena | 2 ms | 2 ms | — | — |
| **pitch** | **783 ms** | **174 ms** | **178 ms** | **178 ms** |
| goals | 2 ms | 1 ms | — | — |
| boxes | 2 ms | 2 ms | — | — |
| ball | 2 ms | 2 ms | — | — |
| pools | 2 ms | 3 ms | — | — |
| cameras | 2 ms | 2 ms | — | — |
| **GGOView.Build 合计** | **≈803 ms** | **≈194 ms** | ≈194 ms | ≈194 ms |

- **pitch 783ms → 174–178ms（−约 605ms，约 −77%）**；`GGOView.Build` 合计 ≈803ms → ≈194ms（−约 609ms，约 −76%）。
- 视觉检查：`artifacts/unity-team-shots/06-match-samba-vs-lions.png`（V0.7.12 构建 `-teamdemo -capture`）显示草皮条纹、边线/中线、中圈、禁区、球门区、点球点、角球弧均正常清晰，无可见异常（仅截图目视，未做真人视觉验收）。

## 4. 启动耗时影响（V0.7.12 构建）
| 场景 | 版本 | awakeDurationMs | firstUpdateRealtimeMs | firstFrameDeltaMs（首帧/maxMs） | 说明 |
|---|---|---|---|---|---|
| 正常启动（无演示参数） | V0.7.11 | 290 | 2827 | 2817 | 主菜单不构建视图 |
| 正常启动（无演示参数） | **V0.7.12** | **116** | **2636** | **2629** | `unity-player-normalstart-v0712.log`；9s 后进程存活、无异常 |
| `-uiflowdemo`（延迟路径） | V0.7.11 | 112 | 2635 | 2628 | — |
| `-uiflowdemo`（延迟路径） | **V0.7.12** | **111** | **2631** | **2623** | `unity-player-uiflow-write-v0712.log`；写 35/35 ok；首次进入部署时 `GGOView.Build`≈194ms |
| `-perfdemo`（演示模式，Awake 预构建） | V0.7.11 | 961 | 3481 | 3472 | buildSetup 872ms |
| `-perfdemo`（演示模式，Awake 预构建） | **V0.7.12** | **350** | **2870** | **2862** | buildSetup 含 EnsureView≈194ms；`unity-player-perfdemo-v0712.log` |
| `-camerademo`（演示模式，Awake 预构建） | V0.7.11 | 958 | 3476 | 3467 | buildSetup 870ms |
| `-camerademo`（演示模式，Awake 预构建） | **V0.7.12** | **351** | **2865** | **2857** | `unity-player-camerademo-v0712.log` |

- 正常启动首帧维持≈2.62–2.63s（主菜单不构建视图；与 V0.7.11 的 2.82s 差异主要来自 uiKit 首次 JIT 波动 194ms→约 40ms，单次测量）。
- **演示模式首帧也受益**：perfdemo 3472→2862ms（−610ms）、camerademo 3467→2857ms（−610ms），Awake 961/958→350/351ms——因为 `BuildSetup→EnsureView` 内的 `GGOView.Build` 从 ≈803ms 降到 ≈194ms。
- 首次进入部署/比赛的一次性视图构建卡顿从 ≈0.82s 降到 ≈0.19s（未消除，剩余为材质/环境/球门/战箱/球/对象池/相机等 1–4ms 级子阶段）。

## 5. V0.7.12 构建全量运行时回归（真实 Windows 构建，1600×900）
| 演示 | 结果 | 日志 |
|---|---|---|
| `-autodemo -half=30` | **15/15 ok**（3:1；shots 18/2、passes 29/42、saves 0/6、skills 20/6、combos 1/0、hm 1/0、arrayEvents 5、goalEvents 4） | `artifacts/unity-player-autodemo-v0712.log`、`unity-runtime-smoke.log` |
| `-featuredemo -capture` | **14/14 + complete** | `artifacts/unity-player-feature-v0712.log`、`unity-feature-smoke.log` |
| `-controldemo -capture` | **9/9**（无 retry） | `artifacts/unity-player-control-v0712.log`、`unity-control-smoke.log` |
| `-namedemo -capture` | **8/8** | `artifacts/unity-player-name-v0712.log`、`unity-name-smoke.log` |
| `-teamdemo -capture` | **8/8**（截图 11 张；草皮视觉正常） | `artifacts/unity-player-team-v0712.log`、`unity-team-smoke.log`、`artifacts/unity-team-shots/` |
| `-e2edemo` | **6/6** | `artifacts/unity-player-e2e-v0712.log`、`unity-e2e-smoke.log` |
| `-e2erestart=write/read` | **2/2**（两个真实进程） | `artifacts/unity-player-e2e-restart-write-v0712.log`、`-read-v0712.log`、`unity-e2e-restart.log` |
| `-curvedropdemo` | **9/9** | `artifacts/unity-player-curvedrop-v0712.log`、`unity-curvedrop-smoke.log` |
| `-combodropdemo -capture` | **9/9**（seed 20260866 脱手→第二波 gapTicks=22；seed 20260817 抱住→取消） | `artifacts/unity-v0712-combodropdemo.log`、`unity-player-combodropdemo-v0712.log` |
| `-combodemo -capture` | **8/8**（高弧线 0.811m、后续波排队=1、真实判定 1:0 后取消） | `artifacts/unity-v0712-combodemo.log`、`unity-player-combodemo-v0712.log` |
| `-learnedsdemo -capture` | **10/10**（复制术学习 cobra_shot → 点击底栏“复刻”按钮真实出脚 power 1.040、记录消耗） | `artifacts/unity-v0712-learnedsdemo.log`、`unity-player-learnedsdemo-v0712.log` |
| `-uiflowdemo` / `=read` | **35/35** / **13/13**；主菜单副标题显示 **V0.7.12**；写阶段走延迟视图路径（deferred=True） | `artifacts/unity-uiflow-write-v0712.log`、`unity-uiflow-read-v0712.log` |
| 性能（V0.7.12 构建） | `-perfdemo` 3 场 avgMs 16.72/16.70/16.71、steadyAvgMs **16.88/16.79/16.76**、steadyMaxMs 85.88、steadySamples 775/1661/2421、hitches 1/1/1、gcDelta 39/66/98、peakMem 12.0/16.1/16.4MB；`-camerademo` avgMs 23.71、maxMs 2856.85、samples 423、**steadyAvgMs 16.99**、steadyMaxMs 89.74、steadySamples 422、hitches 1、gcDelta 18、peakMem 11.5MB；均 complete ok | `artifacts/unity-perf-smoke-v0712.log`、`unity-camera-smoke-v0712.log` |
| 用户存档保护 | 全部演示后 slot1：玩家「领队」、matches=0、金币 100、仅 `unlock_tango` 任务、档案 2 条（未被写入） | 实测 |

## 6. 局限
- 草皮贴图分辨率由 1024×640 降到 768×480（像素数 56%）；仅通过 teamdemo 截图目视检查，未做真人视觉验收/多分辨率对比。
- 早退余量 0.08m 为经验值（大于线宽/2+0.012 描边范围）；未做逐像素与原实现的一致性对比测试。
- `GGOView.Build` 剩余 ≈194ms 未进一步优化；引擎初始化≈2.0s 与场景启动≈0.5s 不在本脚本控制内。
- 启动耗时为单次测量（正常启动 1 次、uiflowdemo 1 次、perfdemo/camerademo 各 1 次）；uiKit 首次 JIT 波动使正常启动 awakeDuration 116ms（V0.7.11 为 290ms）不宜直接比较。
