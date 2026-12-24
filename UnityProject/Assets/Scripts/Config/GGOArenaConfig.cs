using UnityEngine;

namespace GGO
{
    /// <summary>
    /// 第二阶段统一场地配置：球场/围挡/球门/机器人/足球尺寸、物理系数、AI 空间距离、技能空间缩放与镜头参数。
    /// 场景构建、比赛引擎、AI、技能与摄像机统一读取本配置；时间/能量/冷却等固定参数不随场地放大。
    /// 注意：本原型足球/机器人使用自研确定性物理（非 Unity Rigidbody/Collider），碰撞半径由本配置派生。
    /// </summary>
    [CreateAssetMenu(menuName = "GGO/Arena Config", fileName = "GGOArenaConfig")]
    public class GGOArenaConfig : ScriptableObject
    {
        [Header("第一轮测试基准（目标值）")]
        public float FieldLength = 10.0f;
        public float FieldWidth = 6.25f;
        public float RobotHeight = 0.24f;
        public float RobotWidth = 0.18f;
        public float BallDiameter = 0.10f;
        public float GoalWidth = 1.40f;
        public float GoalHeight = 0.50f;
        public float BoundaryMargin = 0.35f;

        [Header("场景派生尺寸（米）")]
        public float GoalDepth = 0.30f;
        public float PostRadius = 0.025f;
        public float CrossbarRadius = 0.020f;
        public float ArenaHeight = 0.70f;
        public float RimThickness = 0.05f;
        public float ArenaLength = 10.80f;
        public float ArenaWidth = 7.05f;
        public float PitchLineWidth = 0.030f;

        [Header("足球物理（自研确定性物理系数；质量/阻力为配置元数据）")]
        public float BallMass = 0.12f;
        public float BallLinearDrag = 0.19f;
        public float BallAngularDrag = 0.9f;
        public float BallRollFriction = 0.58f;
        public float BallDragK = 0.19f;
        public float BallGravity = 9.81f;
        public float BallBounceRestitution = 0.46f;
        public float BallSpinDecay = 0.9f;
        public float WallRestitution = 0.56f;
        public float WallTangentDamping = 0.82f;
        public float PostRestitution = 0.66f;
        public float CrossbarRestitution = 0.62f;
        public float NetRestitution = 0.18f;
        // V0.3.2 球速再降：用户反馈球速仍偏快；传球最慢、射门居中、通用球速同步下调
        public float BallSpeedScale = 1.30f;
        public float PassSpeedScale = 1.15f;
        public float ShotSpeedScale = 1.45f;
        public float ShotLiftScale = 1.25f;
        public float CurveScale = 1.35f;
        public float PassErrorDistanceScale = 1.45f;
        public float PassDistanceScale = 2.15f;
        public float ShotDistanceScale = 2.25f;

        [Header("球员/机器人比例与移动")]
        public float RobotCollisionRadius = 0.075f;
        public float PlayerSeparation = 0.15f;
        public float PlayerSpeedScale = 1.85f;
        public float KeeperSpeedScale = 2.10f;
        public float PlayerAccelScale = 2.0f;
        public float PlayerTurnScale = 1.05f;
        public float BallTouchRadius = 0.10f;
        public float BallControlOffset = 0.075f;
        public float TackleRange = 0.20f; // 必须大于 PlayerSeparation(0.15)，否则球员软碰撞后无法进入抢断范围
        // V0.4.1 门将：扩大基础覆盖/出击后的有效扑救线，让主动站位与预判真正参与扑救判定
        public float KeeperReachBase = 0.12f;
        public float KeeperReachReaction = 0.055f;
        public float KeeperReachAgility = 0.03f;
        public float KeeperReachBonus = 0.02f;
        public float KeeperReachScale = 2.0f;
        public float KeeperSaveZone = 0.55f;
        public float KeeperSaveLine = 0.42f;
        public float KeeperSaveHeight = 0.34f;
        public float KeeperNoiseScale = 1.6f;

