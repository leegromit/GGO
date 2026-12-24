using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace GGO
{
    [Serializable]
    public class GGOPlayerProfile
    {
        public string playerId = "";
        public string playerName = "领队";
        public string currentTeamId = "chizu";
        public int matches, wins, draws, losses, goalsFor, goalsAgainst;
        public int coins;
        public float playSeconds;
        public string createdAt = "";
        public string updatedAt = "";
        public List<string> unlockedTeamIds = new List<string>();
        public List<string> unlockedPlayerIds = new List<string>();
        public List<string> unlockedSkillIds = new List<string>();
        public List<string> collectedCardIds = new List<string>();
        public List<string> completedQuestIds = new List<string>();
        public List<string> completedStoryNodeIds = new List<string>();
        public List<string> completedEventIds = new List<string>();
        public string activeEventId = "";
        public int activeEventRound;
        public string storyChapterId = "";
        public int storyNodeIndex;
        public List<GGOStoryChapterProgress> storyChapters = new List<GGOStoryChapterProgress>();
    }

    [Serializable]
    public class GGOSaveSettings
    {
        public float masterVolume = 1f;
        public float musicVolume = 0.8f;
        public float sfxVolume = 1f;
        public bool muted;
        public int cameraMode;
        public bool showNameplates = true;
    }

    [Serializable]
    public class GGOSaveData
    {
        public int version = GGOSaveSystem.CurrentVersion;
        public string slot = "slot1";
        public GGOPlayerProfile profile = new GGOPlayerProfile();
        public GGOSaveSettings settings = new GGOSaveSettings();
        public GGOGrowthSave growth = new GGOGrowthSave();
        public GGOEventState activeEvent = new GGOEventState();
        public List<GGOTeamArchive> teamArchives = new List<GGOTeamArchive>();
        public string checksum = "";
    }

    /// <summary>V0.5 阶段5：单机玩家档案/设置/成长统一存档（版本、校验、备份、原子替换、旧成长迁移）。</summary>
    public static class GGOSaveSystem
    {
        public const int CurrentVersion = 1;
        public static string RootOverride;
        public static string Root { get { return string.IsNullOrEmpty(RootOverride) ? Application.persistentDataPath : RootOverride; } }
        public static string SlotPath(string slot) { return Path.Combine(Root, $"ggo_save_{slot}.json"); }
        public static string BackupPath(string slot) { return SlotPath(slot) + ".bak"; }

        public static GGOSaveData CreateNew(GGOConfigDatabase db, string slot, string playerName, string teamId)
        {
            var now = DateTime.UtcNow.ToString("o");
            var data = new GGOSaveData { version = CurrentVersion, slot = string.IsNullOrEmpty(slot) ? "slot1" : slot };
            data.profile.playerId = "player_" + Guid.NewGuid().ToString("N").Substring(0, 12);
            data.profile.playerName = string.IsNullOrEmpty(playerName) ? "领队" : playerName;
            data.profile.currentTeamId = string.IsNullOrEmpty(teamId) ? "chizu" : teamId;
            data.profile.createdAt = now; data.profile.updatedAt = now;
            if (db != null) foreach (var t in db.teams) if (t.isUnlocked) data.profile.unlockedTeamIds.Add(t.teamId);
            return data;
        }

        public static void RecordMatch(GGOSaveData data, GGOMatchSummary s, int playerTeamIndex = 0)
        {
            if (data == null || data.profile == null || s == null || s.score == null || s.score.Length < 2) return;
            int me = Mathf.Clamp(playerTeamIndex, 0, 1), opp = 1 - me;
            data.profile.matches++;
            if (s.score[me] > s.score[opp]) data.profile.wins++;
            else if (s.score[me] < s.score[opp]) data.profile.losses++;
            else data.profile.draws++;
            data.profile.goalsFor += s.score[me]; data.profile.goalsAgainst += s.score[opp];
            data.profile.playSeconds += Mathf.Max(0f, s.totalClockMs / 1000f);
            data.profile.updatedAt = DateTime.UtcNow.ToString("o");
        }

        public static string ComputeChecksum(GGOSaveData data)
        {
            if (data == null) return "";
            string saved = data.checksum; data.checksum = "";
            string json = JsonUtility.ToJson(data, false);
            data.checksum = saved;
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(json));
                return Convert.ToBase64String(hash);
            }
        }

        public static bool Save(string slot, GGOSaveData data, out string error)
        {
            error = null;
            try
            {
                if (data == null) { error = "存档数据为空"; return false; }
                if (string.IsNullOrEmpty(slot)) slot = "slot1";
                data.slot = slot; data.version = CurrentVersion; data.profile.updatedAt = DateTime.UtcNow.ToString("o");
                data.checksum = ""; data.checksum = ComputeChecksum(data);
                Directory.CreateDirectory(Root);
                string path = SlotPath(slot), tmp = path + ".tmp", bak = BackupPath(slot);
                File.WriteAllText(tmp, JsonUtility.ToJson(data, true), Encoding.UTF8);
                if (File.Exists(path)) { File.Copy(path, bak, true); File.Delete(path); }
                File.Move(tmp, path);
                return true;
            }
            catch (Exception e) { error = e.Message; return false; }
        }

        static bool TryRead(string path, out GGOSaveData data, out string error)
        {
            data = null; error = null;
            try
            {
                if (!File.Exists(path)) { error = "存档不存在"; return false; }
                data = JsonUtility.FromJson<GGOSaveData>(File.ReadAllText(path, Encoding.UTF8));
                if (data == null || data.profile == null) { error = "存档内容为空或损坏"; data = null; return false; }
                if (data.activeEvent == null) data.activeEvent = new GGOEventState();
                if (data.teamArchives == null) data.teamArchives = new List<GGOTeamArchive>();
                if (data.profile.storyChapters == null) data.profile.storyChapters = new List<GGOStoryChapterProgress>();
                if (data.version > CurrentVersion) { error = $"存档版本 {data.version} 高于当前支持版本 {CurrentVersion}"; data = null; return false; }
                string expected = ComputeChecksum(data);
                if (!string.Equals(expected, data.checksum, StringComparison.Ordinal)) { error = "存档校验和不匹配"; data = null; return false; }
                return true;
            }
            catch (Exception e) { error = e.Message; data = null; return false; }
        }

        public static bool Load(string slot, out GGOSaveData data, out string error)
        {
            if (string.IsNullOrEmpty(slot)) slot = "slot1";
            string path = SlotPath(slot), bak = BackupPath(slot);
            if (TryRead(path, out data, out error)) return true;
            string primaryError = error;
            if (TryRead(bak, out data, out error))
            {
                try { File.Copy(bak, path, true); error = null; return true; } catch { return true; }
            }
            error = primaryError + (string.IsNullOrEmpty(error) ? "" : "；备份恢复失败：" + error);
            data = null; return false;
        }

        public static List<string> ListSlots()
        {
            var slots = new List<string>();
            try
            {
                if (!Directory.Exists(Root)) return slots;
                foreach (var f in Directory.GetFiles(Root, "ggo_save_*.json"))
                {
                    string name = Path.GetFileNameWithoutExtension(f);
                    if (name.StartsWith("ggo_save_")) slots.Add(name.Substring("ggo_save_".Length));
                }
                slots.Sort();
            }
            catch { }
            return slots;
        }

        /// <summary>兼容旧版 ggo_growth.json：仅当新存档 growth 为空时迁移，不删除旧文件。</summary>
        public static void MigrateLegacyGrowth(GGOSaveData data)
        {
            if (data == null || data.growth == null || data.growth.entries.Count > 0) return;
            try
            {
                string legacy = Path.Combine(Root, "ggo_growth.json");
                if (!File.Exists(legacy)) return;
                var old = JsonUtility.FromJson<GGOGrowthSave>(File.ReadAllText(legacy, Encoding.UTF8));
                if (old != null && old.entries != null && old.entries.Count > 0) data.growth = old;
            }
            catch { }
        }
    }
}
