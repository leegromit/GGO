using System;
using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    public enum GGOCommandType { Advance, Retreat, Left, Right, Sprint, Slow, Pass, Shoot, Tackle, Intercept, Recover, Keeper, Support, Wide, Mark, Press, Hold }
    /// <summary>V0.2 统一球员控制权状态：AI 自主 / 玩家实时接管 / AI 执行玩家短期指令 / 失能或离场。</summary>
    public enum GGOControlState { AIControlled, PlayerControlled, CommandControlled, Disabled }
    public enum GGOTacticId { Standard, AllAttack, Counter, HighPress, QuickPass, WingBreak, CentralBreak, PackedDefense, AllOut, SambaSiege, SambaFootball, LunarSiege, MirrorLunarSiege, TangoRose, TangoBloom, ShuraGhost, ShenDunPrecision, ShenDunHighBall, PhantomIllusion, PhantomSparkAttack, PhantomThreeBlock, WheelCorner, WolfNormandy, WolfSniperTrajectory, HornetZ, HornetTriangleAttack, HornetTriangleFormation }
    public enum GGOStage { Playing, HalfTime, FullTime }
    public enum GGOBrainMode { Kickoff, Chase, Support, Carry, Pass, Shoot, Tackle, Intercept, Cover, Keeper, Skill, Stunned }
    public enum GGOMatchMode { Exhibition, Practice }

    [Serializable]
    public class GGOIntent
    {
        public GGOCommandType type;
        public float remaining;
        public float issuedAt;
        public float targetX, targetZ;
        public string refId;
    }

    [Serializable]
    public class GGOPlayerStats
    {
        public int goals, assists, shots, shotsOnTarget, passes, passesCompleted, tackles, tacklesWon, interceptions, saves, skillUses, comboUses, humanMachineUses, touches;
        public float distance, possessionMs, minutesMs, rating;
    }

    [Serializable]
    public class GGOPlayerRuntime
    {
        public GGOCard card;
        public int team;
        public int slotIndex;
        public GGOFormationSlot slot;
        public V2 pos, vel;
        public float heading;
        public float maxSpeed, accel, turnRate;
        public float stamina = 100f, energy = 60f;
        public float skillCooldown, actionLock, foulLock, tackleCooldown, shield;
        public float keeperReadNoise, reactUntil, blindUntil;
        public GGOIntent intent;
        public GGOBrainMode mode = GGOBrainMode.Kickoff;
        public string reason = "等待开球";
        public V2? moveTarget;
        public float urgency;
        public GGOPlayerStats stats = new GGOPlayerStats();
        public bool debugHold;
        public bool isOnField = true;
        public float nextThinkAt;

        // 技能持续效果（真实参与判定）
        public GGOSkillDef activeDribble; public float dribbleUntil;
        public GGOSkillDef activeDefense; public float defenseUntil;
        public GGOSkillDef activeKeeper; public float keeperUntil;
        public GGOSkillDef activeBlock; public float blockUntil;
        public float feintUntil;
        public float speedBoostUntil; public float speedBoostMult = 1f;
        public float passBoostUntil; public float passSpeedBonus, passAccuracyBonus;
        public float shotPowerBonus, shotAccuracyBonus;
        public float tackleRangeBonus, tackleSuccessBonus, interceptRadiusBonus, tackleResistance, controlRadiusBonus, orbitRadius, blockRadius;
        public float defenseKnockback;
        public float activeSaveReachBonus, activeSaveSuccessBonus;
        public float pendingSkillAt;
        public string pendingSkillId;
        public float blockActiveAt;
        public float blockSuccessChance;
        public float keeperActiveAt;
        public float shieldSuccessChance;
        public float rotationAngle;
        public string activeSkillName;
        public float activeSkillUntil;
        public bool autoIntercept, omnidirectional;
        // V0.7.4 阶段4：极地急转（真实急转向量）、狙击轨迹队友辅助、复制术/复刻术习得记录（按球员，运行时状态）
        public float sniperAccuracyUntil;     // 狙击轨迹：队友射门精度加成持续时间至 ClockMs
        public float sniperAccuracyBonus;     // 狙击轨迹：队友射门精度加成（与 accuracyBonus 同量纲）
        // V0.7.5 阶段4：复制术/复刻术真实学习记录（观察对手最近真实释放的进攻招式；本场仅可复刻一次，到期/复刻后清空）
        public string learnedSkillId;          // 学会的技能 id（空 = 未学会/已用尽/已过期）
        public string learnedSkillFrom;        // 被观察的对手球员 id
        public float learnedSkillUntil;        // 记录有效至 ClockMs
        public float learnedSkillPower = 1f;   // 复刻的威力缩放（模仿不完美）
        public float learnedSkillCooldownUntil; // 复刻后的冷却至 ClockMs
        public float learnedShotScale = 1f;    // 复刻射门的下一次威力缩放（ExecuteShot 消费后重置为 1）
        // V0.2 控制权与实时输入（由 GGOMatchEngine 统一管理）
        public GGOControlState controlState = GGOControlState.AIControlled;
        public float playerMoveX, playerMoveZ;
        public bool playerSprint;
        public bool playerShootUseAim;
        public float playerShotAimZ, playerShotPower = 1f, playerShotCharge = 1f;
        public float dribbleCooldown;
        public float playerInterceptUntil;
        public float aiResumeAt;

        public bool IsKeeper => slot != null && slot.duty == "keeper";
        public string Id => card.playerId;
        public string Name => card.displayName;
        public int Number => card.jerseyNumber;
        public bool HasBall { get; set; }
        public float StaminaRatio => M.Clamp01(stamina / 100f);
    }

    [Serializable]
    public class GGOTeamRuntime
    {
        public GGOTeamDef def;
        public int index;
        public List<GGOPlayerRuntime> players = new List<GGOPlayerRuntime>();
        public GGOFormationDef formation;
        public GGOTacticId tacticId = GGOTacticId.Standard;
        public float tacticUntil;
        public int score;
        public float possessionMs;
        public int shots, shotsOnTarget, passes, passesCompleted, tackles, tacklesWon, interceptions, saves, skillUses, comboUses, humanMachineUses;
        public int substitutionsUsed, fouls, freeKicks, assists;
        public float arrayEnergy = 40f;
        public int shortPasses, throughPasses, longPasses, dribbleActions, counterAttacks, arrayTriggers;
        public float lastCounterAt = -99999f;
        public GGOBattleArrayDef activeArray;
        public float activeArrayUntil;
        public float arrayCooldownUntil;
        public string lastArrayId;
        public float lastChangeFraction;
        public float energyRegenBonus;
        public List<GGOCard> bench = new List<GGOCard>();
        public float counterBoostUntil;
    }

    [Serializable]
    public class GGOBallState
    {
        public V3 pos, vel;
        public float spin;
        public string lastTouchId;
        public int lastTouchTeam = -1;
        public string lastTouchKind = "loose";
        public float sinceTouch;
        public float keeperNoise;
    }

    [Serializable]
    public class GGOActiveShot
    {
        public string shooterId;
        public int team;
        public string skillId;
        public bool onTarget;
        public bool special;
        public bool combo;
        public bool humanMachine;
        public float keeperPenalty;
        public float power = 1f;
        public float knockback;
        public float startedAt;
        // V0.7.3：曲坠弹地射球的活跃弹道状态（由 GGOMatchEngine 消费；null/0 表示普通射门）
        public float dropGravity = 0f;
        public float bounceDamp = 0f;
        public float bounceSideKick = 0f;
        public float bounceVYScale = 1f;
        public bool bounceDone = false;
        // V0.7.5 阶段4：连击/连携射门的后续波（0=单次；由引擎 ComboFollowUpsPending 统一调度并重新进入正常判定）
        public int followUpsLeft = 0;
    }

    /// <summary>V0.7.5：观测到的技能释放记录（供复制术/复刻术真实学习对手最近使用的招式）。</summary>
    public class GGOObservedSkillCast
    {
        public string skillId;
        public string playerId;
        public int team;
        public float clockMs;
    }

    [Serializable]
    public class GGOPendingPass
    {
        public string fromId;
        public int team;
        public string toId;
        public float startedAt;
        public string skillId;
        public string passType = "short";
    }

    [Serializable]
    public class GGOMatchEvent
    {
        public int seq;
        public string type;
        public float clockMs;
        public int team = -1;
        public string playerId;
        public string text;
        public float x, z;
        public string skillId;
        public bool special;
        public bool onTarget;
        public int scoreHome, scoreAway;
    }

    [Serializable]
    public class GGOFeedItem
    {
        public int id;
        public float clockMs;
        public string text;
        public string tone = "info";
    }

    [Serializable]
    public class GGOCommandResult
    {
        public bool ok;
        public string reason;
        public string understood;
    }

    [Serializable]
    public class GGOMatchConfig
    {
        public string activeLeaderId = "gao_xun";
        public string playerTeamId = "chizu";
        public List<string> starters = new List<string>();
        public string formationId = "chizu_diamond";
        public string opponentTeamId = "baiyasi";
        public float halfSeconds = 45f;
        public int seed = 20260714;
        public float recoveryScale = 1f;
        public bool autoSkills = true;
        // V0.7.8 平衡 A/B 开关：为 true 时 AI 不主动释放“观察学习类（复制术/复刻术）”技能，也不自动复刻已学招式（玩家手动不受影响）。
        public bool aiSkipsCopySkills = false;
        public bool applyGrowth = true;
        public int halfCount = 2;
        public float goalRestartMs = 2200f;
        public float freeKickMs = 650f;
        public int maxSubstitutions = 3;
        public bool allowExtraTime = false;
        public bool allowPenaltyShootout = false;
        public bool debugHold = false;
        public GGOMatchMode mode = GGOMatchMode.Exhibition;
    }

    [Serializable]
    public class GGOPlayerSummary
    {
        public string id, name, position;
        public string numberLabel;
        public int number, team, goals, shots, shotsOnTarget, passes, passesCompleted, tackles, tacklesWon, interceptions, saves, skillUses, comboUses, humanMachineUses;
        public int assists;
        public float rating, xpGained, minutesMs;
        public int levelAfter;
    }

    [Serializable]
    public class GGOMatchSummary
    {
        public int[] score = new int[2];
        public int winner = -1;
        public float totalClockMs;
        public float[] possessionMs = new float[2];
        public int[] shots = new int[2], shotsOnTarget = new int[2], passes = new int[2], passesCompleted = new int[2], tackles = new int[2], tacklesWon = new int[2], interceptions = new int[2], saves = new int[2], skillUses = new int[2], comboUses = new int[2], humanMachineUses = new int[2];
        public int[] shortPasses = new int[2], throughPasses = new int[2], longPasses = new int[2], dribbleActions = new int[2], counterAttacks = new int[2], arrayTriggers = new int[2];
        public int[] fouls = new int[2], freeKicks = new int[2], assists = new int[2], substitutions = new int[2];
        public List<GGOPlayerSummary> players = new List<GGOPlayerSummary>();
        public string leaderId, leaderName, formationName, opponentName;
        public string mvpPlayerId;
    }

    [Serializable]
    public class GGOBox
    {
        public string boxId;
        public string playerId;
        public int slotIndex;
        public bool inserted;
        public string status = "待插入";
        public string storageInfo = "GGO战箱 · 掌上机体收纳/能源补给";
        public string activationState = "未激活";
    }

    [Serializable]
    public class GGOGrowthSave
    {
        public List<GGOGrowthEntry> entries = new List<GGOGrowthEntry>();
    }

    [Serializable]
    public class GGOGrowthEntry
    {
        public string playerId;
        public int level;
        public float xp;
        public float xpToNext;
        public List<GrowthRecord> log = new List<GrowthRecord>();
        public float[] attributes;
        public List<SkillGrowthData> skillGrowth = new List<SkillGrowthData>();
        public List<MatchHistoryEntry> matchHistory = new List<MatchHistoryEntry>();
    }
}
