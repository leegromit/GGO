using System.Collections.Generic;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>
    /// 原作设定数据种子：严格取自《超智能足球》GGO 角色、球员及技能完整设定文档。
    /// 数值为文档等级建议（S/A/B/C）的工程换算，标注待核实；资料不足的球员保留字段并标注。
    /// 所有技能名称均来自文档，不新增原作不存在的绝招。
    /// </summary>
    public static class GGODatabaseSeeder
    {
        static SpecialAttribute Sp(string key, string label, float value, string note = "") =>
            new SpecialAttribute { key = key, label = label, value = value, note = note };

        static GGOCard Card(string id, string name, string en, string team, int num, string pos, string gen, string type,
            string controller, string title, string desc, bool core, bool reserve, string status, string note,
            float[] a, params SpecialAttribute[] specials)
        {
            var c = ScriptableObject.CreateInstance<GGOCard>();
            c.playerId = id; c.displayName = name; c.englishName = en; c.teamId = team; c.jerseyNumber = num;
            c.position = pos; c.generation = gen; c.playerType = type;
            c.controllerId = controller == "高迅" ? "gao_xun" : controller == "简·奥尼" ? "jian_aoni" : controller == "花王" ? "hua_wang" : controller == "肥宝" ? "fei_bao" : controller == "猫猫" ? "mao_mao" : controller == "艾姆" ? "aimu" : controller == "杨聪" ? "yang_cong" : "pending";
            c.personalityTitle = title; c.personalityDescription = desc; c.isCore = core; c.isReserve = reserve;
            c.verificationStatus = status; c.sourceNote = note; c.modelKey = id; c.animationSet = "GGO_MicroMech";
            c.boxId = "GGO_BOX_" + team.ToUpper() + "_" + id.Replace(team + "_", "").ToUpper();
            c.speed = a[0]; c.acceleration = a[1]; c.strength = a[2]; c.agility = a[3]; c.ballControl = a[4];
            c.dribbling = a[5]; c.shooting = a[6]; c.shotAccuracy = a[7]; c.passing = a[8]; c.passAccuracy = a[9];
            c.defense = a[10]; c.tackling = a[11]; c.interception = a[12]; c.jumping = a[13]; c.reaction = a[14];
            c.goalkeeping = a[15]; c.stamina = a[16]; c.recovery = a[17]; c.tacticalAwareness = a[18];
            c.specialAttributes = new List<SpecialAttribute>(specials);
            c.growth = new GrowthData { level = 1, xp = 0, xpToNext = 100, growthRate = core ? 1.15f : 0.9f, potential = c.GetSpecial("potential", 0) };
            return c;
        }

        public static List<GGOCard> Cards()
        {
            var list = new List<GGOCard>();
            // 赤足队六名核心（第一阶段优先）
            list.Add(Card("chizu_myth", "潜龙", "Myth", "chizu", 11, "CF", "第七代", "强攻型", "高迅", "情绪与斗志的第七代王牌",
                "高文博士设计的第七代 GGO，原作最特殊球员之一；具有明显情绪与斗志表现，与高迅存在特殊配合关系。落后、关键进攻或高强度对抗时可触发潜能。",
                true, false, "原作明确；数值为等级建议换算待核实", "文档 §2.1：射门 S、爆发 S、速度 A、控球 A、传球 B、防守 B、体能 A、潜能 特殊。",
                new float[] { 84, 94, 88, 88, 84, 86, 94, 90, 68, 70, 64, 58, 60, 82, 86, 10, 84, 82, 78 },
                Sp("potential", "潜能", 95, "特殊潜能系统，非普通能力值"), Sp("morale", "斗志", 80, "受高迅与比赛逆境影响"), Sp("humanMachineAffinity", "人机合一适应度", 96, "与高迅配合")));
            list.Add(Card("chizu_dynamo", "核能", "Dynamo", "chizu", 10, "DMF", "原作未注明代数", "攻守兼备", "简·奥尼", "赤足队队长 · 中场枢纽",
                "赤足队核心中场与队长，组织、拦截、团队协调能力突出；连接前场与后场，为潜龙提供进攻支援、为流星创造突破线路、与铁甲协作防守。",
                true, false, "原作明确；数值为等级建议换算待核实", "文档 §2.2：射门 B、速度 B、控球 A、传球 S、防守 S、拦截 S、体能 A、战术意识 S。",
                new float[] { 68, 70, 78, 72, 86, 78, 68, 72, 94, 94, 92, 88, 94, 70, 82, 10, 86, 84, 96 },
                Sp("tacticalAwareness", "战术意识", 96), Sp("teamwork", "团队协作", 95), Sp("interceptionJudgment", "拦截判断", 94)));
            list.Add(Card("chizu_satellite", "流星", "Satellite", "chizu", 7, "WF", "原作未注明代数", "强攻型", "花王", "高速边路突破手",
                "赤足队重要进攻球员，盘带速度与灵活性极高，善于复杂动作摆脱防守；主要负责边路推进与突破，脚部曾受伤后改装恢复并提升性能。",
                true, false, "原作明确；数值为等级建议换算待核实", "文档 §2.3：射门 A、速度 S、盘带 S、传球 A、防守 C、灵活 S、体能 B。",
                new float[] { 94, 92, 62, 94, 88, 94, 82, 80, 80, 78, 52, 46, 48, 74, 86, 8, 70, 74, 76 },
                Sp("footUpgrade", "脚部改装", 1, "受伤后改装恢复并提升性能"), Sp("burstSpeed", "爆发速度", 92)));
            list.Add(Card("chizu_titan", "铁甲", "Titan", "chizu", 4, "CB", "原作未注明代数", "防守型", "肥宝", "赤足队后防中坚",
                "身材强壮、力量出色，擅长身体对抗、卡位、抢断与拦截；保护禁区、优先拦截对方前锋、与核能协同防守，避免无意义离开后防位置。",
                true, false, "原作明确；数值为等级建议换算待核实", "文档 §2.4：力量 S、防守 S、拦截 S、速度 C、射门 B、体能 A、传球 B。",
                new float[] { 54, 56, 94, 52, 62, 54, 64, 60, 66, 64, 94, 92, 92, 84, 70, 10, 84, 80, 82 },
                Sp("strength", "力量", 94), Sp("penaltyAreaProtection", "禁区保护", 95), Sp("interceptionJudgment", "拦截判断", 92)));
            list.Add(Card("chizu_swift", "疾电", "Swift", "chizu", 18, "SW", "第五代 → 升级 6.2 代", "攻守兼备", "猫猫", "极速自由人 · 6.2 代升级",
                "赤足队速度极突出的自由人，灵活移动与特殊角度射门能力出色；早期能源不足难以维持整场，升级 6.2 代后续航改善。",
                true, false, "原作明确；数值为等级建议换算待核实", "文档 §2.5：速度 S、爆发 S、射门 A、盘带 A、防守 B、体能 C（初始），升级后续航提高。",
                new float[] { 96, 96, 58, 94, 82, 84, 82, 84, 72, 70, 64, 56, 60, 78, 88, 8, 68, 70, 72 },
                Sp("energyCapacity", "能源容量", 78, "6.2 代升级后提高"), Sp("energyConsumption", "能源消耗", 62), Sp("burstSpeed", "爆发速度", 96), Sp("zeroAngleShot", "特殊角度射门", 92)));
            list.Add(Card("chizu_shadow", "影眼", "Shadow", "chizu", 1, "GK", "原作未注明代数", "防守型", "简·奥尼", "观察型 · 反应型门将",
                "观察、反应、弹跳、扑救出色，通过观察对手射门动作判断足球方向；曾失去左眼视力，依靠判断能力与扑救技巧成为重要门将。",
                true, false, "原作明确；数值为等级建议换算待核实", "文档 §2.6：反应 S、扑救 S、观察 S、弹跳 S、速度 A、力量 B、体能 A；曾用 12 号。",
                new float[] { 82, 80, 68, 86, 60, 40, 20, 20, 62, 60, 70, 30, 50, 94, 96, 96, 84, 82, 88 },
                Sp("observation", "观察能力", 96), Sp("anticipation", "预判能力", 95), Sp("specialSaveAffinity", "特殊扑救适应度", 94), Sp("leftEyeVision", "左眼视力", 0, "左眼失明，依靠观察与判断")));
            // 战盾：后期加入赤足队，资料不足，保留扩展字段并标注待核实
            var shieldCard = Card("chizu_shield", "战盾", "Shield", "chizu", 12, "GK", "原作未注明代数", "防守型", "杨聪", "防御型 · 守门屏障型门将（神盾队→赤足队）",
                "原属神盾队，后加入赤足队；原号码 1 号，赤足队世界大赛号码 12 号。早期因杨聪缺乏自信而犹豫，经奥尼与影眼训练后成长为具备国家级实力的门将。神盾由类似海星张开身体的扑救动作发展而来；逆转传球纳入技能数据库。",
                false, false, "身份/位置/控制者/技能明确；数值为游戏设计建议（非官方）", "用户补充资料：原属神盾队、后加入赤足队、控制者杨聪、原1号/赤足世界大赛12号；代表技能 神盾、逆转传球；领队信心机制。黑暗神盾为修罗门克隆版本，不配置给原版战盾。",
                new float[] { 62, 60, 80, 70, 55, 35, 18, 18, 72, 72, 78, 35, 55, 82, 83, 86, 68, 70, 78 },
                Sp("observation", "观察", 78, "游戏设计建议值"), Sp("stability", "稳定性", 68, "受杨聪信心影响"), Sp("potential", "潜力", 90, "游戏设计建议值"), Sp("confidenceAffinity", "领队信心适应度", 90, "杨聪信心越高，判断稳定性与技能成功率越高"));
            shieldCard.isLateJoin = true; shieldCard.isReserve = false; shieldCard.originalTeamId = "shen_dun"; shieldCard.originalTeamName = "神盾队"; shieldCard.joinedTeamId = "chizu";
            shieldCard.originalJerseyNumber = "12"; shieldCard.worldCupJerseyNumber = "12"; shieldCard.jerseyNumberText = "12"; shieldCard.numberStatus = "固定12号（赤足队）";
            shieldCard.aiArchetype = "barrier_keeper"; shieldCard.confidenceNote = "领队杨聪信心越高，战盾判断稳定性与神盾成功率越高。";
            list.Add(shieldCard);

            // 柏亚斯队（第一部其他球队；领队简·奥尼与艾姆；曾38连胜）
            var cobraCard = Card("baiyasi_cobra", "眼镜蛇", "Cobra", "baiyasi", 6, "WF", "原作未注明代数", "进攻型", "艾姆", "柏亚斯队队长 · 射门与走位型翼锋",
                "柏亚斯队队长、翼锋，擅长射门和跑位；代表技能 眼镜蛇盘球（特殊路线/动作盘带）、魔蛇射球（蛇形运动特殊射门）。号码按用户确认固定为 6 号。",
                false, false, "身份/位置/控制者/技能明确；号码固定6号（用户确认）；数值为游戏设计建议（非官方）", "用户补充资料：眼镜蛇 翼锋 柏亚斯队队长 控制者艾姆 进攻型；技能 眼镜蛇盘球、魔蛇射球；号码固定6号；属性为游戏设计建议。",
                new float[] { 84, 84, 62, 87, 84, 88, 87, 86, 76, 74, 55, 45, 48, 72, 80, 8, 78, 76, 90 },
                Sp("offBallMovement", "跑位", 90, "游戏设计建议值"), Sp("captain", "柏亚斯队长", 1));
            cobraCard.jerseyNumberText = "6"; cobraCard.numberStatus = "固定6号（柏亚斯队）"; cobraCard.originalJerseyNumber = "6"; cobraCard.aiArchetype = "cobra_winger";
            list.Add(cobraCard);
            list.Add(Card("baiyasi_dynamo", "核能", "Dynamo", "baiyasi", 10, "DMF", "原作未注明代数", "攻守兼备", "艾姆", "柏亚斯队全能中场",
                "柏亚斯队核能，全能中场；已知绝招 全方位拦截、全方位盘球（与赤足队核能为同一角色不同时期归属）。",
                false, false, "原作明确；数值为等级建议换算待核实", "文档 §3.1：核能 后腰 全能中场；已知技能 全方位拦截、全方位盘球。",
                new float[] { 68, 70, 78, 72, 86, 78, 68, 72, 94, 94, 92, 88, 94, 70, 82, 10, 86, 84, 96 },
                Sp("tacticalAwareness", "战术意识", 96), Sp("teamwork", "团队协作", 95), Sp("interceptionJudgment", "拦截判断", 94)));
            var mustangCard = Card("baiyasi_wildhorse", "野马", "Mustang", "baiyasi", 5, "DF", "原作未注明代数", "防守型", "艾姆", "力量型后卫 · 防守与执行力",
                "柏亚斯队 5 号后卫，控制者艾姆；核心特点防守、执行力。AI 定位：优先保护后防区域，封堵对方前锋突破线路，服从艾姆整体防守部署，与滑翔形成双后卫协同。目前没有可靠资料确认专属绝招，不设计未经证实的技能。",
                false, false, "身份/位置/控制者明确；无可靠专属绝招；数值为游戏设计建议（非官方）", "用户补充资料：野马 5号 后卫 柏亚斯队 控制者艾姆 防守/执行力；属性为游戏设计建议；无可靠专属绝招。",
                new float[] { 72, 72, 83, 62, 60, 50, 48, 46, 65, 63, 86, 82, 84, 80, 72, 10, 84, 80, 88 },
                Sp("positioning", "位置感", 88, "游戏设计建议值"), Sp("defensiveDiscipline", "防守执行力", 90, "服从艾姆整体防守部署"), Sp("noConfirmedSkill", "无可靠专属绝招", 1));
            mustangCard.jerseyNumberText = "5"; mustangCard.aiArchetype = "power_defender"; mustangCard.pendingSkillNotes.Add("目前没有可靠资料确认专属绝招，不配置未经证实的技能");
            list.Add(mustangCard);
            var gliderCard = Card("baiyasi_glider", "滑翔", "Glide", "baiyasi", 4, "DF", "原作未注明代数", "防守型", "艾姆", "移动补位型后卫 · 防守与执行力",
                "柏亚斯队 4 号后卫，控制者艾姆；核心特点防守、执行力。AI 定位：负责补位与横向防守移动，配合野马形成防守覆盖，观察对方边锋移动，根据比赛情况进行后场传球。目前没有可靠资料确认专属绝招，不设计未经证实的技能。",
                false, false, "身份/位置/控制者明确；无可靠专属绝招；数值为游戏设计建议（非官方）", "用户补充资料：滑翔 4号 后卫 柏亚斯队 控制者艾姆 防守/执行力；属性为游戏设计建议；无可靠专属绝招。",
                new float[] { 79, 78, 76, 82, 68, 58, 46, 44, 73, 72, 84, 80, 86, 78, 76, 10, 80, 78, 85 },
                Sp("positioning", "位置感", 85, "游戏设计建议值"), Sp("lateralCoverage", "横向补位", 90, "配合野马形成防守覆盖"), Sp("noConfirmedSkill", "无可靠专属绝招", 1));
            gliderCard.jerseyNumberText = "4"; gliderCard.aiArchetype = "mobile_covering_defender"; gliderCard.pendingSkillNotes.Add("目前没有可靠资料确认专属绝招，不配置未经证实的技能");
            list.Add(gliderCard);
            list.Add(Card("baiyasi_shadow", "影眼", "Shadow", "baiyasi", 1, "GK", "原作未注明代数", "防守型", "简·奥尼", "柏亚斯队门将 · 观察反应型",
                "柏亚斯队影眼（与赤足队影眼为同一角色不同时期归属），反应与扑救出色；已知绝招 残影扑救。",
                false, false, "原作明确；数值为等级建议换算待核实", "文档 §3.1：影眼 门将 反应、扑救；已知技能 残影扑救。",
                new float[] { 82, 80, 68, 86, 60, 40, 20, 20, 62, 60, 70, 30, 50, 94, 96, 96, 84, 82, 88 },
                Sp("observation", "观察能力", 96), Sp("anticipation", "预判能力", 95), Sp("specialSaveAffinity", "特殊扑救适应度", 94)));

            // ===== V0.3 第一批扩展：巴西森巴队（原作第四章 4.1）=====
            var wuji = Card("samba_wuji", "无极", "Wuji", "samba", 9, "CF", "原作未注明代数", "技巧型", "待核实", "森巴队队长 · 核心前锋",
                "巴西森巴队队长及核心前锋，技术全面，擅长盘带、射门和身体平衡；原作明确绝招：超级龙虾吊射、森巴香蕉射球、曲坠弹地射球。领队/控制者资料未在现有设定文档中列出，标记待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.1：无极 前锋 9号 森巴队队长；技能 超级龙虾吊射、森巴香蕉射球、曲坠弹地射球。",
                new float[] { 88, 90, 72, 92, 92, 94, 92, 90, 82, 80, 45, 40, 42, 78, 82, 8, 84, 82, 88 },
                Sp("technique", "个人技术", 95, "游戏设计建议值"), Sp("captain", "森巴队长", 1), Sp("potential", "潜力", 92, "游戏设计建议值"));
            wuji.aiArchetype = "samba_technician"; list.Add(wuji);
            var gangtie = Card("samba_gangtie", "钢铁", "Gangtie", "samba", 6, "DF", "原作未注明代数", "技巧型", "待核实", "森巴队后卫 · 盘带能力优秀",
                "巴西森巴队后卫，但具有优秀的盘带能力；原作明确绝招：森巴魔术脚、极地急转。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.1：钢铁 后卫 6号；技能 森巴魔术脚、极地急转。",
                new float[] { 80, 82, 84, 86, 88, 90, 68, 66, 78, 76, 86, 84, 82, 80, 78, 8, 86, 80, 84 },
                Sp("technique", "盘带技术", 92, "游戏设计建议值"), Sp("buildUp", "后卫参与推进", 88, "游戏设计建议值"));
            gangtie.aiArchetype = "samba_ball_playing_defender"; list.Add(gangtie);
            var feisha = Card("samba_feisha", "飞沙", "Feisha", "samba", 20, "DMF", "原作未注明代数", "平衡型", "待核实", "森巴队中场",
                "巴西森巴队中场；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §4.1：飞沙 中场 20号；详细技能待核实。",
                new float[] { 78, 80, 72, 80, 80, 78, 68, 66, 84, 82, 78, 76, 78, 72, 76, 8, 84, 80, 82 },
                Sp("linkPlay", "串联能力", 84, "游戏设计建议值"));
            feisha.aiArchetype = "samba_link_midfielder"; feisha.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(feisha);
            var shengjilong = Card("samba_shengjilong", "圣极龙", "Shengjilong", "samba", 10, "DMF", "原作未注明代数", "平衡型", "待核实", "森巴队中场",
                "巴西森巴队中场；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §4.1：圣极龙 中场 10号；详细技能待核实。",
                new float[] { 80, 82, 74, 82, 84, 82, 72, 70, 86, 84, 76, 74, 78, 74, 78, 8, 86, 82, 86 },
                Sp("linkPlay", "串联能力", 88, "游戏设计建议值"));
            shengjilong.aiArchetype = "samba_playmaker"; shengjilong.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(shengjilong);
            var longjuan = Card("samba_longjuan", "龙卷", "Longjuan", "samba", 0, "GK", "原作未注明代数", "防守型", "待核实", "森巴队门将 · 世界级守门员",
                "巴西森巴队门将，虽然只有一只手，但属于世界级守门员；原作明确绝招：十字架扑救。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.1：龙卷 门将 00号；技能 十字架扑救；只有一只手。",
                new float[] { 70, 72, 76, 78, 60, 30, 15, 15, 68, 66, 70, 30, 40, 88, 92, 94, 80, 82, 86 },
                Sp("oneHand", "单手守门", 1, "原作设定：只有一只手"), Sp("potential", "潜力", 90, "游戏设计建议值"));
            longjuan.jerseyNumberText = "00"; longjuan.aiArchetype = "samba_keeper"; list.Add(longjuan);

            // ===== V0.3 第一批扩展：英格兰三狮队（原作第四章 4.2）=====
            var shihou = Card("lions_shihou", "狮吼", "Shihou", "lions", 9, "CF", "原作未注明代数", "强攻型", "待核实", "三狮队队长 · 核心前锋",
                "英格兰三狮队前锋/队长；原作明确技能：弯月长传、内弯月射球、弯月拦截、弯月射球、全弯月扫堂。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.2：狮吼 前锋 9号；技能 弯月长传、内弯月射球、弯月拦截、弯月射球、全弯月扫堂。",
                new float[] { 86, 88, 82, 84, 86, 84, 92, 90, 88, 86, 70, 68, 72, 84, 82, 8, 88, 84, 90 },
                Sp("captain", "三狮队长", 1), Sp("crescentTechnique", "弯月技巧", 94, "游戏设计建议值"));
            shihou.aiArchetype = "lions_crescent_leader"; list.Add(shihou);
            var xinyue = Card("lions_xinyue", "新月", "Xinyue", "lions", 23, "DMF", "原作未注明代数", "组织型", "待核实", "三狮队中场 · 组织核心",
                "英格兰三狮队中场；原作明确技能：半弯月传球、弯月长传。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.2：新月 中场 23号；技能 半弯月传球、弯月长传。",
                new float[] { 78, 80, 72, 80, 84, 80, 72, 70, 92, 90, 78, 76, 80, 72, 78, 8, 86, 82, 90 },
                Sp("passingVision", "传球视野", 92, "游戏设计建议值"));
            xinyue.aiArchetype = "lions_pass_midfielder"; list.Add(xinyue);
            var chuanyunjian = Card("lions_chuanyunjian", "穿云箭", "Chuanyunjian", "lions", 5, "DF", "原作未注明代数", "防守型", "待核实", "三狮队后卫 · 拦截与扫堂",
                "英格兰三狮队后卫；原作明确技能：弯月拦截、弯月扫堂腿、全弯月扫堂。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.2：穿云箭 后卫 5号；技能 弯月拦截、弯月扫堂腿、全弯月扫堂。",
                new float[] { 78, 80, 84, 78, 72, 68, 64, 62, 76, 74, 90, 88, 88, 84, 80, 8, 86, 82, 86 },
                Sp("interception", "弯月拦截", 90, "游戏设计建议值"));
            chuanyunjian.aiArchetype = "lions_interceptor"; list.Add(chuanyunjian);
            var chengbao = Card("lions_chengbao", "城堡", "Chengbao", "lions", 7, "DF", "原作未注明代数", "防守型", "待核实", "三狮队后卫 · 外弯月射球",
                "英格兰三狮队后卫；原作明确技能：外弯月射球、弯月射球、弯月扫堂腿。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.2：城堡 后卫 7号；技能 外弯月射球、弯月射球、弯月扫堂腿。",
                new float[] { 76, 78, 86, 76, 74, 70, 78, 76, 78, 76, 88, 86, 84, 86, 80, 8, 86, 82, 84 },
                Sp("longShot", "后卫远射", 82, "游戏设计建议值"));
            chengbao.aiArchetype = "lions_shot_defender"; list.Add(chengbao);
            var jintang = Card("lions_jintang", "金汤", "Jintang", "lions", 1, "GK", "原作未注明代数", "防守型", "待核实", "三狮队门将 · 弯月扑救",
                "英格兰三狮队门将；原作明确技能：弯月长传、弯月扑救。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.2：金汤 门将 1号；技能 弯月长传、弯月扑救。",
                new float[] { 68, 70, 78, 76, 62, 30, 15, 15, 76, 74, 72, 30, 40, 86, 90, 94, 82, 84, 86 },
                Sp("distribution", "门将出球", 84, "游戏设计建议值"));
            jintang.aiArchetype = "lions_keeper"; list.Add(jintang);

            // ===== V0.5 阶段3 第二批：阿根廷探戈队（原作第四章 4.3）=====
            var tangoCore = Card("tango_core", "核心", "Core", "tango", 10, "CF", "原作未注明代数", "技巧型", "待核实", "探戈队队长 · 核心前锋",
                "阿根廷探戈队核心前锋；原作明确技能：玫瑰盘球、玫瑰毒藤拦截、花粉射球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.3：核心 前锋 10号；技能 玫瑰盘球、玫瑰毒藤拦截、花粉射球。",
                new float[] { 86, 88, 72, 90, 90, 92, 88, 86, 84, 82, 58, 52, 56, 78, 82, 8, 84, 82, 88 },
                Sp("technique", "技术全面", 92, "游戏设计建议值"), Sp("captain", "探戈队长", 1));
            tangoCore.aiArchetype = "tango_playmaker"; list.Add(tangoCore);
            var tangoJiandao = Card("tango_jiandao", "尖刀", "Jiandao", "tango", 11, "DMF", "原作未注明代数", "组织型", "待核实", "探戈队进攻中场",
                "阿根廷探戈队进攻中场；原作明确技能：毒藤拦截、毒藤传球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.3：尖刀 进攻中场 11号；技能 毒藤拦截、毒藤传球。",
                new float[] { 82, 84, 70, 84, 84, 82, 78, 76, 88, 86, 72, 70, 74, 72, 78, 8, 84, 82, 86 },
                Sp("attackMidfield", "进攻中场", 88, "游戏设计建议值"));
            tangoJiandao.aiArchetype = "tango_attacking_mid"; list.Add(tangoJiandao);
            var tangoShujian = Card("tango_shujian", "恕剑", "Shujian", "tango", 4, "DMF", "原作未注明代数", "平衡型", "待核实", "探戈队后腰",
                "阿根廷探戈队后腰；原作明确技能：毒藤拦截、毒藤传球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.3：恕剑 后腰 4号；技能 毒藤拦截、毒藤传球。",
                new float[] { 78, 80, 78, 80, 82, 78, 68, 66, 86, 84, 82, 80, 82, 76, 78, 8, 86, 82, 86 },
                Sp("holdingMidfield", "后腰保护", 86, "游戏设计建议值"));
            tangoShujian.aiArchetype = "tango_holding_mid"; list.Add(tangoShujian);
            var tangoTengman = Card("tango_tengman", "藤蔓", "Tengman", "tango", 3, "DF", "原作未注明代数", "防守型", "待核实", "探戈队后卫",
                "阿根廷探戈队后卫；原作明确技能：毒藤拦截、毒藤传球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.3：藤蔓 后卫 3号；技能 毒藤拦截、毒藤传球。",
                new float[] { 78, 80, 82, 80, 76, 72, 62, 60, 80, 78, 88, 86, 86, 82, 78, 8, 86, 82, 84 },
                Sp("defensiveCover", "防守覆盖", 88, "游戏设计建议值"));
            tangoTengman.aiArchetype = "tango_defender"; list.Add(tangoTengman);
            var tangoJingji = Card("tango_jingji", "荆棘", "Jingji", "tango", 1, "GK", "原作未注明代数", "防守型", "待核实", "探戈队门将",
                "阿根廷探戈队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §4.3：荆棘 门将 1号；详细技能待核实。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            tangoJingji.aiArchetype = "tango_keeper"; tangoJingji.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(tangoJingji);

            // ===== V0.5 阶段3 第二批：日本飞鸟队（原作第四章 4.4）=====
            var hayabusa = Card("flying_bird_hayabusa", "隼", "Hayabusa", "flying_bird", 10, "SW", "原作未注明代数", "技巧型", "待核实", "飞鸟队核心 · 自由人",
                "日本飞鸟队核心自由人，攻防兼备；原作明确技能：天鸟展翅、天鸟滑翔、剑道连击波（二刀流）、天鸟斩。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.4：隼 自由人 10号；技能 天鸟展翅、天鸟滑翔、剑道连击波（二刀流）、天鸟斩。",
                new float[] { 92, 92, 68, 92, 88, 90, 86, 84, 82, 80, 68, 62, 66, 82, 86, 8, 82, 80, 86 },
                Sp("speed", "速度", 94, "游戏设计建议值"), Sp("versatile", "攻防兼备", 90, "游戏设计建议值"));
            hayabusa.aiArchetype = "flying_bird_core"; list.Add(hayabusa);
            var yingzhua = Card("flying_bird_yingzhua", "鹰爪", "Yingzhua", "flying_bird", 9, "CF", "原作未注明代数", "强攻型", "待核实", "飞鸟队前锋",
                "日本飞鸟队前锋；原作明确技能：天鸟斩。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.4：鹰爪 前锋 9号；技能 天鸟斩。",
                new float[] { 88, 88, 76, 86, 82, 82, 88, 86, 74, 72, 52, 46, 48, 80, 82, 8, 82, 80, 82 },
                Sp("finishing", "终结", 88, "游戏设计建议值"));
            yingzhua.aiArchetype = "flying_bird_striker"; list.Add(yingzhua);
            var fenghuang = Card("flying_bird_fenghuang", "凤凰", "Fenghuang", "flying_bird", 7, "WF", "原作未注明代数", "速度型", "待核实", "飞鸟队翼锋",
                "日本飞鸟队翼锋；原作明确技能：天鸟斩。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.4：凤凰 翼锋 7号；技能 天鸟斩。",
                new float[] { 90, 90, 64, 90, 84, 86, 80, 78, 76, 74, 52, 46, 48, 76, 82, 8, 78, 78, 80 },
                Sp("wingRun", "边路速度", 92, "游戏设计建议值"));
            fenghuang.aiArchetype = "flying_bird_winger"; list.Add(fenghuang);
            var tianhuo = Card("flying_bird_tianhuo", "天火", "Tianhuo", "flying_bird", 12, "WF", "原作未注明代数", "速度型", "待核实", "飞鸟队翼锋",
                "日本飞鸟队翼锋；原作明确技能：天鸟斩。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.4：天火 翼锋 12号；技能 天鸟斩。",
                new float[] { 89, 89, 66, 88, 82, 84, 80, 78, 74, 72, 54, 48, 50, 78, 80, 8, 80, 78, 80 },
                Sp("wingRun", "边路速度", 90, "游戏设计建议值"));
            tianhuo.aiArchetype = "flying_bird_winger"; list.Add(tianhuo);
            var tieyu = Card("flying_bird_tieyu", "铁羽", "Tieyu", "flying_bird", 1, "GK", "原作未注明代数", "防守型", "待核实", "飞鸟队门将",
                "日本飞鸟队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §4.4：铁羽 门将 1号；详细技能待核实。",
                new float[] { 70, 72, 74, 78, 62, 30, 15, 15, 70, 68, 70, 30, 40, 86, 90, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            tieyu.aiArchetype = "flying_bird_keeper"; tieyu.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(tieyu);

            // ===== V0.5 阶段3 第二批：新加坡多哈哥队（原作第四章 4.5）=====
            var dianji = Card("doha_dianji", "电极", "Dianji", "doha", 10, "DMF", "原作未注明代数", "组织型", "待核实", "多哈哥中场 · 狮爪拦截",
                "新加坡多哈哥队中场；原作明确技能：狮爪拦截；组合技能 火狮爪阵（电极/青石/汉雷）。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.5：电极 中场 10号；狮爪拦截；组合 火狮爪阵（电极、青石、汉雷）。",
                new float[] { 80, 82, 74, 82, 84, 80, 72, 70, 86, 84, 78, 76, 80, 74, 78, 8, 86, 82, 86 },
                Sp("interception", "狮爪拦截", 88, "游戏设计建议值"));
            dianji.aiArchetype = "doha_midfielder"; list.Add(dianji);
            var qingshi = Card("doha_qingshi", "青石", "Qingshi", "doha", 5, "CF", "原作未注明代数", "强攻型", "待核实", "多哈哥前锋 · 火狮头槌",
                "新加坡多哈哥队前锋；原作明确技能：火狮头槌；组合技能 火狮爪阵（电极/青石/汉雷）。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.5：青石 前锋 5号；火狮头槌；组合 火狮爪阵。",
                new float[] { 84, 84, 86, 80, 78, 76, 88, 84, 72, 70, 52, 46, 48, 88, 80, 8, 84, 80, 82 },
                Sp("aerial", "高空争顶", 92, "游戏设计建议值"));
            qingshi.aiArchetype = "doha_header_striker"; list.Add(qingshi);
            var hanlei = Card("doha_hanlei", "汉雷", "Hanlei", "doha", 4, "CF", "原作未注明代数", "强攻型", "待核实", "多哈哥前锋 · 火狮头槌",
                "新加坡多哈哥队前锋；原作明确技能：火狮头槌；组合技能 火狮爪阵（电极/青石/汉雷）。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.5：汉雷 前锋 4号；火狮头槌；组合 火狮爪阵。",
                new float[] { 84, 84, 86, 80, 78, 76, 88, 84, 72, 70, 52, 46, 48, 88, 80, 8, 84, 80, 82 },
                Sp("aerial", "高空争顶", 92, "游戏设计建议值"));
            hanlei.aiArchetype = "doha_header_striker"; list.Add(hanlei);
            var huoyan = Card("doha_huoyan", "火焰", "Huoyan", "doha", 3, "DF", "原作未注明代数", "防守型", "待核实", "多哈哥后卫",
                "新加坡多哈哥队后卫；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §4.5：火焰 后卫 3号；详细技能待核实。",
                new float[] { 78, 80, 84, 78, 72, 68, 62, 60, 76, 74, 88, 86, 86, 84, 78, 8, 86, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            huoyan.aiArchetype = "doha_defender"; huoyan.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(huoyan);
            var dongjie = Card("doha_dongjie", "冻结", "Dongjie", "doha", 1, "GK", "原作未注明代数", "防守型", "待核实", "多哈哥门将",
                "新加坡多哈哥队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §4.5：冻结 门将 1号；详细技能待核实。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            dongjie.aiArchetype = "doha_keeper"; dongjie.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(dongjie);

            // ===== V0.5 阶段3 第二批：浅三亚修罗门队（原作第四章 4.6）=====
            var fuke = Card("shura_fuke", "复刻", "Fuke", "shura", 10, "CF", "原作未注明代数", "技巧型", "待核实", "修罗门核心 · 复刻前锋",
                "浅三亚修罗门队核心前锋；原作明确技能：复制术、幽灵盘球、幽灵火焰射球、幽灵射球、幽灵战阵。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/技能/幽灵战阵）；领队/控制者/号码待核实；数值为游戏设计建议（非官方）", "设定文档 §4.6：复刻 前锋；复制术、幽灵盘球、幽灵火焰射球、幽灵射球、幽灵战阵。",
                new float[] { 88, 90, 68, 90, 88, 90, 88, 86, 84, 82, 58, 52, 56, 80, 84, 8, 82, 80, 86 },
                Sp("copyTechnique", "复制术（工程近似）", 90, "游戏设计建议值"));
            fuke.aiArchetype = "shura_core"; list.Add(fuke);
            var cloneSatellite = Card("shura_clone_satellite", "克隆流星", "Clone Satellite", "shura", 7, "WF", "克隆体", "速度型", "待核实", "修罗门克隆翼锋 · 黑暗引力盘球",
                "修罗门克隆球员，原型为流星；原作明确技能：黑暗引力盘球。领队/控制者资料待核实。",
                true, false, "原作明确（克隆流星/黑暗引力盘球）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.6：克隆流星 翼锋；黑暗引力盘球。",
                new float[] { 90, 90, 64, 90, 84, 86, 80, 78, 76, 74, 52, 46, 48, 76, 82, 8, 78, 78, 80 },
                Sp("darkGravity", "黑暗引力盘球", 90, "游戏设计建议值"));
            cloneSatellite.aiArchetype = "shura_clone_winger"; list.Add(cloneSatellite);
            var cloneDynamo = Card("shura_clone_dynamo", "克隆核能", "Clone Dynamo", "shura", 8, "DMF", "克隆体", "组织型", "待核实", "修罗门克隆中场 · 黑暗全方位拦截",
                "修罗门克隆球员，原型为核能；原作明确技能：黑暗全方位拦截。领队/控制者资料待核实。",
                true, false, "原作明确（克隆核能/黑暗全方位拦截）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.6：克隆核能 中场；黑暗全方位拦截。",
                new float[] { 80, 82, 74, 82, 84, 80, 72, 70, 86, 84, 78, 76, 80, 74, 78, 8, 86, 82, 86 },
                Sp("darkIntercept", "黑暗全方位拦截", 90, "游戏设计建议值"));
            cloneDynamo.aiArchetype = "shura_clone_midfielder"; list.Add(cloneDynamo);
            var cloneTitan = Card("shura_clone_titan", "克隆铁甲", "Clone Titan", "shura", 4, "DF", "克隆体", "防守型", "待核实", "修罗门克隆后卫 · 黑暗战车铲球",
                "修罗门克隆球员，原型为铁甲；原作明确技能：黑暗战车铲球。领队/控制者资料待核实。",
                true, false, "原作明确（克隆铁甲/黑暗战车铲球）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.6：克隆铁甲 后卫；黑暗战车铲球。",
                new float[] { 78, 80, 82, 80, 76, 72, 62, 60, 80, 78, 88, 86, 86, 82, 78, 8, 86, 82, 84 },
                Sp("darkTackle", "黑暗战车铲球", 90, "游戏设计建议值"));
            cloneTitan.aiArchetype = "shura_clone_defender"; list.Add(cloneTitan);
            var cloneShadow = Card("shura_clone_shadow", "克隆影眼", "Clone Shadow", "shura", 1, "GK", "克隆体", "防守型", "待核实", "修罗门克隆门将 · 黑暗残影扑救",
                "修罗门克隆球员，原型为影眼；原作明确技能：黑暗残影扑救。领队/控制者资料待核实。",
                true, false, "原作明确（克隆影眼/黑暗残影扑救）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.6：克隆影眼 门将；黑暗残影扑救。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("darkSave", "黑暗残影扑救", 90, "游戏设计建议值"));
            cloneShadow.aiArchetype = "shura_clone_keeper"; list.Add(cloneShadow);
            var cloneSwift = Card("shura_clone_swift", "克隆疾电", "Clone Swift", "shura", 18, "SW", "克隆体", "速度型", "待核实", "修罗门克隆自由人 · 黑暗零角度射球",
                "修罗门克隆球员，原型为疾电；原作明确技能：黑暗零角度射球。领队/控制者资料待核实。",
                true, false, "原作明确（克隆疾电/黑暗零角度射球）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.6：克隆疾电 自由人；黑暗零角度射球。",
                new float[] { 92, 92, 64, 92, 86, 88, 84, 82, 78, 76, 56, 50, 52, 80, 84, 8, 80, 80, 82 },
                Sp("darkZeroAngle", "黑暗零角度射球", 92, "游戏设计建议值"));
            cloneSwift.aiArchetype = "shura_clone_free"; list.Add(cloneSwift);
            var cloneShield = Card("shura_clone_shield", "克隆战盾", "Clone Shield", "shura", 12, "GK", "克隆体", "防守型", "待核实", "修罗门克隆门将 · 黑暗神盾",
                "修罗门克隆球员，原型为战盾；原作明确技能：黑暗神盾。领队/控制者资料待核实。",
                true, false, "原作明确（克隆战盾/黑暗神盾）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §4.6：克隆战盾 门将；黑暗神盾。",
                new float[] { 68, 70, 78, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 86, 88, 92, 82, 82, 84 },
                Sp("darkShield", "黑暗神盾", 92, "游戏设计建议值"));
            cloneShield.aiArchetype = "shura_clone_keeper"; list.Add(cloneShield);

            // ===== V0.5 阶段3 第二批：神盾队（原作第三章 3.4）=====
            var airBoss = Card("shen_dun_air_boss", "空中霸王", "Air Boss", "shen_dun", 10, "DMF", "原作未注明代数", "组织型", "待核实", "神盾队中场核心 · 高空争顶",
                "神盾队中场核心，进攻核心、弹跳、力量突出；现有设定文档未列出专属绝招，详细技能待核实。领队为杨氏五兄弟（待接入）。",
                true, false, "原作明确（姓名/位置/号码/特点）；详细技能/领队控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.4：空中霸王 中场 10号；进攻核心、弹跳、力量。",
                new float[] { 80, 82, 88, 78, 82, 78, 82, 80, 84, 82, 74, 70, 74, 92, 80, 8, 86, 82, 86 },
                Sp("aerial", "弹跳与力量", 94, "游戏设计建议值"));
            airBoss.aiArchetype = "shen_dun_core"; airBoss.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(airBoss);
            var block = Card("shen_dun_block", "封阻", "Block", "shen_dun", 17, "GK", "原作未注明代数", "防守型", "待核实", "神盾队替补门将",
                "神盾队替补守门员；现有设定文档仅列出姓名/位置/号码/特点，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码/特点）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.4：封阻 门将 17号；替补守门。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 90, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            block.aiArchetype = "shen_dun_keeper"; block.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(block);
            var intercept = Card("shen_dun_intercept", "截击", "Intercept", "shen_dun", 6, "DF", "原作未注明代数", "防守型", "待核实", "神盾队后卫 · 防守协作",
                "神盾队后卫，防守协作；现有设定文档未列出专属绝招，详细技能待核实。",
                true, false, "原作明确（姓名/位置/号码/特点）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.4：截击 后卫 6号；防守协作。",
                new float[] { 78, 80, 84, 78, 74, 70, 62, 60, 78, 76, 90, 88, 88, 84, 78, 8, 86, 82, 86 },
                Sp("defensiveCover", "防守协作", 90, "游戏设计建议值"));
            intercept.aiArchetype = "shen_dun_defender"; intercept.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(intercept);
            var yujun = Card("shen_dun_yujun", "御军", "Yujun", "shen_dun", 4, "DF", "原作未注明代数", "防守型", "待核实", "神盾队后卫 · 防守协作",
                "神盾队后卫，防守协作；现有设定文档未列出专属绝招，详细技能待核实。",
                true, false, "原作明确（姓名/位置/号码/特点）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.4：御军 后卫 4号；防守协作。",
                new float[] { 78, 80, 84, 78, 74, 70, 62, 60, 78, 76, 90, 88, 88, 84, 78, 8, 86, 82, 86 },
                Sp("defensiveCover", "防守协作", 90, "游戏设计建议值"));
            yujun.aiArchetype = "shen_dun_defender"; yujun.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(yujun);
            var breakCard = Card("shen_dun_break", "破裂", "Break", "shen_dun", 5, "DF", "原作未注明代数", "防守型", "待核实", "神盾队后卫 · 防守协作",
                "神盾队后卫，防守协作；现有设定文档未列出专属绝招，详细技能待核实。",
                true, false, "原作明确（姓名/位置/号码/特点）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.4：破裂 后卫 5号；防守协作。",
                new float[] { 78, 80, 84, 78, 74, 70, 62, 60, 78, 76, 90, 88, 88, 84, 78, 8, 86, 82, 86 },
                Sp("defensiveCover", "防守协作", 90, "游戏设计建议值"));
            breakCard.aiArchetype = "shen_dun_defender"; breakCard.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(breakCard);

            // ===== V0.5 阶段3 第一部扩展：一清队（原作第三章 3.2）=====
            var leiting = Card("yiqing_leiting", "雷霆", "Leiting", "yiqing", 10, "CF", "原作未注明代数", "强攻型", "待核实", "一清队前锋 · 异漩涡系列",
                "一清队前锋；原作明确技能：异漩涡射球、异漩涡传球。领队连城（待接入）/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队连城/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.2：雷霆 前锋 10号；异漩涡射球、异漩涡传球。",
                new float[] { 86, 86, 78, 84, 82, 82, 88, 86, 84, 82, 54, 48, 50, 82, 82, 8, 84, 82, 84 },
                Sp("vortex", "异漩涡系列", 90, "游戏设计建议值"));
            leiting.aiArchetype = "yiqing_striker"; list.Add(leiting);
            var tianwang = Card("yiqing_tianwang", "天网", "Tianwang", "yiqing", 9, "WF", "原作未注明代数", "速度型", "待核实", "一清队翼锋 · 异漩涡系列",
                "一清队翼锋；原作明确技能：异漩涡射球、异漩涡传球。领队连城（待接入）/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队连城/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.2：天网 翼锋 9号；异漩涡射球、异漩涡传球。",
                new float[] { 88, 88, 68, 88, 84, 86, 82, 80, 82, 80, 56, 50, 52, 78, 82, 8, 82, 80, 82 },
                Sp("vortex", "异漩涡系列", 90, "游戏设计建议值"));
            tianwang.aiArchetype = "yiqing_winger"; list.Add(tianwang);
            var xuanfeng = Card("yiqing_xuanfeng", "旋风", "Xuanfeng", "yiqing", 8, "DMF", "原作未注明代数", "组织型", "待核实", "一清队中场 · 异漩涡系列",
                "一清队中场；原作明确技能：异漩涡射球、异漩涡传球。领队连城（待接入）/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队连城/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.2：旋风 中场 8号；异漩涡射球、异漩涡传球。",
                new float[] { 82, 84, 74, 84, 86, 82, 76, 74, 88, 86, 76, 74, 78, 74, 80, 8, 86, 82, 86 },
                Sp("vortex", "异漩涡系列", 90, "游戏设计建议值"));
            xuanfeng.aiArchetype = "yiqing_midfielder"; list.Add(xuanfeng);
            var xunlei = Card("yiqing_xunlei", "迅雷", "Xunlei", "yiqing", 3, "DF", "原作未注明代数", "防守型", "待核实", "一清队后卫 · 异漩涡系列",
                "一清队后卫；原作明确技能：异漩涡射球、异漩涡传球。领队连城（待接入）/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队连城/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.2：迅雷 后卫 3号；异漩涡射球、异漩涡传球。",
                new float[] { 80, 82, 82, 80, 76, 72, 66, 64, 82, 80, 86, 84, 84, 82, 78, 8, 86, 82, 84 },
                Sp("vortex", "异漩涡系列", 88, "游戏设计建议值"));
            xunlei.aiArchetype = "yiqing_defender"; list.Add(xunlei);
            var fanshe = Card("yiqing_fanshe", "反射", "Fanshe", "yiqing", 1, "GK", "原作未注明代数", "防守型", "待核实", "一清队门将",
                "一清队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.2：反射 门将 1号；详细技能待核实。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            fanshe.aiArchetype = "yiqing_keeper"; fanshe.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(fanshe);

            // ===== V0.5 阶段3 第一部扩展：魔法幻影闪闪队（原作第三章 3.5）=====
            var huoshi = Card("phantom_huoshi", "火石", "Huoshi", "phantom", 6, "WF", "原作未注明代数", "速度型", "待核实", "魔法幻影闪闪队翼锋 · 闪星射球",
                "魔法幻影闪闪队翼锋；原作明确技能：闪星射球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.5：火石 翼锋 6号；闪星射球。",
                new float[] { 88, 88, 72, 86, 82, 84, 82, 80, 78, 76, 58, 52, 54, 78, 82, 8, 82, 80, 82 },
                Sp("starlight", "闪星射球", 90, "游戏设计建议值"));
            huoshi.aiArchetype = "phantom_winger"; list.Add(huoshi);
            var huohua = Card("phantom_huohua", "火花", "Huohua", "phantom", 9, "WF", "原作未注明代数", "速度型", "待核实", "魔法幻影闪闪队翼锋 · 闪星射球",
                "魔法幻影闪闪队翼锋；原作明确技能：闪星射球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.5：火花 翼锋 9号；闪星射球。",
                new float[] { 88, 88, 72, 86, 82, 84, 82, 80, 78, 76, 58, 52, 54, 78, 82, 8, 82, 80, 82 },
                Sp("starlight", "闪星射球", 90, "游戏设计建议值"));
            huohua.aiArchetype = "phantom_winger"; list.Add(huohua);
            var hongzha = Card("phantom_hongzha", "轰炸", "Hongzha", "phantom", 11, "DF", "原作未注明代数", "防守型", "待核实", "魔法幻影闪闪队后卫",
                "魔法幻影闪闪队后卫；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.5：轰炸 后卫 11号；详细技能待核实。",
                new float[] { 78, 80, 86, 78, 72, 68, 62, 60, 76, 74, 88, 86, 86, 84, 78, 8, 86, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            hongzha.aiArchetype = "phantom_defender"; hongzha.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(hongzha);
            var huihuai = Card("phantom_huihuai", "毁坏", "Huihuai", "phantom", 2, "DF", "原作未注明代数", "防守型", "待核实", "魔法幻影闪闪队后卫",
                "魔法幻影闪闪队后卫；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.5：毁坏 后卫 2号；详细技能待核实。",
                new float[] { 78, 80, 86, 78, 72, 68, 62, 60, 76, 74, 88, 86, 86, 84, 78, 8, 86, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            huihuai.aiArchetype = "phantom_defender"; huihuai.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(huihuai);
            var wushi = Card("phantom_wushi", "巫师", "Wushi", "phantom", 1, "GK", "原作未注明代数", "防守型", "待核实", "魔法幻影闪闪队门将",
                "魔法幻影闪闪队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.5：巫师 门将 1号；详细技能待核实。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            wushi.aiArchetype = "phantom_keeper"; wushi.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(wushi);

            // ===== V0.5 阶段3 第一部扩展：飞轮队（原作第三章 3.6）=====
            var wheelFuke = Card("wheel_fuke", "复刻", "Fuke", "wheel", 10, "CF", "原作未注明代数", "技巧型", "待核实", "飞轮队前锋 · 复刻术",
                "飞轮队前锋，善于观察对手并在后续比赛学习对手技术；原作明确技能：复刻术。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.6：复刻 前锋 10号；复刻术（观察/学习/复制对手技术）。",
                new float[] { 86, 88, 68, 88, 88, 88, 86, 84, 84, 82, 58, 52, 56, 80, 84, 8, 84, 82, 86 },
                Sp("copyTechnique", "复刻术（工程近似）", 92, "游戏设计建议值"));
            wheelFuke.aiArchetype = "wheel_core"; list.Add(wheelFuke);
            var lieying = Card("wheel_lieying", "猎鹰", "Lieying", "wheel", 9, "WF", "原作未注明代数", "速度型", "待核实", "飞轮队翼锋",
                "飞轮队翼锋；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.6：猎鹰 翼锋 9号；详细技能待核实。",
                new float[] { 88, 88, 68, 88, 82, 84, 80, 78, 76, 74, 54, 48, 50, 78, 82, 8, 80, 80, 82 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            lieying.aiArchetype = "wheel_winger"; lieying.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(lieying);
            var shentou = Card("wheel_shentou", "渗透", "Shentou", "wheel", 11, "WF", "原作未注明代数", "速度型", "待核实", "飞轮队翼锋",
                "飞轮队翼锋；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.6：渗透 翼锋 11号；详细技能待核实。",
                new float[] { 88, 88, 68, 88, 82, 84, 80, 78, 76, 74, 54, 48, 50, 78, 82, 8, 80, 80, 82 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            shentou.aiArchetype = "wheel_winger"; shentou.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(shentou);
            var zhanfu = Card("wheel_zhanfu", "战斧", "Zhanfu", "wheel", 2, "DF", "原作未注明代数", "防守型", "待核实", "飞轮队后卫",
                "飞轮队后卫；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.6：战斧 后卫 2号；详细技能待核实。",
                new float[] { 78, 80, 84, 78, 72, 68, 62, 60, 76, 74, 88, 86, 86, 84, 78, 8, 86, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            zhanfu.aiArchetype = "wheel_defender"; zhanfu.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(zhanfu);
            var tiemian = Card("wheel_tiemian", "铁面", "Tiemian", "wheel", 1, "GK", "原作未注明代数", "防守型", "待核实", "飞轮队门将",
                "飞轮队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.6：铁面 门将 1号；详细技能待核实。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            tiemian.aiArchetype = "wheel_keeper"; tiemian.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(tiemian);

            // ===== V0.5 阶段3 第一部扩展：军狼队（原作第三章 3.7）=====
            var zhongpao = Card("wolf_zhongpao", "重炮", "Zhongpao", "wolf", 10, "SW", "原作未注明代数", "强攻型", "待核实", "军狼队自由人 · 狙击射球",
                "军狼队自由人；原作明确技能：狙击射球、狙击传球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.7：重炮 自由人 10号；狙击射球、狙击传球。",
                new float[] { 84, 84, 86, 80, 80, 78, 90, 88, 80, 78, 54, 48, 50, 84, 80, 8, 86, 82, 84 },
                Sp("longShot", "强力远射", 94, "游戏设计建议值"));
            zhongpao.aiArchetype = "wolf_sniper"; list.Add(zhongpao);
            var siling = Card("wolf_siling", "司令", "Siling", "wolf", 9, "DMF", "原作未注明代数", "组织型", "待核实", "军狼队中场 · 狙击轨迹",
                "军狼队中场；原作明确技能：狙击轨迹、狙击传球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.7：司令 中场 9号；狙击轨迹、狙击传球。",
                new float[] { 80, 82, 74, 82, 86, 82, 78, 76, 88, 86, 74, 72, 76, 76, 82, 8, 88, 84, 88 },
                Sp("trajectory", "狙击轨迹辅助", 92, "游戏设计建议值"));
            siling.aiArchetype = "wolf_commander"; list.Add(siling);
            var daodan = Card("wolf_daodan", "导弹", "Daodan", "wolf", 8, "SW", "原作未注明代数", "强攻型", "待核实", "军狼队自由人 · 导弹射球",
                "军狼队自由人；原作明确技能：导弹射球、狙击传球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.7：导弹 自由人 8号；导弹射球、狙击传球。",
                new float[] { 84, 84, 84, 80, 80, 78, 88, 86, 80, 78, 54, 48, 50, 84, 80, 8, 84, 82, 84 },
                Sp("volley", "凌空进攻", 92, "游戏设计建议值"));
            daodan.aiArchetype = "wolf_missile"; list.Add(daodan);
            var yulei = Card("wolf_yulei", "鱼雷", "Yulei", "wolf", 5, "SW", "原作未注明代数", "技巧型", "待核实", "军狼队自由人 · 鱼雷射球",
                "军狼队自由人；原作明确技能：鱼雷射球、狙击传球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.7：鱼雷 自由人 5号；鱼雷射球、狙击传球。",
                new float[] { 84, 84, 80, 84, 82, 80, 86, 84, 80, 78, 56, 50, 52, 82, 82, 8, 84, 82, 84 },
                Sp("directionChange", "射门方向变化", 92, "游戏设计建议值"));
            yulei.aiArchetype = "wolf_torpedo"; list.Add(yulei);
            var leida = Card("wolf_leida", "雷达", "Leida", "wolf", 1, "GK", "原作未注明代数", "防守型", "待核实", "军狼队门将",
                "军狼队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.7：雷达 门将 1号；详细技能待核实。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            leida.aiArchetype = "wolf_keeper"; leida.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(leida);

            // ===== V0.5 阶段3 第一部扩展：大黄蜂队（原作第三章 3.3）=====
            var chongfeng = Card("hornet_chongfeng", "冲锋", "Chongfeng", "hornet", 3, "CF", "原作未注明代数", "强攻型", "待核实", "大黄蜂队前锋 · 蜂群迭影射球",
                "大黄蜂队前锋；原作明确技能：蜂群迭影射球、三人蜂群迭影射球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.3：冲锋 前锋 3号；蜂群迭影射球、三人蜂群迭影射球。",
                new float[] { 88, 88, 76, 86, 82, 84, 86, 84, 78, 76, 54, 48, 50, 80, 82, 8, 82, 80, 82 },
                Sp("swarm", "蜂群协作", 92, "游戏设计建议值"));
            chongfeng.aiArchetype = "hornet_striker"; list.Add(chongfeng);
            var lengfeng = Card("hornet_lengfeng", "冷锋", "Lengfeng", "hornet", 6, "WF", "原作未注明代数", "速度型", "待核实", "大黄蜂队翼锋 · 蜂群迭影射球",
                "大黄蜂队翼锋；原作明确技能：蜂群迭影射球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.3：冷锋 翼锋 6号；蜂群迭影射球。",
                new float[] { 88, 88, 68, 88, 82, 84, 82, 80, 76, 74, 54, 48, 50, 78, 82, 8, 80, 80, 82 },
                Sp("swarm", "蜂群协作", 90, "游戏设计建议值"));
            lengfeng.aiArchetype = "hornet_winger"; list.Add(lengfeng);
            var pofeng = Card("hornet_pofeng", "破锋", "Pofeng", "hornet", 9, "WF", "原作未注明代数", "速度型", "待核实", "大黄蜂队翼锋 · 蜂群迭影射球",
                "大黄蜂队翼锋；原作明确技能：蜂群迭影射球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.3：破锋 翼锋 9号；蜂群迭影射球。",
                new float[] { 88, 88, 68, 88, 82, 84, 82, 80, 76, 74, 54, 48, 50, 78, 82, 8, 80, 80, 82 },
                Sp("swarm", "蜂群协作", 90, "游戏设计建议值"));
            pofeng.aiArchetype = "hornet_winger"; list.Add(pofeng);
            var cizhen = Card("hornet_cizhen", "刺针", "Cizhen", "hornet", 5, "DF", "原作未注明代数", "防守型", "待核实", "大黄蜂队后卫 · 黄蜂尾上针",
                "大黄蜂队后卫；原作明确技能：黄蜂尾上针。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.3：刺针 后卫 5号；黄蜂尾上针。",
                new float[] { 80, 82, 82, 80, 74, 70, 62, 60, 78, 76, 88, 86, 86, 82, 78, 8, 86, 82, 84 },
                Sp("sting", "黄蜂尾上针", 90, "游戏设计建议值"));
            cizhen.aiArchetype = "hornet_defender"; list.Add(cizhen);
            var fengchao = Card("hornet_fengchao", "蜂巢", "Fengchao", "hornet", 1, "GK", "原作未注明代数", "防守型", "待核实", "大黄蜂队门将",
                "大黄蜂队门将；现有设定文档仅列出姓名/位置/号码，详细技能待核实，不配置未经证实的专属绝招。",
                true, false, "原作明确（姓名/位置/号码）；详细技能待核实；数值为游戏设计建议（非官方）", "设定文档 §3.3：蜂巢 门将 1号；详细技能待核实。",
                new float[] { 68, 70, 76, 76, 62, 30, 15, 15, 72, 70, 72, 30, 40, 84, 88, 92, 82, 82, 84 },
                Sp("noConfirmedSkill", "详细技能待核实", 1));
            fengchao.aiArchetype = "hornet_keeper"; fengchao.pendingSkillNotes.Add("详细技能待核实，不配置未经证实的专属绝招"); list.Add(fengchao);

            // ===== V0.5 阶段3 第一部扩展：恶魔之名队（原作第三章 3.8）=====
            var heidi = Card("demon_heidi", "黑帝", "Heidi", "demon", 0, "CF", "原作未注明代数", "强攻型", "待核实", "恶魔之名中锋 · 多技能顶级前锋",
                "恶魔之名队重要前锋，技术和身体能力全面；原作明确技能：鬼龙卷射球、鬼龙卷盘球、魔眼射球、鬼龙火焰射球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.8：黑帝 中锋 0号；鬼龙卷射球、鬼龙卷盘球、魔眼射球、鬼龙火焰射球。",
                new float[] { 90, 90, 86, 88, 88, 90, 92, 90, 84, 82, 58, 52, 56, 86, 84, 8, 86, 84, 88 },
                Sp("multiSkill", "多技能顶级前锋", 95, "游戏设计建议值"));
            heidi.aiArchetype = "demon_ace"; list.Add(heidi);
            var jianmie = Card("demon_jianmie", "歼灭", "Jianmie", "demon", 66, "DMF", "原作未注明代数", "平衡型", "待核实", "恶魔之名后腰 · 鬼弧射球/鬼潜拦截",
                "恶魔之名队后腰，负责中场组织和拦截；原作明确技能：鬼弧射球、鬼潜拦截。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.8：歼灭 后腰 66号；鬼弧射球、鬼潜拦截。",
                new float[] { 82, 84, 82, 82, 84, 80, 78, 76, 86, 84, 84, 82, 84, 80, 80, 8, 88, 84, 88 },
                Sp("twoWay", "攻守兼备", 92, "游戏设计建议值"));
            jianmie.aiArchetype = "demon_midfielder"; list.Add(jianmie);
            var baopo = Card("demon_baopo", "爆破", "Baopo", "demon", 13, "WF", "原作未注明代数", "速度型", "待核实", "恶魔之名翼锋 · 鬼影盘球",
                "恶魔之名队翼锋，以速度、盘带和分析能力见长；原作明确技能：鬼影盘球。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.8：爆破 翼锋 13号；鬼影盘球。",
                new float[] { 90, 90, 68, 90, 86, 88, 84, 82, 78, 76, 56, 50, 52, 80, 84, 8, 82, 82, 84 },
                Sp("shadowDribble", "鬼影盘球", 94, "游戏设计建议值"));
            baopo.aiArchetype = "demon_winger"; list.Add(baopo);
            var pohuai = Card("demon_pohuai", "破坏", "Pohuai", "demon", 29, "DF", "原作未注明代数", "防守型", "待核实", "恶魔之名后卫 · 鬼影镰刀脚",
                "恶魔之名队后卫，拥有快速、强硬的拦截动作；原作明确技能：鬼影镰刀脚、二段鬼影镰刀脚。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.8：破坏 后卫 29号；鬼影镰刀脚、二段鬼影镰刀脚。",
                new float[] { 82, 84, 88, 80, 74, 70, 64, 62, 78, 76, 90, 90, 88, 86, 80, 8, 88, 84, 86 },
                Sp("scythe", "鬼影镰刀脚", 94, "游戏设计建议值"));
            pohuai.aiArchetype = "demon_defender"; list.Add(pohuai);
            var gaishi = Card("demon_gaishitaibao", "盖世太保", "Gaishitaibao", "demon", 1, "GK", "原作未注明代数", "防守型", "待核实", "恶魔之名门将 · 破灭冲击",
                "恶魔之名队强力门将，能够处理高难度射门；原作明确技能：破灭冲击。领队/控制者资料待核实。",
                true, false, "原作明确（姓名/位置/号码/技能）；领队/控制者待核实；数值为游戏设计建议（非官方）", "设定文档 §3.8：盖世太保 门将 1号；破灭冲击。",
                new float[] { 70, 72, 80, 78, 64, 30, 15, 15, 74, 72, 74, 30, 42, 88, 90, 94, 84, 84, 86 },
                Sp("destructionImpact", "破灭冲击", 94, "游戏设计建议值"));
            gaishi.aiArchetype = "demon_keeper"; list.Add(gaishi);
            return list;
        }

        static GGOSkillDef Skill(string id, string name, GGOSkillType type, GGOSkillEffectKind kind, string[] owners,
            float cost, float cooldown, string desc, string source, GGOSkillStatus status = GGOSkillStatus.Implemented, string note = "")
        {
            var s = ScriptableObject.CreateInstance<GGOSkillDef>();
            s.skillId = id; s.skillName = name; s.skillType = type; s.effectKind = kind;
            s.ownerPlayerIds = new List<string>(owners); s.energyCost = cost; s.cooldown = cooldown;
            s.description = desc; s.sourceStatus = source; s.implementationStatus = status; s.verificationNote = note;
            s.sourceAccuracy = "原作明确（技能名/归属）；效果参数为游戏设计建议非官方"; s.isOriginalSkill = true; s.parametersAreOfficial = false;
            s.animation = "Skill_" + id; s.effectPrefab = "VFX_" + id; s.soundEffect = "SFX_" + id; s.specialCamera = "SkillCam";
            return s;
        }

        public static List<GGOSkillDef> Skills()
        {
            var list = new List<GGOSkillDef>();
            var myth = new[] { "chizu_myth" };
            var dynamo = new[] { "chizu_dynamo", "baiyasi_dynamo" };
            var satellite = new[] { "chizu_satellite" };
            var titan = new[] { "chizu_titan" };
            var swift = new[] { "chizu_swift" };
            var shadow = new[] { "chizu_shadow", "baiyasi_shadow" };

            // 潜龙
            var s = Skill("fire_shot", "火焰射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, myth, 25, 6,
                "强力直线射门，带火焰视觉效果；球速与力量提升，门将反应受压制。", "原作明确（射门/强力直线射门）");
            s.speedMultiplier = 1.35f; s.powerMultiplier = 1.25f; s.lift = 0.05f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.08f; s.minAttackX = 0.25f; s.maxRange = 2.2f; s.triggerCondition = "潜龙持球且进入前场射程"; s.hitCondition = "真实球速/门将判定"; s.ballPhysicsEffect = "直线高速射门"; list.Add(s);
            s = Skill("variable_dribble", "变速盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, myth, 18, 5,
                "改变移动速度，突然变向突破防守；盘带速度与抗抢断提升。", "原作明确（盘带/速度变化突破）");
            s.duration = 2.2f; s.dribbleSpeedMultiplier = 1.35f; s.tackleResistance = 0.15f; s.movementEffect = "变速变向突破"; s.triggerCondition = "潜龙持球"; list.Add(s);
            s = Skill("flame_barrage", "烈焰射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, myth, 35, 10,
                "火焰射球的强化版本；更高球速、力量与门将压制。", "原作明确（强化射门）");
            s.speedMultiplier = 1.5f; s.powerMultiplier = 1.35f; s.lift = 0.06f; s.accuracyBonus = 12f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "潜龙持球且进入前场射程"; list.Add(s);
            s = Skill("bicycle_fire_shot", "倒挂火焰射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, myth, 32, 9,
                "倒挂动作完成特殊射门；高抬升、弧线与强化力量。", "原作明确（倒挂射门）");
            s.speedMultiplier = 1.3f; s.powerMultiplier = 1.3f; s.lift = 0.35f; s.curveAccel = 1.2f; s.accuracyBonus = 8f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.3f; s.maxRange = 1.8f; s.triggerCondition = "潜龙持球且接近禁区"; s.ballPhysicsEffect = "倒挂高抬升弧线"; list.Add(s);
            s = Skill("subsonic_dribble", "亚音速盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, myth, 24, 7,
                "变速盘球的强化表现；短时间高速盘带并提高抗抢断。", "原作明确（强化盘带）");
            s.duration = 2.0f; s.dribbleSpeedMultiplier = 1.5f; s.tackleResistance = 0.25f; s.movementEffect = "亚音速高速盘带"; s.triggerCondition = "潜龙持球"; list.Add(s);
            s = Skill("surf_move", "滑浪移动", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, myth, 18, 8,
                "特殊移动/突破：潜龙进入低姿态滑行状态，沿地面快速移动，以特殊轨迹绕开正面防守区域；用于对抗三狮队「怒海之墙」防守战术。不能无条件穿透所有球员，也不能穿越球门/场地边界等物理障碍。", "原作明确（用于突破三狮队怒海之墙）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "参数来自用户提供的游戏设计建议（非官方动画数据）：持续1.8s、前摇0.15s、后摇0.3s、速度×1.45、转向75、正面拦截规避60%、能量18、冷却8s。");
            s.duration = 1.8f; s.windup = 0.15f; s.recovery = 0.3f; s.dribbleSpeedMultiplier = 1.45f; s.turnAbility = 75f; s.frontalEvasion = 0.6f; s.tackleResistance = 0.2f; s.curveAccel = 1.5f; s.movementEffect = "低姿态滑浪移动"; s.triggerCondition = "潜龙持球（带球状态）"; s.parametersAreOfficial = false; list.Add(s);
            s = Skill("bicycle_flame_shot", "倒挂烈焰射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, myth, 40, 12,
                "强化倒挂射门；更高球速、抬升、弧线与门将压制。", "原作明确（强化倒挂射门）");
            s.speedMultiplier = 1.45f; s.powerMultiplier = 1.5f; s.lift = 0.4f; s.curveAccel = 1.5f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.15f; s.minAttackX = 0.3f; s.maxRange = 2.0f; s.triggerCondition = "潜龙持球且接近禁区"; list.Add(s);
            s = Skill("lava_block", "熔岩封阻", GGOSkillType.HumanMachine, GGOSkillEffectKind.Block, myth, 45, 30,
                "人机合一/特殊防守：高迅与潜龙高度同步后触发，潜龙进入熔岩强化状态，在有效区域内封阻对方进攻；成功阻止进攻后允许触发反击。它是独立的防守/封阻技能，不是普通火焰射门。", "原作明确（人机合一/特殊强化技能）；完整判定范围/持续时间/视觉待核实；参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "用户提供游戏设计建议（非官方）：前摇0.5s、持续2.5s、有效半径1.2m、能量45、冷却30s、基础成功率70%、领队同步加成最高+20%；V0.7.4 核验真实 Block 消费链：TryBlockShots 前摇后真实判定封阻（成功挡出射门并给 counterBoostUntil 反击机会/失败记录），独立于射门；若后续逐帧核对发现并非区域封阻，应修改逻辑而非固化推测。");
            s.requiredLeaderId = "gao_xun"; s.controllerId = "gao_xun"; s.duration = 2.5f; s.windup = 0.5f; s.syncCost = 60f; s.comebackOnly = true; s.blockRadius = 1.2f; s.successProbability = 0.7f; s.syncBonusMax = 0.2f; s.tackleRangeBonus = 0.06f; s.tackleSuccessBonus = 0.2f; s.tackleResistance = 0.35f; s.speedMultiplier = 1.1f; s.triggerCondition = "高迅领队 + 潜龙在场 + 人机合一同步率≥60 + 落后/关键阶段"; s.movementEffect = "熔岩封阻领域"; s.parametersAreOfficial = false; list.Add(s);
            s = Skill("vacuum_zero_shot", "真空零点射球", GGOSkillType.HumanMachine, GGOSkillEffectKind.Shot, myth, 40, 18,
                "人机合一超高强度射门：高迅与潜龙高同步、落后/关键阶段时释放，极高球速与力量、门将极难反应。", "原作明确（人机合一/超高强度射门）");
            s.requiredLeaderId = "gao_xun"; s.syncCost = 75f; s.comebackOnly = true; s.speedMultiplier = 1.75f; s.powerMultiplier = 1.6f; s.lift = 0.02f; s.accuracyBonus = 20f; s.keeperReactionPenalty = 0.15f; s.minAttackX = 0.15f; s.maxRange = 2.6f; s.triggerCondition = "高迅领队 + 潜龙持球 + 同步率≥75 + 落后/关键阶段"; s.ballPhysicsEffect = "超高强度直线射门"; list.Add(s);

            // 核能
            s = Skill("omni_intercept", "全方位拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, dynamo, 22, 7,
                "全方向拦截：短时间扩大拦截半径并自动拦截进入范围的传球，提高抢断成功率。", "原作明确（防守/全方向拦截）");
            s.duration = 3.5f; s.interceptRadiusBonus = 0.09f; s.tackleSuccessBonus = 0.15f; s.autoIntercept = true; s.triggerCondition = "核能在场"; s.movementEffect = "全方位拦截姿态"; list.Add(s);
            s = Skill("omni_dribble", "全方位盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, dynamo, 18, 6,
                "多方向控球：全方位盘带，提高控球半径、抗抢断与移动速度。", "原作明确（盘带/多方向控球）");
            s.duration = 2.5f; s.dribbleSpeedMultiplier = 1.1f; s.tackleResistance = 0.2f; s.controlRadiusBonus = 0.03f; s.omnidirectional = true; s.triggerCondition = "核能持球"; s.movementEffect = "全方位多方向控球"; list.Add(s);
            s = Skill("omni_drift_intercept", "全方位漂移拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "chizu_dynamo" }, 22, 7,
                "移动拦截：在移动中保持全方位拦截范围，提高移动速度与抢断成功率。", "原作明确（防守/移动拦截）");
            s.duration = 3.0f; s.interceptRadiusBonus = 0.07f; s.tackleSuccessBonus = 0.1f; s.autoIntercept = true; s.speedMultiplier = 1.2f; s.triggerCondition = "核能在场"; s.movementEffect = "漂移拦截"; list.Add(s);
            s = Skill("omni_pass", "全方位传球", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "chizu_dynamo" }, 18, 5,
                "全方位传球：下一脚传球球速与精度提升，并带轻微弧线。", "原作明确（传球/全方位传球）");
            s.duration = 2.5f; s.passSpeedBonus = 0.2f; s.passAccuracyBonus = 0.25f; s.curveAccel = 0.8f; s.triggerCondition = "核能持球"; s.ballPhysicsEffect = "高速精准弧线传球"; list.Add(s);
            s = Skill("omni_shot", "全方位射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "chizu_dynamo" }, 24, 7,
                "全方位射球：多方向高精度射门，球速与精度提升并带弧线。", "原作明确（射门/全方位射球）");
            s.speedMultiplier = 1.25f; s.powerMultiplier = 1.15f; s.accuracyBonus = 20f; s.curveAccel = 1.0f; s.keeperReactionPenalty = 0.06f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "核能持球且进入前场射程"; list.Add(s);
            s = Skill("omni_dribble_hm", "全方位盘球（人机合一强化版）", GGOSkillType.HumanMachine, GGOSkillEffectKind.Dribble, new[] { "chizu_dynamo" }, 30, 12,
                "人机合一强化全方位盘球：简·奥尼与核能同步时，全方位控球、速度与抗抢断大幅提升。", "原作明确（人机合一强化版）");
            s.requiredLeaderId = "jian_aoni"; s.duration = 3.0f; s.syncCost = 60f; s.dribbleSpeedMultiplier = 1.3f; s.tackleResistance = 0.45f; s.controlRadiusBonus = 0.06f; s.omnidirectional = true; s.triggerCondition = "简·奥尼领队 + 核能持球 + 同步率≥60"; list.Add(s);
            s = Skill("omni_shot_hm", "全方位射球（人机合一强化版）", GGOSkillType.HumanMachine, GGOSkillEffectKind.Shot, new[] { "chizu_dynamo" }, 35, 14,
                "人机合一强化全方位射球：简·奥尼与核能同步时，球速、精度、弧线与门将压制提升。", "原作明确（人机合一强化版）");
            s.requiredLeaderId = "jian_aoni"; s.syncCost = 65f; s.speedMultiplier = 1.45f; s.powerMultiplier = 1.3f; s.accuracyBonus = 25f; s.curveAccel = 1.2f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.6f; s.triggerCondition = "简·奥尼领队 + 核能持球 + 同步率≥65"; list.Add(s);

            // 流星
            s = Skill("gravity_dribble", "引力盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, satellite, 20, 6,
                "特殊运球：球被引力吸附在脚下，控球半径、抗抢断与盘带速度提升。", "原作明确（盘带/特殊运球）");
            s.duration = 2.5f; s.dribbleSpeedMultiplier = 1.15f; s.tackleResistance = 0.25f; s.controlRadiusBonus = 0.05f; s.orbitRadius = 0.05f; s.triggerCondition = "流星持球"; s.movementEffect = "引力吸附盘带"; list.Add(s);
            s = Skill("satellite_dribble", "卫星盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, satellite, 22, 6,
                "环绕式盘带表现：足球绕持球者环绕，极难被抢断。", "原作明确（盘带/环绕式盘带表现）");
            s.duration = 2.5f; s.dribbleSpeedMultiplier = 1.1f; s.tackleResistance = 0.3f; s.orbitRadius = 0.09f; s.triggerCondition = "流星持球"; s.movementEffect = "卫星环绕盘带"; list.Add(s);
            s = Skill("meteor_trajectory", "流星轨迹", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, satellite, 22, 6,
                "特殊移动路线：沿弧线高速冲刺，提高盘带速度与抗抢断。", "原作明确（盘带/特殊移动路线）");
            s.duration = 2.2f; s.dribbleSpeedMultiplier = 1.4f; s.tackleResistance = 0.2f; s.curveAccel = 1.8f; s.triggerCondition = "流星持球"; s.movementEffect = "流星弧线轨迹冲刺"; list.Add(s);
            s = Skill("twin_star_shot", "双子星射球", GGOSkillType.Combo, GGOSkillEffectKind.ComboShot, new[] { "chizu_satellite", "chizu_swift" }, 30, 10,
                "双人配合射门：流星与疾电必须同时在场并靠近球，合力射出高速弧线球。", "原作明确（双人配合射门）");
            s.comboParticipants = new List<string> { "chizu_satellite", "chizu_swift" }; s.comboRange = 0.8f; s.speedMultiplier = 1.5f; s.powerMultiplier = 1.4f; s.accuracyBonus = 15f; s.curveAccel = 1.2f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.15f; s.maxRange = 2.6f; s.triggerCondition = "流星与疾电同时在场、彼此靠近且至少一人持球"; s.ballPhysicsEffect = "双子星高速弧线射门"; list.Add(s);
            s = Skill("gravity_chariot_tackle", "引力战车铲球", GGOSkillType.Combo, GGOSkillEffectKind.ComboTackle, new[] { "chizu_titan", "chizu_satellite" }, 25, 9,
                "铁甲与流星配合的强力铲球：引力吸附并战车冲撞，扩大铲球范围与成功率。", "原作明确（组合技能）");
            s.comboParticipants = new List<string> { "chizu_titan", "chizu_satellite" }; s.comboRange = 0.8f; s.tackleRangeBonus = 0.12f; s.tackleSuccessBonus = 0.35f; s.interceptRadiusBonus = 0.04f; s.knockback = 0.3f; s.triggerCondition = "铁甲与流星同时在场、彼此靠近且靠近球/对方持球者"; s.movementEffect = "引力战车铲球"; list.Add(s);
            s = Skill("gravity_warship_tackle", "引力军舰铲球", GGOSkillType.Combo, GGOSkillEffectKind.ComboTackle, new[] { "chizu_titan", "chizu_satellite" }, 28, 10,
                "铁甲与流星配合的引力军舰铲球：更大范围与更强夺球效果。", "原作明确（组合技能）");
            s.comboParticipants = new List<string> { "chizu_titan", "chizu_satellite" }; s.comboRange = 0.9f; s.tackleRangeBonus = 0.1f; s.tackleSuccessBonus = 0.3f; s.interceptRadiusBonus = 0.05f; s.knockback = 0.2f; s.triggerCondition = "铁甲与流星同时在场、彼此靠近且靠近球/对方持球者"; s.movementEffect = "引力军舰铲球"; list.Add(s);
            s = Skill("gravity_omni_warship_tackle", "引力全方位军舰铲球", GGOSkillType.Combo, GGOSkillEffectKind.ComboTackle, new[] { "chizu_dynamo", "chizu_satellite", "chizu_titan" }, 30, 12,
                "核能、流星、铁甲三人组合：引力全方位军舰铲球，范围夺球并自动拦截。", "原作明确（组合技能）");
            s.comboParticipants = new List<string> { "chizu_dynamo", "chizu_satellite", "chizu_titan" }; s.comboRange = 1.0f; s.tackleRangeBonus = 0.15f; s.tackleSuccessBonus = 0.45f; s.interceptRadiusBonus = 0.12f; s.autoIntercept = true; s.knockback = 0.25f; s.triggerCondition = "核能、流星、铁甲三人同时在场、彼此靠近且靠近球/对方持球者"; s.movementEffect = "引力全方位军舰铲球"; list.Add(s);
            s = Skill("dual_polar_dash", "二极疾走", GGOSkillType.Combo, GGOSkillEffectKind.ComboDribble, new[] { "chizu_satellite", "chizu_swift" }, 22, 8,
                "流星与疾电双人高速突进：两人同时获得极高移动速度与抗抢断。", "原作明确（组合技能）");
            s.comboParticipants = new List<string> { "chizu_satellite", "chizu_swift" }; s.comboRange = 0.8f; s.duration = 2.5f; s.dribbleSpeedMultiplier = 1.45f; s.tackleResistance = 0.3f; s.triggerCondition = "流星与疾电同时在场且彼此靠近"; s.movementEffect = "二极疾走双人高速突进"; list.Add(s);
            s = Skill("titan_meteor_hammer", "铁甲流星锤", GGOSkillType.Combo, GGOSkillEffectKind.ComboShot, new[] { "chizu_titan", "chizu_satellite" }, 35, 35,
                "人机合一/双人组合绝技：流星与铁甲进入同步状态，建立组合动作；流星负责速度与轨迹配合，铁甲负责力量与身体对抗，根据球的位置与对手站位选择攻击路线完成合击。", "原作明确（流星+铁甲人机合一爆发绝技）；最终效果以动画核对为准；参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "用户提供游戏设计建议（非官方）：两人同时在场、人机同步要求85/100、前摇0.6s、动作持续2s、技能范围2.5m、力量倍率1.8、冲击判定强、双方各35能量、冷却35s、失败双方短暂失衡；V0.7.4 核验真实消费链：CheckEligibility 校验双人同步/距离、Activate 进入0.6s前摇并施加硬直、ExecutePending 成功出脚（力量倍率与范围进入 ExecuteShot/ActiveShot，丢球则 skillFail+惩罚）。");
            s.comboParticipants = new List<string> { "chizu_titan", "chizu_satellite" }; s.requiredLeaderIds = new List<string> { "hua_wang", "fei_bao" }; s.controllerId = "hua_wang/fei_bao"; s.comboRange = 2.5f; s.range = 2.5f; s.syncCost = 85f; s.windup = 0.6f; s.duration = 2.0f; s.speedMultiplier = 1.6f; s.powerMultiplier = 1.8f; s.impactStrength = 1.0f; s.failurePenalty = 0.8f; s.accuracyBonus = 15f; s.keeperReactionPenalty = 0.15f; s.knockback = 0.4f; s.minAttackX = 0.15f; s.maxRange = 2.5f; s.triggerCondition = "流星与铁甲同时在场且靠近球；领队为花王或肥宝；对应人机同步率≥85"; s.ballPhysicsEffect = "铁甲流星锤合击射门"; s.parametersAreOfficial = false; list.Add(s);

            // 铁甲
            s = Skill("chariot_tackle", "战车铲球", GGOSkillType.Defense, GGOSkillEffectKind.Defense, titan, 22, 6,
                "强力铲球：扩大铲球范围、提高成功率并撞开球权。", "原作明确（防守/强力铲球）");
            s.duration = 2.5f; s.tackleRangeBonus = 0.08f; s.tackleSuccessBonus = 0.25f; s.knockback = 0.2f; s.triggerCondition = "铁甲在场"; s.movementEffect = "战车铲球"; list.Add(s);
            s = Skill("warship_tackle", "军舰铲球", GGOSkillType.Defense, GGOSkillEffectKind.Defense, titan, 20, 6,
                "特殊防守滑铲：更长铲球距离与更高成功率。", "原作明确（防守/特殊防守）");
            s.duration = 2.5f; s.tackleRangeBonus = 0.1f; s.tackleSuccessBonus = 0.2f; s.knockback = 0.15f; s.triggerCondition = "铁甲在场"; s.movementEffect = "军舰铲球"; list.Add(s);

            // 疾电
            s = Skill("zero_angle_shot", "零角度射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, swift, 28, 7,
                "极限角度射门：在接近底线/零角度位置也能以高精度弧线球攻门。", "原作明确（射门/极限角度射门）");
            s.speedMultiplier = 1.35f; s.powerMultiplier = 1.2f; s.curveAccel = 1.8f; s.lift = 0.08f; s.accuracyBonus = 18f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.55f; s.maxRange = 1.3f; s.minAngle = 0f; s.maxAngle = 25f; s.triggerCondition = "疾电持球且接近底线/小角度射门位置"; s.ballPhysicsEffect = "零角度弧线射门"; list.Add(s);
            s = Skill("extreme_dash", "极速疾走", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, swift, 22, 6,
                "短时间高速移动：极高盘带速度与抗抢断。", "原作明确（盘带/短时间高速移动）");
            s.duration = 2.0f; s.dribbleSpeedMultiplier = 1.55f; s.tackleResistance = 0.2f; s.triggerCondition = "疾电持球"; s.movementEffect = "极速疾走"; list.Add(s);
            s = Skill("gale_feint", "疾风假身", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, swift, 18, 5,
                "假动作突破：短时间闪避抢断并提高盘带速度。", "原作明确（盘带/假动作突破）");
            s.duration = 1.2f; s.dribbleSpeedMultiplier = 1.25f; s.tackleResistance = 0.4f; s.feintInvulnerable = 0.6f; s.triggerCondition = "疾电持球"; s.movementEffect = "疾风假身"; list.Add(s);
            s = Skill("carp_full_spin", "鲤鱼直体全旋", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, swift, 15, 6,
                "特殊身体动作/控球：疾电进入特殊动作姿态，身体沿纵向完成360°连续旋转，旋转过程中维持足球控制，通过改变运动方向摆脱贴身防守，动作结束后快速恢复移动。高速移动时成功率降低，体能不足时失误概率增加，多人包夹不能保证突破；动作必须与足球位置同步。", "原作明确（疾电拥有该绝招）；运动学参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "用户提供游戏设计建议：持续1.2s、旋转360°、前摇0.1s、后摇0.2s、旋转速度360°/s、控球保持率90%、近身防守规避65%、能量15、冷却6s；高速/体能不足/包夹惩罚为工程实现。");
            s.duration = 1.2f; s.windup = 0.1f; s.recovery = 0.2f; s.rotationDegrees = 360f; s.rotationSpeed = 360f; s.controlRetention = 0.9f; s.closeEvasion = 0.65f; s.successRate = 0.9f; s.speedPenalty = 0.25f; s.fatiguePenalty = 0.25f; s.crowdPenalty = 0.08f; s.tackleResistance = 0.5f; s.dribbleSpeedMultiplier = 1.15f; s.triggerCondition = "疾电持球（带球状态）"; s.movementEffect = "鲤鱼直体全旋"; s.parametersAreOfficial = false; list.Add(s);

            // 影眼
            s = Skill("afterimage_save", "残影扑救", GGOSkillType.Keeper, GGOSkillEffectKind.Keeper, shadow, 25, 10,
                "高速反应扑救：短时间提高扑救范围与成功率；使用后出现短暂失明副作用，原作设定需三分钟恢复。", "原作明确（守门/高速反应扑救；副作用三分钟恢复）");
            s.duration = 2.5f; s.saveReachBonus = 0.08f; s.saveSuccessBonus = 0.35f; s.afterimage = true; s.blindRecovery = true; s.recoverySeconds = 180f; s.triggerCondition = "影眼在场（门将）"; s.movementEffect = "残影扑救"; list.Add(s);
            s = Skill("phantom_save", "魅影扑救", GGOSkillType.HumanMachine, GGOSkillEffectKind.Keeper, new[] { "chizu_shadow" }, 35, 16,
                "人机合一扑救：简·奥尼与影眼同步达到阈值时，大幅提高扑救范围与成功率，不触发失明副作用。", "原作明确（人机合一扑救）");
            s.requiredLeaderId = "jian_aoni"; s.duration = 3.0f; s.syncCost = 65f; s.saveReachBonus = 0.12f; s.saveSuccessBonus = 0.5f; s.afterimage = true; s.blindRecovery = false; s.triggerCondition = "简·奥尼领队 + 影眼在场 + 同步率≥65"; s.movementEffect = "魅影扑救"; list.Add(s);
            s = Skill("divine_shield", "神盾", GGOSkillType.Keeper, GGOSkillEffectKind.Keeper, new[] { "chizu_shield" }, 20, 10,
                "特殊扑救/防守反击：战盾由类似海星张开身体的扑救动作发展而来；起跳并展开身体，扩大防守覆盖面积，并通过身体动作改变来球的运行轨迹和力度。三档判定：完美神盾（挡出危险区域）、普通神盾（改变方向落在门前/侧方）、失败神盾（仍进或二次进攻）。与影眼的提前观察/精准扑救不同。", "原作明确（海星张开身体扑救；改变来球轨迹与力度）；参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "用户提供游戏设计建议：起跳0.8m、身体展开150°、覆盖半径1.0m、持续1.1s、前摇0.15s、后摇0.4s、能量20、冷却10s、轨迹改变概率75%；三档判定为工程实现。");
            s.controllerId = "yang_cong"; s.duration = 1.1f; s.windup = 0.15f; s.recovery = 0.4f; s.jumpHeight = 0.8f; s.bodySpreadAngle = 150f; s.coverageRadius = 1.0f; s.trajectoryChangeProbability = 0.75f; s.successProbability = 0.75f; s.confidenceScaling = true; s.syncBonusMax = 0.2f; s.triggerCondition = "对方射门或高速来球进入扑救覆盖范围；战盾在场（门将）"; s.movementEffect = "神盾展开扑救"; s.parametersAreOfficial = false; list.Add(s);
            s = Skill("reverse_pass", "逆转传球", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "chizu_shield" }, 18, 8,
                "战盾的守门员特殊传球：接球后快速改变进攻方向，以更高球速与精度把球送到前场队友脚下，发动反击。", "原作明确（战盾代表技能）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "用户补充资料：逆转传球纳入技能数据库；参数为工程实现（能量18、冷却8s、球速+30%、精度+25%）。");
            s.controllerId = "yang_cong"; s.reversePass = true; s.duration = 0.5f; s.windup = 0.1f; s.recovery = 0.15f; s.passSpeedBonus = 0.3f; s.passAccuracyBonus = 0.25f; s.curveAccel = 0.5f; s.triggerCondition = "战盾持球（门将出球）"; s.ballPhysicsEffect = "高速精准长传反击"; s.parametersAreOfficial = false; list.Add(s);
            // 柏亚斯：眼镜蛇（队长/翼锋）
            s = Skill("cobra_dribble", "眼镜蛇盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "baiyasi_cobra" }, 20, 7,
                "眼镜蛇的特殊路线与动作盘带：以蛇形摆动路线高速突破，提高盘带速度与抗抢断。", "原作明确（眼镜蛇代表技能）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "用户补充资料：眼镜蛇盘球为特殊路线/动作盘带；参数为工程实现（持续2.2s、速度×1.3、抗抢断0.3、蛇形弧线）。");
            s.controllerId = "aimu"; s.duration = 2.2f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.3f; s.tackleResistance = 0.3f; s.curveAccel = 2.2f; s.turnAbility = 80f; s.triggerCondition = "眼镜蛇持球"; s.movementEffect = "蛇形摆动盘带"; s.parametersAreOfficial = false; list.Add(s);
            s = Skill("cobra_shot", "魔蛇射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "baiyasi_cobra" }, 28, 9,
                "眼镜蛇的特殊射门：足球以蛇形弧线运动，球速、力量与门将压制提升。", "原作明确（眼镜蛇代表技能）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "用户补充资料：魔蛇射球为蛇形运动特殊射门；参数为工程实现（速度×1.4、力量×1.3、弧线2.8、抬升0.12、精度+12、门将压制0.12s）。");
            s.controllerId = "aimu"; s.windup = 0.15f; s.recovery = 0.25f; s.speedMultiplier = 1.4f; s.powerMultiplier = 1.3f; s.curveAccel = 2.8f; s.lift = 0.12f; s.accuracyBonus = 12f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "眼镜蛇持球且进入前场射程"; s.ballPhysicsEffect = "蛇形弧线射门"; s.parametersAreOfficial = false; list.Add(s);

            // ===== V0.3 第一批扩展：巴西森巴队（原作第四章 4.1）=====
            s = Skill("super_lobster_lob", "超级龙虾吊射", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "samba_wuji" }, 26, 8,
                "森巴队无极的高抛物线吊射：足球高高越过守门员，追求吊入球门。", "原作明确（无极/超级龙虾吊射）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.1：无极 前锋 9号；超级龙虾吊射为高抛物线越过守门员。");
            s.controllerId = "pending"; s.windup = 0.15f; s.recovery = 0.25f; s.speedMultiplier = 1.15f; s.powerMultiplier = 1.1f; s.lift = 0.55f; s.accuracyBonus = 8f; s.keeperReactionPenalty = 0.05f; s.minAttackX = 0.25f; s.maxRange = 2.4f; s.triggerCondition = "无极持球且进入前场射程"; s.ballPhysicsEffect = "高抛物线吊射"; list.Add(s);
            s = Skill("samba_banana_shot", "森巴香蕉射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "samba_wuji" }, 24, 7,
                "森巴队无极的弧线射门：足球产生明显香蕉弧线，绕过防守与门将。", "原作明确（无极/森巴香蕉射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.1：无极 前锋 9号；森巴香蕉射球为明显弧线射门。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 3.2f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "无极持球且进入前场射程"; s.ballPhysicsEffect = "香蕉弧线射门"; list.Add(s);
            s = Skill("curve_drop_bounce_shot", "曲坠弹地射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "samba_wuji" }, 28, 9,
                "森巴队无极的特殊射门：足球在飞行中改变高度，并通过弹地改变轨迹。", "原作明确（无极/曲坠弹地射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.1：曲坠弹地射球为飞行中改变高度并通过弹地改变轨迹；V0.7.3 实现公式化弹道：飞行中额外下坠 + 首次触地水平衰减 20% + 一次性横向弹地偏折 0.22m/s；具体下坠/弹跳幅度为游戏设计建议，待动画逐帧核对。");
            s.controllerId = "pending"; s.windup = 0.15f; s.recovery = 0.25f; s.speedMultiplier = 1.25f; s.powerMultiplier = 1.2f; s.curveAccel = 1.8f; s.lift = 0.3f; s.accuracyBonus = 8f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.5f; s.triggerCondition = "无极持球且进入前场射程"; s.ballPhysicsEffect = "高抬升+下坠+弧线+弹地轨迹变化（公式化弹道）"; s.dropGravity = 5.5f; s.bounceDamp = 0.2f; s.bounceSideKick = 0.22f; s.bounceVYScale = 0.82f; list.Add(s);
            s = Skill("samba_magic_feet", "森巴魔术脚", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "samba_gangtie" }, 20, 7,
                "森巴队钢铁的高技巧盘带：以魔术般的脚法连续变向摆脱防守。", "原作明确（钢铁/森巴魔术脚）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.1：钢铁 后卫 6号；森巴魔术脚为高技巧盘带。");
            s.controllerId = "pending"; s.duration = 2.2f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.35f; s.tackleResistance = 0.3f; s.curveAccel = 2.0f; s.turnAbility = 85f; s.triggerCondition = "钢铁持球"; s.movementEffect = "高技巧魔术盘带"; list.Add(s);
            s = Skill("polar_rapid_turn", "极地急转", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "samba_gangtie" }, 18, 6,
                "森巴队钢铁的极地急转：高速移动中突然急转改变方向，甩开防守。", "原作明确（钢铁/极地急转）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.1：钢铁 后卫 6号；V0.7.4 实现真实急转：高速带球中向防守空当侧瞬间变向（sharpCutDegrees=120，可绕开贴身），并在 1.8s 盘带持续内转向能力 +95（转向速率×1.95）、速度×1.25、抗抢断 0.25；具体角度/持续为游戏设计建议，待动画核对。");
            s.controllerId = "pending"; s.duration = 1.8f; s.windup = 0.08f; s.recovery = 0.18f; s.dribbleSpeedMultiplier = 1.25f; s.tackleResistance = 0.25f; s.curveAccel = 1.2f; s.turnAbility = 95f; s.triggerCondition = "钢铁持球且高速移动中"; s.movementEffect = "高速急转"; s.sharpCutDegrees = 120f; list.Add(s);
            s = Skill("cross_save", "十字架扑救", GGOSkillType.Keeper, GGOSkillEffectKind.Keeper, new[] { "samba_longjuan" }, 22, 9,
                "森巴队龙卷的守门绝招：以十字架般的展开动作扩大扑救范围。", "原作明确（龙卷/十字架扑救）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.1：龙卷 门将 00号；十字架扑救；只有一只手但为世界级守门员。");
            s.controllerId = "pending"; s.duration = 1.0f; s.windup = 0.1f; s.recovery = 0.3f; s.saveReachBonus = 0.1f; s.saveSuccessBonus = 0.25f; s.afterimage = false; s.blindRecovery = false; s.triggerCondition = "龙卷守门且对方射门在途"; s.movementEffect = "十字架展开扑救"; list.Add(s);

            // ===== V0.3 第一批扩展：英格兰三狮队（原作第四章 4.2）=====
            s = Skill("crescent_long_pass", "弯月长传", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "lions_shihou", "lions_xinyue", "lions_jintang" }, 18, 7,
                "三狮队的弯月弧线长传：以更高球速与精度把球长距离转移到队友跑动路线。", "原作明确（三狮队/弯月长传）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：狮吼/新月/金汤均列有弯月长传；长传弧线为工程实现。");
            s.controllerId = "pending"; s.duration = 0.5f; s.windup = 0.1f; s.recovery = 0.15f; s.passSpeedBonus = 0.35f; s.passAccuracyBonus = 0.2f; s.curveAccel = 1.5f; s.triggerCondition = "持球且处于可长传位置"; s.ballPhysicsEffect = "弯月弧线长传"; list.Add(s);
            s = Skill("inner_crescent_shot", "内弯月射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "lions_shihou" }, 24, 7,
                "三狮队狮吼的内弯月射球：足球以向内弯曲的弧线飞向球门。", "原作明确（狮吼/内弯月射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：狮吼 前锋 9号；内弯月射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 3.0f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "狮吼持球且进入前场射程"; s.ballPhysicsEffect = "内弯月弧线射门"; list.Add(s);
            s = Skill("crescent_intercept", "弯月拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "lions_shihou", "lions_chuanyunjian" }, 16, 6,
                "三狮队的弯月拦截：以弧线跑位与伸腿扩大拦截范围。", "原作明确（三狮队/弯月拦截）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：狮吼/穿云箭列有弯月拦截。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.15f; s.tackleRangeBonus = 0.08f; s.tackleSuccessBonus = 0.2f; s.interceptRadiusBonus = 0.08f; s.autoIntercept = true; s.triggerCondition = "无球防守时"; s.movementEffect = "弯月弧线拦截"; list.Add(s);
            s = Skill("crescent_shot", "弯月射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "lions_shihou", "lions_chengbao" }, 22, 6,
                "三狮队的弯月射球：足球以弯月弧线飞向球门。", "原作明确（三狮队/弯月射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：狮吼/城堡列有弯月射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.2f; s.speedMultiplier = 1.25f; s.powerMultiplier = 1.1f; s.curveAccel = 2.6f; s.lift = 0.08f; s.accuracyBonus = 8f; s.keeperReactionPenalty = 0.08f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "持球且进入前场射程"; s.ballPhysicsEffect = "弯月弧线射门"; list.Add(s);
            s = Skill("full_crescent_sweep", "全弯月扫堂", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "lions_shihou", "lions_chuanyunjian" }, 24, 8,
                "三狮队的全弯月扫堂：以完整弯月扫堂动作进行大范围防守破坏。", "原作明确（三狮队/全弯月扫堂）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：狮吼/穿云箭列有全弯月扫堂；V0.7.4 实现真实防守范围增强：持续1.4s 内抢断范围+0.12m×空间缩放、抢断成功率+0.30、拦截半径+0.10m×缩放、自动抢断频次×1.6、拦截来球概率+0.08、可额外触及/抢断半径0.08m、甩球击退0.2；动作幅度为游戏设计建议，待动画核对。");
            s.controllerId = "pending"; s.duration = 1.4f; s.windup = 0.1f; s.recovery = 0.2f; s.tackleRangeBonus = 0.12f; s.tackleSuccessBonus = 0.3f; s.interceptRadiusBonus = 0.1f; s.autoIntercept = true; s.knockback = 0.2f; s.defenseAutoTackleSeconds = 0.6f; s.defenseInterceptCatchBonus = 0.08f; s.defenseReachMeters = 0.08f; s.triggerCondition = "无球防守时"; s.movementEffect = "全弯月扫堂防守"; list.Add(s);
            s = Skill("half_crescent_pass", "半弯月传球", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "lions_xinyue" }, 16, 6,
                "三狮队新月的半弯月传球：以半弧线轨迹快速把球送到队友脚下。", "原作明确（新月/半弯月传球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：新月 中场 23号；半弯月传球。");
            s.controllerId = "pending"; s.duration = 0.5f; s.windup = 0.08f; s.recovery = 0.12f; s.passSpeedBonus = 0.25f; s.passAccuracyBonus = 0.18f; s.curveAccel = 1.2f; s.triggerCondition = "新月持球"; s.ballPhysicsEffect = "半弯月弧线传球"; list.Add(s);
            s = Skill("crescent_sweep_kick", "弯月扫堂腿", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "lions_chuanyunjian", "lions_chengbao" }, 18, 6,
                "三狮队的弯月扫堂腿：以弯月轨迹扫堂腿动作抢断或拦截。", "原作明确（三狮队/弯月扫堂腿）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：穿云箭/城堡列有弯月扫堂腿；V0.7.4 实现真实防守范围增强：持续1.2s 内抢断范围+0.10m×空间缩放、抢断成功率+0.25、拦截半径+0.06m×缩放、自动抢断频次×1.4、拦截来球概率+0.05、可额外触及/抢断半径0.05m；动作幅度为游戏设计建议，待动画核对。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.18f; s.tackleRangeBonus = 0.1f; s.tackleSuccessBonus = 0.25f; s.interceptRadiusBonus = 0.06f; s.autoIntercept = true; s.defenseAutoTackleSeconds = 0.4f; s.defenseInterceptCatchBonus = 0.05f; s.defenseReachMeters = 0.05f; s.triggerCondition = "无球防守时"; s.movementEffect = "弯月扫堂腿防守"; list.Add(s);
            s = Skill("outer_crescent_shot", "外弯月射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "lions_chengbao" }, 24, 7,
                "三狮队城堡的外弯月射球：足球以向外弯曲的弧线飞向球门。", "原作明确（城堡/外弯月射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：城堡 后卫 7号；外弯月射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 3.0f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "城堡持球且进入前场射程"; s.ballPhysicsEffect = "外弯月弧线射门"; list.Add(s);
            s = Skill("crescent_save", "弯月扑救", GGOSkillType.Keeper, GGOSkillEffectKind.Keeper, new[] { "lions_jintang" }, 20, 8,
                "三狮队金汤的弯月扑救：以弯月形身体展开扩大扑救范围。", "原作明确（金汤/弯月扑救）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.2：金汤 门将 1号；弯月扑救。");
            s.controllerId = "pending"; s.duration = 1.0f; s.windup = 0.1f; s.recovery = 0.3f; s.saveReachBonus = 0.1f; s.saveSuccessBonus = 0.25f; s.afterimage = false; s.blindRecovery = false; s.triggerCondition = "金汤守门且对方射门在途"; s.movementEffect = "弯月展开扑救"; list.Add(s);

            // ===== V0.5 阶段3 第二批：阿根廷探戈队（原作第四章 4.3）=====
            s = Skill("rose_dribble", "玫瑰盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "tango_core" }, 20, 7,
                "探戈队核心的玫瑰盘球：以玫瑰花瓣般的连续变向与旋转动作摆脱防守。", "原作明确（核心/玫瑰盘球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.3：核心 前锋 10号；玫瑰盘球。");
            s.controllerId = "pending"; s.duration = 2.0f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.3f; s.tackleResistance = 0.25f; s.curveAccel = 1.8f; s.turnAbility = 85f; s.triggerCondition = "核心持球"; s.movementEffect = "玫瑰花瓣式旋转盘带"; list.Add(s);
            s = Skill("rose_poison_vine_intercept", "玫瑰毒藤拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "tango_core" }, 18, 6,
                "探戈队核心的玫瑰毒藤拦截：以玫瑰藤蔓般缠绕伸腿扩大拦截范围。", "原作明确（核心/玫瑰毒藤拦截）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.3：核心 前锋 10号；玫瑰毒藤拦截。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.15f; s.tackleRangeBonus = 0.08f; s.tackleSuccessBonus = 0.2f; s.interceptRadiusBonus = 0.08f; s.autoIntercept = true; s.triggerCondition = "无球防守时"; s.movementEffect = "玫瑰毒藤缠绕拦截"; list.Add(s);
            s = Skill("pollen_shot", "花粉射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "tango_core" }, 24, 7,
                "探戈队核心的花粉射球：足球以飘散花粉般的弧线与抬升飞向球门。", "原作明确（核心/花粉射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.3：核心 前锋 10号；花粉射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 2.2f; s.lift = 0.12f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "核心持球且进入前场射程"; s.ballPhysicsEffect = "花粉弧线抬升射门"; list.Add(s);
            s = Skill("poison_vine_intercept", "毒藤拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "tango_jiandao", "tango_shujian", "tango_tengman" }, 16, 6,
                "探戈队的毒藤拦截：以藤蔓般的伸展与缠绕动作抢断或拦截。", "原作明确（探戈队/毒藤拦截）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.3：尖刀/恕剑/藤蔓均列有毒藤拦截。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.15f; s.tackleRangeBonus = 0.06f; s.tackleSuccessBonus = 0.18f; s.interceptRadiusBonus = 0.06f; s.autoIntercept = true; s.triggerCondition = "无球防守时"; s.movementEffect = "毒藤伸展拦截"; list.Add(s);
            s = Skill("poison_vine_pass", "毒藤传球", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "tango_jiandao", "tango_shujian", "tango_tengman" }, 16, 6,
                "探戈队的毒藤传球：以藤蔓般缠绕的弧线把球送到队友跑动路线。", "原作明确（探戈队/毒藤传球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.3：尖刀/恕剑/藤蔓均列有毒藤传球。");
            s.controllerId = "pending"; s.duration = 0.5f; s.windup = 0.08f; s.recovery = 0.12f; s.passSpeedBonus = 0.25f; s.passAccuracyBonus = 0.18f; s.curveAccel = 1.2f; s.triggerCondition = "持球且处于可传球位置"; s.ballPhysicsEffect = "毒藤弧线传球"; list.Add(s);

            // ===== V0.5 阶段3 第二批：日本飞鸟队（原作第四章 4.4）=====
            s = Skill("sky_bird_spread", "天鸟展翅", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "flying_bird_hayabusa" }, 20, 7,
                "飞鸟队隼的天鸟展翅：以展翅般的横向展开与加速动作突破防守。", "原作明确（隼/天鸟展翅）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.4：隼 自由人 10号；天鸟展翅。");
            s.controllerId = "pending"; s.duration = 2.0f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.35f; s.tackleResistance = 0.25f; s.curveAccel = 1.8f; s.turnAbility = 85f; s.triggerCondition = "隼持球"; s.movementEffect = "天鸟展翅式展开突破"; list.Add(s);
            s = Skill("sky_bird_glide", "天鸟滑翔", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "flying_bird_hayabusa" }, 18, 6,
                "飞鸟队隼的天鸟滑翔：以滑翔般的低阻力移动快速穿越中场。", "原作明确（隼/天鸟滑翔）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.4：隼 自由人 10号；天鸟滑翔。");
            s.controllerId = "pending"; s.duration = 1.8f; s.windup = 0.08f; s.recovery = 0.18f; s.dribbleSpeedMultiplier = 1.3f; s.tackleResistance = 0.2f; s.curveAccel = 1.5f; s.turnAbility = 90f; s.triggerCondition = "隼持球"; s.movementEffect = "天鸟滑翔式快速移动"; list.Add(s);
            s = Skill("kendo_combo_wave", "剑道连击波（二刀流）", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "flying_bird_hayabusa" }, 28, 9,
                "飞鸟队隼的剑道连击波（二刀流）：以二刀流剑道动作连续挥击形成特殊射门波。", "原作明确（隼/剑道连击波（二刀流））；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.4：隼 自由人 10号；剑道连击波（二刀流）；V0.7.5 实现为真实二刀流连击：首波高弧线射门（launchVY 4.4m/s、额外重力 2.6m/s²、水平×0.92 形成越顶仍可入框的高抛物线），若门将脱手扑出则 0.18s 后由原射手再打出一波连击（共 2 波）；门将抱住/进球则终止。具体轨迹与动作编排为游戏设计建议，待动画逐帧核对。");
            s.controllerId = "pending"; s.windup = 0.15f; s.recovery = 0.25f; s.speedMultiplier = 1.35f; s.powerMultiplier = 1.2f; s.curveAccel = 1.5f; s.lift = 0.12f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "隼持球且进入前场射程"; s.ballPhysicsEffect = "二刀流连击波：高弧线越顶首波 + 门将脱手后的追身次波"; s.launchVY = 4.4f; s.launchHorizontalScale = 0.92f; s.launchExtraGravity = 2.6f; s.multiHitFollowUps = 1; s.multiHitIntervalSeconds = 0.18f; s.comboSequencer = "kendo_double_wave"; list.Add(s);
            s = Skill("sky_bird_slash", "天鸟斩", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "flying_bird_hayabusa", "flying_bird_yingzhua", "flying_bird_fenghuang", "flying_bird_tianhuo" }, 24, 7,
                "飞鸟队的天鸟斩：以剑道斩击般的弧线射门攻向球门。", "原作明确（飞鸟队/天鸟斩）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.4：隼/鹰爪/凤凰/天火均列有天鸟斩。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 2.0f; s.lift = 0.12f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "持球且进入前场射程"; s.ballPhysicsEffect = "天鸟斩弧线射门"; list.Add(s);

            // ===== V0.5 阶段3 第二批：新加坡多哈哥队（原作第四章 4.5）=====
            s = Skill("lion_claw_intercept", "狮爪拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "doha_dianji" }, 18, 6,
                "多哈哥电极的狮爪拦截：以狮爪般的伸展动作扩大拦截范围。", "原作明确（电极/狮爪拦截）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.5：电极 中场 10号；狮爪拦截。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.15f; s.tackleRangeBonus = 0.08f; s.tackleSuccessBonus = 0.22f; s.interceptRadiusBonus = 0.08f; s.autoIntercept = true; s.triggerCondition = "无球防守时"; s.movementEffect = "狮爪伸展拦截"; list.Add(s);
            s = Skill("fire_lion_header", "火狮头槌", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "doha_qingshi", "doha_hanlei" }, 24, 7,
                "多哈哥青石/汉雷的火狮头槌：以高空头槌动作把球强力顶向球门。", "原作明确（青石/汉雷/火狮头槌）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.5：青石 前锋 5号、汉雷 前锋 4号；火狮头槌。");
            s.controllerId = "pending"; s.windup = 0.15f; s.recovery = 0.25f; s.speedMultiplier = 1.25f; s.powerMultiplier = 1.2f; s.lift = 0.35f; s.accuracyBonus = 8f; s.keeperReactionPenalty = 0.08f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "青石/汉雷持球且进入前场射程"; s.ballPhysicsEffect = "高空头槌射门"; list.Add(s);
            s = Skill("fire_lion_claw_formation", "火狮爪阵", GGOSkillType.Combo, GGOSkillEffectKind.ComboShot, new[] { "doha_dianji", "doha_qingshi", "doha_hanlei" }, 32, 12,
                "多哈哥三人组合绝招：电极、青石、汉雷同时在场并靠近，以火狮爪阵发动高空团队射门。", "原作明确（多哈哥/火狮爪阵，电极/青石/汉雷）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.5：组合技能 火狮爪阵（电极、青石、汉雷）；V0.7.5 实现为真实三人高空连携：三人同时在场上/靠近/能量冷却校验后，首波为高空弧线球（launchVY 4.5m/s、额外重力 3.0m/s²、水平×0.90），若门将脱手则 0.20s 后原射手在门前再补一波（共 2 波）；成功抱住/进球终止。具体弧线与跑位编排为游戏设计建议，待动画逐帧核对。");
            s.controllerId = "pending"; s.comboParticipants = new List<string> { "doha_dianji", "doha_qingshi", "doha_hanlei" }; s.comboRange = 1.0f; s.windup = 0.15f; s.recovery = 0.25f; s.speedMultiplier = 1.45f; s.powerMultiplier = 1.35f; s.accuracyBonus = 14f; s.curveAccel = 1.5f; s.lift = 0.2f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.15f; s.maxRange = 2.6f; s.triggerCondition = "电极/青石/汉雷同时在场、彼此靠近且至少一人持球"; s.ballPhysicsEffect = "火狮爪阵：三人高空弧线首波 + 脱手后的门前补射波"; s.launchVY = 4.5f; s.launchHorizontalScale = 0.90f; s.launchExtraGravity = 3.0f; s.multiHitFollowUps = 1; s.multiHitIntervalSeconds = 0.20f; s.comboSequencer = "fire_lion_high_arc"; list.Add(s);

            // ===== V0.5 阶段3 第二批：浅三亚修罗门队（原作第四章 4.6）=====
            s = Skill("copy_technique", "复制术", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "shura_fuke" }, 22, 9,
                "修罗门复刻的复制术：观察并模仿对手技术动作。", "原作明确（复刻/复制术）；V0.7.5 实现为真实学习/复刻机制：发动时观察 1.8m×场地缩放范围内对手最近真实释放的射门或盘带招式并记录（12s 有效、仅 1 次复刻、模仿威力 80%、复刻后 5s 冷却）；保留自身盘带强化。仅能复制本场已实际出现的招式；具体距离/时长/威力为游戏设计建议，待原动画核对。", GGOSkillStatus.Implemented, "设定文档 §4.6：复刻 前锋；复制术；V0.7.5 观察学习/一次复刻（非官方数值）。");
            s.controllerId = "pending"; s.duration = 2.0f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.25f; s.tackleResistance = 0.25f; s.curveAccel = 1.5f; s.turnAbility = 85f; s.learnsOpponentSkill = true; s.learnRadiusMeters = 1.8f; s.learnedSkillSeconds = 12f; s.learnedSkillPower = 0.8f; s.learnedSkillCooldownSeconds = 5f; s.triggerCondition = "复刻持球（观察范围内对手刚释放进攻招式后可复刻一次）"; s.movementEffect = "技术模仿盘带 + 观察学习对手招式"; list.Add(s);
            s = Skill("ghost_dribble", "幽灵盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "shura_fuke" }, 20, 7,
                "修罗门复刻的幽灵盘球：以幽灵般飘忽的连续变向摆脱防守。", "原作明确（复刻/幽灵盘球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：复刻 前锋；幽灵盘球。");
            s.controllerId = "pending"; s.duration = 2.2f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.35f; s.tackleResistance = 0.3f; s.curveAccel = 2.2f; s.turnAbility = 85f; s.triggerCondition = "复刻持球"; s.movementEffect = "幽灵飘忽盘带"; list.Add(s);
            s = Skill("ghost_flame_shot", "幽灵火焰射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "shura_fuke" }, 28, 9,
                "修罗门复刻的幽灵火焰射球：以幽灵火焰般的高速弧线射门攻向球门。", "原作明确（复刻/幽灵火焰射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：复刻 前锋；幽灵火焰射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.4f; s.powerMultiplier = 1.3f; s.curveAccel = 1.8f; s.lift = 0.12f; s.accuracyBonus = 12f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "复刻持球且进入前场射程"; s.ballPhysicsEffect = "幽灵火焰高速弧线射门"; list.Add(s);
            s = Skill("ghost_shot", "幽灵射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "shura_fuke" }, 24, 7,
                "修罗门复刻的幽灵射球：以幽灵般难以预判的弧线射门攻向球门。", "原作明确（复刻/幽灵射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：复刻 前锋；幽灵射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 2.0f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "复刻持球且进入前场射程"; s.ballPhysicsEffect = "幽灵弧线射门"; list.Add(s);
            s = Skill("dark_gravity_dribble", "黑暗引力盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "shura_clone_satellite" }, 20, 7,
                "克隆流星的黑暗引力盘球：以引力般的旋转与变向摆脱防守。", "原作明确（克隆流星/黑暗引力盘球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：克隆流星 翼锋；黑暗引力盘球。");
            s.controllerId = "pending"; s.duration = 2.2f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.3f; s.tackleResistance = 0.3f; s.curveAccel = 2.2f; s.turnAbility = 85f; s.triggerCondition = "克隆流星持球"; s.movementEffect = "黑暗引力旋转盘带"; list.Add(s);
            s = Skill("dark_omni_intercept", "黑暗全方位拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "shura_clone_dynamo" }, 18, 6,
                "克隆核能的黑暗全方位拦截：以全方位伸展扩大拦截范围。", "原作明确（克隆核能/黑暗全方位拦截）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：克隆核能 中场；黑暗全方位拦截。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.15f; s.tackleRangeBonus = 0.08f; s.tackleSuccessBonus = 0.22f; s.interceptRadiusBonus = 0.08f; s.autoIntercept = true; s.triggerCondition = "无球防守时"; s.movementEffect = "黑暗全方位伸展拦截"; list.Add(s);
            s = Skill("dark_chariot_tackle", "黑暗战车铲球", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "shura_clone_titan" }, 20, 7,
                "克隆铁甲的黑暗战车铲球：以战车冲撞般的强力铲球夺回球权。", "原作明确（克隆铁甲/黑暗战车铲球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：克隆铁甲 后卫；黑暗战车铲球。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.1f; s.recovery = 0.2f; s.tackleRangeBonus = 0.1f; s.tackleSuccessBonus = 0.28f; s.interceptRadiusBonus = 0.06f; s.autoIntercept = true; s.knockback = 0.2f; s.triggerCondition = "无球防守时"; s.movementEffect = "黑暗战车冲撞铲球"; list.Add(s);
            s = Skill("dark_zero_angle_shot", "黑暗零角度射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "shura_clone_swift" }, 26, 8,
                "克隆疾电的黑暗零角度射球：在极小角度以弧线射门攻向球门。", "原作明确（克隆疾电/黑暗零角度射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：克隆疾电 自由人；黑暗零角度射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 2.0f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.05f; s.maxRange = 2.4f; s.triggerCondition = "克隆疾电持球且进入前场射程"; s.ballPhysicsEffect = "黑暗零角度弧线射门"; list.Add(s);
            s = Skill("dark_afterimage_save", "黑暗残影扑救", GGOSkillType.Keeper, GGOSkillEffectKind.Keeper, new[] { "shura_clone_shadow" }, 22, 9,
                "克隆影眼的黑暗残影扑救：以残影般的快速移动扩大扑救范围。", "原作明确（克隆影眼/黑暗残影扑救）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：克隆影眼 门将；黑暗残影扑救。");
            s.controllerId = "pending"; s.duration = 1.0f; s.windup = 0.1f; s.recovery = 0.3f; s.saveReachBonus = 0.1f; s.saveSuccessBonus = 0.25f; s.afterimage = true; s.blindRecovery = false; s.triggerCondition = "克隆影眼守门且对方射门在途"; s.movementEffect = "黑暗残影快速扑救"; list.Add(s);
            s = Skill("dark_shield", "黑暗神盾", GGOSkillType.Keeper, GGOSkillEffectKind.Keeper, new[] { "shura_clone_shield" }, 22, 10,
                "克隆战盾的黑暗神盾：展开黑暗盾面改变来球轨迹；与赤足战盾共享同一可复用神盾判定机制。", "原作明确（克隆战盾/黑暗神盾）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §4.6：克隆战盾 门将；黑暗神盾。");
            s.controllerId = "pending"; s.duration = 1.1f; s.windup = 0.15f; s.recovery = 0.4f; s.jumpHeight = 0.8f; s.bodySpreadAngle = 150f; s.coverageRadius = 1.0f; s.trajectoryChangeProbability = 0.75f; s.successProbability = 0.75f; s.confidenceScaling = false; s.afterimage = false; s.blindRecovery = false; s.triggerCondition = "克隆战盾守门且对方射门/高速来球"; s.movementEffect = "黑暗神盾展开"; list.Add(s);

            // ===== V0.5 阶段3 第一部扩展：一清队（原作第三章 3.2）=====
            s = Skill("vortex_shot", "异漩涡射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "yiqing_leiting", "yiqing_tianwang", "yiqing_xuanfeng", "yiqing_xunlei" }, 26, 8,
                "一清队的异漩涡射球：以异漩涡般的强烈弧线射门攻向球门。", "原作明确（一清队/异漩涡射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.2：雷霆/天网/旋风/迅雷均列有异漩涡射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.35f; s.powerMultiplier = 1.2f; s.curveAccel = 2.4f; s.lift = 0.12f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "持球且进入前场射程"; s.ballPhysicsEffect = "异漩涡强弧线射门"; list.Add(s);
            s = Skill("vortex_pass", "异漩涡传球", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "yiqing_leiting", "yiqing_tianwang", "yiqing_xuanfeng", "yiqing_xunlei" }, 18, 6,
                "一清队的异漩涡传球：以异漩涡般的弧线把球送到队友跑动路线，适合长传团队配合。", "原作明确（一清队/异漩涡传球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.2：雷霆/天网/旋风/迅雷均列有异漩涡传球。");
            s.controllerId = "pending"; s.duration = 0.5f; s.windup = 0.08f; s.recovery = 0.12f; s.passSpeedBonus = 0.25f; s.passAccuracyBonus = 0.18f; s.curveAccel = 1.8f; s.triggerCondition = "持球且处于可传球位置"; s.ballPhysicsEffect = "异漩涡弧线传球"; list.Add(s);

            // ===== V0.5 阶段3 第一部扩展：魔法幻影闪闪队（原作第三章 3.5）=====
            s = Skill("starlight_shot", "闪星射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "phantom_huoshi", "phantom_huohua" }, 24, 7,
                "魔法幻影闪闪队火石/火花的闪星射球：以闪星般闪烁的弧线射门攻向球门。", "原作明确（火石/火花/闪星射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.5：火石 翼锋 6号、火花 翼锋 9号；闪星射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 2.0f; s.lift = 0.12f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "火石/火花持球且进入前场射程"; s.ballPhysicsEffect = "闪星弧线射门"; list.Add(s);

            // ===== V0.5 阶段3 第一部扩展：飞轮队（原作第三章 3.6）=====
            s = Skill("wheel_copy_technique", "复刻术", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "wheel_fuke" }, 22, 9,
                "飞轮队复刻的复刻术：观察对手技术动作并尝试模仿。", "原作明确（飞轮队/复刻/复刻术）；V0.7.5 实现为真实学习/复刻机制：发动时观察 1.8m×场地缩放范围内对手最近真实释放的射门或盘带招式并记录（12s 有效、仅 1 次复刻、模仿威力 80%、复刻后 5s 冷却）；保留自身盘带强化。仅能复制本场已实际出现的招式；具体距离/时长/威力为游戏设计建议，待原动画核对。", GGOSkillStatus.Implemented, "设定文档 §3.6：复刻 前锋 10号；复刻术（观察/学习/复制对手技术）；V0.7.5 观察学习/一次复刻（非官方数值）。");
            s.controllerId = "pending"; s.duration = 2.0f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.25f; s.tackleResistance = 0.25f; s.curveAccel = 1.5f; s.turnAbility = 85f; s.learnsOpponentSkill = true; s.learnRadiusMeters = 1.8f; s.learnedSkillSeconds = 12f; s.learnedSkillPower = 0.8f; s.learnedSkillCooldownSeconds = 5f; s.triggerCondition = "飞轮复刻持球（观察范围内对手刚释放进攻招式后可复刻一次）"; s.movementEffect = "技术模仿盘带 + 观察学习对手招式"; list.Add(s);

            // ===== V0.5 阶段3 第一部扩展：军狼队（原作第三章 3.7）=====
            s = Skill("sniper_shot", "狙击射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "wolf_zhongpao" }, 26, 8,
                "军狼队重炮的狙击射球：强力远射，足球高速直线运动。", "原作明确（重炮/狙击射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.7：重炮 自由人 10号；狙击射球（强力远射、高速直线）。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.4f; s.powerMultiplier = 1.25f; s.curveAccel = 0.4f; s.lift = 0.06f; s.accuracyBonus = 12f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.15f; s.maxRange = 3.2f; s.triggerCondition = "重炮持球且进入远射射程"; s.ballPhysicsEffect = "狙击高速直线远射"; list.Add(s);
            s = Skill("sniper_pass", "狙击传球", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "wolf_zhongpao", "wolf_siling", "wolf_daodan", "wolf_yulei" }, 18, 6,
                "军狼队的狙击传球：以精准直线长传把球送到队友跑动路线。", "原作明确（军狼队/狙击传球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.7：重炮/司令/导弹/鱼雷均列有狙击传球。");
            s.controllerId = "pending"; s.duration = 0.5f; s.windup = 0.08f; s.recovery = 0.12f; s.passSpeedBonus = 0.3f; s.passAccuracyBonus = 0.2f; s.curveAccel = 0.4f; s.triggerCondition = "持球且处于可传球位置"; s.ballPhysicsEffect = "狙击精准直线长传"; list.Add(s);
            s = Skill("sniper_trajectory", "狙击轨迹", GGOSkillType.Pass, GGOSkillEffectKind.Pass, new[] { "wolf_siling" }, 20, 7,
                "军狼队司令的狙击轨迹：判断最佳射门角度并为队友提供进攻路线。", "原作明确（司令/狙击轨迹）；V0.7.4 实现为真实路线辅助：释放后为队友标记进攻路线并 3.0s 内提高队友射门精度 +16（进入 ExecuteShot 误差项，带 sniperTrajectory/sniperAssist 事件）；具体加成与时长是游戏设计建议，待动画核对。", GGOSkillStatus.Implemented, "设定文档 §3.7：司令 中场 9号；狙击轨迹（判断最佳射门角度、为队友提供进攻路线、狙击轨迹辅助）；V0.7.4 路线辅助/精度加成（非官方参数）。");
            s.controllerId = "pending"; s.duration = 0.5f; s.windup = 0.08f; s.recovery = 0.12f; s.passSpeedBonus = 0.2f; s.passAccuracyBonus = 0.3f; s.curveAccel = 0.3f; s.sniperTrajectory = true; s.sniperAccuracyBonus = 16f; s.sniperRouteSeconds = 3.0f; s.triggerCondition = "司令持球且处于可传球位置"; s.ballPhysicsEffect = "狙击轨迹：精准传球 + 队友最佳射门角度/路线辅助"; list.Add(s);
            s = Skill("missile_shot", "导弹射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "wolf_daodan" }, 26, 8,
                "军狼队导弹的导弹射球：以凌空进攻方式射出强力高速球。", "原作明确（导弹/导弹射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.7：导弹 自由人 8号；导弹射球（特殊射门、配合凌空进攻）。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.35f; s.powerMultiplier = 1.3f; s.curveAccel = 0.8f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.15f; s.maxRange = 3.0f; s.triggerCondition = "导弹持球且进入远射射程"; s.ballPhysicsEffect = "导弹凌空强力射门"; list.Add(s);
            s = Skill("torpedo_shot", "鱼雷射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "wolf_yulei" }, 24, 7,
                "军狼队鱼雷的鱼雷射球：射门方向变化、绕开防守的弧线射门。", "原作明确（鱼雷/鱼雷射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.7：鱼雷 自由人 5号；鱼雷射球（射门方向变化、绕开防守）。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 2.0f; s.lift = 0.08f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.15f; s.maxRange = 2.8f; s.triggerCondition = "鱼雷持球且进入远射射程"; s.ballPhysicsEffect = "鱼雷变向弧线射门"; list.Add(s);

            // ===== V0.5 阶段3 第一部扩展：大黄蜂队（原作第三章 3.3）=====
            s = Skill("swarm_shadow_shot", "蜂群迭影射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "hornet_chongfeng", "hornet_lengfeng", "hornet_pofeng" }, 24, 7,
                "大黄蜂队的蜂群迭影射球：以蜂群般连续冲击与迭影弧线射门攻向球门。", "原作明确（大黄蜂队/蜂群迭影射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.3：冲锋/冷锋/破锋均列有蜂群迭影射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.35f; s.powerMultiplier = 1.2f; s.curveAccel = 1.8f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "冲锋/冷锋/破锋持球且进入前场射程"; s.ballPhysicsEffect = "蜂群迭影弧线射门"; list.Add(s);
            s = Skill("swarm_triple_shadow_shot", "三人蜂群迭影射球", GGOSkillType.Combo, GGOSkillEffectKind.ComboShot, new[] { "hornet_chongfeng", "hornet_lengfeng", "hornet_pofeng" }, 32, 12,
                "大黄蜂队三人组合绝招：冲锋、冷锋、破锋同时在场并靠近，以连续跑位、多点传球与高速射门完成蜂群迭影终结。", "原作明确（大黄蜂队/三人蜂群迭影射球，冲锋/冷锋/破锋）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.3：三人蜂群迭影射球；V0.7.5 实现为真实三人高速连携：三人同时在场上/靠近/能量冷却校验后，首波高速低弧射门（speed×1.6、水平×0.95、launchVY 0.9），若门将脱手则 0.14s 间隔连续再打两波（共 3 波，逐波速度略衰减），构成连续射门压迫；抱住/进球则终止。具体跑位与传球编排为游戏设计建议，待动画逐帧核对。");
            s.controllerId = "pending"; s.comboParticipants = new List<string> { "hornet_chongfeng", "hornet_lengfeng", "hornet_pofeng" }; s.comboRange = 1.0f; s.windup = 0.15f; s.recovery = 0.25f; s.speedMultiplier = 1.5f; s.powerMultiplier = 1.35f; s.accuracyBonus = 14f; s.curveAccel = 2.0f; s.lift = 0.12f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.15f; s.maxRange = 2.6f; s.triggerCondition = "冲锋/冷锋/破锋同时在场、彼此靠近且至少一人持球"; s.ballPhysicsEffect = "三人蜂群迭影：高速首波 + 0.14s 间隔的两波迭影连射"; s.launchVY = 0.9f; s.launchHorizontalScale = 0.95f; s.launchExtraGravity = 2.5f; s.multiHitFollowUps = 2; s.multiHitIntervalSeconds = 0.14f; s.comboSequencer = "hornet_swarm_relay"; list.Add(s);
            s = Skill("hornet_sting", "黄蜂尾上针", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "hornet_cizhen" }, 18, 6,
                "大黄蜂队刺针的黄蜂尾上针：以黄蜂尾针般的快速伸腿抢断或拦截。", "原作明确（刺针/黄蜂尾上针）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.3：刺针 后卫 5号；黄蜂尾上针。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.15f; s.tackleRangeBonus = 0.08f; s.tackleSuccessBonus = 0.22f; s.interceptRadiusBonus = 0.08f; s.autoIntercept = true; s.triggerCondition = "无球防守时"; s.movementEffect = "黄蜂尾针快速伸腿拦截"; list.Add(s);

            // ===== V0.5 阶段3 第一部扩展：恶魔之名队（原作第三章 3.8）=====
            s = Skill("demon_dragon_shot", "鬼龙卷射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "demon_heidi" }, 28, 9,
                "恶魔之名黑帝的鬼龙卷射球：以鬼龙卷般的强力旋转弧线射门攻向球门。", "原作明确（黑帝/鬼龙卷射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：黑帝 中锋 0号；鬼龙卷射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.4f; s.powerMultiplier = 1.3f; s.curveAccel = 2.2f; s.lift = 0.12f; s.accuracyBonus = 12f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.6f; s.triggerCondition = "黑帝持球且进入前场射程"; s.ballPhysicsEffect = "鬼龙卷强力弧线射门"; list.Add(s);
            s = Skill("demon_dragon_dribble", "鬼龙卷盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "demon_heidi" }, 22, 8,
                "恶魔之名黑帝的鬼龙卷盘球：以鬼龙卷般的旋转盘带摆脱防守。", "原作明确（黑帝/鬼龙卷盘球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：黑帝 中锋 0号；鬼龙卷盘球。");
            s.controllerId = "pending"; s.duration = 2.2f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.35f; s.tackleResistance = 0.3f; s.curveAccel = 2.2f; s.turnAbility = 85f; s.triggerCondition = "黑帝持球"; s.movementEffect = "鬼龙卷旋转盘带"; list.Add(s);
            s = Skill("demon_eye_shot", "魔眼射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "demon_heidi" }, 26, 8,
                "恶魔之名黑帝的魔眼射球：以魔眼般难以预判的弧线射门攻向球门。", "原作明确（黑帝/魔眼射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：黑帝 中锋 0号；魔眼射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.35f; s.powerMultiplier = 1.2f; s.curveAccel = 2.0f; s.lift = 0.1f; s.accuracyBonus = 12f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.6f; s.triggerCondition = "黑帝持球且进入前场射程"; s.ballPhysicsEffect = "魔眼难预判弧线射门"; list.Add(s);
            s = Skill("demon_flame_shot", "鬼龙火焰射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "demon_heidi" }, 30, 10,
                "恶魔之名黑帝的鬼龙火焰射球：以鬼龙火焰般的高速强力射门攻向球门。", "原作明确（黑帝/鬼龙火焰射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：黑帝 中锋 0号；鬼龙火焰射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.45f; s.powerMultiplier = 1.35f; s.curveAccel = 1.8f; s.lift = 0.12f; s.accuracyBonus = 12f; s.keeperReactionPenalty = 0.12f; s.minAttackX = 0.2f; s.maxRange = 2.6f; s.triggerCondition = "黑帝持球且进入前场射程"; s.ballPhysicsEffect = "鬼龙火焰高速强力射门"; list.Add(s);
            s = Skill("demon_arc_shot", "鬼弧射球", GGOSkillType.Shot, GGOSkillEffectKind.Shot, new[] { "demon_jianmie" }, 24, 7,
                "恶魔之名歼灭的鬼弧射球：以鬼魅般的强烈弧线射门攻向球门。", "原作明确（歼灭/鬼弧射球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：歼灭 后腰 66号；鬼弧射球。");
            s.controllerId = "pending"; s.windup = 0.12f; s.recovery = 0.22f; s.speedMultiplier = 1.3f; s.powerMultiplier = 1.15f; s.curveAccel = 2.4f; s.lift = 0.1f; s.accuracyBonus = 10f; s.keeperReactionPenalty = 0.1f; s.minAttackX = 0.2f; s.maxRange = 2.4f; s.triggerCondition = "歼灭持球且进入前场射程"; s.ballPhysicsEffect = "鬼弧强弧线射门"; list.Add(s);
            s = Skill("demon_stealth_intercept", "鬼潜拦截", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "demon_jianmie" }, 18, 6,
                "恶魔之名歼灭的鬼潜拦截：以鬼魅潜行般的突然伸腿扩大拦截范围。", "原作明确（歼灭/鬼潜拦截）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：歼灭 后腰 66号；鬼潜拦截。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.08f; s.recovery = 0.15f; s.tackleRangeBonus = 0.08f; s.tackleSuccessBonus = 0.22f; s.interceptRadiusBonus = 0.08f; s.autoIntercept = true; s.triggerCondition = "无球防守时"; s.movementEffect = "鬼潜突然伸腿拦截"; list.Add(s);
            s = Skill("demon_shadow_dribble", "鬼影盘球", GGOSkillType.Dribble, GGOSkillEffectKind.Dribble, new[] { "demon_baopo" }, 20, 7,
                "恶魔之名爆破的鬼影盘球：以鬼影般飘忽的连续变向摆脱防守。", "原作明确（爆破/鬼影盘球）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：爆破 翼锋 13号；鬼影盘球。");
            s.controllerId = "pending"; s.duration = 2.2f; s.windup = 0.1f; s.recovery = 0.2f; s.dribbleSpeedMultiplier = 1.35f; s.tackleResistance = 0.3f; s.curveAccel = 2.2f; s.turnAbility = 85f; s.triggerCondition = "爆破持球"; s.movementEffect = "鬼影飘忽盘带"; list.Add(s);
            s = Skill("demon_scythe_kick", "鬼影镰刀脚", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "demon_pohuai" }, 20, 7,
                "恶魔之名破坏的鬼影镰刀脚：以镰刀般的快速强硬伸腿抢断或拦截。", "原作明确（破坏/鬼影镰刀脚）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：破坏 后卫 29号；鬼影镰刀脚。");
            s.controllerId = "pending"; s.duration = 1.2f; s.windup = 0.1f; s.recovery = 0.2f; s.tackleRangeBonus = 0.1f; s.tackleSuccessBonus = 0.28f; s.interceptRadiusBonus = 0.06f; s.autoIntercept = true; s.knockback = 0.2f; s.triggerCondition = "无球防守时"; s.movementEffect = "鬼影镰刀脚快速强硬拦截"; list.Add(s);
            s = Skill("demon_double_scythe_kick", "二段鬼影镰刀脚", GGOSkillType.Defense, GGOSkillEffectKind.Defense, new[] { "demon_pohuai" }, 26, 9,
                "恶魔之名破坏的二段鬼影镰刀脚：以两段镰刀般的连续伸腿进行更强力拦截。", "原作明确（破坏/二段鬼影镰刀脚）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：破坏 后卫 29号；二段鬼影镰刀脚。");
            s.controllerId = "pending"; s.duration = 1.4f; s.windup = 0.12f; s.recovery = 0.22f; s.tackleRangeBonus = 0.14f; s.tackleSuccessBonus = 0.34f; s.interceptRadiusBonus = 0.08f; s.autoIntercept = true; s.knockback = 0.25f; s.triggerCondition = "无球防守时"; s.movementEffect = "二段鬼影镰刀连续拦截"; list.Add(s);
            s = Skill("demon_destruction_impact", "破灭冲击", GGOSkillType.Keeper, GGOSkillEffectKind.Keeper, new[] { "demon_gaishitaibao" }, 24, 10,
                "恶魔之名盖世太保的破灭冲击：以强力门将扑救冲击来球，扩大扑救范围与成功率。", "原作明确（盖世太保/破灭冲击）；效果参数为游戏设计建议非官方", GGOSkillStatus.Implemented, "设定文档 §3.8：盖世太保 门将 1号；破灭冲击。");
            s.controllerId = "pending"; s.duration = 1.0f; s.windup = 0.1f; s.recovery = 0.3f; s.saveReachBonus = 0.12f; s.saveSuccessBonus = 0.28f; s.afterimage = false; s.blindRecovery = false; s.triggerCondition = "盖世太保守门且对方射门在途"; s.movementEffect = "破灭冲击强力扑救"; list.Add(s);
            return list;
        }

        public static List<GGOLeaderDef> Leaders()
        {
            var list = new List<GGOLeaderDef>();
            list.Add(new GGOLeaderDef { leaderId = "gao_xun", displayName = "高迅", title = "赤足队主领队", style = "强攻 · 临场奇招 · 逆境反击", colorHex = "#FF6A2B",
                description = "强攻、临场奇招、逆境反击；与潜龙存在特殊配合关系，高迅的战术判断、情绪与斗志会影响潜龙表现。",
                shotBias = 0.15f, riskBias = 0.1f, comebackBias = 0.25f, syncGain = 0.25f,
                compatiblePlayerIds = new List<string> { "chizu_myth" }, humanMachineSkillIds = new List<string> { "lava_block", "vacuum_zero_shot" } });
            list.Add(new GGOLeaderDef { leaderId = "jian_aoni", displayName = "简·奥尼", title = "防守与稳定指挥", style = "防守 · 稳定 · 冷静判断", colorHex = "#2FD4E0",
                description = "防守、稳定、冷静判断；同时是核能与影眼的控制者，与影眼可触发魅影扑救，与核能可触发人机合一强化版。",
                defenseBias = 0.15f, passBias = 0.1f, pressBias = -0.05f, discipline = 0.2f, syncGain = 0.15f,
                compatiblePlayerIds = new List<string> { "chizu_dynamo", "chizu_shadow" }, humanMachineSkillIds = new List<string> { "omni_dribble_hm", "omni_shot_hm", "phantom_save" } });
            list.Add(new GGOLeaderDef { leaderId = "hua_wang", displayName = "花王", title = "高速进攻领队", style = "高速进攻 · 冒险 · 机会主义", colorHex = "#FF4FA3",
                description = "高速进攻、冒险、机会主义；流星的控制器，与肥宝/铁甲共同参与铁甲流星锤的人机合一配合关系。",
                speedBias = 0.15f, dribbleBias = 0.2f, riskBias = 0.2f, shotBias = 0.05f, syncGain = 0.15f,
                compatiblePlayerIds = new List<string> { "chizu_satellite" }, humanMachineSkillIds = new List<string> { "titan_meteor_hammer" } });
            list.Add(new GGOLeaderDef { leaderId = "fei_bao", displayName = "肥宝", title = "后防部署领队", style = "稳健 · 负责 · 后防部署", colorHex = "#7FF0B4",
                description = "稳健、负责、后防部署；铁甲的控制器，与花王/流星共同参与铁甲流星锤的人机合一配合关系。",
                defenseBias = 0.2f, pressBias = 0.1f, riskBias = -0.1f, discipline = 0.15f, syncGain = 0.15f,
                compatiblePlayerIds = new List<string> { "chizu_titan" }, humanMachineSkillIds = new List<string> { "titan_meteor_hammer" } });
            list.Add(new GGOLeaderDef { leaderId = "mao_mao", displayName = "猫猫", title = "球队管理与指挥", style = "组织 · 支援 · 能源管理", colorHex = "#FFD166",
                description = "后期参与球队管理与指挥；疾电的控制者，擅长组织支援与能源效率管理（文档未列出猫猫+疾电的人机合一绝招，不擅自新增）。",
                passBias = 0.1f, speedBias = 0.05f, riskBias = 0.05f, syncGain = 0.15f,
                compatiblePlayerIds = new List<string> { "chizu_swift" }, humanMachineSkillIds = new List<string>() });
            list.Add(new GGOLeaderDef { leaderId = "yang_cong", displayName = "杨聪", title = "战盾控制者 · 信心型领队", style = "信心 · 稳定 · 门将培养", colorHex = "#7FD8FF",
                description = "战盾的控制者。早期战盾容易因为杨聪缺乏自信而犹豫，经过奥尼与影眼训练后逐渐成长为具备国家级实力的门将。杨聪信心越高，战盾的判断稳定性与神盾成功率越高。",
                defenseBias = 0.1f, passBias = 0.05f, discipline = 0.1f, syncGain = 0.15f, confidenceMechanic = true, confidenceBase = 50f, confidenceGain = 1f, confidenceMax = 100f,
                confidenceNote = "领队信心：战盾扑救/神盾成功时提升，失球或神盾失败时下降；影响战盾判断稳定性、普通扑救与神盾成功率。",
                compatiblePlayerIds = new List<string> { "chizu_shield" }, humanMachineSkillIds = new List<string>() });
            return list;
        }

        static GGOFormationSlot Slot(string key, string label, string role, float x, float z, string duty, string side) =>
            new GGOFormationSlot { key = key, label = label, role = role, x = x, z = z, duty = duty, side = side };

        public static List<GGOFormationDef> Formations()
        {
            var list = new List<GGOFormationDef>();
            list.Add(new GGOFormationDef { formationId = "chizu_diamond", teamId = "chizu", category = "balanced", sourceStatus = "原作明确（赤足队阵型）；槽位为工程实现", displayName = "赤足·菱形", shape = "1-2-1", style = "balanced",
                description = "赤足队经典菱形：铁甲坐镇后防，核能中场枢纽，流星边路，潜龙中锋；攻守平衡、便于三角配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("CB", "中后卫", "CB", 0.24f, 0f, "defend", "C"),
                    Slot("DMF", "后腰", "DMF", 0.44f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.60f, -0.42f, "support", "L"),
                    Slot("CF", "中锋", "CF", 0.72f, 0.12f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "chizu_wings", teamId = "chizu", category = "attacking", sourceStatus = "原作明确（赤足队阵型）；槽位为工程实现", displayName = "赤足·双翼", shape = "1-1-2", style = "attacking",
                description = "赤足队强攻展开：核能拖后组织，流星与潜龙分居两翼/肋部，强调边路与快速反击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("CB", "中后卫", "CB", 0.22f, 0f, "defend", "C"),
                    Slot("DMF", "后腰", "DMF", 0.42f, 0f, "anchor", "C"),
                    Slot("WF", "左翼", "WF", 0.66f, -0.38f, "striker", "L"),
                    Slot("CF", "右翼前锋", "CF", 0.66f, 0.38f, "striker", "R") } });
            list.Add(new GGOFormationDef { formationId = "chizu_fortress", teamId = "chizu", category = "defensive", sourceStatus = "原作明确（赤足队阵型）；槽位为工程实现", displayName = "赤足·稳守", shape = "2-1-1", style = "defensive",
                description = "赤足队稳守反击：铁甲与核能回收保护，流星/潜龙等待反击空间；适合领先或面对强攻。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("CB", "中后卫", "CB", 0.20f, -0.18f, "defend", "L"),
                    Slot("DMF", "后腰", "DMF", 0.24f, 0.18f, "anchor", "R"),
                    Slot("WF", "翼锋", "WF", 0.50f, -0.30f, "support", "L"),
                    Slot("CF", "中锋", "CF", 0.62f, 0.08f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "baiyasi_iron", teamId = "baiyasi", category = "defensive", sourceStatus = "原作明确（柏亚斯队阵型）；槽位为工程实现", displayName = "柏亚斯·铁桶", shape = "2-1-1", style = "defensive",
                description = "柏亚斯队攻守均衡：野马、滑翔双后卫，核能中场，眼镜蛇翼锋，影眼门将。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF_L", "左后卫", "DF", 0.23f, -0.26f, "defend", "L"),
                    Slot("DF_R", "右后卫", "DF", 0.23f, 0.26f, "defend", "R"),
                    Slot("DMF", "后腰", "DMF", 0.42f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.64f, -0.28f, "striker", "L") } });
            // V0.3 第一批扩展：森巴队/三狮队阵型（原作未给出具体槽位，以下为游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "samba_siege", teamId = "samba", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型；队名/战术名来自设定文档）", displayName = "森巴·围城", shape = "1-1-2-1", style = "attacking",
                description = "森巴队围城进攻：龙卷门将，钢铁后卫，飞沙/圣极龙双中场，无极突前；强调盘带与灵活换位。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("DMF_L", "左中场", "DMF", 0.42f, -0.18f, "anchor", "L"),
                    Slot("DMF_R", "右中场", "DMF", 0.48f, 0.18f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.68f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "samba_flow", teamId = "samba", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "森巴·流动", shape = "1-1-2-1", style = "balanced",
                description = "森巴队流动阵：后卫与双中场拉开纵深，前锋回撤接应，强调个人技术与连续配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("DMF_L", "左中场", "DMF", 0.38f, -0.22f, "anchor", "L"),
                    Slot("DMF_R", "右中场", "DMF", 0.52f, 0.22f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "lions_lunar_siege", teamId = "lions", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型；战术名来自设定文档）", displayName = "三狮·弯月围城", shape = "1-2-1-1", style = "balanced",
                description = "三狮队弯月围城：金汤门将，穿云箭/城堡双后卫，新月中场，狮吼突前；强调弯月弧线长传与团队配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF_L", "左后卫", "DF", 0.22f, -0.22f, "defend", "L"),
                    Slot("DF_R", "右后卫", "DF", 0.22f, 0.22f, "defend", "R"),
                    Slot("DMF", "中场", "DMF", 0.44f, 0f, "anchor", "C"),
                    Slot("CF", "前锋", "CF", 0.68f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "lions_mirror_lunar", teamId = "lions", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型；战术名来自设定文档）", displayName = "三狮·镜像弯月", shape = "1-2-1-1", style = "attacking",
                description = "三狮队镜像弯月：双后卫错位、中场前压，强调镜像换位与弯月弧线进攻。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF_L", "左后卫", "DF", 0.24f, 0f, "defend", "C"),
                    Slot("DF_R", "右后卫", "DF", 0.30f, -0.28f, "defend", "L"),
                    Slot("DMF", "中场", "DMF", 0.46f, 0.20f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.70f, 0f, "striker", "C") } });
            // V0.5 阶段3 第二批：阿根廷探戈队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "tango_rose", teamId = "tango", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型；战术名来自设定文档）", displayName = "探戈·玫瑰阵", shape = "1-2-1-1", style = "balanced",
                description = "探戈队攻守平衡：荆棘门将，藤蔓后卫，恕剑/尖刀双中场，核心突前；强调玫瑰与藤蔓技术配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("DMF_L", "左中场", "DMF", 0.42f, -0.18f, "anchor", "L"),
                    Slot("DMF_R", "右中场", "DMF", 0.48f, 0.18f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.68f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "tango_bloom", teamId = "tango", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型；战术名来自设定文档）", displayName = "探戈·花瓣绽放", shape = "1-1-2-1", style = "attacking",
                description = "探戈队花瓣绽放：后卫拖后，双中场向两侧展开，核心突前，强调边中结合与技术型团队配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("DMF_L", "左中场", "DMF", 0.40f, -0.24f, "anchor", "L"),
                    Slot("DMF_R", "右中场", "DMF", 0.50f, 0.24f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, 0f, "striker", "C") } });
            // V0.5 阶段3 第二批：日本飞鸟队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "flying_bird_swift", teamId = "flying_bird", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "飞鸟·疾风", shape = "1-1-2-1", style = "balanced",
                description = "飞鸟队疾风阵：铁羽门将，隼自由人，凤凰/天火双翼锋，鹰爪突前；强调快速移动与边路冲击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("SW", "自由人", "SW", 0.24f, 0f, "defend", "C"),
                    Slot("WF_L", "左翼锋", "WF", 0.48f, -0.28f, "support", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.48f, 0.28f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.68f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "flying_bird_wings", teamId = "flying_bird", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "飞鸟·双翼", shape = "1-1-2-1", style = "attacking",
                description = "飞鸟队双翼阵：隼拖后自由人，凤凰/天火两翼大幅拉开，鹰爪中路抢点，强调快速反击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("SW", "自由人", "SW", 0.22f, 0f, "defend", "C"),
                    Slot("WF_L", "左翼锋", "WF", 0.58f, -0.38f, "striker", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.58f, 0.38f, "striker", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, 0f, "striker", "C") } });
            // V0.5 阶段3 第二批：新加坡多哈哥队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "doha_lion_claw", teamId = "doha", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "多哈哥·火狮爪", shape = "1-1-1-2", style = "attacking",
                description = "多哈哥火狮爪阵：冻结门将，火焰后卫，电极中场，青石/汉雷双前锋；强调全力进攻、高空争顶与团队配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("DMF", "中场", "DMF", 0.42f, 0f, "anchor", "C"),
                    Slot("CF_L", "左前锋", "CF", 0.62f, -0.22f, "striker", "L"),
                    Slot("CF_R", "右前锋", "CF", 0.68f, 0.22f, "striker", "R") } });
            list.Add(new GGOFormationDef { formationId = "doha_twin_lion", teamId = "doha", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "多哈哥·双狮", shape = "1-1-1-2", style = "attacking",
                description = "多哈哥双狮阵：双前锋拉开，电极居中组织，火焰拖后保护，强调高空争顶与边中结合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("DMF", "中场", "DMF", 0.40f, 0f, "anchor", "C"),
                    Slot("CF_L", "左前锋", "CF", 0.66f, -0.28f, "striker", "L"),
                    Slot("CF_R", "右前锋", "CF", 0.72f, 0.28f, "striker", "R") } });
            // V0.5 阶段3 第二批：浅三亚修罗门队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "shura_ghost", teamId = "shura", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "修罗门·幽灵", shape = "1-1-2-1", style = "balanced",
                description = "修罗门幽灵阵：克隆影眼门将，克隆铁甲后卫，克隆核能中场，克隆流星翼锋，复刻突前；强调幽灵换位与复制型技术。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("DMF", "中场", "DMF", 0.42f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.60f, -0.32f, "support", "L"),
                    Slot("CF", "前锋", "CF", 0.70f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "shura_mirror", teamId = "shura", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "修罗门·镜像", shape = "1-1-2-1", style = "attacking",
                description = "修罗门镜像阵：克隆流星右路内切，复刻中路突前，克隆核能组织，克隆铁甲拖后，强调镜像换位与幽灵反击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("DMF", "中场", "DMF", 0.40f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.58f, 0.32f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, 0f, "striker", "C") } });
            // V0.5 阶段3 第二批：神盾队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "shen_dun_fortress", teamId = "shen_dun", category = "defensive", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "神盾·铁壁", shape = "1-3-1", style = "defensive",
                description = "神盾铁壁阵：战盾门将，截击/御军/破裂三后卫，空中霸王中场核心；稳守突击、精密防守与高空反击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF_L", "左后卫", "DF", 0.22f, -0.22f, "defend", "L"),
                    Slot("DF_C", "中后卫", "DF", 0.30f, 0f, "defend", "C"),
                    Slot("DF_R", "右后卫", "DF", 0.22f, 0.22f, "defend", "R"),
                    Slot("DMF", "中场", "DMF", 0.52f, 0f, "support", "C") } });
            list.Add(new GGOFormationDef { formationId = "shen_dun_high_ball", teamId = "shen_dun", category = "defensive", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "神盾·高空", shape = "1-3-1", style = "defensive",
                description = "神盾高空阵：三后卫稳守，空中霸王前压中场，利用弹跳与力量争顶长传，发动高空反击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF_L", "左后卫", "DF", 0.20f, -0.24f, "defend", "L"),
                    Slot("DF_C", "中后卫", "DF", 0.30f, 0f, "defend", "C"),
                    Slot("DF_R", "右后卫", "DF", 0.20f, 0.24f, "defend", "R"),
                    Slot("DMF", "中场", "DMF", 0.58f, 0f, "support", "C") } });
            // V0.5 阶段3 第一部扩展：一清队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "yiqing_vortex", teamId = "yiqing", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "一清·异漩涡", shape = "1-1-2-1", style = "balanced",
                description = "一清异漩涡阵：反射门将，迅雷后卫，旋风中场，天网翼锋，雷霆突前；强调异漩涡弧线、长传与团队配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("DMF", "中场", "DMF", 0.42f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.60f, -0.32f, "support", "L"),
                    Slot("CF", "前锋", "CF", 0.70f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "yiqing_longpass", teamId = "yiqing", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "一清·长传", shape = "1-1-2-1", style = "attacking",
                description = "一清长传阵：迅雷拖后，旋风居中组织长传，天网右路前插，雷霆中路抢点，强调长传与团队配合。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("DMF", "中场", "DMF", 0.40f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.58f, 0.32f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, 0f, "striker", "C") } });
            // V0.5 阶段3 第一部扩展：魔法幻影闪闪队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "phantom_illusion", teamId = "phantom", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "幻影·掩眼", shape = "1-2-2", style = "balanced",
                description = "魔法幻影掩眼阵：巫师门将，轰炸/毁坏双后卫，火石/火花双翼锋；强调幻影换位、身体对抗与闪星射球。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF_L", "左后卫", "DF", 0.24f, -0.22f, "defend", "L"),
                    Slot("DF_R", "右后卫", "DF", 0.24f, 0.22f, "defend", "R"),
                    Slot("WF_L", "左翼锋", "WF", 0.58f, -0.30f, "striker", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.58f, 0.30f, "striker", "R") } });
            list.Add(new GGOFormationDef { formationId = "phantom_spark", teamId = "phantom", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "幻影·闪星", shape = "1-2-2", style = "attacking",
                description = "魔法幻影闪星阵：双后卫稳守，火石/火花两翼前压，强调闪闪攻击与快速闪星射球。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF_L", "左后卫", "DF", 0.22f, -0.24f, "defend", "L"),
                    Slot("DF_R", "右后卫", "DF", 0.22f, 0.24f, "defend", "R"),
                    Slot("WF_L", "左翼锋", "WF", 0.64f, -0.34f, "striker", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.64f, 0.34f, "striker", "R") } });
            // V0.5 阶段3 第一部扩展：飞轮队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "wheel_corner", teamId = "wheel", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "飞轮·沉角", shape = "1-1-2-1", style = "balanced",
                description = "飞轮沉角阵：铁面门将，战斧后卫，猎鹰/渗透双翼锋，复刻突前；强调逆境冷静、观察对手与沉角渗透。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("WF_L", "左翼锋", "WF", 0.50f, -0.28f, "support", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.50f, 0.28f, "support", "R"),
                    Slot("CF", "前锋", "CF", 0.70f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "wheel_counter", teamId = "wheel", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "飞轮·逆境反击", shape = "1-1-2-1", style = "attacking",
                description = "飞轮逆境反击阵：战斧拖后，双翼锋前压，复刻中路组织；落后时保持冷静、分析对手并快速反击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("WF_L", "左翼锋", "WF", 0.58f, -0.34f, "striker", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.58f, 0.34f, "striker", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, 0f, "striker", "C") } });
            // V0.5 阶段3 第一部扩展：军狼队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "wolf_normandy", teamId = "wolf", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "军狼·诺曼底", shape = "1-3-1", style = "balanced",
                description = "军狼诺曼底阵：雷达门将，重炮/导弹/鱼雷三自由人，司令中场；军事化纪律、整体进攻与远距离攻击。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("SW_L", "左自由人", "SW", 0.24f, -0.24f, "defend", "L"),
                    Slot("SW_C", "中自由人", "SW", 0.30f, 0f, "defend", "C"),
                    Slot("SW_R", "右自由人", "SW", 0.24f, 0.24f, "defend", "R"),
                    Slot("DMF", "中场", "DMF", 0.52f, 0f, "support", "C") } });
            list.Add(new GGOFormationDef { formationId = "wolf_sniper", teamId = "wolf", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "军狼·狙击轨迹", shape = "1-3-1", style = "attacking",
                description = "军狼狙击轨迹阵：三自由人前压，司令居中提供狙击轨迹辅助，强调远距离攻击与整体进攻。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("SW_L", "左自由人", "SW", 0.28f, -0.26f, "support", "L"),
                    Slot("SW_C", "中自由人", "SW", 0.34f, 0f, "support", "C"),
                    Slot("SW_R", "右自由人", "SW", 0.28f, 0.26f, "support", "R"),
                    Slot("DMF", "中场", "DMF", 0.56f, 0f, "support", "C") } });
            // V0.5 阶段3 第一部扩展：大黄蜂队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "hornet_triangle", teamId = "hornet", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "蜂群·三角阵", shape = "1-1-3", style = "attacking",
                description = "大黄蜂蜂群三角阵：蜂巢门将，刺针后卫，冲锋/冷锋/破锋三前锋组成三角；强调快速进攻、连续冲击与锋线协作。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("WF_L", "左翼锋", "WF", 0.56f, -0.30f, "striker", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.56f, 0.30f, "striker", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "hornet_z", teamId = "hornet", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "蜂群·Z战阵", shape = "1-1-3", style = "attacking",
                description = "大黄蜂蜂群Z战阵：三前锋错位形成Z字形跑位，刺针拖后，强调蜂群连续冲击与多点传球。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("WF_L", "左翼锋", "WF", 0.52f, -0.34f, "striker", "L"),
                    Slot("WF_R", "右翼锋", "WF", 0.64f, 0.26f, "striker", "R"),
                    Slot("CF", "前锋", "CF", 0.72f, -0.06f, "striker", "C") } });
            // V0.5 阶段3 第一部扩展：恶魔之名队阵型（游戏设计建议）
            list.Add(new GGOFormationDef { formationId = "demon_dragon", teamId = "demon", category = "balanced", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "恶魔·鬼龙", shape = "1-1-2-1", style = "balanced",
                description = "恶魔之名鬼龙阵：盖世太保门将，破坏后卫，歼灭后腰，爆破翼锋，黑帝中锋；攻守兼备、世界级强队。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.22f, 0f, "defend", "C"),
                    Slot("DMF", "后腰", "DMF", 0.42f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.60f, -0.32f, "support", "L"),
                    Slot("CF", "中锋", "CF", 0.70f, 0f, "striker", "C") } });
            list.Add(new GGOFormationDef { formationId = "demon_shadow", teamId = "demon", category = "attacking", sourceStatus = "游戏设计建议（原作未给出具体阵型）", displayName = "恶魔·鬼影", shape = "1-1-2-1", style = "attacking",
                description = "恶魔之名鬼影阵：破坏拖后，歼灭居中，爆破右路内切，黑帝中路终结；强调身体能力、强硬攻防与多技能进攻。",
                slots = new List<GGOFormationSlot> {
                    Slot("GK", "门将", "GK", 0.056f, 0f, "keeper", "C"),
                    Slot("DF", "后卫", "DF", 0.20f, 0f, "defend", "C"),
                    Slot("DMF", "后腰", "DMF", 0.40f, 0f, "anchor", "C"),
                    Slot("WF", "翼锋", "WF", 0.58f, 0.32f, "support", "R"),
                    Slot("CF", "中锋", "CF", 0.72f, 0f, "striker", "C") } });
            return list;
        }

        static BattleArrayCondition Zone(string playerId, float minX, float maxX, float minZ, float maxZ, string note = "") =>
            new BattleArrayCondition { type = BattleArrayConditionType.PlayerInZone, playerId = playerId, minX = minX, maxX = maxX, minZ = minZ, maxZ = maxZ, note = note };
        static BattleArrayCondition Pair(string a, string b, float minD, float maxD) =>
            new BattleArrayCondition { type = BattleArrayConditionType.PairDistance, playerId = a, otherPlayerId = b, minDistance = minD, maxDistance = maxD };
        static BattleArrayCondition Line(params string[] ids) =>
            new BattleArrayCondition { type = BattleArrayConditionType.LineAlignment, playerIds = new List<string>(ids), tolerance = 0.14f, minX = 0.25f, maxX = 0.95f };
        static BattleArrayCondition BallZone(float minX, float maxX, float minZ, float maxZ) =>
            new BattleArrayCondition { type = BattleArrayConditionType.BallInZone, minX = minX, maxX = maxX, minZ = minZ, maxZ = maxZ };
        static BattleArrayCondition Possession(bool require) =>
            new BattleArrayCondition { type = BattleArrayConditionType.TeamPossession, requirePossession = require };
        static BattleArrayCondition NearCarrier(string playerId, float maxD) =>
            new BattleArrayCondition { type = BattleArrayConditionType.PlayerNearOpponentCarrier, playerId = playerId, maxDistance = maxD };
        static BattleArrayCondition CountInZone(int minCount, float minX, float maxX, float minZ, float maxZ) =>
            new BattleArrayCondition { type = BattleArrayConditionType.PlayerCountInZone, minCount = minCount, minX = minX, maxX = maxX, minZ = minZ, maxZ = maxZ };

        public static List<GGOBattleArrayDef> BattleArrays()
        {
            var list = new List<GGOBattleArrayDef>();
            list.Add(new GGOBattleArrayDef { arrayId = "triangle_assault", arrayNumber = 1, displayName = "三角突击", teamId = "chizu", duration = 8f, energyCost = 20f, cooldown = 6f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#FFC66B", actionPattern = "三角站位 · 连续短传渗透",
                description = "潜龙、流星、核能三人在对方半场形成三角站位并保持配合距离，球在对方半场时触发。",
                effectDescription = "三角传球网络：传球精度/球速提升，无球接应跑动增强，形成连续三角短传渗透。",
                requiredPlayerIds = new List<string> { "chizu_myth", "chizu_satellite", "chizu_dynamo" },
                conditions = new List<BattleArrayCondition> { Zone("chizu_myth", 0.45f, 0.95f, -0.8f, 0.8f), Zone("chizu_satellite", 0.35f, 0.95f, -0.9f, 0.9f), Zone("chizu_dynamo", 0.30f, 0.95f, -0.8f, 0.8f), Pair("chizu_myth", "chizu_satellite", 0.28f, 0.95f), Pair("chizu_myth", "chizu_dynamo", 0.28f, 1.0f), Pair("chizu_satellite", "chizu_dynamo", 0.28f, 1.0f), BallZone(0.35f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.15f, passSpeedBonus = 0.1f, supportRunBonus = 0.2f });
            list.Add(new GGOBattleArrayDef { arrayId = "diamond_assault", arrayNumber = 2, displayName = "菱形突击", teamId = "chizu", duration = 8f, energyCost = 25f, cooldown = 8f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#FF8A3D", actionPattern = "菱形四角 · 纵深穿插",
                description = "铁甲、核能、流星、潜龙在对方半场形成菱形：核能拖后、潜龙突前、流星与铁甲分居两侧。",
                effectDescription = "菱形纵深渗透：向前传球与射门精度提升，四角接应跑位增强。",
                requiredPlayerIds = new List<string> { "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" },
                conditions = new List<BattleArrayCondition> { Zone("chizu_titan", 0.30f, 0.70f, -0.35f, 0.35f), Zone("chizu_dynamo", 0.32f, 0.75f, -0.35f, 0.35f), Zone("chizu_satellite", 0.42f, 0.95f, -0.9f, -0.15f), Zone("chizu_myth", 0.55f, 0.95f, -0.35f, 0.35f), Pair("chizu_titan", "chizu_myth", 0.35f, 1.25f), Pair("chizu_dynamo", "chizu_satellite", 0.25f, 1.0f), BallZone(0.35f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.1f, shotAccuracyBonus = 0.12f, supportRunBonus = 0.15f, passSpeedBonus = 0.08f });
            list.Add(new GGOBattleArrayDef { arrayId = "snake_line", arrayNumber = 3, displayName = "一字长蛇阵", teamId = "chizu", duration = 6f, energyCost = 15f, cooldown = 6f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#7FF0B4", actionPattern = "横向一字排开 · 快速转移",
                description = "四名外场球员在对方半场横向一字排开（z 轴对齐，容差 0.14m），形成长蛇阵。",
                effectDescription = "横向快速转移：传球球速与精度提升，能量恢复加快。",
                requiredPlayerIds = new List<string> { "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" },
                conditions = new List<BattleArrayCondition> { Line("chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth"), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                passSpeedBonus = 0.2f, passAccuracyBonus = 0.1f, energyRegenBonus = 0.5f });
            list.Add(new GGOBattleArrayDef { arrayId = "three_cannon", arrayNumber = 4, displayName = "炮台三攻阵", teamId = "chizu", duration = 8f, energyCost = 25f, cooldown = 8f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#FF4F4F", actionPattern = "三炮台围攻 · 多点射门",
                description = "潜龙、流星、疾电三人在对方禁区前沿三个射门炮位形成围攻站位。",
                effectDescription = "三炮台火力：三名攻击手射门力量与精度提升，射门准备更快。",
                requiredPlayerIds = new List<string> { "chizu_myth", "chizu_satellite", "chizu_swift" },
                conditions = new List<BattleArrayCondition> { Zone("chizu_myth", 0.62f, 0.95f, -0.35f, 0.35f), Zone("chizu_satellite", 0.55f, 0.95f, -0.9f, -0.25f), Zone("chizu_swift", 0.55f, 0.95f, 0.25f, 0.9f), BallZone(0.45f, 1f, -1f, 1f), Possession(true) },
                shotPowerBonus = 0.18f, shotAccuracyBonus = 0.15f, supportRunBonus = 0.1f });
            list.Add(new GGOBattleArrayDef { arrayId = "three_cannon_chariot", arrayNumber = 5, displayName = "炮台三攻战车阵", teamId = "chizu", duration = 8f, energyCost = 30f, cooldown = 10f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#FF8A3D", actionPattern = "三炮台 + 铁甲战车锚点",
                description = "炮台三攻阵基础上，铁甲作为战车锚点位于中场/肋部提供保护与二次进攻。",
                effectDescription = "炮台三攻 + 战车护盾：射门提升，同时铁甲抢断/拦截范围提升。",
                requiredPlayerIds = new List<string> { "chizu_myth", "chizu_satellite", "chizu_swift", "chizu_titan" },
                conditions = new List<BattleArrayCondition> { Zone("chizu_myth", 0.62f, 0.95f, -0.35f, 0.35f), Zone("chizu_satellite", 0.55f, 0.95f, -0.9f, -0.25f), Zone("chizu_swift", 0.55f, 0.95f, 0.25f, 0.9f), Zone("chizu_titan", 0.35f, 0.75f, -0.45f, 0.45f), BallZone(0.45f, 1f, -1f, 1f), Possession(true) },
                shotPowerBonus = 0.15f, shotAccuracyBonus = 0.12f, tackleRangeBonus = 0.05f, tackleSuccessBonus = 0.1f });
            list.Add(new GGOBattleArrayDef { arrayId = "four_lane_intercept", arrayNumber = 6, displayName = "四路拦截", teamId = "chizu", duration = 6f, energyCost = 20f, cooldown = 7f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#2FD4E0", actionPattern = "四路封锁 · 区域联防",
                description = "四名外场球员在本方半场分居四条纵向通道（z 轴四路），形成四路拦截网。",
                effectDescription = "四路拦截网：拦截半径与抢断成功率提升，压迫移动速度提升。",
                requiredPlayerIds = new List<string> { "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" },
                conditions = new List<BattleArrayCondition> { CountInZone(4, 0.05f, 0.55f, -1f, 1f), Zone("chizu_titan", 0.05f, 0.55f, -0.55f, -0.15f), Zone("chizu_dynamo", 0.05f, 0.55f, -0.15f, 0.15f), Zone("chizu_satellite", 0.05f, 0.55f, 0.15f, 0.55f), Zone("chizu_myth", 0.05f, 0.55f, 0.55f, 1f), Possession(false) },
                interceptionRadiusBonus = 0.08f, tackleSuccessBonus = 0.15f, pressSpeedBonus = 0.15f });
            list.Add(new GGOBattleArrayDef { arrayId = "bird_catch", arrayNumber = 7, displayName = "捕鸟行动", teamId = "chizu", duration = 5f, energyCost = 15f, cooldown = 6f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#FFD166", actionPattern = "双人合围 · 捕鸟夹击",
                description = "流星与核能在对方半场同时贴近对方持球者（0.45m 内），形成双人夹击。",
                effectDescription = "捕鸟合围：两人抢断范围与成功率提升，压迫速度提升。",
                requiredPlayerIds = new List<string> { "chizu_satellite", "chizu_dynamo" },
                conditions = new List<BattleArrayCondition> { NearCarrier("chizu_satellite", 0.5f), NearCarrier("chizu_dynamo", 0.5f), BallZone(0.35f, 1f, -1f, 1f), Possession(false) },
                tackleRangeBonus = 0.06f, tackleSuccessBonus = 0.2f, pressSpeedBonus = 0.2f });
            list.Add(new GGOBattleArrayDef { arrayId = "diamond_defense", arrayNumber = 8, displayName = "菱形防守阵", teamId = "chizu", duration = 8f, energyCost = 20f, cooldown = 7f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#6FA8FF", actionPattern = "菱形收缩 · 区域保护",
                description = "四名外场球员在本方半场形成菱形防守站位，保护禁区前沿。",
                effectDescription = "菱形防守：对手射门精度受压制，门将反应提升，抢断成功率提升。",
                requiredPlayerIds = new List<string> { "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" },
                conditions = new List<BattleArrayCondition> { Zone("chizu_titan", 0.05f, 0.42f, -0.25f, 0.25f), Zone("chizu_dynamo", 0.12f, 0.50f, -0.25f, 0.25f), Zone("chizu_satellite", 0.10f, 0.50f, -0.9f, -0.25f), Zone("chizu_myth", 0.10f, 0.50f, 0.25f, 0.9f), Possession(false) },
                opponentShotAccuracyPenalty = 0.15f, keeperReactionBonus = 0.1f, tackleSuccessBonus = 0.1f, defenseCompactness = 0.2f });
            list.Add(new GGOBattleArrayDef { arrayId = "chizu_wings", arrayNumber = 9, displayName = "赤足展翅", teamId = "chizu", duration = 8f, energyCost = 25f, cooldown = 9f,
                sourceStatus = "原作明确（赤足队战阵）；具体触发参数为工程实现待核实", visualColorHex = "#FF4FA3", actionPattern = "两翼展开 · 边路齐飞",
                description = "流星与疾电分居左右两翼大幅拉开（|z| ≥ 0.55），核能居中，潜龙/铁甲中路接应。",
                effectDescription = "赤足展翅：两翼跑动与传中精度提升，边路球员速度提升。",
                requiredPlayerIds = new List<string> { "chizu_satellite", "chizu_swift", "chizu_dynamo" },
                conditions = new List<BattleArrayCondition> { Zone("chizu_satellite", 0.35f, 0.95f, -1f, -0.55f), Zone("chizu_swift", 0.35f, 0.95f, 0.55f, 1f), Zone("chizu_dynamo", 0.25f, 0.75f, -0.35f, 0.35f), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                wingRunBonus = 0.25f, crossAccuracyBonus = 0.2f, passSpeedBonus = 0.1f, supportRunBonus = 0.15f });
            // ===== V0.6.5 阶段3/4：新队独立战阵（名称来自设定文档；触发站位/效果参数为工程实现，待核实）=====
            string nStatus = "原作明确（设定文档战阵/战术名）；具体站位/触发区域/效果参数为工程实现（游戏设计建议），待动画与实战核实";
            list.Add(new GGOBattleArrayDef { arrayId = "lions_crescent_siege", arrayNumber = 1, displayName = "弯月围城", teamId = "lions", duration = 8f, energyCost = 25f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#FFD166", actionPattern = "弯月站位 · 弧线长传渗透",
                description = "三狮队：穿云箭/新月/狮吼在对方半场形成弯月站位并控球时触发（工程近似站位）。", effectDescription = "弯月围城：弧线长传与前场接应提升。",
                requiredPlayerIds = new List<string> { "lions_chuanyunjian", "lions_xinyue", "lions_shihou" },
                conditions = new List<BattleArrayCondition> { Zone("lions_chuanyunjian", 0.18f, 0.60f, -0.35f, 0.35f), Zone("lions_xinyue", 0.30f, 0.70f, -0.55f, -0.15f), Zone("lions_shihou", 0.55f, 0.95f, 0.05f, 0.55f), Pair("lions_xinyue", "lions_shihou", 0.20f, 1.0f), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.16f, passSpeedBonus = 0.12f, shotAccuracyBonus = 0.10f, crossAccuracyBonus = 0.18f, supportRunBonus = 0.12f });
            list.Add(new GGOBattleArrayDef { arrayId = "lions_mirror_siege", arrayNumber = 2, displayName = "镜像弯月围城", teamId = "lions", duration = 6f, energyCost = 20f, cooldown = 7f, sourceStatus = nStatus, visualColorHex = "#8FD3FF", actionPattern = "镜像回撤 · 弯月收缩防守",
                description = "三狮队：穿云箭/城堡/新月回撤本方半场形成对称弯月并防守时触发（工程近似站位）。", effectDescription = "镜像弯月围城：抢断/拦截与门将反应提升，压制对手射门精度。",
                requiredPlayerIds = new List<string> { "lions_chuanyunjian", "lions_chengbao", "lions_xinyue" },
                conditions = new List<BattleArrayCondition> { Zone("lions_chuanyunjian", 0.05f, 0.45f, -0.45f, -0.05f), Zone("lions_chengbao", 0.05f, 0.45f, 0.05f, 0.45f), Zone("lions_xinyue", 0.20f, 0.60f, -0.20f, 0.20f), BallZone(0f, 0.60f, -1f, 1f), Possession(false) },
                tackleSuccessBonus = 0.12f, interceptionRadiusBonus = 0.06f, keeperReactionBonus = 0.08f, opponentShotAccuracyPenalty = 0.10f, pressSpeedBonus = 0.08f });
            list.Add(new GGOBattleArrayDef { arrayId = "tango_rose_array", arrayNumber = 1, displayName = "探戈玫瑰阵", teamId = "tango", duration = 8f, energyCost = 25f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#FF4F8B", actionPattern = "玫瑰形站位 · 连续短传",
                description = "探戈队：核心/恕剑/尖刀/藤蔓在对方半场形成玫瑰形站位并控球时触发（工程近似站位）。", effectDescription = "探戈玫瑰阵：传球精度/球速与前场接应提升。",
                requiredPlayerIds = new List<string> { "tango_core", "tango_shujian", "tango_jiandao", "tango_tengman" },
                conditions = new List<BattleArrayCondition> { Zone("tango_core", 0.55f, 0.95f, -0.30f, 0.30f), Zone("tango_shujian", 0.38f, 0.72f, -0.55f, -0.15f), Zone("tango_jiandao", 0.38f, 0.72f, 0.15f, 0.55f), Zone("tango_tengman", 0.15f, 0.50f, -0.25f, 0.25f), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.17f, passSpeedBonus = 0.10f, supportRunBonus = 0.20f, shotAccuracyBonus = 0.08f, energyRegenBonus = 0.15f });
            list.Add(new GGOBattleArrayDef { arrayId = "tango_bloom_array", arrayNumber = 2, displayName = "花瓣绽放", teamId = "tango", duration = 8f, energyCost = 25f, cooldown = 9f, sourceStatus = nStatus, visualColorHex = "#FF7FB0", actionPattern = "三向花瓣展开 · 边中结合",
                description = "探戈队：核心居中、恕剑与尖刀两翼展开进入进攻三区并控球时触发（工程近似站位）。", effectDescription = "花瓣绽放：无球跑动/边路跑动与前场接应提升。",
                requiredPlayerIds = new List<string> { "tango_core", "tango_shujian", "tango_jiandao" },
                conditions = new List<BattleArrayCondition> { Zone("tango_core", 0.55f, 0.95f, -0.30f, 0.30f), Zone("tango_shujian", 0.40f, 0.88f, -0.80f, -0.25f), Zone("tango_jiandao", 0.40f, 0.88f, 0.25f, 0.80f), BallZone(0.30f, 1f, -1f, 1f), Possession(true) },
                supportRunBonus = 0.25f, wingRunBonus = 0.15f, passAccuracyBonus = 0.10f, shotPowerBonus = 0.08f });
            list.Add(new GGOBattleArrayDef { arrayId = "shura_ghost_array", arrayNumber = 1, displayName = "幽灵战阵", teamId = "shura", duration = 8f, energyCost = 25f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#9B8CFF", actionPattern = "克隆换位 · 幽灵穿插",
                description = "修罗门：复刻/克隆核能/克隆流星在对方半场三角穿插并控球时触发（工程近似站位）。", effectDescription = "幽灵战阵：传球精度/球速、前场接应与能量恢复提升。",
                requiredPlayerIds = new List<string> { "shura_fuke", "shura_clone_dynamo", "shura_clone_satellite" },
                conditions = new List<BattleArrayCondition> { Zone("shura_fuke", 0.50f, 0.92f, -0.30f, 0.30f), Zone("shura_clone_dynamo", 0.28f, 0.68f, -0.22f, 0.22f), Zone("shura_clone_satellite", 0.42f, 0.90f, -0.75f, -0.22f), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.12f, passSpeedBonus = 0.12f, supportRunBonus = 0.15f, shotAccuracyBonus = 0.08f, energyRegenBonus = 0.20f });
            list.Add(new GGOBattleArrayDef { arrayId = "shen_dun_precision_defense", arrayNumber = 1, displayName = "精密防守", teamId = "shen_dun", duration = 8f, energyCost = 20f, cooldown = 7f, sourceStatus = nStatus, visualColorHex = "#5FD0E0", actionPattern = "三后卫收缩 · 精密联防",
                description = "神盾队：截击/御军/空中霸王回撤本方半场形成联防且未控球时触发（工程近似站位）。", effectDescription = "精密防守：抢断/拦截范围与门将反应提升，压制对手射门精度。",
                requiredPlayerIds = new List<string> { "shen_dun_intercept", "shen_dun_yujun", "shen_dun_air_boss" },
                conditions = new List<BattleArrayCondition> { Zone("shen_dun_intercept", 0.05f, 0.40f, -0.55f, -0.08f), Zone("shen_dun_yujun", 0.05f, 0.40f, 0.08f, 0.55f), Zone("shen_dun_air_boss", 0.15f, 0.55f, -0.20f, 0.20f), BallZone(0f, 0.62f, -1f, 1f), Possession(false) },
                tackleSuccessBonus = 0.16f, interceptionRadiusBonus = 0.08f, opponentShotAccuracyPenalty = 0.12f, keeperReactionBonus = 0.10f, tackleRangeBonus = 0.03f });
            list.Add(new GGOBattleArrayDef { arrayId = "shen_dun_high_ball_tactic", arrayNumber = 2, displayName = "高空战术", teamId = "shen_dun", duration = 8f, energyCost = 25f, cooldown = 9f, sourceStatus = nStatus, visualColorHex = "#FFB347", actionPattern = "前场高点接应 · 高空球争顶",
                description = "神盾队：空中霸王居中、截击/御军分居两侧前压并控球时触发（工程近似站位）。", effectDescription = "高空战术：射门力量/精度与前场接应提升。",
                requiredPlayerIds = new List<string> { "shen_dun_air_boss", "shen_dun_intercept", "shen_dun_yujun" },
                conditions = new List<BattleArrayCondition> { Zone("shen_dun_air_boss", 0.50f, 0.92f, -0.32f, 0.32f), Zone("shen_dun_intercept", 0.32f, 0.78f, -0.68f, -0.22f), Zone("shen_dun_yujun", 0.32f, 0.78f, 0.22f, 0.68f), BallZone(0.32f, 1f, -1f, 1f), Possession(true) },
                shotPowerBonus = 0.14f, shotAccuracyBonus = 0.12f, passSpeedBonus = 0.10f, supportRunBonus = 0.12f });
            list.Add(new GGOBattleArrayDef { arrayId = "phantom_veil", arrayNumber = 1, displayName = "掩眼法", teamId = "phantom", duration = 7f, energyCost = 22f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#FF9AD5", actionPattern = "双翼虚晃 · 幻影换位",
                description = "魔法幻影：火石/火花/毁坏在前场拉开并控球时触发（工程近似站位）。", effectDescription = "掩眼法：两翼跑动/传中精度与前场接应提升。",
                requiredPlayerIds = new List<string> { "phantom_huoshi", "phantom_huohua", "phantom_hongzha" },
                conditions = new List<BattleArrayCondition> { Zone("phantom_huoshi", 0.40f, 0.92f, -0.80f, -0.25f), Zone("phantom_huohua", 0.40f, 0.92f, 0.25f, 0.80f), Zone("phantom_hongzha", 0.15f, 0.58f, -0.30f, 0.30f), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                supportRunBonus = 0.18f, wingRunBonus = 0.20f, passAccuracyBonus = 0.10f, crossAccuracyBonus = 0.12f });
            list.Add(new GGOBattleArrayDef { arrayId = "phantom_spark_attack", arrayNumber = 2, displayName = "闪闪攻击", teamId = "phantom", duration = 8f, energyCost = 25f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#FFC857", actionPattern = "双翼锋内切射门 · 闪光快攻",
                description = "魔法幻影：火石与火花双翼锋同时压入进攻三区并控球时触发（工程近似站位）。", effectDescription = "闪闪攻击：射门力量/精度、边路跑动与传球球速提升。",
                requiredPlayerIds = new List<string> { "phantom_huoshi", "phantom_huohua" },
                conditions = new List<BattleArrayCondition> { Zone("phantom_huoshi", 0.48f, 0.95f, -0.82f, -0.28f), Zone("phantom_huohua", 0.48f, 0.95f, 0.28f, 0.82f), Pair("phantom_huoshi", "phantom_huohua", 0.45f, 2.2f), BallZone(0.38f, 1f, -1f, 1f), Possession(true) },
                shotPowerBonus = 0.12f, shotAccuracyBonus = 0.12f, wingRunBonus = 0.15f, passSpeedBonus = 0.08f });
            list.Add(new GGOBattleArrayDef { arrayId = "phantom_three_block", arrayNumber = 3, displayName = "三人挡车", teamId = "phantom", duration = 6f, energyCost = 20f, cooldown = 7f, sourceStatus = nStatus, visualColorHex = "#B0BEC5", actionPattern = "三人身体封堵 · 强硬对抗",
                description = "魔法幻影：毁坏/毁怀/火石三人回撤形成封堵线且未控球时触发（工程近似站位）。", effectDescription = "三人挡车：抢断/拦截/压迫速度提升，压制对手射门精度。",
                requiredPlayerIds = new List<string> { "phantom_hongzha", "phantom_huihuai", "phantom_huoshi" },
                conditions = new List<BattleArrayCondition> { Zone("phantom_hongzha", 0.05f, 0.45f, -0.45f, -0.05f), Zone("phantom_huihuai", 0.05f, 0.45f, 0.05f, 0.45f), Zone("phantom_huoshi", 0.22f, 0.62f, 0.25f, 0.72f), BallZone(0f, 0.60f, -1f, 1f), Possession(false) },
                tackleSuccessBonus = 0.15f, tackleRangeBonus = 0.04f, interceptionRadiusBonus = 0.07f, pressSpeedBonus = 0.12f, opponentShotAccuracyPenalty = 0.08f });
            list.Add(new GGOBattleArrayDef { arrayId = "wheel_sunken_corner", arrayNumber = 1, displayName = "沉角", teamId = "wheel", duration = 8f, energyCost = 22f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#2FAE8F", actionPattern = "沉角三角 · 边中渗透",
                description = "飞轮队：复刻居中、猎鹰/渗透两翼沉入底角并控球时触发（工程近似站位）。", effectDescription = "沉角：传球精度/球速、前场与边路接应提升。",
                requiredPlayerIds = new List<string> { "wheel_fuke", "wheel_lieying", "wheel_shentou" },
                conditions = new List<BattleArrayCondition> { Zone("wheel_fuke", 0.55f, 0.95f, -0.22f, 0.22f), Zone("wheel_lieying", 0.48f, 0.92f, -0.80f, -0.32f), Zone("wheel_shentou", 0.48f, 0.92f, 0.32f, 0.80f), BallZone(0.32f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.14f, passSpeedBonus = 0.10f, supportRunBonus = 0.16f, shotAccuracyBonus = 0.08f, crossAccuracyBonus = 0.12f });
            list.Add(new GGOBattleArrayDef { arrayId = "wolf_normandy_array", arrayNumber = 1, displayName = "诺曼底战阵", teamId = "wolf", duration = 8f, energyCost = 25f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#90A4AE", actionPattern = "重炮居中 · 司令/导弹策应 · 纪律推进",
                description = "军狼队：重炮/司令/导弹在对方半场按整体推进站位并控球时触发（工程近似站位）。", effectDescription = "诺曼底战阵：射门力量/精度、传球球速与前场接应提升。",
                requiredPlayerIds = new List<string> { "wolf_zhongpao", "wolf_siling", "wolf_daodan" },
                conditions = new List<BattleArrayCondition> { Zone("wolf_zhongpao", 0.48f, 0.92f, -0.32f, 0.32f), Zone("wolf_siling", 0.30f, 0.72f, -0.30f, 0.30f), Zone("wolf_daodan", 0.28f, 0.68f, 0.20f, 0.72f), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                shotPowerBonus = 0.15f, shotAccuracyBonus = 0.12f, passSpeedBonus = 0.10f, supportRunBonus = 0.10f });
            list.Add(new GGOBattleArrayDef { arrayId = "wolf_sniper_array", arrayNumber = 2, displayName = "狙击轨迹战阵", teamId = "wolf", duration = 8f, energyCost = 25f, cooldown = 9f, sourceStatus = nStatus, visualColorHex = "#FF8A65", actionPattern = "司令调度 · 重炮远射炮位",
                description = "军狼队：司令居中调度、重炮前压进入远射炮位并控球时触发（工程近似站位）。", effectDescription = "狙击轨迹战阵：长传精度、射门精度与远射球速提升。",
                requiredPlayerIds = new List<string> { "wolf_siling", "wolf_zhongpao" },
                conditions = new List<BattleArrayCondition> { Zone("wolf_siling", 0.32f, 0.78f, -0.35f, 0.35f), Zone("wolf_zhongpao", 0.55f, 0.95f, -0.35f, 0.35f), Pair("wolf_siling", "wolf_zhongpao", 0.15f, 1.1f), BallZone(0.30f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.20f, passSpeedBonus = 0.12f, shotAccuracyBonus = 0.15f, supportRunBonus = 0.10f });
            list.Add(new GGOBattleArrayDef { arrayId = "hornet_z_array", arrayNumber = 1, displayName = "蜂群Z战阵", teamId = "hornet", duration = 7f, energyCost = 22f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#FFD54F", actionPattern = "三叉锋线Z形交错 · 连续冲击",
                description = "大黄蜂队：冲锋/冷锋/破锋三前锋在对方半场形成Z形交错并控球时触发（工程近似站位）。", effectDescription = "蜂群Z战阵：射门力量、传球精度与前场接应提升。",
                requiredPlayerIds = new List<string> { "hornet_chongfeng", "hornet_lengfeng", "hornet_pofeng" },
                conditions = new List<BattleArrayCondition> { Zone("hornet_chongfeng", 0.55f, 0.95f, -0.35f, 0.05f), Zone("hornet_lengfeng", 0.42f, 0.85f, -0.72f, -0.25f), Zone("hornet_pofeng", 0.42f, 0.85f, 0.25f, 0.70f), BallZone(0.32f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.10f, shotPowerBonus = 0.10f, supportRunBonus = 0.20f, wingRunBonus = 0.12f });
            list.Add(new GGOBattleArrayDef { arrayId = "hornet_triangle_attack", arrayNumber = 2, displayName = "蜂群三角攻击", teamId = "hornet", duration = 8f, energyCost = 25f, cooldown = 8f, sourceStatus = nStatus, visualColorHex = "#FFB300", actionPattern = "三前锋三角围攻 · 多点射门",
                description = "大黄蜂队：冲锋居中、冷锋/破锋分居两翼形成三角围攻并控球时触发（工程近似站位）。", effectDescription = "蜂群三角攻击：射门精度、传球球速与前场接应提升。",
                requiredPlayerIds = new List<string> { "hornet_chongfeng", "hornet_lengfeng", "hornet_pofeng" },
                conditions = new List<BattleArrayCondition> { Zone("hornet_chongfeng", 0.52f, 0.95f, -0.32f, 0.32f), Zone("hornet_lengfeng", 0.38f, 0.82f, -0.75f, -0.30f), Zone("hornet_pofeng", 0.38f, 0.82f, 0.30f, 0.75f), BallZone(0.30f, 1f, -1f, 1f), Possession(true) },
                passSpeedBonus = 0.12f, shotAccuracyBonus = 0.12f, supportRunBonus = 0.22f, energyRegenBonus = 0.10f });
            list.Add(new GGOBattleArrayDef { arrayId = "hornet_triangle_formation", arrayNumber = 3, displayName = "蜂群三角阵", teamId = "hornet", duration = 7f, energyCost = 20f, cooldown = 7f, sourceStatus = nStatus, visualColorHex = "#FFE082", actionPattern = "蜂群三角轮转 · 就地反抢",
                description = "大黄蜂队：冲锋/冷锋/破锋保持三角队形（站位窗口更宽）并控球时触发（工程近似站位）。", effectDescription = "蜂群三角阵：传球精度、抢断、接应与压迫速度提升。",
                requiredPlayerIds = new List<string> { "hornet_chongfeng", "hornet_lengfeng", "hornet_pofeng" },
                conditions = new List<BattleArrayCondition> { Zone("hornet_chongfeng", 0.42f, 0.95f, -0.42f, 0.42f), Zone("hornet_lengfeng", 0.30f, 0.88f, -0.80f, -0.18f), Zone("hornet_pofeng", 0.30f, 0.88f, 0.18f, 0.80f), BallZone(0.25f, 1f, -1f, 1f), Possession(true) },
                passAccuracyBonus = 0.11f, tackleSuccessBonus = 0.08f, supportRunBonus = 0.15f, pressSpeedBonus = 0.10f });
            return list;
        }

        public static List<GGOTeamDef> Teams()
        {
            var list = new List<GGOTeamDef>();
            var genericTactics = new List<string> { "AllAttack", "Counter", "HighPress", "QuickPass", "WingBreak", "CentralBreak", "PackedDefense", "AllOut" };
            list.Add(new GGOTeamDef { teamId = "chizu", displayName = "赤足队", shortName = "赤足", englishName = "CHIZU FOOTBALL CLUB", teamLogoText = "赤", colorHex = "#E23B2E", secondaryColorHex = "#FFD166",
                description = "中国球队，多名不同风格领队共同管理，攻守平衡、临场变化丰富、强调团队配合、擅长逆境反击。", isOpponent = false, coachId = "gao_xun", playStyle = "平衡型 · 逆境反击", unlockCondition = "默认解锁", sourceStatus = "原作明确", isUnlocked = true,
                playerIds = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth", "chizu_swift", "chizu_shield" },
                defaultFormationId = "chizu_diamond", formationIds = new List<string> { "chizu_diamond", "chizu_wings", "chizu_fortress" }, tacticIds = new List<string>(genericTactics),
                skillIds = new List<string> { "fire_shot", "variable_dribble", "flame_barrage", "bicycle_fire_shot", "subsonic_dribble", "surf_move", "carp_full_spin", "lava_block", "vacuum_zero_shot", "omni_intercept", "omni_dribble", "omni_shot", "omni_dribble_hm", "omni_shot_hm", "omni_pass", "omni_drift_intercept", "gravity_dribble", "satellite_dribble", "meteor_trajectory", "twin_star_shot", "titan_meteor_hammer", "chariot_tackle", "warship_tackle", "gravity_chariot_tackle", "gravity_warship_tackle", "gravity_omni_warship_tackle", "zero_angle_shot", "extreme_dash", "gale_feint", "dual_polar_dash", "afterimage_save", "phantom_save", "divine_shield", "reverse_pass" },
                comboSkillIds = new List<string> { "twin_star_shot", "titan_meteor_hammer", "gravity_omni_warship_tackle" },
                attackAggression = 1.08f, defenseAggression = 1.0f, passingPreference = 1.08f, shootingPreference = 1.05f, dribblePreference = 1.05f, pressingPreference = 1f, formationDiscipline = 0.95f, counterAttackPreference = 1.15f,
                battleArrayIds = new List<string> { "triangle_assault", "diamond_assault", "snake_line", "three_cannon", "three_cannon_chariot", "four_lane_intercept", "bird_catch", "diamond_defense", "chizu_wings" } });
            list.Add(new GGOTeamDef { teamId = "baiyasi", displayName = "柏亚斯队", shortName = "柏亚斯", englishName = "BAIYASI UNITED", teamLogoText = "柏", colorHex = "#6C4AB6", secondaryColorHex = "#C7B8FF",
                description = "地区挑战赛强队，曾取得 38 场连胜，攻守均衡、配合稳定；领队简·奥尼与艾姆。", isOpponent = true, coachId = "jian_aoni", playStyle = "防守反击型", unlockCondition = "默认解锁", sourceStatus = "原作明确", isUnlocked = true,
                playerIds = new List<string> { "baiyasi_shadow", "baiyasi_wildhorse", "baiyasi_glider", "baiyasi_dynamo", "baiyasi_cobra" },
                defaultFormationId = "baiyasi_iron", formationIds = new List<string> { "baiyasi_iron" }, tacticIds = new List<string>(genericTactics),
                skillIds = new List<string> { "omni_intercept", "omni_dribble", "afterimage_save", "cobra_dribble", "cobra_shot" }, comboSkillIds = new List<string>(),
                attackAggression = 1.18f, defenseAggression = 1.15f, passingPreference = 1.18f, shootingPreference = 1.18f, dribblePreference = 1.1f, pressingPreference = 1.05f, formationDiscipline = 1.08f, counterAttackPreference = 1.3f,
                battleArrayIds = new List<string>() });

            // ===== V0.3 第一批可玩扩展：巴西森巴队 / 英格兰三狮队（原作第四章 4.1/4.2）=====
            list.Add(new GGOTeamDef { teamId = "samba", displayName = "巴西森巴队", shortName = "森巴", englishName = "BRAZIL SAMBA", teamLogoText = "森", colorHex = "#F2C230", secondaryColorHex = "#2E9B5B",
                description = "世界顶尖球队，曾连续三届获得世界大赛冠军；盘带技术突出、个人技术能力极强、进攻方式灵活、球员配合熟练。", isOpponent = false, coachId = "pending", playStyle = "技巧型 · 进攻型", unlockCondition = "默认解锁（第一批扩展）", sourceStatus = "原作明确（队名/球员/号码/技能）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "samba_wuji", "samba_gangtie", "samba_feisha", "samba_shengjilong", "samba_longjuan" },
                defaultFormationId = "samba_siege", formationIds = new List<string> { "samba_siege", "samba_flow" },
                tacticIds = new List<string>(genericTactics) { "SambaSiege", "SambaFootball" },
                skillIds = new List<string> { "super_lobster_lob", "samba_banana_shot", "curve_drop_bounce_shot", "samba_magic_feet", "polar_rapid_turn", "cross_save" }, comboSkillIds = new List<string>(),
                attackAggression = 1.01f, defenseAggression = 1.0f, passingPreference = 0.98f, shootingPreference = 0.95f, dribblePreference = 1.22f, pressingPreference = 0.95f, formationDiscipline = 0.9f, counterAttackPreference = 0.98f,
                battleArrayIds = new List<string>() });
            list.Add(new GGOTeamDef { teamId = "lions", displayName = "英格兰三狮队", shortName = "三狮", englishName = "ENGLAND LIONS", teamLogoText = "狮", colorHex = "#E8E8E8", secondaryColorHex = "#C8102E",
                description = "传统英式足球风格，擅长长传、弧线球和团队配合，具有完整的攻防体系；特色战阵 弯月围城、镜像弯月围城。", isOpponent = false, coachId = "pending", playStyle = "控球型 · 团队型", unlockCondition = "默认解锁（第一批扩展）", sourceStatus = "原作明确（队名/球员/号码/技能/战阵名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "lions_shihou", "lions_xinyue", "lions_chuanyunjian", "lions_chengbao", "lions_jintang" },
                defaultFormationId = "lions_lunar_siege", formationIds = new List<string> { "lions_lunar_siege", "lions_mirror_lunar" },
                tacticIds = new List<string>(genericTactics) { "LunarSiege", "MirrorLunarSiege" },
                skillIds = new List<string> { "crescent_long_pass", "inner_crescent_shot", "crescent_intercept", "crescent_shot", "full_crescent_sweep", "half_crescent_pass", "crescent_sweep_kick", "outer_crescent_shot", "crescent_save" }, comboSkillIds = new List<string>(),
                attackAggression = 1f, defenseAggression = 1.02f, passingPreference = 1.18f, shootingPreference = 1f, dribblePreference = 0.9f, pressingPreference = 1f, formationDiscipline = 1.15f, counterAttackPreference = 0.9f,
                battleArrayIds = new List<string> { "lions_crescent_siege", "lions_mirror_siege" } });

            // ===== V0.5 阶段3 第二批：阿根廷探戈队（原作第四章 4.3）=====
            list.Add(new GGOTeamDef { teamId = "tango", displayName = "阿根廷探戈队", shortName = "探戈", englishName = "ARGENTINA TANGO", teamLogoText = "探", colorHex = "#6FA8FF", secondaryColorHex = "#E8E8E8",
                description = "技术全面、强调攻守平衡，以玫瑰和藤蔓类技术为特色；特色战术 探戈玫瑰阵、花瓣绽放。", isOpponent = false, coachId = "pending", playStyle = "技巧型 · 攻守平衡", unlockCondition = "默认解锁（第二批扩展）", sourceStatus = "原作明确（队名/球员/号码/技能/战术名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "tango_core", "tango_jiandao", "tango_shujian", "tango_tengman", "tango_jingji" },
                defaultFormationId = "tango_rose", formationIds = new List<string> { "tango_rose", "tango_bloom" },
                tacticIds = new List<string>(genericTactics) { "TangoRose", "TangoBloom" },
                skillIds = new List<string> { "rose_dribble", "rose_poison_vine_intercept", "pollen_shot", "poison_vine_intercept", "poison_vine_pass" }, comboSkillIds = new List<string>(),
                attackAggression = 1.0f, defenseAggression = 1.0f, passingPreference = 1.1f, shootingPreference = 1.0f, dribblePreference = 1.15f, pressingPreference = 1.0f, formationDiscipline = 1.05f, counterAttackPreference = 1.0f,
                battleArrayIds = new List<string> { "tango_rose_array", "tango_bloom_array" } });

            // ===== V0.5 阶段3 第二批：日本飞鸟队（原作第四章 4.4）=====
            list.Add(new GGOTeamDef { teamId = "flying_bird", displayName = "日本飞鸟队", shortName = "飞鸟", englishName = "JAPAN FLYING BIRD", teamLogoText = "飞", colorHex = "#F2F2F2", secondaryColorHex = "#D94A4A",
                description = "强调快速移动，具有明显的剑道动作风格，以天鸟系列技能为核心；隼为攻防兼备的核心自由人。", isOpponent = false, coachId = "pending", playStyle = "速度型 · 技巧型", unlockCondition = "默认解锁（第二批扩展）", sourceStatus = "原作明确（队名/球员/号码/技能）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "flying_bird_hayabusa", "flying_bird_yingzhua", "flying_bird_fenghuang", "flying_bird_tianhuo", "flying_bird_tieyu" },
                defaultFormationId = "flying_bird_swift", formationIds = new List<string> { "flying_bird_swift", "flying_bird_wings" },
                tacticIds = new List<string>(genericTactics),
                skillIds = new List<string> { "sky_bird_spread", "sky_bird_glide", "kendo_combo_wave", "sky_bird_slash" }, comboSkillIds = new List<string>(),
                attackAggression = 1.05f, defenseAggression = 0.95f, passingPreference = 1.0f, shootingPreference = 1.05f, dribblePreference = 1.2f, pressingPreference = 1.05f, formationDiscipline = 0.95f, counterAttackPreference = 1.1f,
                battleArrayIds = new List<string>() });

            // ===== V0.5 阶段3 第二批：新加坡多哈哥队（原作第四章 4.5）=====
            list.Add(new GGOTeamDef { teamId = "doha", displayName = "新加坡多哈哥队", shortName = "多哈哥", englishName = "SINGAPORE DOHA", teamLogoText = "多", colorHex = "#E8A33D", secondaryColorHex = "#4A2C2A",
                description = "偏向全力进攻，具有狮子主题的技能组合，强调高空争顶和团队配合；组合技能 火狮爪阵（电极/青石/汉雷）。", isOpponent = false, coachId = "pending", playStyle = "进攻型 · 团队型", unlockCondition = "默认解锁（第二批扩展）", sourceStatus = "原作明确（队名/球员/号码/技能/组合名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "doha_dianji", "doha_qingshi", "doha_hanlei", "doha_huoyan", "doha_dongjie" },
                defaultFormationId = "doha_lion_claw", formationIds = new List<string> { "doha_lion_claw", "doha_twin_lion" },
                tacticIds = new List<string>(genericTactics),
                skillIds = new List<string> { "lion_claw_intercept", "fire_lion_header", "fire_lion_claw_formation" }, comboSkillIds = new List<string> { "fire_lion_claw_formation" },
                attackAggression = 1.15f, defenseAggression = 0.9f, passingPreference = 1.0f, shootingPreference = 1.15f, dribblePreference = 0.95f, pressingPreference = 1.05f, formationDiscipline = 0.95f, counterAttackPreference = 1.0f,
                battleArrayIds = new List<string>() });

            // ===== V0.5 阶段3 第二批：浅三亚修罗门队（原作第四章 4.6）=====
            list.Add(new GGOTeamDef { teamId = "shura", displayName = "浅三亚修罗门队", shortName = "修罗门", englishName = "SHURA GATE", teamLogoText = "修", colorHex = "#7A3FB8", secondaryColorHex = "#1B1B2F",
                description = "以复刻为核心、克隆球员为特色的技巧型球队；幽灵系列与黑暗系列技能，特色战术 幽灵战阵。", isOpponent = false, coachId = "pending", playStyle = "技巧型 · 复制型", unlockCondition = "默认解锁（第二批扩展）", sourceStatus = "原作明确（队名/球员/技能/幽灵战阵）；领队/控制者/号码/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "shura_fuke", "shura_clone_satellite", "shura_clone_dynamo", "shura_clone_titan", "shura_clone_shadow", "shura_clone_swift", "shura_clone_shield" },
                defaultFormationId = "shura_ghost", formationIds = new List<string> { "shura_ghost", "shura_mirror" },
                tacticIds = new List<string>(genericTactics) { "ShuraGhost" },
                skillIds = new List<string> { "copy_technique", "ghost_dribble", "ghost_flame_shot", "ghost_shot", "dark_gravity_dribble", "dark_omni_intercept", "dark_chariot_tackle", "dark_zero_angle_shot", "dark_afterimage_save", "dark_shield" }, comboSkillIds = new List<string>(),
                attackAggression = 1.05f, defenseAggression = 1.0f, passingPreference = 1.05f, shootingPreference = 1.05f, dribblePreference = 1.15f, pressingPreference = 1.0f, formationDiscipline = 0.95f, counterAttackPreference = 1.05f,
                battleArrayIds = new List<string> { "shura_ghost_array" } });

            // ===== V0.5 阶段3 第二批：神盾队（原作第三章 3.4）=====
            list.Add(new GGOTeamDef { teamId = "shen_dun", displayName = "神盾队", shortName = "神盾", englishName = "SHEN DUN", teamLogoText = "盾", colorHex = "#2FD4E0", secondaryColorHex = "#E8E8E8",
                description = "稳守突击、防守能力强、擅长反击；领队为杨氏五兄弟；特色战术 精密防守、高空战术。战盾为神盾队出身、后加入赤足队的共享战卡，不复制成长数据。", isOpponent = false, coachId = "pending", playStyle = "防守型 · 反击型", unlockCondition = "默认解锁（第二批扩展）", sourceStatus = "原作明确（队名/球员/号码/特点/战术名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "shen_dun_air_boss", "chizu_shield", "shen_dun_block", "shen_dun_intercept", "shen_dun_yujun", "shen_dun_break" },
                defaultFormationId = "shen_dun_fortress", formationIds = new List<string> { "shen_dun_fortress", "shen_dun_high_ball" },
                tacticIds = new List<string>(genericTactics) { "ShenDunPrecision", "ShenDunHighBall" },
                skillIds = new List<string> { "divine_shield" }, comboSkillIds = new List<string>(),
                attackAggression = 0.9f, defenseAggression = 1.2f, passingPreference = 1.0f, shootingPreference = 0.95f, dribblePreference = 0.85f, pressingPreference = 1.1f, formationDiscipline = 1.2f, counterAttackPreference = 1.15f,
                battleArrayIds = new List<string> { "shen_dun_precision_defense", "shen_dun_high_ball_tactic" } });

            // ===== V0.5 阶段3 第一部扩展：一清队（原作第三章 3.2）=====
            list.Add(new GGOTeamDef { teamId = "yiqing", displayName = "一清队", shortName = "一清", englishName = "YIQING", teamLogoText = "清", colorHex = "#3A7BD5", secondaryColorHex = "#E8E8E8",
                description = "全国大赛四强球队，由连城指挥；战术执行力强，擅长长传和团队配合，拥有异漩涡系列技能。", isOpponent = false, coachId = "pending", playStyle = "团队型 · 长传型", unlockCondition = "默认解锁（第一部扩展）", sourceStatus = "原作明确（队名/球员/号码/技能）；领队连城/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "yiqing_leiting", "yiqing_tianwang", "yiqing_xuanfeng", "yiqing_xunlei", "yiqing_fanshe" },
                defaultFormationId = "yiqing_vortex", formationIds = new List<string> { "yiqing_vortex", "yiqing_longpass" },
                tacticIds = new List<string>(genericTactics),
                skillIds = new List<string> { "vortex_shot", "vortex_pass" }, comboSkillIds = new List<string>(),
                attackAggression = 1.0f, defenseAggression = 1.0f, passingPreference = 1.15f, shootingPreference = 1.0f, dribblePreference = 0.95f, pressingPreference = 1.0f, formationDiscipline = 1.1f, counterAttackPreference = 1.0f,
                battleArrayIds = new List<string>() });

            // ===== V0.5 阶段3 第一部扩展：魔法幻影闪闪队（原作第三章 3.5）=====
            list.Add(new GGOTeamDef { teamId = "phantom", displayName = "魔法幻影闪闪队", shortName = "魔法幻影", englishName = "MAGIC PHANTOM", teamLogoText = "幻", colorHex = "#B05AD6", secondaryColorHex = "#FF9F43",
                description = "身体接触较多、比赛风格强硬、具有较多犯规倾向；火石/火花双翼锋以闪星射球为特色；特色战阵 掩眼法、闪闪攻击、三人挡车。", isOpponent = false, coachId = "pending", playStyle = "强硬型 · 身体对抗型", unlockCondition = "默认解锁（第一部扩展）", sourceStatus = "原作明确（队名/球员/号码/技能/战阵名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "phantom_huoshi", "phantom_huohua", "phantom_hongzha", "phantom_huihuai", "phantom_wushi" },
                defaultFormationId = "phantom_illusion", formationIds = new List<string> { "phantom_illusion", "phantom_spark" },
                tacticIds = new List<string>(genericTactics) { "PhantomIllusion", "PhantomSparkAttack", "PhantomThreeBlock" },
                skillIds = new List<string> { "starlight_shot" }, comboSkillIds = new List<string>(),
                attackAggression = 1.05f, defenseAggression = 1.05f, passingPreference = 0.95f, shootingPreference = 1.05f, dribblePreference = 1.0f, pressingPreference = 1.1f, formationDiscipline = 0.85f, counterAttackPreference = 1.0f,
                battleArrayIds = new List<string> { "phantom_veil", "phantom_spark_attack", "phantom_three_block" } });

            // ===== V0.5 阶段3 第一部扩展：飞轮队（原作第三章 3.6）=====
            list.Add(new GGOTeamDef { teamId = "wheel", displayName = "飞轮队", shortName = "飞轮", englishName = "FLYWHEEL", teamLogoText = "轮", colorHex = "#2FAE8F", secondaryColorHex = "#E8E8E8",
                description = "善于逆境作战、比赛落后时仍能保持冷静、擅长分析对手；复刻的复刻术是球队最重要特色；特色战阵 沉角。", isOpponent = false, coachId = "pending", playStyle = "分析型 · 逆境反击型", unlockCondition = "默认解锁（第一部扩展）", sourceStatus = "原作明确（队名/球员/号码/技能/战阵名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "wheel_fuke", "wheel_lieying", "wheel_shentou", "wheel_zhanfu", "wheel_tiemian" },
                defaultFormationId = "wheel_corner", formationIds = new List<string> { "wheel_corner", "wheel_counter" },
                tacticIds = new List<string>(genericTactics) { "WheelCorner" },
                skillIds = new List<string> { "wheel_copy_technique" }, comboSkillIds = new List<string>(),
                attackAggression = 1.0f, defenseAggression = 1.0f, passingPreference = 1.05f, shootingPreference = 1.0f, dribblePreference = 1.05f, pressingPreference = 1.0f, formationDiscipline = 1.05f, counterAttackPreference = 1.1f,
                battleArrayIds = new List<string> { "wheel_sunken_corner" } });

            // ===== V0.5 阶段3 第一部扩展：军狼队（原作第三章 3.7）=====
            list.Add(new GGOTeamDef { teamId = "wolf", displayName = "军狼队", shortName = "军狼", englishName = "ARMY WOLF", teamLogoText = "狼", colorHex = "#6B7A8F", secondaryColorHex = "#D9D9D9",
                description = "军事化纪律、严格执行战术、强调整体进攻、擅长远距离攻击；特色战阵 诺曼底战阵、狙击轨迹战阵。", isOpponent = false, coachId = "pending", playStyle = "纪律型 · 远射型", unlockCondition = "默认解锁（第一部扩展）", sourceStatus = "原作明确（队名/球员/号码/技能/战阵名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "wolf_zhongpao", "wolf_siling", "wolf_daodan", "wolf_yulei", "wolf_leida" },
                defaultFormationId = "wolf_normandy", formationIds = new List<string> { "wolf_normandy", "wolf_sniper" },
                tacticIds = new List<string>(genericTactics) { "WolfNormandy", "WolfSniperTrajectory" },
                skillIds = new List<string> { "sniper_shot", "sniper_pass", "sniper_trajectory", "missile_shot", "torpedo_shot" }, comboSkillIds = new List<string>(),
                attackAggression = 1.05f, defenseAggression = 1.0f, passingPreference = 1.1f, shootingPreference = 1.15f, dribblePreference = 0.9f, pressingPreference = 1.0f, formationDiscipline = 1.2f, counterAttackPreference = 1.0f,
                battleArrayIds = new List<string> { "wolf_normandy_array", "wolf_sniper_array" } });

            // ===== V0.5 阶段3 第一部扩展：大黄蜂队（原作第三章 3.3）=====
            list.Add(new GGOTeamDef { teamId = "hornet", displayName = "大黄蜂队", shortName = "大黄蜂", englishName = "HORNETS", teamLogoText = "蜂", colorHex = "#F5C518", secondaryColorHex = "#1B1B1B",
                description = "快速进攻型，以蜂群方式连续冲击对方防线，强调锋线协作；核心组合技能 蜂群迭影射球/三人蜂群迭影射球；特色战阵 蜂群Z战阵、蜂群三角攻击、蜂群三角阵。", isOpponent = false, coachId = "pending", playStyle = "快速进攻型 · 蜂群协作型", unlockCondition = "默认解锁（第一部扩展）", sourceStatus = "原作明确（队名/球员/号码/技能/战阵名）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "hornet_chongfeng", "hornet_lengfeng", "hornet_pofeng", "hornet_cizhen", "hornet_fengchao" },
                defaultFormationId = "hornet_triangle", formationIds = new List<string> { "hornet_triangle", "hornet_z" },
                tacticIds = new List<string>(genericTactics) { "HornetZ", "HornetTriangleAttack", "HornetTriangleFormation" },
                skillIds = new List<string> { "swarm_shadow_shot", "swarm_triple_shadow_shot", "hornet_sting" }, comboSkillIds = new List<string> { "swarm_triple_shadow_shot" },
                attackAggression = 1.15f, defenseAggression = 0.95f, passingPreference = 1.05f, shootingPreference = 1.1f, dribblePreference = 1.05f, pressingPreference = 1.1f, formationDiscipline = 0.95f, counterAttackPreference = 1.1f,
                battleArrayIds = new List<string> { "hornet_z_array", "hornet_triangle_attack", "hornet_triangle_formation" } });

            // ===== V0.5 阶段3 第一部扩展：恶魔之名队（原作第三章 3.8）=====
            list.Add(new GGOTeamDef { teamId = "demon", displayName = "恶魔之名队", shortName = "恶魔之名", englishName = "DEMON NAME", teamLogoText = "魔", colorHex = "#8B1E3F", secondaryColorHex = "#1B1B1B",
                description = "世界级强队，训练强度极高，攻守兼备，球员具有很强的身体素质和比赛能力；黑帝为多技能顶级前锋。", isOpponent = false, coachId = "pending", playStyle = "全能型 · 世界级强队", unlockCondition = "默认解锁（第一部扩展）", sourceStatus = "原作明确（队名/球员/号码/技能）；领队/控制者/具体阵型/数值为待核实或游戏设计建议", isUnlocked = true,
                playerIds = new List<string> { "demon_heidi", "demon_jianmie", "demon_baopo", "demon_pohuai", "demon_gaishitaibao" },
                defaultFormationId = "demon_dragon", formationIds = new List<string> { "demon_dragon", "demon_shadow" },
                tacticIds = new List<string>(genericTactics),
                skillIds = new List<string> { "demon_dragon_shot", "demon_dragon_dribble", "demon_eye_shot", "demon_flame_shot", "demon_arc_shot", "demon_stealth_intercept", "demon_shadow_dribble", "demon_scythe_kick", "demon_double_scythe_kick", "demon_destruction_impact" }, comboSkillIds = new List<string>(),
                attackAggression = 1.2f, defenseAggression = 1.15f, passingPreference = 1.05f, shootingPreference = 1.2f, dribblePreference = 1.15f, pressingPreference = 1.1f, formationDiscipline = 1.05f, counterAttackPreference = 1.05f,
                battleArrayIds = new List<string>() });

            // ===== 后续阶段球队：仅显示锁定状态，不生成虚构球员/技能 =====
            void Locked(string id, string name, string en, string logo, string color, string secondary, string note)
            {
                list.Add(new GGOTeamDef { teamId = id, displayName = name, shortName = name.Replace("队", ""), englishName = en, teamLogoText = logo, colorHex = color, secondaryColorHex = secondary,
                    description = "后续阶段扩展球队，资料核实中，暂不可选。", isOpponent = false, coachId = "pending", playStyle = "待核实", unlockCondition = "后续阶段开放（需核实原作阵容/技能/领队）", sourceStatus = note, isUnlocked = false,
                    playerIds = new List<string>(), defaultFormationId = "", formationIds = new List<string>(), tacticIds = new List<string>(), skillIds = new List<string>(), comboSkillIds = new List<string>(), battleArrayIds = new List<string>() });
            }
            return list;
        }
    }
}
