using System;
using System.Collections.Generic;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.6.5 阶段3/4：新队独立战阵触发验证（构造站位+球权 → 条件满足 → 自动激活；移出区域 → 解除）。</summary>
    public static class GGOV06NewArraysRunner
    {
        public static void RunNewArrays()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase"); if (db == null) { Debug.LogError("GGO_V065 missing db"); return; }
            db.BuildIndex();
            var arena = Resources.Load<GGOArenaConfig>("GGOArenaConfig") ?? GGOArenaConfig.CreateDefault();
            var teams = new[] { "lions", "tango", "shura", "shen_dun", "phantom", "wheel", "wolf", "hornet" };
            int pass = 0, fail = 0;
            void Check(string name, bool ok, string detail) { if (ok) pass++; else fail++; Debug.Log($"GGO_V065 {(ok ? "PASS" : "FAIL")} {name} :: {detail}"); }
            foreach (var tid in teams)
            {
                var team = db.Team(tid);
                Check($"team {tid} battleArrayIds non-empty & resolvable", team != null && team.battleArrayIds != null && team.battleArrayIds.Count > 0 && team.battleArrayIds.TrueForAll(id => db.BattleArray(id) != null), team != null ? string.Join(",", team.battleArrayIds) : "null");
                foreach (var aid in team.battleArrayIds)
                {
                    var def = db.BattleArray(aid);
                    if (def == null) continue;
                    bool solved = false; string detail = "";
                    var rng = new GGORng(12345 + aid.Length);
                    // 每个球员在某条件的 zone 内取值；候选范围取条件 zone 内缩 15%
                    var placements = new Dictionary<string, V2>();
                    for (int attempt = 0; attempt < 3000 && !solved; attempt++)
                    {
                        placements.Clear();
                        foreach (var reqId in def.requiredPlayerIds)
                        {
                            var zc = def.conditions.Find(c => c.type == BattleArrayConditionType.PlayerInZone && c.playerId == reqId);
                            if (zc == null) { detail = "required player lacks zone: " + reqId; continue; }
                            float x = Mathf.Lerp(zc.minX, zc.maxX, 0.15f + 0.7f * rng.Next());
                            float z = Mathf.Lerp(zc.minZ, zc.maxZ, 0.15f + 0.7f * rng.Next());
                            placements[reqId] = ToWorld(arena, 0, x, z);
                        }
                        if (placements.Count != def.requiredPlayerIds.Count) continue;
                        bool pairOk = true;
                        foreach (var c in def.conditions)
                        {
                            if (c.type != BattleArrayConditionType.PairDistance) continue;
                            if (!placements.ContainsKey(c.playerId) || !placements.ContainsKey(c.otherPlayerId)) { pairOk = false; break; }
                            float d = V2.Dist(placements[c.playerId], placements[c.otherPlayerId]);
                            if (d < c.minDistance * arena.ArrayDistanceScale || d > c.maxDistance * arena.ArrayDistanceScale) { pairOk = false; break; }
                        }
                        if (!pairOk) continue;
                        // 球/球权条件：控球方选择一名落在球区内的 required 球员持球；非控球方把对手持球者放在球区内
                        string holderId; V2 holderPos;
                        var poss = def.conditions.Find(c => c.type == BattleArrayConditionType.TeamPossession);
                        if (poss == null || poss.requirePossession)
                        {
                            string chosen = null; V2 cp = default;
                            foreach (var pid in def.requiredPlayerIds) { var wp = placements[pid]; var rel = ToAttack(arena, 0, wp); bool inBall = true; foreach (var c in def.conditions) if (c.type == BattleArrayConditionType.BallInZone && !(rel.x >= c.minX && rel.x <= c.maxX && rel.z >= c.minZ && rel.z <= c.maxZ)) inBall = false; if (inBall) { chosen = pid; cp = wp; break; } }
                            if (chosen == null) continue; holderId = chosen; holderPos = cp;
                        }
                        else
                        {
                            var bz = def.conditions.Find(c => c.type == BattleArrayConditionType.BallInZone);
                            float bx = bz != null ? Mathf.Lerp(bz.minX, bz.maxX, 0.5f) : 0.2f; float bzz = 0f;
                            holderId = "chizu_myth"; holderPos = ToWorld(arena, 0, bx, bzz);
                        }
                        var cfg = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = tid, opponentTeamId = "chizu", formationId = team.defaultFormationId, halfSeconds = 30f, seed = 4242, applyGrowth = false, autoSkills = false, mode = GGOMatchMode.Exhibition, starters = new List<string>(team.playerIds.GetRange(0, Mathf.Min(5, team.playerIds.Count))) };
                        var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(true);
                        foreach (var kv in placements) e.DebugPlacePlayer(kv.Key, kv.Value.x, kv.Value.z);
                        // 其余我方球员放到远离区域处，确保不会意外满足其它条件
                        if (!e.DebugGiveBall(holderId, holderPos.x, holderPos.z, 80f)) continue;
                        e.DebugHoldAll(true);
                        string why; if (!e.CheckArrayConditions(0, def, out why)) { detail = why; continue; }
                        // 只保留目标战阵验证自动激活（避免同队其它战阵抢先触发）
                        var saved = team.battleArrayIds; team.battleArrayIds = new List<string> { aid };
                        e.Teams[0].arrayEnergy = 100f; e.Teams[0].arrayCooldownUntil = 0f; e.Advance(GGOMatchEngine.Dt * 2); e.DebugHoldAll(true);
                        bool activated = e.Teams[0].activeArray != null && e.Teams[0].activeArray.arrayId == aid && e.Teams[0].arrayEnergy < 100f && e.Teams[0].arrayTriggers == 1;
                        if (activated)
                        {
                            // 关键球员移出区域 → 应解除
                            var firstReq = def.requiredPlayerIds[0]; e.DebugPlacePlayer(firstReq, -4.2f, -2.6f); e.Teams[0].arrayEnergy = 100f; e.Advance(GGOMatchEngine.Dt * 2);
                            bool broken = e.Teams[0].activeArray == null;
                            solved = true; teams_result[aid] = $"{aid}:{firstReq} triggered=1 broken={broken}";
                            Check($"array {tid}/{def.displayName} ({aid}) 站位满足→自动激活→关键球员离开→解除", broken, $"energy={e.Teams[0].arrayEnergy:0.0} events={e.Events.FindAll(ev => ev.type == "arrayStart" || ev.type == "arrayEnd").Count}");
                        }
                        team.battleArrayIds = saved;
                        if (!solved) detail = "activated=false why=" + (e.Teams[0].activeArray?.arrayId ?? "none");
                    }
                    if (!solved) Check($"array {tid}/{def.displayName} ({aid}) could be activated under valid placement", false, detail);
                }
            }
            Debug.Log($"GGO_V065_DONE passed={pass} failed={fail}");
        }
        static readonly Dictionary<string, string> teams_result = new Dictionary<string, string>();

        static V2 ToWorld(GGOArenaConfig a, int team, float x, float z)
        {
            int d = team == 0 ? 1 : -1;
            float wx = d > 0 ? x * 2f * a.ContainmentHalfL - a.ContainmentHalfL : a.ContainmentHalfL - x * 2f * a.ContainmentHalfL;
            return new V2(wx, z * a.ContainmentHalfW * d);
        }
        static V2 ToAttack(GGOArenaConfig a, int team, V2 p)
        {
            int d = team == 0 ? 1 : -1;
            return new V2(d > 0 ? (p.x + a.ContainmentHalfL) / (2f * a.ContainmentHalfL) : (a.ContainmentHalfL - p.x) / (2f * a.ContainmentHalfL), (p.z / a.ContainmentHalfW) * d);
        }
    }
}
