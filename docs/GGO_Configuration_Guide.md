# GGO Configuration Guide（V0.7.0 候选版）

## 运行环境
- Windows x64；Unity 2022.3.62f3c1 构建（内置前向渲染）；Direct3D 11。
- 可执行：[GGOArena.exe](../UnityProject/Build/GGOArena.exe)；同目录需保留 `GGOArena_Data/`、`MonoBleedingEdge/`、`UnityPlayer.dll`、`UnityCrashHandler64.exe`（整目录一起分发，或打包 `UnityProject/Build` 全目录，约 67.8MB / 126 文件）。

## 启动参数（可选，正常游玩无需）
| 参数 | 说明 |
|---|---|
| `-screen-fullscreen 0 -screen-width 1600 -screen-height 900` | 窗口化 1600×900 |
| `-logFile <路径>` | 指定 Player 日志输出 |
| `-half=<秒>`（或环境变量 `GGO_HALF_SECONDS`） | 覆盖部署界面半场秒数默认值 |
| `-autodemo` / `-featuredemo` / `-controldemo` / `-teamdemo` / `-namedemo` / `-e2edemo` / `-perfdemo` / `-camerademo` / `-longperfdemo` / `-longperfdemo90` | 自动演示/性能验收入口（仅这些入口绕过主菜单） |
| `-e2erestart=write` / `-e2erestart=read` | 真实退出-重启读写存档验收 |

## 游戏内配置
- 设置菜单（主菜单→设置）：主音量（100%/70%/40%）、音乐音量（100%/50%/0%）、音效音量（100%/50%/0%）、静音开/关、镜头（战术俯瞰/追球转播/场边直拍）、姓名牌开/关；修改即保存 slot1 并应用。
- 音频混音为程序化：`GGOAudioMix` 钳制 0..1，Menu/Match/Report 背景音乐按场景调整音高。

## 玩家设置与版本
- `PlayerSettings`: companyName=`GGO Prototype`，productName=`GGO 超智能足球`，bundleVersion=`0.7.12`。
- 主菜单副标题显示 `Application.version`（V0.7.12）。

## 存档位置
- Unity `Application.persistentDataPath`（Windows）：`%USERPROFILE%\AppData\LocalLow\GGO Prototype\GGO 超智能足球\`
- 文件：`ggo_save_<slot>.json`（当前只用 slot1；结构支持多存档）、`ggo_save_<slot>.json.bak`（上次保存的备份）、`ggo_growth.json`（旧版成长文件：仅在统一存档成长条目为空时迁移，保留原文件不删除）、`reports/report_seed<seed>.json`（比赛报告）。
- 存档字段：`version=1`（校验和覆盖）、`checksum`（SHA256）、`profile`（玩家 ID/名称/球队/战绩/金币/解锁/任务/剧情章节与节点/章节进度列表）、`settings`、`growth`（79 卡等级/XP/属性快照/技能熟练度/战卡历史）、`activeEvent`（赛事状态）、`teamArchives`（球队历史/收集）。

## 数据与资源
- 配置资源：`UnityProject/Assets/Resources/GGOConfigDatabase.asset`（15 队/79 卡/96 技能/6 领队/30 阵型/25 战阵）及 `Assets/Config/Generated/*` 子资产；运行时不依赖 Editor、不读取开发机临时文件；自动演示日志/报告仅在触发验收参数时写入 `artifacts/` 或 persistentDataPath。
- 重建数据：Unity 批处理 `GGO.EditorTools.GGOProjectBuilder.BuildAll`；校验/导出：`GGOTeamDataTools.ValidateAndLog` / `ExportTeamData`。

## 已知运行注意
- 首次启动约 3.5 秒首帧开销（主线程初始化/资源加载），之后稳定约 60fps（2×45/90s 实测 avgMs≈16.7）。
- 候选版尚非最终正式发布；部分球队数据标注待核实（见 GGO_Final_KnownIssues.md）。
