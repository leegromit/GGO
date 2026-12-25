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
        public string rewardUnlockPlayerId = "";
        public string rewardUnlockSkillId = "";
        public bool isOriginalSideStory = true;
    }

    [Serializable]
    public class GGOStoryChapterProgress
    {
        public string chapterId = "";
        public int nodeIndex;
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
        // V0.6.4 阶段5：第二条原创支线（明确原创，非官方剧情），完成「新星杯之路」后开放
        public const string StarRoadChapterId = "star_road";
        // V0.7.16 阶段5：第三条原创支线（明确原创，非官方剧情），完成「挑战之路」后开放
        public const string ChampionsRoadChapterId = "champions_road";
        // V0.7.27 阶段5：第四条原创支线（明确原创，非官方剧情），完成「冠军之路」后开放
        public const string WorldRoadChapterId = "world_road";
        // V0.7.34 阶段5：第五条原创支线（明确原创，非官方剧情），完成「世界之路」后开放
        public const string LegendRoadChapterId = "legend_road";
        // V0.7.37 阶段5：第六条原创支线（明确原创，非官方剧情），完成「传奇之路」后开放
        public const string PeakRoadChapterId = "peak_road";
        // V0.7.38 阶段5：第七条原创支线（明确原创，非官方剧情），完成「巅峰之路」后开放
        public const string GloryRoadChapterId = "glory_road";
        public static readonly List<GGOStoryNode> Nodes = BuildNodes();
        public static readonly List<GGOStoryNode> StarRoadNodes = BuildStarRoadNodes();
        public static readonly List<GGOStoryNode> ChampionsRoadNodes = BuildChampionsRoadNodes();
        public static readonly List<GGOStoryNode> WorldRoadNodes = BuildWorldRoadNodes();
        public static readonly List<GGOStoryNode> LegendRoadNodes = BuildLegendRoadNodes();
        public static readonly List<GGOStoryNode> PeakRoadNodes = BuildPeakRoadNodes();
        public static readonly List<GGOStoryNode> GloryRoadNodes = BuildGloryRoadNodes();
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
                , new GGOQuestDef { questId = "challenge_champion", title = "群星挑战杯冠军", description = "完成群星挑战杯赛事", condition = "completedEventIds contains challenge_cup", rewardCoins = 400 }
                , new GGOQuestDef { questId = "star_road_done", title = "挑战之路", description = "完成原创支线「挑战之路」", condition = "completedStoryNodeIds contains star_04", rewardCoins = 200 }
                // V0.7.15 阶段5：冠军联赛杯任务（原创单机赛事；奖励 500 金币为游戏设计建议）
                , new GGOQuestDef { questId = "champions_champion", title = "冠军联赛杯冠军", description = "完成冠军联赛杯赛事", condition = "completedEventIds contains champions_cup", rewardCoins = 500 }
                // V0.7.16 阶段5：第三条原创支线「冠军之路」任务（原创内容；奖励 300 金币为游戏设计建议）
                , new GGOQuestDef { questId = "champions_road_done", title = "冠军之路", description = "完成原创支线「冠军之路」", condition = "completedStoryNodeIds contains champions_04", rewardCoins = 300 }
                // V0.7.21 阶段5：第四项原创单机赛事「世界冠军杯」任务（原创内容；奖励 800 金币为游戏设计建议）
                , new GGOQuestDef { questId = "world_champion", title = "世界冠军杯冠军", description = "完成世界冠军杯赛事", condition = "completedEventIds contains world_cup", rewardCoins = 800 }
                // V0.7.27 阶段5：第四条原创支线「世界之路」任务（原创内容；奖励 400 金币为游戏设计建议）
                , new GGOQuestDef { questId = "world_road_done", title = "世界之路", description = "完成原创支线「世界之路」", condition = "completedStoryNodeIds contains world_04", rewardCoins = 400 }
                // V0.7.30 阶段5：第五项原创单机赛事「精英联赛」任务（原创内容；奖励 1000 金币为游戏设计建议）
                , new GGOQuestDef { questId = "elite_champion", title = "精英联赛冠军", description = "完成精英联赛赛事", condition = "completedEventIds contains elite_league", rewardCoins = 1000 }
                // V0.7.32 阶段5：完成全部四条原创支线的收官任务（原创内容；奖励 1000 金币为游戏设计建议）
                , new GGOQuestDef { questId = "legend_leader", title = "传奇领队", description = "完成前四条原创支线（新星杯之路/挑战之路/冠军之路/世界之路）", condition = "completedStoryNodeIds contains rookie_04, star_04, champions_04, world_04", rewardCoins = 1000 }
                // V0.7.33 阶段5：完成全部五项原创单机赛事的收官任务（原创内容；奖励 1500 金币为游戏设计建议）
                , new GGOQuestDef { questId = "all_events_master", title = "全赛事制霸", description = "完成全部五项单机赛事", condition = "completedEventIds contains rookie_cup, challenge_cup, champions_cup, world_cup, elite_league", rewardCoins = 1500 }
                // V0.7.34 阶段5：第五条原创支线「传奇之路」任务（原创内容；奖励 500 金币为游戏设计建议）
                , new GGOQuestDef { questId = "legend_road_done", title = "传奇之路", description = "完成原创支线「传奇之路」", condition = "completedStoryNodeIds contains legend_04", rewardCoins = 500 }
                // V0.7.36 阶段5：完成全部 14 项前置任务的终极收官任务（原创内容；奖励 2000 金币为游戏设计建议）
                , new GGOQuestDef { questId = "all_quests_master", title = "全任务达成", description = "完成全部 14 项前置任务", condition = "completedQuestIds contains first_win, score_three, rookie_champion, unlock_tango, challenge_champion, star_road_done, champions_champion, champions_road_done, world_champion, world_road_done, elite_champion, legend_leader, all_events_master, legend_road_done", rewardCoins = 2000 }
                // V0.7.37 阶段5：第六条原创支线「巅峰之路」任务（原创内容；奖励 600 金币为游戏设计建议）
                , new GGOQuestDef { questId = "peak_road_done", title = "巅峰之路", description = "完成原创支线「巅峰之路」", condition = "completedStoryNodeIds contains peak_04", rewardCoins = 600 }
                // V0.7.38 阶段5：第七条原创支线「荣耀之路」任务（原创内容；奖励 700 金币为游戏设计建议）
                , new GGOQuestDef { questId = "glory_road_done", title = "荣耀之路", description = "完成原创支线「荣耀之路」", condition = "completedStoryNodeIds contains glory_04", rewardCoins = 700 }
                // V0.7.40 阶段5：第六项原创单机赛事「巅峰联赛」任务（原创内容；奖励 1200 金币为游戏设计建议）
                , new GGOQuestDef { questId = "peak_champion", title = "巅峰联赛冠军", description = "完成巅峰联赛赛事", condition = "completedEventIds contains peak_league", rewardCoins = 1200 }
            };
        }

        static List<GGOStoryNode> BuildStarRoadNodes()
        {
            return new List<GGOStoryNode>
            {
                new GGOStoryNode { nodeId = "star_01", chapterId = StarRoadChapterId, title = "启程 · 挑战之路", speaker = "高迅", text = "【原创支线·非官方剧情】新星杯告一段落，飞鸟队与修罗门队发来挑战书。调整状态，迎接新的对手。", nextNodeId = "star_02", isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "star_02", chapterId = StarRoadChapterId, title = "快攻考验 · 飞鸟", speaker = "高迅", text = "飞鸟队擅长高速展开与翼锋冲刺，注意封堵边路并利用反击。", nextNodeId = "star_03", matchOpponentTeamId = "flying_bird", rewardCoins = 150, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "star_03", chapterId = StarRoadChapterId, title = "镜像考验 · 修罗门", speaker = "高迅", text = "修罗门队技术细腻，保持阵型纪律，耐心寻找空当。", nextNodeId = "star_04", matchOpponentTeamId = "shura", rewardCoins = 250, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "star_04", chapterId = StarRoadChapterId, title = "挑战之路 · 收官", speaker = "高迅", text = "【原创支线·非官方剧情】挑战之路告一段落。你把飞轮队的技术资料分享给了球队，更多对手等待挑战。", nextNodeId = "", rewardCoins = 400, rewardUnlockTeamId = "wheel", rewardUnlockPlayerId = "wheel_fuke", rewardUnlockSkillId = "wheel_copy_technique", isOriginalSideStory = true }
            };
        }

        /// <summary>V0.7.16 阶段5：第三条原创支线「冠军之路」（4 节点，明确原创非官方剧情），完成「挑战之路」后开放。</summary>
        static List<GGOStoryNode> BuildChampionsRoadNodes()
        {
            return new List<GGOStoryNode>
            {
                new GGOStoryNode { nodeId = "champions_01", chapterId = ChampionsRoadChapterId, title = "启程 · 冠军之路", speaker = "高迅", text = "【原创支线·非官方剧情】挑战之路告一段落，冠军联赛杯的邀请函送到球队手中。新的对手与更高的舞台等待着你。", nextNodeId = "champions_02", isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "champions_02", chapterId = ChampionsRoadChapterId, title = "强攻考验 · 探戈", speaker = "高迅", text = "探戈队攻守平衡、玫瑰与藤蔓技术配合娴熟，保持阵型纪律，抓住反击机会。", nextNodeId = "champions_03", matchOpponentTeamId = "tango", rewardCoins = 200, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "champions_03", chapterId = ChampionsRoadChapterId, title = "铁壁考验 · 神盾", speaker = "高迅", text = "神盾队防守稳固、反击犀利，耐心传导寻找空当。", nextNodeId = "champions_04", matchOpponentTeamId = "shen_dun", rewardCoins = 300, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "champions_04", chapterId = ChampionsRoadChapterId, title = "冠军之路 · 收官", speaker = "高迅", text = "【原创支线·非官方剧情】冠军之路告一段落。你把恶魔之名的技术资料分享给了球队，更多对手等待挑战。", nextNodeId = "", rewardCoins = 500, rewardUnlockTeamId = "demon", rewardUnlockPlayerId = "demon_heidi", rewardUnlockSkillId = "demon_dragon_shot", isOriginalSideStory = true }
            };
        }

        /// <summary>V0.7.27 阶段5：第四条原创支线「世界之路」（4 节点，明确原创非官方剧情），完成「冠军之路」后开放。</summary>
        static List<GGOStoryNode> BuildWorldRoadNodes()
        {
            return new List<GGOStoryNode>
            {
                new GGOStoryNode { nodeId = "world_01", chapterId = WorldRoadChapterId, title = "启程 · 世界之路", speaker = "高迅", text = "【原创支线·非官方剧情】冠军之路告一段落，世界冠军杯的舞台已经点亮。更强的对手与更广阔的天地等待着你。", nextNodeId = "world_02", isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "world_02", chapterId = WorldRoadChapterId, title = "幻影考验 · 魔法幻影", speaker = "高迅", text = "魔法幻影闪闪队以幻影换位与闪星射球见长，保持专注，抓住他们换位的空当。", nextNodeId = "world_03", matchOpponentTeamId = "phantom", rewardCoins = 300, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "world_03", chapterId = WorldRoadChapterId, title = "修罗考验 · 修罗门", speaker = "高迅", text = "修罗门队技术细腻、复制与复刻层出不穷，保持阵型纪律，耐心寻找机会。", nextNodeId = "world_04", matchOpponentTeamId = "shura", rewardCoins = 400, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "world_04", chapterId = WorldRoadChapterId, title = "世界之路 · 收官", speaker = "高迅", text = "【原创支线·非官方剧情】世界之路告一段落。你把魔法幻影闪闪队的技术资料分享给了球队，更多对手等待挑战。", nextNodeId = "", rewardCoins = 600, rewardUnlockTeamId = "phantom", rewardUnlockPlayerId = "phantom_huohua", rewardUnlockSkillId = "starlight_shot", isOriginalSideStory = true }
            };
        }

        /// <summary>V0.7.34 阶段5：第五条原创支线「传奇之路」（4 节点，明确原创非官方剧情），完成「世界之路」后开放。</summary>
        static List<GGOStoryNode> BuildLegendRoadNodes()
        {
            return new List<GGOStoryNode>
            {
                new GGOStoryNode { nodeId = "legend_01", chapterId = LegendRoadChapterId, title = "启程 · 传奇之路", speaker = "高迅", text = "【原创支线·非官方剧情】世界之路告一段落，传奇之路的挑战书送到球队手中。更强的对手与更高的荣誉等待着你。", nextNodeId = "legend_02", isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "legend_02", chapterId = LegendRoadChapterId, title = "王者考验 · 探戈", speaker = "高迅", text = "探戈队攻守平衡、玫瑰与藤蔓技术配合娴熟，保持阵型纪律，抓住反击机会。", nextNodeId = "legend_03", matchOpponentTeamId = "tango", rewardCoins = 400, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "legend_03", chapterId = LegendRoadChapterId, title = "铁壁考验 · 神盾", speaker = "高迅", text = "神盾队防守稳固、反击犀利，耐心传导寻找空当。", nextNodeId = "legend_04", matchOpponentTeamId = "shen_dun", rewardCoins = 500, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "legend_04", chapterId = LegendRoadChapterId, title = "传奇之路 · 收官", speaker = "高迅", text = "【原创支线·非官方剧情】传奇之路告一段落。你把魔法幻影闪闪队的技术资料分享给了球队，更多对手等待挑战。", nextNodeId = "", rewardCoins = 800, rewardUnlockTeamId = "phantom", rewardUnlockPlayerId = "phantom_wushi", rewardUnlockSkillId = "phantom_save", isOriginalSideStory = true }
            };
        }

        /// <summary>V0.7.37 阶段5：第六条原创支线「巅峰之路」（4 节点，明确原创非官方剧情），完成「传奇之路」后开放。</summary>
        static List<GGOStoryNode> BuildPeakRoadNodes()
        {
            return new List<GGOStoryNode>
            {
                new GGOStoryNode { nodeId = "peak_01", chapterId = PeakRoadChapterId, title = "启程 · 巅峰之路", speaker = "高迅", text = "【原创支线·非官方剧情】传奇之路告一段落，巅峰之路的挑战书送到球队手中。更强的对手与更高的荣誉等待着你。", nextNodeId = "peak_02", isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "peak_02", chapterId = PeakRoadChapterId, title = "王者考验 · 探戈", speaker = "高迅", text = "探戈队攻守平衡、玫瑰与藤蔓技术配合娴熟，保持阵型纪律，抓住反击机会。", nextNodeId = "peak_03", matchOpponentTeamId = "tango", rewardCoins = 500, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "peak_03", chapterId = PeakRoadChapterId, title = "铁壁考验 · 神盾", speaker = "高迅", text = "神盾队防守稳固、反击犀利，耐心传导寻找空当。", nextNodeId = "peak_04", matchOpponentTeamId = "shen_dun", rewardCoins = 600, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "peak_04", chapterId = PeakRoadChapterId, title = "巅峰之路 · 收官", speaker = "高迅", text = "【原创支线·非官方剧情】巅峰之路告一段落。你把魔法幻影闪闪队的技术资料分享给了球队，更多对手等待挑战。", nextNodeId = "", rewardCoins = 1000, rewardUnlockTeamId = "phantom", rewardUnlockPlayerId = "phantom_wushi", rewardUnlockSkillId = "phantom_save", isOriginalSideStory = true }
            };
        }

        /// <summary>V0.7.38 阶段5：第七条原创支线「荣耀之路」（4 节点，明确原创非官方剧情），完成「巅峰之路」后开放。</summary>
        static List<GGOStoryNode> BuildGloryRoadNodes()
        {
            return new List<GGOStoryNode>
            {
                new GGOStoryNode { nodeId = "glory_01", chapterId = GloryRoadChapterId, title = "启程 · 荣耀之路", speaker = "高迅", text = "【原创支线·非官方剧情】巅峰之路告一段落，荣耀之路的挑战书送到球队手中。更强的对手与更高的荣誉等待着你。", nextNodeId = "glory_02", isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "glory_02", chapterId = GloryRoadChapterId, title = "王者考验 · 探戈", speaker = "高迅", text = "探戈队攻守平衡、玫瑰与藤蔓技术配合娴熟，保持阵型纪律，抓住反击机会。", nextNodeId = "glory_03", matchOpponentTeamId = "tango", rewardCoins = 600, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "glory_03", chapterId = GloryRoadChapterId, title = "铁壁考验 · 神盾", speaker = "高迅", text = "神盾队防守稳固、反击犀利，耐心传导寻找空当。", nextNodeId = "glory_04", matchOpponentTeamId = "shen_dun", rewardCoins = 700, isOriginalSideStory = true },
                new GGOStoryNode { nodeId = "glory_04", chapterId = GloryRoadChapterId, title = "荣耀之路 · 收官", speaker = "高迅", text = "【原创支线·非官方剧情】荣耀之路告一段落。你把魔法幻影闪闪队的技术资料分享给了球队，更多对手等待挑战。", nextNodeId = "", rewardCoins = 1200, rewardUnlockTeamId = "phantom", rewardUnlockPlayerId = "phantom_wushi", rewardUnlockSkillId = "phantom_save", isOriginalSideStory = true }
            };
        }

        public static List<GGOStoryNode> NodesFor(string chapterId)
        {
            if (chapterId == ChapterId) return Nodes;
            if (chapterId == StarRoadChapterId) return StarRoadNodes;
            if (chapterId == ChampionsRoadChapterId) return ChampionsRoadNodes;
            if (chapterId == WorldRoadChapterId) return WorldRoadNodes;
            if (chapterId == LegendRoadChapterId) return LegendRoadNodes;
            if (chapterId == PeakRoadChapterId) return PeakRoadNodes;
            if (chapterId == GloryRoadChapterId) return GloryRoadNodes;
            return null;
        }

        public static GGOStoryNode FindNode(string nodeId) { foreach (var n in Nodes) if (n.nodeId == nodeId) return n; foreach (var n in StarRoadNodes) if (n.nodeId == nodeId) return n; foreach (var n in ChampionsRoadNodes) if (n.nodeId == nodeId) return n; foreach (var n in WorldRoadNodes) if (n.nodeId == nodeId) return n; foreach (var n in LegendRoadNodes) if (n.nodeId == nodeId) return n; foreach (var n in PeakRoadNodes) if (n.nodeId == nodeId) return n; foreach (var n in GloryRoadNodes) if (n.nodeId == nodeId) return n; return null; }
        public static GGOStoryNode CurrentNode(GGOSaveData data)
        {
            if (data == null || data.profile == null) return null;
            if (string.IsNullOrEmpty(data.profile.storyChapterId)) return null;
            var list = NodesFor(data.profile.storyChapterId); if (list == null) return null;
            if (data.profile.storyNodeIndex < 0 || data.profile.storyNodeIndex >= list.Count) return null;
            return list[data.profile.storyNodeIndex];
        }

        public static bool StartStory(GGOSaveData data) { return StartStory(data, ChapterId); }
        public static bool StartStory(GGOSaveData data, string chapterId)
        {
            if (data == null || data.profile == null) return false;
            if (string.IsNullOrEmpty(chapterId)) chapterId = ChapterId;
            var list = NodesFor(chapterId); if (list == null) return false;
            if (chapterId == StarRoadChapterId && !IsStoryComplete(data, ChapterId)) return false;
            if (chapterId == ChampionsRoadChapterId && !IsStoryComplete(data, StarRoadChapterId)) return false; // V0.7.16：冠军之路需先完成挑战之路
            if (chapterId == WorldRoadChapterId && !IsStoryComplete(data, ChampionsRoadChapterId)) return false; // V0.7.27：世界之路需先完成冠军之路
            if (chapterId == LegendRoadChapterId && !IsStoryComplete(data, WorldRoadChapterId)) return false; // V0.7.34：传奇之路需先完成世界之路
            if (chapterId == PeakRoadChapterId && !IsStoryComplete(data, LegendRoadChapterId)) return false; // V0.7.37：巅峰之路需先完成传奇之路
            if (chapterId == GloryRoadChapterId && !IsStoryComplete(data, PeakRoadChapterId)) return false; // V0.7.38：荣耀之路需先完成巅峰之路
            if (data.profile.storyChapters == null) data.profile.storyChapters = new List<GGOStoryChapterProgress>();
            var saved = data.profile.storyChapters.Find(x => x.chapterId == chapterId);
            int idx = saved != null ? Math.Min(saved.nodeIndex, list.Count) : 0;
            if (data.profile.storyChapterId == chapterId && data.profile.storyNodeIndex > idx) idx = Math.Min(data.profile.storyNodeIndex, list.Count);
            data.profile.storyChapterId = chapterId; data.profile.storyNodeIndex = idx;
            SetChapterIndex(data, chapterId, idx);
            return true;
        }

        static void SetChapterIndex(GGOSaveData data, string chapterId, int index)
        {
            if (data.profile.storyChapters == null) data.profile.storyChapters = new List<GGOStoryChapterProgress>();
            var p = data.profile.storyChapters.Find(x => x.chapterId == chapterId);
            if (p == null) { p = new GGOStoryChapterProgress { chapterId = chapterId }; data.profile.storyChapters.Add(p); }
            p.nodeIndex = index;
        }

        static void GrantNodeReward(GGOSaveData data, GGOStoryNode node)
        {
            if (node == null || data == null || data.profile == null) return;
            if (data.profile.completedStoryNodeIds.Contains(node.nodeId)) return;
            data.profile.completedStoryNodeIds.Add(node.nodeId);
            data.profile.coins += Math.Max(0, node.rewardCoins);
            if (!string.IsNullOrEmpty(node.rewardUnlockTeamId) && !data.profile.unlockedTeamIds.Contains(node.rewardUnlockTeamId)) data.profile.unlockedTeamIds.Add(node.rewardUnlockTeamId);
            if (!string.IsNullOrEmpty(node.rewardUnlockPlayerId)) { GGOCollectionSystem.UnlockPlayer(data, "chizu", node.rewardUnlockPlayerId); if (!data.profile.unlockedPlayerIds.Contains(node.rewardUnlockPlayerId)) data.profile.unlockedPlayerIds.Add(node.rewardUnlockPlayerId); }
            if (!string.IsNullOrEmpty(node.rewardUnlockSkillId)) { GGOCollectionSystem.UnlockSkill(data, "chizu", node.rewardUnlockSkillId); if (!data.profile.unlockedSkillIds.Contains(node.rewardUnlockSkillId)) data.profile.unlockedSkillIds.Add(node.rewardUnlockSkillId); }
        }

        /// <summary>完成当前对话节点（无比赛要求的节点）。</summary>
        public static bool CompleteDialogueNode(GGOSaveData data)
        {
            var node = CurrentNode(data); if (node == null || !string.IsNullOrEmpty(node.matchOpponentTeamId)) return false;
            GrantNodeReward(data, node);
            var list = NodesFor(data.profile.storyChapterId); int count = list != null ? list.Count : Nodes.Count;
            if (data.profile.storyNodeIndex < count - 1) data.profile.storyNodeIndex++; else data.profile.storyNodeIndex = count;
            SetChapterIndex(data, data.profile.storyChapterId, data.profile.storyNodeIndex);
            return true;
        }

        /// <summary>完成当前比赛节点：只有获胜才推进并发放奖励；失败保留当前节点可重试。</summary>
        public static bool CompleteMatchNode(GGOSaveData data, string opponentTeamId, bool won)
        {
            var node = CurrentNode(data); if (node == null || string.IsNullOrEmpty(node.matchOpponentTeamId) || node.matchOpponentTeamId != opponentTeamId || !won) return false;
            GrantNodeReward(data, node);
            var list = NodesFor(data.profile.storyChapterId); int count = list != null ? list.Count : Nodes.Count;
            if (data.profile.storyNodeIndex < count - 1) data.profile.storyNodeIndex++; else data.profile.storyNodeIndex = count;
            SetChapterIndex(data, data.profile.storyChapterId, data.profile.storyNodeIndex);
            return true;
        }

        public static bool IsStoryComplete(GGOSaveData data) { return data != null && data.profile != null && IsStoryComplete(data, data.profile.storyChapterId); }
        public static bool IsStoryComplete(GGOSaveData data, string chapterId)
        {
            if (data == null || data.profile == null || string.IsNullOrEmpty(chapterId)) return false;
            var list = NodesFor(chapterId); if (list == null) return false;
            // 旧存档兼容：未记录章节进度列表时，用当前章节下标判断
            if (data.profile.storyChapterId == chapterId && data.profile.storyNodeIndex >= list.Count) return true;
            if (data.profile.storyChapters == null) return false;
            var p = data.profile.storyChapters.Find(x => x.chapterId == chapterId);
            return p != null && p.nodeIndex >= list.Count;
        }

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
                    case "challenge_champion": done = data.profile.completedEventIds.Contains("challenge_cup"); break;
                    case "star_road_done": done = data.profile.completedStoryNodeIds.Contains("star_04"); break;
                    case "champions_champion": done = data.profile.completedEventIds.Contains("champions_cup"); break; // V0.7.15：完成冠军联赛杯
                    case "champions_road_done": done = data.profile.completedStoryNodeIds.Contains("champions_04"); break; // V0.7.16：完成原创支线「冠军之路」
                    case "world_champion": done = data.profile.completedEventIds.Contains("world_cup"); break; // V0.7.21：完成世界冠军杯
                    case "world_road_done": done = data.profile.completedStoryNodeIds.Contains("world_04"); break; // V0.7.27：完成原创支线「世界之路」
                    case "elite_champion": done = data.profile.completedEventIds.Contains("elite_league"); break; // V0.7.30：完成精英联赛
                    case "legend_leader": done = data.profile.completedStoryNodeIds.Contains("rookie_04") && data.profile.completedStoryNodeIds.Contains("star_04") && data.profile.completedStoryNodeIds.Contains("champions_04") && data.profile.completedStoryNodeIds.Contains("world_04"); break; // V0.7.32：完成全部四条原创支线
                    case "all_events_master": done = data.profile.completedEventIds.Contains("rookie_cup") && data.profile.completedEventIds.Contains("challenge_cup") && data.profile.completedEventIds.Contains("champions_cup") && data.profile.completedEventIds.Contains("world_cup") && data.profile.completedEventIds.Contains("elite_league"); break; // V0.7.33：完成全部五项原创单机赛事
                    case "legend_road_done": done = data.profile.completedStoryNodeIds.Contains("legend_04"); break; // V0.7.34：完成原创支线「传奇之路」
                    case "all_quests_master": done = data.profile.completedQuestIds.Contains("first_win") && data.profile.completedQuestIds.Contains("score_three") && data.profile.completedQuestIds.Contains("rookie_champion") && data.profile.completedQuestIds.Contains("unlock_tango") && data.profile.completedQuestIds.Contains("challenge_champion") && data.profile.completedQuestIds.Contains("star_road_done") && data.profile.completedQuestIds.Contains("champions_champion") && data.profile.completedQuestIds.Contains("champions_road_done") && data.profile.completedQuestIds.Contains("world_champion") && data.profile.completedQuestIds.Contains("world_road_done") && data.profile.completedQuestIds.Contains("elite_champion") && data.profile.completedQuestIds.Contains("legend_leader") && data.profile.completedQuestIds.Contains("all_events_master") && data.profile.completedQuestIds.Contains("legend_road_done"); break; // V0.7.36：完成全部 14 项前置任务
                    case "peak_road_done": done = data.profile.completedStoryNodeIds.Contains("peak_04"); break; // V0.7.37：完成原创支线「巅峰之路」
                    case "glory_road_done": done = data.profile.completedStoryNodeIds.Contains("glory_04"); break; // V0.7.38：完成原创支线「荣耀之路」
                    case "peak_champion": done = data.profile.completedEventIds.Contains("peak_league"); break; // V0.7.40：完成原创单机赛事「巅峰联赛」
                }
                if (done) { data.profile.completedQuestIds.Add(q.questId); data.profile.coins += q.rewardCoins; newly.Add(q.questId); }
            }
            return newly;
        }
    }
}
