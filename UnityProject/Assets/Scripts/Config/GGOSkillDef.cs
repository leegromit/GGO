using System;
using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    public enum GGOSkillType { Shot, Pass, Dribble, Defense, Keeper, HumanMachine, Combo }
    public enum GGOSkillEffectKind { Shot, Pass, Dribble, Defense, Keeper, Block, ComboShot, ComboTackle, ComboDribble }
    public enum GGOSkillStatus { Implemented, DocumentedPending, EffectPendingVerification }

    /// <summary>
    /// 原作绝招配置（ScriptableObject）。所有技能通过配置管理，不在球员脚本中硬编码。
    /// 字段对应设定文档 §9.4；effect 参数驱动真实比赛判定（球速/弧线/抬升/拦截/抢断/扑救/盘带/封阻）。
    /// </summary>
    [CreateAssetMenu(menuName = "GGO/Skill", fileName = "Skill")]
    public class GGOSkillDef : ScriptableObject
    {
        [Header("身份与归属")]
        public string skillId;
        public string skillName;
        public GGOSkillType skillType;
        public GGOSkillEffectKind effectKind;
        public List<string> ownerPlayerIds = new List<string>();
        public List<string> comboParticipants = new List<string>();
        public string requiredLeaderId;
        public List<string> requiredLeaderIds = new List<string>();
        public string controllerId;
        public string sourceAccuracy; // 原作明确 / 动画确认 / 效果描述有限待核实 / 游戏设计建议
        public bool isOriginalSkill = true;
        public bool parametersAreOfficial = false; // 关键：游戏设计参数不是官方动画数据
        public string sourceStatus; // 原作明确 / 效果描述有限待核实 / 资料不足待核实
        public GGOSkillStatus implementationStatus = GGOSkillStatus.Implemented;
        public string verificationNote;
        [TextArea] public string description;

        [Header("表现资源（配置字段；程序化表现由运行时按 id 生成）")]
        public string animation;
        public string effectPrefab;
        public string soundEffect;
        public string specialCamera;

        [Header("消耗与条件")]
        public float energyCost = 20f;
        public float cooldown = 6f;
        public float duration = 2.5f;
        public float successProbability = 1f;
        public float recoverySeconds = 0f;
        public float syncCost = 0f;          // 人机合一：所需同步率阈值并消耗
        public float moraleCost = 0f;
        public bool comebackOnly = false;    // 落后/关键进攻/高强度对抗条件
        public float pressureThreshold = 0f;
        public float minAttackX = -1f;       // 归一化进攻坐标
        public float maxRange = 99f;         // 距对方球门最大距离（米）
        public float minAngle = 0f;          // 与球门夹角限制（度）
        public float maxAngle = 90f;
        public float comboRange = 0.8f;      // 组合技参与者与主球员/球的最大距离
        public float windup = 0f;            // 前摇（秒）
        public float recovery = 0f;          // 后摇（秒）
        public float turnAbility = 0f;       // 转向能力（0–100）
        public float frontalEvasion = 0f;    // 正面拦截规避概率（0–1）
        public float rotationDegrees = 0f;   // 旋转角度
        public float rotationSpeed = 0f;     // 旋转速度（度/秒）
        public float controlRetention = 1f;  // 控球保持率（0–1）
        public float closeEvasion = 0f;      // 近身防守规避概率（0–1）
        public float jumpHeight = 0f;        // 起跳高度（米）
        public float bodySpreadAngle = 0f;   // 身体展开角度（度）
        public float coverageRadius = 0f;    // 扑救覆盖半径（米）
        public float trajectoryChangeProbability = 0f; // 轨迹改变概率（0–1）
        public float successRate = 1f;       // 动作基础成功率（0–1）
        public float speedPenalty = 0f;      // 高速移动时成功率惩罚
        public float fatiguePenalty = 0f;    // 体能不足时成功率惩罚
        public float crowdPenalty = 0f;      // 多人包夹时成功率惩罚
        public float syncBonusMax = 0f;      // 领队同步/信心加成上限
        public float impactStrength = 0f;    // 冲击强度（0–1）
        public float failurePenalty = 0f;    // 失败惩罚（秒硬直）
        public float range = 0f;             // 技能范围（米）
        public bool reversePass = false;     // 逆转传球：改变进攻方向的长传
        public bool confidenceScaling = false; // 受领队信心影响
        public string triggerCondition;
        public string hitCondition;

        [Header("真实效果参数")]
        public float speedMultiplier = 1f;
        public float powerMultiplier = 1f;
        public float curveAccel = 0f;
        public float lift = 0f;
        public float accuracyBonus = 0f;
        public float tackleRangeBonus = 0f;
        public float interceptRadiusBonus = 0f;
        public float tackleSuccessBonus = 0f;
        public float saveReachBonus = 0f;
        public float saveSuccessBonus = 0f;
        public float dribbleSpeedMultiplier = 1f;
        public float tackleResistance = 0f;
        public float controlRadiusBonus = 0f;
        public float orbitRadius = 0f;
        public float feintInvulnerable = 0f;
        public float blockRadius = 0f;
        public float knockback = 0f;
        public float keeperReactionPenalty = 0f;
        public float passSpeedBonus = 0f;
        public float passAccuracyBonus = 0f;
        public bool afterimage = false;
        public bool blindRecovery = false;
        public bool autoIntercept = false;
        public bool omnidirectional = false;
        public string movementEffect;
        public string ballPhysicsEffect;
        // V0.7.3 阶段4：曲坠弹地射球（drop-down / bounce shot）真实弹道参数。
        // 高于起脚值：飞行中段额外下坠加速度（m/s²），使高抬升球在门前下坠；0 表示普通射门。
        public float dropGravity = 0f;
        // 首次落地时额外水平衰减系数（0..0.5）：减少落地后前冲，表现为“弹地改变轨迹”；0.12 表示保留 88% 水平速度。
        public float bounceDamp = 0f;
        // 首次触地后额外侧向偏折（m/s，沿射手进攻方向的横向），仅一次，用于弹地后改变前向/侧向轨迹。
        public float bounceSideKick = 0f;
        // 高于 0 时，球在第一次触地时保留额外垂直弹跳（与 BallBounceRestitution 相乘），并在门前略低；默认 1。
        public float bounceVYScale = 1f;
        // V0.7.4 阶段4：防守类“自动拦截/自动抢断”增强参数（游戏设计建议，非官方）。
        public float defenseAutoTackleSeconds = 0f;     // 贴身无球防守时自动抢断尝试频次倍率：1 + 该值（仅对 autoIntercept 防守生效）
        public float defenseInterceptCatchBonus = 0f;   // 拦截来球（传球）时的接球/截断概率加成（按拦截技术缩放）
        public float defenseReachMeters = 0f;           // 自动触及来球/持球人的额外物理半径（米）与释放时抢断延伸距离
        // V0.7.4 阶段4：极地急转——带球高速移动中瞬间向空当侧变向的角度（0 表示不触发瞬间变向，仅用持续盘带参数）。
        public float sharpCutDegrees = 0f;
        // V0.7.4 阶段4：狙击轨迹——为队友提供射门精度辅助（markForwardShot=true 时生效）；sniperAccuracyBonus 同 accuracyBonus 量纲。
        public bool sniperTrajectory = false;
        public float sniperAccuracyBonus = 0f;          // 狙击轨迹：队友射门精度加成（同 accuracyBonus 量纲）
        public float sniperRouteSeconds = 0f;           // 狙击轨迹：最佳角度/路线辅助持续秒数
        // V0.7.5 阶段4：复制术/复刻术——观察并学习对手最近真实释放的进攻类招式（游戏设计建议参数，非官方）。
        public bool learnsOpponentSkill = false;
        public float learnRadiusMeters = 1.8f;          // 观察距离（米；按场地的 AiDistanceScale 缩放，0 表示不限距离）
        public float learnedSkillSeconds = 12f;         // 学到的招式可复刻有效期（秒）
        public float learnedSkillPower = 0.8f;          // 复刻他招的威力缩放（模仿不完美）
        public float learnedSkillCooldownSeconds = 5f;  // 复刻一次后的冷却（秒）
        // V0.7.5 阶段4：高空/连携射门——自定义起脚垂直速度与水平缩放，真实改变抛物线（剑道连击波/火狮爪阵/蜂群）。
        public float launchVY = 0f;                     // >0 时覆盖默认升力直接给起脚垂直速度（m/s）
        public float launchHorizontalScale = 1f;        // 起脚水平速度缩放（<1 换取更长的滞空/更高弧线）
        public float launchExtraGravity = 0f;           // 起脚后额外重力（m/s²），让高弧线在门前下坠回到门框内
        // V0.7.5 阶段4：连击/连携后续波——主射门被门将脱手扑出或被封阻后，按间隔继续打出 follow-ups 次真实攻门。
        public int multiHitFollowUps = 0;               // 后续波次数（0=单次）
        public float multiHitIntervalSeconds = 0.16f;   // 相邻波间隔（秒）
        public string comboSequencer = "";              // 编排标记：kendo_double_wave / fire_lion_high_arc / hornet_swarm_relay
    }
}
