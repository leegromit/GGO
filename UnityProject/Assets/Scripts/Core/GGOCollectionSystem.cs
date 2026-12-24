using System;
using System.Collections.Generic;

namespace GGO
{
    [Serializable]
    public class GGOTeamArchive
    {
        public string teamId = "";
        public int matches, wins, draws, losses, goalsFor, goalsAgainst, trophies;
        public List<string> unlockedPlayerIds = new List<string>();
        public List<string> unlockedSkillIds = new List<string>();
        public List<string> history = new List<string>();
    }

    /// <summary>V0.5 阶段4：球队历史/战卡收集/球员与技能解锁（按球队隔离，随统一存档持久化）。</summary>
    public static class GGOCollectionSystem
    {
        public static GGOTeamArchive GetArchive(GGOSaveData data, string teamId, bool create = true)
        {
            if (data == null || string.IsNullOrEmpty(teamId)) return null;
            if (data.teamArchives == null) data.teamArchives = new List<GGOTeamArchive>();
            var a = data.teamArchives.Find(x => x.teamId == teamId);
            if (a == null && create) { a = new GGOTeamArchive { teamId = teamId }; data.teamArchives.Add(a); }
            return a;
        }

        public static void RecordTeamMatch(GGOSaveData data, string teamId, int goalsFor, int goalsAgainst, string note = "")
        {
            var a = GetArchive(data, teamId); if (a == null) return;
            a.matches++; a.goalsFor += Math.Max(0, goalsFor); a.goalsAgainst += Math.Max(0, goalsAgainst);
            if (goalsFor > goalsAgainst) a.wins++; else if (goalsFor < goalsAgainst) a.losses++; else a.draws++;
            if (!string.IsNullOrEmpty(note)) { a.history.Add(note); if (a.history.Count > 50) a.history.RemoveAt(0); }
        }

        public static bool UnlockPlayer(GGOSaveData data, string teamId, string playerId)
        {
            if (data == null || data.profile == null || string.IsNullOrEmpty(playerId)) return false;
            var a = GetArchive(data, teamId); if (a == null) return false;
            bool added = false;
            if (!data.profile.unlockedPlayerIds.Contains(playerId)) { data.profile.unlockedPlayerIds.Add(playerId); added = true; }
            if (!a.unlockedPlayerIds.Contains(playerId)) { a.unlockedPlayerIds.Add(playerId); added = true; }
            return added;
        }

        public static bool UnlockSkill(GGOSaveData data, string teamId, string skillId)
        {
            if (data == null || data.profile == null || string.IsNullOrEmpty(skillId)) return false;
            var a = GetArchive(data, teamId); if (a == null) return false;
            bool added = false;
            if (!data.profile.unlockedSkillIds.Contains(skillId)) { data.profile.unlockedSkillIds.Add(skillId); added = true; }
            if (!a.unlockedSkillIds.Contains(skillId)) { a.unlockedSkillIds.Add(skillId); added = true; }
            return added;
        }

        public static void AddTrophy(GGOSaveData data, string teamId, string trophyName)
        {
            var a = GetArchive(data, teamId); if (a == null) return;
            a.trophies++; if (!string.IsNullOrEmpty(trophyName)) a.history.Add("奖杯：" + trophyName);
        }
    }
}
