# 场景配置与视觉参数

> 对应需求书 §2.2 战台、§2.1 微型机器人、§6 绝招特效/音效、§10 场景模块。所有数值集中在 `src/config/arena.ts`、`src/config/teams.ts`、`src/config/skills.ts`、`src/render/GGOView.ts`、`src/render/RobotFactory.ts`、`src/render/SoundFX.ts`。

## 1. 战台与场地（`src/config/arena.ts`）

| 项 | 数值 | 来源/说明 |
|---|---|---|
| 战台外形 | 长 4.0m × 宽 1.5m × 高 0.7m | 需求书明确给定 |
| 草皮绘图区 | 3.6m × 1.2m（`PITCH.halfL=1.8, halfW=0.6`） | 工程假设；四周留 0.2m 台面边框放战箱插槽/灯带 |
| 物理围挡 | `halfL=1.97, halfW=0.72`（台沿内侧 0.03m） | 足球真实回弹；法向恢复 0.56、切向阻尼 0.82 |
| 围挡高度 | 0.045m 玻璃护栏 + 顶部金属压条/灯条 | 视觉；物理上对球按无限高围挡处理（防止高球飞出） |
| 球门 | 宽 0.42m（`halfWidth=0.21`）、高 0.16m、深 0.16m；门柱半径 0.012、横梁半径 0.010 | 工程假设；位于 x=±1.97 围挡平面，球网向后延伸至 ±2.13 |
| 足球 | 半径 0.025m（直径 5cm） | 与掌上机器人比例协调的微型比赛球；非 FIFA 标准尺寸 |
| 机器人 | 模型原始高约 0.186m × 渲染缩放 1.15 ≈ 0.214m | 掌上微型机器人；不采用大型人形 |
| 每侧战箱插槽 | 5 个，沿两条长边（z=±0.75 台沿）x=-1.24,-0.62,0,0.62,1.24 | 需求书「两侧分别设置 5 个战箱插槽」；主队近侧、客队远侧 |
| 入场通道 | 两端外侧斜坡轨道 + 发光导向条 + 台侧踏板 | 视觉叙事；本期球员开球直接落位，不做入场行走动画 |

### 1.1 线标（按真实 105m×68m 球场两轴分别缩放）

| 线标 | 公式 | 数值 |
|---|---|---|
| 中圈半径 | 9.15/105 × 3.6 | 0.3137m |
| 禁区深度 | 16.5/105 × 3.6 | 0.5657m |
| 禁区半宽 | 40.32/68 × 1.2 × 0.5 | 0.3558m |
| 球门区深度 | 5.5/105 × 3.6 | 0.1886m |
| 球门区半宽 | 18.32/68 × 1.2 × 0.5 | 0.1616m |
| 罚球点 | 11/105 × 3.6 | 0.3771m |
| 角球弧半径 | 1/105 × 3.6 | 0.0343m |
| 线宽 | `PITCH.lineWidth` | 0.016m |

线标由 `GGOView.buildPitchLines()` 用薄 BoxGeometry/RingGeometry 叠加在草皮上（非贴图），带微弱自发光；草皮本身是程序化 CanvasTexture（深祖母绿条纹 + 草丝噪点 + 轻微冷暖渐变）。

## 2. 3D 场景构成（`src/render/GGOView.ts`）

### 2.1 战台建模 `buildArena()`

- 台体：底部法兰盘（W+0.06 × L+0.06 × 0.025）、碳纤主台体（W-0.02 × L-0.02 × 0.5）、上檐装饰带、玻璃槽底座、草皮承托裙边；材质为碳黑/深金属 PBR（metalness 0.78–0.82，roughness 0.34–0.42）。
- 正面品牌灯箱：CanvasTexture 文字 `GGO · ARENA SERIES X` / `4.00 m × 1.50 m × 0.70 m / MICRO FOOTBALL ARENA`。
- 灯带：台体正面/背面金色水平切线（y=-0.155）与青色战术线（y=-0.6）；侧面短灯条；四角金属脚。
- 战箱插槽：每侧 5 个深色卡槽 + 队伍色 LED 条 + 迷你战箱（主队暖铜色/客队青蓝）+ 三道刻痕。
- 草皮：BoxGeometry 3.6×0.012×1.2，顶面 y≈0.002；四周深色 gutter 外圈。
- 围挡：长边透明玻璃 PlaneGeometry（opacity 0.15，emissive 青蓝）+ 顶部金属压条 + 金色/青色灯条；短边在门洞处留空，四角立柱 + 青色顶灯。
- 球门：门柱/横梁/后支撑杆（浅色金属 emissive 0.22）、半透明网格球网（CanvasTexture 网格，opacity 0.62）、门后队伍色发光条。
- 入场坡道：两端外侧碳纤斜坡 + 5 条青色发光踏板 + 四角小传感器桩。

### 2.2 环境与灯光

