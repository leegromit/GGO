using System.Collections.Generic;

namespace GGO
{
    /// <summary>阵型最佳适配：枚举 5! 种分配，按位置适配 + 属性适配最大化；保留原作球员位置特征。</summary>
    public static class GGOFormationSystem
    {
        static float RoleFit(string playerPos, string slotRole)
        {
            if (slotRole == "GK") return playerPos == "GK" ? 1f : 0.001f;
            if (playerPos == "GK") return 0.001f;
            switch (slotRole)
            {
                case "CB":
                    return playerPos == "CB" ? 1f : playerPos == "DF" ? 0.92f : playerPos == "DMF" ? 0.68f : playerPos == "SW" ? 0.58f : playerPos == "WF" ? 0.28f : 0.18f;
                case "DF":
                    return playerPos == "DF" ? 1f : playerPos == "CB" ? 0.95f : playerPos == "DMF" ? 0.65f : playerPos == "SW" ? 0.55f : playerPos == "WF" ? 0.25f : 0.15f;
                case "DMF":
                    return playerPos == "DMF" ? 1f : playerPos == "SW" ? 0.88f : playerPos == "CB" ? 0.68f : playerPos == "WF" ? 0.55f : playerPos == "CF" ? 0.45f : 0.6f;
                case "WF":
                    return playerPos == "WF" ? 1f : playerPos == "CF" ? 0.78f : playerPos == "SW" ? 0.82f : playerPos == "DMF" ? 0.55f : 0.25f;
                case "CF":
                    return playerPos == "CF" ? 1f : playerPos == "WF" ? 0.8f : playerPos == "SW" ? 0.72f : playerPos == "DMF" ? 0.5f : 0.2f;
                case "SW":
                    return playerPos == "SW" ? 1f : playerPos == "DMF" ? 0.85f : playerPos == "WF" ? 0.8f : playerPos == "CF" ? 0.7f : 0.55f;
                default: return 0.5f;
            }
        }

        static float AttrFit(GGOCard c, string slotRole)
        {
            switch (slotRole)
            {
                case "GK": return c.goalkeeping / 100f * 0.25f + c.reaction / 100f * 0.1f;
                case "CB": case "DF": return c.defense / 100f * 0.12f + c.tackling / 100f * 0.08f + c.strength / 100f * 0.05f;
                case "DMF": return c.passing / 100f * 0.1f + c.interception / 100f * 0.1f + c.tacticalAwareness / 100f * 0.08f;
                case "WF": return c.speed / 100f * 0.12f + c.dribbling / 100f * 0.1f;
                case "CF": return c.shooting / 100f * 0.12f + c.acceleration / 100f * 0.08f;
                case "SW": return c.speed / 100f * 0.1f + c.agility / 100f * 0.08f;
                default: return 0f;
            }
        }

        /// <summary>返回 cardIndex → slotIndex 的映射。</summary>
        public static int[] Assign(List<GGOCard> cards, GGOFormationDef formation)
        {
            int n = cards.Count;
            int[] best = new int[n];
            float bestScore = float.NegativeInfinity;
            int[] perm = new int[n];
            bool[] used = new bool[n];
            void Rec(int k, float score)
            {
                if (k == n)
                {
                    if (score > bestScore) { bestScore = score; for (int i = 0; i < n; i++) best[i] = perm[i]; }
                    return;
                }
                for (int s = 0; s < n; s++)
                {
                    if (used[s]) continue;
                    used[s] = true;
                    perm[k] = s;
                    var slot = formation.slots[s];
                    float sc = score + RoleFit(cards[k].position, slot.role) * 100f + AttrFit(cards[k], slot.role);
                    Rec(k + 1, sc);
                    used[s] = false;
                }
            }
            Rec(0, 0f);
            return best;
        }
    }
}
