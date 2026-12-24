using System.Collections.Generic;
using UnityEngine;

namespace GGO
{
    public enum GGOBrainRequest { None, Pass, Shoot, Skill, LearnedReuse }

    public class GGOBrainOutput
    {
        public GGOBrainMode mode = GGOBrainMode.Kickoff;
        public string reason = "";
        public V2? target;
        public float urgency = 0.4f;
        public GGOBrainRequest request = GGOBrainRequest.None;
        public string skillId;
    }

    /// <summary>
    /// 每名 GGO 球员独立的大脑：感知 → 个性/角色/领队/战术/战阵/人机合一加权 → 显式行为模式 → 移动目标/动作请求。
    /// 不同原作球员拥有不同决策偏好（潜龙强攻/逆境潜能、核能组织拦截、流星边路突破、铁甲后防保护、疾电高速/零角度、影眼观察扑救）。
    /// </summary>
    public static class GGOBrain
    {
        public class Profile
        {
            public float shotAppetite = 1f, passFocus = 1f, dribbleFlair = 1f, pressDrive = 1f, riskTolerance = 1f;
            public float supportRun = 0.6f, holdBack = 0.2f, comebackBoost = 0f, keeperAggression = 0.5f, comboAffinity = 0.5f, humanMachineAffinity = 0.5f;
            public string style = "";
        }

