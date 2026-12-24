using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GGO
{
    /// <summary>
    /// 纯 C# 比赛引擎（不依赖场景/渲染）：固定步长 1/120s，真实足球物理、独立 GGOBrain、耳机指令、
    /// 原作绝招/组合/人机合一/战阵、进球判定、统计、赛后成长。可在 Unity 批处理无头运行，也可被 GGOApp 驱动。
    /// </summary>
    public class GGOMatchEngine
    {
        public const float Dt = 1f / 120f;

        public readonly GGOConfigDatabase Db;
        public readonly GGOArenaConfig Arena;
        public readonly GGOMatchConfig Config;
        public readonly GGORng Rng;
        public readonly GGOTeamRuntime[] Teams = new GGOTeamRuntime[2];
        public readonly GGOBallState Ball = new GGOBallState();
        public readonly GGOHumanMachineSystem HumanMachine;
        public readonly GGOSkillSystem Skills;
        public readonly GGOBattleArraySystem BattleArrays;
        public readonly GGOLeaderDef ActiveLeader;
        public readonly List<GGOMatchEvent> Events = new List<GGOMatchEvent>();
        public readonly List<GGOFeedItem> Feed = new List<GGOFeedItem>();
        public readonly List<GGOBox> Boxes = new List<GGOBox>();
        public GGOMatchSummary Summary;
        public string RulesWarning;

        public GGOStage Stage = GGOStage.Playing;
        public int Half = 1;
        public float HalfClockMs, TotalClockMs, HalfRemainingMs;
        public string PauseReason; // null / "goal" / "foul" / "halfTime" / "fullTime"
        public bool PauseUserPaused;
        public float RestartTimerMs;
        public int KickoffTeam;
        public string CarrierId;
        public int CarrierTeam = -1;
        public string LastTouchId;
        public int LastTouchTeam = -1;
        public float LastTurnoverMs = -1e9f;
        public GGOPendingPass PendingPass;
        public GGOActiveShot ActiveShot;
        // V0.7.5 阶段4：最近一次真实释放的绝招（供复制术/复刻术观察学习）与连击/连携射门后续波的调度状态
        public GGOObservedSkillCast LastObservedCast;
        public int ComboFollowUpsPending;
        public string ComboFollowUpSkillId = "";
        public string ComboFollowUpShooterId = "";
        public int ComboFollowUpTeam = -1;
        public float ComboNextWaveAt;
        public int ComboWavesDone;
        public int ComboWavesTotal;
        public bool ComboWaveArmed; // 仅当上一波被门将脱手扑出/被封阻改变方向后才置 true，下一波触发后复位
        public string LastPasserId;
        public int LastPassTeam = -1;
        public int EventSeq, FeedSeq;
        public int TickCount;
        public bool FoulsEnabled = true;
        public bool DebugHold;
        // ===== V0.2 实时球员控制（统一控制权入口） =====
        public string ControlledPlayerId;
        public float PlayerMoveX, PlayerMoveZ;
        public bool PlayerSprint;
        public bool IsPlayerControlled => !string.IsNullOrEmpty(ControlledPlayerId);
        public float LastGoalAt = -1f;
        public string LastGoalText = "";
        public int LastGoalTeam = -1;
        public float LastSkillAt = -1f;
        public string LastSkillName = "";
        public int LastSkillTeam = -1;
        public float LastSkillX, LastSkillZ;
        public string LastArrayName = "";
        public int LastArrayTeam = -1;
        public float LastArrayAt = -1f;
        public float LastSaveAt = -1f;
        public int LastSaveTeam = -1;
        public float LastPostAt = -1f;
        public float LastKickAt = -1f;
        public string LastKickKind = "";
        public float LastKickX, LastKickZ;
        public int LastKickTeam = -1;

        struct FreeKickState { public int team; public float x, z; public float untilMs; }
        FreeKickState? freeKick;

        public float ClockMs => TotalClockMs;
        public float HalfRemainingSeconds => HalfRemainingMs / 1000f;
        public GGOTeamRuntime UserTeam => Teams[0];
        public GGOTeamRuntime OpponentTeam => Teams[1];
        public int AttackDir(int team) => team == 0 ? 1 : -1;

        public GGOMatchEngine(GGOConfigDatabase db, GGOMatchConfig config)
        {
            Db = db; Config = config ?? new GGOMatchConfig();
            RulesWarning = GGOMatchRules.Validate(Config);
            Db.BuildIndex();
            Arena = Resources.Load<GGOArenaConfig>("GGOArenaConfig") ?? GGOArenaConfig.CreateDefault();
            Rng = new GGORng(Config.seed);
            ActiveLeader = Db.Leader(Config.activeLeaderId) ?? Db.Leader("gao_xun");
            HumanMachine = new GGOHumanMachineSystem(Db, ActiveLeader != null ? ActiveLeader.leaderId : "gao_xun");
            Skills = new GGOSkillSystem(Db);
            BattleArrays = new GGOBattleArraySystem(Db);
            DebugHold = Config.debugHold;
            var userDef = Db.Team(Config.playerTeamId) ?? Db.Team("chizu");
            BuildTeam(0, userDef, Config.starters, Config.formationId, false);
            var oppDef = Db.Team(Config.opponentTeamId) ?? Db.Team("baiyasi");
            BuildTeam(1, oppDef, oppDef != null ? oppDef.playerIds : null, oppDef != null ? oppDef.defaultFormationId : "baiyasi_iron", true);
            HalfRemainingMs = Config.halfSeconds * 1000f;
            KickoffTeam = 0;
            PlaceForKickoff(0);
            Stage = GGOStage.Playing;
            Emit("kickoff", 0, null, $"比赛开始！{Teams[0].def?.displayName} 开球。");
            PushFeed($"领队 {ActiveLeader?.displayName} 就位 · {Teams[0].def?.displayName} vs {OpponentTeam.def?.displayName}", "good");
        }

        void BuildTeam(int index, GGOTeamDef def, List<string> ids, string formationId, bool opponent)
        {
            var team = new GGOTeamRuntime { def = def, index = index };
            Teams[index] = team;
            var formation = Db.Formation(formationId) ?? Db.Formation(opponent ? "baiyasi_iron" : "chizu_diamond");
            team.formation = formation;
            var cards = new List<GGOCard>();
            if (ids != null)
            {
                foreach (var id in ids)
                {
                    var c = Db.Card(id);
                    if (c == null) continue;
                    if (!opponent && c.isReserve) continue; // 战盾后期加入，第一阶段不强制首发
                    if (!cards.Contains(c)) cards.Add(c);
                }
            }
            if (opponent && Config.mode == GGOMatchMode.Practice)
            {
                cards = cards.FindAll(c => c.position == "GK");
                if (cards.Count == 0) { var gk = Db.Card("baiyasi_shadow"); if (gk != null) cards.Add(gk); }
            }
            if (!(opponent && Config.mode == GGOMatchMode.Practice) && cards.Count < 5)
            {
                foreach (var id in def.playerIds)
                {
                    var c = Db.Card(id);
                    if (c == null || cards.Contains(c) || (!opponent && c.isReserve)) continue;
                    cards.Add(c);
                    if (cards.Count >= 5) break;
                }
            }
            if (cards.Count > 5) cards = cards.GetRange(0, 5);
            foreach (var id in def.playerIds)
            {
                var c = Db.Card(id);
                if (c != null && !cards.Contains(c)) team.bench.Add(c);
            }
            var assign = GGOFormationSystem.Assign(cards, formation);
            for (int ci = 0; ci < cards.Count; ci++)
            {
                int slotIndex = assign[ci];
                var slot = formation.slots[slotIndex];
                var card = cards[ci];
                var p = new GGOPlayerRuntime { card = card, team = index, slotIndex = slotIndex, slot = slot };
                p.pos = FromAttackFrame(index, slot.x, slot.z);
                p.vel = new V2(0, 0);
                p.heading = index == 0 ? 0f : Mathf.PI;
                p.maxSpeed = (0.62f + 0.34f * Mathf.Pow(card.speed / 100f, 1.35f)) * Arena.PlayerSpeedScale;
                p.accel = 2.4f * (0.62f + 0.62f * card.acceleration / 100f) * (0.92f + 0.16f * card.ballControl / 100f + 0.12f * card.dribbling / 100f) * Arena.PlayerAccelScale;
                p.turnRate = (3.1f + 3.4f * card.agility / 100f) * (0.82f + 0.38f * card.dribbling / 100f) * Arena.PlayerTurnScale;
                if (slot.duty == "keeper")
                {
                    p.maxSpeed = (0.28f + 0.1f * card.reaction / 100f) * Arena.KeeperSpeedScale;
                    p.accel = (2.6f + 1.2f * card.reaction / 100f) * Arena.PlayerAccelScale;
                    p.turnRate = 5.5f * Arena.PlayerTurnScale;
                }
                p.energy = 60f;
                p.stamina = 100f;
                team.players.Add(p);
            }
            if (!opponent)
            {
                for (int i = 0; i < team.players.Count; i++)
                {
                    var p = team.players[i];
                    Boxes.Add(new GGOBox { boxId = $"box_{i + 1}", playerId = p.Id, slotIndex = i, inserted = true, status = "已插入战台", activationState = "已激活" });
                }
            }
        }

        public V2 ToAttackFrame(int team, V2 p)
        {
            int d = AttackDir(team);
            return new V2(d > 0 ? (p.x + Arena.ContainmentHalfL) / (2f * Arena.ContainmentHalfL) : (Arena.ContainmentHalfL - p.x) / (2f * Arena.ContainmentHalfL), (p.z / Arena.ContainmentHalfW) * d);
        }

        public V2 FromAttackFrame(int team, float x, float z)
        {
            int d = AttackDir(team);
            float wx = d > 0 ? x * 2f * Arena.ContainmentHalfL - Arena.ContainmentHalfL : Arena.ContainmentHalfL - x * 2f * Arena.ContainmentHalfL;
            float wz = z * Arena.ContainmentHalfW * d;
            return new V2(M.Clamp(wx, -Arena.PlayerBoundX, Arena.PlayerBoundX), M.Clamp(wz, -Arena.PlayerBoundZ, Arena.PlayerBoundZ));
        }

        public GGOPlayerRuntime FindPlayer(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int t = 0; t < 2; t++) foreach (var p in Teams[t].players) if (p.Id == id) return p;
            return null;
        }

        public List<GGOPlayerRuntime> AllPlayers()
        {
            var list = new List<GGOPlayerRuntime>();
            foreach (var t in Teams) list.AddRange(t.players);
            return list;
        }

        public GGOMatchEvent Emit(string type, int team, string playerId, string text, string skillId = null, bool special = false, bool onTarget = false, float x = 0f, float z = 0f)
        {
            var e = new GGOMatchEvent { seq = ++EventSeq, type = type, clockMs = TotalClockMs, team = team, playerId = playerId, text = text, skillId = skillId, special = special, onTarget = onTarget, x = x, z = z, scoreHome = Teams[0].score, scoreAway = Teams[1].score };
            Events.Add(e);
            if (Events.Count > 600) Events.RemoveRange(0, Events.Count - 600);
            return e;
        }

        public void PushFeed(string text, string tone = "info")
        {
            Feed.Add(new GGOFeedItem { id = ++FeedSeq, clockMs = TotalClockMs, text = text, tone = tone });
            if (Feed.Count > 8) Feed.RemoveRange(0, Feed.Count - 8);
        }

        public void PlaceForKickoff(int kickoffTeam)
        {
            CancelComboFollowUps(); // V0.7.5：中圈重新开球/半场重置后不保留上一波的连击后续
            Ball.pos = new V3(0f, Arena.BallRadius, 0f); Ball.vel = new V3(0, 0, 0); Ball.spin = 0f; Ball.lastTouchId = null; Ball.lastTouchTeam = -1; Ball.lastTouchKind = "loose"; Ball.sinceTouch = 0f; Ball.keeperNoise = 0f;
            CarrierId = null; CarrierTeam = -1; PendingPass = null; ActiveShot = null; LastPasserId = null; LastPassTeam = -1;
            for (int ti = 0; ti < 2; ti++)
            {
                var team = Teams[ti];
                foreach (var p in team.players)
                {
                    float rx = p.slot.x, rz = p.slot.z;
                    if (!p.IsKeeper) rx = M.Clamp(p.slot.x, 0.1f, 0.49f);
                    if (ti == kickoffTeam && p.slot.duty == "striker") { rx = 0.49f; rz = p.slot.z * 0.5f; }
                    p.pos = FromAttackFrame(ti, rx, rz);
                    p.vel = new V2(0, 0);
                    p.heading = ti == 0 ? 0f : Mathf.PI;
                    p.intent = null; p.moveTarget = null; p.mode = GGOBrainMode.Kickoff; p.reason = "等待开球";
                    p.actionLock = 0f; p.foulLock = 0f; p.tackleCooldown = 0f; p.shield = 0f; p.urgency = 0f;
                    p.reactUntil = 0f; p.keeperReadNoise = 0f; p.HasBall = false;
                    p.activeDribble = null; p.dribbleUntil = 0f; p.activeDefense = null; p.defenseUntil = 0f; p.activeKeeper = null; p.keeperUntil = 0f; p.activeBlock = null; p.blockUntil = 0f;
                    p.speedBoostUntil = 0f; p.speedBoostMult = 1f; p.tackleResistance = 0f; p.controlRadiusBonus = 0f; p.orbitRadius = 0f; p.omnidirectional = false; p.tackleRangeBonus = 0f; p.tackleSuccessBonus = 0f; p.interceptRadiusBonus = 0f; p.autoIntercept = false; p.blockRadius = 0f; p.defenseKnockback = 0f; p.sniperAccuracyUntil = 0f; p.sniperAccuracyBonus = 0f; p.feintUntil = 0f; p.passBoostUntil = 0f; p.passSpeedBonus = 0f; p.passAccuracyBonus = 0f; p.activeSaveReachBonus = 0f; p.activeSaveSuccessBonus = 0f;
                    p.debugHold = DebugHold;
                }
            }
        }

        public void StartSecondHalf()
        {
            if (Stage != GGOStage.HalfTime) return;
            Half = 2; HalfClockMs = 0f; HalfRemainingMs = Config.halfSeconds * 1000f; Stage = GGOStage.Playing; PauseReason = null;
            KickoffTeam = 1 - KickoffTeam;
            PlaceForKickoff(KickoffTeam);
            Emit("kickoff", KickoffTeam, null, "下半场开始，交换开球权。");
            PushFeed("下半场开始，双方交换开球权。", "info");
        }

        public void Step(float dtSeconds)
        {
            if (Stage != GGOStage.Playing || PauseUserPaused) return;
            float remaining = Mathf.Min(dtSeconds, 0.25f);
            while (remaining > 1e-7f)
            {
                float dt = Mathf.Min(Dt, remaining);
                remaining -= dt;
                Tick(dt);
                if (Stage != GGOStage.Playing) break;
            }
        }

        public void Advance(float seconds)
        {
            float left = seconds;
            while (left > 1e-6f && Stage == GGOStage.Playing)
            {
                float dt = Mathf.Min(Dt, left);
                left -= dt;
                Tick(dt);
            }
        }

        void Tick(float dt)
        {
            TickCount++;
            if (!string.IsNullOrEmpty(ControlledPlayerId) && (Stage != GGOStage.Playing || PauseUserPaused))
                ReleaseControl("暂停/死球/阶段变化，自动释放控制权");
            if (RestartTimerMs > 0f)
            {
                RestartTimerMs -= dt * 1000f;
                StepBall(dt, false);
                if (RestartTimerMs <= 0f)
                {
                    RestartTimerMs = 0f; PauseReason = null;
                    PlaceForKickoff(KickoffTeam);
                    Emit("kickoff", KickoffTeam, null, "中圈重新开球。");
                    PushFeed($"中圈重新开球：{Teams[KickoffTeam].def.displayName}", "info");
                }
                return;
            }
            if (freeKick.HasValue)
            {
                var fk = freeKick.Value;
                fk.untilMs -= dt * 1000f;
                if (fk.untilMs <= 0f)
                {
                    freeKick = null; PauseReason = null;
                    Ball.pos = new V3(fk.x, Arena.BallRadius, fk.z); Ball.vel = new V3(0, 0, 0); Ball.spin = 0f; Ball.sinceTouch = 0f;
                    var team = Teams[fk.team];
                    GGOPlayerRuntime best = null; float bd = float.MaxValue;
                    foreach (var p in team.players) { if (p.IsKeeper) continue; float d = V2.Dist(p.pos, new V2(fk.x, fk.z)); if (d < bd) { bd = d; best = p; } }
                    if (best != null)
                    {
                        best.pos = new V2(M.Clamp(fk.x - AttackDir(fk.team) * 0.055f, -Arena.PlayerBoundX, Arena.PlayerBoundX), M.Clamp(fk.z, -Arena.PlayerBoundZ, Arena.PlayerBoundZ));
                        best.vel = new V2(0, 0); best.shield = 0.45f;
                        SetCarrier(best, "loose");
                        PushFeed($"任意球 {team.def.displayName} {best.Name} 发球", "info");
                    }
                }
                else freeKick = fk;
                return;
            }
            if (PauseReason != null) return;

            TotalClockMs += dt * 1000f;
            foreach (var p in AllPlayers()) if (p.isOnField) p.stats.minutesMs += dt * 1000f;
            if (Config.mode == GGOMatchMode.Exhibition)
            {
                HalfClockMs += dt * 1000f;
                HalfRemainingMs = Mathf.Max(0f, Config.halfSeconds * 1000f - HalfClockMs);
            }
            else HalfRemainingMs = Config.halfSeconds * 1000f;
            // 战术到期
            foreach (var t in Teams)
            {
                if (float.IsFinite(t.tacticUntil) && TotalClockMs >= t.tacticUntil) { t.tacticId = GGOTacticId.Standard; t.tacticUntil = float.PositiveInfinity; }
            }
            HumanMachine.Update(this, dt);
            Skills.Update(this, dt);
            UpdatePendingSkills();
            UpdateCoachAI();
            BattleArrays.Update(this, dt);
            foreach (var p in AllPlayers())
            {
                if (p.skillCooldown > 0f) p.skillCooldown = Mathf.Max(0f, p.skillCooldown - dt);
            }
            if (Config.mode == GGOMatchMode.Exhibition && HalfRemainingMs <= 0f) { HandleClockExpired(); return; }
            UpdatePossessionState(dt);
            RunBrainsAndPhysics(dt);
            UpdateBallPhysics(dt, true);
            ProcessComboFollowUps();
            ResolveBallInteractions(dt);
            CheckGoal();
            // 控球时间
            if (CarrierId != null && CarrierTeam >= 0)
            {
                var c = FindPlayer(CarrierId);
                if (c != null) { Teams[c.team].possessionMs += dt * 1000f; c.stats.possessionMs += dt * 1000f; }
            }
            else if (PendingPass != null) Teams[PendingPass.team].possessionMs += dt * 1000f;
            else if (ActiveShot != null) Teams[ActiveShot.team].possessionMs += dt * 1000f;
        }

        void HandleClockExpired()
        {
            if (!string.IsNullOrEmpty(ControlledPlayerId)) ReleaseControl("半场/终场，自动释放控制权");
            if (Half == 1)
            {
                Stage = GGOStage.HalfTime; PauseReason = "halfTime";
                Emit("halfEnd", -1, null, $"上半场结束 {Teams[0].score}:{Teams[1].score}");
                PushFeed($"上半场结束，比分 {Teams[0].score}:{Teams[1].score}。", "info");
            }
            else
            {
                Stage = GGOStage.FullTime; PauseReason = "fullTime";
                Emit("fullTime", -1, null, $"全场结束 {Teams[0].score}:{Teams[1].score}");
                FinalizeMatch();
            }
        }

        void UpdatePendingSkills()
        {
            foreach (var p in AllPlayers())
            {
                if (string.IsNullOrEmpty(p.pendingSkillId) || TotalClockMs < p.pendingSkillAt) continue;
                var sk = Db.Skill(p.pendingSkillId); p.pendingSkillId = null; p.pendingSkillAt = 0f;
                if (sk != null) Skills.ExecutePending(this, p, sk);
            }
        }

        float coachNextAt = 7000f;
        void UpdateCoachAI()
        {
            if (Config.mode != GGOMatchMode.Exhibition) return;
            if (TotalClockMs < coachNextAt) return;
            coachNextAt = TotalClockMs + 7000f;
            var opp = Teams[1]; var me = Teams[0];
            float diff = opp.score - me.score; float rem = HalfRemainingSeconds; float total = Mathf.Max(1f, Config.halfSeconds);
            float styleCounter = opp.def != null ? opp.def.counterAttackPreference : 1f;
            float styleDefense = opp.def != null ? opp.def.defenseAggression : 1f;
            float stylePassing = opp.def != null ? opp.def.passingPreference : 1f;
            GGOTacticId target = GGOTacticId.Standard;
            if (diff < 0 && rem < total * 0.5f) target = diff <= -2 ? GGOTacticId.AllOut : GGOTacticId.AllAttack;
            else if (diff > 0 && rem < total * 0.55f) target = styleCounter > 1.1f ? GGOTacticId.Counter : GGOTacticId.PackedDefense;
            else if (diff > 0 && rem < total * 0.3f) target = GGOTacticId.Counter;
            else if (TotalClockMs > 5000f && opp.possessionMs < me.possessionMs * 0.82f) target = GGOTacticId.HighPress;
            else if (opp.passes >= 5 && opp.passesCompleted / (float)Mathf.Max(1, opp.passes) < 0.45f) target = GGOTacticId.CentralBreak;
            else if (diff == 0 && rem < total * 0.35f) target = GGOTacticId.AllAttack;
            else if (TotalClockMs >= 7000f)
            {
                // 均势/常规阶段也主动调整：传球不畅→中路渗透；控球落后→高位压迫；否则→快速传递
                if (opp.passes >= 3 && opp.passesCompleted / (float)Mathf.Max(1, opp.passes) < 0.50f) target = GGOTacticId.CentralBreak;
                else if (opp.possessionMs < me.possessionMs * 0.95f) target = GGOTacticId.HighPress;
                else target = stylePassing > 1.15f ? GGOTacticId.QuickPass : styleDefense > 1.05f ? GGOTacticId.Counter : GGOTacticId.QuickPass;
            }
            if (target != opp.tacticId)
            {
                opp.tacticId = target; opp.tacticUntil = TotalClockMs + 28000f;
                string coachLabel = (opp.def != null ? opp.def.displayName : "对手") + "主教练";
                Emit("tactic", 1, null, $"{coachLabel}调整战术：{GGOTactics.Get(target).name} — {GGOTactics.Get(target).summary}");
                PushFeed($"{coachLabel}调整战术：{GGOTactics.Get(target).name}", "warn");
            }
        }

        /// <summary>自由练习：结束训练并进入训练结算（不计胜负）。</summary>
        public void EndPractice()
        {
            if (Config.mode != GGOMatchMode.Practice || Stage != GGOStage.Playing) return;
            if (!string.IsNullOrEmpty(ControlledPlayerId)) ReleaseControl("训练结束，自动释放控制权");
            Stage = GGOStage.FullTime; PauseReason = "fullTime";
            Emit("fullTime", -1, null, "训练结束");
            FinalizeMatch();
        }

        /// <summary>战中换人：用替补席球员替换场上同槽位球员（保留阵型槽位/位置，重置新上场球员体能/能量）。</summary>
        public GGOCommandResult Substitute(int teamIndex, string outPlayerId, string inPlayerId)
        {
            var r = new GGOCommandResult();
            if (teamIndex < 0 || teamIndex > 1) { r.ok = false; r.reason = "换人球队索引无效"; return r; }
            if (Stage != GGOStage.Playing || PauseReason != null) { r.ok = false; r.reason = "死球/停表期间不可换人"; return r; }
            var team = Teams[teamIndex];
            if (team.substitutionsUsed >= Config.maxSubstitutions) { r.ok = false; r.reason = $"换人次数已用完（上限 {Config.maxSubstitutions} 次）"; return r; }
            int idx = team.players.FindIndex(p => p.Id == outPlayerId);
            if (idx < 0) { r.ok = false; r.reason = "换下球员不在场上"; return r; }
            var inCard = team.bench.Find(c => c.playerId == inPlayerId);
            if (inCard == null) { r.ok = false; r.reason = "换上球员不在替补席"; return r; }
            var old = team.players[idx];
            if (old.IsKeeper != (inCard.position == "GK")) { r.ok = false; r.reason = "门将只能与门将互换（保持阵型门将槽）"; return r; }
            if (ControlledPlayerId == outPlayerId) ReleaseControl("被换下，自动释放控制权");
            var np = new GGOPlayerRuntime { card = inCard, team = teamIndex, slotIndex = old.slotIndex, slot = old.slot, pos = old.pos, vel = new V2(0, 0), heading = old.heading, energy = 60f, stamina = 100f };
            np.maxSpeed = (0.62f + 0.34f * Mathf.Pow(inCard.speed / 100f, 1.35f)) * Arena.PlayerSpeedScale;
            np.accel = 2.4f * (0.62f + 0.62f * inCard.acceleration / 100f) * (0.92f + 0.16f * inCard.ballControl / 100f + 0.12f * inCard.dribbling / 100f) * Arena.PlayerAccelScale;
            np.turnRate = (3.1f + 3.4f * inCard.agility / 100f) * (0.82f + 0.38f * inCard.dribbling / 100f) * Arena.PlayerTurnScale;
            if (np.IsKeeper) { np.maxSpeed = (0.28f + 0.1f * inCard.reaction / 100f) * Arena.KeeperSpeedScale; np.accel = (2.6f + 1.2f * inCard.reaction / 100f) * Arena.PlayerAccelScale; np.turnRate = 5.5f * Arena.PlayerTurnScale; }
            if (CarrierId == old.Id) { CarrierId = null; CarrierTeam = -1; old.HasBall = false; }
            team.players[idx] = np; team.bench.Remove(inCard); team.bench.Add(old.card);
            if (teamIndex == 0) { var box = Boxes.Find(b => b.playerId == outPlayerId); if (box != null) { box.playerId = inPlayerId; box.status = "战中换人"; box.activationState = "已激活"; } }
            team.substitutionsUsed++;
            Emit("substitution", teamIndex, inPlayerId, $"换人：{old.Name} 下，{inCard.displayName} 上（{old.slot.label}）");
            PushFeed($"换人调整：{old.Name} 下，{inCard.displayName} 上（{old.slot.label}）", "good");
            r.ok = true; r.understood = $"{inCard.displayName} 替补登场";
            return r;
        }

        void UpdatePossessionState(float dt)
        {
            if (CarrierId == null) return;
            var holder = FindPlayer(CarrierId);
            if (holder == null) { CarrierId = null; CarrierTeam = -1; return; }
            float d = V2.Dist(holder.pos, new V2(Ball.pos.x, Ball.pos.z));
            float speed = Mathf.Sqrt(Ball.vel.x * Ball.vel.x + Ball.vel.z * Ball.vel.z);
            bool flying = Ball.lastTouchKind != "dribble" && speed > 1.45f && Ball.sinceTouch > 0.1f;
            float loseDist = Arena.BallTouchRadius * 1.5f;
            if (d > loseDist || flying)
            {
                if (d > loseDist && holder.activeDribble != null && holder.activeDribble.controlRetention < 0.999f)
                {
                    holder.activeDribble = null; holder.dribbleUntil = 0f; holder.rotationAngle = 0f;
                    Emit("skillFail", holder.team, holder.Id, $"{holder.Name} 的旋转动作与足球位置脱节，控球丢失", null, true);
                    PushFeed($"{holder.Name} 的旋转动作与足球位置脱节，控球丢失！", "warn");
                }
                holder.HasBall = false; CarrierId = null; CarrierTeam = -1;
            }
        }

        void RunBrainsAndPhysics(float dt)
        {
            var outputs = new List<(GGOPlayerRuntime p, GGOBrainOutput o)>();
            for (int ti = 0; ti < 2; ti++)
            {
                var team = Teams[ti];
                foreach (var p in team.players)
                {
                    if (!p.isOnField) continue;
                    p.actionLock = Mathf.Max(0f, p.actionLock - dt);
                    p.foulLock = Mathf.Max(0f, p.foulLock - dt);
                    p.tackleCooldown = Mathf.Max(0f, p.tackleCooldown - dt);
                    p.dribbleCooldown = Mathf.Max(0f, p.dribbleCooldown - dt);
                    p.shield = Mathf.Max(0f, p.shield - dt);
                    if (p.playerInterceptUntil > 0f && ClockMs >= p.playerInterceptUntil)
                    {
                        p.playerInterceptUntil = 0f;
                        if (p.activeDefense == null) p.interceptRadiusBonus = 0f;
                    }
                    if (p.controlState == GGOControlState.PlayerControlled && !IsOperable(p)) ReleaseControl("球员失能/离场，自动释放控制权");
                    if (p.foulLock > 0f) p.controlState = GGOControlState.Disabled;
                    else if (p.controlState == GGOControlState.Disabled) p.controlState = GGOControlState.AIControlled;
                    if (p.intent != null)
                    {
                        p.intent.remaining -= dt;
                        if (p.intent.remaining <= 0f) p.intent = null;
                    }
                    if (p.intent == null && p.controlState == GGOControlState.CommandControlled) p.controlState = GGOControlState.AIControlled;
                    if (p.controlState == GGOControlState.PlayerControlled)
                    {
                        if (!IsOperable(p)) { ReleaseControl("球员失能/离场，自动释放控制权"); }
                        else
                        {
                            var dir = new V2(p.playerMoveX, p.playerMoveZ); if (dir.Length > 1f) dir = dir.Normalized;
                            p.mode = p.HasBall ? GGOBrainMode.Carry : GGOBrainMode.Support;
                            p.reason = p.playerSprint ? "玩家实时接管 · 加速" : "玩家实时接管";
                            p.urgency = p.playerSprint ? 1f : 0.55f;
                            p.moveTarget = dir.Length > 0.05f ? p.pos + dir * 2.0f : (V2?)null;
                            outputs.Add((p, new GGOBrainOutput { mode = p.mode, reason = p.reason, target = p.moveTarget, urgency = p.urgency, request = GGOBrainRequest.None }));
                            continue;
                        }
                    }
                    var o = GGOBrain.Think(this, p);
                    p.mode = o.mode; p.reason = o.reason; p.moveTarget = o.target; p.urgency = o.urgency;
                    outputs.Add((p, o));
                }
            }
            foreach (var (p, o) in outputs)
            {
                if (o.request == GGOBrainRequest.Pass) ExecutePass(p, p.intent != null && p.intent.type == GGOCommandType.Pass, null);
                else if (o.request == GGOBrainRequest.Shoot) ExecuteShot(p, false, null, null);
                else if (o.request == GGOBrainRequest.Skill && !string.IsNullOrEmpty(o.skillId))
                {
                    var sk = Db.Skill(o.skillId);
                    if (sk != null) Skills.Activate(this, p, sk);
                }
                else if (o.request == GGOBrainRequest.LearnedReuse) Skills.ReuseLearnedSkill(this, p);
                if (p.intent != null && (p.intent.type == GGOCommandType.Pass || p.intent.type == GGOCommandType.Shoot) && o.request != GGOBrainRequest.None) p.intent = null;
            }
            foreach (var p in AllPlayers())
            {
                if (!p.isOnField) continue;
                IntegratePlayer(p, dt);
            }
            ResolvePlayerOverlap();
        }

        void IntegratePlayer(GGOPlayerRuntime p, float dt)
        {
            bool sprinting = !p.IsKeeper && (p.urgency > 0.8f || (p.intent != null && p.intent.type == GGOCommandType.Sprint));
            float speedCap = p.maxSpeed * (p.stamina < 35f ? 0.8f + 0.2f * (p.stamina / 35f) : 1f);
            if (sprinting) speedCap *= 1.18f;
            if (p.speedBoostUntil > ClockMs) speedCap *= Mathf.Max(1f, p.speedBoostMult);
            var arrSelf = Teams[p.team].activeArray;
            if (arrSelf != null && (p.mode == GGOBrainMode.Tackle || p.mode == GGOBrainMode.Chase || p.mode == GGOBrainMode.Intercept)) speedCap *= 1f + arrSelf.pressSpeedBonus;
            if (p.intent != null && p.intent.type == GGOCommandType.Slow) speedCap *= 0.55f;
            float accel = p.accel * (p.stamina < 35f ? 0.8f + 0.2f * (p.stamina / 35f) : 1f);
            V2 targetVel = new V2(0, 0);
            if (p.moveTarget.HasValue && p.actionLock <= 0f && p.foulLock <= 0f)
            {
                V2 delta = p.moveTarget.Value - p.pos;
                float d = delta.Length;
                if (d > 0.004f)
                {
                    float desired = Mathf.Min(speedCap, Mathf.Max(0.25f, d * 2.6f + 0.12f));
                    targetVel = delta.Normalized * desired;
                }
            }
            V2 dv = targetVel - p.vel;
            float dvLen = dv.Length;
            float maxDv = accel * dt;
            if (dvLen > maxDv && dvLen > 1e-9f) p.vel = p.vel + dv.Normalized * maxDv; else p.vel = targetVel;
            if (!p.moveTarget.HasValue || p.actionLock > 0f || p.foulLock > 0f)
            {
                float damp = Mathf.Exp(-8f * dt); p.vel = p.vel * damp;
            }
            V2 before = p.pos;
            p.pos = new V2(M.Clamp(p.pos.x + p.vel.x * dt, -Arena.PlayerBoundX, Arena.PlayerBoundX), M.Clamp(p.pos.z + p.vel.z * dt, -Arena.PlayerBoundZ, Arena.PlayerBoundZ));
            p.stats.distance += V2.Dist(before, p.pos);
            float sp = p.vel.Length;
            float turnRate = p.turnRate;
            if (p.activeDribble != null) turnRate *= 1f + p.activeDribble.turnAbility / 100f;
            if (sp > 0.05f) p.heading = M.TurnToward(p.heading, Mathf.Atan2(p.vel.z, p.vel.x), turnRate * dt);
            if (p.activeDribble != null && p.activeDribble.rotationSpeed > 0f) p.rotationAngle = Mathf.Min(p.activeDribble.rotationDegrees, p.rotationAngle + p.activeDribble.rotationSpeed * dt);
            if (sprinting && p.moveTarget.HasValue) p.stamina = Mathf.Max(8f, p.stamina - dt * (6.5f + 2.5f / Mathf.Max(0.3f, p.card.stamina / 100f)));
            else p.stamina = Mathf.Min(100f, p.stamina + dt * (1.1f + 2.8f * p.card.stamina / 100f));
            float regen = p.card.skillIds.Count > 0 || p.card.comboSkillIds.Count > 0 || p.card.humanMachineSkillIds.Count > 0 ? (CarrierId == p.Id ? 2.9f : 1.25f) : 1.8f;
            if (p.team == 0 && ActiveLeader != null) regen *= 1f + Mathf.Max(0f, ActiveLeader.passBias) * 0.1f;
            if (Teams[p.team].activeArray != null) regen *= 1f + Teams[p.team].activeArray.energyRegenBonus;
            p.energy = Mathf.Min(100f, p.energy + dt * regen);
            if (p.controlState == GGOControlState.PlayerControlled && p.playerSprint && p.vel.Length > 0.1f)
                p.energy = Mathf.Max(0f, p.energy - dt * 2.0f);
        }

        void ResolvePlayerOverlap()
        {
            var all = AllPlayers();
            float minD = Arena.PlayerSeparation;
            for (int i = 0; i < all.Count; i++)
                for (int j = i + 1; j < all.Count; j++)
                {
                    var a = all[i]; var b = all[j];
                    V2 d = b.pos - a.pos; float len = d.Length;
                    if (len < minD && len > 1e-5f)
                    {
                        float push = (minD - len) * 0.5f; V2 n = d * (1f / len);
                        float aw = CarrierId == a.Id ? 0.25f : 1f, bw = CarrierId == b.Id ? 0.25f : 1f; float sum = aw + bw;
                        a.pos = a.pos - n * (push * 2f * aw / sum); b.pos = b.pos + n * (push * 2f * bw / sum);
                    }
                }
        }

        // ================= 球物理 =================
        void UpdateBallPhysics(float dt, bool resolveEvents)
        {
            if (CarrierId != null) { DribbleBallWithHolder(dt); return; }
            StepBall(dt, resolveEvents);
        }

        void DribbleBallWithHolder(float dt)
        {
            var p = FindPlayer(CarrierId);
            if (p == null) { CarrierId = null; CarrierTeam = -1; return; }
            Ball.sinceTouch += dt;
            if (p.activeDribble != null && p.activeDribble.controlRetention < 0.999f)
            {
                float bd = V2.Dist(p.pos, new V2(Ball.pos.x, Ball.pos.z));
                if (bd > Arena.BallTouchRadius * 1.5f)
                {
                    // 动作必须与足球位置同步：球脱离控制范围则判定丢球，不能球已脱离仍保持控球
                    p.HasBall = false; p.activeDribble = null; p.dribbleUntil = 0f; p.rotationAngle = 0f;
                    CarrierId = null; CarrierTeam = -1; Ball.lastTouchKind = "loose"; Ball.vel = new V3(p.vel.x * 0.5f, 0f, p.vel.z * 0.5f);
                    Emit("skillFail", p.team, p.Id, $"{p.Name} 的旋转动作与足球位置脱节，控球丢失", null, true);
                    PushFeed($"{p.Name} 的旋转动作与足球位置脱节，控球丢失！", "warn");
                    return;
                }
            }
            float speed = p.vel.Length;
            V2 dir = speed > 0.05f ? p.vel * (1f / speed) : M.DirFromAngle(p.heading);
            float offset = Arena.BallControlOffset + p.controlRadiusBonus;
            if (p.orbitRadius > 0.001f)
            {
                float ang = ClockMs * 0.012f;
                dir = new V2(Mathf.Cos(ang), Mathf.Sin(ang));
                offset = p.orbitRadius + Arena.BallControlOffset * 0.5f;
            }
            Ball.pos = new V3(p.pos.x + dir.x * offset, Arena.BallRadius, p.pos.z + dir.z * offset);
            Ball.vel = new V3(p.vel.x, 0f, p.vel.z);
            Ball.spin = 0f; Ball.keeperNoise = 0f;
            Ball.lastTouchKind = "dribble"; Ball.lastTouchId = p.Id; Ball.lastTouchTeam = p.team;
            p.HasBall = true;
        }

        void StepBall(float dt, bool resolveEvents)
        {
            Ball.sinceTouch += dt;
            float r = Arena.BallRadius;
            // V0.7.3 曲坠弹地射球：飞行中段额外下坠（dropGravity），首次触地时施加弹地偏折/衰减（bounceDamp/bounceSideKick/bounceVYScale）。
            // 仅在角色为真实飞行中的射门（ActiveShot 存在且尚未弹地）时生效；不影响普通射门/传球/带球。
            bool curveDropShot = ActiveShot != null && ActiveShot.dropGravity > 0f;
            V3 p = Ball.pos, v = Ball.vel;
            bool airborne = p.y > r + 1e-5f || v.y > 0f;
            if (airborne)
            {
                float gravity = Arena.BallGravity + (curveDropShot && !ActiveShot.bounceDone ? ActiveShot.dropGravity : 0f);
                v.y -= gravity * dt; p.y += v.y * dt;
                if (p.y < r)
                {
                    p.y = r;
                    if (v.y < -0.25f && resolveEvents) Emit("floor", -1, null, "", null, false, false, p.x, p.z);
                    float vyScale = ActiveShot != null && ActiveShot.bounceVYScale > 0f ? ActiveShot.bounceVYScale : 1f;
                    v.y = -v.y * Arena.BallBounceRestitution * vyScale;
                    if (Mathf.Abs(v.y) < 0.3f) v.y = 0f;
                    v.x *= 0.93f; v.z *= 0.93f;
                    if (ActiveShot != null && !ActiveShot.bounceDone && (ActiveShot.bounceDamp > 0f || Mathf.Abs(ActiveShot.bounceSideKick) > 0.001f))
                    {
                        // 首次触地：水平前冲按 (1 - bounceDamp) 衰减（表现弹地改变轨迹），并施加一次性横向偏折
                        ActiveShot.bounceDone = true;
                        float keep = Mathf.Clamp01(1f - Mathf.Clamp01(ActiveShot.bounceDamp));
                        v.x *= keep; v.z *= keep;
                        int dirSign = AttackDir(ActiveShot.team);
                        v.z += ActiveShot.bounceSideKick * dirSign;
                        if (resolveEvents && ActiveShot.skillId != null) Emit("skillTrajectoryChange", ActiveShot.team, ActiveShot.shooterId, $"弹地轨迹变化：{Db.Skill(ActiveShot.skillId)?.skillName ?? ActiveShot.skillId}", ActiveShot.skillId, true, false, p.x, p.z);
                    }
                }
            }
            else { p.y = r; v.y = 0f; }
            float hs = Mathf.Sqrt(v.x * v.x + v.z * v.z);
            if (hs > 1e-6f)
            {
                bool rolling = p.y <= r + 1e-4f;
                float linear = rolling ? Arena.BallRollFriction : 0.08f;
                float dragA = linear + Arena.BallDragK * (rolling ? 1f : 0.35f) * hs;
                float ux = v.x / hs, uz = v.z / hs;
                v.x -= dragA * hs * ux * dt; v.z -= dragA * hs * uz * dt;
                if (Mathf.Abs(Ball.spin) > 1e-4f)
                {
                    float curveA = Ball.spin * (rolling ? 1f : 0.55f);
                    v.x += -uz * curveA * dt; v.z += ux * curveA * dt;
                }
            }
            Ball.spin *= Mathf.Exp(-Arena.BallSpinDecay * dt);
            if (Mathf.Abs(Ball.spin) < 0.02f) Ball.spin = 0f;
            p.x += v.x * dt; p.z += v.z * dt;
            // 门柱/横梁
            for (int sx = -1; sx <= 1; sx += 2)
            {
                float gx = sx * Arena.GoalLineX;
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    float gzz = sz * Arena.GoalHalfWidth;
                    if (p.y < Arena.GoalHeight + r)
                    {
                        float dx = p.x - gx, dz = p.z - gzz; float d = Mathf.Sqrt(dx * dx + dz * dz); float minD = Arena.PostRadius + r;
                        if (d < minD && d > 1e-6f)
                        {
                            float nx = dx / d, nz = dz / d; p.x = gx + nx * minD; p.z = gzz + nz * minD;
                            float vn = v.x * nx + v.z * nz;
                            if (vn < 0f) { v.x -= (1f + Arena.PostRestitution) * vn * nx; v.z -= (1f + Arena.PostRestitution) * vn * nz; if (resolveEvents) { LastPostAt = ClockMs; Emit("post", -1, null, "皮球击中门柱！", null, false, false, p.x, p.z); PushFeed("砰！皮球击中门柱！", "warn"); if (ActiveShot != null) ActiveShot.onTarget = false; } }
                        }
                    }
                }
                if (Mathf.Abs(p.z) < Arena.GoalHalfWidth + r * 0.2f)
                {
                    float dx = p.x - gx, dy = p.y - Arena.GoalHeight; float d = Mathf.Sqrt(dx * dx + dy * dy); float minD = Arena.CrossbarRadius + r;
                    if (d < minD && d > 1e-6f)
                    {
                        float nx = dx / d, ny = dy / d; p.x = gx + nx * minD; p.y = Arena.GoalHeight + ny * minD;
                        float vn = v.x * nx + v.y * ny;
                        if (vn < 0f) { v.x -= (1f + Arena.CrossbarRestitution) * vn * nx; v.y -= (1f + Arena.CrossbarRestitution) * vn * ny; if (resolveEvents) { LastPostAt = ClockMs; Emit("post", -1, null, "皮球砸在横梁上！", null, false, false, p.x, p.z); PushFeed("皮球砸在横梁上！", "warn"); if (ActiveShot != null) ActiveShot.onTarget = false; } }
                    }
                }
            }
            bool inMouthZ = Mathf.Abs(p.z) < Arena.GoalHalfWidth - r * 0.15f;
            bool belowBar = p.y < Arena.GoalHeight - r * 0.15f;
            if (inMouthZ && belowBar)
            {
                float backLimit = Arena.GoalLineX + Arena.GoalDepth;
                if (Mathf.Abs(p.x) > backLimit - r)
                {
                    p.x = Mathf.Sign(p.x) * (backLimit - r);
                    if (Mathf.Sign(v.x) == Mathf.Sign(p.x) && Mathf.Abs(v.x) > 1e-6f) { v.x *= -Arena.NetRestitution; v.z *= 0.35f; }
                }
            }
            else if (Mathf.Abs(p.x) > Arena.ContainmentHalfL - r)
            {
                float sx = Mathf.Sign(p.x); p.x = sx * (Arena.ContainmentHalfL - r);
                if (v.x * sx > 0f)
                {
                    float impact = Mathf.Abs(v.x); v.x = -v.x * Arena.WallRestitution; v.z *= Arena.WallTangentDamping;
                    if (resolveEvents) { Emit("wall", -1, null, "", null, false, false, p.x, p.z); }
                }
            }
            if (Mathf.Abs(p.z) > Arena.ContainmentHalfW - r)
            {
                float sz = Mathf.Sign(p.z); p.z = sz * (Arena.ContainmentHalfW - r);
                if (v.z * sz > 0f) { float impact = Mathf.Abs(v.z); v.z = -v.z * Arena.WallRestitution; v.x *= Arena.WallTangentDamping; if (resolveEvents) Emit("wall", -1, null, "", null, false, false, p.x, p.z); }
            }
            Ball.pos = p; Ball.vel = v;
        }

        public float PredictBallAtX(V3 pos, V3 vel, float spin, float targetX, out float landingY, out float landingZ)
        {
            V3 p = pos, v = vel; float sp = spin; float t = 0f; float dt = 1f / 180f; float dirSign = Mathf.Sign(targetX - pos.x);
            landingY = 0f; landingZ = 0f;
            if (Mathf.Sign(vel.x) != dirSign) return float.PositiveInfinity;
            while (t < 3f)
            {
                float r = Arena.BallRadius;
                bool airborne = p.y > r + 1e-5f || v.y > 0f;
                if (airborne) { v.y -= Arena.BallGravity * dt; p.y += v.y * dt; if (p.y < r) { p.y = r; v.y = -v.y * Arena.BallBounceRestitution; if (Mathf.Abs(v.y) < 0.3f) v.y = 0f; v.x *= 0.93f; v.z *= 0.93f; } }
                else { p.y = r; v.y = 0f; }
                float hs = Mathf.Sqrt(v.x * v.x + v.z * v.z);
                if (hs > 1e-6f)
                {
                    bool rolling = p.y <= r + 1e-4f; float linear = rolling ? Arena.BallRollFriction : 0.08f; float dragA = linear + Arena.BallDragK * (rolling ? 1f : 0.35f) * hs;
                    float ux = v.x / hs, uz = v.z / hs; v.x -= dragA * hs * ux * dt; v.z -= dragA * hs * uz * dt;
                    if (Mathf.Abs(sp) > 1e-4f) { float curveA = sp * (rolling ? 1f : 0.55f); v.x += -uz * curveA * dt; v.z += ux * curveA * dt; }
                }
                sp *= Mathf.Exp(-Arena.BallSpinDecay * dt);
                p.x += v.x * dt; p.z += v.z * dt; t += dt;
                if (Mathf.Sign(v.x) != dirSign) break;
                if ((p.x - targetX) * dirSign >= 0f)
                {
                    landingY = p.y; landingZ = p.z;
                    if (p.y >= Arena.GoalHeight || Mathf.Abs(p.z) >= Arena.GoalHalfWidth) return float.PositiveInfinity;
                    return t;
                }
                if (hs < 0.03f && p.y <= r + 1e-4f) break;
            }
            return float.PositiveInfinity;
        }

        // ================= 触球/传球/射门/抢断/扑救 =================
        void SetTouch(GGOPlayerRuntime p, int team, string kind)
        {
            LastTouchId = p != null ? p.Id : null; LastTouchTeam = team;
            Ball.lastTouchId = LastTouchId; Ball.lastTouchTeam = team; Ball.lastTouchKind = kind; Ball.sinceTouch = 0f;
            if (p != null) p.stats.touches++;
        }

        void SetCarrier(GGOPlayerRuntime p, string kind)
        {
            if (p == null) { CarrierId = null; CarrierTeam = -1; return; }
            if (CarrierTeam != p.team) LastTurnoverMs = HalfClockMs;
            CarrierId = p.Id; CarrierTeam = p.team; p.HasBall = true;
            SetTouch(p, p.team, kind);
        }

        public class GGOPassOption
        {
            public string targetId; public V2 aim; public float speed, distance, forward, openness, clearance, risk, score;
            public string passType = "short"; public float lead;
        }

        public List<GGOPassOption> EvaluatePassOptions(GGOPlayerRuntime me, bool forced, bool keeperMode = false)
        {
            var options = new List<GGOPassOption>();
            var team = Teams[me.team]; var opp = Teams[1 - me.team]; var tactic = GGOTactics.Get(team.tacticId);
            int dir = AttackDir(me.team);
            float ps = Arena.PassDistanceScale;
            float passingStyle = team.def != null ? team.def.passingPreference : 1f;
            foreach (var mate in team.players)
            {
                if (mate == me || !mate.isOnField) continue;
                float d0 = V2.Dist(me.pos, mate.pos);
                if (d0 < 0.095f * ps) continue;
                float speedBase = (1.25f + 0.5f * me.card.passing / 100f) * Arena.PassSpeedScale;
                float flight = d0 / (speedBase + d0 * 0.45f * Arena.PassSpeedScale);
                float forward0 = (mate.pos.x - me.pos.x) * dir;
                // V0.4.1 传球类型：短传（安全连接）、直塞（向前打身后）、长传（转移/找远端）。
                string passType = "short";
                if (d0 > 1.0f * ps) passType = "long";
                else if (forward0 > 0.22f * ps && (mate.slot.duty == "striker" || mate.slot.duty == "support" || tactic.counter > 0.4f || tactic.quickPass > 1.2f || tactic.centralFocus > 0.3f)) passType = "through";
                float leadFactor = passType == "through" ? 0.75f : passType == "long" ? 0.55f : 0.35f;
                float leadCap = passType == "through" ? 0.48f * ps : passType == "long" ? 0.38f * ps : 0.22f * ps;
                float lead = M.Clamp(flight * leadFactor, 0f, leadCap);
                V2 aim = mate.pos + mate.vel * lead;
                if (mate.moveTarget.HasValue)
                {
                    V2 mt = mate.moveTarget.Value - mate.pos;
                    if (mt.Length > 0.08f)
                    {
                        V2 desiredVel = mt.Normalized * Mathf.Min(mate.maxSpeed, mt.Length / Mathf.Max(0.12f, flight));
                        aim = mate.pos + desiredVel * lead;
                    }
                }
                if (passType == "through") aim = aim + new V2(dir * 0.16f * ps, 0f);
                else if (passType == "long") aim = aim + new V2(dir * 0.06f * ps, 0f);
                aim = new V2(M.Clamp(aim.x, -Arena.ContainmentHalfL + 0.07f * ps, Arena.ContainmentHalfL - 0.07f * ps), M.Clamp(aim.z, -(Arena.ContainmentHalfW - 0.06f * ps), Arena.ContainmentHalfW - 0.06f * ps));
                float d = V2.Dist(me.pos, aim);
                if (d < 0.1f * ps) continue;
                if (keeperMode && mate.IsKeeper) continue;
                float forward = (aim.x - me.pos.x) * dir;
                float clearance = float.PositiveInfinity;
                V2 pdir = (aim - me.pos).Normalized; V2 pn = V2.Perp(pdir);
                foreach (var o in opp.players)
                {
                    if (o.IsKeeper) continue;
                    V2 rel = o.pos - me.pos; float along = V2.Dot(rel, pdir);
                    if (along < 0.02f * ps || along > d + 0.08f * ps) continue;
                    float lateral = Mathf.Abs(V2.Dot(rel, pn));
                    clearance = Mathf.Min(clearance, Mathf.Max(0f, lateral - 0.052f * ps));
                }
                float markPressure = 0f, closestOpp = 9f;
                foreach (var o in opp.players)
                {
                    float od = V2.Dist(o.pos, aim);
                    if (!o.IsKeeper) closestOpp = Mathf.Min(closestOpp, od);
                    if (od < 0.23f * ps) markPressure += 1f - od / (0.23f * ps);
                }
                float openness = M.Clamp01(closestOpp / (0.38f * ps));
                float laneScore = float.IsInfinity(clearance) ? 1f : M.Clamp01(clearance / (0.13f * ps));
                float risk = M.Clamp01(1f - laneScore * 0.72f - openness * 0.28f + (passType == "through" ? 0.08f : passType == "long" ? 0.05f : -0.04f));
                bool toKeeper = mate.IsKeeper;
                float score = 0f;
                if (keeperMode)
                {
                    score += openness * 1.2f + laneScore * 1.0f + M.Clamp01(forward / (1.2f * ps)) * 0.8f - markPressure * 0.9f - Mathf.Max(0f, d - 0.85f * ps) * 0.75f;
                    if (clearance < 0.055f * ps && d > 0.36f * ps) score -= 1.4f;
                }
                else
                {
                    score += (forward / ps) * 1.72f * tactic.passForward;
                    score += (openness - 0.5f) * 0.52f;
                    score += (laneScore - 0.5f) * 0.8f * tactic.passRisk;
                    score -= markPressure * 0.5f / Mathf.Max(0.55f, tactic.passRisk);
                    score -= Mathf.Max(0f, d - 0.75f * ps) * 0.62f;
                    score -= Mathf.Max(0f, 0.32f * ps - d) * 0.8f;
                    score += ((mate.pos.x * dir) / Arena.ContainmentHalfL) * 0.12f * tactic.passForward;
                    if (toKeeper) score -= 1.4f;
                    if (mate.slot.duty == "striker") score += 0.1f * tactic.passForward;
                    if (tactic.counter > 0.4f && forward > 0.25f * ps) score += 0.55f * tactic.counter * tactic.passForward;
                    if (tactic.wideFocus > 0f) score += 0.34f * tactic.wideFocus * Mathf.Min(1f, Mathf.Abs(mate.pos.z) / (0.45f * ps)) * (forward > 0.03f * ps || Mathf.Abs(me.pos.z) > 0.25f * ps ? 1f : 0.5f);
                    if (tactic.centralFocus > 0f) score += 0.4f * tactic.centralFocus * (1f - Mathf.Min(1f, Mathf.Abs(mate.pos.z) / (0.45f * ps)));
                    if (tactic.quickPass > 1.25f && d < 0.62f * ps) score += 0.2f * (tactic.quickPass - 1f);
                    if (me.pos.x * dir < -Arena.ContainmentHalfL * 0.62f && forward < 0.05f * ps) score -= 0.9f;
                    if (me.pos.x * dir > 1.15f * ps && mate.pos.x * dir > 1.3f * ps) score += 0.35f;
                    // 传球类型化评分：短传奖励安全/快速连接；直塞奖励向前/反击/中路；长传奖励转移/边路宽度。
                    if (passType == "short") score += 0.16f * (1f - risk) + (tactic.quickPass > 1.2f ? 0.12f : 0f);
                    else if (passType == "through") score += 0.22f * tactic.passForward * (mate.slot.duty == "striker" ? 1.2f : 1f) + (tactic.counter > 0.4f ? 0.25f * tactic.counter : 0f) + (tactic.centralFocus > 0.3f ? 0.15f * tactic.centralFocus : 0f) - 0.12f * risk;
                    else score += 0.18f * tactic.passForward + (tactic.wideFocus > 0.3f ? 0.18f * tactic.wideFocus : 0f) - 0.08f * risk;
                    score += (passingStyle - 1f) * 0.35f;
                    // 领队与战阵修正
                    if (me.team == 0 && ActiveLeader != null) score += ActiveLeader.passBias * 0.15f;
                    if (team.activeArray != null) score += team.activeArray.passAccuracyBonus * 0.8f;
                }
                if (forced) score += 0.8f;
                float quick = keeperMode ? 1.25f : tactic.quickPass;
                var arrPass = team.activeArray;
                float speed = M.Clamp((speedBase + d * 0.45f * Arena.PassSpeedScale) * quick * (1f + me.passSpeedBonus) * (1f + (arrPass != null ? arrPass.passSpeedBonus : 0f)), 1.15f * Arena.PassSpeedScale, 3.05f * Arena.PassSpeedScale);
                options.Add(new GGOPassOption { targetId = mate.Id, aim = aim, speed = speed, distance = d, forward = forward, openness = openness, clearance = clearance, risk = risk, score = score, passType = passType, lead = lead });
            }
            options.Sort((a, b) => b.score.CompareTo(a.score));
            return options;
        }

        public void ExecutePass(GGOPlayerRuntime p, bool forced, GGOSkillDef skill = null, GGOPassOption preferred = null)
        {
            if (CarrierId != p.Id || PauseReason != null || Stage != GGOStage.Playing) return;
            bool reverse = skill != null && skill.reversePass;
            // V0.7.5：传球/出脚不再属于原射门 → 连击/连携后续波取消（球权已转移）
            if (PendingPass == null && ComboFollowUpsPending > 0) CancelComboFollowUps();
            var options = EvaluatePassOptions(p, forced, reverse ? false : p.IsKeeper);
            if (options.Count == 0) { if (forced) PushFeed($"{p.Name} 找不到安全的传球点，继续控球", "warn"); return; }
            var best = preferred ?? options[0];
            string passType = string.IsNullOrEmpty(best.passType) ? "short" : best.passType;
            float passing = p.card.passAccuracy / 100f;
            float sigma = Mathf.Max(0.004f, (1f - passing) * 0.045f + best.distance * 0.008f * Arena.PassErrorDistanceScale - p.passAccuracyBonus * 0.06f - (skill != null ? skill.passAccuracyBonus * 0.05f : 0f));
            sigma *= passType == "short" ? 0.88f : passType == "through" ? 1.05f : 1.10f;
            if (reverse) sigma = Mathf.Max(0.004f, sigma - skill.passAccuracyBonus * 0.08f);
            var arrP = Teams[p.team].activeArray;
            if (arrP != null) sigma = Mathf.Max(0.004f, sigma - arrP.passAccuracyBonus * 0.06f - arrP.crossAccuracyBonus * 0.04f);
            float errAngle = Rng.Gaussian() * sigma;
            V2 baseDir = (best.aim - p.pos).Normalized;
            float ca = Mathf.Cos(errAngle), sa = Mathf.Sin(errAngle);
            V2 dir = new V2(baseDir.x * ca - baseDir.z * sa, baseDir.x * sa + baseDir.z * ca);
            Ball.pos = new V3(p.pos.x + dir.x * Arena.BallControlOffset * 1.05f, Arena.BallRadius, p.pos.z + dir.z * Arena.BallControlOffset * 1.05f);
            Ball.vel = new V3(dir.x * best.speed, (best.distance > 0.9f * Arena.PassDistanceScale ? 0.22f : 0.04f) * Arena.ShotLiftScale, dir.z * best.speed);
            Ball.spin = skill != null ? skill.curveAccel * 0.5f * AttackDir(p.team) * Arena.CurveScale : 0f;
            Ball.keeperNoise = 0f;
            SetTouch(p, p.team, "pass");
            p.HasBall = false; CarrierId = null; CarrierTeam = -1;
            p.stats.passes++; Teams[p.team].passes++;
            if (passType == "through") Teams[p.team].throughPasses++;
            else if (passType == "long") Teams[p.team].longPasses++;
            else Teams[p.team].shortPasses++;
            PendingPass = new GGOPendingPass { fromId = p.Id, team = p.team, toId = best.targetId, startedAt = TotalClockMs, skillId = skill != null ? skill.skillId : null, passType = passType };
            ActiveShot = null; LastPasserId = p.Id; LastPassTeam = p.team;
            p.actionLock = Mathf.Max(p.actionLock, 0.15f);
            LastKickAt = ClockMs; LastKickKind = "pass"; LastKickX = p.pos.x; LastKickZ = p.pos.z; LastKickTeam = p.team;
            Emit("pass", p.team, p.Id, $"{p.Name} {PassTypeName(passType)}", skill != null ? skill.skillId : null);
        }

        public static string PassTypeName(string passType)
        {
            return passType == "through" ? "直塞球" : passType == "long" ? "长传球" : "短传";
        }

        public void ExecuteShot(GGOPlayerRuntime p, bool special, GGOSkillDef skill, List<GGOPlayerRuntime> participants)
        {
            if (CarrierId != p.Id || PauseReason != null || Stage != GGOStage.Playing) return;
            int dirSign = AttackDir(p.team);
            float gx = dirSign * Arena.GoalLineX;
            var opp = Teams[1 - p.team];
            GGOPlayerRuntime oppKeeper = null; foreach (var o in opp.players) if (o.IsKeeper) { oppKeeper = o; break; }
            float d = Mathf.Abs(gx - p.pos.x);
            float shooting = p.card.shooting / 100f, accuracy = p.card.shotAccuracy / 100f;
            float kz = oppKeeper != null ? oppKeeper.pos.z : 0f;
            float side = kz > 0.02f ? -1f : kz < -0.02f ? 1f : (p.pos.z >= 0f ? -1f : 1f);
            float goalScale = Arena.GoalHalfWidth / 0.21f;
            // 目标选择：优先打门将反侧/远角；门将居中时按射手站位选择远角，避免固定打同一侧。
            float targetZ = M.Clamp(side * (Arena.GoalHalfWidth * 0.68f) + kz * 0.15f, -(Arena.GoalHalfWidth - 0.06f), Arena.GoalHalfWidth - 0.06f);
            if (p.playerShootUseAim) targetZ = M.Clamp(p.playerShotAimZ, -(Arena.GoalHalfWidth - 0.06f), Arena.GoalHalfWidth - 0.06f);
            float power = skill != null ? skill.powerMultiplier : 1f;
            if (p.playerShootUseAim) power *= p.playerShotPower;
        float speedMult = skill != null ? skill.speedMultiplier : 1f;
        if (skill != null) speedMult *= GGOProficiency.ShotSpeedMultiplier(p.card, skill.skillId);
        // V0.7.5：复制/复刻来的招式按模仿威力缩放（出脚时一次性消费，之后恢复；普通射门不受影响）
        float borrowedShot = p.learnedShotScale > 0f && p.learnedShotScale < 0.999f ? p.learnedShotScale : 1f;
        if (borrowedShot < 0.999f) { power *= borrowedShot; speedMult *= 0.6f + 0.4f * borrowedShot; p.learnedShotScale = 1f; }
            var arrShot = Teams[p.team].activeArray; var arrOpp = Teams[1 - p.team].activeArray;
            float speed = (1.95f + 0.74f * shooting + 0.4f * p.card.strength / 100f) * power * speedMult * (1.06f - M.Clamp(d / (3.2f * Arena.ShotDistanceScale), 0f, 0.24f)) * (1f + (arrShot != null ? arrShot.shotPowerBonus : 0f)) * Arena.ShotSpeedScale;
            float nearestOpp = NearestOppDist(p, opp.players);
            float pressure = nearestOpp < 0.15f * Arena.AiDistanceScale ? 0.55f : nearestOpp < 0.28f * Arena.AiDistanceScale ? 0.25f : 0f;
            int blockers = 0;
            foreach (var o in opp.players) if (!o.IsKeeper && V2.Dist(o.pos, p.pos) < 0.45f * Arena.AiDistanceScale && (o.pos.x - p.pos.x) * dirSign > 0.02f) blockers++;
            pressure += Mathf.Min(0.25f, blockers * 0.08f);
            float motionPenalty = M.Clamp01(p.vel.Length / Mathf.Max(0.1f, p.maxSpeed)) * 0.018f;
        float sniperAssist = (p.sniperAccuracyUntil > ClockMs && p.sniperAccuracyBonus > 0f) ? p.sniperAccuracyBonus * 0.004f : 0f;
            float sigma = Mathf.Max(0.004f, (1f - accuracy) * 0.102f + d * 0.036f * Arena.ShotDistanceScale + pressure * 0.05f + motionPenalty - (skill != null ? (skill.accuracyBonus + GGOProficiency.ShotAccuracyBonus(p.card, skill.skillId)) * 0.004f : 0f) - p.shotAccuracyBonus * 0.004f - sniperAssist);
            if (p.playerShootUseAim) { sigma *= 1.18f - 0.28f * p.playerShotCharge; if (p.vel.Length > p.maxSpeed * 0.45f) sigma *= 1.12f; }
            if (arrShot != null) sigma = Mathf.Max(0.004f, sigma - arrShot.shotAccuracyBonus * 0.05f);
            if (arrOpp != null) sigma += arrOpp.opponentShotAccuracyPenalty * 0.08f;
            sigma = Mathf.Max(0.004f, sigma * 1.18f);
            float err = Rng.Gaussian() * sigma * 0.55f;
            float aimZ = M.Clamp(targetZ + err, -(Arena.GoalHalfWidth + 0.07f * goalScale), Arena.GoalHalfWidth + 0.07f * goalScale);
            V2 aim = new V2(gx, aimZ);
            V2 dir = (aim - p.pos).Normalized;
            float lift = (0.06f + 0.11f * shooting + 0.05f * accuracy + 0.04f * M.Clamp01(d / (2.5f * Arena.ShotDistanceScale)) + (skill != null ? skill.lift : 0f)) * Arena.ShotLiftScale;
            // V0.7.5：高空/连携射门（剑道连击波/火狮爪阵/蜂群）真实自定义起脚垂直速度与水平速度缩放，改变抛物线顶高与滞空
            if (skill != null && skill.launchHorizontalScale > 0f && skill.launchHorizontalScale < 0.999f) speed *= skill.launchHorizontalScale;
            if (skill != null && skill.launchVY > 0f) lift = skill.launchVY;
            float spin = 0f;
            if (skill != null && Mathf.Abs(skill.curveAccel) > 0.001f)
            {
                float zSign = Mathf.Abs(p.pos.z) < 0.02f ? side : Mathf.Sign(p.pos.z);
            spin = -zSign * Mathf.Abs(skill.curveAccel) * dirSign * Arena.CurveScale * GGOProficiency.CurveBonus(p.card, skill.skillId);
            }
            Ball.pos = new V3(p.pos.x + dir.x * Arena.BallControlOffset * 1.1f, Arena.BallRadius, p.pos.z + dir.z * Arena.BallControlOffset * 1.1f);
            Ball.vel = new V3(dir.x * speed, lift, dir.z * speed);
            Ball.spin = spin; Ball.keeperNoise = 0f;
            SetTouch(p, p.team, skill != null ? "skill" : "shot");
            p.HasBall = false; CarrierId = null; CarrierTeam = -1;
            float ly, lz; float tHit = PredictBallAtX(Ball.pos, Ball.vel, Ball.spin, gx, out ly, out lz);
            bool onTarget = float.IsFinite(tHit) && Mathf.Abs(lz) < Arena.GoalHalfWidth && ly < Arena.GoalHeight;
            p.stats.shots++; if (onTarget) p.stats.shotsOnTarget++;
            Teams[p.team].shots++; if (onTarget) Teams[p.team].shotsOnTarget++;
            ActiveShot = new GGOActiveShot { shooterId = p.Id, team = p.team, skillId = skill != null ? skill.skillId : null, onTarget = onTarget, special = skill != null, combo = skill != null && skill.skillType == GGOSkillType.Combo, humanMachine = skill != null && skill.skillType == GGOSkillType.HumanMachine, keeperPenalty = skill != null ? skill.keeperReactionPenalty : 0f, power = power, knockback = skill != null ? skill.knockback * Arena.SkillKnockbackScale : 0f, startedAt = TotalClockMs, dropGravity = skill != null && skill.launchVY > 0f && skill.launchExtraGravity > 0f ? skill.launchExtraGravity : (skill != null ? Mathf.Max(0f, skill.dropGravity) : 0f), bounceDamp = skill != null ? Mathf.Max(0f, skill.bounceDamp) : 0f, bounceSideKick = skill != null ? skill.bounceSideKick : 0f, bounceVYScale = skill != null && skill.bounceVYScale > 0f ? skill.bounceVYScale : 1f, bounceDone = false };
            PendingPass = null; LastPasserId = null;
            // V0.7.5：连击/连携射门后续波排队（只有门将脱手扑出或球被封阻改变方向时才会触发；抱球/进球即取消）
            if (skill != null && skill.multiHitFollowUps > 0) { ComboFollowUpsPending = skill.multiHitFollowUps; ComboWavesDone = 0; ComboWavesTotal = skill.multiHitFollowUps; ComboFollowUpSkillId = skill.skillId; ComboFollowUpShooterId = p.Id; ComboFollowUpTeam = p.team; ComboWaveArmed = false; ComboNextWaveAt = ClockMs + Mathf.Max(0.10f, skill.multiHitIntervalSeconds) * 1000f; }
            else { CancelComboFollowUps(); }
            p.actionLock = Mathf.Max(p.actionLock, 0.23f);
            if (participants != null) foreach (var q in participants) q.actionLock = Mathf.Max(q.actionLock, 0.2f);
            if (sniperAssist > 0f) { Emit("sniperAssist", p.team, p.Id, $"{p.Name} 借助狙击轨迹路线起脚（射门精度 +{p.sniperAccuracyBonus:0}）", null, false, false, p.pos.x, p.pos.z); }
            LastKickAt = ClockMs; LastKickKind = skill != null ? "skill" : "shot"; LastKickX = p.pos.x; LastKickZ = p.pos.z; LastKickTeam = p.team;
            Emit("shot", p.team, p.Id, $"{p.Name} {(skill != null ? "释放「" + skill.skillName + "」" : "射门")}", skill != null ? skill.skillId : null, skill != null, onTarget, p.pos.x, p.pos.z);
            if (skill != null)
            {
                LastSkillAt = ClockMs; LastSkillName = skill.skillName; LastSkillTeam = p.team; LastSkillX = p.pos.x; LastSkillZ = p.pos.z;
                Emit("skillLaunch", p.team, p.Id, $"「{skill.skillName}」出脚！", skill.skillId, true, onTarget, p.pos.x, p.pos.z);
            }
            if (oppKeeper != null)
            {
                float reflex = oppKeeper.card.reaction / 100f, pos = oppKeeper.card.tacticalAwareness / 100f;
                float readProb = skill != null ? M.Clamp(0.12f + 0.22f * reflex + 0.12f * pos + 0.35f * 0.24f, 0.08f, 0.72f) : 1f;
                bool reads = skill == null || Rng.Next() < readProb;
                if (reads)
                {
                    oppKeeper.keeperReadNoise = (Rng.Next() - 0.5f) * (skill != null ? 0.065f : 0.12f * (1f - reflex)) * Arena.KeeperNoiseScale;
                    oppKeeper.reactUntil = TotalClockMs + Mathf.Max(40f, (skill != null ? 110f : 170f + 70f * (1f - reflex)) - (skill != null ? skill.keeperReactionPenalty * 1000f : 0f) - (arrOpp != null ? arrOpp.keeperReactionBonus * 500f : 0f));
                    if (skill != null) PushFeed($"{opp.def.displayName} 门将 {oppKeeper.Name} 识破了弧线！", "warn");
                }
                else
                {
                    oppKeeper.keeperReadNoise = (Rng.Next() - 0.5f) * 0.28f * Arena.KeeperNoiseScale;
                    oppKeeper.reactUntil = TotalClockMs + Mathf.Max(80f, 300f - skill.keeperReactionPenalty * 1000f);
                    PushFeed($"{opp.def.displayName} 门将 {oppKeeper.Name} 被弧线晃开重心！", "good");
                }
                if (oppKeeper.Id == "chizu_shield" && HumanMachine.ConfidenceMechanic)
                {
                    float cr = HumanMachine.ConfidenceRatio;
                    oppKeeper.keeperReadNoise *= (1.25f - 0.5f * cr);
                    oppKeeper.reactUntil += (0.5f - cr) * 160f;
                }
                if (oppKeeper.blindUntil > TotalClockMs)
                {
                    oppKeeper.keeperReadNoise *= 1.5f;
                    oppKeeper.reactUntil += 250f;
                }
            }
        }

        public void ExecuteSkillShot(GGOPlayerRuntime player, GGOSkillDef skill, List<GGOPlayerRuntime> participants)
        {
            GGOPlayerRuntime kicker = player.HasBall ? player : null;
            if (kicker == null && participants != null) foreach (var p in participants) if (p.HasBall) { kicker = p; break; }
            if (kicker == null) return;
            ExecuteShot(kicker, true, skill, participants);
        }

        public void ExecuteSkillTackle(GGOPlayerRuntime player, GGOSkillDef skill, List<GGOPlayerRuntime> participants)
        {
            GGOPlayerRuntime carrier = CarrierId != null ? FindPlayer(CarrierId) : null;
            if (carrier != null && carrier.team != player.team)
            {
                GGOPlayerRuntime best = null; float bd = float.MaxValue;
                foreach (var p in participants)
                {
                    float d = V2.Dist(p.pos, carrier.pos);
                    if (d < bd) { bd = d; best = p; }
                }
                float range = Arena.TackleRange + skill.tackleRangeBonus * Arena.SkillTackleRangeScale + 0.08f * Arena.SkillTackleRangeScale + (skill.defenseReachMeters > 0f ? skill.defenseReachMeters : 0f);
                if (best != null && bd <= range) { ResolveTackle(best, carrier, skill); return; }
            }
            PushFeed($"{player.Name} 进入「{skill.skillName}」防守姿态，下一次抢断/拦截获得强化。", "info");
        }

        public void TryImmediateKeeperSave(GGOPlayerRuntime keeper, GGOSkillDef skill)
        {
            if (ActiveShot == null || ActiveShot.team == keeper.team) return;
            float ownX = -AttackDir(keeper.team) * Arena.GoalLineX;
            float distLine = Mathf.Abs(ownX - Ball.pos.x);
            float reach = (Arena.KeeperReachBase + Arena.KeeperReachReaction * keeper.card.reaction / 100f + Arena.KeeperReachAgility * keeper.card.agility / 100f + Arena.KeeperReachBonus + skill.saveReachBonus * Arena.KeeperReachScale);
            if (distLine < Arena.KeeperSaveZone && Mathf.Abs(keeper.pos.z - Ball.pos.z) < reach && Ball.pos.y < Arena.KeeperSaveHeight)
                SaveByKeeper(keeper, skill, Rng.Next());
            else PushFeed($"{keeper.Name} 进入「{skill.skillName}」守门姿态，准备扑救下一脚射门。", "info");
        }

        void ResolveTackle(GGOPlayerRuntime tackler, GGOPlayerRuntime holder, GGOSkillDef skill)
        {
            if (holder == null || tackler == null || holder.team == tackler.team) return;
            if (holder.feintUntil > ClockMs) { tackler.tackleCooldown = 0.8f; Emit("tackle", tackler.team, tackler.Id, $"{holder.Name} 假动作闪开抢断", null, false, false, holder.pos.x, holder.pos.z); return; }
            float chance = 0.18f + 0.55f * tackler.card.tackling / 100f + 0.25f * tackler.card.strength / 100f - 0.45f * holder.card.dribbling / 100f - 0.2f * holder.card.ballControl / 100f + tackler.tackleSuccessBonus - holder.tackleResistance + (skill != null ? skill.tackleSuccessBonus : 0f) + (tackler.activeDefense != null ? tackler.activeDefense.tackleSuccessBonus : 0f);
            // 实时接管手动抢断：玩家主动选择时机与方向，给予小幅操作奖励（AI 抢断不受影响）。
            if (tackler.controlState == GGOControlState.PlayerControlled) chance += 0.18f;
            var arrT = Teams[tackler.team].activeArray; if (arrT != null) chance += arrT.tackleSuccessBonus;
            if (tackler.team == 0 && ActiveLeader != null) chance += ActiveLeader.defenseBias * 0.1f;
            var drib = holder.activeDribble;
            if (drib != null)
            {
                if (drib.frontalEvasion > 0f)
                {
                    V2 facing = M.DirFromAngle(holder.heading); V2 toT = (tackler.pos - holder.pos).Normalized;
                    if (V2.Dot(facing, toT) > 0.25f) chance *= 1f - drib.frontalEvasion;
                }
                if (drib.closeEvasion > 0f && V2.Dist(holder.pos, tackler.pos) < 0.14f) chance *= 1f - drib.closeEvasion;
            }
            chance = M.Clamp(chance, 0.05f, 0.95f);
            tackler.stats.tackles++; Teams[tackler.team].tackles++;
            if (Rng.Next() < chance)
            {
                tackler.stats.tacklesWon++; Teams[tackler.team].tacklesWon++;
                holder.HasBall = false; holder.shield = 0f; holder.actionLock = Mathf.Max(holder.actionLock, 0.17f);
                float knock = skill != null ? skill.knockback * Arena.SkillKnockbackScale : 0f;
                bool poke = knock > 0.01f || Rng.Next() < 0.32f;
                if (poke)
                {
                    CarrierId = null; CarrierTeam = -1; Ball.lastTouchKind = "loose"; Ball.lastTouchId = tackler.Id; Ball.lastTouchTeam = tackler.team;
                    Ball.pos = new V3(holder.pos.x + (Rng.Next() - 0.5f) * 0.1f, Arena.BallRadius, holder.pos.z + (Rng.Next() - 0.5f) * 0.1f);
                    Ball.vel = new V3(AttackDir(tackler.team) * (0.25f + 0.35f * Rng.Next() + knock), 0.05f, (Rng.Next() - 0.5f) * 0.7f);
                    Ball.sinceTouch = 0f; LastTurnoverMs = HalfClockMs;
                }
                else
                {
                    tackler.pos = V2.Lerp(tackler.pos, holder.pos, 0.22f);
                    SetCarrier(tackler, "dribble"); tackler.shield = 0.38f; tackler.tackleCooldown = 0.9f;
                    Ball.vel = new V3(0, 0, 0); Ball.sinceTouch = 0f;
                }
                tackler.tackleCooldown = Mathf.Max(tackler.tackleCooldown, 0.55f);
                Emit("tackle", tackler.team, tackler.Id, $"{tackler.Name} 抢断 {holder.Name} 成功！", skill != null ? skill.skillId : null, skill != null, false, holder.pos.x, holder.pos.z);
                PushFeed($"{tackler.Name} 抢断成功！从 {holder.Name} 脚下夺回球权。", tackler.team == 0 ? "good" : "warn");
                HumanMachine.AddSync(tackler.Id, 4f); BattleArrays.AddEnergy(this, tackler.team, 5f);
                if (skill != null) { LastSkillAt = ClockMs; LastSkillName = skill.skillName; LastSkillTeam = tackler.team; LastSkillX = tackler.pos.x; LastSkillZ = tackler.pos.z; }
            }
            else
            {
                float foulChance = FoulsEnabled ? M.Clamp(0.06f * GGOTactics.Get(Teams[tackler.team].tacticId).tackleAggression * (1f - (tackler.team == 0 && ActiveLeader != null ? ActiveLeader.discipline : 0f)), 0.02f, 0.2f) : 0f;
                if (Rng.Next() < foulChance)
                {
                    Emit("foul", tackler.team, tackler.Id, $"{tackler.Name} 鲁莽抢断放倒 {holder.Name}，判{Teams[holder.team].def.displayName}任意球", null, false, false, holder.pos.x, holder.pos.z);
                    PushFeed($"哨响！{tackler.Name} 鲁莽抢断放倒 {holder.Name}，判{Teams[holder.team].def.displayName}任意球", "warn");
                    tackler.foulLock = 1.1f; holder.foulLock = 0.26f; holder.shield = 0f;
                    Teams[tackler.team].fouls++; Teams[holder.team].freeKicks++;
                    freeKick = new FreeKickState { team = holder.team, x = M.Clamp(holder.pos.x, -Arena.ContainmentHalfL + 0.12f, Arena.ContainmentHalfL - 0.12f), z = M.Clamp(holder.pos.z, -(Arena.ContainmentHalfW - 0.12f), Arena.ContainmentHalfW - 0.12f), untilMs = Config.freeKickMs };
                    PauseReason = "foul"; CarrierId = null; CarrierTeam = -1; holder.HasBall = false;
                }
                else
                {
                    holder.actionLock = Mathf.Max(holder.actionLock, 0.09f); holder.shield = Mathf.Max(holder.shield, 0.24f); tackler.tackleCooldown = 0.76f; tackler.actionLock = Mathf.Max(tackler.actionLock, 0.12f);
                    Emit("tackle", tackler.team, tackler.Id, $"{tackler.Name} 抢断未果", null, false, false, holder.pos.x, holder.pos.z);
                }
            }
        }

        void ResolveBallInteractions(float dt)
        {
            if (CarrierId == null)
            {
                TryBlockShots();
                TryKeeperSaves();
                float speed = Mathf.Sqrt(Ball.vel.x * Ball.vel.x + Ball.vel.z * Ball.vel.z);
                float touchRadius = Ball.pos.y <= Arena.BallRadius * 3.4f ? Arena.BallTouchRadius : Arena.BallTouchRadius * 0.6f;
                GGOPlayerRuntime best = null; float bd = float.MaxValue;
                foreach (var p in AllPlayers())
                {
                    if (!p.isOnField || p.actionLock > 0.18f || p.foulLock > 0f) continue;
                    if (p.Id == Ball.lastTouchId && Ball.sinceTouch < 0.16f) continue;
                    float d = V2.Dist(p.pos, new V2(Ball.pos.x, Ball.pos.z));
                    bool reachable = p.IsKeeper ? Ball.pos.y <= Arena.GoalHeight : Ball.pos.y <= Arena.BallRadius * 3.8f;
                    var arrReach = Teams[p.team].activeArray;
                    if (!reachable || d > touchRadius + (p.IsKeeper ? Arena.BallTouchRadius * 0.25f : 0f) + (arrReach != null ? arrReach.interceptionRadiusBonus * 0.5f : 0f) + ActiveInterceptReachBonus(p)) continue;
                    if (d < bd) { bd = d; best = p; }
                }
                if (best != null)
                {
                    string kind = Ball.lastTouchKind;
                    if (speed < 0.5f * Arena.BallSpeedScale)
                    {
                        if (kind == "pass") ResolvePlayerBallTouch(best, false);
                        else if (kind == "dribble" || kind == "loose" || kind == "deflect" || kind == "clear" || kind == "keeper") GainLooseBall(best, false);
                        else { ActiveShot = null; GainLooseBall(best, false); }
                    }
                    else ResolvePlayerBallTouch(best, true);
                }
            }
            else
            {
                var holder = FindPlayer(CarrierId);
                if (holder == null) return;
                if (holder.shield > 0f || holder.debugHold) return;
                var opp = Teams[1 - holder.team];
                foreach (var o in opp.players)
                {
                    if (!o.isOnField || o.actionLock > 0f || o.foulLock > 0f || o.tackleCooldown > 0f) continue;
                    float d = V2.Dist(o.pos, holder.pos);
                    var arrD = Teams[o.team].activeArray;
                    float range = Arena.TackleRange + o.tackleRangeBonus + (arrD != null ? arrD.tackleRangeBonus : 0f);
                    if (d > range) continue;
                    float attempt = AutoTackleAttemptChance(o);
                    if (Rng.Next() < attempt)
                    {
                        o.tackleCooldown = 0.52f;
                        ResolveTackle(o, holder, null);
                        if (CarrierId != holder.Id) break;
                    }
                }
            }
        }

        void ResolvePlayerBallTouch(GGOPlayerRuntime p, bool wasFlying)
        {
            float speed = Mathf.Sqrt(Ball.vel.x * Ball.vel.x + Ball.vel.z * Ball.vel.z);
            string kind = Ball.lastTouchKind; int lastTeam = Ball.lastTouchTeam;
            if (p.IsKeeper && Ball.pos.y <= Arena.GoalHeight)
            {
                if ((kind == "shot" || kind == "skill") && lastTeam != p.team && ActiveShot != null && ActiveShot.team != p.team) { SaveByKeeper(p, null, Rng.Next()); return; }
                if (Rng.Next() < 0.6f) { SetTouch(p, p.team, "loose"); GainLooseBall(p, true); }
                else { DeflectBall(p, speed); }
                return;
            }
            if (lastTeam == p.team)
            {
                if (kind == "pass") { GainFromPassTouch(p); return; }
                if (kind == "shot" || kind == "skill") { if (Rng.Next() < 0.5f) DeflectBall(p, speed); return; }
                return;
            }
            if (kind == "shot" || kind == "skill")
            {
                bool isSkill = kind == "skill";
                float blockP = isSkill ? 0.16f : 0.42f;
                if (Rng.Next() < blockP && Ball.pos.y < 0.1f) { Emit("hit", p.team, p.Id, $"{p.Name} 封堵射门", null, false, false, Ball.pos.x, Ball.pos.z); DeflectBall(p, speed); if (ActiveShot != null) ActiveShot.onTarget = false; }
                return;
            }
            if (kind == "pass")
            {
                float interceptSkill = p.card.interception / 100f * 0.55f + p.card.tacticalAwareness / 100f * 0.25f + p.card.agility / 100f * 0.2f;
                var arrInt = Teams[p.team].activeArray;
                // 慢速传球更容易被拦截，但原概率对慢球叠加过高；下调基础/技术/速度项，保留站位与拦截技能差异。
                float catchP = AutoInterceptCatchChance(p, speed, arrInt);
                if (Rng.Next() < catchP) GainFromInterception(p); else DeflectBall(p, speed);
                return;
            }
            if (Rng.Next() < 0.45f) GainLooseBall(p, true); else DeflectBall(p, speed);
        }

        /// <summary>V0.7.4 阶段4：防守绝招在来球判定中的额外物理触及半径（米）：拦截半径加成 + 技能 defenseReachMeters。</summary>
        public float ActiveInterceptReachBonus(GGOPlayerRuntime p)
        {
            if (p == null) return 0f;
            return p.interceptRadiusBonus + (p.activeDefense != null ? Mathf.Max(0f, p.activeDefense.defenseReachMeters) : 0f);
        }

        /// <summary>V0.7.4：无球防守者每 tick 的自动抢断尝试概率（含 全弯月扫堂/弯月扫堂腿 的频次增强，仅 autoIntercept 生效）。</summary>
        public float AutoTackleAttemptChance(GGOPlayerRuntime o)
        {
            bool defenseSkill = o.activeDefense != null && o.autoIntercept;
            float autoTackleBoost = defenseSkill ? 1f + Mathf.Max(0f, o.activeDefense.defenseAutoTackleSeconds) : 1f;
            return M.Clamp01((0.34f + 0.55f * o.card.tackling / 100f + 0.25f * (o.card.playerType == "防守型" ? 0.15f : 0f)) * 0.085f * autoTackleBoost * (o.intent != null && o.intent.type == GGOCommandType.Tackle ? 1.3f : 1f) * (0.85f + 0.15f * (Teams[o.team].def != null ? Teams[o.team].def.defenseAggression : 1f)) * GGOTactics.Get(Teams[o.team].tacticId).tackleAggression);
        }

        /// <summary>V0.7.4：拦截传球时的真实截断概率（含全弯月扫堂/弯月扫堂腿的接球加成；不用防守技能时与旧版一致）。</summary>
        public float AutoInterceptCatchChance(GGOPlayerRuntime p, float speed, GGOBattleArrayDef arrInt = null)
        {
            float interceptSkill = p.card.interception / 100f * 0.55f + p.card.tacticalAwareness / 100f * 0.25f + p.card.agility / 100f * 0.2f;
            bool defenseSkill = p.activeDefense != null && p.autoIntercept;
            float defenseCatch = 0f; if (defenseSkill) defenseCatch = Mathf.Max(0f, p.activeDefense.defenseInterceptCatchBonus) * (0.6f + 0.4f * p.card.interception / 100f);
            return M.Clamp(0.03f + 0.16f * interceptSkill + (speed < 1.7f * Arena.BallSpeedScale ? 0.08f : 0f) - speed * 0.012f + (arrInt != null ? arrInt.interceptionRadiusBonus * 1.5f : 0f) + defenseCatch, 0.02f, defenseSkill ? 0.55f : 0.32f);
        }
        void DeflectBall(GGOPlayerRuntime p, float speed)
        {
            V2 d = new V2(Ball.pos.x - p.pos.x, Ball.pos.z - p.pos.z);
            if (d.Length < 1e-4f) d = new V2(Rng.Next() - 0.5f, Rng.Next() - 0.5f);
            V2 n = d.Normalized;
            float outSpeed = Mathf.Max(0.45f, Mathf.Min(speed * 0.45f, 1.5f)) * (0.65f + 0.35f * Rng.Next());
        if (p.activeDefense != null && p.autoIntercept && p.activeDefense.knockback > 0f) outSpeed += p.activeDefense.knockback * Arena.SkillKnockbackScale * 0.5f; // V0.7.4 防守绝招扫出球更远（弯月扫堂/全弯月扫堂）
            Ball.vel = new V3(n.x * outSpeed + (Rng.Next() - 0.5f) * 0.5f, Mathf.Max(Ball.vel.y, 0.12f + Rng.Next() * 0.2f), n.z * outSpeed + (Rng.Next() - 0.5f) * 0.5f);
            Ball.spin *= 0.2f; Ball.lastTouchId = p.Id; Ball.lastTouchTeam = p.team; Ball.lastTouchKind = "deflect"; Ball.sinceTouch = 0f; Ball.keeperNoise = 0f;
            p.stats.touches++; p.actionLock = Mathf.Max(p.actionLock, 0.09f);
            if (PendingPass != null && PendingPass.team != p.team) FailPass(p.Id);
        }

        void GainFromPassTouch(GGOPlayerRuntime p)
        {
            Ball.vel = new V3(0, 0, 0); Ball.spin = 0f;
            SetCarrier(p, "dribble"); p.shield = 0.32f; p.energy = Mathf.Min(100f, p.energy + 3f);
            if (PendingPass != null && PendingPass.team == p.team)
            {
                string receivedType = string.IsNullOrEmpty(PendingPass.passType) ? "short" : PendingPass.passType;
                Teams[p.team].passesCompleted++; p.stats.passesCompleted++;
                var passer = FindPlayer(PendingPass.fromId); if (passer != null) passer.stats.passesCompleted++;
                Emit("passComplete", p.team, p.Id, $"{p.Name} 接到传球");
                if (PendingPass.fromId != p.Id) LastPasserId = PendingPass.fromId;
                HumanMachine.AddSync(p.Id, 2f); if (passer != null) HumanMachine.AddSync(passer.Id, 2f);
                BattleArrays.AddEnergy(this, p.team, 3f);
                PendingPass = null;
                // 接球后的下一步决策：缩短思考间隔，按来球类型立即观察射门/回做/继续推进。
                p.nextThinkAt = Mathf.Min(p.nextThinkAt, ClockMs + 60f);
                p.reason = receivedType == "through" ? "接到直塞 → 立即观察射门/继续推进" : receivedType == "long" ? "接到长传 → 观察落点与下一步出球" : "接到短传 → 观察回做/转移/继续带球";
            }
        }

        void GainFromInterception(GGOPlayerRuntime p)
        {
            Ball.vel = new V3(0, 0, 0); Ball.spin = 0f;
            SetCarrier(p, "dribble"); p.shield = 0.36f; p.energy = Mathf.Min(100f, p.energy + 6f);
            p.stats.interceptions++; Teams[p.team].interceptions++;
            CancelComboFollowUps(); // V0.7.5：球被控制（拦截/接住）后不追加连击后续波
            if (PendingPass != null && PendingPass.team != p.team)
            {
                string from = PendingPass.fromId; FailPass(p.Id);
                Emit("intercept", p.team, p.Id, $"{p.Name} 拦截传球", null, false, false, p.pos.x, p.pos.z);
                PushFeed($"漂亮的拦截！{p.Name} 读懂了传球线路。", p.team == 0 ? "good" : "warn");
                HumanMachine.AddSync(p.Id, 5f); BattleArrays.AddEnergy(this, p.team, 5f);
            }
            ActiveShot = null;
        }

        void GainLooseBall(GGOPlayerRuntime p, bool fromKeeper)
        {
            Ball.vel = new V3(0, 0, 0); Ball.spin = 0f;
            SetCarrier(p, "dribble"); p.shield = 0.3f; p.energy = Mathf.Min(100f, p.energy + 2f);
            CancelComboFollowUps(); // V0.7.5：有人控制住球后不追加连击后续波
            if (PendingPass != null && PendingPass.team != p.team) FailPass(p.Id);
            ActiveShot = null;
        }

        void FailPass(string byOpponentId)
        {
            if (PendingPass == null) return;
            var pp = PendingPass; PendingPass = null;
            Emit("passLost", pp.team, pp.fromId, "传球被断");
            var from = FindPlayer(pp.fromId);
            if (pp.team == 0) PushFeed($"传球被断：{from?.Name} 的传球被对手破坏", "warn");
        }

        /// <summary>V0.7.5 阶段4：连击/连携后续波取消（门将抱住、进球、开球、有效封阻/拦截改变球权时）。</summary>
        public void CancelComboFollowUps()
        {
            ComboFollowUpsPending = 0; ComboWavesDone = 0; ComboWavesTotal = 0; ComboNextWaveAt = 0f; ComboWaveArmed = false;
            ComboFollowUpSkillId = ""; ComboFollowUpShooterId = ""; ComboFollowUpTeam = -1;
        }

        /// <summary>V0.7.5 阶段4：剑道连击波（二刀流）/火狮爪阵/蜂群连携的真实后续波。
        /// 仅当前一波被门将扑出但脱手（SaveByKeeper 的脱手分支）或射门被封阻改变方向时保留后续波；门将抱住、封阻失败/进球、开球都会取消。
        /// 每一波由原射手在门前危险区重新起脚（沿用同一技能定义，威力略衰减），写入 comboWave 事件并重新进入正常的门将/封阻/进球判定。</summary>
        public void ProcessComboFollowUps()
        {
            if (ComboFollowUpsPending <= 0 || Stage != GGOStage.Playing || PauseReason != null) return;
            if (!ComboWaveArmed || ClockMs < ComboNextWaveAt) return;
            if (CarrierId != null || RestartTimerMs > 0f) { CancelComboFollowUps(); return; }
            var sk = Db.Skill(ComboFollowUpSkillId); var shooter = FindPlayer(ComboFollowUpShooterId);
            if (sk == null || shooter == null || !shooter.isOnField) { CancelComboFollowUps(); return; }
            ComboWaveArmed = false;
            int dir = AttackDir(ComboFollowUpTeam); float gx = dir * Arena.GoalLineX;
            float z = M.Clamp(Ball.pos.z + (Rng.Next() - 0.5f) * 0.30f, -Arena.GoalHalfWidth + 0.10f, Arena.GoalHalfWidth - 0.10f);
            float sx = gx - dir * (0.72f + 0.30f * Rng.Next());
            float decay = ComboWavesDone >= 1 ? 0.93f : 1f;
            float speed = (1.95f + 0.74f * shooter.card.shooting / 100f + 0.4f * shooter.card.strength / 100f) * sk.powerMultiplier * sk.speedMultiplier * Arena.ShotSpeedScale * 0.90f * decay;
            float lift = sk.launchVY > 0f ? sk.launchVY * 0.86f : Mathf.Max(0.08f, sk.lift * Arena.ShotLiftScale);
            Ball.pos = new V3(sx, Arena.BallRadius, z); Ball.vel = new V3(dir * speed, lift, (Rng.Next() - 0.5f) * 0.45f);
            Ball.spin = sk.curveAccel > 0f ? sk.curveAccel * 0.4f * dir * Arena.CurveScale : 0f; Ball.keeperNoise = 0f; Ball.sinceTouch = 0f;
            Ball.lastTouchId = shooter.Id; Ball.lastTouchTeam = ComboFollowUpTeam; Ball.lastTouchKind = "skill";
            PendingPass = null; CarrierId = null; CarrierTeam = -1;
            ActiveShot = new GGOActiveShot { shooterId = shooter.Id, team = ComboFollowUpTeam, skillId = sk.skillId, onTarget = true, special = true, combo = sk.skillType == GGOSkillType.Combo, humanMachine = false, keeperPenalty = sk.keeperReactionPenalty, power = sk.powerMultiplier, knockback = sk.knockback * Arena.SkillKnockbackScale, startedAt = TotalClockMs, dropGravity = sk.launchVY > 0f && sk.launchExtraGravity > 0f ? sk.launchExtraGravity : Mathf.Max(0f, sk.dropGravity), bounceDamp = Mathf.Max(0f, sk.bounceDamp), bounceSideKick = sk.bounceSideKick, bounceVYScale = sk.bounceVYScale > 0f ? sk.bounceVYScale : 1f, bounceDone = false, followUpsLeft = 0 };
            ComboFollowUpsPending--; ComboWavesDone++; ComboNextWaveAt = ClockMs + Mathf.Max(0.10f, sk.multiHitIntervalSeconds) * 1000f;
            Teams[ComboFollowUpTeam].shots++; shooter.stats.shots++; Teams[ComboFollowUpTeam].shotsOnTarget++; shooter.stats.shotsOnTarget++;
            LastSkillAt = ClockMs; LastSkillName = sk.skillName; LastSkillTeam = ComboFollowUpTeam; LastSkillX = shooter.pos.x; LastSkillZ = shooter.pos.z;
            Emit("comboWave", ComboFollowUpTeam, shooter.Id, $"{shooter.Name}「{sk.skillName}」第 {ComboWavesDone + 1} 波连击/连携继续攻门！", sk.skillId, true, true, sx, z);
            PushFeed($"{shooter.Name} 的「{sk.skillName}」第 {ComboWavesDone + 1} 波继续攻门！", ComboFollowUpTeam == 0 ? "good" : "warn");
        }

        /// <summary>熔岩封阻：在有效半径内对进入区域的对方射门进行封堵判定；成功后允许触发反击。</summary>
        void TryBlockShots()
        {
            if (ActiveShot == null) return;
            var shot = ActiveShot;
            foreach (var p in Teams[1 - shot.team].players)
            {
                if (!p.isOnField || p.activeBlock == null || TotalClockMs < p.blockActiveAt) continue;
                float d = V2.Dist(p.pos, new V2(Ball.pos.x, Ball.pos.z));
                if (d > p.blockRadius || Ball.pos.y > Arena.GoalHeight * 0.9f) continue;
                float chance = p.blockSuccessChance;
                if (Rng.Next() < chance)
                {
                    int dir = AttackDir(shot.team);
                    Ball.vel = new V3(-dir * (0.8f + 0.6f * Rng.Next()) * Arena.BallSpeedScale, (0.25f + 0.2f * Rng.Next()) * Arena.ShotLiftScale, (Rng.Next() - 0.5f) * 1.2f * Arena.BallSpeedScale);
                    Ball.spin = 0f; Ball.lastTouchId = p.Id; Ball.lastTouchTeam = p.team; Ball.lastTouchKind = "deflect"; Ball.sinceTouch = 0f;
                    ActiveShot = null; PendingPass = null; CarrierId = null; CarrierTeam = -1;
                    Teams[p.team].counterBoostUntil = TotalClockMs + 4000f;
                    // V0.7.5：被封阻改变方向且未形成控球 → 带后续波的连击/连携射门可继续下一波；封阻失败或对手控制球会另行取消
                    if (ComboFollowUpsPending > 0) { ComboWaveArmed = true; ComboNextWaveAt = ClockMs + Mathf.Max(0.10f, Db.Skill(ComboFollowUpSkillId) != null ? Db.Skill(ComboFollowUpSkillId).multiHitIntervalSeconds : 0.16f) * 1000f; }
                    HumanMachine.AddSync(p.Id, 5f); BattleArrays.AddEnergy(this, p.team, 5f);
                    Emit("block", p.team, p.Id, $"熔岩封阻成功！{p.Name} 封堵了对方射门，反击机会！", p.activeBlock.skillId, true, false, p.pos.x, p.pos.z);
                    PushFeed($"熔岩封阻成功！{p.Name} 封堵射门，{Teams[p.team].def.displayName} 获得反击机会。", "good");
                }
                else
                {
                    Emit("blockFail", p.team, p.Id, $"熔岩封阻未成功：{p.Name} 未能封住来球", p.activeBlock.skillId, true);
                    PushFeed($"熔岩封阻未成功：{p.Name} 未能封住来球。", "warn");
                }
                p.activeBlock = null; p.blockUntil = 0f; p.blockRadius = 0f; p.blockActiveAt = 0f; p.blockSuccessChance = 0f;
                return;
            }
        }

        void TryKeeperSaves()
        {
            if (ActiveShot == null) return;
            string kind = Ball.lastTouchKind;
            if (kind != "shot" && kind != "skill") return;
            var defTeam = Teams[1 - ActiveShot.team];
            GGOPlayerRuntime keeper = null; foreach (var p in defTeam.players) if (p.IsKeeper) { keeper = p; break; }
            if (keeper == null) return;
            int dir = AttackDir(ActiveShot.team);
            float ownX = dir * Arena.GoalLineX;
            if (Ball.vel.x * dir < 0f) return;
            if (keeper.activeKeeper != null && keeper.activeKeeper.coverageRadius > 0.01f && TotalClockMs >= keeper.keeperActiveAt)
            {
                float coverDist = V2.Dist(keeper.pos, new V2(Ball.pos.x, Ball.pos.z));
                if (coverDist <= keeper.activeKeeper.coverageRadius * Arena.SkillCoverageRadiusScale && Ball.pos.y <= keeper.activeKeeper.jumpHeight * Arena.SkillJumpHeightScale + 0.12f)
                {
                    ResolveShieldSave(keeper, keeper.activeKeeper);
                    return;
                }
            }
            float distLine = Mathf.Abs(ownX - Ball.pos.x);
            bool blinded = keeper.blindUntil > TotalClockMs;
            float reach = (Arena.KeeperReachBase + Arena.KeeperReachReaction * keeper.card.reaction / 100f + Arena.KeeperReachAgility * keeper.card.agility / 100f + Arena.KeeperReachBonus + keeper.activeSaveReachBonus) * (blinded ? 0.55f : 1f);
            float keeperBallDist = V2.Dist(keeper.pos, new V2(Ball.pos.x, Ball.pos.z));
            if (distLine > Arena.KeeperSaveZone && keeperBallDist > Arena.KeeperSaveZone) return;
            float dz = Mathf.Abs(keeper.pos.z - Ball.pos.z);
            // 按射门高度选择扑救：高球/贴地低球的有效覆盖略降，门将仍以站位/预判/反应为主。
            float heightFactor = Ball.pos.y > Arena.KeeperSaveHeight ? 0.78f : Ball.pos.y < Arena.BallRadius * 1.5f ? 0.90f : 1f;
            float effectiveReach = reach * heightFactor;
            if (dz < effectiveReach && distLine < Arena.KeeperSaveZone && keeperBallDist < Arena.KeeperSaveZone + 0.10f)
            {
                float speed = Mathf.Sqrt(Ball.vel.x * Ball.vel.x + Ball.vel.z * Ball.vel.z);
                bool isSkill = kind == "skill";
                float secure = M.Clamp(0.62f - speed * 0.06f / Arena.BallSpeedScale - (isSkill ? 0.22f : 0f) + 0.25f * keeper.card.ballControl / 100f + 0.1f * keeper.card.reaction / 100f + 0.12f * keeper.card.goalkeeping / 100f + keeper.activeSaveSuccessBonus - (blinded ? 0.25f : 0f) + (keeper.Id == "chizu_shield" && HumanMachine.ConfidenceMechanic ? (HumanMachine.ConfidenceRatio - 0.5f) * 0.25f : 0f) - (heightFactor < 1f ? 0.08f : 0f), 0.05f, 0.95f);
                SaveByKeeper(keeper, null, secure);
            }
        }

        void SaveByKeeper(GGOPlayerRuntime keeper, GGOSkillDef skill, float secureRoll)
        {
            var shot = ActiveShot;
            keeper.stats.saves++; Teams[keeper.team].saves++;
            LastSaveAt = ClockMs; LastSaveTeam = keeper.team;
            Emit("save", keeper.team, keeper.Id, $"{keeper.Name} 扑出{(shot != null && shot.special ? "绝招" : "射门")}！", shot != null ? shot.skillId : null, shot != null && shot.special, false, keeper.pos.x, keeper.pos.z);
            PushFeed($"{Teams[keeper.team].def.displayName} 门将 {keeper.Name} 扑出了{(shot != null && shot.special ? "绝招重炮" : "射门")}！", keeper.team == 0 ? "good" : "warn");
            HumanMachine.AddSync(keeper.Id, 5f); BattleArrays.AddEnergy(this, keeper.team, 5f);
            if (keeper.Id == "chizu_shield") HumanMachine.AddConfidence(6f);
            float r = secureRoll;
            PendingPass = null; ActiveShot = null;
            if (r > 0.55f)
            {
                Ball.vel = new V3(0, 0, 0); Ball.spin = 0f; SetCarrier(keeper, "dribble"); keeper.shield = 0.45f; LastTurnoverMs = HalfClockMs;
                CancelComboFollowUps(); // V0.7.5：门将稳稳抱住 → 连击/连携后续波取消
            }
            else
            {
                int dir = shot != null ? AttackDir(shot.team) : -AttackDir(keeper.team);
                Ball.vel = new V3(-dir * (0.65f + 0.9f * Rng.Next()) * Arena.BallSpeedScale, (0.22f + 0.25f * Rng.Next()) * Arena.ShotLiftScale, (keeper.pos.z >= 0f ? -1f : 1f) * (0.35f + 0.85f * Rng.Next()) * Arena.BallSpeedScale);
                Ball.spin = 0f; Ball.lastTouchId = keeper.Id; Ball.lastTouchTeam = keeper.team; Ball.lastTouchKind = "deflect"; Ball.sinceTouch = 0f; Ball.keeperNoise = 0f;
                keeper.stats.touches++; keeper.actionLock = Mathf.Max(keeper.actionLock, 0.22f);
                CarrierId = null; CarrierTeam = -1;
                // V0.7.5：门将脱手 → 若母球是带后续波的连击/连携射门，允许下一波继续攻门（由 ProcessComboFollowUps 在间隔后执行）
                if (ComboFollowUpsPending > 0) { ComboWaveArmed = true; ComboNextWaveAt = ClockMs + Mathf.Max(0.10f, Db.Skill(ComboFollowUpSkillId) != null ? Db.Skill(ComboFollowUpSkillId).multiHitIntervalSeconds : 0.16f) * 1000f; }
            }
            keeper.activeKeeper = null; keeper.keeperUntil = 0f; keeper.activeSaveReachBonus = 0f; keeper.activeSaveSuccessBonus = 0f;
        }

        /// <summary>神盾三档判定：完美（挡出危险区域）/普通（改变方向落门前或侧方）/失败（仍进或二次进攻）。</summary>
        void ResolveShieldSave(GGOPlayerRuntime keeper, GGOSkillDef skill)
        {
            var shot = ActiveShot;
            float roll = Rng.Next(); float chance = keeper.shieldSuccessChance;
            int dir = shot != null ? AttackDir(shot.team) : -AttackDir(keeper.team);
            keeper.stats.saves++; Teams[keeper.team].saves++;
            LastSaveAt = ClockMs; LastSaveTeam = keeper.team;
            PendingPass = null;
            if (roll < chance * 0.4f)
            {
                // 完美神盾：挡出危险区域
                Ball.vel = new V3(-dir * (1.5f + 0.5f * Rng.Next()) * Arena.BallSpeedScale, (0.35f + 0.2f * Rng.Next()) * Arena.ShotLiftScale, (keeper.pos.z >= 0f ? -1f : 1f) * (0.5f + 0.6f * Rng.Next()) * Arena.BallSpeedScale);
                Ball.spin = 0f; Ball.lastTouchId = keeper.Id; Ball.lastTouchTeam = keeper.team; Ball.lastTouchKind = "deflect"; Ball.sinceTouch = 0f; Ball.keeperNoise = 0f;
                ActiveShot = null; CarrierId = null; CarrierTeam = -1;
                CancelComboFollowUps(); // V0.7.5：神盾完美挡出危险区域，连击后续波终止
                if (skill.confidenceScaling) HumanMachine.AddConfidence(8f); Teams[keeper.team].counterBoostUntil = TotalClockMs + 4000f;
                Emit("save", keeper.team, keeper.Id, $"完美{skill.skillName}！{keeper.Name}展开身体将球挡出危险区域，发动反击", skill.skillId, true, false, keeper.pos.x, keeper.pos.z);
                PushFeed($"完美{skill.skillName}！{keeper.Name}将球挡出危险区域，{Teams[keeper.team].def?.displayName} 获得反击机会。", "good");
            }
            else if (roll < chance)
            {
                // 普通神盾：改变方向，落在门前或侧方
                Ball.vel = new V3(-dir * (0.45f + 0.35f * Rng.Next()) * Arena.BallSpeedScale, (0.22f + 0.2f * Rng.Next()) * Arena.ShotLiftScale, (keeper.pos.z >= 0f ? -1f : 1f) * (0.55f + 0.65f * Rng.Next()) * Arena.BallSpeedScale);
                Ball.spin = 0f; Ball.lastTouchId = keeper.Id; Ball.lastTouchTeam = keeper.team; Ball.lastTouchKind = "deflect"; Ball.sinceTouch = 0f; Ball.keeperNoise = 0f;
                ActiveShot = null; CarrierId = null; CarrierTeam = -1;
                // V0.7.5：普通神盾把球改变方向落在门前/侧方（脱手）→ 带后续波的连击/连携射门可继续下一波，重新进入正常判定
                if (ComboFollowUpsPending > 0) { ComboWaveArmed = true; ComboNextWaveAt = ClockMs + Mathf.Max(0.10f, Db.Skill(ComboFollowUpSkillId) != null ? Db.Skill(ComboFollowUpSkillId).multiHitIntervalSeconds : 0.16f) * 1000f; }
                if (skill.confidenceScaling) HumanMachine.AddConfidence(3f); Teams[keeper.team].counterBoostUntil = TotalClockMs + 2500f;
                Emit("save", keeper.team, keeper.Id, $"普通{skill.skillName}：{keeper.Name}改变来球方向，球落在门前/侧方", skill.skillId, true, false, keeper.pos.x, keeper.pos.z);
                PushFeed($"普通{skill.skillName}：{keeper.Name}改变了来球方向，球落在门前/侧方。", "info");
            }
            else
            {
                // 失败神盾：未完全改变来球，仍可能进球或产生二次进攻
                Ball.vel.x *= 0.82f; Ball.vel.z += (Rng.Next() - 0.5f) * 0.35f;
                if (skill.confidenceScaling) HumanMachine.AddConfidence(-6f);
                Emit("shieldFail", keeper.team, keeper.Id, $"失败{skill.skillName}：{keeper.Name}未能完全改变来球轨迹，仍有二次进攻机会", skill.skillId, true, false, keeper.pos.x, keeper.pos.z);
                PushFeed($"失败{skill.skillName}：{keeper.Name}未能完全改变来球，仍有进球/二次进攻机会！", "warn");
            }
            keeper.actionLock = Mathf.Max(keeper.actionLock, skill.recovery);
            keeper.activeKeeper = null; keeper.keeperUntil = 0f; keeper.keeperActiveAt = 0f; keeper.shieldSuccessChance = 0f; keeper.activeSaveReachBonus = 0f; keeper.activeSaveSuccessBonus = 0f;
        }

        void CheckGoal()
        {
            if (RestartTimerMs > 0f || Stage != GGOStage.Playing) return;
            if (Mathf.Abs(Ball.pos.z) >= Arena.GoalHalfWidth || Ball.pos.y >= Arena.GoalHeight) return;
            int scoringTeam = -1;
            if (Ball.pos.x > Arena.GoalLineX) scoringTeam = 0; else if (Ball.pos.x < -Arena.GoalLineX) scoringTeam = 1;
            if (scoringTeam < 0) return;
            var team = Teams[scoringTeam]; team.score++;
            if (scoringTeam == 1 && HumanMachine.ConfidenceMechanic) HumanMachine.AddConfidence(-8f);
            string shooterId = Ball.lastTouchId; bool ownGoal = false;
            var shooter = FindPlayer(shooterId);
            if (shooter == null || shooter.team != scoringTeam) { ownGoal = true; shooter = FindPlayer(Ball.lastTouchId); }
            string assist = null;
            if (!ownGoal && shooter != null && !string.IsNullOrEmpty(LastPasserId) && LastPassTeam == scoringTeam && LastPasserId != shooter.Id) assist = LastPasserId;
            if (!ownGoal && shooter != null) shooter.stats.goals++;
            if (!ownGoal && assist != null) { var ap = FindPlayer(assist); if (ap != null) ap.stats.assists++; Teams[scoringTeam].assists++; }
            string scorerName = ownGoal ? "对方乌龙" : (shooter != null ? $"#{shooter.card.NumberLabel} {shooter.Name}" : "进球");
            string assistName = assist != null ? FindPlayer(assist)?.Name : null;
            LastGoalAt = ClockMs; LastGoalTeam = scoringTeam; LastGoalText = $"进球！{team.def.displayName} {scorerName}{(assistName != null ? "（" + assistName + " 助攻）" : "")}，比分 {Teams[0].score}:{Teams[1].score}";
            Emit("goal", scoringTeam, ownGoal ? null : shooterId, LastGoalText, null, false, false, Ball.pos.x, Ball.pos.z);
            PushFeed(LastGoalText, scoringTeam == 0 ? "good" : "warn");
            if (shooter != null) { HumanMachine.AddSync(shooter.Id, 8f); BattleArrays.AddEnergy(this, scoringTeam, 10f); }
            RestartTimerMs = Config.goalRestartMs; PauseReason = "goal"; KickoffTeam = 1 - scoringTeam;
            CancelComboFollowUps(); // V0.7.5：进球后连击/连携后续波取消（不得在进球后额外追加攻门）
            PendingPass = null; ActiveShot = null; CarrierId = null; CarrierTeam = -1;
            foreach (var p in AllPlayers()) p.HasBall = false;
        }

        float NearestOppDist(GGOPlayerRuntime me, List<GGOPlayerRuntime> opp)
        {
            float best = float.MaxValue; foreach (var o in opp) if (o.isOnField) best = Mathf.Min(best, V2.Dist(me.pos, o.pos)); return best;
        }

        // ================= V0.2 统一球员控制权入口 =================
        public bool IsOperable(GGOPlayerRuntime p)
        {
            return p != null && p.isOnField && p.foulLock <= 0f && !(p.IsKeeper && p.blindUntil > ClockMs);
        }

        public GGOCommandResult TakeControl(string playerId)
        {
            var r = new GGOCommandResult();
            if (Stage != GGOStage.Playing || PauseUserPaused) { r.reason = "当前不在可接管状态（暂停/结算中）"; return r; }
            var p = FindPlayer(playerId);
            if (p == null || p.team != 0) { r.reason = "只能接管己方球员"; return r; }
            if (!p.isOnField) { r.reason = "该球员不在场上"; return r; }
            if (!IsOperable(p)) { r.reason = "该球员当前失能/无法操作"; return r; }
            if (ControlledPlayerId == p.Id) { r.ok = true; r.understood = $"已实时接管 {p.Name}"; return r; }
            if (!string.IsNullOrEmpty(ControlledPlayerId)) ReleaseControl("切换接管球员");
            p.controlState = GGOControlState.PlayerControlled;
            p.intent = null; p.debugHold = false; p.aiResumeAt = 0f;
            p.playerMoveX = 0f; p.playerMoveZ = 0f; p.playerSprint = false;
            p.moveTarget = null; p.mode = p.HasBall ? GGOBrainMode.Carry : GGOBrainMode.Support; p.reason = "玩家实时接管";
            ControlledPlayerId = p.Id; PlayerMoveX = 0f; PlayerMoveZ = 0f; PlayerSprint = false;
            Emit("controlTakeover", 0, p.Id, $"实时接管：{p.Name}（其余球员仍由 AI 控制）");
            PushFeed($"实时接管 {p.Name}：WASD 移动 / Shift 加速 / F 传球 / G 射门 / V 抢断 / B 拦截 / 空格盘带 / R 绝招 / E 释放", "good");
            r.ok = true; r.understood = $"实时接管 {p.Name}";
            return r;
        }

        public GGOCommandResult ReleaseControl(string reason = null)
        {
            var r = new GGOCommandResult();
            if (string.IsNullOrEmpty(ControlledPlayerId)) { r.ok = true; r.understood = "当前未接管球员"; return r; }
            var p = FindPlayer(ControlledPlayerId);
            if (p != null)
            {
                p.controlState = IsOperable(p) ? GGOControlState.AIControlled : GGOControlState.Disabled;
                p.playerMoveX = 0f; p.playerMoveZ = 0f; p.playerSprint = false;
                p.aiResumeAt = ClockMs + 120f; p.moveTarget = null;
                p.reason = "AI 已恢复控制";
                Emit("controlRelease", 0, p.Id, $"AI 已恢复控制：{p.Name}");
                PushFeed($"AI 已恢复控制：{p.Name}（保留当前速度与位置，平滑回到角色 AI）", "info");
            }
            ControlledPlayerId = null; PlayerMoveX = 0f; PlayerMoveZ = 0f; PlayerSprint = false;
            r.ok = true; r.understood = "AI 已恢复控制";
            return r;
        }

        public void SetPlayerMove(float x, float z, bool sprint)
        {
            var d = new V2(x, z); if (d.Length > 1f) d = d.Normalized;
            PlayerMoveX = d.x; PlayerMoveZ = d.z; PlayerSprint = sprint;
            if (!string.IsNullOrEmpty(ControlledPlayerId))
            {
                var p = FindPlayer(ControlledPlayerId);
                if (p != null) { p.playerMoveX = d.x; p.playerMoveZ = d.z; p.playerSprint = sprint; }
            }
        }

        /// <summary>V0.2 镜头相对移动：把屏幕上的“前/后/左/右”投影到球场地面坐标，避免战术俯瞰下 W 变成向右走。</summary>
        public void SetPlayerMoveFromCamera(float forwardInput, float rightInput, Vector3 camForward, Vector3 camRight, bool sprint)
        {
            camForward.y = 0f; camRight.y = 0f;
            if (camForward.sqrMagnitude < 1e-6f) camForward = Vector3.forward;
            if (camRight.sqrMagnitude < 1e-6f) camRight = Vector3.right;
            camForward.Normalize(); camRight.Normalize();
            Vector3 d = camForward * forwardInput + camRight * rightInput;
            if (d.sqrMagnitude > 1f) d.Normalize();
            SetPlayerMove(d.x, d.z, sprint);
        }

        public bool GetPassHint(out string targetId, out V2 aim)
        {
            targetId = null; aim = default;
            var p = !string.IsNullOrEmpty(ControlledPlayerId) ? FindPlayer(ControlledPlayerId) : null;
            if (p == null || CarrierId != p.Id) return false;
            var opts = EvaluatePassOptions(p, false, p.IsKeeper);
            if (opts.Count == 0) return false;
            targetId = opts[0].targetId; aim = opts[0].aim; return true;
        }

        public V2 GetShootHint()
        {
            var p = !string.IsNullOrEmpty(ControlledPlayerId) ? FindPlayer(ControlledPlayerId) : null;
            if (p == null) return new V2(0f, 0f);
            int dir = AttackDir(p.team);
            return new V2(dir * Arena.GoalLineX, M.Clamp(p.pos.z * 0.35f, -Arena.GoalHalfWidth * 0.8f, Arena.GoalHalfWidth * 0.8f));
        }

        public GGOCommandResult PlayerPass(float dirX, float dirZ)
        {
            var r = new GGOCommandResult();
            var p = !string.IsNullOrEmpty(ControlledPlayerId) ? FindPlayer(ControlledPlayerId) : null;
            if (p == null) { r.reason = "当前未接管球员"; return r; }
            if (CarrierId != p.Id) { r.reason = "当前未持球，无法传球"; return r; }
            if (p.actionLock > 0.02f) { r.reason = "动作硬直中，暂时无法传球"; return r; }
            var options = EvaluatePassOptions(p, false, p.IsKeeper);
            if (options.Count == 0) { r.reason = "没有安全的传球点"; return r; }
            GGOPassOption best = options[0];
            var input = new V2(dirX, dirZ);
            if (input.Length > 0.1f)
            {
                input = input.Normalized; float bestScore = float.NegativeInfinity;
                foreach (var o in options)
                {
                    var d = (o.aim - p.pos).Normalized; float align = V2.Dot(d, input);
                    float sc = align * 1.25f + o.score * 0.18f;
                    if (sc > bestScore) { bestScore = sc; best = o; }
                }
            }
            ExecutePass(p, false, null, best);
            r.ok = true; r.understood = $"传球给 {FindPlayer(best.targetId)?.Name}（{best.distance:0.0}m）";
            return r;
        }

        public GGOCommandResult PlayerShoot(float dirX, float dirZ, float charge)
        {
            var r = new GGOCommandResult();
            var p = !string.IsNullOrEmpty(ControlledPlayerId) ? FindPlayer(ControlledPlayerId) : null;
            if (p == null) { r.reason = "当前未接管球员"; return r; }
            if (CarrierId != p.Id) { r.reason = "当前未持球，无法射门"; return r; }
            if (p.actionLock > 0.02f) { r.reason = "动作硬直中，暂时无法射门"; return r; }
            if (p.energy < 3f) { r.reason = "能量不足，无法起脚"; return r; }
            charge = M.Clamp(charge, 0.35f, 1f);
            var input = new V2(dirX, dirZ);
            float aimZ = p.pos.z;
            if (input.Length > 0.1f) { input = input.Normalized; aimZ = p.pos.z + input.z * 2.6f; }
            p.playerShootUseAim = true; p.playerShotAimZ = M.Clamp(aimZ, -(Arena.GoalHalfWidth - 0.06f), Arena.GoalHalfWidth - 0.06f);
            p.playerShotPower = 0.80f + 0.40f * charge; p.playerShotCharge = charge;
            p.energy = Mathf.Max(0f, p.energy - 3f); p.stamina = Mathf.Max(5f, p.stamina - 2f);
            ExecuteShot(p, false, null, null);
            p.playerShootUseAim = false;
            r.ok = true; r.understood = $"射门（蓄力 {charge * 100f:0}% · 目标 z={p.playerShotAimZ:0.00}m）";
            return r;
        }

        public GGOCommandResult PlayerTackle()
        {
            var r = new GGOCommandResult();
            var p = !string.IsNullOrEmpty(ControlledPlayerId) ? FindPlayer(ControlledPlayerId) : null;
            if (p == null) { r.reason = "当前未接管球员"; return r; }
            if (CarrierId == p.Id) { r.reason = "持球时无法主动抢断"; return r; }
            if (p.tackleCooldown > 0.01f) { r.reason = $"抢断冷却中（剩余 {p.tackleCooldown:0.0}s）"; return r; }
            if (p.actionLock > 0.02f) { r.reason = "动作硬直中，暂时无法抢断"; return r; }
            if (p.stamina < 10f) { r.reason = "体能不足，无法高强度抢断"; return r; }
            var carrier = !string.IsNullOrEmpty(CarrierId) ? FindPlayer(CarrierId) : null;
            if (carrier == null || carrier.team == p.team) { r.reason = "对方当前未持球"; return r; }
            float range = Arena.TackleRange + p.tackleRangeBonus;
            if (V2.Dist(p.pos, carrier.pos) > range) { r.reason = $"距离持球者过远（需 ≤{range:0.00}m）"; return r; }
            p.tackleCooldown = 0.52f; p.energy = Mathf.Max(0f, p.energy - 4f); p.stamina = Mathf.Max(5f, p.stamina - 3f);
            ResolveTackle(p, carrier, null);
            bool won = CarrierId == p.Id || (CarrierId == null && Ball.lastTouchId == p.Id && Ball.lastTouchTeam == p.team);
            if (!won) p.actionLock = Mathf.Max(p.actionLock, 0.22f);
            r.ok = true; r.understood = won ? "主动抢断成功，夺回球权" : "主动抢断未成功，短暂动作僵直";
            return r;
        }

        public GGOCommandResult PlayerIntercept()
        {
            var r = new GGOCommandResult();
            var p = !string.IsNullOrEmpty(ControlledPlayerId) ? FindPlayer(ControlledPlayerId) : null;
            if (p == null) { r.reason = "当前未接管球员"; return r; }
            if (CarrierId == p.Id) { r.reason = "持球时无法主动拦截"; return r; }
            if (p.tackleCooldown > 0.01f) { r.reason = $"防守动作冷却中（剩余 {p.tackleCooldown:0.0}s）"; return r; }
            if (p.actionLock > 0.02f) { r.reason = "动作硬直中，暂时无法拦截"; return r; }
            if (p.energy < 2f) { r.reason = "能量不足，无法主动拦截"; return r; }
            p.tackleCooldown = 0.35f; p.actionLock = Mathf.Max(p.actionLock, 0.12f);
            p.interceptRadiusBonus = Mathf.Max(p.interceptRadiusBonus, Arena.BallTouchRadius * 0.6f);
            p.playerInterceptUntil = ClockMs + 650f;
            p.energy = Mathf.Max(0f, p.energy - 3f); p.stamina = Mathf.Max(5f, p.stamina - 2f);
            Emit("playerIntercept", p.team, p.Id, $"{p.Name} 主动拦截：扩大触球范围预判来球", null, false, false, p.pos.x, p.pos.z);
            r.ok = true; r.understood = "主动拦截：短暂扩大触球/拦截范围";
            return r;
        }

        public GGOCommandResult PlayerDribble()
        {
            var r = new GGOCommandResult();
            var p = !string.IsNullOrEmpty(ControlledPlayerId) ? FindPlayer(ControlledPlayerId) : null;
            if (p == null) { r.reason = "当前未接管球员"; return r; }
            if (p.dribbleCooldown > 0.01f) { r.reason = $"盘带动作冷却中（剩余 {p.dribbleCooldown:0.0}s）"; return r; }
            if (p.actionLock > 0.02f) { r.reason = "动作硬直中，暂时无法盘带"; return r; }
            if (p.energy < 2f) { r.reason = "能量不足，无法做盘带动作"; return r; }
            p.dribbleCooldown = 0.60f; p.energy = Mathf.Max(0f, p.energy - 2f); p.stamina = Mathf.Max(5f, p.stamina - 1.5f);
            if (CarrierId == p.Id)
            {
                Teams[p.team].dribbleActions++;
                p.actionLock = Mathf.Max(p.actionLock, 0.08f);
                p.speedBoostUntil = ClockMs + 260f; p.speedBoostMult = Mathf.Max(p.speedBoostMult, 1.15f);
                Emit("playerDribble", p.team, p.Id, $"{p.Name} 主动盘带变向：短时提速护球", null, false, false, p.pos.x, p.pos.z);
                r.ok = true; r.understood = "主动盘带：短时提速并护球";
            }
            else
            {
                p.actionLock = Mathf.Max(p.actionLock, 0.10f); p.tackleCooldown = Mathf.Max(p.tackleCooldown, 0.25f);
                Emit("playerDribble", p.team, p.Id, $"{p.Name} 防守变向：调整重心与朝向", null, false, false, p.pos.x, p.pos.z);
                r.ok = true; r.understood = "防守变向：调整重心";
            }
            return r;
        }

        public string RecommendSwitchId()
        {
            var team = Teams[0];
            if (ActiveShot != null && ActiveShot.team == 1)
            {
                foreach (var p in team.players) if (p.IsKeeper && IsOperable(p)) return p.Id;
            }
            if (CarrierTeam == 0 && !string.IsNullOrEmpty(CarrierId)) return CarrierId;
            if (CarrierTeam == 1 && !string.IsNullOrEmpty(CarrierId))
            {
                var carrier = FindPlayer(CarrierId); GGOPlayerRuntime best = null; float bd = float.MaxValue;
                foreach (var p in team.players) if (p.isOnField && IsOperable(p) && !p.IsKeeper) { float d = V2.Dist(p.pos, carrier.pos); if (d < bd) { bd = d; best = p; } }
                if (best != null) return best.Id;
            }
            GGOPlayerRuntime near = null; float nd = float.MaxValue;
            foreach (var p in team.players) if (p.isOnField && IsOperable(p) && !p.IsKeeper) { float d = V2.Dist(p.pos, new V2(Ball.pos.x, Ball.pos.z)); if (d < nd) { nd = d; near = p; } }
            return near != null ? near.Id : null;
        }

        // ================= 领队 API =================
        public GGOCommandResult IssueCommand(int teamIndex, string targetId, GGOCommandType type, int leaderSeat = 0)
        {
            var r = new GGOCommandResult();
            if (teamIndex != 0) { r.ok = false; r.reason = "只能指挥我方球队"; return r; }
            if (leaderSeat != 0) { r.ok = false; r.reason = "当前仅总领队席位激活（其余 4 席预留）"; return r; }
            if (Stage != GGOStage.Playing) { r.ok = false; r.reason = "当前不在比赛指挥阶段"; return r; }
            if (PauseReason != null) { r.ok = false; r.reason = "死球/停表期间暂不受理临场指令"; return r; }
            var team = Teams[0];
            var targets = new List<GGOPlayerRuntime>();
            if (!string.IsNullOrEmpty(targetId))
            {
                var p = FindPlayer(targetId);
                if (p == null || p.team != 0 || !p.isOnField) { r.ok = false; r.reason = "目标球员不在场"; return r; }
                if (p.IsKeeper && type == GGOCommandType.Shoot) { r.ok = false; r.reason = "守门员不执行射门指令"; return r; }
                targets.Add(p);
            }
            else targets.AddRange(team.players);
            string understood = "";
            foreach (var p in targets)
            {
                if (p.controlState == GGOControlState.PlayerControlled)
                {
                    if (!string.IsNullOrEmpty(targetId)) { r.ok = false; r.reason = "该球员正由玩家实时接管，个人指令暂不生效（按 E 释放后恢复 AI 指挥）"; return r; }
                    continue;
                }
                float dur = type == GGOCommandType.Pass || type == GGOCommandType.Shoot ? 0.9f : type == GGOCommandType.Tackle ? 1.6f : type == GGOCommandType.Intercept || type == GGOCommandType.Press ? 3.2f : type == GGOCommandType.Recover || type == GGOCommandType.Keeper || type == GGOCommandType.Mark ? 5.2f : type == GGOCommandType.Sprint || type == GGOCommandType.Slow || type == GGOCommandType.Hold ? 3.6f : 4.2f;
                p.intent = new GGOIntent { type = type, remaining = dur, issuedAt = TotalClockMs };
                p.controlState = GGOControlState.CommandControlled;
                p.debugHold = false;
                if (understood == "") understood = DescribeUnderstanding(p, type);
            }
            string label = string.IsNullOrEmpty(targetId) ? "全队" : $"#{targets[0].card.NumberLabel} {targets[0].Name}";
            string text = $"{label} 接收「{CommandLabel(type)}」→ {understood}";
            Emit("command", 0, targetId, text);
            PushFeed(text, "good");
            HumanMachine.AddSync(targetId, 1.5f);
            if (targetId == "chizu_shield") HumanMachine.AddConfidence(2f);
            r.ok = true; r.understood = understood;
            return r;
        }

        public static string CommandLabel(GGOCommandType t)
        {
            switch (t)
            {
                case GGOCommandType.Advance: return "前进"; case GGOCommandType.Retreat: return "后退"; case GGOCommandType.Left: return "左移"; case GGOCommandType.Right: return "右移";
                case GGOCommandType.Sprint: return "加速"; case GGOCommandType.Slow: return "减速"; case GGOCommandType.Pass: return "传球"; case GGOCommandType.Shoot: return "射门";
                case GGOCommandType.Tackle: return "抢断"; case GGOCommandType.Intercept: return "拦截"; case GGOCommandType.Recover: return "回防"; case GGOCommandType.Keeper: return "守门";
                case GGOCommandType.Support: return "接应"; case GGOCommandType.Wide: return "拉边"; case GGOCommandType.Mark: return "盯防"; case GGOCommandType.Press: return "压迫持球人"; case GGOCommandType.Hold: return "原地保持位置";
            }
            return t.ToString();
        }

        string DescribeUnderstanding(GGOPlayerRuntime p, GGOCommandType t)
        {
            bool hasBall = CarrierId == p.Id;
            if (p.IsKeeper)
            {
                switch (t) { case GGOCommandType.Keeper: return "稳守门线、专注封堵射门角度"; case GGOCommandType.Intercept: return "预判线路、调整封堵站位"; case GGOCommandType.Recover: return "回收门线保护近角"; default: return "按门将判断调整站位"; }
            }
            switch (t)
            {
                case GGOCommandType.Advance: return "前插支援、向对方半场施压";
                case GGOCommandType.Retreat: return "回收保护、向本方半场回撤";
                case GGOCommandType.Left: return "向左侧移动接应";
                case GGOCommandType.Right: return "向右侧移动接应";
                case GGOCommandType.Sprint: return "全速冲刺、消耗体力换取机动性";
                case GGOCommandType.Slow: return "放缓节奏、观察局势护球";
                case GGOCommandType.Pass: return hasBall ? "寻找最佳出球线路并立即传球" : "球不在脚下，主动跑位接应";
                case GGOCommandType.Shoot: return hasBall ? "摆腿起脚攻门" : "球不在脚下，前插禁区寻找抢点机会";
                case GGOCommandType.Tackle: return hasBall ? "球在我方脚下，转为主动护球推进" : "主动贴近持球者尝试抢断";
                case GGOCommandType.Intercept: return "预判线路，提前卡位断球";
                case GGOCommandType.Recover: return "回追落位，优先保护本方防区";
                case GGOCommandType.Keeper: return "回退补位保护门线";
                case GGOCommandType.Support: return "主动接应队友、提供出球线路";
                case GGOCommandType.Wide: return "向边路拉开宽度、牵制防守";
                case GGOCommandType.Mark: return "盯防对方无球威胁点、卡在对手与球门之间";
                case GGOCommandType.Press: return "主动压迫对方持球人、限制出球";
                case GGOCommandType.Hold: return "原地保持位置、等待下一次指令";
            }
            return "按领队意图调整行动";
        }

        public GGOCommandResult IssueTactic(int teamIndex, GGOTacticId tacticId)
        {
            var r = new GGOCommandResult();
            if (teamIndex != 0) { r.ok = false; r.reason = "只能指挥我方球队"; return r; }
            if (Stage != GGOStage.Playing) { r.ok = false; r.reason = "当前不在比赛指挥阶段"; return r; }
            if (PauseReason != null) { r.ok = false; r.reason = "死球/停表期间暂不受理战术指令"; return r; }
            var def = GGOTactics.Get(tacticId); var team = Teams[0];
            if (team.def != null && team.def.tacticIds != null && team.def.tacticIds.Count > 0 && tacticId != GGOTacticId.Standard && !team.def.tacticIds.Contains(tacticId.ToString()))
            { r.ok = false; r.reason = $"{team.def.displayName} 不可用战术「{def.name}」"; return r; }
            team.tacticId = tacticId; team.tacticUntil = float.IsFinite(def.duration) ? TotalClockMs + def.duration * 1000f : float.PositiveInfinity;
            Emit("tactic", 0, null, $"全队切换战术「{def.name}」：{def.summary}");
            PushFeed($"全队切换战术「{def.name}」：{def.summary}", "good");
            r.ok = true; r.understood = def.summary;
            return r;
        }

        public GGOCommandResult SetFormation(int teamIndex, string formationId)
        {
            var r = new GGOCommandResult();
            if (teamIndex != 0) { r.ok = false; r.reason = "只能调整我方球队阵型"; return r; }
            if (Stage != GGOStage.Playing) { r.ok = false; r.reason = "当前不在比赛阶段"; return r; }
            if (PauseReason != null) { r.ok = false; r.reason = "死球/停表期间不可切换阵型"; return r; }
            var def = Db.Formation(formationId); if (def == null) { r.ok = false; r.reason = "未知阵型"; return r; }
            var team = Teams[0]; if (team.formation.formationId == def.formationId) { r.ok = true; r.understood = "阵型未变化"; return r; }
            if (team.def != null && team.def.formationIds != null && team.def.formationIds.Count > 0 && !team.def.formationIds.Contains(formationId))
            { r.ok = false; r.reason = $"{team.def.displayName} 不可用阵型「{def.displayName}」"; return r; }
            var cards = new List<GGOCard>(); foreach (var p in team.players) cards.Add(p.card);
            var assign = GGOFormationSystem.Assign(cards, def);
            var newPlayers = new GGOPlayerRuntime[team.players.Count];
            for (int ci = 0; ci < cards.Count; ci++)
            {
                var p = team.players[ci]; int si = assign[ci]; p.slotIndex = si; p.slot = def.slots[si]; newPlayers[si] = p;
            }
            team.players.Clear(); team.players.AddRange(newPlayers); team.formation = def;
            foreach (var p in team.players) if (p.intent != null && p.intent.type == GGOCommandType.Keeper) p.intent = null;
            Emit("formation", 0, null, $"阵型变更为「{def.displayName}」（{def.shape}）");
            PushFeed($"阵型变更为「{def.displayName}」（{def.shape}）：{def.description}", "good");
            r.ok = true; r.understood = def.description;
            return r;
        }

        public GGOCommandResult CastSkill(int teamIndex, string playerId, string skillId)
        {
            var p = FindPlayer(playerId); var skill = Db.Skill(skillId);
            if (p == null || skill == null) return new GGOCommandResult { ok = false, reason = "球员或技能不存在" };
            if (p.team != teamIndex) return new GGOCommandResult { ok = false, reason = "该球员不属于此队" };
            return Skills.Activate(this, p, skill);
        }

        public string GetSkillEligibility(string playerId, string skillId)
        {
            var p = FindPlayer(playerId); var s = Db.Skill(skillId);
            return Skills.CheckEligibility(this, p, s);
        }

        public bool CheckArrayConditions(int teamIndex, GGOBattleArrayDef def, out string reason) => BattleArrays.CheckConditions(this, teamIndex, def, out reason);

        // ===== 自动化测试/分镜夹具：只布置球权、位置与能量，不绕过任何技能/战阵校验 =====
        public bool DebugGiveBall(string playerId, float x, float z, float energy = 60f, float cooldown = 0f)
        {
            if (Stage != GGOStage.Playing || PauseReason != null) return false;
            var p = FindPlayer(playerId); if (p == null || !p.isOnField) return false;
            var holder = CarrierId != null ? FindPlayer(CarrierId) : null;
            if (holder != null) holder.HasBall = false;
            p.pos = new V2(M.Clamp(x, -Arena.PlayerBoundX, Arena.PlayerBoundX), M.Clamp(z, -Arena.PlayerBoundZ, Arena.PlayerBoundZ));
            p.vel = new V2(0, 0); p.actionLock = 0f; p.foulLock = 0f; p.shield = 0f;
            p.energy = energy; p.skillCooldown = cooldown;
            p.intent = null; p.debugHold = true;
            PendingPass = null; ActiveShot = null; freeKick = null; RestartTimerMs = 0f; PauseReason = null;
            SetCarrier(p, "dribble");
            Ball.pos = new V3(p.pos.x + Arena.BallControlOffset, Arena.BallRadius, p.pos.z); Ball.vel = new V3(0, 0, 0); Ball.spin = 0f;
            return true;
        }

        public void DebugPlacePlayer(string playerId, float x, float z)
        {
            var p = FindPlayer(playerId); if (p == null) return;
            p.pos = new V2(M.Clamp(x, -Arena.PlayerBoundX, Arena.PlayerBoundX), M.Clamp(z, -Arena.PlayerBoundZ, Arena.PlayerBoundZ)); p.vel = new V2(0, 0);
        }

        public void DebugSetScore(int home, int away) { Teams[0].score = home; Teams[1].score = away; }

        public float DebugKeeperReach(string playerId)
        {
            var k = FindPlayer(playerId); if (k == null) return 0f;
            bool blinded = k.blindUntil > TotalClockMs;
            return (Arena.KeeperReachBase + Arena.KeeperReachReaction * k.card.reaction / 100f + Arena.KeeperReachAgility * k.card.agility / 100f + Arena.KeeperReachBonus + k.activeSaveReachBonus) * (blinded ? 0.55f : 1f);
        }

        public void DebugHoldAll(bool hold)
        {
            DebugHold = hold;
            foreach (var p in AllPlayers()) p.debugHold = hold;
        }

        // ================= 结算与成长 =================
        public GGOMatchSummary BuildSummary()
        {
            var s = new GGOMatchSummary();
            s.score[0] = Teams[0].score; s.score[1] = Teams[1].score; s.winner = s.score[0] == s.score[1] ? -1 : s.score[0] > s.score[1] ? 0 : 1;
            s.totalClockMs = TotalClockMs; s.leaderId = ActiveLeader != null ? ActiveLeader.leaderId : ""; s.leaderName = ActiveLeader != null ? ActiveLeader.displayName : ""; s.formationName = Teams[0].formation.displayName; s.opponentName = Teams[1].def.displayName;
            for (int i = 0; i < 2; i++)
            {
                var t = Teams[i];
                s.possessionMs[i] = t.possessionMs; s.shots[i] = t.shots; s.shotsOnTarget[i] = t.shotsOnTarget; s.passes[i] = t.passes; s.passesCompleted[i] = t.passesCompleted; s.tackles[i] = t.tackles; s.tacklesWon[i] = t.tacklesWon; s.interceptions[i] = t.interceptions; s.saves[i] = t.saves; s.skillUses[i] = t.skillUses; s.comboUses[i] = t.comboUses; s.humanMachineUses[i] = t.humanMachineUses;
                s.shortPasses[i] = t.shortPasses; s.throughPasses[i] = t.throughPasses; s.longPasses[i] = t.longPasses; s.dribbleActions[i] = t.dribbleActions; s.counterAttacks[i] = t.counterAttacks; s.arrayTriggers[i] = t.arrayTriggers;
                s.fouls[i] = t.fouls; s.freeKicks[i] = t.freeKicks; s.assists[i] = t.assists; s.substitutions[i] = t.substitutionsUsed;
                foreach (var p in t.players)
                {
                    var st = p.stats;
                    float rating = 6.0f + st.goals * 1.5f + st.shotsOnTarget * 0.18f + st.shots * 0.05f + st.passesCompleted * 0.12f + st.tacklesWon * 0.35f + st.interceptions * 0.28f + st.saves * 0.4f + st.skillUses * 0.12f + st.comboUses * 0.25f + st.humanMachineUses * 0.3f - Mathf.Max(0, st.shots - st.shotsOnTarget) * 0.1f;
                    st.rating = Mathf.Clamp(Mathf.Round(rating * 10f) / 10f, 3.5f, 10f);
                    s.players.Add(new GGOPlayerSummary { id = p.Id, name = p.Name, position = p.slot.label, number = p.Number, numberLabel = p.card.NumberLabel, team = p.team, goals = st.goals, assists = st.assists, shots = st.shots, shotsOnTarget = st.shotsOnTarget, passes = st.passes, passesCompleted = st.passesCompleted, tackles = st.tackles, tacklesWon = st.tacklesWon, interceptions = st.interceptions, saves = st.saves, skillUses = st.skillUses, comboUses = st.comboUses, humanMachineUses = st.humanMachineUses, rating = st.rating, minutesMs = st.minutesMs });
                }
            }
            float best = -1f;
            foreach (var ps in s.players) { float v = ps.rating + ps.goals * 0.5f + (ps.team == s.winner ? 0.3f : 0f); if (v > best) { best = v; s.mvpPlayerId = ps.id; } }
            return s;
        }

        void FinalizeMatch()
        {
            Summary = BuildSummary();
            if (Config.applyGrowth) { ApplyGrowth(Summary); SaveGrowth(); }
        }

        void ApplyGrowth(GGOMatchSummary s)
        {
            string matchId = $"seed{Config.seed}-{DateTime.UtcNow:yyyyMMddHHmmss}";
            string stamp = DateTime.UtcNow.ToString("o");
            foreach (var ps in s.players)
            {
                var card = Db.Card(ps.id); if (card == null) continue;
                float xp = 20f + ps.goals * 25f + ps.shotsOnTarget * 4f + ps.passesCompleted * 2f + ps.tacklesWon * 5f + ps.interceptions * 4f + ps.saves * 6f + ps.skillUses * 3f + ps.comboUses * 5f + ps.humanMachineUses * 6f + (ps.team == s.winner ? 15f : s.winner == -1 ? 8f : 4f);
                xp *= Mathf.Max(0.5f, card.growth.growthRate);
                ps.xpGained = Mathf.Round(xp);
                card.growth.xp += ps.xpGained;
                int levelsGained = 0;
                while (card.growth.xp >= card.growth.xpToNext)
                {
                    card.growth.xp -= card.growth.xpToNext; card.growth.level++; card.growth.xpToNext = Mathf.Round(card.growth.xpToNext * 1.35f); levelsGained++;
                }
                if (levelsGained > 0) ApplyLevelAttributeGrowth(card, levelsGained);
                ps.levelAfter = card.growth.level;
                // 技能成长：按本场 skillCast 事件累计技能经验/等级
                var skillNotes = new List<string>();
                foreach (var ev in Events)
                {
                    if (ev.type != "skillCast" || ev.playerId != ps.id || string.IsNullOrEmpty(ev.skillId)) continue;
                    var sk = Db.Skill(ev.skillId); if (sk == null) continue;
                    var sg = card.skillGrowth.Find(x => x.skillId == ev.skillId);
                    if (sg == null) { sg = new SkillGrowthData { skillId = ev.skillId, skillName = sk.skillName, level = 1, uses = 0, xp = 0f }; card.skillGrowth.Add(sg); }
                    sg.uses++; sg.xp += 10f;
                    while (sg.xp >= 50f * sg.level) { sg.xp -= 50f * sg.level; sg.level++; skillNotes.Add($"{sg.skillName} Lv.{sg.level}"); }
                }
                // 战卡历史
                card.matchHistory.Add(new MatchHistoryEntry { matchId = matchId, timestamp = stamp, opponent = s.opponentName, scoreFor = s.score[ps.team], scoreAgainst = s.score[1 - ps.team], goals = ps.goals, rating = ps.rating, xpGained = ps.xpGained, note = $"{(ps.team == s.winner ? "胜" : s.winner == -1 ? "平" : "负")} · 绝招 {ps.skillUses} · 组合 {ps.comboUses} · 人机 {ps.humanMachineUses}" });
                if (card.matchHistory.Count > 20) card.matchHistory.RemoveAt(0);
                string levelNote = levelsGained > 0 ? $"；升级 +{levelsGained}（属性成长）" : "";
                string skillNote = skillNotes.Count > 0 ? "；技能升级：" + string.Join("、", skillNotes) : "";
                card.growth.log.Add(new GrowthRecord { matchId = matchId, timestamp = stamp, note = $"赛后结算：评分 {ps.rating:0.0}，进球 {ps.goals}，绝招 {ps.skillUses}，组合 {ps.comboUses}，人机合一 {ps.humanMachineUses}{levelNote}{skillNote}", xpGained = ps.xpGained, levelAfter = card.growth.level });
                if (card.growth.log.Count > 20) card.growth.log.RemoveAt(0);
            }
        }

        void ApplyLevelAttributeGrowth(GGOCard card, int levels)
        {
            float g = Mathf.Max(0.5f, card.growth.growthRate) * levels;
            card.shooting = Mathf.Min(100f, card.shooting + 0.6f * g);
            card.passing = Mathf.Min(100f, card.passing + 0.5f * g);
            card.speed = Mathf.Min(100f, card.speed + 0.4f * g);
            card.dribbling = Mathf.Min(100f, card.dribbling + 0.5f * g);
            card.defense = Mathf.Min(100f, card.defense + 0.5f * g);
            card.interception = Mathf.Min(100f, card.interception + 0.5f * g);
            card.goalkeeping = Mathf.Min(100f, card.goalkeeping + 0.5f * g);
            card.tacticalAwareness = Mathf.Min(100f, card.tacticalAwareness + 0.6f * g);
            card.stamina = Mathf.Min(100f, card.stamina + 0.4f * g);
            card.reaction = Mathf.Min(100f, card.reaction + 0.4f * g);
        }

        public static float[] SnapshotAttributes(GGOCard c)
        {
            return new[] { c.speed, c.acceleration, c.strength, c.agility, c.ballControl, c.dribbling, c.shooting, c.shotAccuracy, c.passing, c.passAccuracy, c.defense, c.tackling, c.interception, c.jumping, c.reaction, c.goalkeeping, c.stamina, c.recovery, c.tacticalAwareness };
        }
        public static void ApplyAttributeSnapshot(GGOCard c, float[] a)
        {
            if (c == null || a == null || a.Length < 19) return;
            c.speed = a[0]; c.acceleration = a[1]; c.strength = a[2]; c.agility = a[3]; c.ballControl = a[4]; c.dribbling = a[5]; c.shooting = a[6]; c.shotAccuracy = a[7]; c.passing = a[8]; c.passAccuracy = a[9]; c.defense = a[10]; c.tackling = a[11]; c.interception = a[12]; c.jumping = a[13]; c.reaction = a[14]; c.goalkeeping = a[15]; c.stamina = a[16]; c.recovery = a[17]; c.tacticalAwareness = a[18];
        }

        void SaveGrowth()
        {
            try
            {
                var save = new GGOGrowthSave();
                foreach (var c in Db.cards) save.entries.Add(new GGOGrowthEntry { playerId = c.playerId, level = c.growth.level, xp = c.growth.xp, xpToNext = c.growth.xpToNext, log = c.growth.log, attributes = SnapshotAttributes(c), skillGrowth = c.skillGrowth, matchHistory = c.matchHistory });
                string path = Path.Combine(Application.persistentDataPath, "ggo_growth.json");
                File.WriteAllText(path, JsonUtility.ToJson(save, true));
            }
            catch (Exception e) { Debug.LogWarning("GGO growth save skipped: " + e.Message); }
        }
    }
}
