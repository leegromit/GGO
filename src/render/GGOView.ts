import * as THREE from 'three';
import { EffectComposer } from 'three/examples/jsm/postprocessing/EffectComposer.js';
import { RenderPass } from 'three/examples/jsm/postprocessing/RenderPass.js';
import { UnrealBloomPass } from 'three/examples/jsm/postprocessing/UnrealBloomPass.js';
import { OutputPass } from 'three/examples/jsm/postprocessing/OutputPass.js';
import { ARENA, GOAL, PITCH, CONTAINMENT } from '../config/arena';
import { FORMATION_BY_ID } from '../config/formations';
import { SKILL_BY_ID } from '../config/skills';
import type { GameMode, SkillDef, TacticId } from '../config/types';
import { attackDir, isKeeper, type PlayerState } from '../sim/player';
import { angleTo, clamp, clamp01, lerp, type V2 } from '../sim/math';
import type { Match, MatchStage } from '../sim/match';
import type { MatchEvent } from '../sim/events';
import { playSfxForEvent } from './SoundFX';
import { buildRobotModel, setRobotSelected, type RobotModel } from './RobotFactory';
import { PALETTE } from './palette';

/**
 * GGOArena 3D 呈现层：
 *  - 4.0m × 1.5m × 0.7m 桌面级高科技微缩战台，置于暗色实验舱/实验室台面环境中：碳纤台体、斜面玻璃围挡、
 *    草皮上正规比例线标（边线/中线/中圈/禁区/球门区/罚球点/角球弧/球门）。
 *  - 程序化原创微型 GGO 机器人（每名球员独立模型/配色/位置轮廓），脚下投影、选中光标、大脑状态气泡。
 *  - 纯表现：读取 Match 状态；不修改任何比赛判定。
 */

interface RobotVisual {
  p: PlayerState;
  model: RobotModel;
  group: THREE.Group;
  /** 标签 Sprite：号码+姓名+大脑模式 */
  label: THREE.Sprite;
  labelCanvas: HTMLCanvasElement;
  labelTex: THREE.CanvasTexture;
  labelDirtyKey: string;
  /** 脚下能量环（持球/能量条） */
  halo: THREE.Mesh;
  energyBar: THREE.Sprite;
  energyCanvas: HTMLCanvasElement;
  energyTex: THREE.CanvasTexture;
  shadow: MeshBlobShadow;
  baseHue: number;
  phaseOffset: number;
  wheelSpin: number;
  lean: number;
}

interface MeshBlobShadow {
  mesh: THREE.Mesh;
  size: number;
}

interface Particle {
  sprite: THREE.Sprite;
  vel: THREE.Vector3;
  life: number;
  maxLife: number;
  scale0: number;
  scale1: number;
  drag: number;
  gravity: number;
  active: boolean;
  color: string;
  fade: boolean;
}

interface TrailState {
  id: string;
  kind: 'ball' | 'skill' | 'spark';
  color: string;
  colorB: string;
  life: number;
  maxLife: number;
  width: number;
  sprites: { s: THREE.Sprite; life: number; maxLife: number }[];
  cursor: number;
  spawnAccum: number;
}

export interface CameraMode {
  id: string;
  label: string;
  hint: string;
}

export const CAMERA_MODES: CameraMode[] = [
  { id: 'tactical', label: '战术俯瞰', hint: '斜上方总览整个微缩战台，适合观察阵型、传球线路和指挥。' },
  { id: 'follow', label: '追球转播', hint: '镜头平滑跟随足球，低角度斜切，能看清绝招弧线和门前攻防。' },
  { id: 'free', label: '场边直拍', hint: '低机位侧拍全场，呈现战台高度与球员体积对比。' },
];

export class GGOView {
  readonly renderer: THREE.WebGLRenderer;
  readonly scene: THREE.Scene;
  readonly camera: THREE.PerspectiveCamera;
  readonly composer: EffectComposer;
  readonly bloom: UnrealBloomPass;
  readonly arenaGroup: THREE.Group;
  readonly robotsGroup: THREE.Group;
  readonly vfxGroup: THREE.Group;
  readonly labelGroup: THREE.Group;
  readonly ballMesh: THREE.Group;
  readonly ballShadow: THREE.Mesh;
  readonly ballGlow: THREE.Mesh;
  readonly ballLight: THREE.PointLight;
  readonly ballTrail: TrailState;
  readonly skillTrail: TrailState;
  readonly sparks: Particle[] = [];
  readonly confetti: Particle[] = [];
  readonly goalLights: THREE.PointLight[] = [];
  readonly stands: THREE.Group;
  readonly benchGroup: THREE.Group;
  private robotVisuals: Map<string, RobotVisual> = new Map();
  private currentMatch: Match | null = null;
  private labelTexCache: Map<string, string> = new Map();
  /** 相机 */
  cameraMode: CameraMode = CAMERA_MODES[0];
  private camPos = new THREE.Vector3(0, 3.12, 4.28);
  private camTarget = new THREE.Vector3(0, -0.11, 0.02);
  private camShake = 0;
  private camFocusX = 0;
  private manualOrbit = { theta: 0, phi: 0, radius: 0 };
  private isUserOrbiting = false;
  selectedId: string | null = null;
  hoveredId: string | null = null;
  /** 特效事件消费游标（由 App 喂事件；这样渲染与引擎解耦） */
  private elapsed = 0;
  private goalCelebrationMs = 0;
  private goalCelebrationTeam = 0;
  private skillChargeTime: Map<string, number> = new Map();
  private activeSkillTrailUntil = 0;
  reducedMotion = false;
  private arrowHelper: THREE.Group | null = null;
  private passPreviewLine: THREE.Line | null = null;
  private passPreviewTarget: string | null = null;
  private shotPreviewLine: THREE.Line | null = null;
  private shotPreviewDot: THREE.Mesh | null = null;
  private resizeObs: ResizeObserver | null = null;
  private envMapTex: THREE.Texture | null = null;
  /** 自由练习的五个能量门（仅视觉，不是判定碰撞箱） */
  private ringTargets: THREE.Mesh[] = [];
  private webglCanvas: HTMLCanvasElement;
  private width = 1280;
  private height = 720;
  private pixelRatio = 1;
  private lastFrameMs = 0;
  /** 低特效模式（?lowfx=1）：关闭 Bloom 与实时阴影，用于无 GPU 的自动化验收/低配设备 */
  readonly lowFx: boolean;