        static readonly Dictionary<string, Profile> Profiles = new Dictionary<string, Profile>
        {
            { "chizu_myth", new Profile { shotAppetite = 1.38f, passFocus = 0.62f, dribbleFlair = 1.0f, pressDrive = 0.55f, riskTolerance = 1.15f, supportRun = 0.9f, holdBack = 0.05f, comebackBoost = 0.35f, comboAffinity = 0.7f, humanMachineAffinity = 1.0f, style = "强攻型：主动寻找射门机会、爆发突破、逆境潜能" } },
            { "chizu_dynamo", new Profile { shotAppetite = 0.55f, passFocus = 1.42f, dribbleFlair = 0.72f, pressDrive = 0.95f, riskTolerance = 0.72f, supportRun = 0.85f, holdBack = 0.55f, comboAffinity = 0.95f, humanMachineAffinity = 0.85f, style = "组织型队长：连接前后场、拦截、团队协调、安全出球" } },
            { "chizu_satellite", new Profile { shotAppetite = 0.95f, passFocus = 0.78f, dribbleFlair = 1.42f, pressDrive = 0.6f, riskTolerance = 1.1f, supportRun = 1.0f, holdBack = 0.05f, comboAffinity = 1.0f, humanMachineAffinity = 0.8f, style = "边路突破型：高速盘带、边路空间、复杂动作摆脱" } },
            { "chizu_titan", new Profile { shotAppetite = 0.22f, passFocus = 0.7f, dribbleFlair = 0.22f, pressDrive = 0.95f, riskTolerance = 0.3f, supportRun = 0.15f, holdBack = 1.0f, comboAffinity = 0.9f, humanMachineAffinity = 0.8f, style = "防守型：保护禁区、卡位、抢断拦截、不轻易离开后防" } },
            { "chizu_swift", new Profile { shotAppetite = 0.9f, passFocus = 0.62f, dribbleFlair = 1.15f, pressDrive = 0.6f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.12f, comboAffinity = 1.0f, humanMachineAffinity = 0.75f, style = "极速自由人：高速移动、特殊角度射门、能源管理、与流星组合" } },
            { "chizu_shadow", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.55f, humanMachineAffinity = 0.95f, style = "观察反应型门将：判断射门方向、弹跳扑救、残影扑救" } },
            { "chizu_shield", new Profile { shotAppetite = 0f, passFocus = 0.72f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.35f, style = "防御屏障型门将：扩大覆盖面积、改变来球轨迹（神盾）、逆转传球；杨聪信心影响判断稳定性" } },
            { "baiyasi_cobra", new Profile { shotAppetite = 1.25f, passFocus = 0.62f, dribbleFlair = 1.35f, pressDrive = 0.55f, riskTolerance = 1.15f, supportRun = 0.9f, holdBack = 0.05f, style = "柏亚斯队长/翼锋：射门与跑位、蛇形盘带/射门（眼镜蛇盘球、魔蛇射球）" } },
            { "baiyasi_dynamo", new Profile { shotAppetite = 0.5f, passFocus = 1.35f, dribbleFlair = 0.75f, pressDrive = 0.95f, riskTolerance = 0.7f, supportRun = 0.8f, holdBack = 0.55f, comboAffinity = 0.8f, style = "柏亚斯全能中场：拦截与组织" } },
            { "baiyasi_wildhorse", new Profile { shotAppetite = 0.15f, passFocus = 0.6f, dribbleFlair = 0.2f, pressDrive = 0.95f, riskTolerance = 0.25f, supportRun = 0.08f, holdBack = 1.0f, style = "力量型后卫：优先保护后防区域、封堵前锋突破线路、服从艾姆防守部署、与滑翔双后卫协同" } },
            { "baiyasi_glider", new Profile { shotAppetite = 0.15f, passFocus = 0.72f, dribbleFlair = 0.25f, pressDrive = 0.85f, riskTolerance = 0.35f, supportRun = 0.2f, holdBack = 0.85f, style = "移动补位型后卫：横向防守移动、补位、观察对方边锋、与野马形成覆盖、后场传球" } },
            { "baiyasi_shadow", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.55f, style = "柏亚斯门将：反应与扑救" } },
            { "samba_wuji", new Profile { shotAppetite = 1.35f, passFocus = 0.72f, dribbleFlair = 1.45f, pressDrive = 0.55f, riskTolerance = 1.2f, supportRun = 0.9f, holdBack = 0.05f, comboAffinity = 0.8f, style = "森巴队长/核心前锋：盘带、射门、身体平衡，灵活进攻" } },
            { "samba_gangtie", new Profile { shotAppetite = 0.35f, passFocus = 0.85f, dribbleFlair = 1.35f, pressDrive = 0.8f, riskTolerance = 0.95f, supportRun = 0.45f, holdBack = 0.65f, style = "森巴后卫：优秀盘带能力、参与推进、森巴魔术脚/极地急转" } },
            { "samba_feisha", new Profile { shotAppetite = 0.55f, passFocus = 1.15f, dribbleFlair = 0.9f, pressDrive = 0.8f, riskTolerance = 0.85f, supportRun = 0.65f, holdBack = 0.55f, style = "森巴中场：灵活配合、串联攻防（详细技能待核实）" } },
            { "samba_shengjilong", new Profile { shotAppetite = 0.65f, passFocus = 1.25f, dribbleFlair = 0.95f, pressDrive = 0.75f, riskTolerance = 0.9f, supportRun = 0.75f, holdBack = 0.45f, style = "森巴中场：技术型组织与灵活进攻（详细技能待核实）" } },
            { "samba_longjuan", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.55f, style = "森巴门将：世界级守门员、单手扑救、十字架扑救" } },
            { "lions_shihou", new Profile { shotAppetite = 1.25f, passFocus = 1.05f, dribbleFlair = 0.85f, pressDrive = 0.65f, riskTolerance = 1.05f, supportRun = 0.85f, holdBack = 0.1f, comboAffinity = 0.8f, style = "三狮队长/前锋：弯月射球、弯月长传、弯月拦截、全弯月扫堂" } },
            { "lions_xinyue", new Profile { shotAppetite = 0.45f, passFocus = 1.45f, dribbleFlair = 0.75f, pressDrive = 0.8f, riskTolerance = 0.8f, supportRun = 0.8f, holdBack = 0.55f, style = "三狮中场：组织核心、半弯月传球/弯月长传" } },
            { "lions_chuanyunjian", new Profile { shotAppetite = 0.2f, passFocus = 0.75f, dribbleFlair = 0.25f, pressDrive = 1.0f, riskTolerance = 0.35f, supportRun = 0.15f, holdBack = 0.95f, style = "三狮后卫：弯月拦截、弯月扫堂腿、全弯月扫堂" } },
            { "lions_chengbao", new Profile { shotAppetite = 0.55f, passFocus = 0.75f, dribbleFlair = 0.3f, pressDrive = 0.9f, riskTolerance = 0.55f, supportRun = 0.25f, holdBack = 0.85f, style = "三狮后卫：外弯月射球、弯月射球、弯月扫堂腿" } },
            { "lions_jintang", new Profile { shotAppetite = 0f, passFocus = 0.8f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "三狮门将：弯月扑救、弯月长传" } },
            { "tango_core", new Profile { shotAppetite = 1.2f, passFocus = 0.9f, dribbleFlair = 1.3f, pressDrive = 0.55f, riskTolerance = 1.05f, supportRun = 0.85f, holdBack = 0.1f, style = "探戈核心/前锋：玫瑰盘球、玫瑰毒藤拦截、花粉射球" } },
            { "tango_jiandao", new Profile { shotAppetite = 0.8f, passFocus = 1.15f, dribbleFlair = 1.0f, pressDrive = 0.85f, riskTolerance = 0.9f, supportRun = 0.75f, holdBack = 0.35f, style = "探戈进攻中场：毒藤拦截、毒藤传球、技术全面" } },
            { "tango_shujian", new Profile { shotAppetite = 0.45f, passFocus = 1.2f, dribbleFlair = 0.75f, pressDrive = 0.95f, riskTolerance = 0.75f, supportRun = 0.65f, holdBack = 0.55f, style = "探戈后腰：毒藤拦截、毒藤传球、攻守平衡" } },
            { "tango_tengman", new Profile { shotAppetite = 0.2f, passFocus = 0.9f, dribbleFlair = 0.45f, pressDrive = 0.95f, riskTolerance = 0.4f, supportRun = 0.25f, holdBack = 0.9f, style = "探戈后卫：毒藤拦截、毒藤传球、防守协作" } },
            { "tango_jingji", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "探戈门将：详细技能待核实，基础守门" } },
            { "flying_bird_hayabusa", new Profile { shotAppetite = 1.15f, passFocus = 0.85f, dribbleFlair = 1.35f, pressDrive = 0.75f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.05f, style = "飞鸟自由人/核心：天鸟展翅、天鸟滑翔、剑道连击波（二刀流）、天鸟斩；攻防兼备" } },
            { "flying_bird_yingzhua", new Profile { shotAppetite = 1.25f, passFocus = 0.7f, dribbleFlair = 0.9f, pressDrive = 0.55f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.05f, style = "飞鸟前锋：天鸟斩、快速前插抢点" } },
            { "flying_bird_fenghuang", new Profile { shotAppetite = 1.0f, passFocus = 0.8f, dribbleFlair = 1.1f, pressDrive = 0.6f, riskTolerance = 1.0f, supportRun = 0.95f, holdBack = 0.1f, style = "飞鸟翼锋：天鸟斩、边路快速移动" } },
            { "flying_bird_tianhuo", new Profile { shotAppetite = 1.05f, passFocus = 0.75f, dribbleFlair = 1.05f, pressDrive = 0.6f, riskTolerance = 1.0f, supportRun = 0.95f, holdBack = 0.1f, style = "飞鸟翼锋：天鸟斩、快速移动与边路冲击" } },
            { "flying_bird_tieyu", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "飞鸟门将：详细技能待核实，基础守门" } },
            { "doha_dianji", new Profile { shotAppetite = 0.85f, passFocus = 1.15f, dribbleFlair = 0.85f, pressDrive = 0.95f, riskTolerance = 0.9f, supportRun = 0.85f, holdBack = 0.35f, style = "多哈哥中场：狮爪拦截、团队配合、全力进攻" } },
            { "doha_qingshi", new Profile { shotAppetite = 1.25f, passFocus = 0.7f, dribbleFlair = 0.8f, pressDrive = 0.55f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.05f, style = "多哈哥前锋：火狮头槌、高空争顶、抢点" } },
            { "doha_hanlei", new Profile { shotAppetite = 1.25f, passFocus = 0.7f, dribbleFlair = 0.8f, pressDrive = 0.55f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.05f, style = "多哈哥前锋：火狮头槌、高空争顶、抢点" } },
            { "doha_huoyan", new Profile { shotAppetite = 0.2f, passFocus = 0.8f, dribbleFlair = 0.35f, pressDrive = 0.9f, riskTolerance = 0.4f, supportRun = 0.25f, holdBack = 0.9f, style = "多哈哥后卫：详细技能待核实，防守协作" } },
            { "doha_dongjie", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "多哈哥门将：详细技能待核实，基础守门" } },
            { "shura_fuke", new Profile { shotAppetite = 1.2f, passFocus = 0.9f, dribbleFlair = 1.3f, pressDrive = 0.6f, riskTolerance = 1.1f, supportRun = 0.9f, holdBack = 0.05f, style = "修罗门复刻：幽灵盘球、幽灵火焰射球、幽灵射球、复制术（工程近似）" } },
            { "shura_clone_satellite", new Profile { shotAppetite = 0.9f, passFocus = 0.75f, dribbleFlair = 1.35f, pressDrive = 0.6f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.08f, style = "克隆流星：黑暗引力盘球、边路突破" } },
            { "shura_clone_dynamo", new Profile { shotAppetite = 0.5f, passFocus = 1.3f, dribbleFlair = 0.75f, pressDrive = 0.95f, riskTolerance = 0.75f, supportRun = 0.8f, holdBack = 0.5f, style = "克隆核能：黑暗全方位拦截、中场组织" } },
            { "shura_clone_titan", new Profile { shotAppetite = 0.2f, passFocus = 0.7f, dribbleFlair = 0.25f, pressDrive = 0.95f, riskTolerance = 0.3f, supportRun = 0.15f, holdBack = 1f, style = "克隆铁甲：黑暗战车铲球、后防保护" } },
            { "shura_clone_shadow", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.55f, style = "克隆影眼：黑暗残影扑救、门将" } },
            { "shura_clone_swift", new Profile { shotAppetite = 0.9f, passFocus = 0.65f, dribbleFlair = 1.1f, pressDrive = 0.6f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.1f, style = "克隆疾电：黑暗零角度射球、极速自由人" } },
            { "shura_clone_shield", new Profile { shotAppetite = 0f, passFocus = 0.72f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.35f, style = "克隆战盾：黑暗神盾、门将" } },
            { "shen_dun_air_boss", new Profile { shotAppetite = 1.05f, passFocus = 1.1f, dribbleFlair = 0.8f, pressDrive = 0.85f, riskTolerance = 0.9f, supportRun = 0.85f, holdBack = 0.35f, style = "神盾中场核心：空中霸王、弹跳力量、高空争顶与反击组织" } },
            { "shen_dun_block", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.45f, style = "神盾替补门将：封阻、基础守门；详细技能待核实" } },
            { "shen_dun_intercept", new Profile { shotAppetite = 0.2f, passFocus = 0.8f, dribbleFlair = 0.35f, pressDrive = 0.95f, riskTolerance = 0.4f, supportRun = 0.25f, holdBack = 0.9f, style = "神盾后卫：截击、防守协作" } },
            { "shen_dun_yujun", new Profile { shotAppetite = 0.2f, passFocus = 0.8f, dribbleFlair = 0.35f, pressDrive = 0.95f, riskTolerance = 0.4f, supportRun = 0.25f, holdBack = 0.9f, style = "神盾后卫：御军、防守协作" } },
            { "shen_dun_break", new Profile { shotAppetite = 0.2f, passFocus = 0.8f, dribbleFlair = 0.35f, pressDrive = 0.95f, riskTolerance = 0.4f, supportRun = 0.25f, holdBack = 0.9f, style = "神盾后卫：破裂、防守协作" } },
            { "yiqing_leiting", new Profile { shotAppetite = 1.2f, passFocus = 1.0f, dribbleFlair = 0.85f, pressDrive = 0.6f, riskTolerance = 1.0f, supportRun = 0.9f, holdBack = 0.05f, style = "一清前锋：异漩涡射球、异漩涡传球、长传团队配合" } },
            { "yiqing_tianwang", new Profile { shotAppetite = 1.05f, passFocus = 1.05f, dribbleFlair = 0.95f, pressDrive = 0.6f, riskTolerance = 1.0f, supportRun = 0.95f, holdBack = 0.08f, style = "一清翼锋：异漩涡射球、异漩涡传球、边路团队配合" } },
            { "yiqing_xuanfeng", new Profile { shotAppetite = 0.75f, passFocus = 1.25f, dribbleFlair = 0.85f, pressDrive = 0.85f, riskTolerance = 0.85f, supportRun = 0.8f, holdBack = 0.4f, style = "一清中场：异漩涡射球、异漩涡传球、组织与长传" } },
            { "yiqing_xunlei", new Profile { shotAppetite = 0.35f, passFocus = 1.0f, dribbleFlair = 0.55f, pressDrive = 0.95f, riskTolerance = 0.5f, supportRun = 0.35f, holdBack = 0.85f, style = "一清后卫：异漩涡射球、异漩涡传球、防守协作" } },
            { "yiqing_fanshe", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "一清门将：详细技能待核实，基础守门" } },
            { "phantom_huoshi", new Profile { shotAppetite = 1.15f, passFocus = 0.8f, dribbleFlair = 0.95f, pressDrive = 0.75f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.08f, style = "魔法幻影闪闪队翼锋：闪星射球、强硬身体对抗" } },
            { "phantom_huohua", new Profile { shotAppetite = 1.15f, passFocus = 0.8f, dribbleFlair = 0.95f, pressDrive = 0.75f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.08f, style = "魔法幻影闪闪队翼锋：闪星射球、强硬身体对抗" } },
            { "phantom_hongzha", new Profile { shotAppetite = 0.2f, passFocus = 0.75f, dribbleFlair = 0.3f, pressDrive = 1.05f, riskTolerance = 0.35f, supportRun = 0.2f, holdBack = 0.95f, style = "魔法幻影闪闪队后卫：强硬防守、身体对抗；详细技能待核实" } },
            { "phantom_huihuai", new Profile { shotAppetite = 0.2f, passFocus = 0.75f, dribbleFlair = 0.3f, pressDrive = 1.05f, riskTolerance = 0.35f, supportRun = 0.2f, holdBack = 0.95f, style = "魔法幻影闪闪队后卫：强硬防守、身体对抗；详细技能待核实" } },
            { "phantom_wushi", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "魔法幻影闪闪队门将：详细技能待核实，基础守门" } },
            { "wheel_fuke", new Profile { shotAppetite = 1.15f, passFocus = 0.9f, dribbleFlair = 1.15f, pressDrive = 0.6f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.05f, style = "飞轮队前锋：复刻术（工程近似）、观察对手、逆境冷静" } },
            { "wheel_lieying", new Profile { shotAppetite = 1.0f, passFocus = 0.85f, dribbleFlair = 1.1f, pressDrive = 0.6f, riskTolerance = 1.0f, supportRun = 0.95f, holdBack = 0.08f, style = "飞轮队翼锋：猎鹰、边路速度；详细技能待核实" } },
            { "wheel_shentou", new Profile { shotAppetite = 0.95f, passFocus = 0.9f, dribbleFlair = 1.05f, pressDrive = 0.6f, riskTolerance = 1.0f, supportRun = 0.95f, holdBack = 0.08f, style = "飞轮队翼锋：渗透、边路内切；详细技能待核实" } },
            { "wheel_zhanfu", new Profile { shotAppetite = 0.2f, passFocus = 0.8f, dribbleFlair = 0.35f, pressDrive = 0.95f, riskTolerance = 0.4f, supportRun = 0.25f, holdBack = 0.9f, style = "飞轮队后卫：战斧、防守协作；详细技能待核实" } },
            { "wheel_tiemian", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "飞轮队门将：铁面、基础守门；详细技能待核实" } },
            { "wolf_zhongpao", new Profile { shotAppetite = 1.3f, passFocus = 0.9f, dribbleFlair = 0.7f, pressDrive = 0.55f, riskTolerance = 1.05f, supportRun = 0.85f, holdBack = 0.05f, style = "军狼自由人：狙击射球、狙击传球、强力远射" } },
            { "wolf_siling", new Profile { shotAppetite = 0.8f, passFocus = 1.3f, dribbleFlair = 0.75f, pressDrive = 0.85f, riskTolerance = 0.9f, supportRun = 0.8f, holdBack = 0.35f, style = "军狼中场：狙击轨迹、狙击传球、判断最佳射门角度" } },
            { "wolf_daodan", new Profile { shotAppetite = 1.2f, passFocus = 0.9f, dribbleFlair = 0.8f, pressDrive = 0.6f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.05f, style = "军狼自由人：导弹射球、狙击传球、凌空进攻" } },
            { "wolf_yulei", new Profile { shotAppetite = 1.15f, passFocus = 0.9f, dribbleFlair = 0.85f, pressDrive = 0.6f, riskTolerance = 1.05f, supportRun = 0.9f, holdBack = 0.05f, style = "军狼自由人：鱼雷射球、狙击传球、射门方向变化" } },
            { "wolf_leida", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "军狼门将：雷达、基础守门；详细技能待核实" } },
            { "hornet_chongfeng", new Profile { shotAppetite = 1.25f, passFocus = 0.9f, dribbleFlair = 1.0f, pressDrive = 0.7f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.05f, style = "大黄蜂前锋：蜂群迭影射球、三人蜂群迭影射球、锋线协作" } },
            { "hornet_lengfeng", new Profile { shotAppetite = 1.1f, passFocus = 0.9f, dribbleFlair = 1.1f, pressDrive = 0.7f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.08f, style = "大黄蜂翼锋：蜂群迭影射球、快速进攻" } },
            { "hornet_pofeng", new Profile { shotAppetite = 1.1f, passFocus = 0.9f, dribbleFlair = 1.1f, pressDrive = 0.7f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.08f, style = "大黄蜂翼锋：蜂群迭影射球、快速进攻" } },
            { "hornet_cizhen", new Profile { shotAppetite = 0.2f, passFocus = 0.8f, dribbleFlair = 0.35f, pressDrive = 1.0f, riskTolerance = 0.4f, supportRun = 0.25f, holdBack = 0.9f, style = "大黄蜂后卫：黄蜂尾上针、防守协作" } },
            { "hornet_fengchao", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "大黄蜂门将：蜂巢、基础守门；详细技能待核实" } },
            { "demon_heidi", new Profile { shotAppetite = 1.35f, passFocus = 0.85f, dribbleFlair = 1.2f, pressDrive = 0.65f, riskTolerance = 1.1f, supportRun = 0.9f, holdBack = 0.05f, style = "恶魔之名中锋黑帝：鬼龙卷射球、鬼龙卷盘球、魔眼射球、鬼龙火焰射球；多技能顶级前锋" } },
            { "demon_jianmie", new Profile { shotAppetite = 0.9f, passFocus = 1.15f, dribbleFlair = 0.8f, pressDrive = 0.95f, riskTolerance = 0.9f, supportRun = 0.8f, holdBack = 0.45f, style = "恶魔之名后腰歼灭：鬼弧射球、鬼潜拦截；中场组织与拦截" } },
            { "demon_baopo", new Profile { shotAppetite = 0.95f, passFocus = 0.85f, dribbleFlair = 1.3f, pressDrive = 0.6f, riskTolerance = 1.05f, supportRun = 0.95f, holdBack = 0.08f, style = "恶魔之名翼锋爆破：鬼影盘球、速度与盘带" } },
            { "demon_pohuai", new Profile { shotAppetite = 0.2f, passFocus = 0.75f, dribbleFlair = 0.3f, pressDrive = 1.05f, riskTolerance = 0.35f, supportRun = 0.2f, holdBack = 0.95f, style = "恶魔之名后卫破坏：鬼影镰刀脚、二段鬼影镰刀脚；快速强硬拦截" } },
            { "demon_gaishitaibao", new Profile { shotAppetite = 0f, passFocus = 0.7f, dribbleFlair = 0.05f, pressDrive = 0.3f, riskTolerance = 0.3f, supportRun = 0f, holdBack = 1f, keeperAggression = 0.5f, style = "恶魔之名门将盖世太保：破灭冲击、强力门将" } },
        };

        public static Profile GetProfile(GGOPlayerRuntime p)
        {
            if (Profiles.TryGetValue(p.Id, out var pr)) return pr;
            return new Profile { shotAppetite = 0.8f + p.card.shooting / 250f, passFocus = 0.7f + p.card.passing / 250f, dribbleFlair = 0.7f + p.card.dribbling / 250f, pressDrive = 0.7f + p.card.tackling / 250f, riskTolerance = 0.8f, supportRun = 0.6f, holdBack = p.IsKeeper ? 1f : 0.2f };
        }

        public static GGOBrainOutput Think(GGOMatchEngine e, GGOPlayerRuntime p)
        {
            var o = new GGOBrainOutput { mode = p.mode, reason = p.reason, target = null, urgency = 0.4f };
            if (p.actionLock > 0f || p.foulLock > 0f)
            {
                o.mode = p.mode; o.reason = p.foulLock > 0f ? "受冲撞硬直，恢复重心" : "完成技术动作"; o.target = null; o.urgency = 0f; return o;
            }
            if (p.debugHold)
            {
                o.mode = p.mode; o.reason = "等待领队指令"; o.target = null; o.urgency = 0f; return o;
            }
            bool canDecide = e.ClockMs >= p.nextThinkAt;
            if (canDecide) p.nextThinkAt = e.ClockMs + 180f;
            var carrier = e.CarrierId != null ? e.FindPlayer(e.CarrierId) : null;
            if (p.IsKeeper) return KeeperBrain(e, p, o, carrier, canDecide);
            if (carrier == p) return OnBall(e, p, o, canDecide);
            if (carrier != null && carrier.team == p.team) return OffBallAttack(e, p, o, carrier);
            if (carrier != null && carrier.team != p.team) return Defend(e, p, o, carrier, canDecide);
            return LooseBall(e, p, o);
        }

        static GGOBrainOutput OnBall(GGOMatchEngine e, GGOPlayerRuntime p, GGOBrainOutput o, bool canDecide)
        {
            var prof = GetProfile(p);
            var team = e.Teams[p.team]; var opp = e.Teams[1 - p.team]; var tactic = GGOTactics.Get(team.tacticId);
            var leader = p.team == 0 ? e.ActiveLeader : null;
            float styleShot = team.def != null ? team.def.shootingPreference : 1f;
            float styleDribble = team.def != null ? team.def.dribblePreference : 1f;
            float stylePass = team.def != null ? team.def.passingPreference : 1f;
            float styleDefense = team.def != null ? team.def.defenseAggression : 1f;
            // 领队明确指令优先
            if (p.intent != null && p.intent.type == GGOCommandType.Pass)
            {
                var opts = e.EvaluatePassOptions(p, true, false);
                if (opts.Count > 0) { o.mode = GGOBrainMode.Pass; o.reason = $"领队要求传球 → 找到 {e.FindPlayer(opts[0].targetId)?.Name}"; o.request = GGOBrainRequest.Pass; return o; }
                o.mode = GGOBrainMode.Carry; o.reason = "领队要求传球，但暂无出球点 → 先护球调整脚步"; o.target = CarryTarget(e, p); o.urgency = 0.3f; return o;
            }
            if (p.intent != null && p.intent.type == GGOCommandType.Shoot)
            {
                o.mode = GGOBrainMode.Shoot; o.reason = "领队要求射门 → 摆腿起脚攻门"; o.request = GGOBrainRequest.Shoot; return o;
            }
            // 自动绝招（真实资格校验；人机合一/组合技需满足各自条件）
            if (canDecide && e.Config.autoSkills)
            {
                var skills = e.Skills.SkillsForPlayer(p.Id);
                foreach (var s in skills)
                {
                    // V0.7.8：AI 仅在“尚未学会任何招式且当前确有可观察的对手进攻招式”时才主动释放复制术/复刻术，避免无目标空放浪费能量/冷却（玩家手动不受限）
                    if (s.learnsOpponentSkill && (e.Config.aiSkipsCopySkills || !string.IsNullOrEmpty(p.learnedSkillId) || !e.Skills.HasLearnableOpponentCast(e, p, s))) continue;
                    if (e.Skills.CheckEligibility(e, p, s) != null) continue;
                    float chance = 0f;
                    switch (s.effectKind)
                    {
                        case GGOSkillEffectKind.Shot:
                        case GGOSkillEffectKind.ComboShot:
                            chance = 0.26f * prof.shotAppetite * styleShot + (p.intent != null && p.intent.type == GGOCommandType.Shoot ? 0.5f : 0f);
                            break;
                        case GGOSkillEffectKind.Dribble:
                        case GGOSkillEffectKind.ComboDribble:
                            chance = 0.16f * prof.dribbleFlair * styleDribble + (NearestOppDist(p, opp.players) < e.Arena.SupportDistance ? 0.12f : 0f);
                            break;
                        case GGOSkillEffectKind.Pass:
                            chance = 0.16f * prof.passFocus * stylePass;
                            break;
                        case GGOSkillEffectKind.Block:
                            chance = 0.22f * styleDefense;
                            break;
                        default: chance = 0f; break;
                    }
                    if (s.skillType == GGOSkillType.HumanMachine) chance *= 0.75f;
                    if (s.skillType == GGOSkillType.Combo) chance *= 0.8f;
                    if (chance > 0f && e.Rng.Next() < chance)
                    {
                        o.mode = GGOBrainMode.Skill; o.reason = $"机会出现 → 释放「{s.skillName}」"; o.request = GGOBrainRequest.Skill; o.skillId = s.skillId; return o;
                    }
                }
            }
            // V0.7.5：若已学会对手招式且复刻条件满足，按进攻倾向概率请求复刻（与自身技能独立；由引擎执行真实复刻）
        if (e.Config.autoSkills && !e.Config.aiSkipsCopySkills && !string.IsNullOrEmpty(p.learnedSkillId) && e.Skills.CheckReuseEligibility(e, p) == null)
        {
            var learned = e.Db.Skill(p.learnedSkillId);
            if (learned != null)
            {
                bool shot = learned.effectKind == GGOSkillEffectKind.Shot || learned.effectKind == GGOSkillEffectKind.ComboShot;
                float reuseChance = shot ? 0.20f * prof.shotAppetite : 0.14f * prof.dribbleFlair;
                if (e.Rng.Next() < reuseChance) { o.mode = GGOBrainMode.Skill; o.reason = $"复刻机会 → 模仿对手的「{learned.skillName}」"; o.request = GGOBrainRequest.LearnedReuse; o.skillId = learned.skillId; return o; }
            }
        }
        float shootVal = EvaluateShotDesire(e, p, prof, tactic, leader);
            var passOpts = e.EvaluatePassOptions(p, false, false);
            var bestPass = passOpts.Count > 0 ? passOpts[0] : null;
            if (canDecide)
            {
                float threshold = 1.18f - 0.2f * prof.riskTolerance;
                float passScore = bestPass != null ? bestPass.score : -9f;
                if (shootVal > threshold && (passScore < shootVal * 1.22f - 0.22f || e.Ball.sinceTouch > 0.55f))
                {
                    o.mode = GGOBrainMode.Shoot; o.reason = "看见射门机会 → 起脚攻门"; o.request = GGOBrainRequest.Shoot; return o;
                }
                float passThreshold = e.Ball.sinceTouch < 0.26f ? 0.62f : 0.4f;
                if (bestPass != null && bestPass.passType == "through") passThreshold -= 0.08f;
                else if (bestPass != null && bestPass.passType == "short") passThreshold -= 0.04f;
                if (bestPass != null && bestPass.score > passThreshold && bestPass.risk < 0.86f)
                {
                    o.mode = GGOBrainMode.Pass; o.reason = $"寻找 {e.FindPlayer(bestPass.targetId)?.Name} → {GGOMatchEngine.PassTypeName(bestPass.passType)}优先"; o.request = GGOBrainRequest.Pass; return o;
                }
            }
            o.mode = GGOBrainMode.Carry;
            o.reason = tactic.wideFocus > 0.3f ? "边路突破 · 带球沿边线推进" : tactic.centralFocus > 0.3f ? "中路渗透 · 带球内切寻找配合" : tactic.quickPass > 1.3f ? "控球观察 · 等待下一脚快速传递" : "盘带推进，寻找射门或传球机会";
            o.target = CarryTarget(e, p);
            o.urgency = M.Clamp((0.52f + 0.24f * prof.dribbleFlair * tactic.dribbleBias) * (0.9f + 0.1f * styleDribble), 0.35f, 0.95f);
            return o;
        }

        static float EvaluateShotDesire(GGOMatchEngine e, GGOPlayerRuntime p, Profile prof, GGOTacticParams tactic, GGOLeaderDef leader)
        {
            var rel = e.ToAttackFrame(p.team, p.pos);
            if (rel.x < 0.4f) return -1f;
            float goalX = e.AttackDir(p.team) * e.Arena.GoalLineX;
            float distGoal = Mathf.Sqrt((goalX - p.pos.x) * (goalX - p.pos.x) + p.pos.z * p.pos.z);
            float styleShot = e.Teams[p.team].def != null ? e.Teams[p.team].def.shootingPreference : 1f;
            float range = (1.22f + 0.42f * prof.shotAppetite * tactic.shotBias + 0.1f * p.card.shooting / 100f) * e.Arena.AiDistanceScale * styleShot;
            if (distGoal > range) return -1f + (rel.x - 0.4f) * 0.2f;
            float angleQuality = 1f - M.Clamp01(Mathf.Abs(p.pos.z) / (e.Arena.ContainmentHalfW * 0.96f)) * 0.72f;
            float distanceQuality = 1f - M.Clamp01(distGoal / range);
            float pressure = NearestOppDist(p, e.Teams[1 - p.team].players);
            float pressurePenalty = pressure < e.Arena.MarkDistance ? 0.55f : pressure < e.Arena.SupportDistance * 0.7f ? 0.28f : 0f;
            int blockers = 0; int dirSign = e.AttackDir(p.team);
            foreach (var o in e.Teams[1 - p.team].players) if (!o.IsKeeper && V2.Dist(o.pos, p.pos) < 0.45f * e.Arena.AiDistanceScale && (o.pos.x - p.pos.x) * dirSign > 0.02f) blockers++;
            pressurePenalty += Mathf.Min(0.28f, blockers * 0.09f);
            GGOPlayerRuntime oppKeeper = null; foreach (var q in e.Teams[1 - p.team].players) if (q.IsKeeper) { oppKeeper = q; break; }
            float keeperOff = oppKeeper != null ? Mathf.Abs(oppKeeper.pos.x - goalX) : 0.35f * e.Arena.AiDistanceScale;
            float keeperOpen = M.Clamp01(keeperOff / (0.4f * e.Arena.AiDistanceScale)) * 0.26f;
            if (oppKeeper != null) keeperOpen += M.Clamp01(Mathf.Abs(oppKeeper.pos.z - p.pos.z) / (e.Arena.GoalHalfWidth * 1.4f)) * 0.10f;
            float attrBoost = 0.32f * p.card.shooting / 100f + 0.12f * p.card.shotAccuracy / 100f;
            float value = -0.42f + distanceQuality * 1.2f + angleQuality * 0.6f + keeperOpen + attrBoost;
            value += (styleShot - 1f) * 0.25f;
            value += (prof.shotAppetite - 0.75f) * 0.55f + (prof.riskTolerance - 0.8f) * 0.22f;
            value *= 0.74f + 0.26f * tactic.shotBias;
            value -= pressurePenalty;
            if (distGoal < 0.55f * e.Arena.AiDistanceScale && oppKeeper == null) value += 1.2f;
            if (leader != null) value += leader.shotBias * 0.25f;
            var team = e.Teams[p.team];
            if (team.activeArray != null) value += team.activeArray.shotAccuracyBonus * 0.4f + team.activeArray.shotPowerBonus * 0.2f;
            if (p.team == 0 && e.UserTeam.score < e.OpponentTeam.score) value += prof.comebackBoost * 0.35f;
            if (p.team == 0 && e.HumanMachine.Pressure > 55f) value += prof.comebackBoost * 0.2f;
            return value;
        }

        static float NearestOppDist(GGOPlayerRuntime p, List<GGOPlayerRuntime> opp)
        {
            float best = float.MaxValue; foreach (var o in opp) if (o.isOnField) best = Mathf.Min(best, V2.Dist(p.pos, o.pos)); return best;
        }

        static V2 CarryTarget(GGOMatchEngine e, GGOPlayerRuntime p)
        {
            var tactic = GGOTactics.Get(e.Teams[p.team].tacticId);
            int dir = e.AttackDir(p.team);
            float goalX = dir * e.Arena.GoalLineX;
            float S = e.Arena.AiDistanceScale;
            V2 goal = new V2(goalX, M.Clamp(p.pos.z * 0.3f, -0.26f * S, 0.26f * S));
            V2 steer = (goal - p.pos).Normalized;
            V2 sideN = V2.Perp(steer);
            foreach (var o in e.Teams[1 - p.team].players)
            {
                V2 rel = o.pos - p.pos; float along = V2.Dot(rel, steer), lateral = V2.Dot(rel, sideN);
                if (o.IsKeeper) { if (along > 0f && along < 0.3f * S && Mathf.Abs(lateral) < 0.12f * S) steer = steer + sideN * (lateral > 0f ? -0.45f : 0.45f); continue; }
                if (along < -0.05f * S || along > 0.5f * S) continue;
                float danger = 0.08f * S + Mathf.Max(0f, 0.3f * S - Mathf.Abs(along)) * 0.42f;
                if (Mathf.Abs(lateral) < danger) steer = steer + sideN * ((lateral > 0f ? -1f : 1f) * (danger - Mathf.Abs(lateral)) * 2.8f);
            }
            if (tactic.wideFocus > 0.3f)
            {
                float sideSign = Mathf.Abs(p.pos.z) > 0.02f ? Mathf.Sign(p.pos.z) : (p.slot.side == "R" ? 1f : -1f);
                steer = steer + new V2(dir * -0.04f * tactic.wideFocus * S, sideSign * 0.66f * tactic.wideFocus * S);
            }
            if (tactic.centralFocus > 0.3f) steer = steer + new V2(dir * 0.28f * tactic.centralFocus * S, -p.pos.z * 1.35f * tactic.centralFocus);
            if (e.Teams[p.team].activeArray != null && e.Teams[p.team].activeArray.wingRunBonus > 0f)
            {
                float sideSign = Mathf.Abs(p.pos.z) > 0.02f ? Mathf.Sign(p.pos.z) : (p.slot.side == "R" ? 1f : -1f);
                steer = steer + new V2(0f, sideSign * 0.35f * e.Teams[p.team].activeArray.wingRunBonus * S);
            }
            steer = steer.Normalized;
            V2 wanted = p.pos + steer * 0.4f * S;
            return new V2(M.Clamp(wanted.x, -e.Arena.PlayerBoundX + e.Arena.RobotCollisionRadius, e.Arena.PlayerBoundX - e.Arena.RobotCollisionRadius), M.Clamp(wanted.z, -(e.Arena.ContainmentHalfW - 0.1f * S), e.Arena.ContainmentHalfW - 0.1f * S));
        }

        static V2 StationFor(GGOMatchEngine e, GGOPlayerRuntime p, string phase)
        {
            var team = e.Teams[p.team]; var tactic = GGOTactics.Get(team.tacticId);
            var slot = p.slot;
            if (slot.duty == "keeper") return e.FromAttackFrame(p.team, tactic.keeperLine, 0f);
            float x = slot.x, z = slot.z;
            float phaseShift = phase == "attack" ? 1f : phase == "defend" ? -1f : 0f;
            x += tactic.lineShift * (phase == "loose" ? 0.35f : 1f);
            var ballRel = e.ToAttackFrame(p.team, new V2(e.Ball.pos.x, e.Ball.pos.z));
            float ballSidePull = slot.duty == "striker" ? 0.16f : slot.duty == "support" ? 0.26f : 0.22f;
            z += (ballRel.z - z) * (phase == "defend" ? ballSidePull : ballSidePull * 0.7f);
            float width = phase == "defend" ? tactic.defendWidth : tactic.attackWidth;
            if (slot.side == "L" || slot.side == "R") z *= width; else z = z * width + (ballRel.z - z) * 0.06f;
            if (phase == "attack" && (slot.side == "L" || slot.side == "R")) z += Mathf.Sign(z == 0f ? 1f : z) * 0.06f * tactic.wideFocus;
            z *= 1f + 0.28f * tactic.wideFocus - 0.42f * tactic.centralFocus;
            float lineX = 0f; int n = 0; foreach (var m in team.players) if (!m.IsKeeper) { lineX += e.ToAttackFrame(p.team, m.pos).x; n++; }
            lineX = n > 0 ? lineX / n : ballRel.x;
            float ballAdvance = ballRel.x - lineX;
            float verticalFollow = slot.duty == "defend" ? 0.32f : slot.duty == "anchor" ? 0.38f : slot.duty == "support" ? 0.6f : 0.72f;
            if (phase == "attack") x += Mathf.Max(0f, ballAdvance) * verticalFollow + (slot.duty == "striker" ? 0.09f : slot.duty == "support" ? 0.05f : 0.02f);
            else if (phase == "defend") x += Mathf.Min(0f, ballAdvance) * verticalFollow;
            else x += ballAdvance * 0.18f;
            if (phase == "attack" && tactic.counter > 0.3f && e.ClockMs - e.LastTurnoverMs < 5200f)
                x += tactic.counter * (slot.duty == "striker" ? 0.12f : slot.duty == "support" ? 0.07f : 0.03f);
            if (tactic.wideFocus > 0f && (slot.side == "L" || slot.side == "R")) { z += Mathf.Sign(z == 0f ? 1f : z) * 0.05f * tactic.wideFocus; x += 0.025f * tactic.wideFocus; }
            if (tactic.centralFocus > 0f) { z *= 1f - 0.26f * tactic.centralFocus; x += 0.035f * tactic.centralFocus; }
            if (tactic.wideFocus > 0f && phase == "attack") z *= 1f + 0.18f * tactic.wideFocus;
            if (phase == "defend") x += (0.42f - tactic.pressHeight) * 0.3f * tactic.pressIntensity;
            if (phase == "defend" && slot.duty == "defend") { if (tactic.pressIntensity > 0.8f) x = Mathf.Min(x, Mathf.Max(ballRel.x - 0.04f, 0.33f)); x = Mathf.Max(0.13f, x); }
            if (phase == "loose") x += (0.5f - lineX) * 0.12f;
            x = M.Clamp(x, 0.12f, 0.93f); z = M.Clamp(z, -0.95f, 0.95f);
            return e.FromAttackFrame(p.team, x, z);
        }

        /// <summary>战阵站位提示：当球队战阵能量/冷却允许且所需球员在场时，AI 主动向对应战阵站位靠拢，让 9 套战阵在实战中更常触发。</summary>
        static V2? ArrayHint(GGOMatchEngine e, GGOPlayerRuntime p, string phase, out string hintArrayId)
        {
            hintArrayId = null;
            var team = e.Teams[p.team];
            if (team.def.battleArrayIds == null || team.def.battleArrayIds.Count == 0) return null;
            if (team.activeArray != null) return null;
            if (e.ClockMs < team.arrayCooldownUntil) return null;
            var ballRel = e.ToAttackFrame(p.team, new V2(e.Ball.pos.x, e.Ball.pos.z));
            bool ours = e.CarrierTeam == p.team; bool opp = e.CarrierTeam == 1 - p.team;
            int startIdx = 0;
            if (!string.IsNullOrEmpty(team.lastArrayId)) { int li = team.def.battleArrayIds.IndexOf(team.lastArrayId); if (li >= 0) startIdx = (li + 1) % team.def.battleArrayIds.Count; }
            for (int ai = 0; ai < team.def.battleArrayIds.Count; ai++)
            {
                string aid = team.def.battleArrayIds[(startIdx + ai) % team.def.battleArrayIds.Count];
                var def = e.Db.BattleArray(aid); if (def == null || team.arrayEnergy + 1e-3f < def.energyCost) continue;
                bool allOn = true; foreach (var id in def.requiredPlayerIds) { var q = e.FindPlayer(id); if (q == null || !q.isOnField || q.team != p.team) { allOn = false; break; } }
                if (!allOn) continue;
                float x = 0f, z = 0f; bool has = false;
                switch (aid)
                {
                    case "triangle_assault":
                        if (ballRel.x >= 0.30f && ours)
                        {
                            if (p.Id == "chizu_myth") { x = 0.78f; z = 0.25f; has = true; }
                            else if (p.Id == "chizu_satellite") { x = 0.70f; z = -0.36f; has = true; }
                            else if (p.Id == "chizu_dynamo") { x = 0.58f; z = 0.0f; has = true; }
                        }
                        break;
                    case "diamond_assault":
                        if (ballRel.x >= 0.30f && ours)
                        {
                            if (p.Id == "chizu_titan") { x = 0.52f; z = 0.0f; has = true; }
                            else if (p.Id == "chizu_dynamo") { x = 0.58f; z = 0.0f; has = true; }
                            else if (p.Id == "chizu_satellite") { x = 0.70f; z = -0.36f; has = true; }
                            else if (p.Id == "chizu_myth") { x = 0.76f; z = 0.20f; has = true; }
                        }
                        break;
                    case "snake_line":
                        if (ballRel.x >= 0.25f && ours)
                        {
                            x = 0.55f; z = p.Id == "chizu_titan" ? -0.05f : p.Id == "chizu_dynamo" ? -0.02f : p.Id == "chizu_satellite" ? 0.02f : p.Id == "chizu_myth" ? 0.05f : 0f;
                            has = p.Id == "chizu_titan" || p.Id == "chizu_dynamo" || p.Id == "chizu_satellite" || p.Id == "chizu_myth";
                        }
                        break;
                    case "three_cannon":
                        if (ballRel.x >= 0.40f && ours)
                        {
                            if (p.Id == "chizu_myth") { x = 0.78f; z = 0.0f; has = true; }
                            else if (p.Id == "chizu_satellite") { x = 0.72f; z = -0.45f; has = true; }
                            else if (p.Id == "chizu_swift") { x = 0.72f; z = 0.45f; has = true; }
                        }
                        break;
                    case "three_cannon_chariot":
                        if (ballRel.x >= 0.40f && ours)
                        {
                            if (p.Id == "chizu_myth") { x = 0.78f; z = 0.0f; has = true; }
                            else if (p.Id == "chizu_satellite") { x = 0.72f; z = -0.45f; has = true; }
                            else if (p.Id == "chizu_swift") { x = 0.72f; z = 0.45f; has = true; }
                            else if (p.Id == "chizu_titan") { x = 0.55f; z = 0.0f; has = true; }
                        }
                        break;
                    case "four_lane_intercept":
                        if (ballRel.x <= 0.55f && !ours)
                        {
                            x = 0.35f;
                            if (p.Id == "chizu_titan") { z = -0.35f; has = true; }
                            else if (p.Id == "chizu_dynamo") { z = 0.0f; has = true; }
                            else if (p.Id == "chizu_satellite") { z = 0.35f; has = true; }
                            else if (p.Id == "chizu_myth") { z = 0.75f; has = true; }
                        }
                        break;
                    case "bird_catch":
                        if (ballRel.x >= 0.35f && opp && (p.Id == "chizu_satellite" || p.Id == "chizu_dynamo"))
                        {
                    var c = e.FindPlayer(e.CarrierId); if (c != null) { V2 goalSide = (e.FromAttackFrame(p.team, 0f, 0f) - c.pos).Normalized; V2 wp = c.pos + goalSide * 0.06f * e.Arena.AiDistanceScale; hintArrayId = aid; return wp; }
                        }
                        break;
                    case "diamond_defense":
                        if (ballRel.x <= 0.50f && !ours)
                        {
                            if (p.Id == "chizu_titan") { x = 0.25f; z = 0.0f; has = true; }
                            else if (p.Id == "chizu_dynamo") { x = 0.32f; z = 0.0f; has = true; }
                            else if (p.Id == "chizu_satellite") { x = 0.28f; z = -0.50f; has = true; }
                            else if (p.Id == "chizu_myth") { x = 0.28f; z = 0.50f; has = true; }
                        }
                        break;
                case "chizu_wings":
                        if (ballRel.x >= 0.25f && ours)
                        {
                            if (p.Id == "chizu_satellite") { x = 0.65f; z = -0.75f; has = true; }
                            else if (p.Id == "chizu_swift") { x = 0.65f; z = 0.75f; has = true; }
                            else if (p.Id == "chizu_dynamo") { x = 0.45f; z = 0.0f; has = true; }
                        }
                    break;
                }
                // V0.6.5 通用数据驱动站位提示（新队独立战阵）：按战阵条件中的 zone 中心自动靠拢，无需为每套战阵写死分支
                if (!has && def.conditions != null && def.teamId != "chizu")
                {
                    // 仅当球区/球权前置条件满足时才用数据驱动站位提示（避免防守战阵在进攻相位误拉位）
                    bool prerequisitesOk = true;
                    foreach (var cnd in def.conditions)
                    {
                        if (cnd == null) continue;
                        if (cnd.type == BattleArrayConditionType.TeamPossession)
                        {
                            bool satisfies = cnd.requirePossession ? ours : !ours;
                            if (!satisfies) { prerequisitesOk = false; break; }
                        }
                        else if (cnd.type == BattleArrayConditionType.BallInZone)
                        {
                            if (!(ballRel.x >= cnd.minX && ballRel.x <= cnd.maxX && ballRel.z >= cnd.minZ && ballRel.z <= cnd.maxZ)) { prerequisitesOk = false; break; }
                        }
                    }
                    if (!prerequisitesOk) continue;
                    foreach (var cnd in def.conditions)
                    {
                        if (cnd == null || cnd.type != BattleArrayConditionType.PlayerInZone || cnd.playerId != p.Id) continue;
                        float cx = (cnd.minX + cnd.maxX) * 0.5f, cz = (cnd.minZ + cnd.maxZ) * 0.5f;
                        x = cx; z = cz; has = true; break;
                    }
                }
                if (has) { hintArrayId = aid; return e.FromAttackFrame(p.team, x, z); }
            }
            return null;
        }

        static V2 SupportSpot(GGOMatchEngine e, GGOPlayerRuntime p, GGOPlayerRuntime carrier)
        {
            var prof = GetProfile(p); var team = e.Teams[p.team]; var tactic = GGOTactics.Get(team.tacticId);
            int dir = e.AttackDir(p.team);
            float S = e.Arena.AiDistanceScale;
            V2 goal = StationFor(e, p, "attack");
            float dToCarrier = V2.Dist(goal, carrier.pos);
            if (dToCarrier < 0.2f * S)
            {
                V2 away = (goal - carrier.pos).Normalized;
                if (away.Length < 0.01f) away = new V2(-dir, p.slot.side == "L" ? dir : -dir);
                goal = goal + away * (0.22f * S - dToCarrier);
            }
            float forward = (goal.x - carrier.pos.x) * dir;
            if (p.slot.duty == "striker")
            {
                float boxX = dir * e.Arena.GoalLineX - dir * 0.3f * S;
                bool mateInBox = false; foreach (var m in team.players) if (m != p && m != carrier && (m.pos.x - dir * e.Arena.GoalLineX) * dir > -0.36f * S && (m.pos.x - dir * e.Arena.GoalLineX) * dir < 0f) mateInBox = true;
                if (mateInBox) goal.x = Mathf.Min(goal.x, dir * e.Arena.GoalLineX - dir * 0.5f * S); else goal.x = Mathf.Max(goal.x, Mathf.Min(boxX, dir * e.Arena.GoalLineX - dir * 0.22f * S));
            }
            else if (p.slot.duty == "support" && forward < 0.08f * S) goal = goal + new V2(dir * 0.07f * S, 0f);
            if (tactic.centralFocus > 0.5f && p.slot.duty == "support") goal = V2.Lerp(goal, carrier.pos + new V2(dir * 0.3f * S, 0f), 0.42f);
            if (tactic.wideFocus > 0.5f && p.slot.duty == "striker") { float side = Mathf.Abs(p.pos.z) > 0.02f ? Mathf.Sign(p.pos.z) : (p.slot.side == "L" ? -dir : dir); goal = V2.Lerp(goal, new V2(dir * e.Arena.GoalLineX - dir * 0.26f * S, side * 0.2f * S), 0.6f); }
            if (tactic.counter > 0.4f && e.ClockMs - e.LastTurnoverMs < 5200f && p.slot.duty != "defend") goal = goal + new V2(dir * 0.1f * S, 0f);
            // 个性：潜龙/流星/疾电更积极前插；铁甲/核能保持保护距离
            goal = goal + new V2(dir * (prof.supportRun - 0.5f) * 0.12f * S, 0f);
            if (team.def != null) goal = goal + new V2(dir * (team.def.attackAggression - 1f) * 0.12f * S, 0f);
            if (team.def != null)
            {
                // 阵型纪律：纪律越高越贴近阵型站位；反击倾向：断球后更快向前。
                goal = V2.Lerp(goal, StationFor(e, p, "attack"), 0.30f * (team.def.formationDiscipline - 1f));
                if (e.ClockMs - e.LastTurnoverMs < 5200f)
                {
                    goal = goal + new V2(dir * 0.25f * S * (team.def.counterAttackPreference - 1f), 0f);
                    if (team.def.counterAttackPreference > 1.0f && e.ClockMs - team.lastCounterAt > 1500f)
                    {
                        team.counterAttacks++; team.lastCounterAt = e.ClockMs;
                    }
                }
            }
            if (team.activeArray != null) goal = goal + new V2(dir * team.activeArray.supportRunBonus * 0.15f * S, 0f);
            if (p.team == 0 && e.ActiveLeader != null) goal = goal + new V2(dir * e.ActiveLeader.passBias * 0.05f * S, 0f);
            // 避开防守者
            foreach (var o in e.Teams[1 - p.team].players)
            {
                if (o.IsKeeper) continue;
                float d = V2.Dist(goal, o.pos);
                float avoidR = e.Arena.SupportAvoidRadius;
                if (d < avoidR && d > 1e-4f) goal = goal + (goal - o.pos).Normalized * (avoidR - d + 0.03f * S);
            }
            var hint = ArrayHint(e, p, "attack", out _); if (hint.HasValue) goal = V2.Lerp(goal, hint.Value, 0.95f);
            if (team.counterBoostUntil > e.ClockMs) goal = goal + new V2(dir * 0.12f * S, 0f);
            return new V2(M.Clamp(goal.x, -e.Arena.PlayerBoundX + e.Arena.RobotCollisionRadius, e.Arena.PlayerBoundX - e.Arena.RobotCollisionRadius), M.Clamp(goal.z, -(e.Arena.ContainmentHalfW - e.Arena.RobotCollisionRadius), e.Arena.ContainmentHalfW - e.Arena.RobotCollisionRadius));
        }

        static GGOBrainOutput OffBallAttack(GGOMatchEngine e, GGOPlayerRuntime p, GGOBrainOutput o, GGOPlayerRuntime carrier)
        {
            var prof = GetProfile(p);
            float S = e.Arena.AiDistanceScale;
            if (e.PendingPass != null && e.PendingPass.toId == p.Id && e.Ball.lastTouchKind == "pass")
            {
                string passType = string.IsNullOrEmpty(e.PendingPass.passType) ? "short" : e.PendingPass.passType;
                float sp = Mathf.Sqrt(e.Ball.vel.x * e.Ball.vel.x + e.Ball.vel.z * e.Ball.vel.z);
                float dToBall = V2.Dist(p.pos, new V2(e.Ball.pos.x, e.Ball.pos.z));
                float horizon = M.Clamp(dToBall / Mathf.Max(0.55f * S, sp + 0.4f * S), 0.06f * S, (passType == "through" ? 0.62f : 0.52f) * S);
                V2 meet = new V2(e.Ball.pos.x + e.Ball.vel.x * horizon * 0.95f, e.Ball.pos.z + e.Ball.vel.z * horizon * 0.95f);
                if (passType == "through") meet = meet + new V2(e.AttackDir(p.team) * 0.08f * S, 0f);
                o.mode = GGOBrainMode.Support; o.reason = "队友传球找我 → 主动调整脚步迎向落点"; o.target = ClampField(e, meet, 0.055f * S); o.urgency = 0.86f; return FinalizeIntent(e, p, o);
            }
            o.mode = GGOBrainMode.Support; o.target = SupportSpot(e, p, carrier); o.urgency = 0.46f;
            o.reason = p.slot.duty == "striker" ? "前插接应 · 抢占射门空间" : p.slot.duty == "support" ? "穿插接应 · 提供出球线路" : "拉开宽度与纵深 · 保护身后";
            if (e.ControlledPlayerId == carrier.Id)
            {
                o.urgency = Mathf.Max(o.urgency, 0.78f);
                o.reason = p.slot.duty == "striker" ? "配合实时接管：前锋主动前插抢点" : p.slot.duty == "support" ? "配合实时接管：中场主动接应出球线路" : "配合实时接管：拉开宽度并保护身后";
            }
            if (prof.supportRun > 0.85f) o.urgency = Mathf.Max(o.urgency, 0.68f);
            if (e.Teams[p.team].activeArray != null && e.Teams[p.team].activeArray.supportRunBonus > 0f) o.urgency = Mathf.Max(o.urgency, 0.72f);
            if (p.team == 0 && e.UserTeam.score < e.OpponentTeam.score && prof.comebackBoost > 0f) { o.urgency = Mathf.Max(o.urgency, 0.8f); o.reason = "逆境反击！加速前插"; }
            return FinalizeIntent(e, p, o);
        }

        static GGOBrainOutput Defend(GGOMatchEngine e, GGOPlayerRuntime p, GGOBrainOutput o, GGOPlayerRuntime carrier, bool canDecide)
        {
            var prof = GetProfile(p); var team = e.Teams[p.team]; var tactic = GGOTactics.Get(team.tacticId);
            float S = e.Arena.AiDistanceScale;
            float pressStyle = team.def != null ? team.def.pressingPreference : 1f;
            float pressIntensity = tactic.pressIntensity * pressStyle;
            float defenseStyle = team.def != null ? team.def.defenseAggression : 1f;
            float discipline = team.def != null ? team.def.formationDiscipline : 1f;
            float pressPower = pressIntensity * (0.85f + 0.15f * defenseStyle);
            var ballPos = carrier.pos;
            var ballRel = e.ToAttackFrame(p.team, ballPos);
            var defHint = ArrayHint(e, p, "defend", out string defArrayId);
            // V0.6.5：新队独立战阵无独立分支时也允许按 data-driven ArrayHint 防守站位
            bool knownDefArray = defHint.HasValue && (defArrayId == "four_lane_intercept" || defArrayId == "diamond_defense" || defArrayId == "snake_line" || defArrayId == "diamond_assault" || defArrayId == "triangle_assault" || defArrayId == "three_cannon" || defArrayId == "three_cannon_chariot" || defArrayId == "chizu_wings");
            if (!knownDefArray && defHint.HasValue && defArrayId != null)
            {
                var ddef = e.Db.BattleArray(defArrayId);
                knownDefArray = ddef != null && ddef.teamId != "chizu";
            }
            if (defHint.HasValue && knownDefArray)
            {
                o.mode = GGOBrainMode.Cover; o.reason = $"战阵「{e.Db.BattleArray(defArrayId)?.displayName}」站位：向指定区域靠拢"; o.target = ClampField(e, defHint.Value); o.urgency = 0.72f; return FinalizeIntent(e, p, o);
            }
            // 自动防守绝招：靠近持球者时
            if (canDecide && e.Config.autoSkills && V2.Dist(p.pos, carrier.pos) < 0.42f * S)
            {
                foreach (var s in e.Skills.SkillsForPlayer(p.Id))
                {
                    if (s.effectKind != GGOSkillEffectKind.Defense && s.effectKind != GGOSkillEffectKind.ComboTackle) continue;
                    if (e.Skills.CheckEligibility(e, p, s) != null) continue;
                    float chance = 0.28f * prof.pressDrive + (s.skillType == GGOSkillType.Combo ? 0.1f : 0f);
                    if (e.Rng.Next() < chance) { o.mode = GGOBrainMode.Skill; o.reason = $"防守机会 → 释放「{s.skillName}」"; o.request = GGOBrainRequest.Skill; o.skillId = s.skillId; return o; }
                }
            }
            // 选择上抢者：按距离、职责、逼抢个性
            var candidates = new List<GGOPlayerRuntime>();
            foreach (var m in team.players) if (!m.IsKeeper && m.isOnField) candidates.Add(m);
            candidates.Sort((a, b) =>
            {
                float sa = V2.Dist(a.pos, ballPos) - (a.slot.duty == "striker" ? (ballRel.x > 0.52f ? 0.1f : -0.22f) : a.slot.duty == "defend" ? (ballRel.x < 0.5f ? 0.1f : -0.25f) : 0f) + (1.2f - GetProfile(a).pressDrive) * 0.11f - ((ballRel.x >= 0.35f && (a.Id == "chizu_satellite" || a.Id == "chizu_dynamo")) ? 0.18f : 0f);
                float sb = V2.Dist(b.pos, ballPos) - (b.slot.duty == "striker" ? (ballRel.x > 0.52f ? 0.1f : -0.22f) : b.slot.duty == "defend" ? (ballRel.x < 0.5f ? 0.1f : -0.25f) : 0f) + (1.2f - GetProfile(b).pressDrive) * 0.11f - ((ballRel.x >= 0.35f && (b.Id == "chizu_satellite" || b.Id == "chizu_dynamo")) ? 0.18f : 0f);
                return sa.CompareTo(sb);
            });
            GGOPlayerRuntime first = candidates.Count > 0 ? candidates[0] : null;
            GGOPlayerRuntime second = null;
            if (candidates.Count > 1)
            {
                var rest = candidates.GetRange(1, candidates.Count - 1);
                rest.Sort((a, b) =>
                {
                    float da = V2.Dist(a.pos, ballPos) - ((ballRel.x >= 0.35f && (a.Id == "chizu_satellite" || a.Id == "chizu_dynamo")) ? 0.2f : 0f);
                    float db = V2.Dist(b.pos, ballPos) - ((ballRel.x >= 0.35f && (b.Id == "chizu_satellite" || b.Id == "chizu_dynamo")) ? 0.2f : 0f);
                    return da.CompareTo(db);
                });
                if (V2.Dist(rest[0].pos, ballPos) < 0.52f * S || (pressPower > 1.1f && V2.Dist(rest[0].pos, ballPos) < 0.85f * S)) second = rest[0];
            }
            bool shouldPress = !carrier.IsKeeper && ballRel.x >= tactic.pressHeight / Mathf.Max(0.6f, pressStyle * (0.9f + 0.1f * defenseStyle));
            if (shouldPress && (p == first || p == second))
            {
                float lead = M.Clamp(0.07f + 0.05f * pressPower, 0.06f, 0.14f);
                V2 pressPoint = ballPos + carrier.vel * lead;
                V2 goalSide = (e.FromAttackFrame(p.team, 0f, 0f) - pressPoint).Normalized;
                pressPoint = pressPoint + goalSide * (p == first ? 0.05f : 0.14f) * S;
                o.mode = GGOBrainMode.Tackle; o.target = ClampField(e, pressPoint); o.urgency = pressPower > 0.85f ? 0.95f : 0.72f;
                o.reason = p == first ? "第一防守人 · 逼近持球者并寻机抢断" : "协同夹击 · 封堵回传与转身线路";
                return FinalizeIntent(e, p, o);
            }
            // 非上抢者：保持防守阵型/盯人/保护
            V2 baseStation = StationFor(e, p, "defend");
            V2 target = baseStation;
            bool inOwnHalf = ballRel.x < 0.56f;
            if (inOwnHalf && (p.card.position == "CB" || p.card.position == "DF" || p.card.position == "DMF" || p.card.position == "SW"))
            {
                GGOPlayerRuntime mark = null; float bestSc = float.NegativeInfinity;
                V2 ownNet = e.FromAttackFrame(p.team, 0f, 0f);
                foreach (var c in e.Teams[1 - p.team].players)
                {
                    if (c.IsKeeper || c == carrier) continue;
                    float threat = 1f - M.Clamp01(V2.Dist(c.pos, ownNet) / (2.4f * S));
                    float sideFit = 1f - M.Clamp01(Mathf.Abs(c.pos.z - p.pos.z) / (0.9f * S)) * 0.6f;
                    float sc = threat * sideFit + (c.slot.duty == "striker" ? 0.12f : 0f) + (p.card.position == "CB" && c.slot.duty == "striker" ? 0.18f : 0f) + (c.stats.goals > 0 ? 0.08f : 0f);
                    if (sc > bestSc) { bestSc = sc; mark = c; }
                }
                if (mark != null)
                {
                    V2 goalSide = (ownNet - mark.pos).Normalized;
                    V2 markPos = mark.pos + goalSide * 0.085f * S;
                    target = V2.Lerp(baseStation, ClampField(e, markPos), 0.62f);
                    o.mode = GGOBrainMode.Cover; o.reason = $"盯防 {mark.Name} · 卡在对手与球门之间";
                }
                else { o.mode = GGOBrainMode.Cover; o.reason = "回收站位 · 保护中路与身后区域"; }
            }
            else
            {
                V2 bias = (ballPos - baseStation).Normalized * (0.04f * S * M.Clamp(1.25f - tactic.defendWidth * 0.55f, 0.4f, 1.2f));
                target = baseStation + bias;
                o.mode = GGOBrainMode.Cover;
                o.reason = carrier.IsKeeper ? "对门将持球保持阵型 · 封锁出球线路" : "回收站位 · 保护中路与身后区域";
            }
            if (p.Id == "baiyasi_wildhorse")
            {
                V2 ownNet = e.FromAttackFrame(p.team, 0f, 0f);
                target = V2.Lerp(target, ownNet + (baseStation - ownNet) * 0.82f, 0.45f);
                o.reason = "力量型后卫：优先保护后防区域，封堵前锋突破线路，服从艾姆防守部署，与滑翔协同 — " + o.reason;
            }
            else if (p.Id == "baiyasi_glider")
            {
                target = target + new V2(0f, (ballPos.z - target.z) * 0.32f);
                o.reason = "移动补位型后卫：横向移动补位，观察对方边锋，与野马形成防守覆盖，伺机后场传球 — " + o.reason;
            }
            // 阵型纪律：高纪律球队更快回到阵型站位；低纪律球队允许更大自由/冒险。
            target = V2.Lerp(target, baseStation, 0.25f * (discipline - 1f));
            // 禁区保护：球进入危险区域时，后卫优先回收保护球门中路。
            if (ballRel.x < 0.35f && p.slot.duty == "defend")
            {
                V2 ownNet = e.FromAttackFrame(p.team, 0f, 0f);
                target = V2.Lerp(target, ownNet + (baseStation - ownNet) * 0.72f, 0.35f);
                o.reason = "禁区保护 · 回收封堵射门角度 — " + o.reason;
            }
            if (prof.holdBack > 0.7f) target = V2.Lerp(target, baseStation, 0.25f);
            if (defHint.HasValue) target = V2.Lerp(target, defHint.Value, 0.95f);
            o.target = ClampField(e, target); o.urgency = M.Clamp(0.45f + 0.35f * pressPower, 0.35f, 0.9f);
            return FinalizeIntent(e, p, o);
        }

        static GGOBrainOutput LooseBall(GGOMatchEngine e, GGOPlayerRuntime p, GGOBrainOutput o)
        {
            var team = e.Teams[p.team];
            float S = e.Arena.AiDistanceScale;
            // 传球在途：指定接球者必须主动迎向球的未来落点，而不是只按“最近的人追球”排序。
            if (e.PendingPass != null && e.PendingPass.toId == p.Id && e.Ball.lastTouchKind == "pass")
            {
                string passType = string.IsNullOrEmpty(e.PendingPass.passType) ? "short" : e.PendingPass.passType;
                float sp = Mathf.Sqrt(e.Ball.vel.x * e.Ball.vel.x + e.Ball.vel.z * e.Ball.vel.z);
                float dToBall = V2.Dist(p.pos, new V2(e.Ball.pos.x, e.Ball.pos.z));
                float horizon = M.Clamp(dToBall / Mathf.Max(0.55f * S, sp + 0.4f * S), 0.06f * S, (passType == "through" ? 0.68f : 0.58f) * S);
                V2 meet = new V2(e.Ball.pos.x + e.Ball.vel.x * horizon * 0.95f, e.Ball.pos.z + e.Ball.vel.z * horizon * 0.95f);
                if (passType == "through") meet = meet + new V2(e.AttackDir(p.team) * 0.08f * S, 0f);
                o.mode = GGOBrainMode.Support; o.reason = "队友传球找我 → 主动迎球跑位"; o.target = ClampField(e, meet, 0.055f * S); o.urgency = 0.98f; return FinalizeIntent(e, p, o);
            }
            var list = new List<GGOPlayerRuntime>(); foreach (var m in team.players) if (!m.IsKeeper && m.isOnField) list.Add(m);
            V2 bp = new V2(e.Ball.pos.x + e.Ball.vel.x * 0.16f * S, e.Ball.pos.z + e.Ball.vel.z * 0.16f * S);
            var rel = e.ToAttackFrame(p.team, bp);
            list.Sort((a, b) =>
            {
                float da = V2.Dist(a.pos, bp) - (a.slot.duty == "striker" && rel.x > 0.55f ? 0.12f * S : a.slot.duty == "striker" && rel.x < 0.4f ? -0.2f * S : 0f) - ((a.slot.duty == "defend" || a.slot.duty == "anchor") && rel.x < 0.5f ? 0.1f * S : 0f);
                float db = V2.Dist(b.pos, bp) - (b.slot.duty == "striker" && rel.x > 0.55f ? 0.12f * S : b.slot.duty == "striker" && rel.x < 0.4f ? -0.2f * S : 0f) - ((b.slot.duty == "defend" || b.slot.duty == "anchor") && rel.x < 0.5f ? 0.1f * S : 0f);
                return da.CompareTo(db);
            });
            int rank = list.IndexOf(p);
            if (rank == 0 || rank == 1)
            {
                o.mode = GGOBrainMode.Chase; o.reason = rank == 0 ? "判断落点 · 全速争抢球权" : "协同逼抢 · 夹击二点球"; o.target = ClampField(e, bp, 0.055f * S); o.urgency = 0.98f; return FinalizeIntent(e, p, o);
            }
            string phaseLocal = rel.x > 0.55f ? "attack" : rel.x < 0.44f ? "defend" : "loose";
            if (GGOTactics.Get(team.tacticId).pressIntensity > 0.9f && rel.x > 0.34f) phaseLocal = "attack";
            o.mode = phaseLocal == "defend" ? GGOBrainMode.Cover : GGOBrainMode.Support;
            o.target = ClampField(e, StationFor(e, p, phaseLocal)); o.urgency = 0.58f;
            var looseHint = ArrayHint(e, p, phaseLocal, out _); if (looseHint.HasValue) o.target = ClampField(e, V2.Lerp(o.target.Value, looseHint.Value, 0.92f));
            o.reason = phaseLocal == "defend" ? "球权未定 · 回到防守位置保护" : phaseLocal == "attack" ? "前压等待二次进攻机会" : "观察落点 · 调整接应角度";
            return FinalizeIntent(e, p, o);
        }

        static GGOBrainOutput KeeperBrain(GGOMatchEngine e, GGOPlayerRuntime p, GGOBrainOutput o, GGOPlayerRuntime carrier, bool canDecide)
        {
            var team = e.Teams[p.team]; var tactic = GGOTactics.Get(team.tacticId); int dir = e.AttackDir(p.team);
            float S = e.Arena.AiDistanceScale;
            float ownX = -dir * e.Arena.GoalLineX;
            float lineX = e.FromAttackFrame(p.team, tactic.keeperLine, 0f).x;
            if (carrier == p)
            {
                if (canDecide && e.Config.autoSkills)
                {
                    foreach (var s in e.Skills.SkillsForPlayer(p.Id))
                    {
                        if (s.effectKind != GGOSkillEffectKind.Pass) continue;
                        if (e.Skills.CheckEligibility(e, p, s) != null) continue;
                        if (e.Rng.Next() < 0.45f) { o.mode = GGOBrainMode.Skill; o.reason = $"门将持球 → 释放「{s.skillName}」发动反击"; o.request = GGOBrainRequest.Skill; o.skillId = s.skillId; return o; }
                    }
                }
                var opts = e.EvaluatePassOptions(p, p.intent != null && p.intent.type == GGOCommandType.Pass, true);
                if (opts.Count > 0 && (p.intent != null && p.intent.type == GGOCommandType.Pass || opts[0].score > 0.05f || e.Ball.sinceTouch > 0.75f))
                {
                    o.mode = GGOBrainMode.Pass; o.reason = $"门将持球 → 出球给 {e.FindPlayer(opts[0].targetId)?.Name}"; o.request = GGOBrainRequest.Pass; return o;
                }
                o.mode = GGOBrainMode.Carry; o.reason = "门将持球 → 小幅调整角度寻找出球线路"; o.target = ClampField(e, p.pos + new V2(dir * 0.16f * S, M.Clamp(-p.pos.z * 0.5f, -0.12f * S, 0.12f * S)), 0.06f * S); o.urgency = 0.2f; return o;
            }
            float speed = Mathf.Sqrt(e.Ball.vel.x * e.Ball.vel.x + e.Ball.vel.z * e.Ball.vel.z);
            bool towardOwn = e.Ball.vel.x * dir < -0.22f * e.Arena.BallSpeedScale;
            var ballRel = e.ToAttackFrame(p.team, new V2(e.Ball.pos.x, e.Ball.pos.z));
            float keeperAggression = GetProfile(p).keeperAggression;
            float targetX = lineX, targetZ = M.Clamp(e.Ball.pos.z * 0.72f, -e.Arena.GoalHalfWidth * 0.8f, e.Arena.GoalHalfWidth * 0.8f);
            string reason = "观察来球 · 随球横移封堵角度"; float urgency = 0.4f;
            bool shotThreat = towardOwn && speed > 0.85f * e.Arena.BallSpeedScale && e.Ball.sinceTouch < 4f && ballRel.x < 0.52f;
            if (shotThreat)
            {
                float ly, lz; float tHit = e.PredictBallAtX(e.Ball.pos, e.Ball.vel, e.Ball.spin, ownX, out ly, out lz);
                if (float.IsFinite(tHit) && tHit < 1.6f)
                {
                    // 自动守门绝招：射门在途且可释放
                    if (canDecide && e.Config.autoSkills && e.ActiveShot != null && e.ActiveShot.team != p.team)
                    {
                        foreach (var s in e.Skills.SkillsForPlayer(p.Id))
                        {
                            if (s.effectKind != GGOSkillEffectKind.Keeper) continue;
                            if (e.Skills.CheckEligibility(e, p, s) != null) continue;
                            if (e.Rng.Next() < 0.55f) { o.mode = GGOBrainMode.Skill; o.reason = $"射门来袭 → 释放「{s.skillName}」"; o.request = GGOBrainRequest.Skill; o.skillId = s.skillId; return o; }
                        }
                    }
                    if (e.ClockMs < p.reactUntil)
                    {
                        o.mode = GGOBrainMode.Keeper; o.reason = "观察来球 · 准备扑救"; o.target = ClampField(e, new V2(lineX, M.Clamp(e.Ball.pos.z * 0.6f, -e.Arena.GoalHalfWidth * 0.8f, e.Arena.GoalHalfWidth * 0.8f)), 0.05f * S); o.urgency = 0.45f; return o;
                    }
                    targetZ = M.Clamp(lz + p.keeperReadNoise, -(e.Arena.GoalHalfWidth + 0.05f * S), e.Arena.GoalHalfWidth + 0.05f * S);
                    targetX = ownX + dir * Mathf.Min((0.22f + 0.12f * keeperAggression) * S, 0.032f * S + tHit * 0.075f * S);
                    reason = "判断射门方向 · 横移封堵落点"; urgency = 1f;
                }
            }
            else if (ballRel.x < 0.185f && e.Ball.sinceTouch > 0.22f && e.Ball.pos.y < e.Arena.BallRadius * 1.8f)
            {
                V2 bp = new V2(e.Ball.pos.x + e.Ball.vel.x * 0.16f * S, e.Ball.pos.z + e.Ball.vel.z * 0.16f * S);
                float oppNear = float.MaxValue, myNear = float.MaxValue;
                foreach (var q in e.Teams[1 - p.team].players) oppNear = Mathf.Min(oppNear, V2.Dist(bp, q.pos));
                foreach (var q in team.players) if (q != p) myNear = Mathf.Min(myNear, V2.Dist(bp, q.pos));
                if (oppNear > 0.25f * S || myNear > 0.3f * S) { o.mode = GGOBrainMode.Chase; o.reason = "球在本方危险区域且无人保护 · 门将果断出击"; o.target = ClampField(e, bp, 0.06f * S); o.urgency = 0.9f; return o; }
            }
            if (p.intent != null)
            {
                if (p.intent.type == GGOCommandType.Keeper) { targetX = e.FromAttackFrame(p.team, Mathf.Max(0.02f, tactic.keeperLine * 0.7f), 0f).x; reason = "领会「守门」：稳守门线，专注封堵射门角度"; }
                if (p.intent.type == GGOCommandType.Recover) reason = "领会「回防」：门将回收门线保护近角";
                if (p.intent.type == GGOCommandType.Intercept) { targetZ = M.Clamp(targetZ + (e.Ball.pos.z * 0.5f - targetZ) * 0.5f, -0.22f * S, 0.22f * S); reason = "领会「拦截」：预判线路、调整封堵站位"; }
                if (p.intent.type == GGOCommandType.Advance) targetX += dir * 0.12f * S;
                if (p.intent.type == GGOCommandType.Left) targetZ -= dir * 0.12f * S;
                if (p.intent.type == GGOCommandType.Right) targetZ += dir * 0.12f * S;
            }
            o.mode = GGOBrainMode.Keeper; o.reason = reason; o.target = ClampField(e, new V2(targetX, targetZ), 0.05f * S); o.urgency = urgency; return o;
        }

        static GGOBrainOutput FinalizeIntent(GGOMatchEngine e, GGOPlayerRuntime p, GGOBrainOutput o)
        {
            var intent = p.intent; if (intent == null) return o;
            int dir = e.AttackDir(p.team);
            float S = e.Arena.AiDistanceScale;
            V2 baseTarget = o.target ?? p.pos;
            V2 target = baseTarget;
            switch (intent.type)
            {
                case GGOCommandType.Advance: target = baseTarget + new V2(dir * (0.2f + 0.06f * GetProfile(p).pressDrive) * S, 0f); o.reason = $"领会「前进」：前插支援 — {o.reason}"; if (o.mode == GGOBrainMode.Cover) o.mode = GGOBrainMode.Support; break;
                case GGOCommandType.Retreat: target = baseTarget + new V2(-dir * 0.24f * S, 0f); o.reason = $"领会「后退」：回收保护 — {o.reason}"; break;
                case GGOCommandType.Left: target = baseTarget + new V2(0f, -dir * 0.34f * S); o.reason = $"领会「左移」：向左侧移动接应 — {o.reason}"; break;
                case GGOCommandType.Right: target = baseTarget + new V2(0f, dir * 0.34f * S); o.reason = $"领会「右移」：向右侧移动接应 — {o.reason}"; break;
                case GGOCommandType.Sprint: o.urgency = 1f; o.reason = $"领会「加速」：全速冲刺 — {o.reason}"; break;
                case GGOCommandType.Slow: target = V2.Lerp(p.pos, baseTarget, 0.35f); o.urgency = 0.1f; o.reason = $"领会「减速」：放缓节奏、观察局势 — {o.reason}"; break;
                case GGOCommandType.Tackle:
                {
                    var carrier = e.CarrierId != null ? e.FindPlayer(e.CarrierId) : null;
                    if (carrier != null && carrier.team != p.team) { target = V2.Lerp(p.pos, carrier.pos + carrier.vel * 0.05f, 0.7f); o.mode = GGOBrainMode.Tackle; o.reason = $"领会「抢断」：主动贴近持球者尝试夺回球权 — {o.reason}"; o.urgency = 1f; }
                    else { target = baseTarget + new V2(dir * 0.12f * S, 0f); o.reason = $"领会「抢断」：球在我方脚下 → 转为主动护球推进 — {o.reason}"; }
                    break;
                }
                case GGOCommandType.Intercept:
                {
                    var carrier = e.CarrierId != null ? e.FindPlayer(e.CarrierId) : null;
                    o.mode = GGOBrainMode.Intercept;
                    if (carrier != null && carrier.team != p.team) { V2 toward = (e.FromAttackFrame(p.team, 0f, 0f) - carrier.pos).Normalized; target = carrier.pos + toward * 0.27f * S + carrier.vel * 0.15f; o.reason = $"领会「拦截」：预判持球者推进线路，提前卡位断球 — {o.reason}"; }
                    else { target = new V2(e.Ball.pos.x + e.Ball.vel.x * 0.16f * S, e.Ball.pos.z + e.Ball.vel.z * 0.16f * S); o.reason = $"领会「拦截」：预判足球运动线路，提前占位 — {o.reason}"; }
                    o.urgency = 0.95f; break;
                }
                case GGOCommandType.Recover: target = StationFor(e, p, "defend"); o.mode = GGOBrainMode.Cover; o.reason = "领会「回防」：立刻回追并落位防守 — 优先保护本方防区"; o.urgency = 0.95f; break;
                case GGOCommandType.Keeper: target = e.FromAttackFrame(p.team, 0.07f, 0f); o.mode = GGOBrainMode.Cover; o.reason = "领会「守门」：回退补位保护门线"; o.urgency = 0.95f; break;
                case GGOCommandType.Pass:
                {
                    o.urgency = Mathf.Max(o.urgency, 0.75f); o.reason = $"领会「传球」：球不在脚下 → 主动跑位接应，等待队友出球 — {o.reason}";
                    var carrier = e.CarrierId != null ? e.FindPlayer(e.CarrierId) : null;
                    if (carrier != null && carrier.team == p.team) target = V2.Lerp(baseTarget, carrier.pos + new V2(dir * 0.22f * S, (p.pos.z >= carrier.pos.z ? 1f : -1f) * 0.16f * S), 0.5f);
                    break;
                }
                case GGOCommandType.Shoot:
                    o.urgency = Mathf.Max(o.urgency, 0.85f); target = V2.Lerp(baseTarget, new V2(dir * e.Arena.GoalLineX - dir * 0.24f * S, baseTarget.z * 0.5f), 0.55f); o.reason = $"领会「射门」：球不在脚下 → 前插禁区寻找抢点机会 — {o.reason}"; break;
                case GGOCommandType.Support:
                    target = baseTarget + new V2(dir * 0.12f * S, 0f); o.reason = $"领会「接应」：主动靠近持球者提供出球线路 — {o.reason}"; break;
                case GGOCommandType.Wide:
                    target = baseTarget + new V2(dir * 0.06f * S, (p.slot.side == "L" ? -1f : 1f) * 0.35f * S); o.reason = $"领会「拉边」：向边路拉开宽度 — {o.reason}"; break;
                case GGOCommandType.Mark:
                {
                    var mc = e.CarrierId != null ? e.FindPlayer(e.CarrierId) : null;
                    if (mc != null && mc.team != p.team) { var ownNet = e.FromAttackFrame(p.team, 0f, 0f); target = mc.pos + (ownNet - mc.pos).Normalized * 0.12f * S; }
                    else target = baseTarget;
                    o.reason = $"领会「盯防」：贴近对方威胁点并卡在球门一侧 — {o.reason}"; break;
                }
                case GGOCommandType.Press:
                {
                    var pc = e.CarrierId != null ? e.FindPlayer(e.CarrierId) : null;
                    if (pc != null && pc.team != p.team) { target = pc.pos + pc.vel * 0.12f; o.mode = GGOBrainMode.Tackle; o.urgency = 1f; }
                    else target = baseTarget;
                    o.reason = $"领会「压迫持球人」：主动逼近对方持球者 — {o.reason}"; break;
                }
                case GGOCommandType.Hold:
                    target = p.pos; o.urgency = 0.1f; o.reason = $"领会「原地保持位置」：稳住站位等待下一次指令 — {o.reason}"; break;
            }
            o.target = ClampField(e, target); return o;
        }

        static V2 ClampField(GGOMatchEngine e, V2 p, float margin = 0.075f)
        {
            margin = Mathf.Max(margin, e.Arena.RobotCollisionRadius);
            return new V2(M.Clamp(p.x, -e.Arena.ContainmentHalfL + margin, e.Arena.ContainmentHalfL - margin), M.Clamp(p.z, -(e.Arena.ContainmentHalfW - margin), e.Arena.ContainmentHalfW - margin));
        }
    }
}
