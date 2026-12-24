using System.Collections.Generic;

namespace GGO
{
    public class GGOTacticParams
    {
        public string id, name, summary;
        public float duration = 28f;
        public float lineShift, attackWidth = 1f, defendWidth = 1f, pressHeight = 0.42f, pressIntensity = 0.65f, tackleAggression = 1f;
        public float passBias = 1f, passForward = 1f, passRisk = 1f, quickPass = 1f, shotBias = 1f, dribbleBias = 1f, keeperLine = 0.07f, counter = 0f, wideFocus = 0f, centralFocus = 0f;
    }

    public static class GGOTactics
    {
        public static readonly Dictionary<GGOTacticId, GGOTacticParams> All = new Dictionary<GGOTacticId, GGOTacticParams>
        {
            { GGOTacticId.Standard, new GGOTacticParams { id = "standard", name = "均衡调度", summary = "保持阵型弹性，攻守平衡。", duration = float.PositiveInfinity } },
            { GGOTacticId.AllAttack, new GGOTacticParams { id = "all_attack", name = "全面进攻", summary = "阵线整体前提，鼓励射门与冒险向前传球，失球后就地反抢。", lineShift = 0.14f, pressHeight = 0.32f, pressIntensity = 0.9f, passForward = 1.3f, passRisk = 1.25f, quickPass = 1.1f, shotBias = 1.35f, dribbleBias = 1.08f, keeperLine = 0.08f, counter = 0.35f } },
            { GGOTacticId.Counter, new GGOTacticParams { id = "counter", name = "稳守反击", summary = "深度落位压缩空间；断球后第一时间直塞找前场快马。", lineShift = -0.1f, attackWidth = 0.92f, defendWidth = 0.82f, pressHeight = 0.55f, pressIntensity = 0.55f, passForward = 1.4f, passRisk = 1.12f, quickPass = 1.38f, shotBias = 0.95f, dribbleBias = 0.86f, keeperLine = 0.055f, counter = 0.95f } },
            { GGOTacticId.HighPress, new GGOTacticParams { id = "high_press", name = "高位压迫", summary = "防线前提，前场立即围抢持球者，逼出失误。", lineShift = 0.12f, defendWidth = 0.9f, pressHeight = 0.08f, pressIntensity = 1.28f, tackleAggression = 1.25f, passForward = 1.06f, passRisk = 1.06f, shotBias = 1.06f, dribbleBias = 0.96f, keeperLine = 0.095f, counter = 0.25f } },
            { GGOTacticId.QuickPass, new GGOTacticParams { id = "quick_pass", name = "快速传递", summary = "减少持球黏滞，快速出球转移，传球球速更快。", lineShift = 0.035f, defendWidth = 0.97f, pressIntensity = 0.76f, passBias = 1.45f, passForward = 1.16f, passRisk = 1.1f, quickPass = 1.62f, shotBias = 1.02f, dribbleBias = 0.62f, keeperLine = 0.072f, counter = 0.35f } },
            { GGOTacticId.WingBreak, new GGOTacticParams { id = "wing_break", name = "边路突破", summary = "两翼拉开，持球者向边线外切推进，优先寻找套边队友与传中。", lineShift = 0.05f, attackWidth = 1.46f, defendWidth = 0.92f, pressIntensity = 0.8f, tackleAggression = 1.05f, passBias = 1.1f, passForward = 1.16f, passRisk = 1.18f, quickPass = 1.15f, shotBias = 1.05f, dribbleBias = 1.32f, keeperLine = 0.07f, counter = 0.38f, wideFocus = 1f } },
            { GGOTacticId.CentralBreak, new GGOTacticParams { id = "central_break", name = "中路渗透", summary = "两翼内收变窄，连续短传撞墙配合，持球者向内切。", lineShift = 0.04f, attackWidth = 0.6f, defendWidth = 0.88f, pressIntensity = 0.8f, tackleAggression = 1.05f, passBias = 1.28f, passForward = 1.2f, passRisk = 1.06f, quickPass = 1.18f, shotBias = 1.06f, dribbleBias = 1.08f, keeperLine = 0.07f, counter = 0.2f, centralFocus = 1f } },
            { GGOTacticId.PackedDefense, new GGOTacticParams { id = "packed_defense", name = "集中防守", summary = "低位联防、向球侧高度收缩，优先保护禁区。", lineShift = -0.16f, attackWidth = 0.86f, defendWidth = 0.66f, pressHeight = 0.22f, pressIntensity = 0.48f, tackleAggression = 1.1f, passForward = 0.64f, passRisk = 0.72f, quickPass = 1.1f, shotBias = 0.72f, dribbleBias = 0.7f, keeperLine = 0.055f, counter = 0.18f } },
            { GGOTacticId.AllOut, new GGOTacticParams { id = "all_out", name = "全员压上", summary = "门将大幅前移充当清道夫，除门将外全线压上抢分。", lineShift = 0.22f, pressHeight = 0.06f, pressIntensity = 1.2f, tackleAggression = 1.3f, passBias = 1.1f, passForward = 1.35f, passRisk = 1.35f, quickPass = 1.16f, shotBias = 1.45f, dribbleBias = 1.1f, keeperLine = 0.19f, counter = 0.4f } },
            { GGOTacticId.SambaSiege, new GGOTacticParams { id = "samba_siege", name = "围城战术", summary = "森巴队特色：前场围城压迫、灵活换位与高频盘带渗透。", lineShift = 0.12f, attackWidth = 1.25f, defendWidth = 0.9f, pressHeight = 0.28f, pressIntensity = 0.95f, tackleAggression = 1.05f, passBias = 1.15f, passForward = 1.2f, passRisk = 1.15f, quickPass = 1.25f, shotBias = 1.2f, dribbleBias = 1.35f, keeperLine = 0.08f, counter = 0.35f, wideFocus = 0.6f, centralFocus = 0.3f } },
            { GGOTacticId.SambaFootball, new GGOTacticParams { id = "samba_football", name = "森巴足球", summary = "森巴队特色：以个人技术、盘带与灵活配合撕开防线。", lineShift = 0.06f, attackWidth = 1.1f, defendWidth = 0.95f, pressIntensity = 0.8f, tackleAggression = 1f, passBias = 1.2f, passForward = 1.1f, passRisk = 1.2f, quickPass = 1.15f, shotBias = 1.1f, dribbleBias = 1.45f, keeperLine = 0.07f, counter = 0.3f, centralFocus = 0.4f } },
            { GGOTacticId.LunarSiege, new GGOTacticParams { id = "lunar_siege", name = "弯月围城", summary = "三狮队特色：弯月弧线传球与团队围城推进，强调长传转移。", lineShift = 0.08f, attackWidth = 1.15f, defendWidth = 0.95f, pressIntensity = 0.85f, tackleAggression = 1f, passBias = 1.35f, passForward = 1.2f, passRisk = 1.1f, quickPass = 1.25f, shotBias = 1.1f, dribbleBias = 0.9f, keeperLine = 0.075f, counter = 0.3f, wideFocus = 0.5f } },
            { GGOTacticId.MirrorLunarSiege, new GGOTacticParams { id = "mirror_lunar_siege", name = "镜像弯月围城", summary = "三狮队特色：镜像换位与弯月弧线结合，攻守体系完整。", lineShift = 0.1f, attackWidth = 1.2f, defendWidth = 0.9f, pressIntensity = 0.9f, tackleAggression = 1.05f, passBias = 1.3f, passForward = 1.25f, passRisk = 1.15f, quickPass = 1.2f, shotBias = 1.15f, dribbleBias = 0.95f, keeperLine = 0.08f, counter = 0.35f, wideFocus = 0.7f, centralFocus = 0.2f } },
            { GGOTacticId.TangoRose, new GGOTacticParams { id = "tango_rose", name = "探戈玫瑰阵", summary = "探戈队特色：攻守平衡、玫瑰与藤蔓技术，强调短传配合与个人突破。", lineShift = 0.04f, attackWidth = 1.05f, defendWidth = 0.95f, pressIntensity = 0.85f, tackleAggression = 1.05f, passBias = 1.2f, passForward = 1.1f, passRisk = 1.05f, quickPass = 1.2f, shotBias = 1.05f, dribbleBias = 1.2f, keeperLine = 0.07f, counter = 0.3f, centralFocus = 0.4f } },
            { GGOTacticId.TangoBloom, new GGOTacticParams { id = "tango_bloom", name = "花瓣绽放", summary = "探戈队特色：阵型如花瓣展开，边中结合、技术型团队配合。", lineShift = 0.06f, attackWidth = 1.18f, defendWidth = 0.92f, pressIntensity = 0.88f, tackleAggression = 1.0f, passBias = 1.25f, passForward = 1.15f, passRisk = 1.08f, quickPass = 1.22f, shotBias = 1.08f, dribbleBias = 1.15f, keeperLine = 0.075f, counter = 0.32f, wideFocus = 0.5f, centralFocus = 0.3f } },
            { GGOTacticId.ShuraGhost, new GGOTacticParams { id = "shura_ghost", name = "幽灵战阵", summary = "修罗门特色：幽灵般换位与复制型技术配合，攻守转换迅速。", lineShift = 0.08f, attackWidth = 1.1f, defendWidth = 0.9f, pressIntensity = 0.9f, tackleAggression = 1.05f, passBias = 1.15f, passForward = 1.15f, passRisk = 1.15f, quickPass = 1.2f, shotBias = 1.1f, dribbleBias = 1.25f, keeperLine = 0.075f, counter = 0.35f, centralFocus = 0.3f } },
        };

        public static readonly GGOTacticId[] CommandOrder = { GGOTacticId.AllAttack, GGOTacticId.Counter, GGOTacticId.HighPress, GGOTacticId.QuickPass, GGOTacticId.WingBreak, GGOTacticId.CentralBreak, GGOTacticId.PackedDefense, GGOTacticId.AllOut };
        public static readonly GGOTacticId[] TeamTacticOrder = { GGOTacticId.SambaSiege, GGOTacticId.SambaFootball, GGOTacticId.LunarSiege, GGOTacticId.MirrorLunarSiege, GGOTacticId.TangoRose, GGOTacticId.TangoBloom, GGOTacticId.ShuraGhost };
        public static GGOTacticParams Get(GGOTacticId id) => All.TryGetValue(id, out var p) ? p : All[GGOTacticId.Standard];
    }
}
