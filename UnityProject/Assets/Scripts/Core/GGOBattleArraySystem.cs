using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    /// <summary>
    /// 战阵系统：根据球员站位、相互距离、球所在区域、球权与配合条件自动触发。
    /// 每个战阵有不同的空间结构、行动模式与真实效果参数（传球/射门/拦截/抢断/门将/边路等），不是简单攻击百分比。
    /// </summary>
    public class GGOBattleArraySystem
    {
        readonly GGOConfigDatabase db;
        public GGOBattleArraySystem(GGOConfigDatabase db) { this.db = db; }

        public bool EvaluateCondition(GGOMatchEngine engine, int teamIndex, BattleArrayCondition c)
        {
            var team = engine.Teams[teamIndex];
            switch (c.type)
            {
                case BattleArrayConditionType.PlayerInZone:
                {
                    var p = engine.FindPlayer(c.playerId);
                    if (p == null || !p.isOnField || p.team != teamIndex) return false;
                    var rel = engine.ToAttackFrame(teamIndex, p.pos);
                    return rel.x >= c.minX && rel.x <= c.maxX && rel.z >= c.minZ && rel.z <= c.maxZ;
                }
                case BattleArrayConditionType.PairDistance:
                {
                    var a = engine.FindPlayer(c.playerId); var b = engine.FindPlayer(c.otherPlayerId);
                    if (a == null || b == null || !a.isOnField || !b.isOnField || a.team != teamIndex || b.team != teamIndex) return false;
                    float d = V2.Dist(a.pos, b.pos);
                    float scale = engine.Arena.ArrayDistanceScale;
                    return d >= c.minDistance * scale && d <= c.maxDistance * scale;
                }
                case BattleArrayConditionType.LineAlignment:
                {
                    if (c.playerIds == null || c.playerIds.Count == 0) return false;
                    float minZ = float.MaxValue, maxZ = float.MinValue, sumX = 0f;
                    foreach (var id in c.playerIds)
                    {
                        var p = engine.FindPlayer(id);
                        if (p == null || !p.isOnField || p.team != teamIndex) return false;
                        var rel = engine.ToAttackFrame(teamIndex, p.pos);
                        minZ = Mathf.Min(minZ, rel.z); maxZ = Mathf.Max(maxZ, rel.z); sumX += rel.x;
                    }
                    float avgX = sumX / c.playerIds.Count;
                    return (maxZ - minZ) <= c.tolerance && avgX >= c.minX && avgX <= c.maxX;
                }
                case BattleArrayConditionType.BallInZone:
                {
                    var rel = engine.ToAttackFrame(teamIndex, new V2(engine.Ball.pos.x, engine.Ball.pos.z));
                    return rel.x >= c.minX && rel.x <= c.maxX && rel.z >= c.minZ && rel.z <= c.maxZ;
                }
                case BattleArrayConditionType.TeamPossession:
                {
                    bool ours = engine.CarrierTeam == teamIndex;
                    return c.requirePossession ? ours : !ours;
                }
                case BattleArrayConditionType.PlayerNearOpponentCarrier:
                {
                    var p = engine.FindPlayer(c.playerId);
                    if (p == null || !p.isOnField || p.team != teamIndex) return false;
                    if (engine.CarrierId == null || engine.CarrierTeam == teamIndex) return false;
                    var carrier = engine.FindPlayer(engine.CarrierId);
                    if (carrier == null) return false;
                    return V2.Dist(p.pos, carrier.pos) <= c.maxDistance * engine.Arena.ArrayDistanceScale;
                }
                case BattleArrayConditionType.PlayerCountInZone:
                {
                    int count = 0;
                    foreach (var p in team.players)
                    {
                        if (!p.isOnField || p.IsKeeper) continue;
                        var rel = engine.ToAttackFrame(teamIndex, p.pos);
                        if (rel.x >= c.minX && rel.x <= c.maxX && rel.z >= c.minZ && rel.z <= c.maxZ) count++;
                    }
                    return count >= c.minCount;
                }
            }
            return false;
        }

        public bool CheckConditions(GGOMatchEngine engine, int teamIndex, GGOBattleArrayDef def, out string failedReason)
        {
            failedReason = null;
            if (def == null) { failedReason = "战阵不存在"; return false; }
            foreach (var id in def.requiredPlayerIds)
            {
                var p = engine.FindPlayer(id);
                if (p == null || !p.isOnField || p.team != teamIndex)
                {
                    var card = db.Card(id);
                    failedReason = $"需要 {card?.displayName ?? id} 在场";
                    return false;
                }
            }
            foreach (var c in def.conditions)
            {
                if (!EvaluateCondition(engine, teamIndex, c))
                {
                    failedReason = string.IsNullOrEmpty(c.note) ? DescribeCondition(c) : c.note;
                    return false;
                }
            }
            return true;
        }

        string DescribeCondition(BattleArrayCondition c)
        {
            switch (c.type)
            {
                case BattleArrayConditionType.PlayerInZone:
                {
                    var card = db.Card(c.playerId);
                    return $"{card?.displayName ?? c.playerId} 未进入指定区域";
                }
                case BattleArrayConditionType.PairDistance:
                {
                    var a = db.Card(c.playerId); var b = db.Card(c.otherPlayerId);
                    return $"{a?.displayName} 与 {b?.displayName} 距离不在 {c.minDistance:0.00}–{c.maxDistance:0.00}m";
                }
                case BattleArrayConditionType.LineAlignment: return "外场球员未形成横向一字站位";
                case BattleArrayConditionType.BallInZone: return "球不在指定区域";
                case BattleArrayConditionType.TeamPossession: return c.requirePossession ? "我方尚未控球" : "需在防守/非我方控球状态";
                case BattleArrayConditionType.PlayerNearOpponentCarrier: return "尚未贴近对方持球者";
                case BattleArrayConditionType.PlayerCountInZone: return $"指定区域人数不足 {c.minCount}";
            }
            return "条件未满足";
        }

        public void Update(GGOMatchEngine engine, float dt)
        {
            for (int ti = 0; ti < 2; ti++)
            {
                var team = engine.Teams[ti];
                if (team.def.battleArrayIds == null || team.def.battleArrayIds.Count == 0) continue;
                float now = engine.ClockMs;
                // 能量恢复
                team.arrayEnergy = M.Clamp(team.arrayEnergy + (3.2f + team.energyRegenBonus * 2.5f) * dt, 0f, 100f);
                // 已激活战阵：条件失效或到期则解除
                if (team.activeArray != null)
                {
                    bool expired = now >= team.activeArrayUntil;
                    bool broken = false;
                    if (!expired)
                    {
                        string why;
                        broken = !CheckConditions(engine, ti, team.activeArray, out why);
                    }
                    if (expired || broken)
                    {
                        var old = team.activeArray;
                        team.activeArray = null;
                        team.activeArrayUntil = 0f;
                        engine.Emit("arrayEnd", ti, null, $"战阵「{old.displayName}」解除：{(expired ? "持续时间结束" : "站位/配合条件不再满足")}");
                        engine.PushFeed($"{(ti == 0 ? "赤足队" : "柏亚斯队")} 战阵「{old.displayName}」解除", "info");
                    }
                    continue;
                }
                if (now < team.arrayCooldownUntil) continue;
                foreach (var aid in team.def.battleArrayIds)
                {
                    var def = db.BattleArray(aid);
                    if (def == null) continue;
                    if (team.arrayEnergy + 1e-3f < def.energyCost) continue;
                    string why;
                    if (!CheckConditions(engine, ti, def, out why)) continue;
                    // 触发！
                    team.activeArray = def;
                    team.activeArrayUntil = now + def.duration * 1000f;
                    team.arrayCooldownUntil = team.activeArrayUntil + def.cooldown * 1000f;
                    team.lastArrayId = def.arrayId;
                    team.arrayTriggers++;
                    team.arrayEnergy = Mathf.Max(0f, team.arrayEnergy - def.energyCost);
                    engine.Emit("arrayStart", ti, null, $"战阵「{def.displayName}」触发！{def.effectDescription}");
                    engine.PushFeed($"{team.def?.displayName} 战阵「{def.displayName}」触发：{def.effectDescription}", "good");
                    break;
                }
            }
        }

        public void AddEnergy(GGOMatchEngine engine, int teamIndex, float amount)
        {
            var team = engine.Teams[teamIndex];
            team.arrayEnergy = M.Clamp(team.arrayEnergy + amount, 0f, 100f);
        }
    }
}
