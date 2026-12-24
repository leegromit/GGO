/**
 * 程序化音效（WebAudio 合成，无外部素材）。
 * - 仅在用户首次交互后创建/恢复 AudioContext，遵守浏览器自动播放策略。
 * - 所有音效只依据比赛事件触发，不参与任何判定。
 */
import type { Match } from '../sim/match';
import type { MatchEvent } from '../sim/events';

let ctx: AudioContext | null = null;
let master: GainNode | null = null;
let muted = false;
let noiseBuffer: AudioBuffer | null = null;

export function unlockAudio(): void {
  if (typeof window === 'undefined') return;
  const AC = window.AudioContext ?? (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext;
  if (!AC) return;
  if (!ctx) {
    ctx = new AC();
    master = ctx.createGain();
    master.gain.value = 0.5;
    master.connect(ctx.destination);
    // 白噪声缓冲：用于人群、哨声、击球、撞击
    const len = ctx.sampleRate * 1.2;
    noiseBuffer = ctx.createBuffer(1, len, ctx.sampleRate);
    const data = noiseBuffer.getChannelData(0);
    for (let i = 0; i < len; i++) data[i] = Math.random() * 2 - 1;
  }
  if (ctx.state === 'suspended') void ctx.resume();
}

export function setAudioMuted(m: boolean): void {
  muted = m;
  if (master && ctx) master.gain.setTargetAtTime(m ? 0 : 0.5, ctx.currentTime, 0.03);
}
export function isAudioMuted(): boolean {
  return muted;
}
export function audioAvailable(): boolean {
  return ctx !== null;
}

function env(g: GainNode, t0: number, peak: number, attack: number, decay: number): void {
  g.gain.cancelScheduledValues(t0);
  g.gain.setValueAtTime(0.0001, t0);
  g.gain.exponentialRampToValueAtTime(Math.max(0.0002, peak), t0 + attack);
  g.gain.exponentialRampToValueAtTime(0.0001, t0 + attack + decay);
}

function tone(type: OscillatorType, freq0: number, freq1: number, dur: number, peak: number, when = 0, lowpass?: number): void {
  if (!ctx || !master || muted) return;
  const t0 = ctx.currentTime + when;
  const osc = ctx.createOscillator();
  const g = ctx.createGain();
  osc.type = type;
  osc.frequency.setValueAtTime(freq0, t0);
  if (freq1 !== freq0) osc.frequency.exponentialRampToValueAtTime(Math.max(20, freq1), t0 + dur);
  env(g, t0, peak, Math.min(0.012, dur * 0.15), dur);
  if (lowpass) {
    const f = ctx.createBiquadFilter();
    f.type = 'lowpass';
    f.frequency.value = lowpass;
    osc.connect(f); f.connect(g);
  } else osc.connect(g);
  g.connect(master);
  osc.start(t0);
  osc.stop(t0 + dur + 0.05);
}

function noise(dur: number, peak: number, when = 0, filterType: BiquadFilterType = 'bandpass', freq0 = 1200, freq1 = freq0, q = 1): void {
  if (!ctx || !master || muted || !noiseBuffer) return;
  const t0 = ctx.currentTime + when;
  const src = ctx.createBufferSource();
  src.buffer = noiseBuffer;
  src.loop = true;
  const f = ctx.createBiquadFilter();
  f.type = filterType;
  f.Q.value = q;
  f.frequency.setValueAtTime(freq0, t0);
  f.frequency.exponentialRampToValueAtTime(Math.max(40, freq1), t0 + dur);
  const g = ctx.createGain();
  env(g, t0, peak, Math.min(0.018, dur * 0.2), dur);
  src.connect(f); f.connect(g); g.connect(master);
  src.start(t0);
  src.stop(t0 + dur + 0.06);
}

export type SoundKind = 'ui' | 'uiConfirm' | 'kick' | 'pass' | 'shot' | 'skillCast' | 'skillLaunch' | 'goal' | 'whistle' | 'save' | 'post' | 'wall' | 'tackle' | 'foul' | 'intercept' | 'reject';

export function playSfx(kind: SoundKind): void {
  if (!ctx || muted) return;
  switch (kind) {
    case 'ui':
      tone('sine', 680, 760, 0.055, 0.08);
      break;
    case 'uiConfirm':
      tone('sine', 520, 560, 0.07, 0.09);
      tone('sine', 780, 820, 0.09, 0.07, 0.055);
      break;
    case 'kick':
      noise(0.09, 0.32, 0, 'bandpass', 420, 190, 1.4);
      tone('sine', 140, 62, 0.1, 0.24);
      break;
    case 'pass':
      noise(0.06, 0.2, 0, 'bandpass', 700, 320, 1.2);
      tone('sine', 190, 95, 0.07, 0.13);
      break;
    case 'shot':
      noise(0.11, 0.44, 0, 'bandpass', 800, 150, 0.9);
      tone('triangle', 120, 46, 0.16, 0.36);
      tone('sine', 520, 240, 0.08, 0.08, 0.01);
      break;
    case 'skillCast':
      // 蓄力上升音：两个音高反向滑动
      tone('sawtooth', 90, 440, 0.26, 0.12, 0, 1600);
      tone('sine', 220, 880, 0.26, 0.16);
      noise(0.26, 0.16, 0, 'bandpass', 400, 2400, 2.4);
      break;
    case 'skillLaunch':
      noise(0.5, 0.5, 0, 'lowpass', 3200, 180, 0.8);
      tone('sawtooth', 880, 150, 0.3, 0.2, 0, 2200);
      tone('sine', 1320, 330, 0.24, 0.15, 0.02);
      tone('triangle', 220, 55, 0.4, 0.32, 0.03);
      noise(0.22, 0.22, 0.18, 'bandpass', 2200, 700, 2.2);
      break;
    case 'goal':
      // 短促号角 + 观众欢呼噪声托底
      for (const [dt, f] of [[0, 392], [0.14, 523.25], [0.28, 659.25], [0.46, 783.99]] as [number, number][]) {
        tone('sawtooth', f, f * 0.995, 0.3, 0.13, dt, 2600);
        tone('triangle', f / 2, f / 2, 0.32, 0.1, dt);
      }
      noise(2.0, 0.34, 0.05, 'bandpass', 950, 760, 0.6);
      noise(1.8, 0.2, 0.1, 'highpass', 2600, 2200, 0.5);
      tone('sine', 98, 60, 0.35, 0.25, 0.02);
      break;
    case 'whistle':
      // 裁判哨：高频双音 + 轻微颤动
      tone('sine', 2480, 2780, 0.16, 0.2);
      tone('sine', 2560, 2700, 0.16, 0.14, 0.008);
      tone('sine', 2650, 2520, 0.22, 0.17, 0.21);
      noise(0.3, 0.1, 0, 'bandpass', 3200, 3000, 3);
      break;
    case 'save':
      noise(0.13, 0.4, 0, 'bandpass', 520, 210, 1.1);
      tone('sine', 160, 70, 0.14, 0.24);
      tone('sine', 392, 330, 0.1, 0.09, 0.03);
      break;
    case 'post':
      // 金属门柱：非谐泛音衰减
      tone('sine', 1420, 1340, 0.5, 0.26);
      tone('sine', 2280, 2100, 0.34, 0.14);
      tone('sine', 3670, 3500, 0.22, 0.08);
      noise(0.06, 0.2, 0, 'highpass', 4000, 3600, 0.8);
      break;
    case 'wall':
      noise(0.1, 0.25, 0, 'bandpass', 300, 120, 0.9);
      tone('sine', 110, 62, 0.12, 0.16);
      break;
    case 'tackle':
      noise(0.09, 0.26, 0, 'bandpass', 380, 140, 0.9);
      tone('triangle', 95, 52, 0.12, 0.2);
      break;
    case 'foul':
      playSfx('whistle');
      noise(0.1, 0.2, 0.04, 'bandpass', 300, 120, 0.9);
      break;
    case 'intercept':
      tone('sine', 440, 660, 0.1, 0.08);
      noise(0.07, 0.16, 0, 'bandpass', 900, 420, 1.1);
      break;
    case 'reject':
      tone('square', 220, 160, 0.11, 0.075, 0, 1200);
      tone('square', 170, 150, 0.15, 0.06, 0.12, 1200);
      break;
  }
}

export function playSfxForEvent(ev: MatchEvent, _match: Match): void {
  switch (ev.type) {
    case 'pass':
      playSfx('pass');
      break;
    case 'shot':
      playSfx(ev.special ? 'skillLaunch' : 'shot');
      break;
    case 'goal':
      playSfx('goal');
      break;
    case 'save':
      playSfx('save');
      break;
    case 'post':
      playSfx('post');
      break;
    case 'wall':
      if ((ev.speed ?? 0) > 1.8) playSfx('wall');
      break;
    case 'tackle':
      playSfx('tackle');
      break;
    case 'foul':
      playSfx('foul');
      break;
    case 'intercept':
      playSfx('intercept');
      break;
    case 'skillCast':
      playSfx('skillCast');
      break;
    case 'kickoff':
      playSfx('whistle');
      break;
    case 'halfEnd':
    case 'fullTime':
      playSfx('whistle');
      break;
    case 'skillRejected':
      playSfx('reject');
      break;
    case 'command':
    case 'tactic':
    case 'formation':
    case 'passComplete':
    case 'passLost':
    case 'hit':
    case 'looseBall':
      break;
    default:
      break;
  }
}
