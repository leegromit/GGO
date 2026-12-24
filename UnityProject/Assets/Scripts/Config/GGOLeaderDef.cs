using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    /// <summary>领队配置：指挥风格影响耳机指令与球员 AI；兼容球员决定人机合一同步率。</summary>
    [CreateAssetMenu(menuName = "GGO/Leader", fileName = "Leader")]
    public class GGOLeaderDef : ScriptableObject
    {
        public string leaderId;
        public string displayName;
        public string title;
        public string style;
        [TextArea] public string description;
        public string colorHex = "#FFC66B";
        public float shotBias = 0f;
        public float passBias = 0f;
        public float dribbleBias = 0f;
        public float pressBias = 0f;
        public float defenseBias = 0f;
        public float speedBias = 0f;
        public float riskBias = 0f;
        public float comebackBias = 0f;
        public float discipline = 0f;
        public float syncGain = 0.15f;
        public bool confidenceMechanic = false;
        public float confidenceBase = 50f;
        public float confidenceGain = 1f;
        public float confidenceMax = 100f;
        public string confidenceNote;
        public List<string> compatiblePlayerIds = new List<string>();
        public List<string> humanMachineSkillIds = new List<string>();
    }
}
