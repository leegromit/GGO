using System;
using System.Collections.Generic;

namespace GGO
{
    [Serializable]
    public class GGOStoryNode
    {
        public string nodeId = "";
        public string chapterId = "";
        public string title = "";
        public string speaker = "";
        public string text = "";
        public string nextNodeId = "";
        public string matchOpponentTeamId = "";
        public int rewardCoins;
        public string rewardUnlockTeamId = "";
        public bool isOriginalSideStory = true;
    }

    [Serializable]
    public class GGOQuestDef
    {
        public string questId = "";
        public string title = "";
        public string description = "";
        public string condition = "";
        public int rewardCoins;
    }

    /// <summary>V0.5 阶段5：原创支线剧情与任务/解锁核心（明确标记原创，不冒充官方剧情）。</summary>
    public static class GGOStorySystem
    {
        public const string ChapterId = "rookie_road";
        public static readonly List<GGOStoryNode> Nodes = BuildNodes();
        public static readonly List<GGOQuestDef> Quests = BuildQuests();

        static List<GGOStoryNode> BuildNodes()
        {
            return new List<GGOStoryNode>
            {
                new GGOStoryNode { nodeId = "rookie_01", chapterId = ChapterId, title = "启程 · 新星杯", speaker = "高迅", text = "新星杯即将开始。先熟悉球队与阵型，再迎接第一场挑战。", nextNodeId = "rookie_02", isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "rookie_02", chapterId = ChapterId, title = "首战 · 柏亚斯", speaker = "高迅", text = "柏亚斯防守稳固，尝试用快速传递与反击打开局面。", nextNodeId = "rookie_03", matchOpponentTeamId = "baiyasi", rewardCoins = 100, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "rookie_03", chapterId = ChapterId, title = "决战 · 森巴", speaker = "高迅", text = "森巴盘带技术突出，保持阵型纪律，抓住反击机会。", nextNodeId = "rookie_04", matchOpponentTeamId = "samba", rewardCoins = 200, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "rookie_04", chapterId = ChapterId, title = "新星杯 · 冠军之路", speaker = "高迅", text = "原创支线完成：新星杯的挑战告一段落，更多球队与赛事等待探索。", nextNodeId = "", rewardCoins = 300, rewardUnlockTeamId = "tango", isOriginalSideStory = true }
            };
        }

        static List<GGOQuestDef> BuildQuests()
        {
            return new List<GGOQuestDef>
            {
                new GGOQuestDef { questId = "first_win", title = "首场胜利", description = "赢得一场比赛", condition = "wins>=1", rewardCoins = 100 },
                new GGOQuestDef { questId = "score_three", title = "进攻火力", description = "累计进球达到 3 球", condition = "goalsFor>=3", rewardCoins = 150 },
                new GGOQuestDef { questId = "rookie_champion", title = "新星杯冠军", description = "完成新星杯赛事", condition = "completedEventIds contains rookie_cup", rewardCoins = 300 },
                new GGOQuestDef { questId = "unlock_tango", title = "探戈之约", description = "解锁阿根廷探戈队", condition = "unlockedTeamIds contains tango", rewardCoins = 100 }
            };
        }

        public static GGOStoryNode FindNode(string nodeId) { foreach (var n in Nodes) if (n.nodeId == nodeId) return n; return null; }
        public static GGOStoryNode CurrentNode(GGOSaveData data)
        {
            if (data == null || data.profile == null) return null;
            if (string.IsNullOrEmpty(data.profile.storyChapterId)) return null;
            if (data.profile.storyNodeIndex < 0 || data.profile.storyNodeIndex >= Nodes.Count) return null;
            return Nodes[data.profile.storyNodeIndex];
        }

        public static bool StartStory(GGOSaveData data)
        {
            if (data == null || data.profile == null) return false;
            data.profile.storyChapterId = ChapterId; data.profile.storyNodeIndex = 0;
            return true;
        }

        static void GrantNodeReward(GGOSaveData data, GGOStoryNode node)
        {
            if (node == null || data == null || data.profile == null) return;
            if (data.profile.completedStoryNodeIds.Contains(node.nodeId)) return;
            data.profile.completedStoryNodeIds.Add(node.nodeId);
            data.profile.coins += Math.Max(0, node.rewardCoins);
            if (!string.IsNullOrEmpty(node.rewardUnlockTeamId) && !data.profile.unlockedTeamIds.Contains(node.rewardUnlockTeamId)) data.profile.unlockedTeamIds.Add(node.rewardUnlockTeamId);
        }

        /// <summary>完成当前对话节点（无比赛要求的节点）。</summary>
        public static bool CompleteDialogueNode(GGOSaveData data)
        {
            var node = CurrentNode(data); if (node == null || !string.IsNullOrEmpty(node.matchOpponentTeamId)) return false;
            GrantNodeReward(data, node);
            if (data.profile.storyNodeIndex < Nodes.Count - 1) data.profile.storyNodeIndex++; else data.profile.storyNodeIndex = Nodes.Count;
            return true;
        }

        /// <summary>完成当前比赛节点：只有获胜才推进并发放奖励；失败保留当前节点可重试。</summary>
        public static bool CompleteMatchNode(GGOSaveData data, string opponentTeamId, bool won)
        {
            var node = CurrentNode(data); if (node == null || string.IsNullOrEmpty(node.matchOpponentTeamId) || node.matchOpponentTeamId != opponentTeamId || !won) return false;
            GrantNodeReward(data, node);
            if (data.profile.storyNodeIndex < Nodes.Count - 1) data.profile.storyNodeIndex++; else data.profile.storyNodeIndex = Nodes.Count;
            return true;
        }

        public static bool IsStoryComplete(GGOSaveData data) { return data != null && data.profile != null && data.profile.storyChapterId == ChapterId && data.profile.storyNodeIndex >= Nodes.Count; }

        public static List<string> RefreshQuests(GGOSaveData data)
        {
            var newly = new List<string>(); if (data == null || data.profile == null) return newly;
            foreach (var q in Quests)
            {
                if (data.profile.completedQuestIds.Contains(q.questId)) continue;
                bool done = false;
                switch (q.questId)
                {
                    case "first_win": done = data.profile.wins >= 1; break;
                    case "score_three": done = data.profile.goalsFor >= 3; break;
                    case "rookie_champion": done = data.profile.completedEventIds.Contains("rookie_cup"); break;
                    case "unlock_tango": done = data.profile.unlockedTeamIds.Contains("tango"); break;
                }
                if (done) { data.profile.completedQuestIds.Add(q.questId); data.profile.coins += q.rewardCoins; newly.Add(q.questId); }
            }
            return newly;
        }
    }
}
