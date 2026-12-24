using System;
using System.Collections.Generic;

namespace GGO
{
    /// <summary>V0.5 阶段2：统一球队/球员数据校验（重复 ID、归属、引用、阵型、技能、领队、锁定状态）。</summary>
    public static class GGOTeamDataValidator
    {
        public static List<string> Validate(GGOConfigDatabase db)
        {
            var errors = new List<string>();
            if (db == null) { errors.Add("数据库为空"); return errors; }
            db.BuildIndex();
            var teamIds = new HashSet<string>(); var cardIds = new HashSet<string>(); var skillIds = new HashSet<string>(); var formationIds = new HashSet<string>(); var arrayIds = new HashSet<string>();
            foreach (var t in db.teams) { if (t == null) { errors.Add("teams 含空项"); continue; } if (string.IsNullOrEmpty(t.teamId)) errors.Add("球队缺少 teamId"); else if (!teamIds.Add(t.teamId)) errors.Add($"重复 teamId: {t.teamId}"); }
            foreach (var c in db.cards) { if (c == null) { errors.Add("cards 含空项"); continue; } if (string.IsNullOrEmpty(c.playerId)) errors.Add("球员缺少 playerId"); else if (!cardIds.Add(c.playerId)) errors.Add($"重复 playerId: {c.playerId}"); }
            foreach (var s in db.skills) { if (s == null) { errors.Add("skills 含空项"); continue; } if (string.IsNullOrEmpty(s.skillId)) errors.Add("技能缺少 skillId"); else if (!skillIds.Add(s.skillId)) errors.Add($"重复 skillId: {s.skillId}"); if (string.IsNullOrEmpty(s.sourceStatus)) errors.Add($"技能缺少来源状态: {s.skillId}"); if (s.parametersAreOfficial) errors.Add($"技能参数被错误标为官方: {s.skillId}"); }
            foreach (var f in db.formations) { if (f == null) { errors.Add("formations 含空项"); continue; } if (string.IsNullOrEmpty(f.formationId)) errors.Add("阵型缺少 formationId"); else if (!formationIds.Add(f.formationId)) errors.Add($"重复 formationId: {f.formationId}"); if (f.slots == null || f.slots.Count != 5 || !f.slots.Exists(x => x.duty == "keeper")) errors.Add($"阵型 {f.formationId} 必须 5 槽且含门将"); }
            foreach (var a in db.battleArrays) { if (a == null) { errors.Add("battleArrays 含空项"); continue; } if (string.IsNullOrEmpty(a.arrayId)) errors.Add("战阵缺少 arrayId"); else if (!arrayIds.Add(a.arrayId)) errors.Add($"重复 arrayId: {a.arrayId}"); }
            foreach (var t in db.teams)
            {
                if (t == null) continue;
                if (string.IsNullOrEmpty(t.displayName)) errors.Add($"球队 {t.teamId} 缺少 displayName");
                if (string.IsNullOrEmpty(t.sourceStatus)) errors.Add($"球队 {t.teamId} 缺少 sourceStatus");
                if (t.isUnlocked)
                {
                    if (t.playerIds == null || t.playerIds.Count < 5) errors.Add($"可玩球队 {t.teamId} 球员不足 5 人");
                    if (t.playerIds != null && !t.playerIds.Exists(id => db.Card(id) != null && db.Card(id).position == "GK")) errors.Add($"可玩球队 {t.teamId} 缺少门将");
                    if (string.IsNullOrEmpty(t.defaultFormationId) || db.Formation(t.defaultFormationId) == null) errors.Add($"可玩球队 {t.teamId} 默认阵型无效");
                    if (t.coachId != "pending" && db.Leader(t.coachId) == null) errors.Add($"球队 {t.teamId} 领队引用无效: {t.coachId}");
                }
                else if (t.playerIds != null && t.playerIds.Count > 0) errors.Add($"锁定球队 {t.teamId} 不应生成球员");
                if (t.playerIds != null) foreach (var id in t.playerIds) { var c = db.Card(id); if (c == null) errors.Add($"球队 {t.teamId} 引用不存在球员 {id}"); else if (c.teamId != t.teamId && c.originalTeamId != t.teamId && c.joinedTeamId != t.teamId) errors.Add($"球员 {id} 归属 {c.teamId} 与球队 {t.teamId} 不一致"); }
                if (t.formationIds != null) foreach (var id in t.formationIds) { var f = db.Formation(id); if (f == null) errors.Add($"球队 {t.teamId} 引用不存在阵型 {id}"); else if (!string.IsNullOrEmpty(f.teamId) && f.teamId != t.teamId) errors.Add($"阵型 {id} 归属 {f.teamId} 与球队 {t.teamId} 不一致"); }
                if (t.tacticIds != null) foreach (var id in t.tacticIds) if (!Enum.TryParse<GGOTacticId>(id, out _)) errors.Add($"球队 {t.teamId} 战术引用无效 {id}");
                if (t.skillIds != null) foreach (var id in t.skillIds) if (db.Skill(id) == null) errors.Add($"球队 {t.teamId} 技能引用无效 {id}");
                if (t.comboSkillIds != null) foreach (var id in t.comboSkillIds) if (db.Skill(id) == null) errors.Add($"球队 {t.teamId} 组合技能引用无效 {id}");
                if (t.battleArrayIds != null) foreach (var id in t.battleArrayIds) if (db.BattleArray(id) == null) errors.Add($"球队 {t.teamId} 战阵引用无效 {id}");
                if (t.playerIds != null)
                {
                    var numbers = new HashSet<string>();
                    foreach (var id in t.playerIds) { var c = db.Card(id); if (c == null) continue; if (!numbers.Add(c.NumberLabel)) errors.Add($"球队 {t.teamId} 号码重复: {c.NumberLabel}"); }
                }
            }
            foreach (var c in db.cards) { if (c == null) continue; if (string.IsNullOrEmpty(c.teamId) || db.Team(c.teamId) == null) errors.Add($"球员 {c.playerId} 球队归属无效: {c.teamId}"); if (c.skillIds != null) foreach (var id in c.skillIds) if (db.Skill(id) == null) errors.Add($"球员 {c.playerId} 技能引用无效 {id}"); if (c.comboSkillIds != null) foreach (var id in c.comboSkillIds) if (db.Skill(id) == null) errors.Add($"球员 {c.playerId} 组合技能引用无效 {id}"); }
            foreach (var s in db.skills) { if (s == null) continue; if (s.ownerPlayerIds != null) foreach (var id in s.ownerPlayerIds) if (db.Card(id) == null) errors.Add($"技能 {s.skillId} 归属球员不存在 {id}"); if (s.comboParticipants != null) foreach (var id in s.comboParticipants) if (db.Card(id) == null) errors.Add($"技能 {s.skillId} 组合参与者不存在 {id}"); }
            return errors;
        }
    }
}
