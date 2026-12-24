export interface V2 {
  x: number;
  z: number;
}
export interface V3 {
  x: number;
  y: number;
  z: number;
}

export const v2 = (x = 0, z = 0): V2 => ({ x, z });
export const clone2 = (a: V2): V2 => ({ x: a.x, z: a.z });
export const add2 = (a: V2, b: V2): V2 => ({ x: a.x + b.x, z: a.z + b.z });
export const sub2 = (a: V2, b: V2): V2 => ({ x: a.x - b.x, z: a.z - b.z });
export const mul2 = (a: V2, s: number): V2 => ({ x: a.x * s, z: a.z * s });
export const dot2 = (a: V2, b: V2): number => a.x * b.x + a.z * b.z;
export const len2 = (a: V2): number => Math.hypot(a.x, a.z);
export const dist2 = (a: V2, b: V2): number => Math.hypot(a.x - b.x, a.z - b.z);
export const distSq2 = (a: V2, b: V2): number => (a.x - b.x) ** 2 + (a.z - b.z) ** 2;
export function norm2(a: V2): V2 {
  const l = Math.hypot(a.x, a.z);
  return l > 1e-9 ? { x: a.x / l, z: a.z / l } : { x: 0, z: 0 };
}
export function perp2(a: V2): V2 {
  return { x: -a.z, z: a.x };
}
export function rotate2(a: V2, angle: number): V2 {
  const c = Math.cos(angle);
  const s = Math.sin(angle);
  return { x: a.x * c - a.z * s, z: a.x * s + a.z * c };
}
export function clamp(v: number, lo: number, hi: number): number {
  return v < lo ? lo : v > hi ? hi : v;
}
export function clamp01(v: number): number {
  return clamp(v, 0, 1);
}
export function lerp(a: number, b: number, t: number): number {
  return a + (b - a) * t;
}
export function lerp2(a: V2, b: V2, t: number): V2 {
  return { x: a.x + (b.x - a.x) * t, z: a.z + (b.z - a.z) * t };
}
export function lerpAngle(a: number, b: number, t: number): number {
  let d = ((b - a + Math.PI) % (Math.PI * 2)) - Math.PI;
  if (d < -Math.PI) d += Math.PI * 2;
  return a + d * t;
}
/** 朝向角约定：0 朝向 +x（右）；angle = atan2(z, x)。 */
export function angleTo(from: V2, to: V2): number {
  return Math.atan2(to.z - from.z, to.x - from.x);
}
export function dirFromAngle(a: number): V2 {
  return { x: Math.cos(a), z: Math.sin(a) };
}
/** 指数阻尼插值因子（帧率/步长无关）。 */
export function damp(current: number, target: number, lambda: number, dt: number): number {
  return target + (current - target) * Math.exp(-lambda * dt);
}
export function sigmoid(x: number): number {
  return 1 / (1 + Math.exp(-x));
}

/** 可复现伪随机数（mulberry32）：同一种子同一次输入 → 相同结果。 */
export function makeRng(seed: number): () => number {
  let a = seed >>> 0;
  return () => {
    a |= 0;
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

import { ARENA } from '../config/arena';

/** 纯数学版：世界坐标 → 该队归一化进攻坐标（x 0..1 从本方门线到对方门线，z ∈[-1,1] 左路为负）。 */
export function toAttackFrame(team: number, p: V2): V2 {
  const d = team === 0 ? 1 : -1;
  const l = ARENA.halfLength - ARENA.rimThickness;
  const w = ARENA.halfWidth - ARENA.rimThickness;
  return { x: d > 0 ? (p.x + l) / (2 * l) : (l - p.x) / (2 * l), z: (p.z / w) * d };
}

/** 纯数学版：归一化进攻坐标 → 世界坐标。 */
export function fromAttackFrame(team: number, rel: V2): V2 {
  const d = team === 0 ? 1 : -1;
  const l = ARENA.halfLength - ARENA.rimThickness;
  const w = ARENA.halfWidth - ARENA.rimThickness;
  const x = d > 0 ? rel.x * 2 * l - l : l - rel.x * 2 * l;
  return { x, z: rel.z * w * d };
}

export function isFinite3(p: V3): boolean {
  return Number.isFinite(p.x) && Number.isFinite(p.y) && Number.isFinite(p.z);
}
