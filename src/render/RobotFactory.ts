import * as THREE from 'three';

/**
 * 程序化原创 GGO 微型机器人建模（不采用大型人形、不依赖外部美术资产）。
 * 设计：掌上尺寸（约 0.20m 高）的桌面竞技机器人——紧凑装甲躯干 + 独立头盔目镜 +
 * 双足磁浮轮足 + 两片能量臂刃 + 背部推进鳍。不同位置有不同轮廓：
 *   门将更宽厚带双角护盾；后卫肩甲加厚带盾板；中场带雷达盘与信标天线；前锋修长带尾翼与鼻锥。
 * 颜色由球队配色与球员头像 hue 决定；模型面向 +x。
 */
export type RobotRole = 'GK' | 'DEF' | 'MID' | 'FWD';

export interface RobotPalette {
  primary: string;
  secondary: string;
  glow: string;
  chassis: string;
  dark: string;
}

export interface RobotModel {
  root: THREE.Group;
  /** 身体可晃动部分（装甲、头部），用于奔跑倾斜/蓄力 */
  body: THREE.Group;
  /** 显示在头顶的发光目镜材质（每个球员独立克隆） */
  visorMat: THREE.MeshStandardMaterial;
  glowMats: THREE.MeshStandardMaterial[];
  /** 头顶轮廓环（选中高亮、能量条基座用） */
  baseRing: THREE.Mesh;
  /** 推进器光点位置（世界坐标由 root 决定，留给 VFX 用） */
  exhaustPoints: THREE.Object3D[];
  wheels: THREE.Object3D[];
}

function mat(hex: string, opts: Partial<THREE.MeshStandardMaterialParameters> = {}): THREE.MeshStandardMaterial {
  return new THREE.MeshStandardMaterial({ color: new THREE.Color(hex), roughness: 0.42, metalness: 0.55, ...opts });
}