  constructor(canvas: HTMLCanvasElement) {
    this.webglCanvas = canvas;
    this.lowFx = typeof window !== 'undefined' && new URLSearchParams(window.location.search).has('lowfx');
    this.renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: false, powerPreference: 'high-performance' });
    this.pixelRatio = this.lowFx ? 1 : Math.min(window.devicePixelRatio || 1, 2);
    this.renderer.setPixelRatio(this.pixelRatio);
    this.renderer.outputColorSpace = THREE.SRGBColorSpace;
    this.renderer.toneMapping = THREE.ACESFilmicToneMapping;
    this.renderer.toneMappingExposure = 1.0;
    this.renderer.shadowMap.enabled = !this.lowFx;
    this.renderer.shadowMap.type = THREE.PCFShadowMap;

    this.scene = new THREE.Scene();
    this.scene.background = new THREE.Color('#050A0E');
    this.scene.fog = new THREE.FogExp2('#050A0E', 0.07);

    this.camera = new THREE.PerspectiveCamera(35.5, 16 / 9, 0.05, 60);
    this.camera.position.copy(this.camPos);
    this.camera.lookAt(this.camTarget);

    this.arenaGroup = new THREE.Group();
    this.robotsGroup = new THREE.Group();
    this.vfxGroup = new THREE.Group();
    this.labelGroup = new THREE.Group();
    this.stands = new THREE.Group();
    this.benchGroup = new THREE.Group();
    this.scene.add(this.arenaGroup, this.stands, this.benchGroup, this.robotsGroup, this.vfxGroup, this.labelGroup);

    this.setupLighting();
    this.buildLabEnvironment();
    this.buildArena();
    this.buildBenchArea();
    this.buildStandLights();

    // --- 足球 ---
    this.ballMesh = this.buildBall();
    this.ballMesh.scale.setScalar(1.28);
    this.scene.add(this.ballMesh);
    this.ballShadow = new THREE.Mesh(
      new THREE.CircleGeometry(0.043, 20),
      new THREE.MeshBasicMaterial({ color: '#000000', transparent: true, opacity: 0.38, depthWrite: false }),
    );
    this.ballShadow.rotation.x = -Math.PI / 2;
    this.ballShadow.position.y = 0.0009;
    this.arenaGroup.add(this.ballShadow);
    this.ballGlow = new THREE.Mesh(
      new THREE.SphereGeometry(0.055, 16, 12),
      new THREE.MeshBasicMaterial({ color: '#FFE0A0', transparent: true, opacity: 0, blending: THREE.AdditiveBlending, depthWrite: false }),
    );
    this.arenaGroup.add(this.ballGlow);
    this.ballLight = new THREE.PointLight('#FFDDA0', 0, 1.2, 2);
    this.arenaGroup.add(this.ballLight);

    // 后处理：轻微 Bloom 让霓虹发光元素有科技感
    this.composer = new EffectComposer(this.renderer);
    this.composer.addPass(new RenderPass(this.scene, this.camera));
    this.bloom = new UnrealBloomPass(new THREE.Vector2(1280, 720), 0.3, 0.55, 0.88);
    this.composer.addPass(this.bloom);
    this.composer.addPass(new OutputPass());

    this.ballTrail = this.createTrail('ball', 26, 0.22, 0.045, '#F6E7C8', '#FFD27A');
    this.skillTrail = this.createTrail('skill', 46, 0.55, 0.085, '#FFC26B', '#FF6A2B');

    this.initSparks();

    this.resizeObs = new ResizeObserver(() => this.resizeFromCanvas());
    if (canvas.parentElement) this.resizeObs.observe(canvas.parentElement);
    this.resizeFromCanvas();
  }

  // -------------------------------------------------------------------------
  //  场景搭建
  // -------------------------------------------------------------------------
  private setupLighting(): void {
    const hemi = new THREE.HemisphereLight('#A6CEE6', '#15100B', 0.3);
    this.scene.add(hemi);
    // 主光：从观众侧上方打下，给草皮和机器人明确阴影
    const key = new THREE.DirectionalLight('#F4F7FF', 1.15);
    key.position.set(1.8, 5.2, 2.6);
    key.castShadow = true;
    key.shadow.mapSize.set(2048, 2048);
    key.shadow.camera.left = -2.8;
    key.shadow.camera.right = 2.8;
    key.shadow.camera.top = 2.2;
    key.shadow.camera.bottom = -2.2;
    key.shadow.camera.near = 0.5;
    key.shadow.camera.far = 12;
    key.shadow.bias = -0.0006;
    this.scene.add(key);
    // 冷色轮廓光
    const rim = new THREE.DirectionalLight('#7BC8FF', 0.48);
    rim.position.set(-3.0, 2.4, -2.2);
    this.scene.add(rim);
    // 暖色低角度补光（台面反射的琥珀色）
    const warm = new THREE.DirectionalLight('#FFB25E', 0.34);
    warm.position.set(1.2, 0.8, -3.4);
    this.scene.add(warm);
    // 两盏球场照明筒灯（主队/客队各半场）
    for (const sx of [-1, 1]) {
      const spot = new THREE.SpotLight('#DDEEFF', 7.5, 6, 0.75, 0.55, 1.25);
      spot.position.set(sx * 1.15, 2.4, 0.4);
      spot.target.position.set(sx * 0.9, 0, 0);
      this.scene.add(spot, spot.target);
    }
  }

  private buildLabEnvironment(): void {
    // 暗色高反射地面（实验室/展台地面）
    const floorMat = new THREE.MeshStandardMaterial({ color: '#080F15', roughness: 0.34, metalness: 0.72 });
    const floor = new THREE.Mesh(new THREE.CircleGeometry(16, 48), floorMat);
    floor.rotation.x = -Math.PI / 2;
    floor.position.y = -ARENA.height;
    floor.receiveShadow = true;
    this.scene.add(floor);
    // 地面上的同心光带
    for (const [r, col, op] of [[1.9, '#1A4A63', 0.36], [2.25, '#D69745', 0.22], [2.9, '#11384B', 0.28], [4.6, '#194257', 0.33]] as [number, string, number][]) {
      const ring = new THREE.Mesh(
        new THREE.RingGeometry(r - 0.012, r, 96),
        new THREE.MeshBasicMaterial({ color: col, transparent: true, opacity: op, side: THREE.DoubleSide }),
      );
      ring.rotation.x = -Math.PI / 2;
      ring.position.y = -ARENA.height + 0.002;
      this.scene.add(ring);
    }
    // 远景球形穹顶（暗色，地平线轻微发光）
    const dome = new THREE.Mesh(
      new THREE.SphereGeometry(15, 36, 18),
      new THREE.MeshBasicMaterial({ color: '#071016', side: THREE.BackSide, fog: false }),
    );
    this.scene.add(dome);
    // 背景的极细环形灯带，模拟穹顶灯轨
    for (const x of [-4.2, 4.2]) {
      const pil = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.12, 5.6, 10, 1, true), new THREE.MeshBasicMaterial({ color: '#0D222F', fog: false }));
      pil.position.set(x, 1.7, -3.8);
      this.scene.add(pil);
      const strip = new THREE.Mesh(new THREE.BoxGeometry(0.026, 4.4, 0.01), new THREE.MeshBasicMaterial({ color: '#2B85A2', fog: false }));
      strip.position.set(x, 1.6, -3.73);
      this.scene.add(strip);
    }
    // 环境贴图：用 PMREM 从一个简单小场景生成，供金属材质反射
    const pmrem = new THREE.PMREMGenerator(this.renderer);
    const envScene = new THREE.Scene();
    envScene.background = new THREE.Color('#0B151D');
    const l1 = new THREE.Mesh(new THREE.BoxGeometry(6, 2.2, 0.2), new THREE.MeshBasicMaterial({ color: '#E7F5FF' }));
    l1.position.set(0, 4.2, 1);
    envScene.add(l1);
    const l2 = new THREE.Mesh(new THREE.BoxGeometry(0.3, 3.4, 5), new THREE.MeshBasicMaterial({ color: '#B56C2B' }));
    l2.position.set(4.2, 1.4, -1);
    envScene.add(l2);
    const l3 = new THREE.Mesh(new THREE.BoxGeometry(0.3, 3.4, 5), new THREE.MeshBasicMaterial({ color: '#2B8FB5' }));
    l3.position.set(-4.2, 1.4, -1);
    envScene.add(l3);
    const envTex = pmrem.fromScene(envScene, 0.04).texture;
    this.envMapTex = envTex;
    this.scene.environment = envTex;
    this.scene.environmentIntensity = 0.34;
    pmrem.dispose();
  }

  /** 战台：底座、台体、围挡、草皮+线标、球门。总尺寸严格对应 4.0×1.5×0.7m。 */
  private buildArena(): void {
    const G = this.arenaGroup;
    const L = ARENA.length;
    const W = ARENA.width;
    const H = ARENA.height;
    const topY = 0; // 草皮表面高度 = 0
    const bodyH = H - 0.045; // 台面以下高度（围挡以上另算）
    const carbon = new THREE.MeshStandardMaterial({ color: '#10161B', roughness: 0.36, metalness: 0.82 });
    const darkMetal = new THREE.MeshStandardMaterial({ color: '#1B2228', roughness: 0.42, metalness: 0.78 });
    const trimMat = new THREE.MeshStandardMaterial({ color: '#C28A42', roughness: 0.34, metalness: 0.86 });
    const emissiveAmber = new THREE.MeshStandardMaterial({ color: '#FFC66B', emissive: new THREE.Color('#FFB455'), emissiveIntensity: 2.1, roughness: 0.3, metalness: 0.2 });
    const emissiveCyan = new THREE.MeshStandardMaterial({ color: '#4AE3F0', emissive: new THREE.Color('#2FD4E0'), emissiveIntensity: 1.9, roughness: 0.3, metalness: 0.2 });

    // 1) 台体（倒角盒体）：顶宽 W×L，底座略内收，高 0.655m
    const plinthShape = new THREE.Shape();
    // 用 ExtrudeGeometry 沿 y 挤出？更简单：堆叠多个 BoxGeometry + 倒角环
    const tierSpecs: { w: number; l: number; h: number; y: number; mat: THREE.Material }[] = [
      { w: W + 0.06, l: L + 0.06, h: 0.025, y: -bodyH, mat: darkMetal }, // 底部法兰盘
      { w: W - 0.02, l: L - 0.02, h: 0.5, y: -bodyH + 0.025, mat: carbon }, // 主台体
      { w: W + 0.018, l: L + 0.018, h: 0.045, y: -0.16, mat: darkMetal }, // 上檐装饰带
      { w: W + 0.032, l: L + 0.032, h: 0.034, y: -0.105, mat: darkMetal }, // 玻璃槽底座
      { w: W + 0.024, l: L + 0.024, h: 0.06, y: -0.072, mat: carbon }, // 草皮承托裙边
    ];
    for (const t of tierSpecs) {
      const m = new THREE.Mesh(new THREE.BoxGeometry(t.l, t.h, t.w), t.mat);
      m.position.set(0, t.y + t.h / 2, 0);
      m.castShadow = true;
      m.receiveShadow = true;
      G.add(m);
      void plinthShape;
    }
    // 台体正面的品牌灯箱（朝镜头 +z 的宽面）
    const brandPlate: THREE.Mesh = new THREE.Mesh(new THREE.BoxGeometry(1.1, 0.15, 0.012), new THREE.MeshStandardMaterial({ color: '#0C1318', roughness: 0.28, metalness: 0.6, emissive: new THREE.Color('#0E1B23'), emissiveIntensity: 0.6 }));
    brandPlate.position.set(0, -0.36, W / 2 - 0.004);
    G.add(brandPlate);
    const brandCanvas = document.createElement('canvas');
    brandCanvas.width = 1024;
    brandCanvas.height = 144;
    const bx = brandCanvas.getContext('2d')!;
    bx.fillStyle = '#0A1218';
    bx.fillRect(0, 0, 1024, 144);
    bx.strokeStyle = '#3C5D6D';
    bx.lineWidth = 3;
    bx.beginPath(); bx.moveTo(26, 26); bx.lineTo(998, 26); bx.moveTo(26, 118); bx.lineTo(998, 118); bx.stroke();
    bx.fillStyle = '#FFC66B';
    bx.font = '700 62px "Arial Narrow", "Impact", "Microsoft YaHei", sans-serif';
    bx.textAlign = 'center';
    bx.textBaseline = 'middle';
    bx.letterSpacing = '5px';
    bx.fillText('GGO  ·  ARENA SERIES X', 512, 72);
    bx.fillStyle = '#5D8A9C';
    bx.font = '600 18px "Microsoft YaHei", sans-serif';
    bx.letterSpacing = '2px';
    bx.fillText('4.00 m × 1.50 m × 0.70 m  /  MICRO FOOTBALL ARENA', 512, 104);
    const brandTex = new THREE.CanvasTexture(brandCanvas);
    brandTex.colorSpace = THREE.SRGBColorSpace;
    brandPlate.material = new THREE.MeshBasicMaterial({ map: brandTex, toneMapped: false });
    brandPlate.geometry.dispose();
    brandPlate.geometry = new THREE.PlaneGeometry(0.9, 0.126);
    brandPlate.position.z = W / 2 + 0.002;
    G.add(brandPlate);

    // 2) 台体周边灯带：金色水平切线 + 青色战术线
    for (const y of [-0.155, -0.6]) {
      const strip = new THREE.Mesh(new THREE.BoxGeometry(L + 0.02, 0.007, 0.006), y === -0.155 ? emissiveAmber : emissiveCyan);
      strip.position.set(0, y, W / 2 + 0.018);
      G.add(strip);
      const stripBack = strip.clone();
      stripBack.position.z = -W / 2 - 0.018;
      G.add(stripBack);
    }
    for (const sx of [-1, 1]) {
      const sideStrip = new THREE.Mesh(new THREE.BoxGeometry(0.006, 0.007, W + 0.02), emissiveAmber);
      sideStrip.position.set(sx * (L / 2 + 0.016), -0.155, 0);
      G.add(sideStrip);
      const sideStrip2 = new THREE.Mesh(new THREE.BoxGeometry(0.006, 0.006, W * 0.55), emissiveCyan);
      sideStrip2.position.set(sx * (L / 2 + 0.022), -0.6, 0);
      G.add(sideStrip2);
    }
    // 台脚支撑（四角）
    for (const sx of [-1, 1]) for (const sz of [-1, 1]) {
      const foot = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.065, 0.04, 16), trimMat);
      foot.position.set(sx * (L / 2 - 0.22), -H - 0.018, sz * (W / 2 - 0.14));
      G.add(foot);
    }
    // 前沿的 5 个战箱插槽（每侧 5 个：主队前沿 5、客队后沿 5）——可见的卡槽 + 队伍色指示灯
    for (const side of [0, 1]) {
      const zside = side === 0 ? W / 2 : -W / 2; // 主队侧在 +z（镜头近侧），客队 -z
      for (let i = 0; i < ARENA.slotCountPerSide; i++) {
        const x = (i - 2) * 0.62;
        const slotFrame = new THREE.Mesh(new THREE.BoxGeometry(0.15, 0.085, 0.012), new THREE.MeshStandardMaterial({ color: '#111A20', roughness: 0.3, metalness: 0.8 }));
        slotFrame.position.set(x, -0.29, zside + (side === 0 ? 0.006 : -0.006));
        G.add(slotFrame);
        const led = new THREE.Mesh(new THREE.BoxGeometry(0.11, 0.008, 0.014), side === 0 ? emissiveAmber : emissiveCyan);
        led.position.set(x, -0.26, zside + (side === 0 ? 0.010 : -0.010));
        G.add(led);
        // 卡槽里的迷你战箱（装入状态）：金属小盒 + 编号灯
        const box = new THREE.Mesh(
          new THREE.BoxGeometry(0.125, 0.058, 0.02),
          new THREE.MeshStandardMaterial({ color: side === 0 ? '#3A2417' : '#15313A', roughness: 0.38, metalness: 0.72, emissive: new THREE.Color(side === 0 ? '#3A1B08' : '#0B2E36'), emissiveIntensity: 0.8 }),
        );
        box.position.set(x, -0.3, zside + (side === 0 ? 0.017 : -0.017));
        box.name = `slot-${side}-${i}`;
        G.add(box);
        const dot = new THREE.Mesh(new THREE.BoxGeometry(0.038, 0.007, 0.022), side === 0 ? emissiveAmber : emissiveCyan);
        dot.position.set(x + 0.03, -0.3, zside + (side === 0 ? 0.028 : -0.028));
        G.add(dot);
        // 战箱侧面的三道刻痕
        for (let k = 0; k < 3; k++) {
          const slit = new THREE.Mesh(new THREE.BoxGeometry(0.006, 0.03, 0.022), carbon);
          slit.position.set(x - 0.04 + k * 0.014, -0.3, zside + (side === 0 ? 0.028 : -0.028));
          G.add(slit);
        }
      }
    }

    // 3) 草皮：深青绿科技感合成草毯 + 微纹理（用程序化 CanvasTexture 生成，非官方素材）
    const turfTex = this.makeTurfTexture();
    const turf = new THREE.Mesh(new THREE.BoxGeometry(PITCH.halfL * 2, 0.012, PITCH.halfW * 2), new THREE.MeshStandardMaterial({ map: turfTex, roughness: 0.86, metalness: 0.05, color: '#FFFFFF' }));
    turf.position.set(0, -0.004, 0);
    turf.receiveShadow = true;
    G.add(turf);
    // 草皮四周的深色外圈（围挡内侧边距，宽 0.15m 等）
    const gutterMat = new THREE.MeshStandardMaterial({ color: '#0B1216', roughness: 0.42, metalness: 0.55 });
    const rimW = 0.02;
    for (const sz of [-1, 1]) {
      const g = new THREE.Mesh(new THREE.BoxGeometry(L, 0.004, (W - PITCH.halfW * 2) / 2 - rimW), gutterMat);
      g.position.set(0, 0.001, sz * (PITCH.halfW + (W - PITCH.halfW * 2) / 4));
      g.receiveShadow = true;
      G.add(g);
    }
    for (const sx of [-1, 1]) {
      const g = new THREE.Mesh(new THREE.BoxGeometry((L - PITCH.halfL * 2) / 2 - rimW, 0.004, PITCH.halfW * 2), gutterMat);
      g.position.set(sx * (PITCH.halfL + (L - PITCH.halfL * 2) / 4), 0.001, 0);
      g.receiveShadow = true;
      G.add(g);
    }
    // 草皮上叠加真实线标（贴在地面上方 0.0008 的平面几何，方便 Shadow）
    this.buildPitchLines();

    // 4) 围挡：四边低矮斜切玻璃护栏 + 顶部能量灯条 + 立柱
    const glassMat = new THREE.MeshPhysicalMaterial({
      color: '#8ED9EA', metalness: 0, roughness: 0.08, transmission: 0, transparent: true, opacity: 0.15,
      side: THREE.DoubleSide, depthWrite: false, emissive: new THREE.Color('#1A5C70'), emissiveIntensity: 0.35,
    });
    const glassEdgeMat = new THREE.MeshStandardMaterial({ color: '#9ADBE8', metalness: 0.4, roughness: 0.18, transparent: true, opacity: 0.55 });
    const railH = ARENA.rimHeight;
    const rimT = ARENA.rimThickness;
    // 四边玻璃墙（球门处留有球网开口；围挡碰撞是隐式墙壁，球网嵌在玻璃外侧）
    // 长边（沿 x）：完整玻璃墙 + 顶部灯条
    for (const sz of [-1, 1]) {
      const wall = new THREE.Mesh(new THREE.PlaneGeometry(PITCH.halfL * 2 + 0.04, railH), glassMat);
      wall.position.set(0, railH / 2 + 0.01, sz * (PITCH.halfW + 0.02));
      wall.rotation.y = 0;
      G.add(wall);
      // 顶部金属压条
      const topRail = new THREE.Mesh(new THREE.BoxGeometry(L - 0.01, 0.012, 0.028), darkMetal);
      topRail.position.set(0, railH + 0.012, sz * (W / 2 - 0.018));
      G.add(topRail);
      // 灯条：沿围挡内侧发出沙金/青色细线
      const lightLine = new THREE.Mesh(new THREE.BoxGeometry(L - 0.12, 0.007, 0.01), emissiveAmber);
      lightLine.position.set(0, railH - 0.003, sz * (W / 2 - 0.036));
      G.add(lightLine);
      // 玻璃上沿倒角光带
      const lightLine2 = new THREE.Mesh(new THREE.BoxGeometry(L - 0.1, 0.003, 0.004), emissiveCyan);
      lightLine2.position.set(0, railH - 0.018, sz * (W / 2 - 0.03));
      G.add(lightLine2);
      void glassEdgeMat;
    }
    // 短边（沿 z）：门洞内没有玻璃阻挡，其余段有；简化：门洞宽 = GOAL.halfWidth*2 + 0.03
    for (const sx of [-1, 1]) {
      const mouthHalf = GOAL.halfWidth + 0.012;
      const segHalf = (PITCH.halfW + 0.02 - mouthHalf) / 2;
      for (const sz of [-1, 1]) {
        const wall = new THREE.Mesh(new THREE.PlaneGeometry(segHalf * 2, railH), glassMat);
        wall.rotation.y = Math.PI / 2;
        wall.position.set(sx * (PITCH.halfL + 0.02), railH / 2 + 0.01, sz * (mouthHalf + segHalf));
        G.add(wall);
        const rail = new THREE.Mesh(new THREE.BoxGeometry(0.028, 0.012, segHalf * 2), darkMetal);
        rail.position.set(sx * (L / 2 - 0.018), railH + 0.012, sz * (mouthHalf + segHalf));
        G.add(rail);
        const ll = new THREE.Mesh(new THREE.BoxGeometry(0.01, 0.007, segHalf * 2 - 0.06), emissiveAmber);
        ll.position.set(sx * (L / 2 - 0.036), railH - 0.003, sz * (mouthHalf + segHalf));
        G.add(ll);
      }
      // 四角立柱
      for (const sz of [-1, 1]) {
        const post = new THREE.Mesh(new THREE.CylinderGeometry(0.018, 0.021, railH + 0.025, 10), darkMetal);
        post.position.set(sx * (L / 2 - 0.018), (railH + 0.025) / 2 + 0.003, sz * (W / 2 - 0.018));
        G.add(post);
        const cap = new THREE.Mesh(new THREE.SphereGeometry(0.011, 8, 6), emissiveCyan);
        cap.position.set(sx * (L / 2 - 0.018), railH + 0.033, sz * (W / 2 - 0.018));
        G.add(cap);
      }
    }
    // 球门（两端对称，开口朝向场内）
    this.buildGoal(-1);
    this.buildGoal(1);

    // 5) 球员入场通道：战台两端外侧斜坡式透明轨道 + 发光导向箭头（纯场景设备）
    for (const sx of [-1, 1]) {
      for (const sz of [-1, 1]) {
        const tunnelMat = new THREE.MeshStandardMaterial({ color: '#13262F', roughness: 0.3, metalness: 0.75, transparent: true, opacity: 0.92 });
        const rail = new THREE.Mesh(new THREE.BoxGeometry(0.26, 0.022, 0.065), tunnelMat);
        rail.position.set(sx * (L / 2 + 0.135), -0.055, sz * (W / 2 - 0.13));
        rail.rotation.z = sx * 0.14;
        G.add(rail);
        const chev = new THREE.Mesh(new THREE.BoxGeometry(0.055, 0.008, 0.18), emissiveCyan);
        chev.position.set(sx * (L / 2 + 0.075), -0.04, sz * (W / 2 + 0.08));
        chev.rotation.z = sx * 0.14;
        G.add(chev);
      }
    }
    // 台侧的运动员通道：两端各有 0.5m 宽的黑色坡道延伸至场边，带小踏板
    for (const sx of [-1, 1]) {
      const ramp = new THREE.Mesh(new THREE.BoxGeometry(0.52, 0.012, 0.3), carbon);
      ramp.position.set(sx * (L / 2 + 0.27), -0.075, 0);
      ramp.rotation.z = sx * 0.1;
      ramp.castShadow = true;
      G.add(ramp);
      for (let k = 0; k < 5; k++) {
        const tick = new THREE.Mesh(new THREE.BoxGeometry(0.012, 0.003, 0.19), emissiveCyan);
        tick.position.set(sx * (L / 2 + 0.09 + k * 0.062), -0.044 - k * 0.007, 0);
        tick.rotation.z = sx * 0.1;
        G.add(tick);
      }
    }

    // 6) 草皮四角的小型战术传感器桩（装饰）
    for (const sx of [-1, 1]) for (const sz of [-1, 1]) {
      const beacon = new THREE.Mesh(new THREE.CylinderGeometry(0.014, 0.02, 0.016, 8), darkMetal);
      beacon.position.set(sx * (PITCH.halfL + 0.04), 0.008, sz * (PITCH.halfW + 0.05));
      G.add(beacon);
      const dot = new THREE.Mesh(new THREE.SphereGeometry(0.006, 8, 6), emissiveCyan);
      dot.position.set(sx * (PITCH.halfL + 0.04), 0.021, sz * (PITCH.halfW + 0.05));
      G.add(dot);
    }
  }

  private makeTurfTexture(): THREE.CanvasTexture {
    const c = document.createElement('canvas');
    c.width = 1024;
    c.height = 512;
    const g = c.getContext('2d')!;
    // 深祖母绿合成草毯：横向轻微条纹 + 细噪点 + 中圈/禁区处淡淡明暗变化
    g.fillStyle = '#0A2B25';
    g.fillRect(0, 0, 1024, 512);
    const stripes = 8;
    for (let i = 0; i < stripes; i++) {
      g.fillStyle = i % 2 === 0 ? '#0B3129' : '#092620';
      g.fillRect((i / stripes) * 1024, 0, 1024 / stripes, 512);
    }
    // 草丝纤维纹理
    const rng = (() => { let s = 1337; return () => { s = (s * 16807) % 2147483647; return (s & 0xffff) / 0xffff; }; })();
    for (let i = 0; i < 9000; i++) {
      const x = rng() * 1024, y = rng() * 512;
      const len = 2 + rng() * 5;
      const a = 0.035 + rng() * 0.06;
      g.strokeStyle = rng() < 0.5 ? `rgba(140,255,210,${a})` : `rgba(0,20,16,${a * 1.6})`;
      g.lineWidth = 0.8 + rng() * 0.8;
      g.beginPath();
      g.moveTo(x, y);
      g.lineTo(x + (rng() - 0.5) * 2, y - len);
      g.stroke();
    }
    // 场地中线两侧的淡淡光晕（精确线标由几何体绘制）
    const grad = g.createLinearGradient(0, 0, 0, 512);
    grad.addColorStop(0, 'rgba(110,230,220,0.03)');
    grad.addColorStop(0.5, 'rgba(0,0,0,0)');
    grad.addColorStop(1, 'rgba(255,190,110,0.035)');
    g.fillStyle = grad;
    g.fillRect(0, 0, 1024, 512);
    const tex = new THREE.CanvasTexture(c);
    tex.colorSpace = THREE.SRGBColorSpace;
    tex.anisotropy = 8;
    return tex;
  }

  /** 正规比例球场线标：边线、中线、中圈、禁区、球门区、罚球点、角球弧。用叠加的细条/环绘制，带微弱发光。 */
  private buildPitchLines(): void {
    const G = this.arenaGroup;
    const lineMat = new THREE.MeshStandardMaterial({ color: '#DCEFE4', emissive: new THREE.Color('#BFE8D8'), emissiveIntensity: 0.22, roughness: 0.6, metalness: 0 });
    const w = PITCH.lineWidth;
    const L = PITCH.halfL;
    const W = PITCH.halfW;
    const y = 0.0012;
    const addLine = (x: number, z: number, sx: number, sz: number) => {
      const m = new THREE.Mesh(new THREE.BoxGeometry(sx, 0.0016, sz), lineMat);
      m.position.set(x, y, z);
      m.renderOrder = 2;
      G.add(m);
    };
    // 边线（上下两条完整的长边）
    addLine(0, W, L * 2, w);
    addLine(0, -W, L * 2, w);
    // 底线（两端，门洞内留空）
    for (const sx of [-1, 1]) {
      const outside = W - GOAL.halfWidth - (w / 2);
      for (const sz of [-1, 1]) addLine(sx * L, sz * (GOAL.halfWidth + outside / 2), w, outside);
      // 门柱之间的球门线
      addLine(sx * L, 0, w * 0.6, GOAL.halfWidth * 2 - w * 0.5);
    }
    // 中线
    addLine(0, 0, w, W * 2);
    // 中圈
    const circleGeo = new THREE.RingGeometry(PITCH.centerCircleR - w * 0.5, PITCH.centerCircleR + w * 0.5, 72);
    const circle = new THREE.Mesh(circleGeo, lineMat);
    circle.rotation.x = -Math.PI / 2;
    circle.position.y = y;
    G.add(circle);
    const centerSpot = new THREE.Mesh(new THREE.CircleGeometry(0.03, 24), lineMat);
    centerSpot.rotation.x = -Math.PI / 2;
    centerSpot.position.y = y;
    G.add(centerSpot);
    // 禁区、球门区、罚球点、弧顶、角球弧
    for (const sx of [-1, 1]) {
      const dpa = PITCH.penaltyAreaDepth;
      const wpa = PITCH.penaltyAreaHalfW;
      const innerX = sx * (L - dpa);
      // 平行于底线的两条短边（上下）
      addLine(sx * (L - dpa / 2), wpa, w, w); // 右/左角的小块转角（用完整横线组合）
      addLine(sx * (L - dpa / 2), -wpa, w, w);
      // 罚球区前沿（平行底线，长 2*wpa）
      addLine(innerX, 0, w, wpa * 2);
      // 禁区两侧连线（垂直于底线）
      addLine(sx * (L - dpa / 2), wpa, dpa, w);
      addLine(sx * (L - dpa / 2), -wpa, dpa, w);
      // 球门区
      const dga = PITCH.goalAreaDepth;
      const wga = PITCH.goalAreaHalfW;
      addLine(sx * (L - dga / 2), wga, dga, w);
      addLine(sx * (L - dga / 2), -wga, dga, w);
      addLine(sx * (L - dga), 0, w, wga * 2);
      // 罚球点
      const spot = new THREE.Mesh(new THREE.CircleGeometry(0.014, 14), lineMat);
      spot.rotation.x = -Math.PI / 2;
      spot.position.set(sx * (L - PITCH.penaltySpot), y, 0);
      G.add(spot);
      // 弧顶（面向场内的一小段圆弧，圆心在罚球点）
      const arcR = (9.15 / 105) * 3.6;
      const arc = new THREE.Mesh(new THREE.RingGeometry(arcR - w * 0.5, arcR + w * 0.5, 32, 1, sx > 0 ? Math.PI * 0.72 : -Math.PI * 0.28, Math.PI * 0.56), lineMat);
      arc.rotation.x = -Math.PI / 2;
      arc.position.set(sx * (L - PITCH.penaltySpot), y, 0);
      G.add(arc);
      // 角球弧
      for (const sz of [-1, 1]) {
        const arcGeo = new THREE.RingGeometry(PITCH.cornerArcR - w * 0.5, PITCH.cornerArcR + w * 0.5, 16, 1, 0, Math.PI / 2);
        const ca = new THREE.Mesh(arcGeo, lineMat);
        ca.rotation.x = -Math.PI / 2;
        // 旋转让 1/4 弧朝向场内
        ca.rotation.z = sx > 0 ? (sz > 0 ? Math.PI : Math.PI / 2) : (sz > 0 ? -Math.PI / 2 : 0);
        ca.position.set(sx * L, y, sz * W);
        G.add(ca);
      }
    }
  }

  private buildGoal(side: -1 | 1): void {
    const G = this.arenaGroup;
    const gx = side * CONTAINMENT.halfL;
    const postMat = new THREE.MeshStandardMaterial({ color: '#EEF6F4', roughness: 0.24, metalness: 0.55, emissive: new THREE.Color('#C5E9E4'), emissiveIntensity: 0.22 });
    // 门柱（竖圆柱），门框立柱半径按 GOAL.postRadius
    for (const sz of [-1, 1]) {
      const post = new THREE.Mesh(new THREE.CylinderGeometry(GOAL.postRadius, GOAL.postRadius, GOAL.height, 12), postMat);
      post.position.set(gx, GOAL.height / 2, sz * GOAL.halfWidth);
      G.add(post);
      // 后网支撑杆（斜向后下方）
      const support = new THREE.Mesh(new THREE.CylinderGeometry(0.004, 0.005, Math.hypot(GOAL.depth, GOAL.height - 0.01), 6), postMat);
      support.position.set(gx + side * GOAL.depth / 2, (GOAL.height + 0.005) / 2, sz * GOAL.halfWidth);
      support.rotation.z = side * Math.atan2(GOAL.depth, GOAL.height);
      G.add(support);
    }
    // 横梁
    const bar = new THREE.Mesh(new THREE.CylinderGeometry(GOAL.crossbarRadius, GOAL.crossbarRadius, GOAL.halfWidth * 2 + GOAL.postRadius * 2, 12), postMat);
    bar.rotation.x = Math.PI / 2;
    bar.position.set(gx, GOAL.height, 0);
    G.add(bar);
    // 球网：半透明白色网格（CanvasTexture 带 alpha 的网格）
    const netTex = this.makeNetTexture();
    const netMat = new THREE.MeshBasicMaterial({ map: netTex, transparent: true, opacity: 0.62, side: THREE.DoubleSide, depthWrite: false, color: '#DDF6FF' });
    const back = new THREE.Mesh(new THREE.PlaneGeometry(GOAL.halfWidth * 2, GOAL.height), netMat);
    back.rotation.y = side > 0 ? -Math.PI / 2 : Math.PI / 2;
    back.position.set(gx + side * GOAL.depth, GOAL.height / 2, 0);
    G.add(back);
    // 网顶 + 两侧
    const top = new THREE.Mesh(new THREE.PlaneGeometry(GOAL.depth, GOAL.halfWidth * 2), netMat);
    top.rotation.x = -Math.PI / 2;
    top.position.set(gx + side * GOAL.depth / 2, GOAL.height - 0.002, 0);
    G.add(top);
    for (const sz of [-1, 1]) {
      const snet = new THREE.Mesh(new THREE.PlaneGeometry(GOAL.depth, GOAL.height), netMat);
      snet.position.set(gx + side * GOAL.depth / 2, GOAL.height / 2, sz * GOAL.halfWidth);
      G.add(snet);
    }
    // 门框后方的发光立柱标识（队伍进攻方向指示）
    const goalGlow = new THREE.Mesh(
      new THREE.BoxGeometry(0.018, 0.004, GOAL.halfWidth * 2),
      new THREE.MeshStandardMaterial({ color: side > 0 ? '#FFD27A' : '#67E8F9', emissive: new THREE.Color(side > 0 ? '#FF8A3D' : '#2FD4E0'), emissiveIntensity: 1.4, roughness: 0.3 }),
    );
    goalGlow.position.set(gx + side * (GOAL.depth + 0.012), 0.008, 0);
    G.add(goalGlow);
  }

  private makeNetTexture(): THREE.CanvasTexture {
    const c = document.createElement('canvas');
    c.width = 128;
    c.height = 128;
    const g = c.getContext('2d')!;
    g.clearRect(0, 0, 128, 128);
    g.strokeStyle = 'rgba(230,248,255,0.9)';
    g.lineWidth = 2;
    const step = 16;
    for (let i = 0; i <= 128; i += step) {
      g.beginPath(); g.moveTo(i, 0); g.lineTo(i, 128); g.stroke();
      g.beginPath(); g.moveTo(0, i); g.lineTo(128, i); g.stroke();
    }
    const tex = new THREE.CanvasTexture(c);
    tex.wrapS = tex.wrapT = THREE.RepeatWrapping;
    tex.repeat.set(2, 1.5);
    tex.colorSpace = THREE.SRGBColorSpace;
    return tex;
  }

  private buildBall(): THREE.Group {
    const g = new THREE.Group();
    const r = 0.025;
    const sphere = new THREE.Mesh(
      new THREE.SphereGeometry(r, 32, 24),
      new THREE.MeshStandardMaterial({ color: '#F4F2EA', roughness: 0.34, metalness: 0.08, emissive: new THREE.Color('#3B3A35'), emissiveIntensity: 0.12 }),
    );
    sphere.castShadow = true;
    g.add(sphere);
    // 经典黑白拼块：用 12 个正二十面体顶点位置的黑色小面片贴在球面上（真实几何，不是贴图）
    const phi = (1 + Math.sqrt(5)) / 2;
    const verts: [number, number, number][] = [
      [0, 1, phi], [0, -1, phi], [0, 1, -phi], [0, -1, -phi],
      [1, phi, 0], [-1, phi, 0], [1, -phi, 0], [-1, -phi, 0],
      [phi, 0, 1], [-phi, 0, 1], [phi, 0, -1], [-phi, 0, -1],
    ];
    const patchMat = new THREE.MeshStandardMaterial({ color: '#12181C', roughness: 0.42, metalness: 0.2 });
    for (const v of verts) {
      const len = Math.hypot(...v);
      const n = new THREE.Vector3(v[0] / len, v[1] / len, v[2] / len);
      const patch = new THREE.Mesh(new THREE.CircleGeometry(r * 0.31, 5), patchMat);
      patch.position.copy(n).multiplyScalar(r * 1.006);
      patch.quaternion.setFromUnitVectors(new THREE.Vector3(0, 0, 1), n);
      g.add(patch);
    }
    // 队伍/赛事金色环形腰线
    const stripe = new THREE.Mesh(new THREE.TorusGeometry(r * 0.998, 0.0009, 6, 36), new THREE.MeshBasicMaterial({ color: '#D8B271' }));
    stripe.rotation.x = Math.PI / 2;
    g.add(stripe);
    return g;
  }

  private buildBenchArea(): void {
    // 前沿左右两侧的小型战箱控制台 + 备选战箱（视觉装饰和设备）
    const B = this.benchGroup;
    const deskMat = new THREE.MeshStandardMaterial({ color: '#0F1B22', roughness: 0.4, metalness: 0.65 });
    for (const sx of [-1, 1]) {
      const desk = new THREE.Mesh(new THREE.BoxGeometry(0.72, 0.035, 0.21), deskMat);
      desk.position.set(sx * 1.46, -ARENA.height + 0.38, ARENA.halfWidth + 0.19);
      B.add(desk);
      const edge = new THREE.Mesh(new THREE.BoxGeometry(0.72, 0.005, 0.006), new THREE.MeshBasicMaterial({ color: sx < 0 ? '#FFB95F' : '#53DDEB' }));
      edge.position.set(sx * 1.46, -ARENA.height + 0.398, ARENA.halfWidth + 0.296);
      B.add(edge);
      // 控制台的小屏幕（发光的细长条）
      const screen = new THREE.Mesh(new THREE.PlaneGeometry(0.3, 0.075), new THREE.MeshBasicMaterial({ color: sx < 0 ? '#371C0D' : '#0E2B34' }));
      screen.position.set(sx * 1.30, -ARENA.height + 0.33, ARENA.halfWidth + 0.21);
      screen.rotation.x = -0.5;
      B.add(screen);
      for (let i = 0; i < 6; i++) {
        const k = new THREE.Mesh(new THREE.BoxGeometry(0.044, 0.018, 0.06), new THREE.MeshStandardMaterial({ color: sx < 0 ? '#2A2018' : '#172A32', metalness: 0.6, roughness: 0.4 }));
        k.position.set(sx * 1.46 + (i - 2.5) * 0.092, -ARENA.height + 0.41, ARENA.halfWidth + 0.235);
        B.add(k);
      }
      // 立式全息屏框（斜向观众，微发光）
      const frame = new THREE.Mesh(new THREE.PlaneGeometry(0.32, 0.16), new THREE.MeshBasicMaterial({ color: '#173240', transparent: true, opacity: 0.55, side: THREE.DoubleSide }));
      frame.position.set(sx * 1.48, -ARENA.height + 0.58, ARENA.halfWidth + 0.25);
      frame.rotation.x = -0.82;
      B.add(frame);
    }
    // 两张教练席（前沿最外侧）
    for (const sx of [-1, 1]) {
      const seat = new THREE.Mesh(new THREE.BoxGeometry(0.26, 0.04, 0.2), deskMat);
      seat.position.set(sx * 2.32, -ARENA.height + 0.32, ARENA.halfWidth + 0.22);
      B.add(seat);
      const back = new THREE.Mesh(new THREE.BoxGeometry(0.26, 0.22, 0.035), deskMat);
      back.position.set(sx * 2.32, -ARENA.height + 0.42, ARENA.halfWidth + 0.33);
      back.rotation.x = -0.15;
      B.add(back);
    }
  }

  private buildStandLights(): void {
    // 背景观众席的抽象虚化灯点（暗色场馆感），不是球迷模型：几排低亮度小光点让背景有层次
    const c = document.createElement('canvas');
    c.width = 512;
    c.height = 128;
    const g = c.getContext('2d')!;
    g.fillStyle = '#050A0E';
    g.fillRect(0, 0, 512, 128);
    let s = 918273;
    const rnd = () => { s = (s * 16807) % 2147483647; return (s & 0xffff) / 0xffff; };
    for (let i = 0; i < 130; i++) {
      const x = rnd() * 512, y = rnd() * 128;
      const warm = rnd() < 0.42;
      g.fillStyle = warm ? `rgba(255,190,110,${0.12 + rnd() * 0.34})` : `rgba(110,220,240,${0.08 + rnd() * 0.28})`;
      g.beginPath();
      g.arc(x, y, 0.8 + rnd() * 1.8, 0, Math.PI * 2);
      g.fill();
    }
    const tex = new THREE.CanvasTexture(c);
    const band = new THREE.Mesh(new THREE.CylinderGeometry(9.5, 9.5, 2.2, 48, 1, true), new THREE.MeshBasicMaterial({ map: tex, side: THREE.BackSide, fog: false, transparent: true, opacity: 0.62 }));
    band.position.y = 0.9;
    this.stands.add(band);
    // 两侧的赛事灯柱
    for (const x of [-2.9, 2.9]) {
      const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.02, 0.026, 2.4, 8), new THREE.MeshStandardMaterial({ color: '#182C35', metalness: 0.7, roughness: 0.34 }));
      pole.position.set(x, -ARENA.height + 1.2, -2.15);
      this.scene.add(pole);
      const lamp = new THREE.Mesh(new THREE.SphereGeometry(0.052, 10, 8), new THREE.MeshBasicMaterial({ color: '#FFD699' }));
      lamp.position.set(x, -ARENA.height + 2.42, -2.15);
      this.scene.add(lamp);
    }
  }

  private initSparks(): void {
    // 对象池：发光粒子/拖尾用 Sprite（纹理共享）
    const glowTex = this.makeGlowTexture();
    for (let i = 0; i < 64; i++) {
      const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: glowTex, color: '#FFFFFF', blending: THREE.AdditiveBlending, depthWrite: false, transparent: true }));
      s.visible = false;
      this.vfxGroup.add(s);
      this.sparks.push({ sprite: s, vel: new THREE.Vector3(), life: 0, maxLife: 1, scale0: 0.06, scale1: 0.08, drag: 2, gravity: 0, active: false, color: '#FFFFFF', fade: true });
    }
    const glowTex2 = this.makeGlowTexture();
    for (let i = 0; i < 80; i++) {
      const colors = ['#FFC66B', '#FF6A2B', '#FFE7B8', '#4AE3F0', '#D6FBFF', '#FFFFFF'];
      const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: glowTex2, color: '#FFFFFF', blending: THREE.NormalBlending, depthWrite: false, transparent: true }));
      s.visible = false;
      this.vfxGroup.add(s);
      this.confetti.push({ sprite: s, vel: new THREE.Vector3(), life: 0, maxLife: 1, scale0: 0.05, scale1: 0.03, drag: 2, gravity: 2.2, active: false, color: colors[i % colors.length], fade: true });
    }
    (this as unknown as { glowTex: THREE.Texture }).glowTex = glowTex;
  }
  private glowTextureRef: THREE.Texture | null = null;
  private makeGlowTexture(): THREE.Texture {
    if (this.glowTextureRef) return this.glowTextureRef;
    const c = document.createElement('canvas');
    c.width = 64;
    c.height = 64;
    const g = c.getContext('2d')!;
    const grad = g.createRadialGradient(32, 32, 0, 32, 32, 32);
    grad.addColorStop(0, 'rgba(255,255,255,1)');
    grad.addColorStop(0.25, 'rgba(255,255,255,0.85)');
    grad.addColorStop(0.55, 'rgba(255,255,255,0.32)');
    grad.addColorStop(1, 'rgba(255,255,255,0)');
    g.fillStyle = grad;
    g.fillRect(0, 0, 64, 64);
    const tex = new THREE.CanvasTexture(c);
    this.glowTextureRef = tex;
    return tex;
  }

  private createTrail(id: string, count: number, maxLife: number, width: number, color: string, colorB: string): TrailState {
    const tex = this.makeGlowTexture();
    const sprites: TrailState['sprites'] = [];
    for (let i = 0; i < count; i++) {
      const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: tex, color, blending: THREE.AdditiveBlending, depthWrite: false, transparent: true, opacity: 0 }));
      s.visible = false;
      this.vfxGroup.add(s);
      sprites.push({ s, life: 0, maxLife });
    }
    return { id, kind: id === 'skill' ? 'skill' : 'ball', color, colorB, life: 0, maxLife, width, sprites, cursor: 0, spawnAccum: 0 };
  }

  // -------------------------------------------------------------------------
  //  Match 绑定：按当前比赛为每名球员生成独立模型
  // -------------------------------------------------------------------------
  attachMatch(match: Match): void {
    this.currentMatch = match;
    this.selectedId = null;
    for (const v of this.robotVisuals.values()) {
      this.robotsGroup.remove(v.group);
      this.labelGroup.remove(v.label, v.energyBar);
    }
    this.robotVisuals.clear();
    for (const team of match.teams) {
      for (const p of team.players) {
        const model = buildRobotModel(p.slot.role, team.data.colors, p.card.avatar.hue);
        model.root.scale.setScalar(1.15);
        const group = model.root;
        group.position.set(p.pos.x, 0, p.pos.z);
        this.robotsGroup.add(group);
        // 标签
        const labelCanvas = document.createElement('canvas');
        labelCanvas.width = 512;
        labelCanvas.height = 128;
        const labelTex = new THREE.CanvasTexture(labelCanvas);
        labelTex.colorSpace = THREE.SRGBColorSpace;
        const label = new THREE.Sprite(new THREE.SpriteMaterial({ map: labelTex, depthTest: false, depthWrite: false, transparent: true }));
        label.scale.set(0.44, 0.11, 1);
        label.renderOrder = 20;
        this.labelGroup.add(label);
        const energyCanvas = document.createElement('canvas');
        energyCanvas.width = 256;
        energyCanvas.height = 40;
        const energyTex = new THREE.CanvasTexture(energyCanvas);
        energyTex.colorSpace = THREE.SRGBColorSpace;
        const energyBar = new THREE.Sprite(new THREE.SpriteMaterial({ map: energyTex, depthTest: false, depthWrite: false, transparent: true }));
        energyBar.scale.set(0.2, 0.031, 1);
        energyBar.renderOrder = 21;
        this.labelGroup.add(energyBar);
        // 脚下光晕（持球时高亮）
        const halo = new THREE.Mesh(
          new THREE.RingGeometry(0.055, 0.071, 30),
          new THREE.MeshBasicMaterial({ color: team.data.colors.glow, transparent: true, opacity: 0.3, blending: THREE.AdditiveBlending, depthWrite: false }),
        );
        halo.rotation.x = -Math.PI / 2;
        halo.position.y = 0.0022;
        this.arenaGroup.add(halo);
        // 假阴影（脚下椭圆，补充方向光的真实阴影）
        const blob = new THREE.Mesh(
          new THREE.CircleGeometry(0.06, 18),
          new THREE.MeshBasicMaterial({ color: '#000000', transparent: true, opacity: 0.28, depthWrite: false }),
        );
        blob.rotation.x = -Math.PI / 2;
        blob.position.y = 0.0007;
        blob.scale.set(1.35, 0.88, 1);
        this.arenaGroup.add(blob);
        this.robotVisuals.set(p.id, {
          p, model, group, label, labelCanvas, labelTex, labelDirtyKey: '', halo, energyBar, energyCanvas, energyTex,
          shadow: { mesh: blob, size: 1 }, baseHue: p.card.avatar.hue, phaseOffset: Math.random() * Math.PI * 2, wheelSpin: 0, lean: 0,
        });
      }
    }
    // 自由练习：场上放置 5 个虚幻能量门（纯视觉，不影响判定）
    for (const r of this.ringTargets) this.vfxGroup.remove(r);
    this.ringTargets = [];
    if (match.mode === 'practice') {
      const xs = [0.2, 0.62, 1.02, 1.36, 1.62];
      const zs = [0.38, -0.36, 0.4, -0.32, 0.0];
      for (let i = 0; i < 5; i++) {
        const r = new THREE.Mesh(new THREE.TorusGeometry(0.15, 0.008, 6, 28), new THREE.MeshBasicMaterial({ color: '#FFD27A', transparent: true, opacity: 0.2, blending: THREE.AdditiveBlending }));
        r.position.set(xs[i], 0.17, zs[i]);
        r.rotation.y = 0.55;
        r.userData.baseY = 0.17;
        r.userData.phase = i * 0.7;
        this.vfxGroup.add(r);
        r.visible = match.mode === 'practice';
        this.ringTargets.push(r);
      }
    }
  }

  getHudAnchors(): { id: string; x: number; y: number; visible: boolean; selected: boolean; team: number; label: string; number: number; brain: string; holding: boolean; energy: number; energyCost: number | null; cooldown: number }[] {
    // 给 DOM HUD 的屏幕空间锚点，投影当前球员位置
    const out: ReturnType<GGOView['getHudAnchors']> = [];
    if (!this.currentMatch) return out;
    const camPos = this.camera.position;
    for (const v of this.robotVisuals.values()) {
      const p = v.p;
      const vec = new THREE.Vector3(p.pos.x, 0.25, p.pos.z).project(this.camera);
      const visible = vec.z > -1 && vec.z < 1 && vec.x > -1.15 && vec.x < 1.15 && vec.y > -1.1 && vec.y < 1.15;
      // 必须朝向镜头才显示屏幕标签；不在视野中或镜头太斜时隐藏
      const dx = p.pos.x - camPos.x;
      const dz = p.pos.z - camPos.z;
      void dx; void dz;
      const skill = p.card.signatureSkillId ? SKILL_BY_ID[p.card.signatureSkillId] : null;
      out.push({
        id: p.id, x: (vec.x * 0.5 + 0.5) * this.width, y: (-vec.y * 0.5 + 0.5) * this.height,
        visible, selected: this.selectedId === p.id, team: p.team,
        label: `${p.card.name}`, number: p.card.number, brain: p.brainReason, holding: this.currentMatch.carrierId === p.id,
        energy: p.energy, energyCost: skill ? skill.energyCost : null, cooldown: p.skillCooldownMs,
      });
    }
    return out;
  }

  // -------------------------------------------------------------------------
  //  交互 / 选取辅助（仅渲染对象查询；像素坐标转换）
  // -------------------------------------------------------------------------
  screenToField(clientX: number, clientY: number): V2 | null {
    const rect = this.webglCanvas.getBoundingClientRect();
    const nx = ((clientX - rect.left) / rect.width) * 2 - 1;
    const ny = -((clientY - rect.top) / rect.height) * 2 + 1;
    const ray = new THREE.Raycaster();
    ray.setFromCamera(new THREE.Vector2(nx, ny), this.camera);
    const plane = new THREE.Plane(new THREE.Vector3(0, 1, 0), 0);
    const hit = new THREE.Vector3();
    if (!ray.ray.intersectPlane(plane, hit)) return null;
    if (Math.abs(hit.x) > PITCH.halfL + 0.5 || Math.abs(hit.z) > PITCH.halfW + 0.5) return null;
    return { x: hit.x, z: hit.z };
  }

  pickPlayerAt(clientX: number, clientY: number, controlledTeam = 0, allowAny = false): string | null {
    const region = this.screenToField(clientX, clientY);
    if (!region || !this.currentMatch) return null;
    let best: { id: string; score: number } | null = null;
    for (const p of this.currentMatch.teams[allowAny ? 0 : controlledTeam].players) {
      const d = Math.hypot(p.pos.x - region.x, p.pos.z - region.z);
      const screenDist = Math.hypot(p.pos.x - region.x, (p.pos.z - region.z) * 1.8);
      if (screenDist < 0.2 && (!best || d < best.score)) best = { id: p.id, score: screenDist };
    }
    return best?.id ?? null;
  }

  /** DOM 浮层上的悬停/点击标签 → 直接通过屏幕投影距离找到最近球员 */
  pickPlayerByScreen(clientX: number, clientY: number, controlledTeam: number, tolerancePx = 30): string | null {
    const anchors = this.getHudAnchors().filter((a) => a.visible && a.team === controlledTeam);
    let best: { id: string; d: number } | null = null;
    for (const a of anchors) {
      // 锚点在头顶，球员身体在下方约 20px
      const d = Math.hypot(a.x - clientX, a.y + 18 - clientY);
      if (d < tolerancePx && (!best || d < best.d)) best = { id: a.id, d };
    }
    return best?.id ?? null;
  }

  // -------------------------------------------------------------------------
  //  事件 → 特效/音效
  // -------------------------------------------------------------------------
  handleEvent(ev: MatchEvent): void {
    switch (ev.type) {
      case 'goal':
        this.onGoal(ev);
        break;
      case 'post':
        this.camShake = Math.max(this.camShake, 0.045);
        this.spawnBurst(new THREE.Vector3(ev.x, 0.1, ev.z), 1, '#FFE9B0', 6, 0.28);
        break;
      case 'save':
        this.spawnBurst(new THREE.Vector3(this.currentMatch?.ball.pos.x ?? 0, 0.1, this.currentMatch?.ball.pos.z ?? 0), 0.9, '#B5F3FF', 10, 0.5);
        this.camShake = Math.max(this.camShake, 0.012);
        break;
      case 'skillCast': {
        const p = this.currentMatch?.player(ev.playerId);
        const skill = SKILL_BY_ID[ev.skillId];
        if (p) {
          this.skillChargeTime.set(p.id, 1);
          this.spawnRing(p.pos.x, p.pos.z, skill ? skill.fx.colorB : '#FFC66B', 0, 0.11, 2.4, 280);
          this.camShake = Math.max(this.camShake, 0.01);
        }
        break;
      }
      case 'skillLaunch': {
        const skill = SKILL_BY_ID[ev.skillId];
        if (skill) {
          this.setSkillTrailColors(skill);
          this.startSkillTrail(skill);
          this.activeSkillTrailUntil = this.elapsed + 1700;
          this.spawnRing(ev.pos.x, ev.pos.z, skill.fx.colorA, 0.02, 0.24, 5.8, 420);
          this.spawnRing(ev.pos.x, ev.pos.z, skill.fx.colorB, 0.03, 0.32, 3.2, 520);
          this.spawnBurst(new THREE.Vector3(ev.pos.x, 0.1, ev.pos.z), 1.6, skill.fx.colorA, 16, 0.8);
          this.camShake = 0.035;
        }
        break;
      }
      case 'skillEnd':
        this.activeSkillTrailUntil = 0;
        break;
      case 'tackle':
      case 'hit':
        if (ev.type === 'tackle') {
          const t = this.currentMatch?.player(ev.tacklerId);
          if (t) this.spawnBurst(new THREE.Vector3(t.pos.x, 0.04, t.pos.z), 0.55, '#E4F6FF', 5, 0.28);
        }
        break;
      case 'foul':
        this.camShake = Math.max(this.camShake, 0.022);
        this.spawnBurst(new THREE.Vector3(ev.x, 0.04, ev.z), 0.9, '#FFB347', 9, 0.5);
        break;
      case 'intercept':
      case 'passComplete':
        break;
      case 'wall': {
        const b = this.ballMesh;
        if (b) this.spawnBurst(new THREE.Vector3(ev.x, 0.06, ev.z), 0.5, '#BFEFFF', 3, 0.24);
        break;
      }
      case 'kickoff':
        this.goalCelebrationMs = 0;
        break;
      case 'fullTime':
        this.goalCelebrationMs = 0;
        break;
      default:
        break;
    }
    if (this.currentMatch) playSfxForEvent(ev, this.currentMatch);
  }

  private skillColors = { a: '#FFC66B', b: '#FF6A2B' };
  setSkillTrailColors(skill: SkillDef): void {
    this.skillColors = { a: skill.fx.colorA, b: skill.fx.colorB };
    this.skillTrail.color = skill.fx.colorA;
    this.skillTrail.colorB = skill.fx.colorB;
    for (const s of this.skillTrail.sprites) (s.s.material as THREE.SpriteMaterial).color.set(skill.fx.colorA);
  }
  private startSkillTrail(_skill: SkillDef): void {
    for (const s of this.skillTrail.sprites) {
      s.life = 0;
      s.s.visible = false;
    }
    this.skillTrail.spawnAccum = 0;
  }
  private onGoal(ev: Extract<MatchEvent, { type: 'goal' }>): void {
    const teamColors = this.currentMatch?.teams[ev.team]?.data.colors ?? { primary: '#FFC66B', secondary: '#FFD27A', glow: '#FFC66B' };
    this.goalCelebrationMs = 2200;
    this.goalCelebrationTeam = ev.team;
    this.camShake = 0.05;
    this.spawnBurst(new THREE.Vector3(ev.x, 0.15, ev.z), 2.8, teamColors.primary, 26, 1.6);
    this.spawnBurst(new THREE.Vector3(ev.x, 0.22, ev.z), 1.8, teamColors.secondary, 14, 1.1);
    // 球门位置的环形光波
    const gx = ev.team === 0 ? CONTAINMENT.halfL : -CONTAINMENT.halfL;
    this.spawnRing(gx - Math.sign(gx) * 0.05, 0, teamColors.glow, 0.04, 0.7, 6.5, 900);
    // 彩带从球门上方喷出（矩形区域）
    for (const c of this.confetti) {
      if (c.active) continue;
      if (this.confetti.filter((x) => x.active).length >= 64) break;
      c.active = true;
      c.life = 0;
      c.maxLife = 2.2 + Math.random() * 1.4;
      c.sprite.position.set(ev.x + (Math.random() - 0.5) * 0.25, 0.12 + Math.random() * 0.22, ev.z + (Math.random() - 0.5) * 0.2);
      c.vel.set(-Math.sign(gx) * (0.25 + Math.random() * 0.55) + (Math.random() - 0.5) * 0.4, 1.1 + Math.random() * 1.5, (Math.random() - 0.5) * 0.7);
      c.scale0 = 0.022 + Math.random() * 0.026;
      c.scale1 = c.scale0 * 0.5;
      c.color = Math.random() < 0.55 ? teamColors.primary : Math.random() < 0.5 ? teamColors.secondary : '#FFF3D4';
      c.sprite.visible = true;
      (c.sprite.material as THREE.SpriteMaterial).color.set(c.color);
    }
  }

  spawnBurst(pos: THREE.Vector3, power: number, color: string, count: number, spread: number): void {
    let spawned = 0;
    for (const s of this.sparks) {
      if (s.active) continue;
      if (spawned >= count) break;
      s.active = true;
      s.life = 0;
      s.maxLife = 0.28 + Math.random() * 0.36 + spread * 0.2;
      s.sprite.position.copy(pos);
      const ang = Math.random() * Math.PI * 2;
      const up = Math.random() * spread;
      s.vel.set(Math.cos(ang) * spread * (0.5 + Math.random()) * power, 0.3 + up * 2.2 * power, Math.sin(ang) * spread * (0.5 + Math.random()) * power);
      s.drag = 2.6;
      s.gravity = 1.8;
      s.scale0 = (0.018 + Math.random() * 0.022) * (0.7 + power * 0.55);
      s.scale1 = s.scale0 * 0.25;
      s.sprite.visible = true;
      (s.sprite.material as THREE.SpriteMaterial).color.set(color);
      spawned++;
    }
  }

  spawnRing(x: number, z: number, color: string, y: number, r0: number, r1: number, lifeMs: number): void {
    const mesh = new THREE.Mesh(
      new THREE.RingGeometry(1, 1.06, 64),
      new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 0.9, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide }),
    );
    mesh.rotation.x = -Math.PI / 2;
    mesh.position.set(x, 0.004 + y, z);
    (mesh as unknown as { _ring: { age: number; life: number; r0: number; r1: number } })._ring = { age: 0, life: lifeMs / 1000, r0, r1 };
    mesh.scale.setScalar(r0);
    this.vfxGroup.add(mesh);
    this.rings.push(mesh);
  }
  private rings: THREE.Mesh[] = [];

  // -------------------------------------------------------------------------
  //  每帧更新：只读 Match 状态 + 推进纯视觉动画
  // -------------------------------------------------------------------------
  update(match: Match, dtSeconds: number): void {
    this.currentMatch = match;
    const dt = Math.min(dtSeconds, 0.05);
    this.elapsed += dt;

    // --- 机器人 ---
    for (const v of this.robotVisuals.values()) {
      const p = v.p;
      const speed = Math.hypot(p.vel.x, p.vel.z);
      // 位置平滑（引擎 120Hz 与渲染 rAF 对齐，做少量插值让低帧率也顺滑）
      v.group.position.x = lerp(v.group.position.x, p.pos.x, 1 - Math.exp(-dt * 26));
      v.group.position.z = lerp(v.group.position.z, p.pos.z, 1 - Math.exp(-dt * 26));
      // 朝向：模型面向 +x；引擎 heading 是 atan2(z,x) 的世界朝向
      let targetHeading = p.heading;
      if (p.pendingSkillId || p.brainMode === 'shoot') {
        // 准备射门/绝招时面向对方球门
        const gx = attackDir(p.team) * CONTAINMENT.halfL;
        targetHeading = Math.atan2(0 - p.pos.z, gx - p.pos.x);
      }
      let dh = targetHeading - v.group.rotation.y;
      while (dh > Math.PI) dh -= Math.PI * 2;
      while (dh < -Math.PI) dh += Math.PI * 2;
      v.group.rotation.y += dh * (1 - Math.exp(-dt * 14));
      // 奔跑倾斜 + 上下浮动（有速度才有明显前倾）
      const leanTarget = clamp(speed / 1.1, 0, 1) * 0.2 + (p.pendingSkillId ? -0.08 : 0);
      v.lean = lerp(v.lean, leanTarget, 1 - Math.exp(-dt * 10));
      v.model.body.rotation.z = -v.lean;
      v.model.body.position.y = Math.sin(this.elapsed * 6.5 + v.phaseOffset) * (0.002 + speed * 0.0025) + (p.energy > 99 ? 0.0012 * Math.sin(this.elapsed * 3 + v.phaseOffset) : 0);
      // 起脚/蓄力姿态：身体向后拉再向前释放
      if (p.pendingSkillId) {
        const frac = 1 - p.pendingSkillRemainingMs / Math.max(1, p.actionLockMs);
        v.model.body.rotation.z = 0.12 + Math.sin(this.elapsed * 22) * 0.03;
        v.model.visorMat.emissiveIntensity = 1.8 + frac * 3.5 + Math.sin(this.elapsed * 30) * 0.6;
        // 车轮反向蓄能旋转
        for (const w of v.model.wheels) w.rotation.z -= dt * 14;
      } else if (p.brainMode === 'shoot' && this.currentMatch?.carrierId === p.id) {
        v.model.visorMat.emissiveIntensity = 2.4;
      } else {
        v.model.visorMat.emissiveIntensity = 1.5 + (this.currentMatch?.carrierId === p.id ? 0.9 : 0);
      }
      // 车轮转动
      const wheelVel = speed * 24;
      v.wheelSpin += wheelVel * dt;
      for (const w of v.model.wheels) w.rotation.z = -v.wheelSpin * (w.position.x > 0 ? 1 : -1) * 0.8;
      // 脚下光晕（选中/持球/悬停时高亮）
      const sel = this.selectedId === p.id;
      const isHolder = this.currentMatch?.carrierId === p.id;
      const haloMat = v.halo.material as THREE.MeshBasicMaterial;
      const targetOp = sel ? 0.95 : isHolder ? 0.72 : p.team === match.controlledTeam ? 0.3 : 0.16;
      haloMat.opacity = lerp(haloMat.opacity, targetOp, 1 - Math.exp(-dt * 14));
      haloMat.color.set(sel ? '#FFE8B0' : isHolder ? '#FFF1CB' : match.teams[p.team].data.colors.glow);
      v.halo.position.x = lerp(v.halo.position.x, p.pos.x, 1 - Math.exp(-dt * 26));
      v.halo.position.z = lerp(v.halo.position.z, p.pos.z, 1 - Math.exp(-dt * 26));
      v.halo.scale.setScalar((sel ? 1.16 + Math.sin(this.elapsed * 5) * 0.04 : 1) * 1.1);
      // 假阴影跟随
      v.shadow.mesh.position.x = v.halo.position.x;
      v.shadow.mesh.position.z = v.halo.position.z;
      setRobotSelected(v.model, sel, match.teams[p.team].data.colors.glow);
      // 头顶标签（DOM 版）在别处绘制；3D 内仍保留小的队伍色能量浮标点以表明归属
      v.energyBar.position.set(v.group.position.x, 0.24, v.group.position.z);
      v.label.position.set(v.group.position.x, 0.3, v.group.position.z);
      this.drawEnergySprite(v);
      // 3D 标签保持隐藏（由 DOM HUD 渲染更清晰的交互标签）
      v.label.visible = false;
      v.energyBar.visible = false;
      this.labelGroup.visible = false;
    }

    // --- 足球 ---
    const b = match.ball;
    this.ballMesh.position.set(b.pos.x, b.pos.y, b.pos.z);
    // 滚动视觉旋转：角速度 = v / r，绕垂直于速度方向的水平轴转
    const bs = Math.hypot(b.vel.x, b.vel.z);
    if (bs > 0.01) {
      const axis = new THREE.Vector3(-b.vel.z, 0, b.vel.x).normalize();
      this.ballMesh.rotateOnWorldAxis(axis, (bs / 0.025) * dt * 0.55);
    }
    // 球阴影：随高度缩小变淡
    const hFrac = clamp01((b.pos.y - 0.025) / 0.32);
    this.ballShadow.position.x = b.pos.x;
    this.ballShadow.position.z = b.pos.z;
    this.ballShadow.scale.setScalar(lerp(1.0, 0.55, hFrac));
    (this.ballShadow.material as THREE.MeshBasicMaterial).opacity = lerp(0.4, 0.12, hFrac);
    const skillActive = match.activeSkill !== null && this.elapsed < this.activeSkillTrailUntil + 500;
    const isCharge = !!match.allPlayers().find((p) => p.pendingSkillId);
    const glowTarget = skillActive || isCharge ? 0.55 : match.carrierId ? 0.1 : 0;
    const bglowMat = this.ballGlow.material as THREE.MeshBasicMaterial;
    bglowMat.opacity = lerp(bglowMat.opacity, glowTarget, 1 - Math.exp(-dt * 12));
    bglowMat.color.set(isCharge ? '#FFD27A' : skillActive ? this.skillColors.a : '#FFE0A0');
    this.ballGlow.position.copy(this.ballMesh.position);
    this.ballGlow.scale.setScalar(1 + Math.sin(this.elapsed * 22) * (skillActive || isCharge ? 0.16 : 0.03));
    this.ballLight.position.set(b.pos.x, b.pos.y + 0.07, b.pos.z);
    this.ballLight.intensity = lerp(this.ballLight.intensity, skillActive || isCharge ? 2.4 : 0.16, 1 - Math.exp(-dt * 12));
    this.ballLight.color.set(isCharge ? '#FFD27A' : skillActive ? this.skillColors.a : '#FFE0A0');

    // --- 拖尾 ---
    this.updateTrails(dt, match);

    // --- 蓄力粒子（围绕蓄力球员的涡旋粒子） ---
    for (const v of this.robotVisuals.values()) {
      if (v.p.pendingSkillId && Math.random() < dt * 80) {
        const a = Math.random() * Math.PI * 2;
        const r = 0.1 + Math.random() * 0.06;
        const pos = new THREE.Vector3(v.p.pos.x + Math.cos(a) * r, 0.03 + Math.random() * 0.03, v.p.pos.z + Math.sin(a) * r);
        this.spawnBurst(pos, 0.15, this.skillColors.a, 1, 0.08);
      }
    }

    // --- 粒子/彩带/光波 ---
    for (const s of this.sparks) {
      if (!s.active) continue;
      s.life += dt;
      if (s.life >= s.maxLife) { s.active = false; s.sprite.visible = false; continue; }
      const f = s.life / s.maxLife;
      s.vel.y -= s.gravity * dt;
      s.vel.multiplyScalar(Math.exp(-s.drag * dt));
      s.sprite.position.addScaledVector(s.vel, dt);
      if (s.sprite.position.y < 0.005) { s.sprite.position.y = 0.005; s.vel.y = Math.abs(s.vel.y) * 0.3; }
      const sc = lerp(s.scale0, s.scale1, f);
      s.sprite.scale.set(sc, sc, 1);
      (s.sprite.material as THREE.SpriteMaterial).opacity = 1 - f * f;
    }
    for (const c of this.confetti) {
      if (!c.active) continue;
      c.life += dt;
      if (c.life >= c.maxLife) { c.active = false; c.sprite.visible = false; continue; }
      const f = c.life / c.maxLife;
      c.vel.y -= c.gravity * dt;
      c.vel.x *= Math.exp(-c.drag * dt * 0.4);
      c.vel.z *= Math.exp(-c.drag * dt * 0.4);
      c.sprite.position.addScaledVector(c.vel, dt);
      if (c.sprite.position.y < 0.01) { c.sprite.position.y = 0.01; c.vel.set(0, 0, 0); }
      const sc = lerp(c.scale0, c.scale1, f);
      c.sprite.scale.set(sc, sc * 1.6, 1);
      const op = f < 0.7 ? 1 : 1 - (f - 0.7) / 0.3;
      (c.sprite.material as THREE.SpriteMaterial).opacity = op;
    }
    for (let i = this.rings.length - 1; i >= 0; i--) {
      const r = this.rings[i];
      const state = (r as unknown as { _ring: { age: number; life: number; r0: number; r1: number } })._ring;
      state.age += dt;
      const f = state.age / state.life;
      if (f >= 1) {
        this.vfxGroup.remove(r);
        r.geometry.dispose();
        (r.material as THREE.Material).dispose();
        this.rings.splice(i, 1);
        continue;
      }
      const ease = 1 - (1 - f) * (1 - f);
      r.scale.setScalar(lerp(state.r0, state.r1, ease));
      (r.material as THREE.MeshBasicMaterial).opacity = (1 - f) * 0.85;
    }
    // 自由练习能量门缓慢浮动
    for (const r of this.ringTargets) {
      const y = r.userData.baseY as number;
      const ph = r.userData.phase as number;
      r.position.y = y + Math.sin(this.elapsed * 1.8 + ph) * 0.03;
      r.rotation.z += dt * 0.35;
      (r.material as THREE.MeshBasicMaterial).opacity = 0.16 + 0.06 * Math.sin(this.elapsed * 2 + ph);
      r.visible = match.mode === 'practice' && match.stage === 'playing';
    }

    // --- 相机 ---
    this.updateCamera(match, dt);
    // 庆祝时球门灯光增强
    if (this.goalCelebrationMs > 0) this.goalCelebrationMs -= dt * 1000;

    // --- 同样驱动声音系统（由 App 调用更合适，这里只读消费：避免每次 update 改状态） ---
    this.bloom.strength = lerp(this.bloom.strength, 0.3 + (skillActive || isCharge ? 0.3 : 0) + (this.goalCelebrationMs > 0 ? 0.2 : 0), 1 - Math.exp(-dt * 5));
  }

  private drawEnergySprite(v: RobotVisual): void {
    // 已由 DOM HUD 显示能量；保持空实现（保留画布以备未来 3D 内显示）
    const p = v.p;
    const key = `${Math.floor(p.energy / 4)}-${Math.floor(p.skillCooldownMs / 500)}-${p.stamina < 25 ? 1 : 0}`;
    if (v.labelDirtyKey === key) return;
    v.labelDirtyKey = key;
    const g = v.energyCanvas.getContext('2d')!;
    g.clearRect(0, 0, 256, 40);
    g.fillStyle = 'rgba(0,0,0,0.5)';
    g.fillRect(10, 8, 232, 16);
    g.fillStyle = '#FFC66B';
    g.fillRect(12, 10, 228 * clamp01(p.energy / 100), 12);
    v.energyTex.needsUpdate = true;
  }

  private updateTrails(dt: number, match: Match): void {
    const spawn = (trail: TrailState, pos: THREE.Vector3, color: string, velocity?: THREE.Vector3): void => {
      const slot = trail.sprites[trail.cursor];
      trail.cursor = (trail.cursor + 1) % trail.sprites.length;
      slot.life = slot.maxLife;
      slot.s.position.copy(pos);
      slot.s.visible = true;
      slot.s.scale.setScalar(trail.width * (0.85 + Math.random() * 0.3));
      (slot.s.material as THREE.SpriteMaterial).color.set(color);
      (slot.s.material as THREE.SpriteMaterial).opacity = 0.8;
      void velocity;
    };
    // 普通球轨迹：射门/绝招/高速任意球才显示淡金流光
    const b = match.ball;
    const sp = Math.hypot(b.vel.x, b.vel.z);
    const isFlight = match.carrierId === null && sp > 1.4 && !isKeeper(match.allPlayers().find((p) => p.id === b.lastTouchId) as PlayerState ?? ({ slot: { duty: '' } } as unknown as PlayerState));
    if (isFlight) {
      this.ballTrail.spawnAccum += dt;
      if (this.ballTrail.spawnAccum > 0.016) {
        this.ballTrail.spawnAccum = 0;
        const col = b.lastTouchKind === 'skill' ? this.skillColors.a : '#F4E8D0';
        spawn(this.ballTrail, new THREE.Vector3(b.pos.x, b.pos.y, b.pos.z), col);
      }
    }
    for (const s of this.ballTrail.sprites) {
      if (s.life <= 0) continue;
      s.life -= dt;
      if (s.life <= 0) { s.s.visible = false; continue; }
      const f = s.life / s.maxLife;
      (s.s.material as THREE.SpriteMaterial).opacity = f * 0.55;
      s.s.scale.setScalar(this.ballTrail.width * (0.5 + f * 0.6));
    }

    // 绝招拖尾：宽大的双色弧线光带 + 火花
    const skillFlight = match.activeSkill !== null && (match.ball.lastTouchKind === 'skill' || Math.abs(match.ball.spin) > 0.2 || sp > 1.0);
    if (skillFlight) {
      this.skillTrail.spawnAccum += dt;
      if (this.skillTrail.spawnAccum > 0.009) {
        this.skillTrail.spawnAccum = 0;
        const pos = new THREE.Vector3(b.pos.x, Math.max(0.026, b.pos.y), b.pos.z);
        const col = Math.random() < 0.55 ? this.skillColors.a : this.skillColors.b;
        spawn(this.skillTrail, pos, col);
        if (Math.random() < 0.55) this.spawnBurst(pos.clone(), 0.35, Math.random() < 0.5 ? this.skillColors.a : this.skillColors.b, 1, 0.22);
      }
    }
    for (const s of this.skillTrail.sprites) {
      if (s.life <= 0) continue;
      s.life -= dt;
      if (s.life <= 0) { s.s.visible = false; continue; }
      const f = s.life / s.maxLife;
      (s.s.material as THREE.SpriteMaterial).opacity = f * 0.82;
      s.s.scale.setScalar(this.skillTrail.width * (0.42 + f * 0.72));
    }
  }

  private updateCamera(match: Match, dt: number): void {
    const b = match.ball;
    const idle = match.stage === 'fullTime' || match.stage === 'halfTime';
    let desiredPos: THREE.Vector3;
    let desiredTarget: THREE.Vector3;
    if (this.cameraMode.id === 'tactical') {
      this.camFocusX = lerp(this.camFocusX, b.pos.x * 0.2, 1 - Math.exp(-dt * 2.2));
      desiredTarget = new THREE.Vector3(this.camFocusX, -0.11, 0.02);
      desiredPos = new THREE.Vector3(this.camFocusX + 0.0, 3.12, 4.28);
    } else if (this.cameraMode.id === 'follow') {
      const fx = lerp(this.camFocusX, b.pos.x * 0.72, 1 - Math.exp(-dt * 3.4));
      const fz = lerp((this as unknown as { _fz?: number })._fz ?? 0, b.pos.z * 0.44, 1 - Math.exp(-dt * 3.4));
      (this as unknown as { _fz?: number })._fz = fz;
      desiredTarget = new THREE.Vector3(fx, 0.1, fz * 0.7);
      desiredPos = new THREE.Vector3(fx + 0.55, 1.62, 2.62 + fz * 0.25);
    } else {
      desiredTarget = new THREE.Vector3(0, 0.06, 0);
      desiredPos = new THREE.Vector3(0.25, 1.42, 4.38);
    }
    // 进球时轻微推近球门
    if (this.goalCelebrationMs > 0) {
      const k = Math.sin(clamp01(this.goalCelebrationMs / 2200) * Math.PI);
      desiredPos.x -= Math.sign(match.teams[this.goalCelebrationTeam].index === 0 ? 1 : -1) * 0.12 * k;
    }
    // 用户拖拽环绕偏移（仅非跟随模式时）
    if (this.cameraMode.id !== 'follow') {
      const orbit = this.manualOrbit;
      if (!idle || true) {
        const off = desiredPos.clone().sub(desiredTarget);
        const r = off.length();
        // 限制在合理范围
        const theta = clamp(orbit.theta, -0.75, 0.75);
        const phi = clamp(orbit.phi, -0.25, 0.45);
        const baseAz = Math.atan2(off.x, off.z) + theta;
        const baseEl = Math.asin(clamp(off.y / r, -0.99, 0.99)) + phi;
        desiredPos = new THREE.Vector3(desiredTarget.x + Math.sin(baseAz) * Math.cos(baseEl) * r, desiredTarget.y + Math.sin(clamp(baseEl, 0.12, 1.25)) * r, desiredTarget.z + Math.cos(baseAz) * Math.cos(baseEl) * r);
      }
    }
    // 跟随模式：降低漂移速度
    const lam = this.cameraMode.id === 'follow' ? 3.6 : 4.2;
    this.camera.position.lerp(desiredPos, 1 - Math.exp(-dt * lam));
    this.camTarget.lerp(desiredTarget, 1 - Math.exp(-dt * lam));
    // 震动
    let shake = new THREE.Vector3();
    if (this.camShake > 0.0005) {
      shake.set((Math.random() - 0.5) * this.camShake, (Math.random() - 0.5) * this.camShake, (Math.random() - 0.5) * this.camShake * 0.6);
      this.camShake *= Math.exp(-dt * 9);
    }
    this.camera.position.add(shake);
    this.camera.lookAt(this.camTarget);
    // fov 动态：广角微调
    this.camera.fov = this.cameraMode.id === 'follow' ? 40 : 35.5;
    this.camera.updateProjectionMatrix();
  }

  setCameraMode(id: string): void {
    const m = CAMERA_MODES.find((c) => c.id === id);
    if (m) {
      this.cameraMode = m;
      this.manualOrbit = { theta: 0, phi: 0, radius: 0 };
    }
  }

  orbitBy(dx: number, dy: number): void {
    if (this.cameraMode.id === 'follow') return;
    this.manualOrbit.theta = clamp(this.manualOrbit.theta - dx * 0.004, -0.75, 0.75);
    this.manualOrbit.phi = clamp(this.manualOrbit.phi + dy * 0.002, -0.25, 0.45);
  }

  resetOrbit(): void {
    this.manualOrbit = { theta: 0, phi: 0, radius: 0 };
  }

  resizeFromCanvas(): void {
    const parent = this.webglCanvas.parentElement;
    const w = parent ? parent.clientWidth : window.innerWidth;
    const h = parent ? parent.clientHeight : window.innerHeight;
    if (w < 2 || h < 2) return;
    this.width = w;
    this.height = h;
    this.pixelRatio = this.lowFx ? 1 : Math.min(window.devicePixelRatio || 1, 2);
    this.renderer.setPixelRatio(this.pixelRatio);
    this.renderer.setSize(w, h, false);
    this.composer.setPixelRatio(this.pixelRatio);
    this.composer.setSize(w, h);
    this.camera.aspect = w / h;
    // 竖屏/窄屏时拉远镜头保证战台完整可见
    const adj = clamp(1.55 / Math.max(0.65, w / h), 0, 1.35);
    this.camera.zoom = clamp(w / h / 1.6, 0.5, 1);
    this.camera.updateProjectionMatrix();
  }

  dispose(): void {
    this.resizeObs?.disconnect();
    this.renderer.dispose();
  }
}
