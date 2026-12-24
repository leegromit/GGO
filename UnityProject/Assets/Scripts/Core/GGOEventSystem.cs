using System;
using System.Collections.Generic;

namespace GGO
{
    [Serializable]
    public class GGOEventFixture
    {
        public string homeTeamId = "";
        public string awayTeamId = "";
        public string round = "";
        public string label = "";
        public int homeGoals, awayGoals;
        public bool played;
    }

    [Serializable]
    public class GGOEventState
    {
        public string eventId = "";
        public string stage = "NotStarted";
        public int round;
        public List<GGOEventFixture> fixtures = new List<GGOEventFixture>();
        public string championTeamId = "";
        public bool rewardsClaimed;
    }

    [Serializable]
    public class GGOEventDef
    {
        public string eventId = "";
        public string name = "";
        public string description = "";
        public string format = "knockout";
        public List<string> teamIds = new List<string>();
        public int rewardCoins;
        public string rewardTeamId = "";
        public string rewardPlayerId = "";
        public string rewardSkillId = "";
        public string unlockCondition = "";
    }

    /// <summary>V0.5 阶段5：可配置单机赛事框架（当前实现 4 队淘汰赛：半决赛→决赛→冠军→奖励）。</summary>
    public static class GGOEventSystem
    {
        public static readonly List<GGOEventDef> Events = BuildEvents();

        static List<GGOEventDef> BuildEvents()
        {
            var list = new List<GGOEventDef>();
            list.Add(new GGOEventDef
            {
                eventId = "rookie_cup", name = "新星杯", description = "四支球队单场淘汰赛：半决赛→决赛→冠军。适合验证单机赛事流程。", format = "knockout",
                teamIds = new List<string> { "chizu", "baiyasi", "samba", "lions" }, rewardCoins = 500, rewardTeamId = "tango", rewardPlayerId = "tango_core", rewardSkillId = "rose_dribble", unlockCondition = "新游戏默认开放"
            });
            return list;
        }

        public static GGOEventDef Find(string eventId)
        {
            foreach (var e in Events) if (e.eventId == eventId) return e;
            return null;
        }

        public static bool StartEvent(GGOSaveData data, string eventId)
        {
            var def = Find(eventId); if (data == null || def == null || def.teamIds.Count < 4) return false;
            var state = new GGOEventState { eventId = eventId, stage = "Semifinal", round = 1 };
            state.fixtures.Add(new GGOEventFixture { homeTeamId = def.teamIds[0], awayTeamId = def.teamIds[1], round = "Semifinal", label = "半决赛 1" });
            state.fixtures.Add(new GGOEventFixture { homeTeamId = def.teamIds[2], awayTeamId = def.teamIds[3], round = "Semifinal", label = "半决赛 2" });
            data.activeEvent = state; data.profile.activeEventId = eventId; data.profile.activeEventRound = 1;
            return true;
        }

        public static bool RecordResult(GGOSaveData data, int fixtureIndex, int homeGoals, int awayGoals)
        {
            if (data == null || data.activeEvent == null || string.IsNullOrEmpty(data.activeEvent.eventId)) return false;
            var state = data.activeEvent;
            if (state.stage == "Completed" || fixtureIndex < 0 || fixtureIndex >= state.fixtures.Count) return false;
            var f = state.fixtures[fixtureIndex]; if (f.played) return false;
            f.homeGoals = Math.Max(0, homeGoals); f.awayGoals = Math.Max(0, awayGoals); f.played = true;
            Advance(state);
            data.profile.activeEventRound = state.round;
            return true;
        }

        static string Winner(GGOEventFixture f)
        {
            if (!f.played || f.homeGoals == f.awayGoals) return "";
            return f.homeGoals > f.awayGoals ? f.homeTeamId : f.awayTeamId;
        }