        [Header("技能空间参数缩放（时间/能量/冷却不变）")]
        public float SkillMaxRangeScale = 2.5f;
        public float SkillComboRangeScale = 2.5f;
        public float SkillBlockRadiusScale = 2.5f;
        public float SkillCoverageRadiusScale = 2.5f;
        public float SkillJumpHeightScale = 1.0f;
        public float SkillOrbitScale = 1.6f;
        public float SkillControlRadiusScale = 1.6f;
        public float SkillTackleRangeScale = 1.6f;
        public float SkillInterceptRadiusScale = 1.6f;
        public float SkillKnockbackScale = 1.65f;
        public float SkillRangeParamScale = 2.5f;
        public float ArrayDistanceScale = 2.0f; // V0.4.1 节奏/站位调整后略收紧战阵判定距离，保证 AI 仍能稳定形成多套战阵

        [Header("AI 空间距离（米，按新场地重新标定）")]
        public float AiDistanceScale = 2.5f;
        public float SupportDistance = 0.525f;
        public float SupportAvoidRadius = 0.3125f;
        public float MarkDistance = 0.2125f;
        public float PressLead = 0.175f;
        public float PressGoalSide = 0.125f;
        public float SecondPressGoalSide = 0.35f;
        public float CarryAvoidRadius = 0.75f;
        public float CarryDangerBase = 0.20f;
        public float CarryDangerRange = 0.75f;
        public float LooseBallLead = 0.40f;
        public float KeeperSweepRadius = 0.625f;
        public float KeeperCoverageRadius = 0.50f;
        public float PressDistance = 1.25f;
        public float SecondPressDistance = 1.375f;
        public float SupportSpacing = 0.50f;
        public float TackleAttemptRange = 0.20f;
        public float MarkGoalSide = 0.2125f;
        public float KeeperLineOffset = 0.125f;

        [Header("摄像机（新场地）")]
        public Vector3 TacticalPosition = new Vector3(0f, 8.8f, 12.2f);
        public Vector3 TacticalTarget = new Vector3(0f, 0f, 0f);
        public float TacticalFov = 38f;
        public Vector3 FollowOffset = new Vector3(0.75f, 3.25f, 6.5f);
        public float FollowFov = 40f;
        public Vector3 SidePosition = new Vector3(1.0f, 2.75f, 10.25f);
        public Vector3 SideTarget = new Vector3(0f, 0.15f, 0f);
        public float SideFov = 36f;
        public Vector3 PreviewPosition = new Vector3(0f, 6.0f, 9.0f);
        public Vector3 PreviewTarget = new Vector3(0f, 0.05f, 0f);
        public float PreviewFov = 42f;

        // ===== 派生属性（统一读取，不在各脚本重复写死） =====
        public float PitchHalfL => FieldLength * 0.5f;
        public float PitchHalfW => FieldWidth * 0.5f;
        public float ContainmentHalfL => PitchHalfL + BoundaryMargin;
        public float ContainmentHalfW => PitchHalfW + BoundaryMargin;
        public float BallRadius => BallDiameter * 0.5f;
        public float GoalHalfWidth => GoalWidth * 0.5f;
        public float GoalLineX => PitchHalfL; // 球门位于底线上（±4.0m），不是围挡边界
        public float GoalBackX => PitchHalfL + GoalDepth; // 球网后沿（±4.30m，位于 0.35m 缓冲区内）
        public float PlayerBoundX => ContainmentHalfL - RobotCollisionRadius;
        public float PlayerBoundZ => ContainmentHalfW - RobotCollisionRadius;
        public float RobotScale => RobotHeight / 0.21f; // 程序化机器人原始模型约 0.21m 高
        public float BallVisualScale => BallDiameter / 0.05f; // 原始球体直径 0.05m（旧 0.025 半径 ×2）

        public static GGOArenaConfig CreateDefault()
        {
            return CreateInstance<GGOArenaConfig>();
        }
    }
}