export function buildRobotModel(role: RobotRole, p: RobotPalette, monogramHue: number): RobotModel {
  const root = new THREE.Group();
  const body = new THREE.Group();
  root.add(body);

  const hueColor = new THREE.Color().setHSL((monogramHue % 360) / 360, 0.76, 0.58);
  const dims: Record<RobotRole, { w: number; h: number; d: number; wing: number }> = {
    GK: { w: 0.112, h: 0.176, d: 0.128, wing: 0.07 },
    DEF: { w: 0.102, h: 0.162, d: 0.124, wing: 0.058 },
    MID: { w: 0.088, h: 0.166, d: 0.122, wing: 0.052 },
    FWD: { w: 0.084, h: 0.158, d: 0.134, wing: 0.06 },
  };
  const d = dims[role];

  const chassisMat = mat(p.chassis, { roughness: 0.34, metalness: 0.78 });
  const darkMat = mat('#0A0F13', { roughness: 0.62, metalness: 0.35 });
  const primaryMat = mat(p.primary, { roughness: 0.3, metalness: 0.5 });
  const secondaryMat = mat(p.secondary, { roughness: 0.32, metalness: 0.62 });
  const glowMat = mat(p.glow, { emissive: new THREE.Color(p.glow), emissiveIntensity: 1.5, roughness: 0.28, metalness: 0.2 });
  const glowMats: THREE.MeshStandardMaterial[] = [glowMat];

  // --- 1) 骨盆 / 磁浮底盘 ---
  const pelvis = new THREE.Mesh(new THREE.CylinderGeometry(d.w * 0.5, d.w * 0.58, 0.03, 8), chassisMat);
  pelvis.position.y = 0.062;
  pelvis.scale.z = 1.1;
  body.add(pelvis);
  const skirt = new THREE.Mesh(new THREE.TorusGeometry(d.w * 0.56, 0.0034, 6, 20), glowMat);
  skirt.rotation.x = Math.PI / 2;
  skirt.position.y = 0.05;
  skirt.scale.y = 0.85;
  body.add(skirt);

  // --- 2) 双足：短大腿 + 磁浮轮足（不是大型人形，脚踝轮毂可见）---
  const wheels: THREE.Object3D[] = [];
  const wheelGeo = new THREE.SphereGeometry(0.019, 12, 10);
  for (const sz of [-1, 1]) {
    const hip = new THREE.Mesh(new THREE.SphereGeometry(0.014, 10, 8), darkMat);
    hip.position.set(0.0, 0.058, sz * 0.034);
    body.add(hip);
    const thigh = new THREE.Mesh(new THREE.BoxGeometry(0.022, 0.04, 0.02), chassisMat);
    thigh.position.set(0.004, 0.04, sz * 0.036);
    thigh.rotation.x = sz * 0.12;
    body.add(thigh);
    const shin = new THREE.Mesh(new THREE.BoxGeometry(0.018, 0.026, 0.018), secondaryMat);
    shin.position.set(0.008, 0.022, sz * 0.038);
    body.add(shin);
    // 轮足（脚踝处）
    const w = new THREE.Group();
    const tire = new THREE.Mesh(wheelGeo, darkMat);
    tire.scale.set(0.82, 0.72, 1.05);
    w.add(tire);
    const rim = new THREE.Mesh(new THREE.TorusGeometry(0.0095, 0.003, 6, 12), glowMat);
    rim.rotation.y = Math.PI / 2;
    rim.position.x = sz * 0.004;
    w.add(rim);
    w.position.set(0.01, 0.02, sz * 0.042);
    body.add(w);
    wheels.push(w);
    // 脚掌护甲
    const foot = new THREE.Mesh(new THREE.BoxGeometry(0.042, 0.01, 0.026), primaryMat);
    foot.position.set(0.016, 0.01, sz * 0.043);
    body.add(foot);
  }

  // --- 3) 躯干装甲（前倾流线核心）---
  const torso = new THREE.Mesh(new THREE.SphereGeometry(1, 18, 14), primaryMat);
  torso.scale.set(d.d * 0.58, d.h * 0.34, d.w * 0.56);
  torso.position.set(-0.002, 0.112, 0);
  torso.rotation.z = -0.12;
  body.add(torso);
  // 胸甲（次级色，正面）
  const chest = new THREE.Mesh(new THREE.BoxGeometry(0.02, 0.036, d.w * 0.56), secondaryMat);
  chest.position.set(d.d * 0.29, 0.112, 0);
  chest.rotation.z = -0.1;
  body.add(chest);
  // 胸口能量核心
  const core = new THREE.Mesh(new THREE.OctahedronGeometry(0.009, 0), glowMat);
  core.position.set(d.d * 0.36, 0.112, 0);
  body.add(core);
  // 背部脊甲
  const ridge = new THREE.Mesh(new THREE.CapsuleGeometry(d.w * 0.2, d.h * 0.16, 4, 10), secondaryMat);
  ridge.rotation.x = Math.PI / 2;
  ridge.position.set(-0.028, 0.122, 0);
  ridge.scale.set(1, 0.94, 0.9);
  body.add(ridge);

  // --- 4) 独立头盔 + 发光目镜（朝 +x）---
  const headGroup = new THREE.Group();
  headGroup.position.set(0.012, 0.158, 0);
  const helmet = new THREE.Mesh(new THREE.SphereGeometry(1, 16, 12), primaryMat);
  helmet.scale.set(0.034, 0.028, 0.038);
  headGroup.add(helmet);
  // 头盔下沿深色面罩
  const mask = new THREE.Mesh(new THREE.BoxGeometry(0.03, 0.02, 0.062), darkMat);
  mask.position.set(0.018, -0.004, 0);
  headGroup.add(mask);
  const visorMat = mat('#0A1216', { emissive: new THREE.Color(p.glow), emissiveIntensity: 2.0, roughness: 0.15, metalness: 0.3 });
  glowMats.push(visorMat);
  const visorBar = new THREE.Mesh(new THREE.BoxGeometry(0.012, 0.017, d.w * 0.62), visorMat);
  visorBar.position.set(0.033, 0.001, 0);
  headGroup.add(visorBar);
  const eyeMat = mat('#FFF6E6', { emissive: new THREE.Color('#FFF3DD'), emissiveIntensity: 1.6, roughness: 0.1 });
  for (const sz of [-1, 1]) {
    const eye = new THREE.Mesh(new THREE.SphereGeometry(0.0058, 10, 8), eyeMat);
    eye.position.set(0.039, 0.001, sz * d.w * 0.22);
    headGroup.add(eye);
  }
  // 头顶小鳍 / 天线
  const crest = new THREE.Mesh(new THREE.ConeGeometry(0.008, 0.026, 4), secondaryMat);
  crest.position.set(-0.006, 0.03, 0);
  crest.rotation.z = 0.35;
  headGroup.add(crest);
  body.add(headGroup);

  // --- 5) 双臂：肩球 + 上臂 + 能量臂刃（风格化机械臂，不做五指手）---
  for (const sz of [-1, 1]) {
    const shoulder = new THREE.Mesh(new THREE.SphereGeometry(0.017, 10, 8), secondaryMat);
    shoulder.position.set(0.0, 0.132, sz * d.w * 0.55);
    body.add(shoulder);
    const upper = new THREE.Mesh(new THREE.CapsuleGeometry(0.009, 0.028, 4, 8), chassisMat);
    upper.position.set(0.012, 0.112, sz * (d.w * 0.64));
    upper.rotation.x = sz * -0.35;
    upper.rotation.z = -0.55;
    body.add(upper);
    const forearm = new THREE.Mesh(new THREE.BoxGeometry(0.034, 0.016, 0.018), primaryMat);
    forearm.position.set(0.036, 0.094, sz * (d.w * 0.66));
    forearm.rotation.z = -0.35;
    forearm.rotation.y = sz * 0.25;
    body.add(forearm);
    // 臂刃（hue 色，向后上方掠起）
    const blade = new THREE.Mesh(new THREE.ConeGeometry(d.w * 0.16, d.wing + 0.03, 4), mat(hueColor.getStyle(), { roughness: 0.32, metalness: 0.6 }));
    blade.position.set(-0.022, 0.128, sz * (d.w * 0.62 + 0.014));
    blade.rotation.z = -0.5;
    blade.rotation.x = sz * -0.42;
    blade.scale.z = 0.34;
    body.add(blade);
    // 侧身状态灯条
    const stripe = new THREE.Mesh(new THREE.BoxGeometry(0.032, 0.004, 0.004), glowMat);
    stripe.position.set(0.0, 0.09, sz * d.w * 0.565);
    body.add(stripe);
  }

  // --- 6) 位置专属特征 ---
  if (role === 'FWD') {
    // 前锋：两片后掠能量尾翼 + 鼻锥
    const tailMat = mat(p.glow, { emissive: new THREE.Color(p.glow), emissiveIntensity: 1.2, roughness: 0.3 });
    glowMats.push(tailMat);
    for (const sz of [-1, 1]) {
      const tail = new THREE.Mesh(new THREE.BoxGeometry(d.d * 0.52, 0.007, 0.026), tailMat);
      tail.position.set(-d.d * 0.34, 0.142, sz * 0.026);
      tail.rotation.x = sz * -0.26;
      tail.rotation.z = 0.22;
      body.add(tail);
    }
    const nose = new THREE.Mesh(new THREE.ConeGeometry(0.012, 0.04, 8), secondaryMat);
    nose.rotation.z = -Math.PI / 2 - 0.1;
    nose.position.set(d.d * 0.36, 0.1, 0);
    body.add(nose);
  } else if (role === 'MID') {
    // 中场：后置扫描天线 + 背部雷达盘
    const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.0032, 0.0046, 0.04, 6), secondaryMat);
    mast.position.set(-0.034, 0.172, 0.014);
    mast.rotation.z = 0.32;
    body.add(mast);
    const beacon = new THREE.Mesh(new THREE.OctahedronGeometry(0.0075, 0), glowMat);
    beacon.position.set(-0.042, 0.192, 0.014);
    body.add(beacon);
    const dish = new THREE.Mesh(new THREE.CylinderGeometry(0.019, 0.008, 0.01, 10), secondaryMat);
    dish.position.set(-0.026, 0.146, -0.018);
    dish.rotation.z = 0.85;
    body.add(dish);
  } else if (role === 'DEF') {
    // 后卫：双肩加厚装甲板 + 正面盾形护板
    for (const sz of [-1, 1]) {
      const pad = new THREE.Mesh(new THREE.BoxGeometry(0.048, 0.014, 0.026), secondaryMat);
      pad.position.set(-0.002, 0.142, sz * d.w * 0.48);
      pad.rotation.x = sz * 0.38;
      body.add(pad);
    }
    const shield = new THREE.Mesh(new THREE.CircleGeometry(0.028, 5), mat(p.chassis, { metalness: 0.8, roughness: 0.3 }));
    shield.position.set(0.012, 0.1, d.w * 0.585);
    shield.rotation.y = Math.PI / 2;
    body.add(shield);
  } else {
    // 门将：宽体面甲 + 头顶双角（拦截网轮廓）
    const visorMask = new THREE.Mesh(new THREE.BoxGeometry(0.016, 0.03, d.w * 0.86), secondaryMat);
    visorMask.position.set(d.d * 0.25, 0.158, 0);
    visorMask.rotation.z = -0.12;
    body.add(visorMask);
    for (const sz of [-1, 1]) {
      const horn = new THREE.Mesh(new THREE.ConeGeometry(0.011, 0.044, 4), mat(p.glow, { emissive: new THREE.Color(p.glow), emissiveIntensity: 1.0 }));
      horn.position.set(-0.008, 0.178, sz * 0.038);
      horn.rotation.x = sz * 0.22;
      horn.rotation.z = 0.22;
      body.add(horn);
    }
  }

  // --- 7) 头顶轮廓环（选中/归属）---
  const baseRing = new THREE.Mesh(
    new THREE.TorusGeometry(0.058, 0.0036, 6, 28),
    new THREE.MeshStandardMaterial({ color: new THREE.Color(p.glow), emissive: new THREE.Color(p.glow), emissiveIntensity: 1.1, roughness: 0.3, metalness: 0.2 }),
  );
  baseRing.rotation.x = Math.PI / 2;
  baseRing.position.y = 0.008;
  root.add(baseRing);

  // 推进器发光点（两处）
  const exhaustPoints: THREE.Object3D[] = [];
  for (const sz of [-1, 1]) {
    const e = new THREE.Object3D();
    e.position.set(-d.d * 0.5, 0.1, sz * d.w * 0.36);
    body.add(e);
    exhaustPoints.push(e);
  }

  return { root, body, visorMat, glowMats, baseRing, exhaustPoints, wheels };
}

/** 头顶轮廓环的选中态。 */
export function setRobotSelected(model: RobotModel, selected: boolean, color: string): void {
  const m = model.baseRing.material as THREE.MeshStandardMaterial;
  m.color.set(selected ? '#FFF2D2' : color);
  m.emissive.set(selected ? '#FFF2D2' : color);
  m.emissiveIntensity = selected ? 2.8 : 1.0;
  const s = selected ? 1.24 : 1;
  model.baseRing.scale.setScalar(s);
}
