using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.5 阶段2：球队/球员资料库校验与导出工作流（菜单 GGO/Data）。</summary>
    public static class GGOTeamDataTools
    {
        [MenuItem("GGO/Data/Validate Team Database")]
        public static void ValidateAndLog()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase");
            var errors = GGOTeamDataValidator.Validate(db);
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../artifacts")); Directory.CreateDirectory(dir);
            var sb = new StringBuilder(); sb.Append("{\n  \"schema\": \"ggo.team-data-validation/1.0\",\n  \"generatedAt\": \"" + DateTime.UtcNow.ToString("o") + "\",\n  \"teams\": " + (db != null ? db.teams.Count : 0) + ", \"cards\": " + (db != null ? db.cards.Count : 0) + ", \"skills\": " + (db != null ? db.skills.Count : 0) + ", \"formations\": " + (db != null ? db.formations.Count : 0) + ", \"battleArrays\": " + (db != null ? db.battleArrays.Count : 0) + ", \"teamsWithArrays\": " + (db != null ? db.teams.FindAll(t => t.battleArrayIds != null && t.battleArrayIds.Count > 0).Count : 0) + ", \"errors\": [");
            for (int i = 0; i < errors.Count; i++) { if (i > 0) sb.Append(","); sb.Append("\"" + errors[i].Replace("\\", "\\\\").Replace("\"", "\\\"") + "\""); }
            sb.Append("]\n}\n");
            File.WriteAllText(Path.Combine(dir, "unity-team-data-validation.json"), sb.ToString(), Encoding.UTF8);
            if (errors.Count == 0) Debug.Log("GGO_TEAM_DATA_VALIDATION_OK teams=" + db.teams.Count + " cards=" + db.cards.Count + " skills=" + db.skills.Count + " battleArrays=" + db.battleArrays.Count + " teamsWithArrays=" + db.teams.FindAll(t => t.battleArrayIds != null && t.battleArrayIds.Count > 0).Count);
            else { Debug.LogError("GGO_TEAM_DATA_VALIDATION_FAILED errors=" + errors.Count); foreach (var e in errors) Debug.LogError("GGO_TEAM_DATA_ERROR " + e); }
        }

        [MenuItem("GGO/Data/Export Team Data JSON")]
        public static void ExportTeamData()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase"); if (db == null) return;
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../artifacts")); Directory.CreateDirectory(dir);
            var sb = new StringBuilder(); sb.Append("{\n  \"schema\": \"ggo.team-data-export/1.0\",\n  \"teams\": [\n");
            for (int i = 0; i < db.teams.Count; i++)
            {
                var t = db.teams[i]; sb.Append($"    {{\"teamId\":\"{t.teamId}\",\"displayName\":\"{t.displayName}\",\"shortName\":\"{t.shortName}\",\"playStyle\":\"{t.playStyle}\",\"isUnlocked\":{(t.isUnlocked ? "true" : "false")},\"sourceStatus\":\"{t.sourceStatus}\",\"playerIds\":[{string.Join(",", t.playerIds.ConvertAll(x => "\"" + x + "\""))}],\"formationIds\":[{string.Join(",", t.formationIds.ConvertAll(x => "\"" + x + "\""))}],\"tacticIds\":[{string.Join(",", t.tacticIds.ConvertAll(x => "\"" + x + "\""))}],\"skillIds\":[{string.Join(",", t.skillIds.ConvertAll(x => "\"" + x + "\""))}],\"battleArrayIds\":[{string.Join(",", t.battleArrayIds.ConvertAll(x => "\"" + x + "\""))}]}}");
                sb.Append(i + 1 < db.teams.Count ? ",\n" : "\n");
            }
            sb.Append("  ],\n  \"battleArrays\": [\n");
            for (int i = 0; i < db.battleArrays.Count; i++)
            {
                var a = db.battleArrays[i]; string esc(string s) => (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ");
                if (i > 0) sb.Append(",\n");
                sb.Append($"    {{\"arrayId\":\"{a.arrayId}\",\"displayName\":\"{esc(a.displayName)}\",\"teamId\":\"{a.teamId}\",\"duration\":{a.duration.ToString(System.Globalization.CultureInfo.InvariantCulture)},\"energyCost\":{a.energyCost.ToString(System.Globalization.CultureInfo.InvariantCulture)},\"cooldown\":{a.cooldown.ToString(System.Globalization.CultureInfo.InvariantCulture)},\"requiredPlayers\":{a.requiredPlayerIds.Count},\"conditions\":{a.conditions.Count},\"sourceStatus\":\"{esc(a.sourceStatus)}\"}}");
            }
            sb.Append("\n  ]\n}\n"); File.WriteAllText(Path.Combine(dir, "unity-team-data-export.json"), sb.ToString(), Encoding.UTF8);
            Debug.Log("GGO_TEAM_DATA_EXPORTED teams=" + db.teams.Count + " battleArrays=" + db.battleArrays.Count);
        }
    }
}
