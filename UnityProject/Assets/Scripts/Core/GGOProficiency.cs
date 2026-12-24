using UnityEngine;

namespace GGO
{
    /// <summary>V0.6 阶段4：技能熟练度（skillGrowth.level）对比赛效果的数值加成。每级约 +4% 效果，上限 10 级（+36%）。</summary>
    public static class GGOProficiency
    {
        public const int MaxLevel = 10;
        public const float PerLevel = 0.04f;

        public static int Level(GGOCard card, string skillId)
        {
            if (card == null || card.skillGrowth == null || string.IsNullOrEmpty(skillId)) return 1;
            foreach (var sg in card.skillGrowth) if (sg != null && sg.skillId == skillId) return Mathf.Clamp(sg.level, 1, MaxLevel);
            return 1;
        }

        /// <summary>0（Lv1）..0.36（Lv10）的熟练度加成比例。</summary>
        public static float Bonus(GGOCard card, string skillId)
        {
            return Mathf.Clamp(Level(card, skillId) - 1, 0, MaxLevel - 1) * PerLevel;
        }

        public static float ShotSpeedMultiplier(GGOCard card, string skillId) { return 1f + Bonus(card, skillId) * 0.5f; }
        public static float ShotAccuracyBonus(GGOCard card, string skillId) { return Bonus(card, skillId) * 10f; }
        public static float PassAccuracyBonus(GGOCard card, string skillId) { return Bonus(card, skillId) * 0.6f; }
        public static float DribbleChanceBonus(GGOCard card, string skillId) { return Bonus(card, skillId) * 0.5f; }
        public static float TackleBonus(GGOCard card, string skillId) { return Bonus(card, skillId) * 0.25f; }
        public static float SaveBonus(GGOCard card, string skillId) { return Bonus(card, skillId) * 0.5f; }
        public static float BlockChanceBonus(GGOCard card, string skillId) { return Bonus(card, skillId) * 0.5f; }
        public static float CurveBonus(GGOCard card, string skillId) { return 1f + Bonus(card, skillId) * 0.3f; }
    }
}
