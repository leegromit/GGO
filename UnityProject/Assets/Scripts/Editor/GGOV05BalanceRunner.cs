using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.5 阶段7：15 队单循环基准矩阵（每队 vs 赤足/柏亚斯，2×5s，固定种子，不写成长）。</summary>
    public static class GGOV05BalanceRunner
    {
        public static void RunBalance()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase"); if (db == null) { Debug.LogError("GGO_V05_BALANCE missing db"); return; }
            db.BuildIndex();
            var teams = db.teams.FindAll(t => t.isUnlocked);
            float half = 15f; string envHalf = Environment.GetEnvironmentVariable("GGO_BALANCE_HALF"); if (!string.IsNullOrEmpty(envHalf) && float.TryParse(envHalf, out var h)) half = h;
            int seed = 20260730; string envSeed = Environment.GetEnvironmentVariable("GGO_BALANCE_SEED"); if (!string.IsNullOrEmpty(envSeed) && int.TryParse(envSeed, out var sd)) seed = sd;
            string fixedOpp = Environment.GetEnvironmentVariable("GGO_BALANCE_OPPONENT");
            string allPairs = Environment.GetEnvironmentVariable("GGO_BALANCE_ALL");
            bool roundRobin = allPairs == "1";
            bool formations = Environment.GetEnvironmentVariable("GGO_BALANCE_FORMATIONS") == "1";
            bool noCopyAi = Environment.GetEnvironmentVariable("GGO_BALANCE_NO_COPY_AI") == "1"; // V0.7.8 A/B：AI 跳过复制/复刻类技能
            var sb = new StringBuilder(); sb.Append($"{{\n  \"schema\": \"ggo.v05-balance/1.1\",\n  \"halfSeconds\": {half.ToString(System.Globalization.CultureInfo.InvariantCulture)},\n  \"seed\": {seed},\n  \"mode\": \"{(formations ? "formations" : roundRobin ? "round-robin" : "targeted")}\",\n  \"matches\": [\n");
            int idx = 0;
            foreach (var t in teams)
            {
                var jobs = new List<string[]>();
                if (formations)
                {
                    var fids = t.formationIds != null && t.formationIds.Count > 0 ? t.formationIds : new List<string> { t.defaultFormationId };
                    foreach (var fid in fids) foreach (var o in teams) if (o.teamId != t.teamId) jobs.Add(new[] { o.teamId, fid });
                }
                else if (roundRobin) { foreach (var o in teams) if (o.teamId != t.teamId) jobs.Add(new[] { o.teamId, t.defaultFormationId }); }
                else jobs.Add(new[] { !string.IsNullOrEmpty(fixedOpp) ? (t.teamId == fixedOpp ? "chizu" : fixedOpp) : (t.teamId == "chizu" ? "baiyasi" : "chizu"), t.defaultFormationId });
                foreach (var job in jobs) {
                var opp = job[0]; var formationId = job[1];
                var cfg = new GGOMatchConfig { playerTeamId = t.teamId, opponentTeamId = opp, formationId = formationId, halfSeconds = half, seed = seed, applyGrowth = false, autoSkills = true, aiSkipsCopySkills = noCopyAi, mode = GGOMatchMode.Exhibition, starters = new List<string>() };
                for (int i = 0; i < t.playerIds.Count && i < 5; i++) cfg.starters.Add(t.playerIds[i]);
                var e = new GGOMatchEngine(db, cfg); int guard = 0;
                while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt);
                if (e.Stage == GGOStage.HalfTime) { e.StartSecondHalf(); guard = 0; while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt); }
                var s = e.Summary ?? e.BuildSummary();
                if (idx > 0) sb.Append(",\n");
                sb.Append($"    {{\"teamId\":\"{t.teamId}\",\"opponentId\":\"{opp}\",\"formationId\":\"{formationId}\",\"opponentFormationId\":\"{e.Teams[1].formation?.formationId ?? ""}\",\"score\":[{s.score[0]},{s.score[1]}],\"shots\":[{s.shots[0]},{s.shots[1]}],\"onTarget\":[{s.shotsOnTarget[0]},{s.shotsOnTarget[1]}],\"passes\":[{s.passes[0]},{s.passes[1]}],\"completed\":[{s.passesCompleted[0]},{s.passesCompleted[1]}],\"saves\":[{s.saves[0]},{s.saves[1]}],\"tackles\":[{s.tackles[0]},{s.tackles[1]}],\"tacklesWon\":[{s.tacklesWon[0]},{s.tacklesWon[1]}],\"interceptions\":[{s.interceptions[0]},{s.interceptions[1]}],\"fouls\":[{s.fouls[0]},{s.fouls[1]}],\"skills\":[{s.skillUses[0]},{s.skillUses[1]}],\"combos\":[{s.comboUses[0]},{s.comboUses[1]}],\"hm\":[{s.humanMachineUses[0]},{s.humanMachineUses[1]}],\"arrays\":[{s.arrayTriggers[0]},{s.arrayTriggers[1]}],\"possMs\":[{s.possessionMs[0]:0},{s.possessionMs[1]:0}]}}");
                idx++;
                if (idx % 50 == 0) Debug.Log("GGO_V05_BALANCE_PROGRESS matches=" + idx);
                }
            }
            sb.Append("\n  ]\n}\n");
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../artifacts")); Directory.CreateDirectory(dir);
            string oppTag = formations ? "-form" : (roundRobin ? "-all" : (string.IsNullOrEmpty(fixedOpp) ? "" : "-vs-" + fixedOpp));
            string outName = half == 5f ? "unity-v05-balance.json" : $"unity-v05-balance-{half:0}s{oppTag}-seed{seed}{(noCopyAi ? "-nocopyai" : "")}.json";
            File.WriteAllText(Path.Combine(dir, outName), sb.ToString(), Encoding.UTF8);
            Debug.Log("GGO_V05_BALANCE_DONE matches=" + idx + " half=" + half + " seed=" + seed + " file=" + outName);
        }
    }
}
