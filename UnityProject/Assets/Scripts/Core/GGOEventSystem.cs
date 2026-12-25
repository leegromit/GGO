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
            // V0.6.3 阶段5：第二项可选赛事——8 队挑战杯（四分之一决赛→半决赛→决赛，固定赛程数据驱动，奖励去重）
            list.Add(new GGOEventDef
            {
                eventId = "challenge_cup", name = "群星挑战杯", description = "八支球队单场淘汰赛：四分之一决赛→半决赛→决赛。玩家需依次完成三场，夺冠后可领取奖励。", format = "knockout8",
                teamIds = new List<string> { "chizu", "baiyasi", "samba", "lions", "tango", "flying_bird", "doha", "shura" }, rewardCoins = 800, rewardTeamId = "shura", rewardPlayerId = "shura_fuke", rewardSkillId = "copy_technique", unlockCondition = "完成新星杯后开放"
            });
            // V0.7.13 阶段5：第三项可选赛事——冠军联赛杯（8 队淘汰赛，原创单机赛事，非官方原作赛事；完成群星挑战杯并领取奖励后开放）
            list.Add(new GGOEventDef
            {
                eventId = "champions_cup", name = "冠军联赛杯", description = "八支球队单场淘汰赛：四分之一决赛→半决赛→决赛。完成群星挑战杯后开放；原创单机赛事（非官方原作赛事），奖励为游戏设计建议。", format = "knockout8",
                teamIds = new List<string> { "tango", "demon", "shen_dun", "hornet", "wheel", "wolf", "yiqing", "flying_bird" }, rewardCoins = 1200, rewardTeamId = "demon", rewardPlayerId = "demon_heidi", rewardSkillId = "demon_dragon_shot", unlockCondition = "完成群星挑战杯并领取奖励后开放"
            });
            // V0.7.21 阶段5：第四项可选赛事——世界冠军杯（8 队淘汰赛，原创单机赛事，非官方原作赛事；完成冠军联赛杯并领取奖励后开放）
            list.Add(new GGOEventDef
            {
                eventId = "world_cup", name = "世界冠军杯", description = "八支球队单场淘汰赛：四分之一决赛→半决赛→决赛。完成冠军联赛杯后开放；原创单机赛事（非官方原作赛事），奖励为游戏设计建议。", format = "knockout8",
                teamIds = new List<string> { "tango", "shura", "demon", "shen_dun", "hornet", "wheel", "wolf", "flying_bird" }, rewardCoins = 2000, rewardTeamId = "phantom", rewardPlayerId = "phantom_huoshi", rewardSkillId = "starlight_shot", unlockCondition = "完成冠军联赛杯并领取奖励后开放"
            });
            // V0.7.30 阶段5：第五项可选赛事——精英联赛（8 队淘汰赛，原创单机赛事，非官方原作赛事；完成世界冠军杯并领取奖励后开放）
            list.Add(new GGOEventDef
            {
                eventId = "elite_league", name = "精英联赛", description = "八支球队单场淘汰赛：四分之一决赛→半决赛→决赛。完成世界冠军杯并领取奖励后开放；原创单机赛事（非官方原作赛事），奖励为游戏设计建议。", format = "knockout8",
                teamIds = new List<string> { "tango", "shura", "demon", "shen_dun", "hornet", "wheel", "wolf", "phantom" }, rewardCoins = 3000, rewardTeamId = "phantom", rewardPlayerId = "phantom_wushi", rewardSkillId = "phantom_save", unlockCondition = "完成世界冠军杯并领取奖励后开放（原创单机赛事）"
            });
            // V0.7.40 阶段5：第六项可选赛事——巅峰联赛（8 队淘汰赛，原创单机赛事，非官方原作赛事；完成精英联赛并领取奖励后开放）
            list.Add(new GGOEventDef
            {
                eventId = "peak_league", name = "巅峰联赛", description = "八支球队单场淘汰赛：四分之一决赛→半决赛→决赛。完成精英联赛并领取奖励后开放；原创单机赛事（非官方原作赛事），奖励为游戏设计建议。", format = "knockout8",
                teamIds = new List<string> { "tango", "shura", "demon", "shen_dun", "hornet", "wheel", "wolf", "phantom" }, rewardCoins = 4000, rewardTeamId = "phantom", rewardPlayerId = "phantom_wushi", rewardSkillId = "phantom_save", unlockCondition = "完成精英联赛并领取奖励后开放（原创单机赛事）"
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
            if (eventId == "challenge_cup" && !data.profile.completedEventIds.Contains("rookie_cup")) return false;
            if (eventId == "champions_cup" && !data.profile.completedEventIds.Contains("challenge_cup")) return false; // V0.7.13：冠军联赛杯需先完成群星挑战杯并领取奖励
            if (eventId == "world_cup" && !data.profile.completedEventIds.Contains("champions_cup")) return false; // V0.7.21：世界冠军杯需先完成冠军联赛杯并领取奖励
            if (eventId == "elite_league" && !data.profile.completedEventIds.Contains("world_cup")) return false; // V0.7.30：精英联赛需先完成世界冠军杯并领取奖励
            if (eventId == "peak_league" && !data.profile.completedEventIds.Contains("elite_league")) return false; // V0.7.40：巅峰联赛需先完成精英联赛并领取奖励
            if (def.teamIds.Count >= 8)
            {
                var big = new GGOEventState { eventId = eventId, stage = "QuarterFinal", round = 1 };
                big.fixtures.Add(new GGOEventFixture { homeTeamId = def.teamIds[0], awayTeamId = def.teamIds[1], round = "QuarterFinal", label = "四分之一决赛 1" });
                big.fixtures.Add(new GGOEventFixture { homeTeamId = def.teamIds[2], awayTeamId = def.teamIds[3], round = "QuarterFinal", label = "四分之一决赛 2" });
                big.fixtures.Add(new GGOEventFixture { homeTeamId = def.teamIds[4], awayTeamId = def.teamIds[5], round = "QuarterFinal", label = "四分之一决赛 3" });
                big.fixtures.Add(new GGOEventFixture { homeTeamId = def.teamIds[6], awayTeamId = def.teamIds[7], round = "QuarterFinal", label = "四分之一决赛 4" });
                data.activeEvent = big; data.profile.activeEventId = eventId; data.profile.activeEventRound = 1;
                return true;
            }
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
            if (state.stage == "QuarterFinal" && state.fixtures.Count >= 4 && state.fixtures[0].played && state.fixtures[1].played && state.fixtures[2].played && state.fixtures[3].played)
            {
                string q1 = Winner(state.fixtures[0]), q2 = Winner(state.fixtures[1]), q3 = Winner(state.fixtures[2]), q4 = Winner(state.fixtures[3]);
                if (string.IsNullOrEmpty(q1) || string.IsNullOrEmpty(q2) || string.IsNullOrEmpty(q3) || string.IsNullOrEmpty(q4)) return false;
                state.fixtures.Add(new GGOEventFixture { homeTeamId = q1, awayTeamId = q2, round = "Semifinal", label = "半决赛 1" });
                state.fixtures.Add(new GGOEventFixture { homeTeamId = q3, awayTeamId = q4, round = "Semifinal", label = "半决赛 2" });
                state.stage = "Semifinal"; state.round = 2; return true;
            }
            if (state.stage == "Semifinal" && state.fixtures.Count >= 2 && state.fixtures[0].played && state.fixtures[1].played)
            {
                // 8 队赛制：半决赛场次位于索引 4/5；4 队赛制位于索引 0/1
                int sBase = state.fixtures.Count >= 6 && string.IsNullOrEmpty(state.fixtures[0].round) == false && state.fixtures[0].round == "QuarterFinal" ? 4 : 0;
                if (sBase == 4 && (!state.fixtures[4].played || !state.fixtures[5].played)) return false;
                string w1 = Winner(state.fixtures[sBase]), w2 = Winner(state.fixtures[sBase + 1]);
                if (string.IsNullOrEmpty(w1) || string.IsNullOrEmpty(w2)) return false;
                state.fixtures.Add(new GGOEventFixture { homeTeamId = w1, awayTeamId = w2, round = "Final", label = "决赛" });
                state.stage = "Final"; state.round = sBase == 4 ? 3 : 2; return true;
            }
            if (state.stage == "Final")
            {
                var final = state.fixtures[state.fixtures.Count - 1];
                if (!final.played) return false;
                string champion = Winner(final); if (string.IsNullOrEmpty(champion)) return false;
                bool big = state.fixtures.Count >= 7 && state.fixtures[0].round == "QuarterFinal";
                state.championTeamId = champion; state.stage = "Completed"; state.round = big ? 4 : 3; return true;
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
