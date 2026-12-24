import { describe, expect, it } from 'vitest';
import { TEAMS, FORMATIONS, TACTICS, SKILLS, SKILL_BY_ID, ARENA, GOAL, BALL, CONTAINMENT } from '../src/config';

describe('S1 数据配置契约', () => {
  it('战台尺寸符合需求：长 4m、宽 1.5m、高 0.7m，每侧 5 个战箱插槽', () => {
    expect(ARENA.length).toBe(4.0);
    expect(ARENA.width).toBe(1.5);
    expect(ARENA.height).toBe(0.7);
    expect(ARENA.slotCountPerSide).toBe(5);
  });

  it('球门完全位于围挡之内，球半径与机器人比例合理', () => {
    expect(GOAL.halfWidth).toBeLessThan(CONTAINMENT.halfW);
    expect(GOAL.height).toBeGreaterThan(BALL.radius * 4);
    expect(BALL.radius).toBe(0.025);
    expect(CONTAINMENT.halfL + GOAL.depth).toBeGreaterThan(ARENA.halfLength - 0.01);
  });

  it('两支球队各 6 张战卡、5 人首发，编号与 ID 唯一', () => {
    expect(TEAMS.length).toBe(2);
    for (const team of TEAMS) {
      expect(team.players.length).toBe(6);
      expect(new Set(team.players.map((p) => p.id)).size).toBe(6);
      expect(new Set(team.players.map((p) => p.number)).size).toBe(6);
    }
    const ids = TEAMS.flatMap((t) => t.players.map((p) => p.id));
    expect(new Set(ids).size).toBe(12);
  });

  it('每张战卡包含需求 §2.4 的全部字段且属性在 0–100', () => {
    for (const team of TEAMS) {
      for (const p of team.players) {
        expect(p.number).toBeGreaterThan(0);
        expect(p.name.length).toBeGreaterThan(0);
        expect(p.avatar.monogram.length).toBeGreaterThan(0);
        expect(['GK', 'DEF', 'MID', 'FWD']).toContain(p.position);
        expect(p.personality.title.length).toBeGreaterThan(0);
        expect(Object.keys(p.base)).toHaveLength(6);
        expect(Object.keys(p.technical)).toHaveLength(7);
        for (const [k, v] of [...Object.entries(p.base), ...Object.entries(p.technical)]) {
          expect(Number.isFinite(v), `${p.id}.${k}`).toBe(true);
          expect(v).toBeGreaterThanOrEqual(0);
          expect(v).toBeLessThanOrEqual(100);
        }
        expect(p.growthRate).toBeGreaterThan(0);
        expect(Array.isArray(p.growthLog)).toBe(true);
      }
    }
  });

  it('每队各有 1 名守门员与 1 名绝招持有者，且技能引用有效', () => {
    for (const team of TEAMS) {
      expect(team.players.filter((p) => p.position === 'GK')).toHaveLength(1);
      const owners = team.players.filter((p) => p.signatureSkillId);
      expect(owners).toHaveLength(1);
      const skill = SKILL_BY_ID[owners[0].signatureSkillId!];
      expect(skill).toBeDefined();
      expect(skill.type).toBe('specialShot');
      expect(skill.energyCost).toBeGreaterThan(0);
      expect(skill.cooldownMs).toBeGreaterThan(0);
      expect(skill.speed).toBeGreaterThan(0);
      expect(skill.fx.sfx.length).toBeGreaterThan(0);
    }
  });

  it('同一球队球员能力/个性确有差异', () => {
    for (const team of TEAMS) {
      const outfield = team.players.filter((p) => p.position !== 'GK');
      const speeds = new Set(outfield.map((p) => p.base.speed));
      expect(speeds.size).toBeGreaterThan(1);
      const titles = new Set(team.players.map((p) => p.personality.title));
      expect(titles.size).toBe(team.players.length);
    }
  });

  it('每套阵型恰好 5 个槽位、1 个门将、槽位键唯一且坐标合法', () => {
    expect(FORMATIONS.length).toBeGreaterThanOrEqual(3);
    for (const f of FORMATIONS) {
      expect(f.slots).toHaveLength(5);
      expect(f.slots.filter((s) => s.duty === 'keeper')).toHaveLength(1);
      expect(new Set(f.slots.map((s) => s.key)).size).toBe(5);
      for (const s of f.slots) {
        expect(s.x).toBeGreaterThan(0);
        expect(s.x).toBeLessThan(0.85);
        expect(Math.abs(s.z)).toBeLessThanOrEqual(1);
      }
    }
    expect(new Set(FORMATIONS.map((f) => f.id)).size).toBe(FORMATIONS.length);
  });

  it('8 条战术指令互不相同且不是换皮：核心参数确有差异', () => {
    expect(TACTICS).toHaveLength(9); // standard + 8
    const sigs = TACTICS.map((t) => JSON.stringify(t.params));
    expect(new Set(sigs).size).toBe(TACTICS.length);
    const byId = Object.fromEntries(TACTICS.map((t) => [t.id, t.params]));
    expect(byId.all_attack.lineShift).toBeGreaterThan(byId.standard.lineShift);
    expect(byId.packed_defense.lineShift).toBeLessThan(byId.standard.lineShift);
    expect(byId.high_press.pressHeight).toBeLessThan(byId.standard.pressHeight);
    expect(byId.wing_break.attackWidth).toBeGreaterThan(byId.standard.attackWidth);
    expect(byId.central_break.attackWidth).toBeLessThan(byId.standard.attackWidth);
    expect(byId.all_out.keeperLine).toBeGreaterThan(byId.standard.keeperLine);
    expect(byId.quick_pass.quickPass).toBeGreaterThan(byId.standard.quickPass);
  });

  it('绝招配置独立且两类王牌机制镜像', () => {
    expect(SKILLS).toHaveLength(2);
    expect(SKILLS[0].curveAccel).toBeGreaterThan(0);
    expect(SKILLS[1].curveAccel).toBeLessThan(0);
    expect(SKILLS[0].name).not.toBe(SKILLS[1].name);
  });
});
