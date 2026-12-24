using System;
using System.Collections.Generic;

namespace GGO
{
    /// <summary>V0.6 阶段4：成长/熟练度在战卡与统一存档之间的桥接（可测试、与界面解耦）。</summary>
    public static class GGOProgressBridge
    {
        public static GGOGrowthSave Snapshot(GGOConfigDatabase db)
        {
            var save = new GGOGrowthSave();
            if (db == null || db.cards == null) return save;
            foreach (var c in db.cards)
            {
                if (c == null) continue;
                save.entries.Add(new GGOGrowthEntry
                {
                    playerId = c.playerId, level = c.growth.level, xp = c.growth.xp, xpToNext = c.growth.xpToNext,
                    log = new List<GrowthRecord>(c.growth.log),
                    attributes = GGOMatchEngine.SnapshotAttributes(c),
                    skillGrowth = CloneSkillGrowth(c.skillGrowth),
                    matchHistory = new List<MatchHistoryEntry>(c.matchHistory)
                });
            }
            return save;
        }

        static List<SkillGrowthData> CloneSkillGrowth(List<SkillGrowthData> src)
        {
            var list = new List<SkillGrowthData>();
            if (src == null) return list;
            foreach (var s in src) if (s != null) list.Add(new SkillGrowthData { skillId = s.skillId, skillName = s.skillName, level = s.level, xp = s.xp, uses = s.uses });
            return list;
        }

        /// <summary>把存档中的成长应用到战卡；未知球员忽略，空条目安全。</summary>
        public static int Apply(GGOConfigDatabase db, GGOSaveData data)
        {
            if (db == null || data == null || data.growth == null || data.growth.entries == null) return 0;
            int applied = 0;
            foreach (var e in data.growth.entries)
            {
                if (e == null) continue;
                var c = db.Card(e.playerId); if (c == null) continue;
                c.growth.level = Math.Max(1, e.level); c.growth.xp = Math.Max(0f, e.xp);
                c.growth.xpToNext = e.xpToNext > 0f ? e.xpToNext : c.growth.xpToNext;
                if (e.log != null) c.growth.log = new List<GrowthRecord>(e.log);
                if (e.attributes != null && e.attributes.Length >= 19) GGOMatchEngine.ApplyAttributeSnapshot(c, e.attributes);
                c.skillGrowth = CloneSkillGrowth(e.skillGrowth);
                if (e.matchHistory != null) c.matchHistory = new List<MatchHistoryEntry>(e.matchHistory);
                applied++;
            }
            return applied;
        }

        /// <summary>把当前战卡成长写入统一存档数据（不落盘）。返回写入条目数。</summary>
        public static int CaptureInto(GGOConfigDatabase db, GGOSaveData data)
        {
            if (data == null) return 0;
            data.growth = Snapshot(db);
            return data.growth.entries.Count;
        }

        /// <summary>新游戏：把战卡成长重置为启动时的初始快照（避免上一存档成长泄漏到新游戏）。</summary>
        public static void ResetTo(GGOConfigDatabase db, GGOGrowthSave baseline)
        {
            if (db == null || baseline == null) return;
            var data = new GGOSaveData { growth = baseline };
            Apply(db, data);
        }
    }
}
