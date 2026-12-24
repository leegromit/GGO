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
            var sb = new StringBuilder(); sb.Append("{\n  \"schema\": \"ggo.v05-balance/1.0\",\n  \"halfSeconds\": 5,\n  \"seed\": 20260730,\n  \"matches\": [\n");
            int idx = 0;
            foreach (var t in teams)
            {
                string opp = t.teamId == "chizu" ? "baiyasi" : "chizu";
                var cfg = new GGOMatchConfig { playerTeamId = t.teamId, opponentTeamId = opp, formationId = t.defaultFormationId, halfSeconds = 5f, seed = 20260730, applyGrowth = false, autoSkills = true, mode = GGOMatchMode.Exhibition, starters = new List<string>() };
                for (int i = 0; i < t.playerIds.Count && i < 5; i++) cfg.starters.Add(t.playerIds[i]);
                var e = new GGOMatchEngine(db, cfg); int guard = 0;
                while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt);
                if (e.Stage == GGOStage.HalfTime) { e.StartSecondHalf(); guard = 0; while (e.Stage == GGOStage.Playing && guard++ < 120 * 60) e.Advance(GGOMatchEngine.Dt); }
                var s = e.Summary ?? e.BuildSummary();
                if (idx > 0) sb.Append(",\n");
                sb.Append($"    {{\"teamId\":\"{t.teamId}\",\"opponentId\":\"{opp}\",\"score\":[{s.score[0]},{s.score[1]}],\"shots\":[{s.shots[0]},{s.shots[1]}],\"onTarget\":[{s.shotsOnTarget[0]},{s.shotsOnTarget[1]}],\"passes\":[{s.passes[0]},{s.passes[1]}],\"completed\":[{s.passesCompleted[0]},{s.passesCompleted[1]}],\"saves\":[{s.saves[0]},{s.saves[1]}],\"skills\":[{s.skillUses[0]},{s.skillUses[1]}],\"arrays\":[{s.arrayTriggers[0]},{s.arrayTriggers[1]}]}}");
                idx++;
            }
            sb.Append("\n  ]\n}\n");
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../artifacts")); Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "unity-v05-balance.json"), sb.ToString(), Encoding.UTF8);
            Debug.Log("GGO_V05_BALANCE_DONE matches=" + idx);
        }
    }
}
