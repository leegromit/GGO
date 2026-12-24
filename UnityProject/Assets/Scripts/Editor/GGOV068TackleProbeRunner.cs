using System.Collections.Generic;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.6.9 阶段7 专项复测：抢断成功转化率偏低（飞轮/森巴/军狼/飞鸟）——统计每次抢断尝试来源（自动/主动/技能）、结果与参与球员属性。</summary>
    public static class GGOV068TackleProbeRunner
    {
        public static void RunTackleProbe()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase"); if (db == null) { Debug.LogError("GGO_V068 missing db"); return; }
            db.BuildIndex();
            var teams = db.teams.FindAll(t => t.isUnlocked);
            int seed = 20260730; float half = 15f;
            string envHalf = System.Environment.GetEnvironmentVariable("GGO_BALANCE_HALF"); if (!string.IsNullOrEmpty(envHalf) && float.TryParse(envHalf, out var h)) half = h;
            string envSeed = System.Environment.GetEnvironmentVariable("GGO_BALANCE_SEED"); if (!string.IsNullOrEmpty(envSeed) && int.TryParse(envSeed, out var sd)) seed = sd;
            foreach (var t in teams)
            {
                int tackles = 0, won = 0, evasion = 0, fouls = 0, auto = 0, skillTackles = 0, skillWon = 0;
                var byTackler = new Dictionary<string, int[]>();
                foreach (var o in teams)
                {
                    if (o.teamId == t.teamId) continue;
                    var cfg = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = t.teamId, opponentTeamId = o.teamId, formationId = t.defaultFormationId, halfSeconds = half, seed = seed, applyGrowth = false, autoSkills = true, mode = GGOMatchMode.Exhibition, starters = new List<string>() };
                    for (int i = 0; i < t.playerIds.Count && i < 5; i++) cfg.starters.Add(t.playerIds[i]);
                    var e = new GGOMatchEngine(db, cfg); int guard = 0;
                    while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt);
                    if (e.Stage == GGOStage.HalfTime) { e.StartSecondHalf(); guard = 0; while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt); }
                    var s = e.Summary ?? e.BuildSummary();
                    tackles += s.tackles[0]; won += s.tacklesWon[0]; fouls += s.fouls[0];
                    foreach (var ev in e.Events)
                    {
                        if (ev.type != "tackle" || ev.team != 0) continue;
                        bool isEvasion = ev.text.Contains("假动作闪开"); bool ok = ev.text.Contains("成功！");
                        if (isEvasion) { evasion++; continue; }
                        if (ev.skillId != null) { skillTackles++; if (ok) skillWon++; } else auto++;
                        if (ok || !ev.text.Contains("未果")) { if (ev.playerId != null) { if (!byTackler.ContainsKey(ev.playerId)) byTackler[ev.playerId] = new int[2]; byTackler[ev.playerId][0]++; if (ok) byTackler[ev.playerId][1]++; } }
                    }
                    // 用主动技能抢断（ExecuteSkillTackle → ResolveTackle with skill）从事件 skillId 检出
                }
                Debug.Log($"GGO_V068_TEAM {t.teamId} matches=14 tackles={tackles} won={won} ratio={(tackles > 0 ? (float)won / tackles : 0f):0.000} evasion={evasion} fouls={fouls} skillTackleEvents={skillTackles} skillWon={skillWon} listedTackleEvents={auto}");
                foreach (var kv in byTackler) { var card = db.Card(kv.Key); if (card != null) Debug.Log($"GGO_V068_TACKLER {t.teamId} {card.displayName}({card.position}) tackling={card.tackling:0} strength={card.strength:0} defense={card.defense:0} attempts={kv.Value[0]} won={kv.Value[1]}"); }
            }
            // 对照组：自动抢断期望概率（公式静态估计）与队伍属性均值
            foreach (var tid in new[] { "wheel", "samba", "wolf", "flying_bird", "demon", "doha", "tango", "chizu" })
            {
                var team = db.Team(tid); float tack = 0, str = 0, drb = 0, bct = 0, def = 0; int n = 0, nd = 0;
                foreach (var pid in team.playerIds) { var c = db.Card(pid); if (c == null || c.position == "GK") continue; tack += c.tackling; str += c.strength; def += c.defense; drb += c.dribbling; bct += c.ballControl; n++; }
                foreach (var o in teams) { if (o.teamId == tid) continue; foreach (var pid in o.playerIds) { var c = db.Card(pid); if (c == null || c.position == "GK") continue; nd++; } }
                float avgTack = tack / Mathf.Max(1, n), avgStr = str / Mathf.Max(1, n), avgDef = def / Mathf.Max(1, n), avgDrb = drb / Mathf.Max(1, n), avgBct = bct / Mathf.Max(1, n);
                // 公式：0.18 + 0.55*tackling/100 + 0.25*strength/100 - 0.45*对手持球者dribbling/100 - 0.2*对手ballControl/100
                float est = 0.18f + 0.55f * avgTack / 100f + 0.25f * avgStr / 100f - 0.45f * avgDrb / 100f - 0.2f * avgBct / 100f;
                Debug.Log($"GGO_V068_ATTR {tid} outfield={n} avgTackling={avgTack:0.0} avgStrength={avgStr:0.0} avgDefense={avgDef:0.0} avgDribbling={avgDrb:0.0} avgBallControl={avgBct:0.0} estAutoChance={Mathf.Clamp(est, 0.05f, 0.95f):0.000}");
            }
            Debug.Log("GGO_V068_TACKLE_PROBE_DONE half=" + half + " seed=" + seed);
        }
    }
}