| 项 | 参数 |
|---|---|
| 背景/雾 | `#050A0E`，FogExp2 density 0.07；穹顶 BackSide `#071016` |
| 地面 | 半径 16m 圆形高反射深色地面（roughness 0.34, metalness 0.72），y=-0.7；同心光带（青/琥珀） |
| 背景灯点 | 半径 9.5m 圆柱内壁 CanvasTexture 虚化灯点（暖/冷随机），opacity 0.62；两侧灯柱 |
| HemisphereLight | `#A6CEE6` / `#15100B`，强度 0.30 |
| 主方向光 | `#F4F7FF`，强度 1.15，位置 (1.8,5.2,2.6)，2048² 阴影，正交范围 ±2.8/±2.2 |
| 冷轮廓光 | `#7BC8FF`，0.48，位置 (-3.0,2.4,-2.2) |
| 暖补光 | `#FFB25E`，0.34，位置 (1.2,0.8,-3.4) |
| 两盏 SpotLight | `#DDEEFF`，强度 7.5，距离 6，角度 0.75，半影 0.55，衰减 1.25；位置 (±1.15,2.4,0.4) |
| 环境贴图 | PMREM 从简易灯箱场景生成；`scene.environmentIntensity=0.34` |
| 色调映射 | ACESFilmic，exposure 1.0；输出 sRGB |
| Bloom | UnrealBloomPass strength 0.30（蓄力/绝招/进球时动态升至 ~0.6），radius 0.55，threshold 0.88 |
| 阴影 | PCFShadowMap（r188 中 PCFSoft 已移除）；`?lowfx=1` 时关闭阴影与 Bloom |

### 2.3 相机（`CAMERA_MODES`）

| id | 名称 | 位置/目标 | 说明 |
|---|---|---|---|
| `tactical` | 战术俯瞰（默认） | 位置约 (camFocusX, 3.12, 4.28)，目标 (camFocusX, -0.11, 0.02)，FOV 35.5 | 完整战台落在两侧面板之间；camFocusX 随球 x×0.2 轻微平移 |
| `follow` | 追球转播 | 位置 (fx+0.55, 1.62, 2.62+fz×0.25)，目标 (fx,0.1,fz×0.7)，FOV 40 | 平滑跟随球；适合看绝招弧线/门前攻防 |
| `free` | 场边直拍 | 位置 (0.25,1.42,4.38)，目标 (0,0.06,0)，FOV 35.5 | 低机位侧拍，呈现战台高度与机器人比例 |

相机阻尼 λ≈4.2（follow 3.6）；进球时轻微推近；技能/进球/门柱触发 `camShake` 衰减震动；鼠标拖拽 `orbitBy(dx,dy)` 在非 follow 模式限制 theta ±0.75、phi -0.25..0.45；`resetOrbit()` 复位。窄屏 `camera.zoom = clamp(aspect/1.6, 0.5, 1)`。

## 3. 微型机器人（`src/render/RobotFactory.ts`）

模型面向 +x，原始尺寸约 0.186m 高，渲染缩放 1.15。组成：

- 骨盆/磁浮底盘（CylinderGeometry 8 边）+ 发光裙环；
- 双足：髋球 + 大腿 + 小腿 + 轮足（球体轮胎 + 发光轮毂）+ 脚掌护甲；
- 流线躯干（缩放球体）+ 胸甲 + 胸口八面体能量核心 + 背部脊甲；
- 独立头盔（缩放球体）+ 深色面罩 + 发光目镜条 + 双眼镜头 + 头顶鳍；
- 双臂：肩球 + 上臂 Capsule + 前臂 Box + 臂刃（hue 色四棱锥）+ 侧身灯条；
- 位置特征：
  - `FWD` 前锋：两片后掠能量尾翼 + 鼻锥；
  - `MID` 中场：后置扫描天线 + 八面体信标 + 背部雷达盘；
  - `DEF` 后卫：双肩加厚装甲板 + 正面五边形盾板；
  - `GK` 门将：宽体面甲 + 头顶双角护盾。
- 头顶归属环 `baseRing`（Torus，选中时放大 1.24 并变亮白金色）；`exhaustPoints` 供 VFX 使用；`wheels` 用于滚动动画。
- 配色：球队 `colors`（primary/secondary/glow/chassis/dark）+ 球员 `avatar.hue` 生成臂刃/鳍片色；每名球员独立材质克隆（目镜/发光材质独立）。

动画（`GGOView.update`）：位置指数插值、朝向平滑（射门/蓄力时面向对方球门）、奔跑前倾 `lean`、身体浮动、车轮旋转、蓄力抖动/目镜增强、持球/选中光环、假阴影跟随。DOM 名牌显示号码/姓名/大脑状态（见 `Hud.updateMarkers`）。

## 4. 足球与 VFX