        public static bool Advance(GGOEventState state)
        {
            if (state == null || string.IsNullOrEmpty(state.eventId)) return false;
            if (state.stage == "Semifinal" && state.fixtures.Count >= 2 && state.fixtures[0].played && state.fixtures[1].played)
            {
                string w1 = Winner(state.fixtures[0]), w2 = Winner(state.fixtures[1]);
                if (string.IsNullOrEmpty(w1) || string.IsNullOrEmpty(w2)) return false;
                state.fixtures.Add(new GGOEventFixture { homeTeamId = w1, awayTeamId = w2, round = "Final", label = "决赛" });
                state.stage = "Final"; state.round = 2; return true;
            }
            if (state.stage == "Final")
            {
                var final = state.fixtures[state.fixtures.Count - 1];
                if (!final.played) return false;
                string champion = Winner(final); if (string.IsNullOrEmpty(champion)) return false;
                state.championTeamId = champion; state.stage = "Completed"; state.round = 3; return true;
            }
            return false;
        }

        public static bool ClaimRewards(GGOSaveData data)
        {
            if (data == null || data.activeEvent == null || data.activeEvent.stage != "Completed" || data.activeEvent.rewardsClaimed) return false;
            var def = Find(data.activeEvent.eventId); if (def == null) return false;
            data.profile.coins += def.rewardCoins;
            if (!string.IsNullOrEmpty(def.rewardTeamId) && !data.profile.unlockedTeamIds.Contains(def.rewardTeamId)) data.profile.unlockedTeamIds.Add(def.rewardTeamId);
            if (!string.IsNullOrEmpty(def.rewardPlayerId) && !data.profile.unlockedPlayerIds.Contains(def.rewardPlayerId)) data.profile.unlockedPlayerIds.Add(def.rewardPlayerId);
            if (!string.IsNullOrEmpty(def.rewardSkillId) && !data.profile.unlockedSkillIds.Contains(def.rewardSkillId)) data.profile.unlockedSkillIds.Add(def.rewardSkillId);
            if (!data.profile.completedEventIds.Contains(def.eventId)) data.profile.completedEventIds.Add(def.eventId);
            data.activeEvent.rewardsClaimed = true;
            return true;
        }

        public static bool IsCompleted(GGOSaveData data) { return data != null && data.activeEvent != null && data.activeEvent.stage == "Completed"; }
        public static string GetChampion(GGOSaveData data) { return data != null && data.activeEvent != null ? data.activeEvent.championTeamId : ""; }

        public static bool NextFixture(GGOSaveData data, out int fixtureIndex, out GGOEventFixture fixture)
        {
            fixtureIndex = -1; fixture = null;
            if (data == null || data.activeEvent == null || string.IsNullOrEmpty(data.activeEvent.eventId) || data.activeEvent.stage == "Completed") return false;
            for (int i = 0; i < data.activeEvent.fixtures.Count; i++) if (!data.activeEvent.fixtures[i].played) { fixtureIndex = i; fixture = data.activeEvent.fixtures[i]; return true; }
            return false;
        }

        /// <summary>把实际比赛结果回写当前赛事：按玩家球队/对手匹配未赛场次，自动推进半决赛/决赛。</summary>
        public static bool RecordMatchResult(GGOSaveData data, GGOMatchSummary summary, string playerTeamId, string opponentTeamId)
        {
            if (data == null || summary == null || summary.score == null || summary.score.Length < 2) return false;
            if (!NextFixture(data, out int idx, out var f)) return false;
            bool playerIsHome = f.homeTeamId == playerTeamId && f.awayTeamId == opponentTeamId;
            bool playerIsAway = f.homeTeamId == opponentTeamId && f.awayTeamId == playerTeamId;
            if (!playerIsHome && !playerIsAway) return false;
            int homeGoals = playerIsHome ? summary.score[0] : summary.score[1];
            int awayGoals = playerIsHome ? summary.score[1] : summary.score[0];
            return RecordResult(data, idx, homeGoals, awayGoals);
        }
    }
}
