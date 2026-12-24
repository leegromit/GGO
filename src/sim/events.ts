import type { V2, V3 } from './math';

/**
 * 比赛事件（渲染层用来做 VFX / 音效 / 战报，不参与判定）。
 * 所有事件都带有发生时的 match clock 与序号，便于 UI/测试按顺序消费。
 */
export type MatchEvent =
  | { type: 'kickoff'; team: number; half: number; clockMs: number; seq: number }
  | { type: 'halfEnd'; half: number; clockMs: number; seq: number; score: [number, number] }
  | { type: 'fullTime'; clockMs: number; seq: number; score: [number, number]; winner: number | null }
  | { type: 'goal'; team: number; scorerId: string | null; assistId: string | null; ownGoal: boolean; clockMs: number; seq: number; score: [number, number]; x: number; z: number }
  | { type: 'shot'; playerId: string; team: number; onTarget: boolean; x0: number; z0: number; targetX: number; targetZ: number; clockMs: number; seq: number; special: boolean }
  | { type: 'pass'; fromId: string; team: number; toId: string | null; success?: boolean; clockMs: number; seq: number; speed: number }
  | { type: 'passComplete'; fromId: string; toId: string; team: number; clockMs: number; seq: number }
  | { type: 'passLost'; fromId: string; team: number; interceptorId?: string; clockMs: number; seq: number }
  | { type: 'tackle'; tacklerId: string; victimId: string; team: number; won: boolean; clockMs: number; seq: number }
  | { type: 'intercept'; interceptorId: string; fromId: string; team: number; clockMs: number; seq: number }
  | { type: 'save'; keeperId: string; team: number; clockMs: number; seq: number; skill: boolean }
  | { type: 'skillCast'; playerId: string; team: number; skillId: string; clockMs: number; seq: number }
  | { type: 'skillLaunch'; playerId: string; team: number; skillId: string; clockMs: number; seq: number; pos: V3; goalX: number; goalZ: number }
  | { type: 'skillRejected'; playerId: string; skillId: string; reason: string; clockMs: number; seq: number }
  | { type: 'skillEnd'; skillId: string; team: number; clockMs: number; seq: number }
  | { type: 'foul'; offenderId: string; victimId: string; team: number; clockMs: number; seq: number; x: number; z: number }
  | { type: 'post'; x: number; z: number; clockMs: number; seq: number }
  | { type: 'wall'; x: number; z: number; speed: number; clockMs: number; seq: number }
  | { type: 'command'; leaderId: number; command: string; targetId: string | null; team: number; clockMs: number; seq: number; understood: string }
  | { type: 'tactic'; team: number; tacticId: string; clockMs: number; seq: number }
  | { type: 'formation'; team: number; formationId: string; clockMs: number; seq: number }
  | { type: 'substitution'; team: number; outId: string; inId: string; clockMs: number; seq: number }
  | { type: 'looseBall'; x: number; z: number; clockMs: number; seq: number }
  | { type: 'hit'; x: number; z: number; strength: number; kind: 'body' | 'deflect'; clockMs: number; seq: number };

export type MatchEventType = MatchEvent['type'];

export type MatchEventInput = MatchEvent extends infer E ? (E extends { clockMs: number; seq: number } ? Omit<E, 'clockMs' | 'seq'> : never) : never;

export interface Vec2Like extends V2 {}
