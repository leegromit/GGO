using System;
using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    public enum BattleArrayConditionType
    {
        PlayerInZone, PairDistance, LineAlignment, BallInZone, TeamPossession, PlayerNearOpponentCarrier, PlayerCountInZone
    }

    [Serializable]
    public class BattleArrayCondition
    {
        public BattleArrayConditionType type;
        public string playerId;
        public string otherPlayerId;
        public List<string> playerIds = new List<string>();
        public float minX = 0f, maxX = 1f, minZ = -1f, maxZ = 1f;
        public float minDistance = 0f, maxDistance = 99f;
        public float tolerance = 0.15f;
        public bool ownHalf = false;
        public bool requirePossession = true;
        public int minCount = 1;
        public string note;
    }

    /// <summary>战阵：必须由站位/配合条件触发，效果不是简单攻击百分比，而是空间结构 + 行动模式 + 技能表现。</summary>
    [CreateAssetMenu(menuName = "GGO/BattleArray", fileName = "BattleArray")]
    public class GGOBattleArrayDef : ScriptableObject
    {
        public string arrayId;
        public string displayName;
        public string teamId;
        public int arrayNumber;
        public List<string> requiredPlayerIds = new List<string>();
        public List<BattleArrayCondition> conditions = new List<BattleArrayCondition>();
        public float duration = 8f;
        public float energyCost = 20f;
        public float cooldown = 6f;
        public string sourceStatus;
        [TextArea] public string description;
        [TextArea] public string effectDescription;
        public string visualColorHex = "#FFC66B";
        public string actionPattern;

        [Header("真实效果（非单一攻击百分比）")]
        public float passAccuracyBonus = 0f;
        public float passSpeedBonus = 0f;
        public float shotPowerBonus = 0f;
        public float shotAccuracyBonus = 0f;
        public float supportRunBonus = 0f;
        public float interceptionRadiusBonus = 0f;
        public float pressSpeedBonus = 0f;
        public float tackleSuccessBonus = 0f;
        public float tackleRangeBonus = 0f;
        public float keeperReactionBonus = 0f;
        public float opponentShotAccuracyPenalty = 0f;
        public float defenseCompactness = 0f;
        public float wingRunBonus = 0f;
        public float crossAccuracyBonus = 0f;
        public float energyRegenBonus = 0f;
    }
}
