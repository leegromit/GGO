using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.4.1 四球队多随机种子对战矩阵：4 队两两对阵（主客/攻守方向交换）× 3 个种子，共 36 场。</summary>
    public static class GGOV041MatrixRunner
    {
        class Row
        {
            public string home, away; public int seed, homeGoals, awayGoals, winner;
            public int[] shots = new int[2], onTarget = new int[2], saves = new int[2], passes = new int[2], completed = new int[2], tackles = new int[2], tacklesWon = new int[2], interceptions = new int[2], skills = new int[2], combos = new int[2], hm = new int[2], arrays = new int[2], shortPasses = new int[2], throughPasses = new int[2], longPasses = new int[2], dribbleActions = new int[2], counterAttacks = new int[2];
            public float[] possessionMs = new float[2];
        }

        static string Esc(string s) { return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\""); }
        static float Avg(List<Row> rows, Func<Row, float> f) { if (rows.Count == 0) return 0f; float s = 0f; foreach (var r in rows) s += f(r); return s / rows.Count; }
        static float PassRate(List<Row> rows, int side) { int p = 0, c = 0; foreach (var r in rows) { p += r.passes[side]; c += r.completed[side]; } return p > 0 ? 100f * c / p : 0f; }

        public static void RunMatrix()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase");
            if (db == null) { Debug.LogError("GGO_V041_MATRIX_FAILED db missing"); return; }
            db.BuildIndex();
            string[] teamIds = { "chizu", "baiyasi", "samba", "lions" };
            int[] seeds = { 20260714, 20260715, 20260716 };
            var rows = new List<Row>();
            foreach (var home in teamIds)
            {
                var h = db.Team(home); if (h == null) continue;
                foreach (var away in teamIds)
                {
                    if (home == away) continue;
                    var a = db.Team(away); if (a == null) continue;
                    foreach (var seed in seeds)
                    {
                        var cfg = new GGOMatchConfig
                        {
                            activeLeaderId = "gao_xun", playerTeamId = home, starters = new List<string>(h.playerIds),
                            formationId = h.defaultFormationId, opponentTeamId = away, halfSeconds = 30f, seed = seed,
                            recoveryScale = 1f, autoSkills = true, applyGrowth = false, mode = GGOMatchMode.Exhibition
                        };
                        var e = new GGOMatchEngine(db, cfg);
                        int guard = 0; while (e.Stage == GGOStage.Playing && guard++ < 120 * 90) e.Advance(GGOMatchEngine.Dt);
                        if (e.Stage == GGOStage.HalfTime) { e.StartSecondHalf(); guard = 0; while (e.Stage == GGOStage.Playing && guard++ < 120 * 90) e.Advance(GGOMatchEngine.Dt); }
                        var s = e.Summary ?? e.BuildSummary();
                        var r = new Row { home = home, away = away, seed = seed, homeGoals = s.score[0], awayGoals = s.score[1], winner = s.winner };
                        for (int i = 0; i < 2; i++)
                        {
                            r.shots[i] = s.shots[i]; r.onTarget[i] = s.shotsOnTarget[i]; r.saves[i] = s.saves[i]; r.passes[i] = s.passes[i]; r.completed[i] = s.passesCompleted[i];
                            r.tackles[i] = s.tackles[i]; r.tacklesWon[i] = s.tacklesWon[i]; r.interceptions[i] = s.interceptions[i]; r.skills[i] = s.skillUses[i]; r.combos[i] = s.comboUses[i]; r.hm[i] = s.humanMachineUses[i]; r.arrays[i] = s.arrayTriggers[i];
                            r.shortPasses[i] = s.shortPasses[i]; r.throughPasses[i] = s.throughPasses[i]; r.longPasses[i] = s.longPasses[i]; r.dribbleActions[i] = s.dribbleActions[i]; r.counterAttacks[i] = s.counterAttacks[i]; r.possessionMs[i] = s.possessionMs[i];
                        }
                        rows.Add(r);
                        Debug.Log($"GGO_V041_MATRIX_MATCH {home} vs {away} seed={seed} score={s.score[0]}:{s.score[1]} shots={s.shots[0]}/{s.shots[1]} saves={s.saves[0]}/{s.saves[1]} passes={s.passesCompleted[0]}/{s.passes[0]}|{s.passesCompleted[1]}/{s.passes[1]}");
                    }
                }
            }
            var sb = new StringBuilder();
            sb.Append("{\n  \"schema\": \"ggo.v041-matrix/1.0\",\n  \"engine\": \"Unity " + Application.unityVersion + " · GGO Arena\",\n  \"generatedAt\": \"" + DateTime.UtcNow.ToString("o") + "\",\n");
            sb.Append("  \"teams\": [\"chizu\",\"baiyasi\",\"samba\",\"lions\"], \"seeds\": [20260714,20260715,20260716], \"halfSeconds\": 30, \"matchesPerPairing\": 3,\n");
            sb.Append("  \"matches\": [\n");
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                sb.Append($"    {{\"home\":\"{r.home}\",\"away\":\"{r.away}\",\"seed\":{r.seed},\"score\":[{r.homeGoals},{r.awayGoals}],\"winner\":{r.winner},");
                sb.Append($"\"shots\":[{r.shots[0]},{r.shots[1]}],\"onTarget\":[{r.onTarget[0]},{r.onTarget[1]}],\"saves\":[{r.saves[0]},{r.saves[1]}],\"passes\":[{r.passes[0]},{r.passes[1]}],\"completed\":[{r.completed[0]},{r.completed[1]}],");
                sb.Append($"\"tackles\":[{r.tackles[0]},{r.tackles[1]}],\"tacklesWon\":[{r.tacklesWon[0]},{r.tacklesWon[1]}],\"interceptions\":[{r.interceptions[0]},{r.interceptions[1]}],\"skills\":[{r.skills[0]},{r.skills[1]}],\"combos\":[{r.combos[0]},{r.combos[1]}],\"hm\":[{r.hm[0]},{r.hm[1]}],\"arrays\":[{r.arrays[0]},{r.arrays[1]}],");
                sb.Append($"\"shortPasses\":[{r.shortPasses[0]},{r.shortPasses[1]}],\"throughPasses\":[{r.throughPasses[0]},{r.throughPasses[1]}],\"longPasses\":[{r.longPasses[0]},{r.longPasses[1]}],\"dribbleActions\":[{r.dribbleActions[0]},{r.dribbleActions[1]}],\"counterAttacks\":[{r.counterAttacks[0]},{r.counterAttacks[1]}],\"possessionMs\":[{r.possessionMs[0]:0},{r.possessionMs[1]:0}]}}");
                sb.Append(i + 1 < rows.Count ? ",\n" : "\n");
            }
            sb.Append("  ],\n  \"pairings\": [\n");
            int pi = 0;
            foreach (var home in teamIds) foreach (var away in teamIds)
            {
                if (home == away) continue;
                var list = rows.FindAll(r => r.home == home && r.away == away);
                int hw = 0, dr = 0, aw = 0; foreach (var r in list) { if (r.winner == 0) hw++; else if (r.winner == 1) aw++; else dr++; }
                sb.Append($"    {{\"home\":\"{home}\",\"away\":\"{away}\",\"matches\":{list.Count},\"homeWins\":{hw},\"draws\":{dr},\"awayWins\":{aw},");
                sb.Append($"\"avgGoalsHome\":{Avg(list, r => r.homeGoals):0.00},\"avgGoalsAway\":{Avg(list, r => r.awayGoals):0.00},\"avgShotsHome\":{Avg(list, r => r.shots[0]):0.00},\"avgShotsAway\":{Avg(list, r => r.shots[1]):0.00},\"avgOnTargetHome\":{Avg(list, r => r.onTarget[0]):0.00},\"avgOnTargetAway\":{Avg(list, r => r.onTarget[1]):0.00},\"avgSavesHome\":{Avg(list, r => r.saves[0]):0.00},\"avgSavesAway\":{Avg(list, r => r.saves[1]):0.00},");
                sb.Append($"\"passRateHome\":{PassRate(list, 0):0.0},\"passRateAway\":{PassRate(list, 1):0.0},\"avgTacklesHome\":{Avg(list, r => r.tackles[0]):0.00},\"avgTacklesAway\":{Avg(list, r => r.tackles[1]):0.00},\"avgInterceptionsHome\":{Avg(list, r => r.interceptions[0]):0.00},\"avgInterceptionsAway\":{Avg(list, r => r.interceptions[1]):0.00},\"avgSkillsHome\":{Avg(list, r => r.skills[0]):0.00},\"avgSkillsAway\":{Avg(list, r => r.skills[1]):0.00},\"avgArraysHome\":{Avg(list, r => r.arrays[0]):0.00},\"avgArraysAway\":{Avg(list, r => r.arrays[1]):0.00},");
                sb.Append($"\"avgShortHome\":{Avg(list, r => r.shortPasses[0]):0.00},\"avgThroughHome\":{Avg(list, r => r.throughPasses[0]):0.00},\"avgLongHome\":{Avg(list, r => r.longPasses[0]):0.00},\"avgDribbleHome\":{Avg(list, r => r.dribbleActions[0]):0.00},\"avgCounterHome\":{Avg(list, r => r.counterAttacks[0]):0.00},\"avgShortAway\":{Avg(list, r => r.shortPasses[1]):0.00},\"avgThroughAway\":{Avg(list, r => r.throughPasses[1]):0.00},\"avgLongAway\":{Avg(list, r => r.longPasses[1]):0.00},\"avgDribbleAway\":{Avg(list, r => r.dribbleActions[1]):0.00},\"avgCounterAway\":{Avg(list, r => r.counterAttacks[1]):0.00}}}");
                sb.Append(++pi < 12 ? ",\n" : "\n");
            }
            sb.Append("  ],\n  \"teamAggregates\": [\n");
            int ti = 0;
            foreach (var team in teamIds)
            {
                var list = rows.FindAll(r => r.home == team || r.away == team);
                int wins = 0, draws = 0, losses = 0; int gf = 0, ga = 0, shots = 0, onTarget = 0, saves = 0, passes = 0, completed = 0, tackles = 0, tacklesWon = 0, interceptions = 0, skills = 0, arrays = 0, shortP = 0, throughP = 0, longP = 0, dribble = 0, counter = 0;
                foreach (var r in list)
                {
                    int side = r.home == team ? 0 : 1; int other = 1 - side;
                    if (r.winner == side) wins++; else if (r.winner == -1) draws++; else losses++;
                    gf += r.homeGoals == 0 && side == 1 ? r.awayGoals : (side == 0 ? r.homeGoals : r.awayGoals); ga += side == 0 ? r.awayGoals : r.homeGoals;
                    shots += r.shots[side]; onTarget += r.onTarget[side]; saves += r.saves[side]; passes += r.passes[side]; completed += r.completed[side]; tackles += r.tackles[side]; tacklesWon += r.tacklesWon[side]; interceptions += r.interceptions[side]; skills += r.skills[side]; arrays += r.arrays[side]; shortP += r.shortPasses[side]; throughP += r.throughPasses[side]; longP += r.longPasses[side]; dribble += r.dribbleActions[side]; counter += r.counterAttacks[side];
                }
                int n = Math.Max(1, list.Count);
                sb.Append($"    {{\"team\":\"{team}\",\"matches\":{list.Count},\"wins\":{wins},\"draws\":{draws},\"losses\":{losses},\"winRate\":{100f * wins / n:0.0},\"goalsFor\":{gf},\"goalsAgainst\":{ga},\"avgGoalsFor\":{gf / (float)n:0.00},\"avgGoalsAgainst\":{ga / (float)n:0.00},\"avgShots\":{shots / (float)n:0.00},\"avgOnTarget\":{onTarget / (float)n:0.00},\"avgSaves\":{saves / (float)n:0.00},\"passRate\":{(passes > 0 ? 100f * completed / passes : 0f):0.0},\"avgTackles\":{tackles / (float)n:0.00},\"avgTacklesWon\":{tacklesWon / (float)n:0.00},\"avgInterceptions\":{interceptions / (float)n:0.00},\"avgSkills\":{skills / (float)n:0.00},\"avgArrays\":{arrays / (float)n:0.00},\"avgShortPasses\":{shortP / (float)n:0.00},\"avgThroughPasses\":{throughP / (float)n:0.00},\"avgLongPasses\":{longP / (float)n:0.00},\"avgDribbleActions\":{dribble / (float)n:0.00},\"avgCounterAttacks\":{counter / (float)n:0.00}}}");
                sb.Append(++ti < teamIds.Length ? ",\n" : "\n");
            }
            sb.Append("  ]\n}\n");
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../artifacts")); Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "unity-v041-matrix.json"); File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            Debug.Log($"GGO_V041_MATRIX_DONE matches={rows.Count} path={path}");
        }
    }
}
