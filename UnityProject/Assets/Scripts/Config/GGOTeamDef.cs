using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    [CreateAssetMenu(menuName = "GGO/Team", fileName = "Team")]
    public class GGOTeamDef : ScriptableObject
    {
        public string teamId;
        public string displayName;
        public string shortName;
        public string englishName;
        public string colorHex = "#E23B2E";
        public string secondaryColorHex = "#FFD166";
        public string description;
        public string teamLogoText = "G";
        public string coachId = "gao_xun";
        public string playStyle = "平衡型";
        public string unlockCondition = "默认解锁";
        public string sourceStatus = "原作明确";
        public bool isUnlocked = true;
        public List<string> formationIds = new List<string>();
        public List<string> tacticIds = new List<string>();
        public List<string> skillIds = new List<string>();
        public List<string> comboSkillIds = new List<string>();
        // 球队 AI 风格参数（游戏设计建议，非官方数值；与球员个性叠加，不覆盖球员个性）
        public float attackAggression = 1f, defenseAggression = 1f, passingPreference = 1f, shootingPreference = 1f;
        public float dribblePreference = 1f, pressingPreference = 1f, formationDiscipline = 1f, counterAttackPreference = 1f;
        public bool isOpponent;
        public List<string> playerIds = new List<string>();
        public string defaultFormationId;
        public List<string> battleArrayIds = new List<string>();
    }
}