- 足球：SphereGeometry(0.025,32,24) 缩放 1.28；12 个五边形黑色贴片按正二十面体顶点分布；金色腰线；滚动旋转轴 = 速度垂直方向；球阴影随高度缩小变淡；持球/蓄力/绝招时球光晕与点光增强。
- 粒子池：`sparks` 64 个加法混合 Sprite；`confetti` 80 个普通混合 Sprite（进球彩带，重力 2.2、阻力 2、寿命 2.2–3.6s）。
- 扩散环：`spawnRing(x,z,color,y,r0,r1,lifeMs)`，用于绝招起手/出脚、进球、战术/阵型确认。
- 拖尾：`ballTrail` 26 段（普通射门/高速球淡金）；`skillTrail` 46 段（绝招双色宽拖尾，颜色由 `SkillDef.fx` 设置）。
- 事件驱动：`handleEvent(ev)` 处理 goal/post/save/skillCast/skillLaunch/skillEnd/tackle/foul/wall/kickoff/fullTime；`SoundFX.playSfxForEvent` 同步触发音效。

## 5. 音效（`src/render/SoundFX.ts`）

全部 WebAudio 程序化合成（Oscillator + 白噪声 Buffer + BiquadFilter + Gain 包络），无外部音频文件：

| 事件 | 合成特征 |
|---|---|
| UI 点击/确认 | 短正弦上滑 680→760Hz / 520→560 + 780→820Hz |
| 踢球 kick | 带通噪声 420→190Hz + 正弦 140→62Hz |
| 传球 pass | 带通噪声 700→320Hz + 190→95Hz |
| 射门 shot | 带通噪声 800→150Hz + 三角波 120→46Hz |
| 绝招蓄力 skillCast | 锯齿波 90→440Hz + 正弦 220→880Hz + 带通噪声 400→2400Hz，0.26s |
| 绝招出脚 skillLaunch | 低通噪声 3200→180Hz + 锯齿 880→150Hz + 正弦 1320→330Hz + 三角 220→55Hz + 带通 2200→700Hz |
| 进球 goal | 四音号角（392/523/659/784Hz）+ 观众欢呼带通/高通噪声 2s + 低频冲击 |
| 哨声 whistle | 2480→2780Hz 双音 + 2650→2520Hz 尾音 + 带通噪声 |
| 扑救 save | 带通噪声 520→210Hz + 160→70Hz + 392→330Hz |
| 门柱 post | 1420/2280/3670Hz 非谐泛音衰减 + 高通噪声 |
| 围挡 wall | 带通噪声 300→120Hz + 110→62Hz（仅速度 >1.8 触发） |
| 抢断/犯规/拦截/拒绝 | 对应噪声/三角/哨声/方波 |

首次用户交互 `unlockAudio()` 创建/恢复 AudioContext；`setAudioMuted` 控制主增益；`?lowfx=1` 不影响音效。

## 6. 视觉令牌（`src/render/palette.ts` / `src/styles.css`）

- 底色：`--ink #081016`、`--ink-deep #050A0E`、面板 `rgba(10,20,27,.78)`、描边 `#263B47` / `rgba(146,192,206,.16)`。
- 文字：`--text #EDF3EF`、`--text-dim #9AB0BA`、`--text-mute #5F7B88`。
- 强调：沙金 `--amber #FFC66B`、深金 `#E79A3B`；主队赤焰橙 `#FF6A2B` / `#FFD27A`；客队极光青 `#2FD4E0` / `#D6FBFF`；危险 `#FF6474`、良好 `#7FF0B4`。
- 字体：`--font-display: "Bahnschrift SemiCondensed","DIN Alternate","Bahnschrift","Microsoft YaHei UI","PingFang SC",sans-serif`；正文 `"Microsoft YaHei UI","Microsoft YaHei","PingFang SC","Noto Sans SC",sans-serif`；数字 `"Bahnschrift","DIN Alternate","Arial Narrow","Microsoft YaHei",sans-serif`。
- 布局：全屏 3D 场景为底；顶部记分牌；左侧战箱名单 + 选中战卡；右侧临场战术 + 阵型 + 对手实时分析（+ 预留战阵面板，900px 高度以下隐藏）；底部指令坞 + 战报流；DOM 名牌叠加层；暂停/中场/赛后覆盖层。响应式断点 1240 / 1020 / 760px。

## 7. 配置修改入口

| 想改什么 | 改哪里 |
|---|---|
| 战台/草皮/球门/足球/围挡尺寸 | `src/config/arena.ts` |
| 球员属性/个性/号码/名字/配色/默认首发 | `src/config/teams.ts` |
| 阵型槽位/职责 | `src/config/formations.ts` |
| 战术参数/持续时间/名称/说明 | `src/config/tactics.ts` |
| 绝招数值/弧线/能量/冷却/特效色/音效 id | `src/config/skills.ts` |
| 比赛时长选项 | `src/config/types.ts` 的 `MATCH_LENGTHS` |
| 机器人造型/比例 | `src/render/RobotFactory.ts`（`dims`、各部件） |
| 相机/灯光/Bloom/粒子/战台建模 | `src/render/GGOView.ts` |
| 音效合成 | `src/render/SoundFX.ts` |
| HUD 样式/布局 | `src/styles.css`（末尾有实测调校覆盖段） |
| 操作热键 | `src/main.ts` keydown 映射 + `src/ui/Hud.ts` `HOTKEYS` |
