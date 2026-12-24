using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    /// <summary>运行时配置总库（Resources/GGOConfigDatabase.asset），由 Editor 生成器从原作设定文档建立。</summary>
    [CreateAssetMenu(menuName = "GGO/Config Database", fileName = "GGOConfigDatabase")]
    public class GGOConfigDatabase : ScriptableObject
    {
        public List<GGOCard> cards = new List<GGOCard>();
        public List<GGOSkillDef> skills = new List<GGOSkillDef>();
        public List<GGOLeaderDef> leaders = new List<GGOLeaderDef>();
        public List<GGOFormationDef> formations = new List<GGOFormationDef>();
        public List<GGOBattleArrayDef> battleArrays = new List<GGOBattleArrayDef>();
        public List<GGOTeamDef> teams = new List<GGOTeamDef>();

        private Dictionary<string, GGOCard> _cards;
        private Dictionary<string, GGOSkillDef> _skills;
        private Dictionary<string, GGOLeaderDef> _leaders;
        private Dictionary<string, GGOFormationDef> _formations;
        private Dictionary<string, GGOBattleArrayDef> _arrays;
        private Dictionary<string, GGOTeamDef> _teams;

        public void BuildIndex()
        {
            _cards = new Dictionary<string, GGOCard>();
            _skills = new Dictionary<string, GGOSkillDef>();
            _leaders = new Dictionary<string, GGOLeaderDef>();
            _formations = new Dictionary<string, GGOFormationDef>();
            _arrays = new Dictionary<string, GGOBattleArrayDef>();
            _teams = new Dictionary<string, GGOTeamDef>();
            foreach (var c in cards) if (c != null) _cards[c.playerId] = c;
            foreach (var s in skills) if (s != null) _skills[s.skillId] = s;
            foreach (var l in leaders) if (l != null) _leaders[l.leaderId] = l;
            foreach (var f in formations) if (f != null) _formations[f.formationId] = f;
            foreach (var a in battleArrays) if (a != null) _arrays[a.arrayId] = a;
            foreach (var t in teams) if (t != null) _teams[t.teamId] = t;
        }

        public GGOCard Card(string id) { Ensure(); return _cards.TryGetValue(id, out var v) ? v : null; }
        public GGOSkillDef Skill(string id) { Ensure(); return _skills.TryGetValue(id, out var v) ? v : null; }
        public GGOLeaderDef Leader(string id) { Ensure(); return _leaders.TryGetValue(id, out var v) ? v : null; }
        public GGOFormationDef Formation(string id) { Ensure(); return _formations.TryGetValue(id, out var v) ? v : null; }
        public GGOBattleArrayDef BattleArray(string id) { Ensure(); return _arrays.TryGetValue(id, out var v) ? v : null; }
        public GGOTeamDef Team(string id) { Ensure(); return _teams.TryGetValue(id, out var v) ? v : null; }

        private void Ensure()
        {
            if (_cards == null) BuildIndex();
        }
    }
}
