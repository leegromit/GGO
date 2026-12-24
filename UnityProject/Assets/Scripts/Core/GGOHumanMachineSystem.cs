using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    /// <summary>
    /// 人机合一独立机制：领队与球员的配合状态（同步率）、斗志、比赛压力、释放条件与消耗。
    /// 不是普通技能按钮：只有当前领队与对应球员兼容、同步率达到阈值、满足逆境/关键条件时才可触发。
    /// </summary>
    public class GGOHumanMachineSystem
    {
        readonly GGOConfigDatabase db;
        public string ActiveLeaderId { get; private set; }
        readonly Dictionary<string, float> sync = new Dictionary<string, float>();
        public float Pressure { get; private set; }
        public float Morale { get; private set; }
        public float Confidence { get; private set; } = 50f;
        public bool ConfidenceMechanic => Leader != null && Leader.confidenceMechanic;
        public float ConfidenceRatio => M.Clamp01(Confidence / 100f);
        public float SyncGainMultiplier = 1f;

        public GGOHumanMachineSystem(GGOConfigDatabase db, string leaderId)
        {
            this.db = db;
            ActiveLeaderId = leaderId;
            var leader = db.Leader(leaderId);
            if (leader != null)
            {
                foreach (var pid in leader.compatiblePlayerIds) sync[pid] = 25f;
                if (leader.confidenceMechanic) Confidence = leader.confidenceBase;
            }
        }

        public GGOLeaderDef Leader => db.Leader(ActiveLeaderId);

        public float GetSync(string playerId) => sync.TryGetValue(playerId, out var v) ? v : 0f;
        public bool IsCompatible(string playerId) => sync.ContainsKey(playerId);
        public void DebugSetSync(string playerId, float value) { if (sync.ContainsKey(playerId)) sync[playerId] = value; }
        public void AddConfidence(float amount)
        {
            if (!ConfidenceMechanic) return;
            Confidence = M.Clamp(Confidence + amount * (Leader != null ? Leader.confidenceGain : 1f), 0f, Leader != null ? Leader.confidenceMax : 100f);
        }
        public void DebugSetConfidence(float value) { if (ConfidenceMechanic) Confidence = M.Clamp(value, 0f, 100f); }

        public void AddSync(string playerId, float amount)
        {
            if (string.IsNullOrEmpty(playerId)) return; // 全队指令无指定球员（targetId == null）时不更新同步率
            if (!sync.ContainsKey(playerId)) return;
            float gain = amount * (Leader != null ? Leader.syncGain / 0.15f : 1f) * SyncGainMultiplier;
            sync[playerId] = M.Clamp(sync[playerId] + gain, 0f, 100f);
        }

        public bool SpendSync(string playerId, float amount)
        {
            if (!sync.ContainsKey(playerId) || sync[playerId] + 1e-4f < amount) return false;
            sync[playerId] = Mathf.Max(0f, sync[playerId] - amount);
            return true;
        }

        public void Update(GGOMatchEngine engine, float dt)
        {
            var me = engine.UserTeam;
            var opp = engine.OpponentTeam;
            float diff = me.score - opp.score;
            float remaining = engine.HalfRemainingSeconds;
            float totalHalf = engine.Config.halfSeconds;
            float late = 1f - M.Clamp01(remaining / Mathf.Max(1f, totalHalf));
            // 压力：落后、时间紧迫、比分接近都会提高；领先时降低
            float targetPressure = M.Clamp(30f + (-diff) * 18f + late * 25f + (Mathf.Abs(diff) <= 1 ? 10f : 0f), 0f, 100f);
            Pressure = M.Damp(Pressure, targetPressure, 0.6f, dt);
            // 斗志：基础 50 + 压力/逆境 + 高迅与潜龙配合
            float moraleTarget = M.Clamp(50f + Pressure * 0.35f + (diff < 0 ? 15f : 0f), 0f, 100f);
            Morale = M.Damp(Morale, moraleTarget, 0.5f, dt);
            // 同步率：兼容球员在场时缓慢增长；落后/关键阶段增长更快；不在场不增长
            if (Leader != null)
            {
                if (Leader.confidenceMechanic)
                {
                    // 杨聪信心：随比赛结果/战盾表现缓慢回归，事件驱动的大幅变化由 AddConfidence 提供
                    float target = M.Clamp(50f + (me.score - opp.score) * 6f + (me.saves - opp.saves) * 1.5f, 0f, 100f);
                    Confidence = M.Damp(Confidence, target, 0.08f, dt);
                }
                foreach (var pid in Leader.compatiblePlayerIds)
                {
                    if (!sync.ContainsKey(pid)) sync[pid] = 0f;
                    var p = engine.FindPlayer(pid);
                    if (p != null && p.isOnField && p.team == 0)
                    {
                        float rate = 2.4f + (diff < 0 ? 1.0f : 0f) + late * 0.5f;
                        sync[pid] = M.Clamp(sync[pid] + rate * dt * (Leader.syncGain / 0.15f), 0f, 100f);
                    }
                }
            }
        }

        public bool LeaderMatches(GGOSkillDef skill)
        {
            if (skill == null) return false;
            if (!string.IsNullOrEmpty(skill.requiredLeaderId) && skill.requiredLeaderId == ActiveLeaderId) return true;
            if (skill.requiredLeaderIds != null && skill.requiredLeaderIds.Contains(ActiveLeaderId)) return true;
            return string.IsNullOrEmpty(skill.requiredLeaderId) && (skill.requiredLeaderIds == null || skill.requiredLeaderIds.Count == 0);
        }

        public bool ComebackConditionMet(GGOMatchEngine engine)
        {
            var me = engine.UserTeam;
            var opp = engine.OpponentTeam;
            bool trailing = me.score < opp.score;
            bool late = engine.HalfRemainingSeconds <= engine.Config.halfSeconds * 0.34f;
            bool highPressure = Pressure >= 55f;
            return trailing || late || highPressure;
        }

        public string CheckHumanMachine(GGOMatchEngine engine, GGOPlayerRuntime player, GGOSkillDef skill)
        {
            if (skill == null) return "技能不存在";
            if (skill.skillType == GGOSkillType.Combo && skill.syncCost > 0f)
            {
                if (!LeaderMatches(skill)) return $"需要领队「{LeaderNameFor(skill)}」在场指挥";
                bool anyCompatible = false; float bestSync = 0f;
                foreach (var pid in skill.comboParticipants)
                {
                    if (IsCompatible(pid)) { anyCompatible = true; bestSync = Mathf.Max(bestSync, GetSync(pid)); }
                }
                if (!anyCompatible) return $"需要领队与组合参与者（{string.Join("、", skill.comboParticipants)}）的兼容配合关系";
                if (bestSync + 1e-3f < skill.syncCost) return $"人机同步率不足（{bestSync:0}/{skill.syncCost:0}）";
                if (skill.comebackOnly && !ComebackConditionMet(engine)) return "需在落后、关键进攻或高强度对抗阶段触发";
                return null;
            }
            if (!LeaderMatches(skill)) return $"需要领队「{LeaderNameFor(skill)}」在场指挥";
            if (!IsCompatible(player.Id)) return $"{player.Name} 与当前领队 {Leader?.displayName} 没有兼容配合关系";
            if (GetSync(player.Id) + 1e-3f < skill.syncCost) return $"同步率不足（{GetSync(player.Id):0}/{skill.syncCost:0}）";
            if (skill.comebackOnly && !ComebackConditionMet(engine)) return "需在落后、关键进攻或高强度对抗阶段触发";
            return null;
        }

        string LeaderNameFor(GGOSkillDef skill)
        {
            if (!string.IsNullOrEmpty(skill.requiredLeaderId)) { var l = db.Leader(skill.requiredLeaderId); return l != null ? l.displayName : skill.requiredLeaderId; }
            if (skill.requiredLeaderIds != null && skill.requiredLeaderIds.Count > 0)
            {
                var names = new List<string>();
                foreach (var id in skill.requiredLeaderIds) { var l = db.Leader(id); names.Add(l != null ? l.displayName : id); }
                return string.Join("/", names);
            }
            return "任意";
        }
    }
}
