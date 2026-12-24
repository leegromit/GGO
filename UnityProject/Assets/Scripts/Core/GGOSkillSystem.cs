using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    /// <summary>
    /// 绝招/组合绝招/人机合一执行系统。所有技能来自 ScriptableObject 配置；
    /// 每个技能都产生真实比赛效果（球速/弧线/抬升/精度/门将压制/盘带/拦截/抢断/扑救/封阻），不是纯动画。
    /// 组合技必须校验全部参与者同时在场并靠近；人机合一必须校验领队、同步率与逆境条件。
    /// </summary>
    public class GGOSkillSystem
    {
        readonly GGOConfigDatabase db;
        // V0.7.26：按球员缓存可用绝招列表（db 不可变；调用方只读/遍历，不修改返回列表），避免 AI 与 UI 每帧重复 new List/AddRange 造成托管分配
        readonly Dictionary<string, List<GGOSkillDef>> skillCache = new Dictionary<string, List<GGOSkillDef>>();
        readonly Dictionary<string, List<GGOSkillDef>> skillCachePending = new Dictionary<string, List<GGOSkillDef>>();
        public GGOSkillSystem(GGOConfigDatabase db) { this.db = db; }

        public List<GGOSkillDef> SkillsForPlayer(string playerId, bool includePending = false)
        {
            var cache = includePending ? skillCachePending : skillCache;
            if (playerId != null && cache.TryGetValue(playerId, out var cached)) return cached;
            var list = new List<GGOSkillDef>();
            var card = db.Card(playerId);
            if (card == null) { if (playerId != null) cache[playerId] = list; return list; }
            var ids = new List<string>();
            ids.AddRange(card.skillIds); ids.AddRange(card.comboSkillIds); ids.AddRange(card.humanMachineSkillIds);
            foreach (var id in ids)
            {
                var s = db.Skill(id);
                if (s == null || list.Contains(s)) continue;
                if (!includePending && s.implementationStatus != GGOSkillStatus.Implemented) continue;
                list.Add(s);
            }
            if (playerId != null) cache[playerId] = list;
            return list;
        }

        public string CheckEligibility(GGOMatchEngine engine, GGOPlayerRuntime player, GGOSkillDef skill)
        {
            if (player == null || skill == null) return "技能或球员不存在";
            if (!player.isOnField) return "球员不在场上";
            if (skill.implementationStatus == GGOSkillStatus.DocumentedPending) return "资料已登记，待后续阶段实现/核实";
            bool owner = skill.ownerPlayerIds.Contains(player.Id) || (skill.comboParticipants != null && skill.comboParticipants.Contains(player.Id));
            if (!owner) return $"{player.Name} 未配置绝招「{skill.skillName}」";
            if (engine.Stage != GGOStage.Playing || engine.PauseReason != null) return "死球或停表期间不能释放";
            if (player.actionLock > 0.02f) return "动作硬直中";
            if (player.skillCooldown > 0.01f) return $"冷却中（剩余 {player.skillCooldown:0.0} 秒）";
            if (player.energy + 0.01f < skill.energyCost) return $"能量不足（{player.energy:0}/{skill.energyCost:0}）";
            if (skill.effectKind == GGOSkillEffectKind.Keeper && player.blindUntil > engine.ClockMs) return $"失明恢复中（剩余 {(player.blindUntil - engine.ClockMs) / 1000f:0.0} 秒）";
            if (skill.skillType == GGOSkillType.HumanMachine)
            {
                var hm = engine.HumanMachine.CheckHumanMachine(engine, player, skill);
                if (hm != null) return hm;
            }
            // 组合技：全部参与者必须同时在场、同队、靠近主球员或球，且各自能量/冷却满足
            if (skill.skillType == GGOSkillType.Combo)
            {
                var missing = new List<string>();
                var far = new List<string>();
                var tired = new List<string>();
                foreach (var pid in skill.comboParticipants)
                {
                    var p = engine.FindPlayer(pid);
                    if (p == null || !p.isOnField || p.team != player.team) { var c = db.Card(pid); missing.Add(c?.displayName ?? pid); continue; }
                    float d = V2.Dist(p.pos, player.pos);
                    float dBall = V2.Dist(p.pos, new V2(engine.Ball.pos.x, engine.Ball.pos.z));
                    float comboRange = skill.comboRange * engine.Arena.SkillComboRangeScale;
                    if (d > comboRange && dBall > comboRange) far.Add(p.Name);
                    if (p.energy + 0.01f < skill.energyCost || p.skillCooldown > 0.01f) tired.Add(p.Name);
                }
                if (missing.Count > 0) return $"组合绝招需要 {string.Join("、", missing)} 同时在场";
                if (far.Count > 0) return $"组合绝招需要参与者靠近（{string.Join("、", far)} 距离过远）";
                if (tired.Count > 0) return $"组合绝招参与者能量不足或冷却中（{string.Join("、", tired)}）";
            }
            var rel = engine.ToAttackFrame(player.team, player.pos);
            float goalX = engine.AttackDir(player.team) * engine.Arena.GoalLineX;
            float distGoal = Mathf.Sqrt((goalX - player.pos.x) * (goalX - player.pos.x) + player.pos.z * player.pos.z);
            switch (skill.effectKind)
            {
                case GGOSkillEffectKind.Shot:
                case GGOSkillEffectKind.ComboShot:
                {
                    bool hasBall = player.HasBall;
                    if (!hasBall && skill.skillType == GGOSkillType.Combo)
                    {
                        foreach (var pid in skill.comboParticipants) { var p = engine.FindPlayer(pid); if (p != null && p.HasBall) { hasBall = true; break; } }
                    }
                    if (!hasBall) return "必须先取得并控制住球权";
                    if (rel.x < skill.minAttackX) return "尚未进入前场有效射程";
                    float maxRange = skill.maxRange * engine.Arena.SkillMaxRangeScale;
                    if (distGoal > maxRange) return $"距离球门过远（{distGoal:0.00}m，射程 {maxRange:0.00}m）";
                    if (skill.maxAngle < 89f && rel.x < 0.82f)
                    {
                        float angle = Mathf.Atan2(Mathf.Abs(player.pos.z), Mathf.Max(0.01f, goalX - player.pos.x)) * Mathf.Rad2Deg;
                        if (angle > skill.maxAngle) return $"射门角度不足（{angle:0}°，需要 ≤{skill.maxAngle:0}° 或接近底线）";
                    }
                    break;
                }
                case GGOSkillEffectKind.Pass:
                    if (!player.HasBall) return "必须先取得并控制住球权";
                    break;
                case GGOSkillEffectKind.Dribble:
                case GGOSkillEffectKind.ComboDribble:
                {
                    bool hasBall = player.HasBall;
                    if (!hasBall && skill.skillType == GGOSkillType.Combo)
                    {
                        foreach (var pid in skill.comboParticipants) { var p = engine.FindPlayer(pid); if (p != null && p.HasBall) { hasBall = true; break; } }
                    }
                    if (!hasBall) return "必须先取得并控制住球权";
                    break;
                }
                case GGOSkillEffectKind.Defense:
                case GGOSkillEffectKind.ComboTackle:
                    break;
                case GGOSkillEffectKind.Keeper:
                    if (!player.IsKeeper) return "只有守门员可以释放守门绝招";
                    if (skill.coverageRadius > 0.01f)
                    {
                        bool incomingShot = engine.ActiveShot != null && engine.ActiveShot.team != player.team;
                        float bspeed = Mathf.Sqrt(engine.Ball.vel.x * engine.Ball.vel.x + engine.Ball.vel.z * engine.Ball.vel.z);
                        bool highSpeedIncoming = bspeed > 1.0f && engine.Ball.vel.x * engine.AttackDir(player.team) < -0.8f;
                        if (!incomingShot && !highSpeedIncoming) return "需在对方射门或高速来球时释放";
                    }
                    break;
                case GGOSkillEffectKind.Block:
                    break;
            }
            return null;
        }

        public GGOCommandResult Activate(GGOMatchEngine engine, GGOPlayerRuntime player, GGOSkillDef skill)
        {
            var res = new GGOCommandResult();
            string why = CheckEligibility(engine, player, skill);
            if (why != null) { res.ok = false; res.reason = why; engine.PushFeed($"无法释放「{skill.skillName}」：{why}", "warn"); engine.Emit("skillRejected", player.team, player.Id, why, skill.skillId); return res; }
            float now = engine.ClockMs;
            var participants = new List<GGOPlayerRuntime> { player };
            if (skill.skillType == GGOSkillType.Combo)
            {
                foreach (var pid in skill.comboParticipants)
                {
                    var p = engine.FindPlayer(pid);
                    if (p != null && p != player && p.isOnField) participants.Add(p);
                }
            }
            // 消耗：主球员与组合参与者各自扣能量/冷却/计使用次数
            foreach (var p in participants)
            {
                p.energy = Mathf.Max(0f, p.energy - skill.energyCost);
                p.skillCooldown = skill.cooldown;
                // V0.6 阶段4 熟练度：等级越高冷却略短（每级 -1.5%，最低 0.7 倍）
                float prof = GGOProficiency.Bonus(p.card, skill.skillId);
                if (prof > 0f) p.skillCooldown = skill.cooldown * Mathf.Clamp(1f - prof * 0.375f, 0.7f, 1f);
                p.stats.skillUses++;
                if (skill.skillType == GGOSkillType.Combo) p.stats.comboUses++;
                if (skill.skillType == GGOSkillType.HumanMachine) p.stats.humanMachineUses++;
                p.activeSkillName = skill.skillName;
                p.activeSkillUntil = now + Mathf.Max(skill.duration, 0.8f) * 1000f;
            }
            var team = engine.Teams[player.team];
            team.skillUses++;
            if (skill.skillType == GGOSkillType.Combo) team.comboUses++;
            if (skill.skillType == GGOSkillType.HumanMachine) team.humanMachineUses++;
            float syncAtCast = engine.HumanMachine.GetSync(player.Id);
            if (skill.skillType == GGOSkillType.Combo)
            {
                foreach (var p in participants) if (engine.HumanMachine.IsCompatible(p.Id)) syncAtCast = Mathf.Max(syncAtCast, engine.HumanMachine.GetSync(p.Id));
            }
            if (skill.skillType == GGOSkillType.HumanMachine)
            {
                engine.HumanMachine.SpendSync(player.Id, skill.syncCost);
                engine.HumanMachine.AddSync(player.Id, 6f);
            }
            else if (skill.skillType == GGOSkillType.Combo && skill.syncCost > 0f)
            {
                foreach (var p in participants)
                {
                    if (engine.HumanMachine.IsCompatible(p.Id) && engine.HumanMachine.GetSync(p.Id) + 1e-3f >= skill.syncCost)
                    {
                        engine.HumanMachine.SpendSync(p.Id, skill.syncCost);
                        engine.HumanMachine.AddSync(p.Id, 6f);
                        break;
                    }
                }
            }
            engine.Emit("skillCast", player.team, player.Id, $"「{skill.skillName}」发动！", skill.skillId, true);
            // V0.7.5：复制术/复刻术先读取“上一次对手真实释放”的记录，再决定是否把它更新为本次施放。
            if (skill.learnsOpponentSkill) LearnFromOpponent(engine, player, skill);
            else engine.LastObservedCast = new GGOObservedSkillCast { skillId = skill.skillId, playerId = player.Id, team = player.team, clockMs = now };
            engine.PushFeed($"{player.Name} 释放「{skill.skillName}」：{skill.description}", "good");
            // 真实效果
            switch (skill.effectKind)
            {
                case GGOSkillEffectKind.Shot:
                case GGOSkillEffectKind.ComboShot:
                    if (skill.windup > 0f)
                    {
                        player.pendingSkillId = skill.skillId; player.pendingSkillAt = now + skill.windup * 1000f;
                        foreach (var p in participants) p.actionLock = Mathf.Max(p.actionLock, skill.windup);
                        engine.PushFeed($"{player.Name} 开始蓄力「{skill.skillName}」（前摇 {skill.windup:0.00}s）", "info");
                    }
                    else engine.ExecuteSkillShot(player, skill, participants);
                    break;
                case GGOSkillEffectKind.Pass:
                    player.passBoostUntil = now + skill.duration * 1000f;
                    player.passSpeedBonus = skill.passSpeedBonus + GGOProficiency.Bonus(player.card, skill.skillId) * 0.4f;
                    player.passAccuracyBonus = skill.passAccuracyBonus + GGOProficiency.PassAccuracyBonus(player.card, skill.skillId);
                    // V0.7.4 狙击轨迹：判断最佳射门角度，为队友标记进攻路线并短时提高队友射门精度（真实进入 ExecuteShot 误差项）。
                    if (skill.sniperTrajectory)
                    {
                        float until = now + Mathf.Max(0.5f, skill.sniperRouteSeconds) * 1000f; int assisted = 0;
                        foreach (var m in engine.Teams[player.team].players)
                        {
                            if (!m.isOnField || m.Id == player.Id) continue;
                            m.sniperAccuracyUntil = until; m.sniperAccuracyBonus = Mathf.Max(m.sniperAccuracyUntil > now && m.sniperAccuracyBonus > 0f ? m.sniperAccuracyBonus : 0f, skill.sniperAccuracyBonus); assisted++;
                        }
                        engine.Emit("sniperTrajectory", player.team, player.Id, $"狙击轨迹：为 {assisted} 名队友规划进攻路线与最佳射门角度（射门精度 +{skill.sniperAccuracyBonus:0}）", skill.skillId, true);
                        engine.PushFeed($"{player.Name} 释放「{skill.skillName}」：狙击轨迹已为队友标出最佳进攻路线与射门角度。", "good");
                    }
                    if (player.HasBall) engine.ExecutePass(player, true, skill);
                    break;
                case GGOSkillEffectKind.Dribble:
                case GGOSkillEffectKind.ComboDribble:
                    if (skill.successRate < 0.999f)
                    {
                        float chance = Mathf.Min(0.98f, skill.successRate + GGOProficiency.DribbleChanceBonus(player.card, skill.skillId));
                        if (player.vel.Length > player.maxSpeed * 0.8f) chance -= skill.speedPenalty;
                        if (player.stamina < 35f) chance -= skill.fatiguePenalty;
                        int nearby = 0; foreach (var o in engine.Teams[1 - player.team].players) if (o.isOnField && V2.Dist(o.pos, player.pos) < 0.22f) nearby++;
                        if (nearby >= 2) chance -= skill.crowdPenalty * (nearby - 1);
                        if (engine.Rng.Next() > M.Clamp(chance, 0.05f, 0.98f))
                        {
                            player.actionLock = Mathf.Max(player.actionLock, 0.25f);
                            engine.Emit("skillFail", player.team, player.Id, $"「{skill.skillName}」动作失误", skill.skillId, true);
                            engine.PushFeed($"{player.Name} 的「{skill.skillName}」动作失误（高速/体能/包夹影响）", "warn");
                            res.ok = false; res.reason = "动作失误（高速移动/体能不足/多人包夹影响成功率）"; return res;
                        }
                    }
                    foreach (var p in participants)
                    {
                        p.activeDribble = skill; p.dribbleUntil = now + (skill.windup + skill.duration) * 1000f;
                        engine.Teams[player.team].dribbleActions++;
                        p.actionLock = Mathf.Max(p.actionLock, skill.windup);
                        p.speedBoostUntil = p.dribbleUntil; p.speedBoostMult = Mathf.Max(p.speedBoostMult, skill.dribbleSpeedMultiplier);
                        p.tackleResistance = Mathf.Max(p.tackleResistance, skill.tackleResistance);
                        p.controlRadiusBonus = Mathf.Max(p.controlRadiusBonus, skill.controlRadiusBonus * engine.Arena.SkillControlRadiusScale);
                        p.orbitRadius = Mathf.Max(p.orbitRadius, skill.orbitRadius * engine.Arena.SkillOrbitScale);
                        p.omnidirectional = p.omnidirectional || skill.omnidirectional;
                        if (skill.feintInvulnerable > 0f) p.feintUntil = now + (skill.windup + skill.feintInvulnerable) * 1000f;
                        p.rotationAngle = 0f;
                    }
                    // V0.7.4 极地急转：带球高速移动中，向防守空当一侧瞬间变向 sharpCutDegrees（真实改变速度矢量）。
                    if (skill.sharpCutDegrees > 0f && engine.CarrierId == player.Id)
                    {
                        V2 v0 = player.vel; float sp0 = v0.Length;
                        V2 dir0 = sp0 > 1e-3f ? v0.Normalized : M.DirFromAngle(player.heading);
                        float cutAngle = skill.sharpCutDegrees * (sp0 >= player.maxSpeed * 0.25f ? 1f : 0.5f) * Mathf.Deg2Rad;
                        V2 candA = new V2(dir0.x * Mathf.Cos(cutAngle) - dir0.z * Mathf.Sin(cutAngle), dir0.x * Mathf.Sin(cutAngle) + dir0.z * Mathf.Cos(cutAngle));
                        V2 candB = new V2(dir0.x * Mathf.Cos(cutAngle) + dir0.z * Mathf.Sin(cutAngle), -dir0.x * Mathf.Sin(cutAngle) + dir0.z * Mathf.Cos(cutAngle));
                        float openA = 99f, openB = 99f;
                        foreach (var o in engine.Teams[1 - player.team].players)
                        {
                            if (!o.isOnField) continue;
                            openA = Mathf.Min(openA, V2.Dist(player.pos + candA * 0.35f, o.pos));
                            openB = Mathf.Min(openB, V2.Dist(player.pos + candB * 0.35f, o.pos));
                        }
                        V2 chosen = openA >= openB ? candA : candB;
                        float keepSpeed = Mathf.Max(sp0, player.maxSpeed * 0.55f) * Mathf.Clamp(player.maxSpeed * 1.25f / Mathf.Max(0.1f, player.maxSpeed), 1f, 1.25f);
                        player.vel = chosen * Mathf.Min(keepSpeed, player.maxSpeed * 1.25f);
                        engine.Emit("rapidTurn", player.team, player.Id, $"{player.Name} 极地急转：高速中瞬间变向 {Mathf.RoundToInt(skill.sharpCutDegrees)}°", skill.skillId, true);
                        engine.PushFeed($"{player.Name} 施展「{skill.skillName}」：高速移动中突然急转，甩开防守。", "good");
                    }
                    break;
                case GGOSkillEffectKind.Defense:
                case GGOSkillEffectKind.ComboTackle:
                    foreach (var p in participants)
                    {
                        p.activeDefense = skill; p.defenseUntil = now + skill.duration * 1000f;
                        p.tackleRangeBonus = Mathf.Max(p.tackleRangeBonus, skill.tackleRangeBonus * engine.Arena.SkillTackleRangeScale);
                        p.tackleSuccessBonus = Mathf.Max(p.tackleSuccessBonus, skill.tackleSuccessBonus + GGOProficiency.TackleBonus(p.card, skill.skillId));
                        p.interceptRadiusBonus = Mathf.Max(p.interceptRadiusBonus, skill.interceptRadiusBonus * engine.Arena.SkillInterceptRadiusScale);
                        p.autoIntercept = p.autoIntercept || skill.autoIntercept;
                        p.defenseKnockback = Mathf.Max(p.defenseKnockback, skill.knockback * engine.Arena.SkillKnockbackScale);
                    }
                    engine.ExecuteSkillTackle(player, skill, participants);
                    break;
                case GGOSkillEffectKind.Keeper:
                    player.activeKeeper = skill; player.keeperUntil = now + (skill.windup + skill.duration) * 1000f;
                    player.keeperActiveAt = now + skill.windup * 1000f;
                    player.activeSaveReachBonus = Mathf.Max(player.activeSaveReachBonus, skill.saveReachBonus * engine.Arena.KeeperReachScale);
                    player.activeSaveSuccessBonus = Mathf.Max(player.activeSaveSuccessBonus, skill.saveSuccessBonus + GGOProficiency.SaveBonus(player.card, skill.skillId));
                    if (skill.coverageRadius > 0.01f)
                    {
                        float conf = skill.confidenceScaling && engine.HumanMachine.ConfidenceMechanic ? engine.HumanMachine.ConfidenceRatio : 0.5f;
                        player.shieldSuccessChance = Mathf.Min(0.98f, (skill.trajectoryChangeProbability + GGOProficiency.Bonus(player.card, skill.skillId) * 0.4f) * (0.7f + 0.3f * conf));
                        engine.PushFeed($"{player.Name} 起跳展开「{skill.skillName}」（覆盖半径 {skill.coverageRadius * engine.Arena.SkillCoverageRadiusScale:0.0}m，轨迹改变概率 {player.shieldSuccessChance * 100f:0}%）", "info");
                    }
                    if (skill.blindRecovery)
                    {
                        float recovery = skill.recoverySeconds * engine.Config.recoveryScale * 1000f;
                        player.blindUntil = now + recovery;
                        engine.PushFeed($"{player.Name} 使用「{skill.skillName}」后进入失明恢复：{skill.recoverySeconds:0} 秒（演示缩放 ×{engine.Config.recoveryScale:0.00}）", "warn");
                    }
                    if (skill.windup <= 0f) engine.TryImmediateKeeperSave(player, skill);
                    break;
                case GGOSkillEffectKind.Block:
                    player.activeBlock = skill; player.blockUntil = now + (skill.windup + skill.duration) * 1000f;
                    player.blockActiveAt = now + skill.windup * 1000f;
                    player.blockSuccessChance = M.Clamp(skill.successProbability + GGOProficiency.BlockChanceBonus(player.card, skill.skillId) + skill.syncBonusMax * (syncAtCast / 100f), 0.05f, 0.98f);
                    player.blockRadius = Mathf.Max(player.blockRadius, skill.blockRadius * engine.Arena.SkillBlockRadiusScale);
                    player.tackleRangeBonus = Mathf.Max(player.tackleRangeBonus, skill.tackleRangeBonus * engine.Arena.SkillTackleRangeScale);
                    player.tackleSuccessBonus = Mathf.Max(player.tackleSuccessBonus, skill.tackleSuccessBonus);
                    player.tackleResistance = Mathf.Max(player.tackleResistance, skill.tackleResistance);
                    player.speedBoostUntil = player.blockUntil; player.speedBoostMult = Mathf.Max(player.speedBoostMult, skill.speedMultiplier);
                    if (skill.windup > 0f) engine.PushFeed($"{player.Name} 开始蓄力「{skill.skillName}」（前摇 {skill.windup:0.00}s，有效半径 {player.blockRadius:0.0}m）", "info");
                    break;
            }
            res.ok = true; res.understood = $"{player.Name} 释放「{skill.skillName}」";
            return res;
        }

        // ===== V0.7.5 阶段4：复制术/复刻术——真实观察、学习与复刻 =====
        /// <summary>复制术/复刻术发动时：若观察范围内（默认 1.8m×AiDistanceScale）的对手刚刚真实释放过可复制的射门/盘带类招式，
        /// 记录到学习者身上（12s 有效、仅一次复刻、威力 0.8×、复刻后 5s 冷却）。只能学习本场实际使用过的招式，不凭空复制未出场的技能。</summary>
        void LearnFromOpponent(GGOMatchEngine engine, GGOPlayerRuntime player, GGOSkillDef skill)
        {
            var obs = engine.LastObservedCast;
            if (obs == null || string.IsNullOrEmpty(obs.skillId) || obs.team == player.team) return; // 没有对手招式可学：仅保留自身盘带强化
            if (obs.clockMs + skill.learnedSkillSeconds * 1000f < engine.ClockMs) return; // 对手那招已经太久远
            var src = engine.FindPlayer(obs.playerId);
            float radius = skill.learnRadiusMeters * engine.Arena.AiDistanceScale;
            if (radius > 0.01f && (src == null || V2.Dist(src.pos, player.pos) > radius)) return; // 距离太远，看不清楚
            var learned = db.Skill(obs.skillId);
            if (learned == null) return;
            if (learned.effectKind != GGOSkillEffectKind.Shot && learned.effectKind != GGOSkillEffectKind.Dribble) return; // 只可复制进攻招式（射门/盘带）
            player.learnedSkillId = learned.skillId; player.learnedSkillFrom = obs.playerId;
            player.learnedSkillUntil = engine.ClockMs + skill.learnedSkillSeconds * 1000f;
            player.learnedSkillPower = skill.learnedSkillPower; player.learnedShotScale = skill.learnedSkillPower;
            engine.Emit("skillLearned", player.team, player.Id, $"{player.Name} 用「{skill.skillName}」观察并学会了 {src?.Name ?? obs.playerId} 的「{learned.skillName}」（{skill.learnedSkillSeconds:0}s 内可复刻，威力 {skill.learnedSkillPower:0.00}×）", learned.skillId, true, false, player.pos.x, player.pos.z);
            if (player.team == 0 || src != null) engine.PushFeed($"{player.Name} 的「{skill.skillName}」学会了对手招式「{learned.skillName}」：只有一次复刻机会，威力 {skill.learnedSkillPower * 100f:0}%。", "good");
        }

        /// <summary>V0.7.8：AI 判断当前是否存在“可学习的对手最近真实进攻招式”（与 LearnFromOpponent 同一套条件：对方、未超龄、来源在观察半径内、射门/盘带类）。</summary>
        public bool HasLearnableOpponentCast(GGOMatchEngine engine, GGOPlayerRuntime player, GGOSkillDef skill)
        {
            if (engine == null || player == null || skill == null) return false;
            var obs = engine.LastObservedCast;
            if (obs == null || string.IsNullOrEmpty(obs.skillId) || obs.team == player.team) return false;
            if (obs.clockMs + skill.learnedSkillSeconds * 1000f < engine.ClockMs) return false;
            var src = engine.FindPlayer(obs.playerId);
            float radius = skill.learnRadiusMeters * engine.Arena.AiDistanceScale;
            if (radius > 0.01f && (src == null || V2.Dist(src.pos, player.pos) > radius)) return false;
            var learned = db.Skill(obs.skillId);
            if (learned == null) return false;
            return learned.effectKind == GGOSkillEffectKind.Shot || learned.effectKind == GGOSkillEffectKind.Dribble;
        }

        /// <summary>复刻条件校验（独立于原技能拥有者）：记录存在且未过期、未冷却、比赛进行中、已持球、能量足够。</summary>
        public string CheckReuseEligibility(GGOMatchEngine engine, GGOPlayerRuntime player)
        {
            if (player == null) return "球员不存在";
            if (string.IsNullOrEmpty(player.learnedSkillId)) return "尚未学会对手招式（先用复制术/复刻术观察范围内的对手释放射门或盘带）";
            if (player.learnedSkillUntil <= engine.ClockMs) return "学会的招式已过期";
            if (player.learnedSkillCooldownUntil > engine.ClockMs) return $"复刻冷却中（剩余 {(player.learnedSkillCooldownUntil - engine.ClockMs) / 1000f:0.0}s）";
            if (engine.Stage != GGOStage.Playing || engine.PauseReason != null) return "死球或停表期间不能复刻";
            if (player.actionLock > 0.02f) return "动作硬直中";
            if (player.IsKeeper || player.foulLock > 0f) return "当前无法复刻";
            var learned = db.Skill(player.learnedSkillId); if (learned == null) return "学会的招式已失效";
            if ((learned.effectKind == GGOSkillEffectKind.Shot || learned.effectKind == GGOSkillEffectKind.Dribble) && !player.HasBall) return "必须先取得球权才能复刻（射门/盘带类招式需要持球）";
            if (player.energy < 10f) return "能量不足（复刻至少需要 10 能量）";
            return null;
        }

        /// <summary>真正复刻已学会的招式：射门类以真实 ExecuteSkillShot 出脚（威力/速度按 learnedShotScale 缩放）；盘带类进入按缩放后的盘带加速/抗抢断状态。
        /// 消耗一次记录与能量，并施加复刻冷却（避免瞬间连发）。</summary>
        public GGOCommandResult ReuseLearnedSkill(GGOMatchEngine engine, GGOPlayerRuntime player)
        {
            var res = new GGOCommandResult();
            var learned = player != null && !string.IsNullOrEmpty(player.learnedSkillId) ? db.Skill(player.learnedSkillId) : null;
            string why = CheckReuseEligibility(engine, player);
            if (why != null) { res.ok = false; res.reason = why; return res; }
            var copier = CopierSkillFor(player);
            float power = player.learnedSkillPower > 0f ? player.learnedSkillPower : 0.8f;
            float cdSeconds = copier != null ? copier.learnedSkillCooldownSeconds : 5f;
            string srcName = engine.FindPlayer(player.learnedSkillFrom)?.Name ?? "对手";
            player.energy = Mathf.Max(0f, player.energy - 10f); player.learnedSkillCooldownUntil = engine.ClockMs + cdSeconds * 1000f;
            player.learnedSkillId = null; player.learnedSkillUntil = 0f; player.learnedSkillFrom = null;
            if (learned.effectKind == GGOSkillEffectKind.Shot || learned.effectKind == GGOSkillEffectKind.ComboShot)
            {
                player.learnedShotScale = power;
                engine.ExecuteSkillShot(player, learned, new List<GGOPlayerRuntime> { player });
                engine.LastObservedCast = null; // 复刻不是“对手新建立的招式来源”，避免双方互学造成无限循环
                engine.Emit("skillReused", player.team, player.Id, $"{player.Name} 复刻 {srcName} 的「{learned.skillName}」（模仿威力 {power:0.00}×）", learned.skillId, true);
                engine.PushFeed($"{player.Name} 复刻了 {srcName} 的「{learned.skillName}」（模仿威力 {power * 100f:0}%）。", "good");
                res.understood = $"复刻射门「{learned.skillName}」（{power * 100f:0}%）";
            }
            else
            {
                float until = engine.ClockMs + (learned.windup + learned.duration) * 1000f;
                player.activeDribble = learned; player.dribbleUntil = until;
                player.actionLock = Mathf.Max(player.actionLock, learned.windup);
                player.speedBoostUntil = until; player.speedBoostMult = Mathf.Max(player.speedBoostMult, 1f + (learned.dribbleSpeedMultiplier - 1f) * power);
                player.tackleResistance = Mathf.Max(player.tackleResistance, learned.tackleResistance * power);
                engine.Teams[player.team].dribbleActions++;
                if (learned.sharpCutDegrees > 0f && engine.CarrierId == player.Id) { /* 复刻的急转仅保留缩放后的盘带增强，不复制瞬间位移 */ }
                player.rotationAngle = 0f;
                engine.LastObservedCast = null;
                engine.Emit("skillReused", player.team, player.Id, $"{player.Name} 复刻 {srcName} 的「{learned.skillName}」（模仿盘带威力 {power:0.00}×）", learned.skillId, true);
                engine.PushFeed($"{player.Name} 复刻了 {srcName} 的「{learned.skillName}」（模仿威力 {power * 100f:0}%）。", "good");
                res.understood = $"复刻盘带「{learned.skillName}」（{power * 100f:0}%）";
            }
            res.ok = true;
            return res;
        }

        GGOSkillDef CopierSkillFor(GGOPlayerRuntime player)
        {
            var card = db.Card(player.Id); if (card != null)
                foreach (var id in card.skillIds) { var s = db.Skill(id); if (s != null && s.learnsOpponentSkill) return s; }
            return null;
        }

        public void Update(GGOMatchEngine engine, float dt)
        {
            float now = engine.ClockMs;
            foreach (var team in engine.Teams)
            {
                foreach (var p in team.players)
                {
                    if (p.dribbleUntil > 0f && now >= p.dribbleUntil)
                    {
                        if (p.activeDribble != null && p.activeDribble.recovery > 0f) p.actionLock = Mathf.Max(p.actionLock, p.activeDribble.recovery);
                        p.dribbleUntil = 0f; p.activeDribble = null; p.speedBoostUntil = 0f; p.speedBoostMult = 1f; p.tackleResistance = 0f; p.controlRadiusBonus = 0f; p.orbitRadius = 0f; p.omnidirectional = false; p.rotationAngle = 0f;
                    }
                    if (p.defenseUntil > 0f && now >= p.defenseUntil) { p.defenseUntil = 0f; p.activeDefense = null; p.tackleRangeBonus = 0f; p.tackleSuccessBonus = 0f; p.interceptRadiusBonus = 0f; p.autoIntercept = false; p.defenseKnockback = 0f; }
                    if (p.keeperUntil > 0f && now >= p.keeperUntil) { p.keeperUntil = 0f; p.activeKeeper = null; p.activeSaveReachBonus = 0f; p.activeSaveSuccessBonus = 0f; p.keeperActiveAt = 0f; p.shieldSuccessChance = 0f; }
                    if (p.blockUntil > 0f && now >= p.blockUntil) { p.blockUntil = 0f; p.activeBlock = null; p.blockRadius = 0f; p.tackleRangeBonus = 0f; p.tackleSuccessBonus = 0f; p.tackleResistance = 0f; p.speedBoostUntil = 0f; p.speedBoostMult = 1f; p.blockActiveAt = 0f; p.blockSuccessChance = 0f; }
                    if (p.passBoostUntil > 0f && now >= p.passBoostUntil) { p.passBoostUntil = 0f; p.passSpeedBonus = 0f; p.passAccuracyBonus = 0f; }
                    if (p.sniperAccuracyUntil > 0f && now >= p.sniperAccuracyUntil) { p.sniperAccuracyUntil = 0f; p.sniperAccuracyBonus = 0f; }
                    if (!string.IsNullOrEmpty(p.learnedSkillId) && p.learnedSkillUntil > 0f && now >= p.learnedSkillUntil) { p.learnedSkillId = null; p.learnedSkillFrom = null; p.learnedSkillUntil = 0f; }
                    if (p.feintUntil > 0f && now >= p.feintUntil) p.feintUntil = 0f;
                }
            }
        }

        /// <summary>前摇结束后的实际出脚/生效：由引擎 Tick 调用。若蓄力期间丢球，绝招失败并施加失败惩罚。</summary>
        public void ExecutePending(GGOMatchEngine engine, GGOPlayerRuntime player, GGOSkillDef skill)
        {
            if (skill == null) return;
            var participants = new List<GGOPlayerRuntime> { player };
            if (skill.skillType == GGOSkillType.Combo)
                foreach (var pid in skill.comboParticipants) { var p = engine.FindPlayer(pid); if (p != null && p != player && p.isOnField) participants.Add(p); }
            if (skill.effectKind == GGOSkillEffectKind.Shot || skill.effectKind == GGOSkillEffectKind.ComboShot)
            {
                bool hasBall = false; foreach (var p in participants) if (p.HasBall) { hasBall = true; break; }
                if (!hasBall)
                {
                    foreach (var p in participants) p.actionLock = Mathf.Max(p.actionLock, Mathf.Max(0.25f, skill.failurePenalty));
                    engine.Emit("skillFail", player.team, player.Id, $"「{skill.skillName}」蓄力被打断/丢球，绝招失败", skill.skillId, true);
                    engine.PushFeed($"{player.Name} 的「{skill.skillName}」蓄力期间丢球，绝招失败（能量/冷却已消耗）", "warn");
                    return;
                }
                engine.ExecuteSkillShot(player, skill, participants);
            }
        }
    }
}
