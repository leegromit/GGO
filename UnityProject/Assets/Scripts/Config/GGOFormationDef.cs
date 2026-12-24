using System;
using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    [Serializable]
    public class GGOFormationSlot
    {
        public string key;
        public string label;
        public string role;   // GK / CB / DMF / WF / CF / DF / SW
        public float x;       // 归一化进攻坐标 0 本方门线 → 1 对方门线
        public float z;       // -1..1，负值为该队视角左路
        public string duty;   // keeper / defend / anchor / support / striker
        public string side;   // L / R / C
    }

    [CreateAssetMenu(menuName = "GGO/Formation", fileName = "Formation")]
    public class GGOFormationDef : ScriptableObject
    {
        public string formationId;
        public string teamId = "chizu";
        public string category = "balanced";
        public string sourceStatus = "原作明确";
        public string displayName;
        public string shape;
        public string style;
        [TextArea] public string description;
        public List<GGOFormationSlot> slots = new List<GGOFormationSlot>();
    }
}
