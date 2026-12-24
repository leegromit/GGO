import { Match } from '../src/sim/match';
import type { MatchEvent } from '../src/sim/events';

/**
 * 无头整场模拟：用于回归与调参。
 * 用法：tsx scripts/headless-match.ts [--ms=45000] [--seed=20260714] [--halves=2] [--verbose]
 */
const args = process.argv.slice(2);
const getArg = (name: string, def: string): string => {
  const hit = args.find((a) => a.startsWith(`--${name}=`));
  return hit ? hit.split('=')[1] : def;
};
const halfMs = Number(getArg('ms', '45000'));
const seed = Number(getArg('seed', '20260714'));
const halves = Number(getArg('halves', '2'));
const verbose = args.includes('--verbose');
const fouls = getArg('fouls', '1') === '1';

const m = new Match({ seed, halfMs, foulsEnabled: fouls, mode: 'exhibition' });
const t0 = Date.now();
const counts: Record<string, number> = {};
const notes: string[] = [];
let lastSeenSeq = 0;

function pump(ms: number): void {
  // 用比赛时钟推进：进球庆祝/犯规停表不消耗比赛时间，因此一直推进到该阶段结束
  const limit = ms * 4 + 30_000;
  let spent = 0;
  while (m.stage === 'playing' && spent < limit) {
    const chunk = Math.min(250, limit - spent);
    spent += chunk;
    m.advance(chunk);
  }
}

function harvest(): void {
  for (const e of m.eventLog) {
    if (e.seq <= lastSeenSeq) continue;
    lastSeenSeq = e.seq;
    counts[e.type] = (counts[e.type] ?? 0) + 1;
    if (e.type === 'goal') {
      const scorer = e.scorerId ? m.player(e.scorerId) : null;
      notes.push(`[${(e.clockMs / 1000).toFixed(1)}s] GOAL ${m.teams[e.team].data.name} ${e.ownGoal ? '对方乌龙' : '#' + scorer?.card.number + ' ' + scorer?.card.name}${e.assistId ? ' 助攻:' + m.player(e.assistId)?.card.name : ''} (${e.score[0]}:${e.score[1]})`);
    } else if (e.type === 'skillLaunch' || e.type === 'skillCast' || e.type === 'save' || e.type === 'post' || e.type === 'foul') {
      if (verbose) notes.push(`[${(e.clockMs / 1000).toFixed(1)}s] ${JSON.stringify(e)}`);
    }
    if (verbose && e.type === 'tactic') notes.push(`[${(e.clockMs / 1000).toFixed(1)}s] tactic ${m.teams[e.team].data.name} -> ${e.tacticId}`);
  }
}

pump(halfMs);
harvest();
if (verbose) console.log('half1', m.stage, m.summary().score, m.teams[0].tacticId, m.teams[1].tacticId);
if (m.stage === 'halfTime' && halves > 1) {
  m.startSecondHalf();
  pump(halfMs);
  harvest();
}
const sum = m.summary();
const real = Date.now() - t0;

const fmt = (label: string, v: unknown): string => {
  const s = Array.isArray(v) ? `[${v.join(', ')}]` : String(v);
  return `${label}=${s}`;
};
console.log(`seed=${seed} halfMs=${halfMs} halves=${halves} fouls=${fouls} realMs=${real} simTicks=${m.tickCount}`);
console.log(`stage=${m.stage} half=${m.half} halfRemaining=${m.halfRemainingMs.toFixed(0)} totalClock=${(m.totalClockMs / 1000).toFixed(1)}s`);
console.log(`halfClock=${(m.halfClockMs / 1000).toFixed(1)}s`);
const halfTimes = m.teams.map((t) => t.tacticId);
console.log(fmt('score', sum.score), fmt('winner', sum.winner), fmt('tactics', halfTimes));
console.log('team data:');
for (let i = 0; i < 2; i++) {
  const t = m.teams[i];
  console.log(
    `  ${t.data.name}: shots=${t.shots} onTarget=${t.shotsOnTarget} passes=${t.passes} completed=${t.passesCompleted} ` +
    `tackles=${t.tackles} won=${t.tacklesWon} intercepts=${t.interceptions} saves=${t.saves} skills=${t.skillUses} poss=${(t.possessionMs / 1000).toFixed(1)}s`,
  );
  for (const p of t.players) {
    const st = p.stats;
    console.log(`    #${p.card.number} ${p.card.name} ${p.slot.label} [${p.brainMode}] touches=${st.touches} passes=${st.passes}/${st.passesCompleted} shots=${st.shots} goals=${st.goals} tackles=${st.tackles}/${st.tacklesWon} saves=${st.saves} energy=${p.energy.toFixed(0)} cooldown=${p.skillCooldownMs.toFixed(0)} skillUses=${st.skillUses} dist=${st.distance.toFixed(2)}m`);
  }
}
console.log('event counts:', JSON.stringify(counts));
for (const n of notes) console.log('  ' + n);

// 物理/状态自检
for (const p of m.allPlayers()) {
  if (!Number.isFinite(p.pos.x) || !Number.isFinite(p.pos.z) || !Number.isFinite(p.vel.x) || !Number.isFinite(p.vel.z)) {
    console.error('NON-FINITE player', p.id);
    process.exitCode = 2;
  }
}
if (![m.ball.pos.x, m.ball.pos.y, m.ball.pos.z].every(Number.isFinite)) {
  console.error('NON-FINITE ball');
  process.exitCode = 2;
}
if (m.stage !== 'fullTime') {
  console.error('DID NOT REACH FULL TIME:', m.stage);
  process.exitCode = 3;
}
