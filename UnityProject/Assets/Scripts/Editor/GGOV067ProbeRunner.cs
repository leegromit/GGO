using System.Collections.Generic;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.6.8 阶段7 专项复测：定位神盾射正率异常（记录每次射门的球员/位置/预测落点/是否射正）。</summary>
    public static class GGOV067ProbeRunner
    {
        public static void RunShotProbe()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase"); if (db == null) { Debug.LogError("GGO_V067 missing db"); return; }
            db.BuildIndex();
            var team = db.Team("shen_dun");
            int totalShots = 0, onTarget = 0; var byShooter = new Dictionary<string, int[]>();
            foreach (var fid in team.formationIds)
            {
                foreach (var opp in new[] { "chizu", "samba", "tango", "baiyasi", "hornet", "shura" })
                {
                    var cfg = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "shen_dun", opponentTeamId = opp, formationId = fid, halfSeconds = 15f, seed = 20260730, applyGrowth = false, autoSkills = true, mode = GGOMatchMode.Exhibition, starters = new List<string>() };
                    for (int i = 0; i < team.playerIds.Count && i < 5; i++) cfg.starters.Add(team.playerIds[i]);
                    var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(false);
                    int guard = 0; while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt);
                    if (e.Stage == GGOStage.HalfTime) { e.StartSecondHalf(); guard = 0; while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt); }
                    var s = e.Summary ?? e.BuildSummary();
                    totalShots += s.shots[0]; onTarget += s.shotsOnTarget[0];
                    foreach (var ev in e.Events)
                    {
                        if (ev.type != "shot" || ev.team != 0) continue;
                        var card = db.Card(ev.playerId); string key = (card?.displayName ?? ev.playerId) + "/pos=" + (card?.position ?? "?") + "/shoot=" + (card?.shooting.ToString("0") ?? "?") + "/acc=" + (card?.shotAccuracy.ToString("0") ?? "?");
                        if (!byShooter.ContainsKey(key)) byShooter[key] = new int[2];
                        byShooter[key][0]++; if (ev.onTarget) byShooter[key][1]++;
                        if (ev.special || totalShots <= 6) Debug.Log($"GGO_V067_SHOT {fid}/{opp} t={ev.clockMs:0} {key} special={ev.special} skill={ev.skillId ?? "-"} onTarget={ev.onTarget} text={ev.text}");
                    }
                }
            }
            Debug.Log($"GGO_V067_SHOTS_TOTAL shots={totalShots} onTarget={onTarget} ratio={(totalShots > 0 ? (float)onTarget / totalShots : 0f):0.000}");
            foreach (var kv in byShooter) Debug.Log($"GGO_V067_BY_SHOOTER {kv.Key} shots={kv.Value[0]} onTarget={kv.Value[1]}");
            // 重放单场纯非绝招射门以隔离“技能”影响
            var cfg2 = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "shen_dun", opponentTeamId = "chizu", formationId = "shen_dun_high_ball", halfSeconds = 15f, seed = 20260730, applyGrowth = false, autoSkills = false, mode = GGOMatchMode.Exhibition, starters = new List<string>() };
            for (int i = 0; i < team.playerIds.Count && i < 5; i++) cfg2.starters.Add(team.playerIds[i]);
            var e2 = new GGOMatchEngine(db, cfg2); int g2 = 0; while (e2.Stage == GGOStage.Playing && g2++ < 120 * 60) e2.Advance(GGOMatchEngine.Dt); if (e2.Stage == GGOStage.HalfTime) { e2.StartSecondHalf(); g2 = 0; while (e2.Stage == GGOStage.Playing && g2++ < 120 * 60) e2.Advance(GGOMatchEngine.Dt); }
            var s2 = e2.Summary ?? e2.BuildSummary();
            Debug.Log($"GGO_V067_NO_SKILLS shen_dun_high_ball vs chizu shots={s2.shots[0]} onTarget={s2.shotsOnTarget[0]} ratio={(s2.shots[0] > 0 ? (float)s2.shotsOnTarget[0] / s2.shots[0] : 0f):0.000} score={s2.score[0]}:{s2.score[1]}");
            Debug.Log("GGO_V067_PROBE_DONE");
        }
    }
}
