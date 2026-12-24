using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace GGO
{
    public partial class GGOApp
    {
        public void BuildSetup()
        {
            EnsureView(); // V0.7.11：进入部署时按需构建 3D 视图（主菜单不预构建）
            engine = null; CurrentScreen = Screen.Setup; paused = false; reportShown = false;
            CloseTeamSelect();
            if (gameRoot != null) Destroy(gameRoot.gameObject); gameRoot = null;
            if (setupRoot != null) Destroy(setupRoot.gameObject);
            if (overlayRoot != null) Destroy(overlayRoot.gameObject); overlayRoot = null;
            setupRoot = GGOUiKit.Stretch("SetupRoot", rootUi, 0, 0, 0, 0); builtSetup = true;
            var myTeam = db.Team(playerTeamIdChoice) ?? db.Team("chizu");
            var oppTeam = db.Team(opponentTeamIdChoice) ?? db.Team("baiyasi");
            GGOUiKit.Fill(setupRoot, "Backdrop", 0, 0, 0, 0, new Color(0.02f, 0.035f, 0.05f, 0.28f));
            // 顶部品牌条
            var topBar = GGOUiKit.Fill(setupRoot, "TopBar", 0, 0, 0, 842, new Color(0.025f, 0.045f, 0.065f, 0.96f));
            GGOUiKit.Img(setupRoot, "TopAccent", 0, 0, 0, 0, 1600, 3, CGold, false).rectTransform.anchoredPosition = new Vector2(0, 842);
            GGOUiKit.Txt(setupRoot, "Brand", "GGO · 超智能足球", 0, 0.5f, 28, 0, 360, 44, 30, CGold, TextAnchor.MiddleLeft, FontStyle.Normal);
            GGOUiKit.Txt(setupRoot, "BrandSub", "掌 上 战 术 竞 技   /   U N I T Y   3 D   ·   原 作 机 制 还 原 型", 0, 0.5f, 352, 0, 480, 30, 14, new Color(0.62f, 0.75f, 0.82f), TextAnchor.MiddleLeft);
            GGOUiKit.Btn(topBar.transform, "TeamSelectBtn", "我方：" + myTeam.displayName, 1, 0.5f, -560, 0, 160, 32, () => ShowTeamSelectOverlay(false), CBtn, 13, CAccent);
            GGOUiKit.Btn(topBar.transform, "OppSelectBtn", "对手：" + oppTeam.displayName, 1, 0.5f, -392, 0, 160, 32, () => ShowTeamSelectOverlay(true), CBtn, 13, GGOUiKit.Baiyasi);
            GGOUiKit.Txt(topBar.transform, "StageBanner", "V0.3 多球队 · 赛前部署", 1, 0.5f, -24, 0, 200, 30, 14, CAccent, TextAnchor.MiddleRight);

            // ===== 左侧：领队 + 模式 + 时长 =====
            var left = GGOUiKit.Img(setupRoot, "LeaderPanel", 0, 0.5f, 24, -12, 390, 720, CBg);
            GGOUiKit.Img(left.transform, "LCorner", 1, 1, -10, -4, 120, 4, CGold, false);
            GGOUiKit.Txt(left.transform, "Title", "01  选择领队", 0, 1, 20, -12, 260, 32, 23, CGold, TextAnchor.UpperLeft, FontStyle.Normal);
            GGOUiKit.Txt(left.transform, "Sub", "领队通过耳机下达指令；球员按自己的 AI 理解后自主执行。不同领队影响战术倾向、球员行为与人机合一同步。", 0, 1, 20, -46, 352, 42, 12, new Color(0.63f, 0.74f, 0.79f));
            string[] leaderIds = { "gao_xun", "jian_aoni", "hua_wang", "fei_bao", "mao_mao", "yang_cong" };
            float ly = -88f;
            foreach (var lid in leaderIds)
            {
                var l = db.Leader(lid); var b = GGOUiKit.Btn(left.transform, "Leader_" + lid, "", 0, 1, 16, ly, 358, 58, () => { leaderIdChoice = lid; RebuildSetup(); }, new Color(0.075f, 0.12f, 0.16f, 0.95f));
                GGOUiKit.Img(b.transform, "Stripe", 0, 0.5f, 6, 0, 5, 42, GGOUiKit.Hex(l.colorHex), false);
                GGOUiKit.Txt(b.transform, "Name", l.displayName, 0, 1, 22, -4, 120, 26, 20, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(b.transform, "Style", l.style, 0, 1, 118, -8, 236, 22, 12, GGOUiKit.Hex(l.colorHex), TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(b.transform, "Desc", lid == "gao_xun" ? "强攻 · 逆境反击 · 与潜龙人机合一" : lid == "jian_aoni" ? "防守稳定 · 核能/影眼 · 人机合一" : lid == "hua_wang" ? "高速进攻 · 流星 · 冒险机会主义" : lid == "fei_bao" ? "稳健后防 · 铁甲 · 防守部署" : lid == "mao_mao" ? "组织支援 · 疾电 · 能源管理" : "战盾控制者 · 信心机制 · 神盾/逆转传球", 0, 1, 22, -30, 330, 22, 11, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
                bool sel = leaderIdChoice == lid; if (sel) GGOUiKit.Bg(b).color = new Color(0.2f, 0.27f, 0.26f, 0.98f); GGOUiKit.Img(b.transform, "SelBar", 1, 0.5f, -8, 0, 4, 46, GGOUiKit.Hex(l.colorHex), false);
                ly -= 62f;
            }
            GGOUiKit.Txt(left.transform, "Sec2", "02  比赛模式与时长", 0, 1, 20, -466, 300, 26, 19, CGold, TextAnchor.UpperLeft);
            var m1 = GGOUiKit.Btn(left.transform, "ModeExh", "AI 对战 · 完整赛", 0, 1, 18, -498, 176, 36, () => { setupMode = GGOMatchMode.Exhibition; RebuildSetup(); }, CBtn, 15); var m2 = GGOUiKit.Btn(left.transform, "ModePractice", "自由练习 · 5v1 训练", 0, 1, 200, -498, 176, 36, () => { setupMode = GGOMatchMode.Practice; RebuildSetup(); }, CBtn, 15);
            if (setupMode == GGOMatchMode.Exhibition) { GGOUiKit.Bg(m1).color = CBtnHot; GGOUiKit.LabelOf(m1).color = CGold; } else { GGOUiKit.Bg(m2).color = CBtnHot; GGOUiKit.LabelOf(m2).color = CGold; }
            GGOUiKit.Txt(left.transform, "LenLabel", "每半场时长（实际秒数 ×2 半场）", 0, 1, 20, -544, 330, 22, 12, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            float[] lens = { 30f, 45f, 90f }; string[] lnames = { "2×30s 快节奏", "2×45s 标准", "2×90s 耐力" }; float lx = 18f;
            for (int i = 0; i < 3; i++) { float val = lens[i]; var b = GGOUiKit.Btn(left.transform, "Len" + i, lnames[i], 0, 1, lx, -568, 116, 32, () => { halfSecondsChoice = val; RebuildSetup(); }, CBtn, 12); if (Mathf.Approximately(halfSecondsChoice, val)) { GGOUiKit.Bg(b).color = CBtnHot; GGOUiKit.LabelOf(b).color = CGold; } lx += 120f; }
            GGOUiKit.Txt(left.transform, "Tips", "原作规则还原 · V0.3 多球队\n· 战台 10.8 × 7.05 × 0.70 m，草皮 10.0 × 6.25 m，两侧各 5 个战箱插槽\n· 领队耳机指令 → 球员自主 AI 理解执行\n· 绝招/组合/人机合一/战阵均为真实比赛效果\n· 资料不足球员/球队保留扩展字段并标注待核实", 0, 1, 20, -612, 352, 96, 11, new Color(0.55f, 0.68f, 0.74f));

            // ===== 中间：赤足队战卡 + 战箱 + 阵型 =====
            var mid = GGOUiKit.Img(setupRoot, "RosterPanel", 0.5f, 0.5f, -8, -12, 760, 720, CBg);
            GGOUiKit.Txt(mid.transform, "Title", "03  配置球员 · " + myTeam.displayName + "战卡 / GGO 战箱", 0, 1, 20, -12, 700, 32, 23, CGold, TextAnchor.UpperLeft);
            GGOUiKit.Txt(mid.transform, "Sub", "点选战卡查看原作身份/属性/绝招/成长；点击「装入战箱」或下方战箱插槽完成赛前配置（6 选 5，门将需在场）。", 0, 1, 20, -46, 720, 22, 12, new Color(0.63f, 0.74f, 0.79f), TextAnchor.UpperLeft, FontStyle.Normal, false);
            float cx = 16f;
            for (int i = 0; i < myTeam.playerIds.Count && i < 7; i++)
            {
                string pid = myTeam.playerIds[i]; var card = db.Card(pid);
                if (card == null) continue;
                bool inBox = starters.Contains(pid);
                bool sel = selectedRosterCardId == pid;
                var b = GGOUiKit.Btn(mid.transform, "Card_" + pid, "", 0, 1, cx, -76, 102, 140, () => { selectedRosterCardId = pid; RebuildSetup(); }, inBox ? new Color(0.11f, 0.19f, 0.22f, 0.98f) : new Color(0.065f, 0.09f, 0.11f, 0.9f));
                if (sel) GGOUiKit.Bg(b).color = new Color(0.24f, 0.31f, 0.3f, 1f);
                Color ac = view != null ? view.GetAccent(pid) : Color.white;
                GGOUiKit.Img(b.transform, "TopBar", 0, 1, 0, 0, 102, 4, ac, false);
                GGOUiKit.Txt(b.transform, "Num", "#" + card.NumberLabel, 0, 1, 9, -8, 88, 30, 25, ac, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(b.transform, "Pos", card.position, 0.5f, 1, 32, -16, 36, 22, 13, GGOUiKit.Dim, TextAnchor.UpperRight, FontStyle.Normal, false);
                GGOUiKit.Txt(b.transform, "Name", card.displayName, 0.5f, 0.5f, 0, 4, 96, 34, 24, GGOUiKit.Text, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(b.transform, "Type", card.playerType, 0.5f, 0, 0, 28, 98, 22, 12, GGOUiKit.Dim, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(b.transform, "State", inBox ? "● 已装入" : (card.isLateJoin ? "○ 后期加入" : "○ 未装入"), 0.5f, 0, 0, 8, 100, 22, 12, inBox ? GGOUiKit.Good : GGOUiKit.Dim, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                cx += 106f;
            }
            GGOUiKit.Txt(mid.transform, "BoxTitle", myTeam.displayName + "战箱插槽  ·  点击已装入战箱可卸下（点候补战卡后自动替换）", 0, 1, 20, -224, 730, 22, 13, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
            for (int i = 0; i < 5; i++)
            {
                int idx = i; string pid = i < starters.Count ? starters[i] : null; var card = pid != null ? db.Card(pid) : null;
                var b = GGOUiKit.Btn(mid.transform, "BoxSlot" + i, "", 0, 1, 18 + i * 145f, -252, 136, 78, () => { if (idx < starters.Count) { starters.RemoveAt(idx); boxInserted[idx] = false; SyncBoxFlag(); RebuildSetup(); } }, pid != null ? new Color(0.18f, 0.15f, 0.11f, 0.96f) : new Color(0.06f, 0.085f, 0.1f, 0.8f));
                GGOUiKit.Txt(b.transform, "Slot", $"BOX {i + 1}", 0, 1, 9, -5, 100, 18, 11, GGOUiKit.Amber, TextAnchor.UpperLeft, FontStyle.Normal, false);
                if (card != null) { GGOUiKit.Txt(b.transform, "PName", card.displayName, 0, 1, 9, -22, 80, 30, 22, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false); GGOUiKit.Txt(b.transform, "PInfo", $"#{card.NumberLabel} {card.position} · {card.generation}", 0, 0, 9, 8, 122, 20, 11, GGOUiKit.Dim, TextAnchor.LowerLeft, FontStyle.Normal, false); }
                else GGOUiKit.Txt(b.transform, "Empty", "空槽 · 待装入", 0.5f, 0.5f, 0, -4, 120, 24, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            }
            // 选中战卡详情
            string showId = selectedRosterCardId ?? (starters.Count > 0 ? starters[0] : (myTeam.playerIds.Count > 0 ? myTeam.playerIds[0] : "chizu_myth")); var sc = db.Card(showId);
            if (sc != null)
            {
                var detail = GGOUiKit.Img(mid.transform, "CardDetail", 0, 1, 16, -340, 728, 250, new Color(0.05f, 0.085f, 0.11f, 0.92f));
                GGOUiKit.Txt(detail.transform, "DName", $"#{sc.NumberLabel} {sc.displayName}", 0, 1, 14, -6, 300, 32, 26, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(detail.transform, "DNameEn", sc.englishName.ToUpper(), 0, 1, 15, -34, 300, 18, 11, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(detail.transform, "DInfo", $"{sc.position} · {sc.playerType} · {sc.generation} · 控制者 {LeaderName(sc.controllerId)} · {(sc.isCore ? "核心" : (sc.isLateJoin ? "后期加入" : "待核实"))}", 0, 1, 180, -12, 400, 22, 12, CGold, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(detail.transform, "DPersona", $"“{sc.personalityTitle}” — {sc.personalityDescription}", 0, 1, 14, -54, 560, 32, 11, new Color(0.7f, 0.8f, 0.84f));
                var attrs = new (string key, string label)[] { ("shooting", "射门"), ("passing", "传球"), ("speed", "速度"), ("dribbling", "盘带"), ("defense", "防守"), ("interception", "拦截"), ("goalkeeping", "扑救"), ("tacticalAwareness", "战术"), ("acceleration", "爆发"), ("strength", "力量"), ("agility", "灵活"), ("ballControl", "控球"), ("shotAccuracy", "射准"), ("passAccuracy", "传准"), ("tackling", "抢断"), ("reaction", "反应"), ("jumping", "弹跳"), ("stamina", "体能"), ("recovery", "恢复") };
                for (int i = 0; i < attrs.Length; i++)
                {
                    int col = i % 5, row = i / 5; float ax = 14 + col * 141f, ay = -90 - row * 21f; float v = sc.GetAttribute(attrs[i].key);
                    GGOUiKit.Txt(detail.transform, "Al" + i, attrs[i].label, 0, 1, ax, ay, 36, 16, 11, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
                    var bar = GGOUiKit.Img(detail.transform, "Ab" + i, 0, 1, ax + 36, ay - 5, 68, 5, new Color(0.15f, 0.22f, 0.26f, 0.95f)); GGOUiKit.Img(bar.transform, "f", 0, 0.5f, 0, 0, 68 * Mathf.Clamp01(v / 100f), 5, v >= 85 ? CGold : v >= 70 ? CAccent : new Color(0.55f, 0.68f, 0.75f), false);
                    GGOUiKit.Txt(detail.transform, "Av" + i, ((int)v).ToString(), 0, 1, ax + 106, ay, 28, 16, 10, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false);
                }
                var skills = db.skills.FindAll(s => s.ownerPlayerIds.Contains(sc.playerId) || s.comboParticipants.Contains(sc.playerId));
                var sb = new StringBuilder(); int maxShow = 0;
                foreach (var s in skills) { if (maxShow >= 6) { sb.Append("…"); break; } string tag = s.skillType == GGOSkillType.Combo ? "组合" : s.skillType == GGOSkillType.HumanMachine ? "人机合一" : "专属"; sb.Append($"<color=#{ColorUtility.ToHtmlStringRGB(s.implementationStatus == GGOSkillStatus.Implemented ? CGold : GGOUiKit.Dim)}>{s.skillName}</color>［{tag}］ "); maxShow++; }
                GGOUiKit.Txt(detail.transform, "DSkills", "原作绝招：" + sb, 0, 1, 14, -178, 700, 20, 11, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(detail.transform, "DGrowth", $"成长：Lv.{sc.growth.level} · XP {sc.growth.xp:0}/{sc.growth.xpToNext:0} · 成长率 {sc.growth.growthRate:0.00} · 技能成长 {sc.skillGrowth.Count} 项 · 历史 {sc.matchHistory.Count} 场 · 本场回写：{(sc.growth.log.Count > 0 ? sc.growth.log[sc.growth.log.Count - 1].note : "暂无")}", 0, 1, 14, -200, 700, 18, 11, new Color(0.75f, 0.87f, 0.8f), TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(detail.transform, "DStatus", (sc.verificationStatus ?? "") + " · " + (sc.sourceNote ?? ""), 0, 1, 14, -220, 700, 18, 10, new Color(0.6f, 0.68f, 0.72f), TextAnchor.UpperLeft, FontStyle.Normal, false);
                bool isIn = starters.Contains(sc.playerId);
                string actionLabel = isIn ? "从战箱卸下" : (starters.Count >= 5 ? "替换入战箱" : "装入战箱");
                GGOUiKit.Btn(detail.transform, "ToggleBox", actionLabel, 1, 1, -10, -8, 140, 32, () => ToggleRoster(sc.playerId), isIn ? CBtn : new Color(0.42f, 0.28f, 0.1f, 0.96f), 13, isIn ? GGOUiKit.Text : CGold).name = "ToggleBox_" + sc.playerId;
            }
            // 阵型配置
            GGOUiKit.Txt(mid.transform, "FormTitle", "04  配置阵型（外场按位置适配 + 属性最佳适配自动落位）", 0, 1, 20, -598, 720, 22, 15, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
            float fx = 18f;
            foreach (var f in db.formations)
            {
                if (teamId(f) != playerTeamIdChoice) continue;
                string fid = f.formationId; bool sel = previewFormationId == fid;
                var b = GGOUiKit.Btn(mid.transform, "Form_" + fid, f.displayName + "  " + f.shape, 0, 1, fx, -624, 230, 36, () => { previewFormationId = fid; RebuildSetup(); }, sel ? CBtnHot : CBtn, 15, sel ? CGold : GGOUiKit.Text);
                fx += 240f;
            }
            var pf = db.Formation(previewFormationId);
            if (pf != null) GGOUiKit.Txt(mid.transform, "FormDesc", pf.description, 0, 1, 20, -666, 720, 20, 12, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            string validReason = ValidateStarters();
            bool valid = validReason == null;
            GGOUiKit.Txt(setupRoot, "Validation", valid ? $"✓ 战箱配置有效：{myTeam.displayName} 5/5 · 含门将 · 领队已选" : "✗ " + validReason, 0.5f, 0, 0, 58, 780, 24, 15, valid ? GGOUiKit.Good : GGOUiKit.Warn, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            var start = GGOUiKit.Btn(setupRoot, "StartMatch", "插入战箱完成 · 进入战台  →", 0.5f, 0, 0, 8, 560, 48, () => StartMatchFromSetup(), valid ? new Color(0.78f, 0.45f, 0.16f, 0.98f) : new Color(0.16f, 0.19f, 0.21f, 0.9f), 22, valid ? Color.white : GGOUiKit.Dim);
            GGOUiKit.SetBtn(start, valid, valid ? new Color(0.82f, 0.47f, 0.16f, 0.98f) : new Color(0.16f, 0.19f, 0.21f, 0.9f), valid ? Color.white : GGOUiKit.Dim);

            // ===== 右侧：3D 战台预览 + 对手 + 原作机制 =====
            var right = GGOUiKit.Img(setupRoot, "RightPanel", 1, 0.5f, -24, -12, 356, 720, CBg);
            GGOUiKit.Txt(right.transform, "Title", "战台实景 · 赛前预览", 0, 1, 20, -12, 316, 28, 19, CGold, TextAnchor.UpperLeft);
            var frame = GGOUiKit.Img(right.transform, "PreviewFrame", 0, 1, 16, -44, 324, 186, new Color(0.02f, 0.035f, 0.05f, 0.96f));
            var rawRt = GGOUiKit.Rect("Preview3D", frame.transform, 0, 1, 4, -4, 316, 178); var raw = rawRt.gameObject.AddComponent<RawImage>(); raw.texture = view != null ? view.PreviewRT : null; raw.color = Color.white; raw.raycastTarget = false;
            GGOUiKit.Txt(right.transform, "BoardNote", "3D 预览：战箱插入台边插槽，掌上机器人按阵型落位（" + myTeam.displayName + "视角）", 0, 1, 20, -234, 316, 20, 11, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            var opp = oppTeam;
            GGOUiKit.Txt(right.transform, "OppTitle", "对手情报 · " + (opp != null ? opp.displayName : ""), 0, 1, 20, -262, 316, 24, 16, GGOUiKit.Baiyasi, TextAnchor.UpperLeft);
            var ob = new StringBuilder(); if (opp != null)
                {
                    ob.Append($"风格：{opp.playStyle} · 领队：{LeaderName(opp.coachId)}\n");
                    foreach (var id in opp.playerIds) { var c = db.Card(id); if (c != null) ob.Append($"#{c.NumberLabel} {c.displayName} {c.position} · "); }
                    ob.Append("\n已知绝招：");
                    int shown = 0; foreach (var sid in opp.skillIds) { var sk = db.Skill(sid); if (sk != null && shown++ < 6) ob.Append(sk.skillName + " / "); }
                    ob.Append("\n资料不足球员不编造技能");
                }
            GGOUiKit.Txt(right.transform, "OppBody", ob.ToString(), 0, 1, 20, -288, 320, 84, 11, new Color(0.72f, 0.79f, 0.83f));
            GGOUiKit.Txt(right.transform, "RulesTitle", "原作机制已接入", 0, 1, 20, -386, 316, 24, 16, CAccent, TextAnchor.UpperLeft);
            GGOUiKit.Txt(right.transform, "RulesBody", "<color=#FFBE6B>耳机指令</color> 领队选择（含杨聪信心型）→ 底部 12 指令与 8 战术（热键 W S A D Shift C F G V B H J R Z 1-8）\n<color=#FFBE6B>专属绝招</color> 潜龙（火焰射球/滑浪移动…）、核能（全方位系列）、流星（引力盘球/双子星射球…）、铁甲（战车/军舰铲球…）、疾电（零角度射球/鲤鱼直体全旋…）、影眼（残影/魅影扑救）、战盾（神盾/逆转传球）、眼镜蛇（眼镜蛇盘球/魔蛇射球）\n<color=#FFBE6B>人机合一</color> 领队兼容+同步率+逆境；潜龙熔岩封阻/真空零点射球、核能强化版、影眼魅影扑救、铁甲流星锤（同步85）\n<color=#FFBE6B>战阵</color> 9 套原作战阵按站位/距离/球权/控球自动触发；AI 会主动靠拢战阵站位\n<color=#FFBE6B>成长</color> 等级属性成长/技能成长/战卡历史/战箱库；数值为游戏设计建议非官方", 0, 1, 20, -412, 320, 220, 11, new Color(0.7f, 0.79f, 0.84f));
            GGOUiKit.Btn(right.transform, "BoxLibraryBtn", "战箱库 / 战卡历史", 0, 0, 20, 54, 316, 34, ShowBoxLibrary, new Color(0.12f, 0.22f, 0.28f, 0.96f), 14, CAccent);
            GGOUiKit.Txt(right.transform, "Source", "资料来源：《超智能足球》GGO 设定文档 + 用户补充资料\n数值/参数为游戏设计建议（非官方），已标注待核实项", 0, 0, 20, 14, 320, 34, 10, new Color(0.5f, 0.6f, 0.66f));
            SyncSetupToView();
        }

        /// <summary>战箱库 / 战卡历史：展示每张战卡的战箱编号、与球员实体绑定状态、成长/技能成长/历史记录。</summary>
        public void ShowBoxLibrary()
        {
            if (boxLibraryRoot != null) { Destroy(boxLibraryRoot.gameObject); boxLibraryRoot = null; }
            if (setupRoot == null) return;
            boxLibraryRoot = GGOUiKit.Stretch("BoxLibraryRoot", setupRoot, 0, 0, 0, 0);
            GGOUiKit.Fill(boxLibraryRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.86f));
            var panel = GGOUiKit.Img(boxLibraryRoot, "Panel", 0.5f, 0.5f, 0, 0, 1160, 860, new Color(0.04f, 0.07f, 0.098f, 0.99f));
            GGOUiKit.Txt(panel.transform, "Title", "GGO 战箱库 · 战卡历史", 0, 1, 26, -16, 600, 38, 28, CGold, TextAnchor.UpperLeft);
            GGOUiKit.Txt(panel.transform, "Sub", "战箱与球员实体一一绑定（boxId ↔ playerId）；首发战箱已插入战台，候补/未激活战箱存放于战箱库。成长记录含等级属性成长、技能成长与比赛历史。", 0, 1, 28, -54, 1080, 22, 13, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            string[] heads = { "球队", "战箱编号", "球员", "位置", "状态", "等级/XP", "技能成长", "最近比赛历史" };
            float[] widths = { 70, 190, 120, 60, 110, 110, 190, 280 }; float hx = 28f;
            for (int c = 0; c < heads.Length; c++) { GGOUiKit.Txt(panel.transform, "h" + c, heads[c], 0, 1, hx, -88, widths[c], 20, 12, GGOUiKit.Amber, TextAnchor.MiddleCenter, FontStyle.Normal, false); hx += widths[c]; }
            for (int r = 0; r < db.cards.Count; r++)
            {
                var c = db.cards[r]; float ry = -108 - r * 30f;
                GGOUiKit.Img(panel.transform, "row" + r, 0, 1, 22, ry - 2, 1116, 28, new Color(0.07f, 0.11f, 0.14f, r % 2 == 0 ? 0.9f : 0.62f));
                bool starter = c.teamId == playerTeamIdChoice && starters.Contains(c.playerId);
                string status = c.teamId != playerTeamIdChoice ? "其他球队战箱" : starter ? "● 首发·已插入" : (c.isLateJoin ? "○ 候补·后期加入" : "○ 候补/未激活");
                string sg = c.skillGrowth.Count == 0 ? "—" : $"{c.skillGrowth[0].skillName} Lv.{c.skillGrowth[0].level}({c.skillGrowth[0].uses})" + (c.skillGrowth.Count > 1 ? $" 等{c.skillGrowth.Count}项" : "");
                string hist = c.matchHistory.Count == 0 ? "暂无" : $"{c.matchHistory[c.matchHistory.Count - 1].opponent} {c.matchHistory[c.matchHistory.Count - 1].scoreFor}:{c.matchHistory[c.matchHistory.Count - 1].scoreAgainst} · 评分 {c.matchHistory[c.matchHistory.Count - 1].rating:0.0}";
                string[] cells = { db.Team(c.teamId)?.displayName ?? c.teamId, c.boxId, $"#{c.NumberLabel} {c.displayName}", c.position, status, $"Lv.{c.growth.level} · {c.growth.xp:0}/{c.growth.xpToNext:0}", sg, hist };
                float cx = 28f;
                for (int col = 0; col < cells.Length; col++)
                {
                    Color cc = col == 2 ? (c.teamId == playerTeamIdChoice ? GGOUiKit.Text : new Color(0.83f, 0.79f, 0.98f)) : col == 4 ? (starter ? GGOUiKit.Good : GGOUiKit.Dim) : col == 6 ? CAccent : new Color(0.8f, 0.86f, 0.88f);
                    GGOUiKit.Txt(panel.transform, $"c{r}_{col}", cells[col], 0, 1, cx, ry + 5, widths[col], 20, col == 1 ? 10 : 11, cc, TextAnchor.MiddleCenter, FontStyle.Normal, false); cx += widths[col];
                }
            }
            GGOUiKit.Btn(panel.transform, "CloseBoxLibrary", "关闭战箱库", 0.5f, 0, 0, 18, 260, 42, () => { if (boxLibraryRoot != null) { Destroy(boxLibraryRoot.gameObject); boxLibraryRoot = null; } }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
        }
    }
}
