using System;
using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    /// <summary>
    /// 原作球员战卡（ScriptableObject）。字段对应设定文档第七章：
    /// 身份、位置、代数、类型、控制者、个性、19 项基础属性、特殊属性、绝招/组合/人机合一、成长信息。
    /// 资料不足的球员保留字段并标注 verificationStatus，不编造原作绝招。
    /// </summary>
    [CreateAssetMenu(menuName = "GGO/Card", fileName = "Card")]
    public class GGOCard : ScriptableObject
    {
        [Header("身份")]
        public string playerId;
        public string displayName;
        public string englishName;
        public string teamId;
        public int jerseyNumber;
        public string position;          // CF / WF / DMF / CB / SW / GK
        public string generation;        // 第七代 / 第五代→6.2代 / 等
        public string playerType;        // 强攻型 / 攻守兼备 / 防守型
        public string controllerId;      // 高迅 / 简·奥尼 / 花王 / 肥宝 / 猫猫 / 艾姆
        public string personalityTitle;
        [TextArea] public string personalityDescription;
        public string modelKey;
        public string animationSet;
        public string boxId;
        public string originalTeamId;
        public string originalTeamName;
        public string joinedTeamId;
        public string originalJerseyNumber;
        public string worldCupJerseyNumber;
        public string jerseyNumberText;
        public string numberStatus;
        public string aiArchetype;
        public bool isLateJoin;
        public string confidenceNote;
        public bool isCore;              // 赤足队六名核心
        public bool isReserve;           // 后期加入/资料不足，保留扩展
        public string verificationStatus; // 原作明确 / 数值为工程换算待核实 / 资料不足待核实
        [TextArea] public string sourceNote;

        [Header("19 项基础属性（0–100）")]
        public float speed;
        public float acceleration;
        public float strength;
        public float agility;
        public float ballControl;
        public float dribbling;
        public float shooting;
        public float shotAccuracy;
        public float passing;
        public float passAccuracy;
        public float defense;
        public float tackling;
        public float interception;
        public float jumping;
        public float reaction;
        public float goalkeeping;
        public float stamina;
        public float recovery;
        public float tacticalAwareness;

        [Header("特殊属性（不能由普通能力替代）")]
        public List<SpecialAttribute> specialAttributes = new List<SpecialAttribute>();

        [Header("技能引用")]
        public List<string> skillIds = new List<string>();
        public List<string> comboSkillIds = new List<string>();
        public List<string> humanMachineSkillIds = new List<string>();
        public List<string> pendingSkillNotes = new List<string>(); // 资料不足/待核实技能，不冒充已实现原作绝招

        [Header("成长（战卡记录）")]
        public GrowthData growth = new GrowthData();
        public List<SkillGrowthData> skillGrowth = new List<SkillGrowthData>();
        public List<MatchHistoryEntry> matchHistory = new List<MatchHistoryEntry>();

        public string NumberLabel => !string.IsNullOrEmpty(jerseyNumberText) ? jerseyNumberText : jerseyNumber.ToString();

        public float GetAttribute(string key)
        {
            switch (key)
            {
                case "speed": return speed;
                case "acceleration": return acceleration;
                case "strength": return strength;
                case "agility": return agility;
                case "ballControl": return ballControl;
                case "dribbling": return dribbling;
                case "shooting": return shooting;
                case "shotAccuracy": return shotAccuracy;
                case "passing": return passing;
                case "passAccuracy": return passAccuracy;
                case "defense": return defense;
                case "tackling": return tackling;
                case "interception": return interception;
                case "jumping": return jumping;
                case "reaction": return reaction;
                case "goalkeeping": return goalkeeping;
                case "stamina": return stamina;
                case "recovery": return recovery;
                case "tacticalAwareness": return tacticalAwareness;
                default: return 50f;
            }
        }

        public float GetSpecial(string key, float fallback = 0f)
        {
            for (int i = 0; i < specialAttributes.Count; i++)
                if (specialAttributes[i].key == key) return specialAttributes[i].value;
            return fallback;
        }
    }

    [Serializable]
    public class SpecialAttribute
    {
        public string key;
        public string label;
        public float value;
        public string note;
    }

    [Serializable]
    public class GrowthData
    {
        public int level = 1;
        public float xp = 0f;
        public float xpToNext = 100f;
        public float growthRate = 1f;
        public float potential = 0f;
        public List<GrowthRecord> log = new List<GrowthRecord>();
    }

    [Serializable]
    public class GrowthRecord
    {
        public string matchId;
        public string timestamp;
        public string note;
        public float xpGained;
        public int levelAfter;
    }

    [Serializable]
    public class SkillGrowthData
    {
        public string skillId;
        public string skillName;
        public int level = 1;
        public int uses;
        public float xp;
    }

    [Serializable]
    public class MatchHistoryEntry
    {
        public string matchId;
        public string timestamp;
        public string opponent;
        public int scoreFor;
        public int scoreAgainst;
        public int goals;
        public float rating;
        public float xpGained;
        public string note;
    }
}
