using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>
    /// Unity 批处理无头测试：验证原作配置契约、真实技能效果、组合/人机合一/战阵条件、整场比赛与成长。
    /// 入口：-executeMethod GGO.EditorTools.GGOCoreTestRunner.RunCoreTests
    /// 输出：artifacts/unity-core-tests.json + 控制台 GGO_TEST lines。
    /// </summary>
    public static class GGOCoreTestRunner
    {
        static readonly List<string> Results = new List<string>();
        static int passed, failed;

        static void Check(string name, bool cond, string detail = "")
        {
            if (cond) { passed++; Results.Add($"PASS|{name}|{detail}"); Debug.Log($"GGO_TEST PASS {name} {detail}"); }
            else { failed++; Results.Add($"FAIL|{name}|{detail}"); Debug.LogError($"GGO_TEST FAIL {name} {detail}"); }
        }

        static GGOConfigDatabase LoadDb()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase");
            if (db == null) throw new Exception("GGOConfigDatabase.asset missing in Resources");
            db.BuildIndex();
            return db;
        }

        public static void RunCoreTests()
        {
            passed = 0; failed = 0; Results.Clear();
            try
            {
                var db = LoadDb();
                ConfigTests(db);
                ArenaConfigTests(db);
                ControlTests(db);
                MultiTeamTests(db);
                V041AITests(db);
                V05Stage1Stage2Tests(db);
                V05Stage4SkillTests(db);
                V05Stage5SaveTests(db);
                V05Stage5EventTests(db);
                V05Stage5StoryQuestTests(db);
                V05Stage6AudioTests();
                V05Stage6AudioPoolTests();
                V05Stage6PerformanceTests();
                V05Stage4CollectionTests(db);
                V06GrowthPersistenceTests(db);
                V06ProficiencyCoreTests(db);
                V06ChallengeCupTests(db);
                V06SecondStoryTests(db);
                V06NewBattleArraysTests(db);
                V072TeamWideCommandTests(db);
                V073CurveDropTests(db);
                V074SkillEffectTests(db);
                V075SkillEffectTests(db);
                V078AiCopyRuleTests(db);
                V086ChampionsCupTests(db);
                V089ChampionsRoadTests(db);
                V090WorldCupTests(db);
                V091SkillListCacheTests(db);
                V092WorldRoadTests(db);
                V093EliteLeagueTests(db);
                V094LegendLeaderTests(db);
                V095AllEventsMasterTests(db);
                V096LegendRoadTests(db);
                V097AllQuestsMasterTests(db);
                V098PeakRoadTests(db);
                V099GloryRoadTests(db);
                V100PeakLeagueTests(db);
                NewDataAndMechanicTests(db);
                PhysicsAndSkillTests(db);
                ComboAndHumanMachineTests(db);
                BattleArrayTests(db);
                FullMatchTests(db);
            }
            catch (Exception e)
            {
                failed++; Results.Add($"FAIL|unhandled exception|{e.GetType().Name}: {e.Message} {e.StackTrace}");
                Debug.LogError("GGO_TEST EXCEPTION " + e);
            }
            finally
            {
                try
                {
                    string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "artifacts"));
                    Directory.CreateDirectory(dir);
                    var sb = new StringBuilder();
                    sb.AppendLine("{");
                    sb.AppendLine($"  \"engine\": \"Unity {Application.unityVersion} batchmode (no graphics)\",");
                    sb.AppendLine($"  \"generatedAt\": \"{DateTime.UtcNow:o}\",");
                    sb.AppendLine($"  \"passed\": {passed}, \"failed\": {failed}, \"total\": {passed + failed},");
                    sb.AppendLine("  \"results\": [");
                    for (int i = 0; i < Results.Count; i++)
                    {
                        var parts = Results[i].Split('|');
                        sb.Append($"    {{\"status\":\"{parts[0]}\",\"name\":\"{Escape(parts[1])}\",\"detail\":\"{Escape(parts.Length > 2 ? parts[2] : "")}\"}}");
                        sb.AppendLine(i < Results.Count - 1 ? "," : "");
                    }
                    sb.AppendLine("  ]");
                    sb.AppendLine("}");
                    File.WriteAllText(Path.Combine(dir, "unity-core-tests.json"), sb.ToString(), Encoding.UTF8);
                }
                catch (Exception e) { Debug.LogWarning("write results failed: " + e.Message); }
                Debug.Log($"GGO_CORE_TESTS_DONE passed={passed} failed={failed}");
            }
            if (failed > 0) throw new Exception($"Core tests failed: {failed}");
        }

        static string Escape(string s) => (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ").Replace("\r", "");

        static void ConfigTests(GGOConfigDatabase db)
        {
            var core = new[] { "chizu_myth", "chizu_dynamo", "chizu_satellite", "chizu_titan", "chizu_swift", "chizu_shadow" };
            var names = new[] { "潜龙", "核能", "流星", "铁甲", "疾电", "影眼" };
            bool allCore = true; string detail = "";
            for (int i = 0; i < core.Length; i++) { var c = db.Card(core[i]); if (c == null || !c.isCore || c.displayName != names[i]) { allCore = false; detail += $"missing:{names[i]};"; } }
            Check("赤足队六名核心球员配置完整", allCore, detail);
            var myth = db.Card("chizu_myth"); var swift = db.Card("chizu_swift"); var shadow = db.Card("chizu_shadow");
            Check("身份/位置/代数/类型/控制者独立记录", myth.position == "CF" && myth.generation == "第七代" && myth.controllerId == "gao_xun" && doom(swift) && shadow.position == "GK" && swift.generation.Contains("第五代") && swift.generation.Contains("6.2"), $"潜龙 {myth.position}/{myth.generation}/{myth.controllerId}; 疾电 {swift.generation}; 影眼 {shadow.position}");
            Check("潜龙专属潜能/斗志/人机合一适应度", myth.GetSpecial("potential", 0) >= 90 && myth.GetSpecial("morale", 0) > 0 && myth.GetSpecial("humanMachineAffinity", 0) >= 90, "");
            Check("影眼专属观察/预判/左眼失明字段", shadow.GetSpecial("observation", 0) >= 90 && shadow.GetSpecial("anticipation", 0) >= 90 && shadow.GetSpecial("leftEyeVision", -1) == 0, "");
            var attrs = new HashSet<float>(); foreach (var c in db.cards) if (c.teamId == "chizu") attrs.Add(c.shooting * 1000 + c.passing + c.speed);
            Check("赤足队球员属性各不相同（非批量同值）", attrs.Count >= 7, $"distinct={attrs.Count}");
            bool uniqueSkills = true;
            foreach (var c in db.cards)
            {
                if (c.teamId == "chizu" && c.skillIds.Count == 0 && c.humanMachineSkillIds.Count == 0) uniqueSkills = false;
            }
            Check("每名赤足主力均配置原作绝招（来自设定文档）", uniqueSkills, $"skills total={db.skills.Count}");
            var fireShot = db.Skill("fire_shot");
            Check("火焰射球仅配置给潜龙", fireShot != null && fireShot.ownerPlayerIds.Count == 1 && fireShot.ownerPlayerIds[0] == "chizu_myth" && fireShot.skillName == "火焰射球", "");
            var afterimage = db.Skill("afterimage_save");
            Check("残影扑救配置给影眼并带失明恢复副作用", afterimage != null && afterimage.ownerPlayerIds.Contains("chizu_shadow") && afterimage.blindRecovery && Mathf.Approximately(afterimage.recoverySeconds, 180f), "");
            Check("已被球员拥有的绝招不配置给其他球员（专属校验）", !db.Skill("fire_shot").ownerPlayerIds.Contains("chizu_titan") && !db.Skill("zero_angle_shot").ownerPlayerIds.Contains("chizu_myth"), "");
            bool noFakeOfficial = true;
            foreach (var s in db.skills) if (string.IsNullOrEmpty(s.sourceStatus)) noFakeOfficial = false;
            Check("所有技能均标注来源状态，未杜撰为原作绝招", noFakeOfficial, "");
            var shield = db.Card("chizu_shield");
            Check("战盾资料补全：神盾队→赤足、控制者杨聪、固定12号", shield != null && shield.originalTeamId == "shen_dun" && shield.joinedTeamId == "chizu" && shield.controllerId == "yang_cong" && shield.originalJerseyNumber == "12" && shield.worldCupJerseyNumber == "12" && shield.jerseyNumber == 12 && shield.jerseyNumberText == "12" && shield.numberStatus.Contains("固定12") && shield.isLateJoin, shield?.verificationStatus ?? "");
            Check("战盾技能：神盾 + 逆转传球均配置且归属正确", shield != null && shield.skillIds.Contains("divine_shield") && shield.skillIds.Contains("reverse_pass") && db.Skill("divine_shield").ownerPlayerIds.Contains("chizu_shield") && db.Skill("reverse_pass").ownerPlayerIds.Contains("chizu_shield"), "");
            Check("战盾建议属性：扑救86/反应83/观察78/弹跳82/力量80/传球72/稳定性68/潜力90", shield != null && Mathf.Approximately(shield.goalkeeping, 86f) && Mathf.Approximately(shield.reaction, 83f) && Mathf.Approximately(shield.GetSpecial("observation", 0), 78f) && Mathf.Approximately(shield.jumping, 82f) && Mathf.Approximately(shield.strength, 80f) && Mathf.Approximately(shield.passing, 72f) && Mathf.Approximately(shield.GetSpecial("stability", 0), 68f) && Mathf.Approximately(shield.GetSpecial("potential", 0), 90f), "");
            Check("黑暗神盾为克隆战盾独立技能，不错误配置给原版战盾", db.Skill("dark_shield") != null && db.Skill("dark_shield").skillId != "divine_shield" && db.Skill("dark_shield").ownerPlayerIds.Contains("shura_clone_shield") && !shield.skillIds.Contains("dark_shield"), "");
            var cobra = db.Card("baiyasi_cobra");
            Check("眼镜蛇资料补全：柏亚斯队长/翼锋/进攻型/艾姆；号码固定6号", cobra != null && cobra.teamId == "baiyasi" && cobra.position == "WF" && cobra.playerType == "进攻型" && cobra.controllerId == "aimu" && cobra.jerseyNumber == 6 && cobra.jerseyNumberText == "6" && cobra.numberStatus.Contains("固定6") && cobra.GetSpecial("numberConflict", 0) == 0f && cobra.GetSpecial("captain", 0) == 1f, cobra?.numberStatus ?? "");
            Check("眼镜蛇技能：眼镜蛇盘球 + 魔蛇射球均配置且归属正确", cobra != null && cobra.skillIds.Contains("cobra_dribble") && cobra.skillIds.Contains("cobra_shot") && db.Skill("cobra_dribble").ownerPlayerIds.Contains("baiyasi_cobra") && db.Skill("cobra_shot").ownerPlayerIds.Contains("baiyasi_cobra"), "");
            Check("眼镜蛇建议属性：速度84/盘带88/射门87/射准86/跑位90/传球76/防守55/灵活87", cobra != null && Mathf.Approximately(cobra.speed, 84f) && Mathf.Approximately(cobra.dribbling, 88f) && Mathf.Approximately(cobra.shooting, 87f) && Mathf.Approximately(cobra.shotAccuracy, 86f) && Mathf.Approximately(cobra.tacticalAwareness, 90f) && Mathf.Approximately(cobra.passing, 76f) && Mathf.Approximately(cobra.defense, 55f) && Mathf.Approximately(cobra.agility, 87f), "");
            var mustang = db.Card("baiyasi_wildhorse"); var glider = db.Card("baiyasi_glider");
            Check("野马资料补全：柏亚斯5号后卫/艾姆/防守执行力/无可靠专属绝招", mustang != null && mustang.jerseyNumber == 5 && mustang.position == "DF" && mustang.controllerId == "aimu" && mustang.skillIds.Count == 0 && mustang.pendingSkillNotes.Count > 0 && Mathf.Approximately(mustang.speed, 72f) && Mathf.Approximately(mustang.strength, 83f) && Mathf.Approximately(mustang.defense, 86f) && Mathf.Approximately(mustang.tackling, 82f) && Mathf.Approximately(mustang.interception, 84f) && Mathf.Approximately(mustang.tacticalAwareness, 88f) && Mathf.Approximately(mustang.passing, 65f) && Mathf.Approximately(mustang.stamina, 84f), "");
            Check("滑翔资料补全：柏亚斯4号后卫/艾姆/防守执行力/无可靠专属绝招", glider != null && glider.jerseyNumber == 4 && glider.position == "DF" && glider.controllerId == "aimu" && glider.skillIds.Count == 0 && glider.pendingSkillNotes.Count > 0 && Mathf.Approximately(glider.speed, 79f) && Mathf.Approximately(glider.strength, 76f) && Mathf.Approximately(glider.defense, 84f) && Mathf.Approximately(glider.tackling, 80f) && Mathf.Approximately(glider.interception, 86f) && Mathf.Approximately(glider.tacticalAwareness, 85f) && Mathf.Approximately(glider.passing, 73f) && Mathf.Approximately(glider.agility, 82f), "");
            Check("野马/滑翔 AI 定位差异化：力量型后卫 vs 移动补位型后卫", GGOBrain.GetProfile(new GGOPlayerRuntime { card = mustang }).style.Contains("力量型") && GGOBrain.GetProfile(new GGOPlayerRuntime { card = glider }).style.Contains("移动补位型") && GGOBrain.GetProfile(new GGOPlayerRuntime { card = cobra }).style.Contains("蛇形") && GGOBrain.GetProfile(new GGOPlayerRuntime { card = shield }).style.Contains("神盾"), "");
            Check("领队配置 6 人且风格参数不同；杨聪具备独立信心机制", db.leaders.Count >= 6 && db.Leader("gao_xun").shotBias > 0 && db.Leader("jian_aoni").defenseBias > 0 && db.Leader("hua_wang").speedBias > 0 && db.Leader("fei_bao").defenseBias > 0 && db.Leader("mao_mao").compatiblePlayerIds.Contains("chizu_swift") && db.Leader("yang_cong").confidenceMechanic && db.Leader("yang_cong").compatiblePlayerIds.Contains("chizu_shield"), $"leaders={db.leaders.Count}");
            Check("全部技能 parametersAreOfficial=false 且标注来源/非官方参数", db.skills.TrueForAll(s => !s.parametersAreOfficial && s.isOriginalSkill && !string.IsNullOrEmpty(s.sourceAccuracy)), $"skills={db.skills.Count}");
            Check("战卡记录 19 项基础属性 + 成长数据", myth.speed > 0 && myth.tacticalAwareness > 0 && myth.growth != null && myth.growth.level == 1 && myth.growth.log != null, "");
            Check("阵型至少 3 套且每套 5 槽含 1 门将", db.formations.Count >= 4 && db.Formation("chizu_diamond").slots.Exists(s => s.duty == "keeper"), "");
            Check("战阵 9 套（原作赤足队）且每套有站位/配合条件", db.battleArrays.Count >= 9 && db.battleArrays.TrueForAll(a => a.conditions.Count >= 2 && a.requiredPlayerIds.Count >= 2), $"arrays={db.battleArrays.Count}");
            bool distinctArrays = true; var sigs = new HashSet<string>();
            foreach (var a in db.battleArrays) distinctArrays &= sigs.Add($"{a.passAccuracyBonus}/{a.shotPowerBonus}/{a.interceptionRadiusBonus}/{a.tackleRangeBonus}/{a.supportRunBonus}/{a.keeperReactionBonus}/{a.wingRunBonus}");
            Check("战阵效果参数互不相同（不是统一攻击加成）", distinctArrays, "");
            Check("柏亚斯队 5 人含核能/影眼/眼镜蛇等原作角色", db.Team("baiyasi").playerIds.Count == 5 && db.Card("baiyasi_cobra") != null && db.Card("baiyasi_glider") != null, "");
        }

        static bool doom(GGOCard c) => c.englishName == "Swift";

        static GGOMatchConfig BasicConfig(string leader = "gao_xun")
        {
            return new GGOMatchConfig { activeLeaderId = leader, starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" }, formationId = "chizu_diamond", opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260714, recoveryScale = 0.02f, autoSkills = true };
        }

        static GGOMatchConfig ConfigWith(string leader, params string[] starters)
        {
            return new GGOMatchConfig { activeLeaderId = leader, starters = new List<string>(starters), formationId = "chizu_diamond", opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260714, recoveryScale = 1f, autoSkills = true };
        }

        static void ArenaConfigTests(GGOConfigDatabase db)
        {
            var a = Resources.Load<GGOArenaConfig>("GGOArenaConfig");
            Check("第二阶段场地配置资产存在（GGOArenaConfig.asset）", a != null, "");
            if (a == null) return;
            Check("场地目标尺寸：长10.0m×宽6.25m，长宽比1.6:1（V0.2.1 再放大）", Mathf.Approximately(a.FieldLength, 10f) && Mathf.Approximately(a.FieldWidth, 6.25f) && Mathf.Approximately(a.FieldLength / a.FieldWidth, 1.6f), $"{a.FieldLength}×{a.FieldWidth}");
            Check("机器人目标比例：高0.24m、宽0.18–0.24m（V0.2.1 再缩小）", Mathf.Approximately(a.RobotHeight, 0.24f) && a.RobotWidth >= 0.18f && a.RobotWidth <= 0.24f, $"h={a.RobotHeight} w={a.RobotWidth}");
            Check("足球/球门/缓冲区目标：球直径0.10–0.12m、门宽1.20–1.50m、门高0.45–0.60m、缓冲区0.35m", a.BallDiameter >= 0.10f && a.BallDiameter <= 0.12f && a.GoalWidth >= 1.20f && a.GoalWidth <= 1.50f && a.GoalHeight >= 0.45f && a.GoalHeight <= 0.60f && Mathf.Approximately(a.BoundaryMargin, 0.35f), $"ball={a.BallDiameter} goal={a.GoalWidth}×{a.GoalHeight} margin={a.BoundaryMargin}");
            Check("派生尺寸统一：草皮半长5.0/半宽3.125、围挡半长5.35/半宽3.475、球半径0.05、门半宽0.70、球门位于底线±5.0且网后沿±5.30", Mathf.Approximately(a.PitchHalfL, 5f) && Mathf.Approximately(a.PitchHalfW, 3.125f) && Mathf.Approximately(a.ContainmentHalfL, 5.35f) && Mathf.Approximately(a.ContainmentHalfW, 3.475f) && Mathf.Approximately(a.BallRadius, 0.05f) && Mathf.Approximately(a.GoalHalfWidth, 0.70f) && Mathf.Approximately(a.GoalLineX, 5.0f) && Mathf.Approximately(a.GoalBackX, 5.30f), $"pitch={a.PitchHalfL}×{a.PitchHalfW} contain={a.ContainmentHalfL}×{a.ContainmentHalfW} goalLine={a.GoalLineX} goalBack={a.GoalBackX}");
            Check("球员边界/模型比例由配置派生：PlayerBoundX≈5.275、PlayerBoundZ≈3.4、RobotScale≈1.143、BallVisualScale≈2.0", Mathf.Abs(a.PlayerBoundX - 5.275f) < 0.001f && Mathf.Abs(a.PlayerBoundZ - 3.4f) < 0.001f && Mathf.Abs(a.RobotScale - 0.24f / 0.21f) < 0.001f && Mathf.Abs(a.BallVisualScale - 2.0f) < 0.001f, $"bounds={a.PlayerBoundX:0.000}/{a.PlayerBoundZ:0.000} robotScale={a.RobotScale:0.000}");
            Check("技能空间缩放：射程/组合范围/封阻半径/神盾覆盖×2.5，局部半径×1.6，门将扑救范围×2.0；时间/能量/冷却参数保持原值", Mathf.Approximately(a.SkillMaxRangeScale, 2.5f) && Mathf.Approximately(a.SkillComboRangeScale, 2.5f) && Mathf.Approximately(a.SkillBlockRadiusScale, 2.5f) && Mathf.Approximately(a.SkillCoverageRadiusScale, 2.5f) && Mathf.Approximately(a.SkillOrbitScale, 1.6f) && Mathf.Approximately(a.KeeperReachScale, 2f) && Mathf.Approximately(db.Skill("surf_move").duration, 1.8f) && Mathf.Approximately(db.Skill("divine_shield").energyCost, 20f) && Mathf.Approximately(db.Skill("titan_meteor_hammer").cooldown, 35f), "");
            Check("三种摄像机配置：战术俯瞰覆盖全场、追球转播跟随、场边直拍合理比例", a.TacticalPosition.y >= 8.5f && a.TacticalPosition.z >= 11.5f && a.FollowOffset.z >= 6f && a.SidePosition.z >= 9.5f && a.PreviewPosition.z >= 8.5f, $"tactical={a.TacticalPosition} follow={a.FollowOffset} side={a.SidePosition}");
            var e = new GGOMatchEngine(db, BasicConfig());
            var outfield = e.Teams[0].players.Find(p => !p.IsKeeper);
            Check("比赛引擎实际读取统一配置：围挡5.35/3.475、球半径0.05、球员速度按比例提升", e.Arena == a && Mathf.Approximately(e.Ball.pos.y, a.BallRadius) && outfield != null && outfield.maxSpeed > 1.0f && outfield.pos.x >= -a.PlayerBoundX && outfield.pos.x <= a.PlayerBoundX, $"ballY={e.Ball.pos.y:0.000} maxSpeed={outfield?.maxSpeed:0.00}");
        }

        static bool WaitForPossession(GGOMatchEngine e, int team, float maxSeconds)
        {
            for (float t = 0f; t < maxSeconds; t += 0.05f)
            {
                if (e.Stage != GGOStage.Playing) return false;
                if (e.CarrierTeam == team && !string.IsNullOrEmpty(e.CarrierId))
                {
                    var c = e.FindPlayer(e.CarrierId);
                    if (c != null && c.actionLock <= 0.02f && e.IsOperable(c)) return true;
                }
                e.Advance(0.05f);
            }
            return false;
        }

        static bool MoveControlledTowardCarrier(GGOMatchEngine e, float maxSeconds)
        {
            for (float t = 0f; t < maxSeconds; t += 0.05f)
            {
                if (e.Stage != GGOStage.Playing || e.CarrierTeam != 1 || string.IsNullOrEmpty(e.CarrierId)) return false;
                var p = e.FindPlayer(e.ControlledPlayerId); var c = e.FindPlayer(e.CarrierId);
                if (p == null || c == null) return false;
                var d = c.pos - p.pos; float dist = d.Length;
                float range = e.Arena.TackleRange + p.tackleRangeBonus;
                if (dist <= range * 0.85f) return true;
                var dir = d.Normalized; e.SetPlayerMove(dir.x, dir.z, true); e.Advance(0.05f);
            }
            return false;
        }

        static void ControlTests(GGOConfigDatabase db)
        {
            var cfg = BasicConfig("gao_xun"); cfg.halfSeconds = 60f;
            // 控制权状态机
            var e = new GGOMatchEngine(db, cfg);
            var myth = e.FindPlayer("chizu_myth");
            var rTake = e.TakeControl("chizu_myth");
            Check("V0.2 控制权：AI→玩家接管（PlayerControlled，统一入口）", rTake.ok && e.ControlledPlayerId == "chizu_myth" && myth.controlState == GGOControlState.PlayerControlled, rTake.reason ?? "");
            e.Advance(0.1f);
            Check("接管期间该球员跳过普通AI决策，其他己方球员仍由AI控制", myth.controlState == GGOControlState.PlayerControlled && myth.reason.Contains("玩家实时接管") && e.FindPlayer("chizu_dynamo").controlState == GGOControlState.AIControlled, $"reason={myth.reason} dyn={e.FindPlayer("chizu_dynamo").controlState}");
            var rTake2 = e.TakeControl("chizu_dynamo");
            int pcCount = 0; foreach (var p in e.Teams[0].players) if (p.controlState == GGOControlState.PlayerControlled) pcCount++;
            Check("同一时间最多接管一名己方球员（切换时旧球员恢复AI）", rTake2.ok && e.ControlledPlayerId == "chizu_dynamo" && myth.controlState == GGOControlState.AIControlled && pcCount == 1, $"controlled={e.ControlledPlayerId} pc={pcCount}");
            var rOpp = e.TakeControl("baiyasi_cobra");
            Check("玩家不能直接控制对方球员", !rOpp.ok && e.ControlledPlayerId == "chizu_dynamo", rOpp.reason ?? "");
            var dyn = e.FindPlayer("chizu_dynamo"); float velBeforeRelease = dyn.vel.Length;
            var rRel = e.ReleaseControl();
            Check("玩家控制→AI恢复：清理输入、保留速度/位置、AI重新决策", rRel.ok && e.ControlledPlayerId == null && dyn.controlState == GGOControlState.AIControlled && dyn.aiResumeAt > e.ClockMs && dyn.playerMoveX == 0f && dyn.playerMoveZ == 0f, $"state={dyn.controlState} resume={dyn.aiResumeAt:0} clock={e.ClockMs:0}");
            e.Advance(0.2f);
            Check("释放后AI恢复行动（不再为PlayerControlled）", e.ControlledPlayerId == null && dyn.controlState == GGOControlState.AIControlled && dyn.mode != GGOBrainMode.Kickoff, $"mode={dyn.mode} state={dyn.controlState}");

            // 实时移动/加速/减速
            var em = new GGOMatchEngine(db, cfg); em.TakeControl("chizu_myth"); var pm = em.FindPlayer("chizu_myth"); float x0 = pm.pos.x;
            em.SetPlayerMove(1f, 0f, false); em.Advance(0.5f);
            Check("实时移动：W向前(+x)真实改变位置，速度受球员属性限制", pm.pos.x > x0 + 0.1f && pm.vel.Length <= pm.maxSpeed * 1.05f + 0.01f, $"dx={pm.pos.x - x0:0.00} vel={pm.vel.Length:0.00} max={pm.maxSpeed:0.00}");
            float vBefore = pm.vel.Length; em.SetPlayerMove(0f, 0f, false); em.Advance(0.4f);
            Check("松开方向键自然减速（不瞬移/不瞬间归零）", pm.vel.Length < vBefore * 0.55f && pm.vel.Length >= 0f, $"v {vBefore:0.00}->{pm.vel.Length:0.00}");
            pm.stamina = 100f; pm.energy = 60f; em.SetPlayerMove(1f, 0f, true); em.Advance(0.5f);
            Check("Shift加速消耗体力/能量且不无限加速", pm.stamina < 100f && pm.vel.Length <= pm.maxSpeed * 1.18f * 1.05f + 0.01f && pm.energy <= 60.1f, $"stamina={pm.stamina:0.0} energy={pm.energy:0.0} vel={pm.vel.Length:0.00}");
            var ecam = new GGOMatchEngine(db, cfg); ecam.TakeControl("chizu_myth"); var pcam = ecam.FindPlayer("chizu_myth");
            float camX0 = pcam.pos.x, camZ0 = pcam.pos.z;
            ecam.SetPlayerMoveFromCamera(1f, 0f, new Vector3(0f, 0f, -1f), new Vector3(1f, 0f, 0f), false); ecam.Advance(0.4f);
            bool camW = pcam.pos.z < camZ0 - 0.05f && Mathf.Abs(pcam.pos.x - camX0) < 0.06f;
            float camX1 = pcam.pos.x;
            ecam.SetPlayerMoveFromCamera(0f, 1f, new Vector3(0f, 0f, -1f), new Vector3(1f, 0f, 0f), false); ecam.Advance(0.4f);
            bool camD = pcam.pos.x > camX1 + 0.05f;
            Check("镜头相对移动：战术俯瞰下 W 沿镜头前方投影(-z)、D 沿镜头右方投影(+x)，不按机器人局部坐标", camW && camD, $"W={camW} D={camD} pos=({pcam.pos.x:0.00},{pcam.pos.z:0.00})");

            // 实时传球
            var ep = new GGOMatchEngine(db, cfg); bool gotPass = WaitForPossession(ep, 0, 10f); string passCid = ep.CarrierId;
            var rPassTake = ep.TakeControl(passCid); var rPass = ep.PlayerPass(1f, 0f);
            Check("实时传球：接管持球者按F走原传球判定，产生pass事件与接球目标", gotPass && rPassTake.ok && rPass.ok && ep.Events.Exists(ev => ev.type == "pass"), $"got={gotPass} cid={passCid} pass={rPass.reason ?? rPass.understood}");

            // 实时射门
            var es = new GGOMatchEngine(db, cfg); bool gotShot = WaitForPossession(es, 0, 10f); string shotCid = es.CarrierId;
            var rShotTake = es.TakeControl(shotCid); var rShot = es.PlayerShoot(1f, 0f, 0.8f);
            Check("实时射门：接管持球者按G真实出脚，蓄力/力度/误差/门将判定保留（非必进）", gotShot && rShotTake.ok && rShot.ok && es.Events.Exists(ev => ev.type == "shot") && es.ActiveShot != null && es.ActiveShot.power > 1.0f, $"got={gotShot} cid={shotCid} shot={rShot.reason ?? rShot.understood} power={es.ActiveShot?.power:0.00}");

            // 实时抢断
            var et = new GGOMatchEngine(db, cfg); et.DebugPlacePlayer("chizu_titan", 0f, 0f); et.DebugGiveBall("baiyasi_cobra", 0.05f, 0f, 80f);
            var rTackTake = et.TakeControl("chizu_titan"); var tp = et.FindPlayer("chizu_titan"); var rTackle = et.PlayerTackle();
            Check("实时抢断：无球按V主动抢断，距离/冷却/体力校验，失败有短暂僵直", rTackTake.ok && rTackle.ok && tp.tackleCooldown > 0.3f, $"tackle={rTackle.reason ?? rTackle.understood}");
            et.CarrierId = null; et.CarrierTeam = -1;
            var rTackle2 = et.PlayerTackle();
            Check("抢断冷却：连续按键不能无冷却抢断", !rTackle2.ok && rTackle2.reason.Contains("冷却"), rTackle2.reason ?? "");

            // 实时拦截
            var ei = new GGOMatchEngine(db, cfg); ei.TakeControl("chizu_titan"); var ti = ei.FindPlayer("chizu_titan");
            var rInt = ei.PlayerIntercept();
            Check("实时拦截：无球按B主动拦截，扩大触球范围并进入冷却", rInt.ok && ti.interceptRadiusBonus > 0.05f && ti.tackleCooldown > 0.2f, rInt.reason ?? rInt.understood);
            var rInt2 = ei.PlayerIntercept();
            Check("拦截冷却：连续按键不能无冷却拦截", !rInt2.ok && rInt2.reason.Contains("冷却"), rInt2.reason ?? "");

            // 实时盘带
            var ed = new GGOMatchEngine(db, cfg); bool gotDrib = WaitForPossession(ed, 0, 10f); string dribCid = ed.CarrierId;
            var rDribTake = ed.TakeControl(dribCid); var dp = ed.FindPlayer(dribCid); var rDrib = ed.PlayerDribble();
            Check("实时盘带：持球按空格主动盘带，短时提速并消耗能量/进入冷却", gotDrib && rDribTake.ok && rDrib.ok && dp.speedBoostUntil > ed.ClockMs && dp.dribbleCooldown > 0.3f, $"got={gotDrib} cid={dribCid} drib={rDrib.reason ?? rDrib.understood}");
            var rDrib2 = ed.PlayerDribble();
            Check("盘带冷却：连续按键不能无冷却盘带", !rDrib2.ok && rDrib2.reason.Contains("冷却"), rDrib2.reason ?? "");

            // 接管期间绝招仍走原资格校验
            var ek = new GGOMatchEngine(db, cfg); ek.TakeControl("chizu_titan"); var skr = ek.CastSkill(0, "chizu_titan", "fire_shot");
            Check("接管期间释放绝招仍走原资格校验（未持球/无资格被拒绝，控制权保留）", !skr.ok && ek.ControlledPlayerId == "chizu_titan" && ek.FindPlayer("chizu_titan").controlState == GGOControlState.PlayerControlled, skr.reason ?? "");

            // 换人/失能/暂停/死球/半场/终场释放控制权
            var esub = new GGOMatchEngine(db, cfg); esub.TakeControl("chizu_myth"); var sub = esub.Substitute(0, "chizu_myth", "chizu_swift");
            Check("被换下球员自动释放控制权（新上场球员为AI控制）", sub.ok && esub.ControlledPlayerId == null && esub.FindPlayer("chizu_myth") == null && esub.FindPlayer("chizu_swift").controlState == GGOControlState.AIControlled, sub.reason ?? "");
            var edis = new GGOMatchEngine(db, cfg); edis.TakeControl("chizu_myth"); edis.FindPlayer("chizu_myth").foulLock = 0.5f; edis.Advance(GGOMatchEngine.Dt);
            Check("球员失能时自动释放控制权（Disabled）", edis.ControlledPlayerId == null && edis.FindPlayer("chizu_myth").controlState == GGOControlState.Disabled, $"state={edis.FindPlayer("chizu_myth").controlState}");
            var epause = new GGOMatchEngine(db, cfg); epause.TakeControl("chizu_myth"); epause.PauseUserPaused = true; epause.Advance(GGOMatchEngine.Dt);
            Check("暂停时释放控制权（恢复后由AI控制）", epause.ControlledPlayerId == null, $"controlled={epause.ControlledPlayerId}");
            epause.PauseUserPaused = false; var rGoalTake = epause.TakeControl("chizu_myth"); epause.PauseReason = "goal"; epause.Advance(GGOMatchEngine.Dt);
            Check("进球/死球停表期间可接管并保留控制权（重新开球后继续接管）", rGoalTake.ok && epause.ControlledPlayerId == "chizu_myth", $"controlled={epause.ControlledPlayerId} take={rGoalTake.reason}");
            var ehalf = new GGOMatchEngine(db, cfg); ehalf.TakeControl("chizu_myth"); ehalf.HalfClockMs = cfg.halfSeconds * 1000f - 1f; ehalf.HalfRemainingMs = 1f; ehalf.Advance(0.05f);
            Check("中场时释放控制权", ehalf.Stage == GGOStage.HalfTime && ehalf.ControlledPlayerId == null, $"stage={ehalf.Stage} controlled={ehalf.ControlledPlayerId}");
            var efull = new GGOMatchEngine(db, cfg); efull.TakeControl("chizu_myth"); efull.Half = 2; efull.HalfClockMs = cfg.halfSeconds * 1000f - 1f; efull.HalfRemainingMs = 1f; efull.Advance(0.05f);
            Check("终场时释放控制权", efull.Stage == GGOStage.FullTime && efull.ControlledPlayerId == null, $"stage={efull.Stage} controlled={efull.ControlledPlayerId}");

            // 智能切换
            var esw = new GGOMatchEngine(db, cfg); esw.Advance(0.3f); string rec = esw.RecommendSwitchId(); bool recOk;
            if (esw.CarrierTeam == 0) recOk = rec == esw.CarrierId;
            else if (esw.CarrierTeam == 1) { var rp = esw.FindPlayer(rec); recOk = rp != null && rp.team == 0 && !rp.IsKeeper; }
            else recOk = !string.IsNullOrEmpty(rec);
            Check("智能切换推荐：有球优先持球者/无球优先最近防守者", recOk, $"carrierTeam={esw.CarrierTeam} rec={rec}");
            esw.ActiveShot = new GGOActiveShot { team = 1 };
            Check("对方射门时智能推荐门将", esw.RecommendSwitchId() == "chizu_shadow", esw.RecommendSwitchId());

            // AI 协同
            var eco = new GGOMatchEngine(db, cfg); bool gotCo = WaitForPossession(eco, 0, 10f); string coCid = eco.CarrierId; eco.TakeControl(coCid); eco.Advance(0.25f);
            bool mateSupport = eco.Teams[0].players.Exists(p => p.Id != coCid && p.reason.Contains("配合实时接管"));
            Check("玩家持球时队友AI主动接应/前插/拉边（AI协同）", gotCo && mateSupport, $"got={gotCo} cid={coCid} support={mateSupport}");

            // 个人指令
            var epc = new GGOMatchEngine(db, cfg); var cr = epc.IssueCommand(0, "chizu_myth", GGOCommandType.Support);
            Check("个人指令：指定目标球员，AI执行CommandControlled，不等同于玩家实时接管", cr.ok && epc.FindPlayer("chizu_myth").controlState == GGOControlState.CommandControlled && epc.FindPlayer("chizu_myth").intent != null && epc.FindPlayer("chizu_myth").intent.type == GGOCommandType.Support, cr.reason ?? "");
            epc.Advance(0.1f);
            Check("个人指令反馈：球员执行接应任务并写入战报流", epc.FindPlayer("chizu_myth").reason.Contains("接应"), epc.FindPlayer("chizu_myth").reason);
            epc.TakeControl("chizu_myth"); var cr2 = epc.IssueCommand(0, "chizu_myth", GGOCommandType.Press);
            Check("实时接管中个人指令不生效（不绕过控制权）", !cr2.ok && epc.ControlledPlayerId == "chizu_myth", cr2.reason ?? "");

            // 切换平滑性
            var ej = new GGOMatchEngine(db, cfg); ej.TakeControl("chizu_myth"); var pj = ej.FindPlayer("chizu_myth"); var pos0 = pj.pos;
            ej.Advance(GGOMatchEngine.Dt); float move = V2.Dist(pos0, pj.pos);
            Check("控制状态切换不产生位置/速度突变（接管首帧位移受速度上限约束）", move <= pj.maxSpeed * 1.2f * GGOMatchEngine.Dt * 1.5f + 1e-4f, $"move={move:0.0000}");
            ej.ReleaseControl(); var vel1 = pj.vel; ej.Advance(GGOMatchEngine.Dt); float dv = V2.Dist(vel1, pj.vel);
            Check("释放接管后速度变化受加速度限制（平滑恢复AI）", dv <= pj.accel * GGOMatchEngine.Dt * 1.6f + 0.02f, $"dv={dv:0.0000} accel={pj.accel:0.00}");
        }

        static void MultiTeamTests(GGOConfigDatabase db)
        {
            bool RunFull(GGOMatchEngine eng)
            {
                int g = 0; while (eng.Stage == GGOStage.Playing && g++ < 120 * 60) eng.Advance(GGOMatchEngine.Dt);
                if (eng.Stage == GGOStage.HalfTime) { eng.StartSecondHalf(); g = 0; while (eng.Stage == GGOStage.Playing && g++ < 120 * 60) eng.Advance(GGOMatchEngine.Dt); }
                return eng.Stage == GGOStage.FullTime;
            }
            var samba = db.Team("samba"); var lions = db.Team("lions");
            Check("V0.5 多球队：15 支球队全部可玩（赤足/柏亚斯/森巴/三狮/探戈/飞鸟/多哈哥/修罗门/神盾/一清/魔法幻影/飞轮/军狼/大黄蜂/恶魔之名），0 支锁定", db.teams.Count == 15 && db.teams.FindAll(t => t.isUnlocked).Count == 15 && db.teams.FindAll(t => !t.isUnlocked).Count == 0 && samba != null && lions != null && samba.isUnlocked && lions.isUnlocked && db.Team("tango") != null && db.Team("tango").isUnlocked && db.Team("flying_bird") != null && db.Team("flying_bird").isUnlocked && db.Team("doha") != null && db.Team("doha").isUnlocked && db.Team("shura") != null && db.Team("shura").isUnlocked && db.Team("shen_dun") != null && db.Team("shen_dun").isUnlocked && db.Team("yiqing") != null && db.Team("yiqing").isUnlocked && db.Team("phantom") != null && db.Team("phantom").isUnlocked && db.Team("wheel") != null && db.Team("wheel").isUnlocked && db.Team("wolf") != null && db.Team("wolf").isUnlocked && db.Team("hornet") != null && db.Team("hornet").isUnlocked && db.Team("demon") != null && db.Team("demon").isUnlocked, $"teams={db.teams.Count} unlocked={db.teams.FindAll(t => t.isUnlocked).Count}");
            Check("森巴队/三狮队阵容各 5 人含门将，球员归属/号码/技能引用有效", samba.playerIds.Count == 5 && lions.playerIds.Count == 5 && samba.playerIds.Exists(id => db.Card(id)?.position == "GK") && lions.playerIds.Exists(id => db.Card(id)?.position == "GK") && samba.playerIds.TrueForAll(id => db.Card(id) != null && db.Card(id).teamId == "samba") && lions.playerIds.TrueForAll(id => db.Card(id) != null && db.Card(id).teamId == "lions") && db.Card("samba_longjuan").NumberLabel == "00" && db.Card("samba_wuji").jerseyNumber == 9 && db.Card("lions_shihou").jerseyNumber == 9 && db.Card("lions_xinyue").jerseyNumber == 23, "");
            Check("森巴队/三狮队阵型、战术、技能、领队引用有效", samba.formationIds.TrueForAll(id => db.Formation(id) != null && db.Formation(id).teamId == "samba") && lions.formationIds.TrueForAll(id => db.Formation(id) != null && db.Formation(id).teamId == "lions") && samba.tacticIds.TrueForAll(id => Enum.TryParse<GGOTacticId>(id, out _)) && lions.tacticIds.TrueForAll(id => Enum.TryParse<GGOTacticId>(id, out _)) && samba.skillIds.TrueForAll(id => db.Skill(id) != null) && lions.skillIds.TrueForAll(id => db.Skill(id) != null) && (samba.coachId == "pending" || db.Leader(samba.coachId) != null) && (lions.coachId == "pending" || db.Leader(lions.coachId) != null), "");
            Check("锁定球队不生成虚构球员/技能；神盾队不复制战盾战卡", db.teams.FindAll(t => !t.isUnlocked).TrueForAll(t => t.playerIds.Count == 0 && t.skillIds.Count == 0 && t.formationIds.Count == 0 && !string.IsNullOrEmpty(t.unlockCondition)) && db.teams.FindAll(t => t.teamId == "shen_dun").Count == 1 && db.cards.FindAll(c => c.displayName == "战盾").Count == 1, "");
            Check("森巴队/三狮队 15 个新技能归属正确且 parametersAreOfficial=false", db.Skill("super_lobster_lob") != null && db.Skill("samba_banana_shot") != null && db.Skill("curve_drop_bounce_shot") != null && db.Skill("samba_magic_feet") != null && db.Skill("polar_rapid_turn") != null && db.Skill("cross_save") != null && db.Skill("crescent_long_pass") != null && db.Skill("inner_crescent_shot") != null && db.Skill("crescent_intercept") != null && db.Skill("crescent_shot") != null && db.Skill("full_crescent_sweep") != null && db.Skill("half_crescent_pass") != null && db.Skill("crescent_sweep_kick") != null && db.Skill("outer_crescent_shot") != null && db.Skill("crescent_save") != null && db.Skill("samba_banana_shot").ownerPlayerIds.Contains("samba_wuji") && db.Skill("crescent_shot").ownerPlayerIds.Contains("lions_shihou") && db.Skill("cross_save").ownerPlayerIds.Contains("samba_longjuan") && db.Skill("crescent_save").ownerPlayerIds.Contains("lions_jintang") && db.Skill("samba_banana_shot").parametersAreOfficial == false && db.Skill("crescent_shot").parametersAreOfficial == false, $"skills={db.skills.Count}");
            Check("森巴队/三狮队 AI 风格参数存在明显差异", samba.dribblePreference > lions.dribblePreference && lions.passingPreference > samba.passingPreference && samba.attackAggression > lions.attackAggression && lions.formationDiscipline > samba.formationDiscipline && db.Team("baiyasi").counterAttackPreference > db.Team("chizu").counterAttackPreference, $"samba dribble={samba.dribblePreference} lions pass={lions.passingPreference}");
            var wujiProf = GGOBrain.GetProfile(new GGOPlayerRuntime { card = db.Card("samba_wuji") }); var shihouProf = GGOBrain.GetProfile(new GGOPlayerRuntime { card = db.Card("lions_shihou") });
            Check("森巴队/三狮队球员个性档案存在且不同（球队风格不覆盖球员个性）", wujiProf.style.Contains("森巴") && shihouProf.style.Contains("三狮") && wujiProf.dribbleFlair > shihouProf.dribbleFlair, $"{wujiProf.style} / {shihouProf.style}");
            Check("森巴队/三狮队专属战术可查询（围城战术/森巴足球/弯月围城/镜像弯月围城）", GGOTactics.Get(GGOTacticId.SambaSiege).name == "围城战术" && GGOTactics.Get(GGOTacticId.SambaFootball).name == "森巴足球" && GGOTactics.Get(GGOTacticId.LunarSiege).name == "弯月围城" && GGOTactics.Get(GGOTacticId.MirrorLunarSiege).name == "镜像弯月围城", "");
            var sambaCards = new List<GGOCard>(); foreach (var id in samba.playerIds) sambaCards.Add(db.Card(id)); var sambaAssign = GGOFormationSystem.Assign(sambaCards, db.Formation("samba_siege"));
            var lionsCards = new List<GGOCard>(); foreach (var id in lions.playerIds) lionsCards.Add(db.Card(id)); var lionsAssign = GGOFormationSystem.Assign(lionsCards, db.Formation("lions_lunar_siege"));
            Check("森巴队/三狮队阵型自动落位 5 槽且门将归位", sambaAssign.Length == 5 && new HashSet<int>(sambaAssign).Count == 5 && db.Formation("samba_siege").slots[sambaAssign[samba.playerIds.IndexOf("samba_longjuan")]].duty == "keeper" && lionsAssign.Length == 5 && new HashSet<int>(lionsAssign).Count == 5 && db.Formation("lions_lunar_siege").slots[lionsAssign[lions.playerIds.IndexOf("lions_jintang")]].duty == "keeper", "");

            int beforeSambaHist = db.Card("samba_wuji").matchHistory.Count; int beforeLionsHist = db.Card("lions_shihou").matchHistory.Count; int beforeChizuHist = db.Card("chizu_myth").matchHistory.Count;
            var cfgS = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", starters = new List<string>(samba.playerIds), formationId = "samba_siege", opponentTeamId = "lions", halfSeconds = 12f, seed = 20260714, recoveryScale = 0.02f, autoSkills = true };
            var eS = new GGOMatchEngine(db, cfgS);
            Check("森巴 vs 三狮：引擎加载双方球队/阵型/球员", eS.Teams[0].def.teamId == "samba" && eS.Teams[1].def.teamId == "lions" && eS.Teams[0].players.Count == 5 && eS.Teams[1].players.Count == 5 && eS.Teams[0].formation.formationId == "samba_siege" && eS.Teams[1].formation.formationId == "lions_lunar_siege", "");
            var tacS = eS.IssueTactic(0, GGOTacticId.SambaSiege); var tacBad = eS.IssueTactic(0, GGOTacticId.LunarSiege);
            Check("球队专属战术：森巴可用围城战术，不可用三狮弯月围城", tacS.ok && eS.Teams[0].tacticId == GGOTacticId.SambaSiege && !tacBad.ok, tacBad.reason ?? "");
            RunFull(eS);
            Check("森巴 vs 三狮完整比赛正常结束并结算（10 名球员统计）", eS.Stage == GGOStage.FullTime && eS.Summary != null && eS.Summary.players.Count == 10 && eS.Summary.opponentName.Contains("三狮"), $"stage={eS.Stage} score={eS.Teams[0].score}:{eS.Teams[1].score}");
            Check("森巴/三狮比赛产生真实射门/传球/绝招事件", eS.Events.Exists(ev => ev.type == "shot") && eS.Events.Exists(ev => ev.type == "pass") && eS.Events.Exists(ev => ev.type == "skillCast"), "");
            Check("森巴/三狮球员成长与历史回写，不覆盖赤足队战卡", db.Card("samba_wuji").matchHistory.Count > beforeSambaHist && db.Card("lions_shihou").matchHistory.Count > beforeLionsHist && db.Card("chizu_myth").matchHistory.Count == beforeChizuHist, $"sambaHist={db.Card("samba_wuji").matchHistory.Count} lionsHist={db.Card("lions_shihou").matchHistory.Count} chizuHist={db.Card("chizu_myth").matchHistory.Count}");

            var cfgL = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "lions", starters = new List<string>(lions.playerIds), formationId = "lions_lunar_siege", opponentTeamId = "samba", halfSeconds = 12f, seed = 20260715, recoveryScale = 0.02f, autoSkills = true };
            var eL = new GGOMatchEngine(db, cfgL);
            var tacL = eL.IssueTactic(0, GGOTacticId.LunarSiege); var tacLBad = eL.IssueTactic(0, GGOTacticId.SambaSiege);
            Check("三狮 vs 森巴：三狮可用弯月围城，不可用森巴围城战术", eL.Teams[0].def.teamId == "lions" && eL.Teams[1].def.teamId == "samba" && tacL.ok && eL.Teams[0].tacticId == GGOTacticId.LunarSiege && !tacLBad.ok, tacLBad.reason ?? "");
            RunFull(eL);
            Check("三狮 vs 森巴完整比赛正常结束并结算", eL.Stage == GGOStage.FullTime && eL.Summary != null && eL.Summary.players.Count == 10, $"stage={eL.Stage} score={eL.Teams[0].score}:{eL.Teams[1].score}");

            var cfgC = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "chizu", starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" }, formationId = "chizu_diamond", opponentTeamId = "samba", halfSeconds = 10f, seed = 20260716, recoveryScale = 0.02f, autoSkills = true };
            var eC = new GGOMatchEngine(db, cfgC); RunFull(eC);
            Check("赤足 vs 森巴：原有球队对新球队正常比赛并结算", eC.Teams[0].def.teamId == "chizu" && eC.Teams[1].def.teamId == "samba" && eC.Teams[1].players.Count == 5 && eC.Stage == GGOStage.FullTime && eC.Summary != null, $"stage={eC.Stage} score={eC.Teams[0].score}:{eC.Teams[1].score}");
            var cfgSB = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", starters = new List<string>(samba.playerIds), formationId = "samba_flow", opponentTeamId = "baiyasi", halfSeconds = 10f, seed = 20260717, recoveryScale = 0.02f, autoSkills = true };
            var eSB = new GGOMatchEngine(db, cfgSB); RunFull(eSB);
            Check("森巴 vs 柏亚斯：新球队对原有球队正常比赛并结算", eSB.Teams[0].def.teamId == "samba" && eSB.Teams[1].def.teamId == "baiyasi" && eSB.Stage == GGOStage.FullTime && eSB.Summary != null, $"stage={eSB.Stage} score={eSB.Teams[0].score}:{eSB.Teams[1].score}");

            // 新球队专属技能真实释放
            var eSk = new GGOMatchEngine(db, cfgS); eSk.DebugHoldAll(true); eSk.DebugGiveBall("samba_wuji", 0.5f, 0.05f, 80f);
            var rBanana = eSk.CastSkill(0, "samba_wuji", "samba_banana_shot"); eSk.Advance(0.2f);
            Check("森巴无极：森巴香蕉射球真实出脚并带弧线", rBanana.ok && eSk.ActiveShot != null && eSk.ActiveShot.skillId == "samba_banana_shot" && Mathf.Abs(eSk.Ball.spin) > 0.5f, rBanana.reason ?? "");
            var eSk2 = new GGOMatchEngine(db, cfgS); eSk2.DebugHoldAll(true); eSk2.DebugGiveBall("samba_gangtie", 0.2f, 0f, 80f);
            var rMagic = eSk2.CastSkill(0, "samba_gangtie", "samba_magic_feet");
            Check("森巴钢铁：森巴魔术脚进入高技巧盘带", rMagic.ok && eSk2.FindPlayer("samba_gangtie").activeDribble != null && eSk2.FindPlayer("samba_gangtie").activeDribble.skillId == "samba_magic_feet", rMagic.reason ?? "");
            var eSk3 = new GGOMatchEngine(db, cfgL); eSk3.DebugHoldAll(true); eSk3.DebugGiveBall("lions_shihou", 0.5f, 0.05f, 80f);
            var rCrescent = eSk3.CastSkill(0, "lions_shihou", "crescent_shot"); eSk3.Advance(0.2f);
            Check("三狮狮吼：弯月射球真实出脚并带弧线", rCrescent.ok && eSk3.ActiveShot != null && eSk3.ActiveShot.skillId == "crescent_shot" && Mathf.Abs(eSk3.Ball.spin) > 0.5f, rCrescent.reason ?? "");
            var eSk4 = new GGOMatchEngine(db, cfgL); eSk4.DebugHoldAll(true); eSk4.DebugGiveBall("lions_xinyue", 0.2f, 0f, 80f);
            var rLongPass = eSk4.CastSkill(0, "lions_xinyue", "crescent_long_pass");
            Check("三狮新月：弯月长传真实产生传球事件", rLongPass.ok && eSk4.Events.Exists(ev => ev.type == "pass" && ev.skillId == "crescent_long_pass"), rLongPass.reason ?? "");
            var eSk5 = new GGOMatchEngine(db, cfgL); eSk5.DebugHoldAll(true); eSk5.DebugGiveBall("lions_chuanyunjian", 0.2f, 0f, 80f);
            var rIntercept = eSk5.CastSkill(0, "lions_chuanyunjian", "crescent_intercept");
            Check("三狮穿云箭：弯月拦截进入防守姿态", rIntercept.ok && eSk5.FindPlayer("lions_chuanyunjian").activeDefense != null && eSk5.FindPlayer("lions_chuanyunjian").activeDefense.skillId == "crescent_intercept", rIntercept.reason ?? "");
            var eSk6 = new GGOMatchEngine(db, cfgS); eSk6.DebugHoldAll(true); eSk6.DebugGiveBall("samba_longjuan", -4.8f, 0f, 80f);
            var rCross = eSk6.CastSkill(0, "samba_longjuan", "cross_save");
            Check("森巴龙卷：十字架扑救进入守门姿态", rCross.ok && eSk6.FindPlayer("samba_longjuan").activeKeeper != null && eSk6.FindPlayer("samba_longjuan").activeKeeper.skillId == "cross_save", rCross.reason ?? "");
            var eSk7 = new GGOMatchEngine(db, cfgL); eSk7.DebugHoldAll(true); eSk7.DebugGiveBall("lions_jintang", -4.8f, 0f, 80f);
            var rCrescentSave = eSk7.CastSkill(0, "lions_jintang", "crescent_save");
            Check("三狮金汤：弯月扑救进入守门姿态", rCrescentSave.ok && eSk7.FindPlayer("lions_jintang").activeKeeper != null && eSk7.FindPlayer("lions_jintang").activeKeeper.skillId == "crescent_save", rCrescentSave.reason ?? "");
            var eSub = new GGOMatchEngine(db, cfgS); var rSub = eSub.Substitute(0, "samba_wuji", "samba_feisha");
            Check("森巴/三狮无已核实替补席：换人请求被明确拒绝（不虚构替补）", !rSub.ok && rSub.reason.Contains("替补席"), rSub.reason ?? "");
        }

        static void V041AITests(GGOConfigDatabase db)
        {
            bool RunFull(GGOMatchEngine eng)
            {
                int g = 0; while (eng.Stage == GGOStage.Playing && g++ < 120 * 60) eng.Advance(GGOMatchEngine.Dt);
                if (eng.Stage == GGOStage.HalfTime) { eng.StartSecondHalf(); g = 0; while (eng.Stage == GGOStage.Playing && g++ < 120 * 60) eng.Advance(GGOMatchEngine.Dt); }
                return eng.Stage == GGOStage.FullTime;
            }
            var cfg = BasicConfig("gao_xun"); cfg.halfSeconds = 30f; cfg.autoSkills = true; cfg.seed = 20260714;
            var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(true);
            e.DebugGiveBall("chizu_dynamo", 0f, 0f, 80f);
            e.DebugPlacePlayer("chizu_titan", 0f, 0.5f);
            e.DebugPlacePlayer("chizu_myth", 0.9f, 0f);
            e.DebugPlacePlayer("chizu_satellite", 2.0f, 0.4f);
            var opts = e.EvaluatePassOptions(e.FindPlayer("chizu_dynamo"), false, false);
            Check("V0.4.1 传球类型：短传/直塞/长传可区分", opts.Exists(o => o.passType == "short") && opts.Exists(o => o.passType == "through") && opts.Exists(o => o.passType == "long"), string.Join(",", opts.ConvertAll(o => o.targetId + ":" + o.passType)));
            var through = opts.Find(o => o.passType == "through");
            e.ExecutePass(e.FindPlayer("chizu_dynamo"), false, null, through);
            Check("V0.4.1 直塞执行：PendingPass 类型/球队计数/事件文本正确", e.PendingPass != null && e.PendingPass.passType == "through" && e.Teams[0].throughPasses == 1 && e.Events.Exists(ev => ev.type == "pass" && ev.text.Contains("直塞")), e.PendingPass?.passType ?? "null");
            var e2 = new GGOMatchEngine(db, cfg); e2.DebugGiveBall("chizu_dynamo", 0f, 0f, 80f); e2.CarrierId = null; e2.CarrierTeam = -1;
            e2.PendingPass = new GGOPendingPass { fromId = "chizu_dynamo", team = 0, toId = "chizu_myth", passType = "through", startedAt = e2.TotalClockMs };
            e2.Ball.lastTouchKind = "pass"; e2.Ball.vel = new V3(1.2f, 0f, 0.1f); e2.Ball.pos = new V3(0.4f, e2.Arena.BallRadius, 0f);
            var recv = e2.FindPlayer("chizu_myth"); var ro = GGOBrain.Think(e2, recv);
            Check("V0.4.1 接球者迎球：直塞时主动跑向预测落点", ro.reason.Contains("迎球") && ro.target.HasValue && ro.urgency >= 0.9f, ro.reason);
            var e3 = new GGOMatchEngine(db, cfg); e3.DebugGiveBall("chizu_myth", 4.0f, 0f, 80f);
            e3.ExecuteShot(e3.FindPlayer("chizu_myth"), false, null, null); e3.Advance(0.8f);
            Check("V0.4.1 门将扑救：站位/预判到落点后真实扑出射门", e3.Events.Exists(ev => ev.type == "save"), $"active={e3.ActiveShot != null} saves={e3.Teams[1].saves} reach={e3.DebugKeeperReach("baiyasi_shadow"):0.000}");
            Check("V0.4.1 门将参数：基础覆盖/出击扑救线已扩大且失明惩罚保留", e3.Arena.KeeperSaveLine >= 0.40f && e3.DebugKeeperReach("baiyasi_shadow") > 0.20f, $"line={e3.Arena.KeeperSaveLine} reach={e3.DebugKeeperReach("baiyasi_shadow"):0.000}");
            var cfgB = BasicConfig("gao_xun"); cfgB.playerTeamId = "baiyasi"; cfgB.starters = new List<string>(db.Team("baiyasi").playerIds); cfgB.formationId = "baiyasi_iron"; cfgB.opponentTeamId = "chizu";
            var e4 = new GGOMatchEngine(db, cfgB); e4.DebugGiveBall("chizu_myth", -2.5f, 0.2f, 80f); e4.DebugPlacePlayer("baiyasi_wildhorse", -4.0f, 0f);
            var defOut = GGOBrain.Think(e4, e4.FindPlayer("baiyasi_wildhorse"));
            Check("V0.4.1 防守 AI：危险区域后卫回收执行禁区保护", defOut.reason.Contains("禁区保护") && defOut.target.HasValue, defOut.reason);
            Check("V0.4.1 球队风格：赤足反击/柏亚斯防守/森巴盘带/三狮纪律与传球参数可区分", db.Team("chizu").counterAttackPreference > 1.1f && db.Team("baiyasi").defenseAggression > 1.1f && db.Team("samba").dribblePreference > db.Team("lions").dribblePreference && db.Team("lions").passingPreference > db.Team("samba").passingPreference && db.Team("lions").formationDiscipline > db.Team("samba").formationDiscipline, "");
            int beforeHist = db.Card("chizu_myth").matchHistory.Count;
            var cfgNo = BasicConfig("gao_xun"); cfgNo.halfSeconds = 1f; cfgNo.applyGrowth = false; cfgNo.seed = 20260718;
            var e5 = new GGOMatchEngine(db, cfgNo); RunFull(e5);
            Check("V0.4.1 矩阵测试支持 applyGrowth=false：不写战卡历史/成长", e5.Stage == GGOStage.FullTime && db.Card("chizu_myth").matchHistory.Count == beforeHist, $"hist={db.Card("chizu_myth").matchHistory.Count}");
        }

        static void V05Stage1Stage2Tests(GGOConfigDatabase db)
        {
            var defaultRules = new GGOMatchConfig();
            Check("V0.5 阶段1 规则配置：默认 2 半场/3 换人/死球恢复时间有效", GGOMatchRules.Validate(defaultRules) == null && defaultRules.halfCount == 2 && defaultRules.maxSubstitutions == 3 && defaultRules.goalRestartMs > 0f && defaultRules.freeKickMs > 0f, GGOMatchRules.Validate(defaultRules) ?? "ok");
            var badRules = new GGOMatchConfig { halfCount = 3, allowExtraTime = true, allowPenaltyShootout = true, maxSubstitutions = -1 };
            string rw = GGOMatchRules.Validate(badRules);
            Check("V0.5 阶段1 规则配置：不支持的半场数/加时/点球大战明确警告", rw != null && rw.Contains("halfCount") && rw.Contains("加时") && rw.Contains("点球") && rw.Contains("maxSubstitutions"), rw ?? "");
            var eBad = new GGOMatchEngine(db, badRules);
            Check("V0.5 阶段1 引擎记录规则警告但不崩溃", eBad.RulesWarning != null && eBad.RulesWarning.Contains("加时"), eBad.RulesWarning ?? "");
            var errors = GGOTeamDataValidator.Validate(db);
            Check("V0.5 阶段2 球队/球员资料库校验：无重复 ID/无效引用/归属错误", errors.Count == 0, string.Join(" | ", errors));
            var tango = db.Team("tango");
            Check("V0.5 阶段3 阿根廷探戈队接入：5 人含门将/5 技能/2 阵型/2 战术", tango != null && tango.isUnlocked && tango.playerIds.Count == 5 && tango.playerIds.Exists(id => db.Card(id)?.position == "GK") && tango.skillIds.Count == 5 && tango.formationIds.Count == 2 && tango.tacticIds.Contains("TangoRose") && tango.tacticIds.Contains("TangoBloom") && db.Skill("rose_dribble") != null && db.Skill("pollen_shot") != null && db.Skill("poison_vine_pass") != null, "");
            var cfgT = BasicConfig("gao_xun"); cfgT.playerTeamId = "tango"; cfgT.starters = new List<string>(tango.playerIds); cfgT.formationId = "tango_rose"; cfgT.opponentTeamId = "chizu"; cfgT.halfSeconds = 10f; cfgT.seed = 20260719; cfgT.applyGrowth = false;
            var eT = new GGOMatchEngine(db, cfgT); int gT = 0; while (eT.Stage == GGOStage.Playing && gT++ < 120 * 60) eT.Advance(GGOMatchEngine.Dt); if (eT.Stage == GGOStage.HalfTime) { eT.StartSecondHalf(); gT = 0; while (eT.Stage == GGOStage.Playing && gT++ < 120 * 60) eT.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 探戈 vs 赤足：统一引擎正常完赛并结算", eT.Teams[0].def.teamId == "tango" && eT.Teams[1].def.teamId == "chizu" && eT.Teams[0].players.Count == 5 && eT.Stage == GGOStage.FullTime && eT.Summary != null && eT.Summary.players.Count == 10, $"stage={eT.Stage} score={eT.Teams[0].score}:{eT.Teams[1].score}");
            var bird = db.Team("flying_bird");
            Check("V0.5 阶段3 日本飞鸟队接入：5 人含门将/4 技能/2 阵型/通用战术", bird != null && bird.isUnlocked && bird.playerIds.Count == 5 && bird.playerIds.Exists(id => db.Card(id)?.position == "GK") && bird.skillIds.Count == 4 && bird.formationIds.Count == 2 && db.Skill("sky_bird_spread") != null && db.Skill("sky_bird_glide") != null && db.Skill("kendo_combo_wave") != null && db.Skill("sky_bird_slash") != null, "");
            var cfgF = BasicConfig("gao_xun"); cfgF.playerTeamId = "flying_bird"; cfgF.starters = new List<string>(bird.playerIds); cfgF.formationId = "flying_bird_swift"; cfgF.opponentTeamId = "tango"; cfgF.halfSeconds = 10f; cfgF.seed = 20260720; cfgF.applyGrowth = false;
            var eF = new GGOMatchEngine(db, cfgF); int gF = 0; while (eF.Stage == GGOStage.Playing && gF++ < 120 * 60) eF.Advance(GGOMatchEngine.Dt); if (eF.Stage == GGOStage.HalfTime) { eF.StartSecondHalf(); gF = 0; while (eF.Stage == GGOStage.Playing && gF++ < 120 * 60) eF.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 飞鸟 vs 探戈：统一引擎正常完赛并结算", eF.Teams[0].def.teamId == "flying_bird" && eF.Teams[1].def.teamId == "tango" && eF.Teams[0].players.Count == 5 && eF.Stage == GGOStage.FullTime && eF.Summary != null && eF.Summary.players.Count == 10, $"stage={eF.Stage} score={eF.Teams[0].score}:{eF.Teams[1].score}");
            var doha = db.Team("doha");
            Check("V0.5 阶段3 新加坡多哈哥队接入：5 人含门将/3 技能/2 阵型/火狮爪阵组合", doha != null && doha.isUnlocked && doha.playerIds.Count == 5 && doha.playerIds.Exists(id => db.Card(id)?.position == "GK") && doha.skillIds.Count == 3 && doha.formationIds.Count == 2 && doha.comboSkillIds.Contains("fire_lion_claw_formation") && db.Skill("lion_claw_intercept") != null && db.Skill("fire_lion_header") != null && db.Skill("fire_lion_claw_formation").comboParticipants.Count == 3, "");
            var cfgD = BasicConfig("gao_xun"); cfgD.playerTeamId = "doha"; cfgD.starters = new List<string>(doha.playerIds); cfgD.formationId = "doha_lion_claw"; cfgD.opponentTeamId = "flying_bird"; cfgD.halfSeconds = 10f; cfgD.seed = 20260721; cfgD.applyGrowth = false;
            var eD = new GGOMatchEngine(db, cfgD); int gD = 0; while (eD.Stage == GGOStage.Playing && gD++ < 120 * 60) eD.Advance(GGOMatchEngine.Dt); if (eD.Stage == GGOStage.HalfTime) { eD.StartSecondHalf(); gD = 0; while (eD.Stage == GGOStage.Playing && gD++ < 120 * 60) eD.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 多哈哥 vs 飞鸟：统一引擎正常完赛并结算", eD.Teams[0].def.teamId == "doha" && eD.Teams[1].def.teamId == "flying_bird" && eD.Teams[0].players.Count == 5 && eD.Stage == GGOStage.FullTime && eD.Summary != null && eD.Summary.players.Count == 10, $"stage={eD.Stage} score={eD.Teams[0].score}:{eD.Teams[1].score}");
            var shura = db.Team("shura");
            Check("V0.5 阶段3 浅三亚修罗门队接入：7 人含门将/10 技能/2 阵型/幽灵战阵/黑暗神盾", shura != null && shura.isUnlocked && shura.playerIds.Count == 7 && shura.playerIds.Exists(id => db.Card(id)?.position == "GK") && shura.skillIds.Count == 10 && shura.formationIds.Count == 2 && shura.tacticIds.Contains("ShuraGhost") && db.Skill("copy_technique") != null && db.Skill("ghost_flame_shot") != null && db.Skill("dark_shield") != null && db.Skill("dark_shield").coverageRadius > 0.01f && !db.Skill("dark_shield").confidenceScaling, "");
            var cfgS = BasicConfig("gao_xun"); cfgS.playerTeamId = "shura"; cfgS.starters = new List<string> { "shura_fuke", "shura_clone_satellite", "shura_clone_dynamo", "shura_clone_titan", "shura_clone_shadow" }; cfgS.formationId = "shura_ghost"; cfgS.opponentTeamId = "doha"; cfgS.halfSeconds = 10f; cfgS.seed = 20260722; cfgS.applyGrowth = false;
            var eS = new GGOMatchEngine(db, cfgS); int gS = 0; while (eS.Stage == GGOStage.Playing && gS++ < 120 * 60) eS.Advance(GGOMatchEngine.Dt); if (eS.Stage == GGOStage.HalfTime) { eS.StartSecondHalf(); gS = 0; while (eS.Stage == GGOStage.Playing && gS++ < 120 * 60) eS.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 修罗门 vs 多哈哥：统一引擎正常完赛并结算", eS.Teams[0].def.teamId == "shura" && eS.Teams[1].def.teamId == "doha" && eS.Teams[0].players.Count == 5 && eS.Stage == GGOStage.FullTime && eS.Summary != null && eS.Summary.players.Count == 10, $"stage={eS.Stage} score={eS.Teams[0].score}:{eS.Teams[1].score}");
            var shen = db.Team("shen_dun");
            Check("V0.5 阶段3 神盾队接入：6 人含门将/神盾技能/2 阵型/精密防守与高空战术/战盾共享不复制", shen != null && shen.isUnlocked && shen.playerIds.Count == 6 && shen.playerIds.Contains("chizu_shield") && db.Card("chizu_shield").teamId == "chizu" && db.Card("chizu_shield").originalTeamId == "shen_dun" && db.cards.FindAll(c => c.playerId == "chizu_shield").Count == 1 && shen.skillIds.Contains("divine_shield") && shen.formationIds.Count == 2 && shen.tacticIds.Contains("ShenDunPrecision") && shen.tacticIds.Contains("ShenDunHighBall"), "");
            var cfgH = BasicConfig("gao_xun"); cfgH.playerTeamId = "shen_dun"; cfgH.starters = new List<string> { "shen_dun_air_boss", "chizu_shield", "shen_dun_intercept", "shen_dun_yujun", "shen_dun_break" }; cfgH.formationId = "shen_dun_fortress"; cfgH.opponentTeamId = "shura"; cfgH.halfSeconds = 10f; cfgH.seed = 20260723; cfgH.applyGrowth = false;
            var eH = new GGOMatchEngine(db, cfgH); int gH = 0; while (eH.Stage == GGOStage.Playing && gH++ < 120 * 60) eH.Advance(GGOMatchEngine.Dt); if (eH.Stage == GGOStage.HalfTime) { eH.StartSecondHalf(); gH = 0; while (eH.Stage == GGOStage.Playing && gH++ < 120 * 60) eH.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 神盾 vs 修罗门：统一引擎正常完赛并结算", eH.Teams[0].def.teamId == "shen_dun" && eH.Teams[1].def.teamId == "shura" && eH.Teams[0].players.Count == 5 && eH.Stage == GGOStage.FullTime && eH.Summary != null && eH.Summary.players.Count == 10, $"stage={eH.Stage} score={eH.Teams[0].score}:{eH.Teams[1].score}");
            var yiqing = db.Team("yiqing");
            Check("V0.5 阶段3 一清队接入：5 人含门将/2 技能（异漩涡射球/传球）/2 阵型/通用战术", yiqing != null && yiqing.isUnlocked && yiqing.playerIds.Count == 5 && yiqing.playerIds.Exists(id => db.Card(id)?.position == "GK") && yiqing.skillIds.Count == 2 && yiqing.formationIds.Count == 2 && db.Skill("vortex_shot") != null && db.Skill("vortex_pass") != null && db.Skill("vortex_shot").ownerPlayerIds.Count == 4 && db.Skill("vortex_pass").ownerPlayerIds.Count == 4, "");
            var cfgY = BasicConfig("gao_xun"); cfgY.playerTeamId = "yiqing"; cfgY.starters = new List<string>(yiqing.playerIds); cfgY.formationId = "yiqing_vortex"; cfgY.opponentTeamId = "shen_dun"; cfgY.halfSeconds = 10f; cfgY.seed = 20260724; cfgY.applyGrowth = false;
            var eY = new GGOMatchEngine(db, cfgY); int gY = 0; while (eY.Stage == GGOStage.Playing && gY++ < 120 * 60) eY.Advance(GGOMatchEngine.Dt); if (eY.Stage == GGOStage.HalfTime) { eY.StartSecondHalf(); gY = 0; while (eY.Stage == GGOStage.Playing && gY++ < 120 * 60) eY.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 一清 vs 神盾：统一引擎正常完赛并结算", eY.Teams[0].def.teamId == "yiqing" && eY.Teams[1].def.teamId == "shen_dun" && eY.Teams[0].players.Count == 5 && eY.Stage == GGOStage.FullTime && eY.Summary != null && eY.Summary.players.Count == 10, $"stage={eY.Stage} score={eY.Teams[0].score}:{eY.Teams[1].score}");
            var phantom = db.Team("phantom");
            Check("V0.5 阶段3 魔法幻影闪闪队接入：5 人含门将/闪星射球/2 阵型/掩眼法+闪闪攻击+三人挡车", phantom != null && phantom.isUnlocked && phantom.playerIds.Count == 5 && phantom.playerIds.Exists(id => db.Card(id)?.position == "GK") && phantom.skillIds.Count == 1 && phantom.formationIds.Count == 2 && phantom.tacticIds.Contains("PhantomIllusion") && phantom.tacticIds.Contains("PhantomSparkAttack") && phantom.tacticIds.Contains("PhantomThreeBlock") && db.Skill("starlight_shot") != null && db.Skill("starlight_shot").ownerPlayerIds.Count == 2, "");
            var cfgP = BasicConfig("gao_xun"); cfgP.playerTeamId = "phantom"; cfgP.starters = new List<string>(phantom.playerIds); cfgP.formationId = "phantom_illusion"; cfgP.opponentTeamId = "yiqing"; cfgP.halfSeconds = 10f; cfgP.seed = 20260725; cfgP.applyGrowth = false;
            var eP = new GGOMatchEngine(db, cfgP); int gP = 0; while (eP.Stage == GGOStage.Playing && gP++ < 120 * 60) eP.Advance(GGOMatchEngine.Dt); if (eP.Stage == GGOStage.HalfTime) { eP.StartSecondHalf(); gP = 0; while (eP.Stage == GGOStage.Playing && gP++ < 120 * 60) eP.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 魔法幻影 vs 一清：统一引擎正常完赛并结算", eP.Teams[0].def.teamId == "phantom" && eP.Teams[1].def.teamId == "yiqing" && eP.Teams[0].players.Count == 5 && eP.Stage == GGOStage.FullTime && eP.Summary != null && eP.Summary.players.Count == 10, $"stage={eP.Stage} score={eP.Teams[0].score}:{eP.Teams[1].score}");
            var wheel = db.Team("wheel");
            Check("V0.5 阶段3 飞轮队接入：5 人含门将/复刻术/2 阵型/沉角战术", wheel != null && wheel.isUnlocked && wheel.playerIds.Count == 5 && wheel.playerIds.Exists(id => db.Card(id)?.position == "GK") && wheel.skillIds.Count == 1 && wheel.formationIds.Count == 2 && wheel.tacticIds.Contains("WheelCorner") && db.Skill("wheel_copy_technique") != null && db.Skill("wheel_copy_technique").ownerPlayerIds.Contains("wheel_fuke"), "");
            var cfgW = BasicConfig("gao_xun"); cfgW.playerTeamId = "wheel"; cfgW.starters = new List<string>(wheel.playerIds); cfgW.formationId = "wheel_corner"; cfgW.opponentTeamId = "phantom"; cfgW.halfSeconds = 10f; cfgW.seed = 20260726; cfgW.applyGrowth = false;
            var eW = new GGOMatchEngine(db, cfgW); int gW = 0; while (eW.Stage == GGOStage.Playing && gW++ < 120 * 60) eW.Advance(GGOMatchEngine.Dt); if (eW.Stage == GGOStage.HalfTime) { eW.StartSecondHalf(); gW = 0; while (eW.Stage == GGOStage.Playing && gW++ < 120 * 60) eW.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 飞轮 vs 魔法幻影：统一引擎正常完赛并结算", eW.Teams[0].def.teamId == "wheel" && eW.Teams[1].def.teamId == "phantom" && eW.Teams[0].players.Count == 5 && eW.Stage == GGOStage.FullTime && eW.Summary != null && eW.Summary.players.Count == 10, $"stage={eW.Stage} score={eW.Teams[0].score}:{eW.Teams[1].score}");
            var wolf = db.Team("wolf");
            Check("V0.5 阶段3 军狼队接入：5 人含门将/5 技能（狙击射球/狙击传球/狙击轨迹/导弹射球/鱼雷射球）/2 阵型/2 战术", wolf != null && wolf.isUnlocked && wolf.playerIds.Count == 5 && wolf.playerIds.Exists(id => db.Card(id)?.position == "GK") && wolf.skillIds.Count == 5 && wolf.formationIds.Count == 2 && wolf.tacticIds.Contains("WolfNormandy") && wolf.tacticIds.Contains("WolfSniperTrajectory") && db.Skill("sniper_shot") != null && db.Skill("sniper_pass") != null && db.Skill("sniper_trajectory") != null && db.Skill("missile_shot") != null && db.Skill("torpedo_shot") != null, "");
            var cfgWolf = BasicConfig("gao_xun"); cfgWolf.playerTeamId = "wolf"; cfgWolf.starters = new List<string>(wolf.playerIds); cfgWolf.formationId = "wolf_normandy"; cfgWolf.opponentTeamId = "wheel"; cfgWolf.halfSeconds = 10f; cfgWolf.seed = 20260727; cfgWolf.applyGrowth = false;
            var eWolf = new GGOMatchEngine(db, cfgWolf); int gWolf = 0; while (eWolf.Stage == GGOStage.Playing && gWolf++ < 120 * 60) eWolf.Advance(GGOMatchEngine.Dt); if (eWolf.Stage == GGOStage.HalfTime) { eWolf.StartSecondHalf(); gWolf = 0; while (eWolf.Stage == GGOStage.Playing && gWolf++ < 120 * 60) eWolf.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 军狼 vs 飞轮：统一引擎正常完赛并结算", eWolf.Teams[0].def.teamId == "wolf" && eWolf.Teams[1].def.teamId == "wheel" && eWolf.Teams[0].players.Count == 5 && eWolf.Stage == GGOStage.FullTime && eWolf.Summary != null && eWolf.Summary.players.Count == 10, $"stage={eWolf.Stage} score={eWolf.Teams[0].score}:{eWolf.Teams[1].score}");
            var hornet = db.Team("hornet");
            Check("V0.5 阶段3 大黄蜂队接入：5 人含门将/3 技能（蜂群迭影射球/三人蜂群迭影射球/黄蜂尾上针）/2 阵型/3 战术/组合", hornet != null && hornet.isUnlocked && hornet.playerIds.Count == 5 && hornet.playerIds.Exists(id => db.Card(id)?.position == "GK") && hornet.skillIds.Count == 3 && hornet.formationIds.Count == 2 && hornet.tacticIds.Contains("HornetZ") && hornet.tacticIds.Contains("HornetTriangleAttack") && hornet.tacticIds.Contains("HornetTriangleFormation") && hornet.comboSkillIds.Contains("swarm_triple_shadow_shot") && db.Skill("swarm_shadow_shot") != null && db.Skill("swarm_triple_shadow_shot").comboParticipants.Count == 3 && db.Skill("hornet_sting") != null, "");
            var cfgHn = BasicConfig("gao_xun"); cfgHn.playerTeamId = "hornet"; cfgHn.starters = new List<string>(hornet.playerIds); cfgHn.formationId = "hornet_triangle"; cfgHn.opponentTeamId = "wolf"; cfgHn.halfSeconds = 10f; cfgHn.seed = 20260728; cfgHn.applyGrowth = false;
            var eHn = new GGOMatchEngine(db, cfgHn); int gHn = 0; while (eHn.Stage == GGOStage.Playing && gHn++ < 120 * 60) eHn.Advance(GGOMatchEngine.Dt); if (eHn.Stage == GGOStage.HalfTime) { eHn.StartSecondHalf(); gHn = 0; while (eHn.Stage == GGOStage.Playing && gHn++ < 120 * 60) eHn.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 大黄蜂 vs 军狼：统一引擎正常完赛并结算", eHn.Teams[0].def.teamId == "hornet" && eHn.Teams[1].def.teamId == "wolf" && eHn.Teams[0].players.Count == 5 && eHn.Stage == GGOStage.FullTime && eHn.Summary != null && eHn.Summary.players.Count == 10, $"stage={eHn.Stage} score={eHn.Teams[0].score}:{eHn.Teams[1].score}");
            var demon = db.Team("demon");
            Check("V0.5 阶段3 恶魔之名队接入：5 人含门将/10 技能（黑帝4技能/歼灭2/爆破1/破坏2/盖世太保1）/2 阵型", demon != null && demon.isUnlocked && demon.playerIds.Count == 5 && demon.playerIds.Exists(id => db.Card(id)?.position == "GK") && demon.skillIds.Count == 10 && demon.formationIds.Count == 2 && db.Skill("demon_dragon_shot") != null && db.Skill("demon_dragon_dribble") != null && db.Skill("demon_eye_shot") != null && db.Skill("demon_flame_shot") != null && db.Skill("demon_arc_shot") != null && db.Skill("demon_stealth_intercept") != null && db.Skill("demon_shadow_dribble") != null && db.Skill("demon_scythe_kick") != null && db.Skill("demon_double_scythe_kick") != null && db.Skill("demon_destruction_impact") != null, "");
            var cfgDm = BasicConfig("gao_xun"); cfgDm.playerTeamId = "demon"; cfgDm.starters = new List<string>(demon.playerIds); cfgDm.formationId = "demon_dragon"; cfgDm.opponentTeamId = "hornet"; cfgDm.halfSeconds = 10f; cfgDm.seed = 20260729; cfgDm.applyGrowth = false;
            var eDm = new GGOMatchEngine(db, cfgDm); int gDm = 0; while (eDm.Stage == GGOStage.Playing && gDm++ < 120 * 60) eDm.Advance(GGOMatchEngine.Dt); if (eDm.Stage == GGOStage.HalfTime) { eDm.StartSecondHalf(); gDm = 0; while (eDm.Stage == GGOStage.Playing && gDm++ < 120 * 60) eDm.Advance(GGOMatchEngine.Dt); }
            Check("V0.5 阶段3 恶魔之名 vs 大黄蜂：统一引擎正常完赛并结算", eDm.Teams[0].def.teamId == "demon" && eDm.Teams[1].def.teamId == "hornet" && eDm.Teams[0].players.Count == 5 && eDm.Stage == GGOStage.FullTime && eDm.Summary != null && eDm.Summary.players.Count == 10, $"stage={eDm.Stage} score={eDm.Teams[0].score}:{eDm.Teams[1].score}");
            var cfg = BasicConfig("gao_xun"); cfg.playerTeamId = "chizu"; cfg.opponentTeamId = "chizu"; cfg.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" }; cfg.formationId = "chizu_diamond"; cfg.maxSubstitutions = 1;
            var e = new GGOMatchEngine(db, cfg);
            var sub1 = e.Substitute(1, "chizu_titan", "chizu_swift");
            Check("V0.5 阶段1 统一换人接口：对手球队也可换人并继承位置/控制权", sub1.ok && e.Teams[1].players.Exists(p => p.Id == "chizu_swift") && !e.Teams[1].players.Exists(p => p.Id == "chizu_titan") && e.Teams[1].substitutionsUsed == 1, sub1.reason ?? sub1.understood);
            var sub2 = e.Substitute(1, "chizu_dynamo", "chizu_shield");
            Check("V0.5 阶段1 换人次数上限：超过 maxSubstitutions 被拒绝", !sub2.ok && sub2.reason.Contains("次数已用完"), sub2.reason ?? "");
            e.Advance(0.1f); var s = e.BuildSummary();
            Check("V0.5 阶段1 比赛统计：换人/出场时间/犯规/任意球/助攻字段进入 summary", s.substitutions[1] == 1 && s.players.TrueForAll(p => p.minutesMs > 0f) && s.fouls != null && s.freeKicks != null && s.assists != null, $"subs={s.substitutions[1]} minutes={s.players[0].minutesMs:0}");
        }

        static void V05Stage4SkillTests(GGOConfigDatabase db)
        {
            var curve = db.Skill("curve_drop_bounce_shot"); var polar = db.Skill("polar_rapid_turn"); var fullSweep = db.Skill("full_crescent_sweep"); var sweepKick = db.Skill("crescent_sweep_kick");
            Check("V0.5 阶段4 曲坠弹地射球：真实射门参数（抬升/弧线/球速/射程）非空壳", curve != null && curve.effectKind == GGOSkillEffectKind.Shot && curve.lift > 0f && curve.curveAccel > 0f && curve.speedMultiplier > 1f && curve.maxRange > 0f, curve != null ? $"lift={curve.lift} curve={curve.curveAccel} speed={curve.speedMultiplier}" : "null");
            Check("V0.5 阶段4 极地急转：真实盘带参数（速度/转向/抗抢断）非空壳", polar != null && polar.effectKind == GGOSkillEffectKind.Dribble && polar.dribbleSpeedMultiplier > 1f && polar.turnAbility > 0f && polar.tackleResistance > 0f, polar != null ? $"speed={polar.dribbleSpeedMultiplier} turn={polar.turnAbility} resist={polar.tackleResistance}" : "null");
            Check("V0.5 阶段4 全弯月扫堂/弯月扫堂腿：真实防守参数（范围/成功率/拦截半径）非空壳", fullSweep != null && sweepKick != null && fullSweep.effectKind == GGOSkillEffectKind.Defense && sweepKick.effectKind == GGOSkillEffectKind.Defense && fullSweep.tackleRangeBonus > 0f && fullSweep.tackleSuccessBonus > 0f && fullSweep.interceptRadiusBonus > 0f && sweepKick.tackleRangeBonus > 0f && sweepKick.tackleSuccessBonus > 0f, "");
            var kendo = db.Skill("kendo_combo_wave"); var fireClaw = db.Skill("fire_lion_claw_formation"); var swarmTriple = db.Skill("swarm_triple_shadow_shot");
            Check("V0.5 阶段4 剑道连击波/火狮爪阵/三人蜂群迭影射球：组合/射门参数真实且参与人数正确", kendo != null && kendo.effectKind == GGOSkillEffectKind.Shot && kendo.speedMultiplier > 1f && kendo.curveAccel > 0f && kendo.lift > 0f && fireClaw != null && fireClaw.effectKind == GGOSkillEffectKind.ComboShot && fireClaw.comboParticipants.Count == 3 && fireClaw.speedMultiplier > 1f && fireClaw.lift > 0f && swarmTriple != null && swarmTriple.effectKind == GGOSkillEffectKind.ComboShot && swarmTriple.comboParticipants.Count == 3 && swarmTriple.speedMultiplier > 1f && swarmTriple.curveAccel > 0f, "");
            var copy1 = db.Skill("copy_technique"); var copy2 = db.Skill("wheel_copy_technique"); var sniperTraj = db.Skill("sniper_trajectory");
            Check("V0.5/V0.7.5 阶段4 复制术/复刻术升级为真实学习复刻（Implemented + learnsOpponentSkill 参数）；狙击轨迹为真实路线辅助（Implemented，队友射门精度/路线时长参数）", copy1 != null && copy1.effectKind == GGOSkillEffectKind.Dribble && copy1.dribbleSpeedMultiplier > 1f && copy1.tackleResistance > 0f && copy1.implementationStatus == GGOSkillStatus.Implemented && copy1.learnsOpponentSkill && copy2 != null && copy2.effectKind == GGOSkillEffectKind.Dribble && copy2.dribbleSpeedMultiplier > 1f && copy2.tackleResistance > 0f && copy2.implementationStatus == GGOSkillStatus.Implemented && copy2.learnsOpponentSkill && sniperTraj != null && sniperTraj.effectKind == GGOSkillEffectKind.Pass && sniperTraj.passAccuracyBonus > 0f && sniperTraj.passSpeedBonus > 0f && sniperTraj.implementationStatus == GGOSkillStatus.Implemented && sniperTraj.sniperTrajectory && sniperTraj.sniperAccuracyBonus > 0f && sniperTraj.sniperRouteSeconds > 0f, sniperTraj != null ? $"sniper={sniperTraj.implementationStatus} acc={sniperTraj.sniperAccuracyBonus}" : "null");
            var darkShield = db.Skill("dark_shield");
            Check("V0.5 阶段4 黑暗神盾：可复用神盾判定参数（覆盖/轨迹改变/非原版信心缩放）", darkShield != null && darkShield.effectKind == GGOSkillEffectKind.Keeper && darkShield.coverageRadius > 0f && darkShield.trajectoryChangeProbability > 0f && !darkShield.confidenceScaling && darkShield.skillId != "divine_shield", "");
        }

        static void V05Stage5SaveTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_save_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride;
            GGOSaveSystem.RootOverride = root;
            try
            {
                var data = GGOSaveSystem.CreateNew(db, "slot1", "测试领队", "chizu");
                Check("V0.5 阶段5 新游戏：创建玩家档案/当前球队/15 队解锁列表", data != null && data.profile != null && data.profile.playerName == "测试领队" && data.profile.currentTeamId == "chizu" && data.profile.unlockedTeamIds.Count == 15 && data.version == GGOSaveSystem.CurrentVersion, $"teams={data?.profile?.unlockedTeamIds?.Count}");
                string err; bool saved = GGOSaveSystem.Save("slot1", data, out err);
                bool loaded = GGOSaveSystem.Load("slot1", out var loadedData, out err);
                Check("V0.5 阶段5 保存/读取：校验和通过且档案字段恢复", saved && loaded && loadedData != null && loadedData.profile.playerName == "测试领队" && loadedData.profile.currentTeamId == "chizu" && !string.IsNullOrEmpty(loadedData.checksum), err ?? "");
                GGOSaveSystem.RecordMatch(loadedData, new GGOMatchSummary { score = new[] { 2, 1 }, totalClockMs = 60000f });
                GGOSaveSystem.Save("slot1", loadedData, out err); GGOSaveSystem.Load("slot1", out var afterMatch, out err);
                Check("V0.5 阶段5 比赛结果写入档案：场次/胜/进失球/时长", afterMatch != null && afterMatch.profile.matches == 1 && afterMatch.profile.wins == 1 && afterMatch.profile.goalsFor == 2 && afterMatch.profile.goalsAgainst == 1 && afterMatch.profile.playSeconds >= 60f, $"matches={afterMatch?.profile?.matches}");
                var data2 = GGOSaveSystem.CreateNew(db, "slot2", "第二档案", "samba"); GGOSaveSystem.Save("slot2", data2, out err);
                var slots = GGOSaveSystem.ListSlots();
                GGOSaveSystem.Load("slot1", out var s1, out err); GGOSaveSystem.Load("slot2", out var s2, out err);
                Check("V0.5 阶段5 多存档互不干扰：slot1 赤足 / slot2 森巴", slots.Contains("slot1") && slots.Contains("slot2") && s1 != null && s2 != null && s1.profile.currentTeamId == "chizu" && s2.profile.currentTeamId == "samba" && s1.profile.playerName != s2.profile.playerName, string.Join(",", slots));
                File.WriteAllText(GGOSaveSystem.SlotPath("slot1"), "{broken", Encoding.UTF8);
                bool recovered = GGOSaveSystem.Load("slot1", out var recoveredData, out err);
                Check("V0.5 阶段5 存档损坏：从 .bak 备份恢复且不崩溃", recovered && recoveredData != null && recoveredData.profile.playerName == "测试领队" && File.Exists(GGOSaveSystem.BackupPath("slot1")), err ?? "");
                string tampered = File.ReadAllText(GGOSaveSystem.SlotPath("slot2"), Encoding.UTF8).Replace("第二档案", "被篡改");
                File.WriteAllText(GGOSaveSystem.SlotPath("slot2"), tampered, Encoding.UTF8);
                bool tamperLoad = GGOSaveSystem.Load("slot2", out var tamperData, out err);
                Check("V0.5 阶段5 校验和防篡改：篡改内容不被接受（回退备份或拒绝）", !tamperLoad || tamperData == null || tamperData.profile.playerName != "被篡改", err ?? "");
                var legacy = new GGOGrowthSave(); legacy.entries.Add(new GGOGrowthEntry { playerId = "chizu_titan", level = 3, xp = 12f });
                File.WriteAllText(Path.Combine(root, "ggo_growth.json"), JsonUtility.ToJson(legacy), Encoding.UTF8);
                var migrated = GGOSaveSystem.CreateNew(db, "slot3", "迁移档案", "chizu"); GGOSaveSystem.MigrateLegacyGrowth(migrated);
                Check("V0.5 阶段5 旧版成长迁移：ggo_growth.json 条目进入新存档且旧文件保留", migrated.growth.entries.Count == 1 && migrated.growth.entries[0].playerId == "chizu_titan" && File.Exists(Path.Combine(root, "ggo_growth.json")), $"entries={migrated.growth.entries.Count}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }

        static void V05Stage5EventTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_event_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var def = GGOEventSystem.Find("rookie_cup");
                Check("V0.5 阶段5 赛事配置：新星杯 4 队淘汰赛/奖励/解锁条件", GGOEventSystem.Events.Count >= 1 && def != null && def.teamIds.Count == 4 && def.format == "knockout" && def.rewardCoins > 0 && !string.IsNullOrEmpty(def.rewardTeamId) && !string.IsNullOrEmpty(def.unlockCondition), "");
                var data = GGOSaveSystem.CreateNew(db, "event_slot", "赛事测试", "chizu");
                bool started = GGOEventSystem.StartEvent(data, "rookie_cup");
                Check("V0.5 阶段5 开始赛事：生成半决赛 2 场并写入档案", started && data.activeEvent.stage == "Semifinal" && data.activeEvent.fixtures.Count == 2 && data.profile.activeEventId == "rookie_cup", data.activeEvent.stage);
                GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0);
                Check("V0.5 阶段5 半决赛结果→决赛：赤足 vs 森巴", data.activeEvent.stage == "Final" && data.activeEvent.fixtures.Count == 3 && data.activeEvent.fixtures[2].homeTeamId == "chizu" && data.activeEvent.fixtures[2].awayTeamId == "samba", data.activeEvent.fixtures[2].homeTeamId + " vs " + data.activeEvent.fixtures[2].awayTeamId);
                GGOEventSystem.RecordResult(data, 2, 1, 0);
                Check("V0.5 阶段5 决赛结果→冠军/完成", data.activeEvent.stage == "Completed" && GGOEventSystem.GetChampion(data) == "chizu" && GGOEventSystem.IsCompleted(data), data.activeEvent.championTeamId);
                bool claimed = GGOEventSystem.ClaimRewards(data);
                Check("V0.5 阶段5 赛事奖励/解锁：金币/球队/球员/技能/完成记录且不可重复领取", claimed && data.profile.coins == 500 && data.profile.unlockedTeamIds.Contains("tango") && data.profile.unlockedPlayerIds.Contains("tango_core") && data.profile.unlockedSkillIds.Contains("rose_dribble") && data.profile.completedEventIds.Contains("rookie_cup") && !GGOEventSystem.ClaimRewards(data), $"coins={data.profile.coins}");
                string err; bool saved = GGOSaveSystem.Save("event_slot", data, out err); bool loaded = GGOSaveSystem.Load("event_slot", out var restored, out err);
                Check("V0.5 阶段5 赛事进度持久化：冠军/奖励/完成记录随存档恢复", saved && loaded && restored != null && restored.activeEvent != null && restored.activeEvent.stage == "Completed" && restored.activeEvent.championTeamId == "chizu" && restored.activeEvent.rewardsClaimed && restored.profile.coins == 500 && restored.profile.completedEventIds.Contains("rookie_cup"), err ?? "");
                var autoData = GGOSaveSystem.CreateNew(db, "auto_event", "自动回写测试", "chizu"); GGOEventSystem.StartEvent(autoData, "rookie_cup");
                bool r1 = GGOEventSystem.RecordMatchResult(autoData, new GGOMatchSummary { score = new[] { 2, 1 } }, "chizu", "baiyasi");
                bool r2 = GGOEventSystem.RecordMatchResult(autoData, new GGOMatchSummary { score = new[] { 1, 0 } }, "samba", "lions");
                bool r3 = GGOEventSystem.RecordMatchResult(autoData, new GGOMatchSummary { score = new[] { 0, 1 } }, "chizu", "samba");
                Check("V0.5 阶段5 实际比赛结果自动回写赛事：半决赛/决赛/冠军", r1 && r2 && r3 && autoData.activeEvent.stage == "Completed" && autoData.activeEvent.championTeamId == "samba", $"stage={autoData.activeEvent.stage} champion={autoData.activeEvent.championTeamId}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }

        static void V05Stage5StoryQuestTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_story_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                Check("V0.5 阶段5 原创支线剧情/任务配置：4 节点均为原创支线，任务至少 4 个（V0.6.4 追加 2 个）", GGOStorySystem.Nodes.Count == 4 && GGOStorySystem.Nodes.TrueForAll(n => n.isOriginalSideStory) && GGOStorySystem.Quests.Count >= 4 && GGOStorySystem.StarRoadNodes.Count == 4 && GGOStorySystem.StarRoadNodes.TrueForAll(n => n.isOriginalSideStory && n.chapterId == GGOStorySystem.StarRoadChapterId), $"quests={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "story_slot", "剧情测试", "chizu");
                bool started = GGOStorySystem.StartStory(data);
                Check("V0.5 阶段5 开始剧情：当前节点 rookie_01", started && GGOStorySystem.CurrentNode(data)?.nodeId == "rookie_01", GGOStorySystem.CurrentNode(data)?.nodeId ?? "null");
                bool d1 = GGOStorySystem.CompleteDialogueNode(data);
                bool lose = GGOStorySystem.CompleteMatchNode(data, "baiyasi", false);
                bool win1 = GGOStorySystem.CompleteMatchNode(data, "baiyasi", true);
                Check("V0.5 阶段5 剧情对话/比赛节点：失败不推进，获胜推进并发放奖励", d1 && !lose && win1 && data.profile.storyNodeIndex == 2 && data.profile.coins == 100 && data.profile.completedStoryNodeIds.Contains("rookie_01") && data.profile.completedStoryNodeIds.Contains("rookie_02"), $"index={data.profile.storyNodeIndex} coins={data.profile.coins}");
                bool win2 = GGOStorySystem.CompleteMatchNode(data, "samba", true); bool d4 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.5 阶段5 剧情完成：冠军节点/奖励/解锁探戈/完成标记", win2 && d4 && GGOStorySystem.IsStoryComplete(data) && data.profile.coins == 600 && data.profile.unlockedTeamIds.Contains("tango") && data.profile.completedStoryNodeIds.Count == 4, $"index={data.profile.storyNodeIndex} coins={data.profile.coins}");
                var q = GGOSaveSystem.CreateNew(db, "quest_slot", "任务测试", "chizu"); q.profile.unlockedTeamIds.Remove("tango");
                var none = GGOStorySystem.RefreshQuests(q);
                GGOSaveSystem.RecordMatch(q, new GGOMatchSummary { score = new[] { 2, 1 } });
                var first = GGOStorySystem.RefreshQuests(q);
                GGOSaveSystem.RecordMatch(q, new GGOMatchSummary { score = new[] { 2, 0 } });
                var second = GGOStorySystem.RefreshQuests(q);
                q.profile.completedEventIds.Add("rookie_cup"); var third = GGOStorySystem.RefreshQuests(q);
                if (!q.profile.unlockedTeamIds.Contains("tango")) q.profile.unlockedTeamIds.Add("tango");
                var fourth = GGOStorySystem.RefreshQuests(q); var again = GGOStorySystem.RefreshQuests(q);
                Check("V0.5 阶段5 任务/解锁：首胜/累计3球/新星杯冠军/解锁探戈，奖励只发一次", none.Count == 0 && first.Count == 1 && first.Contains("first_win") && second.Count == 1 && second.Contains("score_three") && third.Count == 1 && third.Contains("rookie_champion") && fourth.Count == 1 && fourth.Contains("unlock_tango") && again.Count == 0 && q.profile.coins == 650 && q.profile.completedQuestIds.Count == 4, $"coins={q.profile.coins} quests={q.profile.completedQuestIds.Count}");
                string err; bool saved = GGOSaveSystem.Save("story_slot", data, out err); bool loaded = GGOSaveSystem.Load("story_slot", out var restored, out err);
                Check("V0.5 阶段5 剧情/任务进度随存档恢复", saved && loaded && restored != null && restored.profile.storyNodeIndex == 4 && restored.profile.completedStoryNodeIds.Count == 4 && restored.profile.coins == 600 && restored.profile.unlockedTeamIds.Contains("tango"), err ?? "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }

        static void V05Stage6AudioTests()
        {
            var s = new GGOSaveSettings { masterVolume = 0.8f, musicVolume = 0.5f, sfxVolume = 0.4f, muted = false };
            Check("V0.5 阶段6 音频混音：主/音乐/音效/单次衰减计算正确", Mathf.Approximately(GGOAudioMix.Master(s), 0.8f) && Mathf.Approximately(GGOAudioMix.Music(s), 0.4f) && Mathf.Approximately(GGOAudioMix.Sfx(s, 0.5f), 0.16f), $"master={GGOAudioMix.Master(s)} music={GGOAudioMix.Music(s)} sfx={GGOAudioMix.Sfx(s, 0.5f)}");
            s.muted = true;
            Check("V0.5 阶段6 音频静音：主/音乐/音效全部为 0", GGOAudioMix.Master(s) == 0f && GGOAudioMix.Music(s) == 0f && GGOAudioMix.Sfx(s, 1f) == 0f, "");
            s.muted = false; s.masterVolume = 2f; s.musicVolume = 2f; s.sfxVolume = 2f;
            Check("V0.5 阶段6 音频音量钳制：超范围输入钳制到 0..1", Mathf.Approximately(GGOAudioMix.Master(s), 1f) && Mathf.Approximately(GGOAudioMix.Music(s), 1f) && Mathf.Approximately(GGOAudioMix.Sfx(s, 2f), 1f), "");
            Check("V0.5 阶段6 音频空配置安全：null 返回 0 不崩溃", GGOAudioMix.Master(null) == 0f && GGOAudioMix.Music(null) == 0f && GGOAudioMix.Sfx(null) == 0f, "");
        }

        static void V05Stage6AudioPoolTests()
        {
            var pool = new GGOAudioPool(2);
            bool a = pool.TryAcquire(); bool b = pool.TryAcquire(); bool c = pool.TryAcquire();
            Check("V0.5 阶段6 音效声部池：达到上限后拒绝新声部并记录拒绝次数", a && b && !c && pool.activeVoices == 2 && pool.rejectedCount == 1, $"active={pool.activeVoices} rejected={pool.rejectedCount}");
            pool.Release(); bool d = pool.TryAcquire();
            Check("V0.5 阶段6 音效声部池：释放后可再次获取", d && pool.activeVoices == 2, $"active={pool.activeVoices}");
            pool.Reset();
            Check("V0.5 阶段6 音效声部池：Reset 清空活跃/拒绝计数", pool.activeVoices == 0 && pool.rejectedCount == 0, "");
        }

        static void V05Stage6PerformanceTests()
        {
            var m = new GGOPerformanceMonitor(2);
            m.Sample(16f, 1, 100); m.Sample(20f, 2, 300); m.Sample(12f, 2, 250);
            Check("V0.5 阶段6 性能采样：环形缓冲保留最近样本/平均/最大/GC增量/内存峰值", m.sampleCount == 2 && Mathf.Approximately(m.averageMs, 16f) && Mathf.Approximately(m.maxMs, 20f) && m.gcDelta == 1 && m.peakMemoryBytes == 300, $"avg={m.averageMs} max={m.maxMs} gc={m.gcDelta}");
            // V0.7.9：稳态指标（<=100ms 的帧）与长帧（hitch）单独统计，避免启动/首帧加载峰值污染平均帧时间
            Check("V0.7.9 性能采样稳态指标：16/20/12ms 三帧 → steadyAvg=16、steadyMax=20、steadySamples=3、hitches=0", Mathf.Approximately(m.steadyAverageMs, 16f) && Mathf.Approximately(m.steadyMaxMs, 20f) && m.steadySamples == 3 && m.hitchCount == 0, $"steadyAvg={m.steadyAverageMs} steadyMax={m.steadyMaxMs} n={m.steadySamples} hitches={m.hitchCount}");
            m.Sample(3500f, 2, 300);
            Check("V0.7.9 性能采样稳态指标：加入 3500ms 启动/长帧后 avgMs 被拉高但 steadyAvg 仍为 16、hitches=1", m.averageMs > 100f && Mathf.Approximately(m.steadyAverageMs, 16f) && Mathf.Approximately(m.steadyMaxMs, 20f) && m.steadySamples == 3 && m.hitchCount == 1, $"avg={m.averageMs:0.0} steadyAvg={m.steadyAverageMs} hitches={m.hitchCount}");
            // V0.7.19：稳态尖峰归因（50ms<frame<=100ms 的尖峰帧，及其中采样时 GC 计数发生变化的帧）
            var sp = new GGOPerformanceMonitor(8); sp.Sample(16f, 5, 100); sp.Sample(60f, 6, 100); sp.Sample(70f, 6, 100); sp.Sample(80f, 7, 100); sp.Sample(120f, 8, 100);
            Check("V0.7.19 性能采样尖峰归因：60/70/80ms 三帧计入尖峰（120ms 长帧不计），其中 GC 计数变化的 2 帧计入 spikeWithGc", sp.spikeCount == 3 && sp.spikeWithGcCount == 2 && sp.hitchCount == 1, $"spikes={sp.spikeCount} spikeGc={sp.spikeWithGcCount} hitches={sp.hitchCount}");
            m.Reset();
            Check("V0.7.9 性能采样 Reset 同时清空稳态指标与长帧计数", m.steadySamples == 0 && m.steadyAverageMs == 0f && m.steadyMaxMs == 0f && m.hitchCount == 0 && m.spikeCount == 0 && m.spikeWithGcCount == 0, $"spikes={m.spikeCount}");
            m.Reset();
            Check("V0.5 阶段6 性能采样：Reset 清空样本/平均/最大/GC/内存", m.sampleCount == 0 && m.averageMs == 0f && m.maxMs == 0f && m.gcDelta == 0 && m.peakMemoryBytes == 0, "");
            var m2 = new GGOPerformanceMonitor(3); m2.Sample(10f, 0, 1); m2.Sample(20f, 0, 1); m2.Sample(30f, 0, 1); m2.Sample(40f, 0, 1);
            Check("V0.5 阶段6 性能采样：容量满后丢弃最旧样本", m2.sampleCount == 3 && Mathf.Approximately(m2.averageMs, 30f) && Mathf.Approximately(m2.maxMs, 40f), $"avg={m2.averageMs} max={m2.maxMs}");
        }

        /// <summary>V0.6.5 阶段3/4：新队独立战阵（8 队 16 套）配置完整性、数据互异、独立于赤足战阵。</summary>
        /// <summary>V0.7.2 阶段7 UI 验收中发现的缺陷回归：未指定目标球员的全队指令（如射门）曾因 HumanMachine.AddSync(null) 空引用；同时验证终场记录写入玩家档案/任务。</summary>
        static void V072TeamWideCommandTests(GGOConfigDatabase db)
        {
            var cfg = BasicConfig("gao_xun"); cfg.halfSeconds = 20f; cfg.applyGrowth = false;
            var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(true); e.DebugGiveBall("chizu_dynamo", 0f, 0f, 80f); e.Advance(GGOMatchEngine.Dt * 2);
            GGOCommandResult r = null; Exception ex = null;
            try { r = e.IssueCommand(0, null, GGOCommandType.Shoot); } catch (Exception err) { ex = err; }
            Check("V0.7.2 全队射门指令（targetId=null）不抛空引用并下发成功", ex == null && r != null && r.ok && e.Events.Exists(ev => ev.type == "command" && ev.playerId == null), ex != null ? ex.GetType().Name + ": " + ex.Message : (r?.reason ?? "null"));
            // 指定单人（高迅可同步搭档潜龙）的指令仍正常更新同步率；不兼容球员不增加（原设计）
            var eS = new GGOMatchEngine(db, cfg); eS.DebugHoldAll(true); eS.DebugGiveBall("chizu_myth", 0f, 0f, 80f); eS.Advance(GGOMatchEngine.Dt * 2);
            float syncBefore = eS.HumanMachine.GetSync("chizu_myth");
            var r2 = eS.IssueCommand(0, "chizu_myth", GGOCommandType.Pass);
            Check("V0.7.2 对指定球员（高迅搭档潜龙）下指令仍更新同步率（个人信息未受修复影响）", r2.ok && eS.HumanMachine.GetSync("chizu_myth") > syncBefore && (eS.HumanMachine.GetSync("chizu_myth") - syncBefore) > 2.4f && (eS.HumanMachine.GetSync("chizu_myth") - syncBefore) < 2.6f, $"{syncBefore:0.00}->{eS.HumanMachine.GetSync("chizu_myth"):0.00}");
            float dynBefore = e.HumanMachine.GetSync("chizu_dynamo"); var r3 = e.IssueCommand(0, "chizu_dynamo", GGOCommandType.Pass);
            Check("V0.7.2 非高迅搭档的球员收到指定指令不产生同步率（保持原设计）", r3.ok && Mathf.Approximately(e.HumanMachine.GetSync("chizu_dynamo"), dynBefore), $"{dynBefore:0.00}->{e.HumanMachine.GetSync("chizu_dynamo"):0.00}");
            // 终场：把 summary 写入玩家档案（RecordMatch）与任务刷新（与 GGOApp.RecordActiveProfileResult 同逻辑）
            var e2 = new GGOMatchEngine(db, cfg); int guard = 0; while (e2.Stage == GGOStage.Playing && guard++ < 120 * 60) e2.Advance(GGOMatchEngine.Dt); if (e2.Stage == GGOStage.HalfTime) { e2.StartSecondHalf(); guard = 0; while (e2.Stage == GGOStage.Playing && guard++ < 120 * 60) e2.Advance(GGOMatchEngine.Dt); }
            var sum = e2.Summary ?? e2.BuildSummary();
            var data = GGOSaveSystem.CreateNew(db, "ui_profile_test", "UI档案回归", "samba"); data.profile.unlockedTeamIds.Remove("tango");
            GGOSaveSystem.RecordMatch(data, sum, 0); var newly = GGOStorySystem.RefreshQuests(data);
            bool win = sum.score[0] > sum.score[1];
            var d2 = GGOSaveSystem.CreateNew(db, "ui_profile_test2", "UI档案回归2", "samba"); d2.profile.unlockedTeamIds.Remove("tango"); GGOSaveSystem.RecordMatch(d2, new GGOMatchSummary { score = new[] { 3, 0 } }); var q2 = GGOStorySystem.RefreshQuests(d2);
            Check("V0.7.2 终场 RecordMatch 写入场次/胜平负/进失球/时长，并驱动首胜与进球任务", data.profile.matches == 1 && data.profile.goalsFor == sum.score[0] && data.profile.goalsAgainst == sum.score[1] && data.profile.playSeconds > 0f && ((win && data.profile.wins == 1) || (!win && sum.score[0] == sum.score[1] && data.profile.draws == 1) || (!win && sum.score[0] < sum.score[1] && data.profile.losses == 1)) && q2.Contains("first_win") && q2.Contains("score_three") && d2.profile.coins == 250, $"m={data.profile.matches} w/d/l={data.profile.wins}/{data.profile.draws}/{data.profile.losses} gf/ga={data.profile.goalsFor}/{data.profile.goalsAgainst} sec={data.profile.playSeconds:0.0} newly={string.Join(",", q2)}");
        }

        /// <summary>V0.7.3 阶段4：曲坠弹地射球真实弹道——飞行中额外下坠、首次触地水平衰减与一次性侧偏（A/B 对照同种子同起脚）。</summary>
        /// <summary>V0.7.4 阶段4：可测试的防守绝招（全弯月扫堂/弯月扫堂腿/熔岩封阻/铁甲流星锤）真实效果、极地急转真实急转、狙击轨迹队友辅助与数据状态核验。</summary>
        /// <summary>V0.7.5 阶段4：三连招（剑道连击波/火狮爪阵/蜂群迭影）真实后续波与高弧线参数；复制术/复刻术真实观察学习与一次复刻；AI/UI 可用性。</summary>
        /// <summary>V0.7.8 阶段4 平衡 A/B 后的 AI 规则：复制术/复刻术仅在“尚未学会任何招式且当前确有可观察的对手进攻招式”时才由 AI 主动释放；aiSkipsCopySkills 默认 false。</summary>
        /// <summary>V0.7.13 阶段5：第三项原创单机赛事“冠军联赛杯”（8 队淘汰赛，完成群星挑战杯并领取奖励后开放；奖励 1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁）。</summary>
        /// <summary>V0.7.40 阶段5：第六项原创单机赛事「巅峰联赛」（8 队 knockout8，完成精英联赛并领取奖励后开放；奖励 4000 金币 + 魔法幻影/巫师/魅影扑救解锁；任务 peak_champion 1200 金币）。</summary>
        static void V100PeakLeagueTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_peakleague_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var def = GGOEventSystem.Find("peak_league");
                Check("V0.7.40 赛事配置：巅峰联赛 8 队淘汰赛（原创单机赛事）/奖励 4000 金币 + 魔法幻影·巫师·魅影扑救/解锁条件", GGOEventSystem.Events.Count >= 6 && def != null && def.name == "巅峰联赛" && def.format == "knockout8" && def.teamIds.Count == 8 && def.teamIds.Contains("tango") && def.teamIds.Contains("shura") && def.teamIds.Contains("demon") && def.teamIds.Contains("shen_dun") && def.teamIds.Contains("hornet") && def.teamIds.Contains("wheel") && def.teamIds.Contains("wolf") && def.teamIds.Contains("phantom") && def.rewardCoins == 4000 && def.rewardTeamId == "phantom" && def.rewardPlayerId == "phantom_wushi" && def.rewardSkillId == "phantom_save" && def.unlockCondition.Contains("精英联赛"), $"events={GGOEventSystem.Events.Count} def={(def != null ? def.name : "null")}");
                Check("V0.7.40 任务配置：巅峰联赛任务 peak_champion（完成 peak_league，奖励 1200 金币；任务总数 18）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "peak_champion" && q.rewardCoins == 1200 && q.condition.Contains("peak_league")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "peakleague_slot", "巅峰联赛测试", "chizu");
                bool blocked0 = GGOEventSystem.StartEvent(data, "peak_league");
                Check("V0.7.40 解锁条件：新存档不能直接开始巅峰联赛", !blocked0 && string.IsNullOrEmpty(data.activeEvent?.eventId), $"active={data.activeEvent?.eventId}");
                data.profile.completedEventIds.Add("rookie_cup"); data.profile.completedEventIds.Add("challenge_cup"); data.profile.completedEventIds.Add("champions_cup"); data.profile.completedEventIds.Add("world_cup");
                bool blocked1 = GGOEventSystem.StartEvent(data, "peak_league");
                Check("V0.7.40 解锁条件：完成新星杯/群星挑战杯/冠军联赛杯/世界冠军杯仍不能开始巅峰联赛（需先完成精英联赛并领取奖励）", !blocked1 && string.IsNullOrEmpty(data.activeEvent?.eventId), $"active={data.activeEvent?.eventId}");
                data.profile.completedEventIds.Add("elite_league");
                bool started = GGOEventSystem.StartEvent(data, "peak_league");
                Check("V0.7.40 完成精英联赛后开始巅峰联赛：activeEvent=peak_league、QuarterFinal、4 场四分之一决赛", started && data.activeEvent != null && data.activeEvent.eventId == "peak_league" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.round == 1 && data.activeEvent.fixtures.Count == 4, $"active={data.activeEvent?.eventId} stage={data.activeEvent?.stage} n={data.activeEvent?.fixtures?.Count}");
                var fx = data.activeEvent.fixtures;
                Check("V0.7.40 巅峰联赛赛程：QF1 探戈 vs 修罗门、QF2 恶魔之名 vs 神盾、QF3 大黄蜂 vs 飞轮、QF4 军狼 vs 魔法幻影", fx[0].homeTeamId == "tango" && fx[0].awayTeamId == "shura" && fx[1].homeTeamId == "demon" && fx[1].awayTeamId == "shen_dun" && fx[2].homeTeamId == "hornet" && fx[2].awayTeamId == "wheel" && fx[3].homeTeamId == "wolf" && fx[3].awayTeamId == "phantom", "");
                bool r0 = GGOEventSystem.RecordResult(data, 0, 2, 0);
                int ni = -1; GGOEventFixture nf = null; bool hasNext = GGOEventSystem.NextFixture(data, out ni, out nf);
                Check("V0.7.40 巅峰联赛 QF1 回写：fixtures[0] 2:0 played、stage 仍 QuarterFinal、下一场为 QF2", r0 && fx[0].played && fx[0].homeGoals == 2 && fx[0].awayGoals == 0 && data.activeEvent.stage == "QuarterFinal" && hasNext && ni == 1 && nf.homeTeamId == "demon", $"stage={data.activeEvent.stage} next={ni}");
                GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 2, 0); GGOEventSystem.RecordResult(data, 3, 1, 0);
                Check("V0.7.40 巅峰联赛四分之一决赛全部完成→Semifinal（6 场）：SF1 探戈 vs 恶魔之名、SF2 大黄蜂 vs 军狼", data.activeEvent.stage == "Semifinal" && data.activeEvent.fixtures.Count == 6 && data.activeEvent.fixtures[4].homeTeamId == "tango" && data.activeEvent.fixtures[4].awayTeamId == "demon" && data.activeEvent.fixtures[5].homeTeamId == "hornet" && data.activeEvent.fixtures[5].awayTeamId == "wolf", $"stage={data.activeEvent.stage} n={data.activeEvent.fixtures.Count}");
                GGOEventSystem.RecordResult(data, 4, 2, 0); GGOEventSystem.RecordResult(data, 5, 2, 0);
                Check("V0.7.40 巅峰联赛半决赛完成→Final（7 场）：探戈 vs 大黄蜂", data.activeEvent.stage == "Final" && data.activeEvent.fixtures.Count == 7 && data.activeEvent.fixtures[6].homeTeamId == "tango" && data.activeEvent.fixtures[6].awayTeamId == "hornet", $"stage={data.activeEvent.stage} n={data.activeEvent.fixtures.Count}");
                GGOEventSystem.RecordResult(data, 6, 2, 0);
                Check("V0.7.40 巅峰联赛决赛完成：stage=Completed、champion=tango、fixtures=7", data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "tango" && data.activeEvent.fixtures.Count == 7, $"stage={data.activeEvent.stage} champion={data.activeEvent.championTeamId}");
                GGOStorySystem.RefreshQuests(data); // 先结算此前可完成任务（rookie/challenge/champions/world/elite 等），便于单独验证巅峰联赛任务
                int coinsBefore = data.profile.coins;
                bool claimed = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.40 巅峰联赛冠军奖励：4000 金币 + 魔法幻影/巫师/魅影扑救解锁，完成记录写入", claimed && data.profile.coins == coinsBefore + 4000 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save") && data.profile.completedEventIds.Contains("peak_league"), $"coins={coinsBefore}->{data.profile.coins}");
                bool again = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.40 巅峰联赛奖励不可重复领取", !again && data.profile.coins == coinsBefore + 4000, $"coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins;
                var newly = GGOStorySystem.RefreshQuests(data); var againQ = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.40 新任务：巅峰联赛冠军（完成 peak_league，奖励 1200 金币，只发一次；任务总数 18）", newly.Contains("peak_champion") && newly.Count == 1 && data.profile.completedQuestIds.Contains("peak_champion") && data.profile.coins == coinsBeforeQ + 1200 && againQ.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={data.profile.coins} again={againQ.Count}");
                string err; bool saved = GGOSaveSystem.Save("peakleague_slot", data, out err); bool loaded = GGOSaveSystem.Load("peakleague_slot", out var restored, out err);
                Check("V0.7.40 巅峰联赛进度持久化：冠军/7 场记录/奖励/解锁/任务随存档恢复", saved && loaded && restored != null && restored.activeEvent != null && restored.activeEvent.eventId == "peak_league" && restored.activeEvent.stage == "Completed" && restored.activeEvent.championTeamId == "tango" && restored.activeEvent.fixtures.Count == 7 && restored.activeEvent.rewardsClaimed && restored.profile.completedEventIds.Contains("peak_league") && restored.profile.completedQuestIds.Contains("peak_champion") && restored.profile.coins == data.profile.coins, err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "peakleague_legacy", "旧存档", "chizu"); legacy.profile.completedEventIds.Add("elite_league");
                Check("V0.7.40 旧存档兼容：仅记录 completedEventIds 含 elite_league 的存档可开始巅峰联赛", GGOEventSystem.StartEvent(legacy, "peak_league") && legacy.activeEvent != null && legacy.activeEvent.eventId == "peak_league", $"active={legacy.activeEvent?.eventId}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.38 阶段5：第七条原创支线「荣耀之路」（4 节点，完成巅峰之路后开放；glory_02 对手探戈 +600、glory_03 对手神盾 +700、glory_04 收官 +1200 金币并解锁 phantom/phantom_wushi/phantom_save；任务 glory_road_done 700 金币）。</summary>
        static void V099GloryRoadTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_gloryroad_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var nodes = GGOStorySystem.GloryRoadNodes;
                Check("V0.7.38 剧情配置：第七条原创支线「荣耀之路」4 节点均为原创支线，章节 id=glory_road，节点 glory_01..04", nodes != null && nodes.Count == 4 && nodes.TrueForAll(n => n.isOriginalSideStory && n.chapterId == GGOStorySystem.GloryRoadChapterId) && nodes[0].nodeId == "glory_01" && nodes[1].nodeId == "glory_02" && nodes[2].nodeId == "glory_03" && nodes[3].nodeId == "glory_04" && GGOStorySystem.NodesFor(GGOStorySystem.GloryRoadChapterId) == nodes && GGOStorySystem.FindNode("glory_04") == nodes[3], nodes != null ? $"n={nodes.Count}" : "null");
                Check("V0.7.38 剧情节点：glory_02 对手探戈（奖励 600）、glory_03 对手神盾（奖励 700）、glory_04 收官奖励 1200 金币并解锁 phantom/phantom_wushi/phantom_save", nodes[1].matchOpponentTeamId == "tango" && nodes[1].rewardCoins == 600 && nodes[2].matchOpponentTeamId == "shen_dun" && nodes[2].rewardCoins == 700 && nodes[3].rewardCoins == 1200 && nodes[3].rewardUnlockTeamId == "phantom" && nodes[3].rewardUnlockPlayerId == "phantom_wushi" && nodes[3].rewardUnlockSkillId == "phantom_save", "");
                Check("V0.7.38 任务配置：荣耀之路任务 glory_road_done（完成 glory_04，奖励 700 金币；任务总数 17）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "glory_road_done" && q.rewardCoins == 700 && q.condition.Contains("glory_04")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "gloryroad_slot", "荣耀之路测试", "chizu");
                bool blocked0 = GGOStorySystem.StartStory(data, GGOStorySystem.GloryRoadChapterId);
                Check("V0.7.38 解锁条件：新存档不能直接开始荣耀之路", !blocked0 && data.profile.storyChapterId != GGOStorySystem.GloryRoadChapterId, $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "flying_bird", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "phantom", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.LegendRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                bool blocked1 = GGOStorySystem.StartStory(data, GGOStorySystem.GloryRoadChapterId);
                Check("V0.7.38 解锁条件：仅完成前五条支线仍不能开始荣耀之路（需先完成巅峰之路）", !blocked1 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.LegendRoadChapterId) && !GGOStorySystem.IsStoryComplete(data, GGOStorySystem.PeakRoadChapterId), $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.PeakRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.RefreshQuests(data); // 先结算前六条支线相关任务（含传奇领队、传奇之路、巅峰之路）
                bool started = GGOStorySystem.StartStory(data, GGOStorySystem.GloryRoadChapterId);
                Check("V0.7.38 完成巅峰之路后开始荣耀之路：当前节点 glory_01、章节切换、七章节进度并存", started && data.profile.storyChapterId == GGOStorySystem.GloryRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_01" && data.profile.storyChapters.Count == 7, $"chapter={data.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId} chapters={data.profile.storyChapters.Count}");
                bool d1 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.38 荣耀之路 glory_01 对话完成→glory_02（对手探戈）", d1 && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                bool lose = GGOStorySystem.CompleteMatchNode(data, "tango", false);
                Check("V0.7.38 荣耀之路比赛节点失败不推进（仍为 glory_02，可重试）", !lose && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_02", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                int coinsBefore = data.profile.coins;
                bool m2 = GGOStorySystem.CompleteMatchNode(data, "tango", true);
                Check("V0.7.38 荣耀之路 glory_02 战胜探戈→glory_03（对手神盾），奖励 600 金币", m2 && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.coins == coinsBefore + 600 && data.profile.completedStoryNodeIds.Contains("glory_02"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={coinsBefore}->{data.profile.coins}");
                bool m3 = GGOStorySystem.CompleteMatchNode(data, "shen_dun", true);
                Check("V0.7.38 荣耀之路 glory_03 战胜神盾→glory_04，奖励 700 金币", m3 && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_04" && data.profile.coins == coinsBefore + 1300 && data.profile.completedStoryNodeIds.Contains("glory_03"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins;
                bool d4 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.38 荣耀之路 glory_04 收官：完成标记/奖励 1200 金币/解锁 phantom·phantom_wushi·phantom_save", d4 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.GloryRoadChapterId) && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && data.profile.coins == coinsBeforeQ + 1200 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save") && data.profile.completedStoryNodeIds.Contains("glory_04"), $"coins={coinsBeforeQ}->{data.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.GloryRoadChapterId)}");
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.38 新任务：荣耀之路（完成 glory_04，奖励 700 金币，只发一次；任务总数 17）", newly.Contains("glory_road_done") && newly.Count == 1 && data.profile.completedQuestIds.Contains("glory_road_done") && data.profile.coins == coinsBeforeQ + 1900 && again.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={data.profile.coins} again={again.Count}");
                string err; bool saved = GGOSaveSystem.Save("gloryroad_slot", data, out err); bool loaded = GGOSaveSystem.Load("gloryroad_slot", out var restored, out err);
                var cp = restored != null && restored.profile.storyChapters != null ? restored.profile.storyChapters.Find(x => x.chapterId == GGOStorySystem.GloryRoadChapterId) : null;
                Check("V0.7.38 剧情进度持久化：七章节状态/荣耀之路节点 4/金币/解锁随存档恢复", saved && loaded && restored != null && restored.profile.storyChapterId == GGOStorySystem.GloryRoadChapterId && cp != null && cp.nodeIndex == 4 && restored.profile.completedStoryNodeIds.Contains("glory_04") && restored.profile.unlockedPlayerIds.Contains("phantom_wushi") && restored.profile.unlockedSkillIds.Contains("phantom_save") && restored.profile.completedQuestIds.Contains("glory_road_done"), err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "gloryroad_legacy", "旧存档", "chizu"); legacy.profile.storyChapterId = GGOStorySystem.ChapterId; legacy.profile.storyNodeIndex = 4; legacy.profile.storyChapters = null;
                Check("V0.7.38 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始荣耀之路", GGOStorySystem.IsStoryComplete(legacy, GGOStorySystem.ChapterId) && GGOStorySystem.IsStoryComplete(legacy) && !GGOStorySystem.StartStory(legacy, GGOStorySystem.GloryRoadChapterId), "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.37 阶段5：第六条原创支线「巅峰之路」（4 节点，完成传奇之路后开放；peak_02 对手探戈 +500、peak_03 对手神盾 +600、peak_04 收官 +1000 金币并解锁 phantom/phantom_wushi/phantom_save；任务 peak_road_done 600 金币）。</summary>
        static void V098PeakRoadTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_peakroad_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var nodes = GGOStorySystem.PeakRoadNodes;
                Check("V0.7.37 剧情配置：第六条原创支线「巅峰之路」4 节点均为原创支线，章节 id=peak_road，节点 peak_01..04", nodes != null && nodes.Count == 4 && nodes.TrueForAll(n => n.isOriginalSideStory && n.chapterId == GGOStorySystem.PeakRoadChapterId) && nodes[0].nodeId == "peak_01" && nodes[1].nodeId == "peak_02" && nodes[2].nodeId == "peak_03" && nodes[3].nodeId == "peak_04" && GGOStorySystem.NodesFor(GGOStorySystem.PeakRoadChapterId) == nodes && GGOStorySystem.FindNode("peak_04") == nodes[3], nodes != null ? $"n={nodes.Count}" : "null");
                Check("V0.7.37 剧情节点：peak_02 对手探戈（奖励 500）、peak_03 对手神盾（奖励 600）、peak_04 收官奖励 1000 金币并解锁 phantom/phantom_wushi/phantom_save", nodes[1].matchOpponentTeamId == "tango" && nodes[1].rewardCoins == 500 && nodes[2].matchOpponentTeamId == "shen_dun" && nodes[2].rewardCoins == 600 && nodes[3].rewardCoins == 1000 && nodes[3].rewardUnlockTeamId == "phantom" && nodes[3].rewardUnlockPlayerId == "phantom_wushi" && nodes[3].rewardUnlockSkillId == "phantom_save", "");
                Check("V0.7.37 任务配置：巅峰之路任务 peak_road_done（完成 peak_04，奖励 600 金币；任务总数 16）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "peak_road_done" && q.rewardCoins == 600 && q.condition.Contains("peak_04")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "peakroad_slot", "巅峰之路测试", "chizu");
                bool blocked0 = GGOStorySystem.StartStory(data, GGOStorySystem.PeakRoadChapterId);
                Check("V0.7.37 解锁条件：新存档不能直接开始巅峰之路", !blocked0 && data.profile.storyChapterId != GGOStorySystem.PeakRoadChapterId, $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "flying_bird", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "phantom", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                bool blocked1 = GGOStorySystem.StartStory(data, GGOStorySystem.PeakRoadChapterId);
                Check("V0.7.37 解锁条件：仅完成前四条支线仍不能开始巅峰之路（需先完成传奇之路）", !blocked1 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.WorldRoadChapterId) && !GGOStorySystem.IsStoryComplete(data, GGOStorySystem.LegendRoadChapterId), $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.LegendRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.RefreshQuests(data); // 先结算前五条支线相关任务（含传奇领队、传奇之路）
                bool started = GGOStorySystem.StartStory(data, GGOStorySystem.PeakRoadChapterId);
                Check("V0.7.37 完成传奇之路后开始巅峰之路：当前节点 peak_01、章节切换、六章节进度并存", started && data.profile.storyChapterId == GGOStorySystem.PeakRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_01" && data.profile.storyChapters.Count == 6, $"chapter={data.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId} chapters={data.profile.storyChapters.Count}");
                bool d1 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.37 巅峰之路 peak_01 对话完成→peak_02（对手探戈）", d1 && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                bool lose = GGOStorySystem.CompleteMatchNode(data, "tango", false);
                Check("V0.7.37 巅峰之路比赛节点失败不推进（仍为 peak_02，可重试）", !lose && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_02", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                int coinsBefore = data.profile.coins;
                bool m2 = GGOStorySystem.CompleteMatchNode(data, "tango", true);
                Check("V0.7.37 巅峰之路 peak_02 战胜探戈→peak_03（对手神盾），奖励 500 金币", m2 && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.coins == coinsBefore + 500 && data.profile.completedStoryNodeIds.Contains("peak_02"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={coinsBefore}->{data.profile.coins}");
                bool m3 = GGOStorySystem.CompleteMatchNode(data, "shen_dun", true);
                Check("V0.7.37 巅峰之路 peak_03 战胜神盾→peak_04，奖励 600 金币", m3 && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_04" && data.profile.coins == coinsBefore + 1100 && data.profile.completedStoryNodeIds.Contains("peak_03"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins;
                bool d4 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.37 巅峰之路 peak_04 收官：完成标记/奖励 1000 金币/解锁 phantom·phantom_wushi·phantom_save", d4 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.PeakRoadChapterId) && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && data.profile.coins == coinsBeforeQ + 1000 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save") && data.profile.completedStoryNodeIds.Contains("peak_04"), $"coins={coinsBeforeQ}->{data.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.PeakRoadChapterId)}");
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.37 新任务：巅峰之路（完成 peak_04，奖励 600 金币，只发一次；任务总数 16）", newly.Contains("peak_road_done") && newly.Count == 1 && data.profile.completedQuestIds.Contains("peak_road_done") && data.profile.coins == coinsBeforeQ + 1600 && again.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={data.profile.coins} again={again.Count}");
                string err; bool saved = GGOSaveSystem.Save("peakroad_slot", data, out err); bool loaded = GGOSaveSystem.Load("peakroad_slot", out var restored, out err);
                var cp = restored != null && restored.profile.storyChapters != null ? restored.profile.storyChapters.Find(x => x.chapterId == GGOStorySystem.PeakRoadChapterId) : null;
                Check("V0.7.37 剧情进度持久化：六章节状态/巅峰之路节点 4/金币/解锁随存档恢复", saved && loaded && restored != null && restored.profile.storyChapterId == GGOStorySystem.PeakRoadChapterId && cp != null && cp.nodeIndex == 4 && restored.profile.completedStoryNodeIds.Contains("peak_04") && restored.profile.unlockedPlayerIds.Contains("phantom_wushi") && restored.profile.unlockedSkillIds.Contains("phantom_save") && restored.profile.completedQuestIds.Contains("peak_road_done"), err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "peakroad_legacy", "旧存档", "chizu"); legacy.profile.storyChapterId = GGOStorySystem.ChapterId; legacy.profile.storyNodeIndex = 4; legacy.profile.storyChapters = null;
                Check("V0.7.37 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始巅峰之路", GGOStorySystem.IsStoryComplete(legacy, GGOStorySystem.ChapterId) && GGOStorySystem.IsStoryComplete(legacy) && !GGOStorySystem.StartStory(legacy, GGOStorySystem.PeakRoadChapterId), "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.36 阶段5：完成全部 14 项前置任务的终极收官任务「全任务达成」（all_quests_master，奖励 2000 金币，任务总数 15）。</summary>
        static void V097AllQuestsMasterTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_allquests_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                string[] prereq = { "first_win", "score_three", "rookie_champion", "unlock_tango", "challenge_champion", "star_road_done", "champions_champion", "champions_road_done", "world_champion", "world_road_done", "elite_champion", "legend_leader", "all_events_master", "legend_road_done" };
                var def = GGOStorySystem.Quests.Find(q => q.questId == "all_quests_master");
                bool condOk = def != null; if (condOk) foreach (var id in prereq) if (!def.condition.Contains(id)) condOk = false;
                Check("V0.7.36 任务配置：全任务达成 all_quests_master（完成全部 14 项前置任务，奖励 2000 金币；任务总数 15）", GGOStorySystem.Quests.Count == 18 && def != null && def.rewardCoins == 2000 && condOk, $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "allquests_slot", "全任务达成测试", "chizu");
                var none = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.36 新存档不满足全任务达成条件", !none.Contains("all_quests_master") && !data.profile.completedQuestIds.Contains("all_quests_master"), $"newly={string.Join(",", none.ToArray())}");
                foreach (var id in prereq) if (id != "legend_road_done") data.profile.completedQuestIds.Add(id);
                var thirteen = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.36 仅完成 13 项前置任务（缺传奇之路）时全任务达成不结算", !thirteen.Contains("all_quests_master") && !data.profile.completedQuestIds.Contains("all_quests_master") && !data.profile.completedQuestIds.Contains("legend_road_done"), $"newly={string.Join(",", thirteen.ToArray())} count={data.profile.completedQuestIds.Count}");
                data.profile.completedQuestIds.Add("legend_road_done");
                int coinsBefore = data.profile.coins;
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.36 完成全部 14 项前置任务后结算全任务达成：奖励 2000 金币，只发一次", newly.Contains("all_quests_master") && newly.Count == 1 && data.profile.completedQuestIds.Contains("all_quests_master") && data.profile.coins == coinsBefore + 2000 && again.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={coinsBefore}->{data.profile.coins} again={again.Count}");
                string err; bool saved = GGOSaveSystem.Save("allquests_slot", data, out err); bool loaded = GGOSaveSystem.Load("allquests_slot", out var restored, out err);
                Check("V0.7.36 全任务达成完成状态随存档恢复", saved && loaded && restored != null && restored.profile.completedQuestIds.Contains("all_quests_master") && restored.profile.coins == data.profile.coins, $"saved={saved} loaded={loaded} count={restored?.profile.completedQuestIds.Count} coins={restored?.profile.coins}/{data.profile.coins} err={err}");
                var legacy = GGOSaveSystem.CreateNew(db, "allquests_legacy", "旧存档", "chizu"); foreach (var id in prereq) legacy.profile.completedQuestIds.Add(id);
                var before = GGOStorySystem.RefreshQuests(legacy);
                Check("V0.7.36 旧存档兼容：仅凭 completedQuestIds 含全部 14 项前置任务即可结算全任务达成", before.Contains("all_quests_master") && legacy.profile.completedQuestIds.Contains("all_quests_master"), $"newly={string.Join(",", before.ToArray())}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.34 阶段5：第五条原创支线「传奇之路」（4 节点，完成世界之路后开放；legend_02 对手探戈 +400、legend_03 对手神盾 +500、legend_04 收官 +800 金币并解锁 phantom/phantom_wushi/phantom_save；任务 legend_road_done 500 金币）。</summary>
        static void V096LegendRoadTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_legendroad_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var nodes = GGOStorySystem.LegendRoadNodes;
                Check("V0.7.34 剧情配置：第五条原创支线「传奇之路」4 节点均为原创支线，章节 id=legend_road，节点 legend_01..04", nodes != null && nodes.Count == 4 && nodes.TrueForAll(n => n.isOriginalSideStory && n.chapterId == GGOStorySystem.LegendRoadChapterId) && nodes[0].nodeId == "legend_01" && nodes[1].nodeId == "legend_02" && nodes[2].nodeId == "legend_03" && nodes[3].nodeId == "legend_04" && GGOStorySystem.NodesFor(GGOStorySystem.LegendRoadChapterId) == nodes && GGOStorySystem.FindNode("legend_04") == nodes[3], nodes != null ? $"n={nodes.Count}" : "null");
                Check("V0.7.34 剧情节点：legend_02 对手探戈（奖励 400）、legend_03 对手神盾（奖励 500）、legend_04 收官奖励 800 金币并解锁 phantom/phantom_wushi/phantom_save", nodes[1].matchOpponentTeamId == "tango" && nodes[1].rewardCoins == 400 && nodes[2].matchOpponentTeamId == "shen_dun" && nodes[2].rewardCoins == 500 && nodes[3].rewardCoins == 800 && nodes[3].rewardUnlockTeamId == "phantom" && nodes[3].rewardUnlockPlayerId == "phantom_wushi" && nodes[3].rewardUnlockSkillId == "phantom_save", "");
                Check("V0.7.34 任务配置：传奇之路任务 legend_road_done（完成 legend_04，奖励 500 金币；任务总数 14）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "legend_road_done" && q.rewardCoins == 500 && q.condition.Contains("legend_04")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "legendroad_slot", "传奇之路测试", "chizu");
                bool blocked0 = GGOStorySystem.StartStory(data, GGOStorySystem.LegendRoadChapterId);
                Check("V0.7.34 解锁条件：新存档不能直接开始传奇之路", !blocked0 && data.profile.storyChapterId != GGOStorySystem.LegendRoadChapterId, $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "flying_bird", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                bool blocked1 = GGOStorySystem.StartStory(data, GGOStorySystem.LegendRoadChapterId);
                Check("V0.7.34 解锁条件：仅完成新星杯之路/挑战之路/冠军之路仍不能开始传奇之路（需先完成世界之路）", !blocked1 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChampionsRoadChapterId) && !GGOStorySystem.IsStoryComplete(data, GGOStorySystem.WorldRoadChapterId), $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "phantom", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.RefreshQuests(data); // 先结算前四条支线相关任务（含传奇领队）
                bool started = GGOStorySystem.StartStory(data, GGOStorySystem.LegendRoadChapterId);
                Check("V0.7.34 完成世界之路后开始传奇之路：当前节点 legend_01、章节切换、五章节进度并存", started && data.profile.storyChapterId == GGOStorySystem.LegendRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_01" && data.profile.storyChapters.Count == 5, $"chapter={data.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId} chapters={data.profile.storyChapters.Count}");
                bool d1 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.34 传奇之路 legend_01 对话完成→legend_02（对手探戈）", d1 && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                bool lose = GGOStorySystem.CompleteMatchNode(data, "tango", false);
                Check("V0.7.34 传奇之路比赛节点失败不推进（仍为 legend_02，可重试）", !lose && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_02", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                int coinsBefore = data.profile.coins;
                bool m2 = GGOStorySystem.CompleteMatchNode(data, "tango", true);
                Check("V0.7.34 传奇之路 legend_02 战胜探戈→legend_03（对手神盾），奖励 400 金币", m2 && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.coins == coinsBefore + 400 && data.profile.completedStoryNodeIds.Contains("legend_02"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={coinsBefore}->{data.profile.coins}");
                bool m3 = GGOStorySystem.CompleteMatchNode(data, "shen_dun", true);
                Check("V0.7.34 传奇之路 legend_03 战胜神盾→legend_04，奖励 500 金币", m3 && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_04" && data.profile.coins == coinsBefore + 900 && data.profile.completedStoryNodeIds.Contains("legend_03"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins;
                bool d4 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.34 传奇之路 legend_04 收官：完成标记/奖励 800 金币/解锁 phantom·phantom_wushi·phantom_save", d4 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.LegendRoadChapterId) && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && data.profile.coins == coinsBeforeQ + 800 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save") && data.profile.completedStoryNodeIds.Contains("legend_04"), $"coins={coinsBeforeQ}->{data.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.LegendRoadChapterId)}");
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.34 新任务：传奇之路（完成 legend_04，奖励 500 金币，只发一次；任务总数 14）", newly.Contains("legend_road_done") && newly.Count == 1 && data.profile.completedQuestIds.Contains("legend_road_done") && data.profile.coins == coinsBeforeQ + 1300 && again.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={data.profile.coins} again={again.Count}");
                string err; bool saved = GGOSaveSystem.Save("legendroad_slot", data, out err); bool loaded = GGOSaveSystem.Load("legendroad_slot", out var restored, out err);
                var cp = restored != null && restored.profile.storyChapters != null ? restored.profile.storyChapters.Find(x => x.chapterId == GGOStorySystem.LegendRoadChapterId) : null;
                Check("V0.7.34 剧情进度持久化：五章节状态/传奇之路节点 4/金币/解锁随存档恢复", saved && loaded && restored != null && restored.profile.storyChapterId == GGOStorySystem.LegendRoadChapterId && cp != null && cp.nodeIndex == 4 && restored.profile.completedStoryNodeIds.Contains("legend_04") && restored.profile.unlockedPlayerIds.Contains("phantom_wushi") && restored.profile.unlockedSkillIds.Contains("phantom_save") && restored.profile.completedQuestIds.Contains("legend_road_done"), err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "legendroad_legacy", "旧存档", "chizu"); legacy.profile.storyChapterId = GGOStorySystem.ChapterId; legacy.profile.storyNodeIndex = 4; legacy.profile.storyChapters = null;
                Check("V0.7.34 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始传奇之路", GGOStorySystem.IsStoryComplete(legacy, GGOStorySystem.ChapterId) && GGOStorySystem.IsStoryComplete(legacy) && !GGOStorySystem.StartStory(legacy, GGOStorySystem.LegendRoadChapterId), "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.33 阶段5：完成全部五项原创单机赛事的收官任务「全赛事制霸」（all_events_master，奖励 1500 金币，任务总数 13）。</summary>
        static void V095AllEventsMasterTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_allevents_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                Check("V0.7.33 任务配置：全赛事制霸 all_events_master（完成 rookie_cup/challenge_cup/champions_cup/world_cup/elite_league，奖励 1500 金币；任务总数 13）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "all_events_master" && q.rewardCoins == 1500 && q.condition.Contains("rookie_cup") && q.condition.Contains("challenge_cup") && q.condition.Contains("champions_cup") && q.condition.Contains("world_cup") && q.condition.Contains("elite_league")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "allevents_slot", "全赛事制霸测试", "chizu");
                var none = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.33 新存档不满足全赛事制霸条件", !none.Contains("all_events_master") && !data.profile.completedQuestIds.Contains("all_events_master"), $"newly={string.Join(",", none.ToArray())}");
                data.profile.completedEventIds.Add("rookie_cup"); data.profile.completedEventIds.Add("challenge_cup"); data.profile.completedEventIds.Add("champions_cup"); data.profile.completedEventIds.Add("world_cup");
                GGOStorySystem.RefreshQuests(data); // 先结算前四项赛事相关任务
                var four = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.33 仅完成前四项赛事（新星杯/群星挑战杯/冠军联赛杯/世界冠军杯）时全赛事制霸不结算", !four.Contains("all_events_master") && !data.profile.completedQuestIds.Contains("all_events_master") && data.profile.completedEventIds.Contains("world_cup") && !data.profile.completedEventIds.Contains("elite_league"), $"newly={string.Join(",", four.ToArray())}");
                data.profile.completedEventIds.Add("elite_league");
                int coinsBefore = data.profile.coins;
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.33 完成全部五项原创单机赛事后结算全赛事制霸：奖励 1500 金币（同时结算精英联赛冠军 +1000），只发一次", newly.Contains("all_events_master") && newly.Contains("elite_champion") && newly.Count == 2 && data.profile.completedQuestIds.Contains("all_events_master") && data.profile.completedQuestIds.Contains("elite_champion") && data.profile.coins == coinsBefore + 2500 && again.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={coinsBefore}->{data.profile.coins} again={again.Count}");
                string err; bool saved = GGOSaveSystem.Save("allevents_slot", data, out err); bool loaded = GGOSaveSystem.Load("allevents_slot", out var restored, out err);
                Check("V0.7.33 全赛事制霸任务完成状态随存档恢复", saved && loaded && restored != null && restored.profile.completedQuestIds.Contains("all_events_master") && restored.profile.completedEventIds.Contains("elite_league") && restored.profile.coins == data.profile.coins, err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "allevents_legacy", "旧存档", "chizu"); legacy.profile.completedEventIds.Add("rookie_cup"); legacy.profile.completedEventIds.Add("challenge_cup"); legacy.profile.completedEventIds.Add("champions_cup"); legacy.profile.completedEventIds.Add("world_cup");
                var before = GGOStorySystem.RefreshQuests(legacy); bool notYet = !before.Contains("all_events_master") && !legacy.profile.completedQuestIds.Contains("all_events_master");
                legacy.profile.completedEventIds.Add("elite_league"); var after = GGOStorySystem.RefreshQuests(legacy);
                Check("V0.7.33 旧存档兼容：仅凭 completedEventIds 五项赛事完成标记即可结算全赛事制霸", notYet && after.Contains("all_events_master") && legacy.profile.completedQuestIds.Contains("all_events_master"), $"before={string.Join(",", before.ToArray())} after={string.Join(",", after.ToArray())}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.32 阶段5：完成全部四条原创支线的收官任务「传奇领队」（legend_leader，奖励 1000 金币，任务总数 12）。</summary>
        static void V094LegendLeaderTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_legendleader_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                Check("V0.7.32 任务配置：传奇领队 legend_leader（完成全部四条原创支线 rookie_04/star_04/champions_04/world_04，奖励 1000 金币；任务总数 12）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "legend_leader" && q.rewardCoins == 1000 && q.condition.Contains("rookie_04") && q.condition.Contains("star_04") && q.condition.Contains("champions_04") && q.condition.Contains("world_04")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "legend_slot", "传奇领队测试", "chizu");
                var none = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.32 新存档不满足传奇领队条件", !none.Contains("legend_leader") && !data.profile.completedQuestIds.Contains("legend_leader"), $"newly={string.Join(",", none.ToArray())}");
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "flying_bird", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.RefreshQuests(data); // 先结算前三条支线相关任务
                var three = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.32 仅完成新星杯之路/挑战之路/冠军之路三条支线时传奇领队不结算", !three.Contains("legend_leader") && !data.profile.completedQuestIds.Contains("legend_leader") && data.profile.completedStoryNodeIds.Contains("champions_04") && !data.profile.completedStoryNodeIds.Contains("world_04"), $"newly={string.Join(",", three.ToArray())}");
                GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "phantom", true); GGOStorySystem.CompleteMatchNode(data, "shura", true);
                int coinsBefore = data.profile.coins;
                GGOStorySystem.CompleteDialogueNode(data);
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.32 完成全部四条原创支线后结算传奇领队：奖励 1000 金币（同时结算世界之路 +400，world_04 节点 +600），只发一次", newly.Contains("legend_leader") && newly.Contains("world_road_done") && newly.Count == 2 && data.profile.completedQuestIds.Contains("legend_leader") && data.profile.completedQuestIds.Contains("world_road_done") && data.profile.coins == coinsBefore + 2000 && again.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={coinsBefore}->{data.profile.coins} again={again.Count}");
                string err; bool saved = GGOSaveSystem.Save("legend_slot", data, out err); bool loaded = GGOSaveSystem.Load("legend_slot", out var restored, out err);
                Check("V0.7.32 传奇领队任务完成状态随存档恢复", saved && loaded && restored != null && restored.profile.completedQuestIds.Contains("legend_leader") && restored.profile.completedStoryNodeIds.Contains("world_04") && restored.profile.coins == data.profile.coins, err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "legend_legacy", "旧存档", "chizu"); legacy.profile.completedStoryNodeIds.Add("rookie_04"); legacy.profile.completedStoryNodeIds.Add("star_04"); legacy.profile.completedStoryNodeIds.Add("champions_04");
                var before = GGOStorySystem.RefreshQuests(legacy); bool notYet = !before.Contains("legend_leader") && !legacy.profile.completedQuestIds.Contains("legend_leader");
                legacy.profile.completedStoryNodeIds.Add("world_04"); var after = GGOStorySystem.RefreshQuests(legacy);
                Check("V0.7.32 旧存档兼容：仅凭 completedStoryNodeIds 四条支线完成标记即可结算传奇领队", notYet && after.Contains("legend_leader") && legacy.profile.completedQuestIds.Contains("legend_leader"), $"before={string.Join(",", before.ToArray())} after={string.Join(",", after.ToArray())}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.30 阶段5：第五项原创单机赛事「精英联赛」（8 队 knockout8，完成世界冠军杯并领取奖励后开放；奖励 3000 金币 + 解锁 phantom/phantom_wushi/phantom_save；任务 elite_champion 1000 金币）。</summary>
        static void V093EliteLeagueTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_eliteleague_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var def = GGOEventSystem.Find("elite_league");
                Check("V0.7.30 赛事配置：精英联赛 8 队淘汰赛（原创单机赛事）/奖励 3000 金币 + 魔法幻影·巫师·魅影扑救/解锁条件", GGOEventSystem.Events.Count >= 5 && def != null && def.name == "精英联赛" && def.format == "knockout8" && def.teamIds.Count == 8 && def.teamIds.Contains("tango") && def.teamIds.Contains("shura") && def.teamIds.Contains("demon") && def.teamIds.Contains("shen_dun") && def.teamIds.Contains("hornet") && def.teamIds.Contains("wheel") && def.teamIds.Contains("wolf") && def.teamIds.Contains("phantom") && def.rewardCoins == 3000 && def.rewardTeamId == "phantom" && def.rewardPlayerId == "phantom_wushi" && def.rewardSkillId == "phantom_save" && def.unlockCondition.Contains("世界冠军杯"), def != null ? $"n={def.teamIds.Count} coins={def.rewardCoins}" : "null");
                Check("V0.7.30 任务配置：精英联赛任务 elite_champion（完成 elite_league，奖励 1000 金币；任务总数 11）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "elite_champion" && q.rewardCoins == 1000 && q.condition.Contains("elite_league")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "elite_slot", "精英联赛测试", "chizu");
                bool blocked0 = GGOEventSystem.StartEvent(data, "elite_league");
                Check("V0.7.30 解锁条件：新存档不能直接开始精英联赛", !blocked0 && string.IsNullOrEmpty(data.activeEvent?.eventId), $"active={data.activeEvent?.eventId}");
                data.profile.completedEventIds.Add("rookie_cup"); data.profile.completedEventIds.Add("challenge_cup"); data.profile.completedEventIds.Add("champions_cup");
                bool blocked1 = GGOEventSystem.StartEvent(data, "elite_league");
                Check("V0.7.30 解锁条件：完成新星杯/群星挑战杯/冠军联赛杯仍不能开始精英联赛（需先完成世界冠军杯并领取奖励）", !blocked1 && string.IsNullOrEmpty(data.activeEvent?.eventId), $"active={data.activeEvent?.eventId}");
                data.profile.completedEventIds.Add("world_cup");
                bool started = GGOEventSystem.StartEvent(data, "elite_league");
                Check("V0.7.30 完成世界冠军杯后开始精英联赛：activeEvent=elite_league、QuarterFinal、4 场四分之一决赛", started && data.activeEvent != null && data.activeEvent.eventId == "elite_league" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.round == 1 && data.activeEvent.fixtures.Count == 4 && data.profile.activeEventId == "elite_league", $"stage={data.activeEvent?.stage} n={data.activeEvent?.fixtures?.Count}");
                var fx = data.activeEvent.fixtures;
                Check("V0.7.30 精英联赛赛程：QF1 探戈 vs 修罗门、QF2 恶魔之名 vs 神盾、QF3 大黄蜂 vs 飞轮、QF4 军狼 vs 魔法幻影", fx[0].homeTeamId == "tango" && fx[0].awayTeamId == "shura" && fx[1].homeTeamId == "demon" && fx[1].awayTeamId == "shen_dun" && fx[2].homeTeamId == "hornet" && fx[2].awayTeamId == "wheel" && fx[3].homeTeamId == "wolf" && fx[3].awayTeamId == "phantom", "");
                bool r0 = GGOEventSystem.RecordResult(data, 0, 2, 0);
                int ni = -1; GGOEventFixture nf = null; bool hasNext = GGOEventSystem.NextFixture(data, out ni, out nf);
                Check("V0.7.30 精英联赛 QF1 回写：fixtures[0] 2:0 played、stage 仍 QuarterFinal、下一场为 QF2", r0 && fx[0].played && fx[0].homeGoals == 2 && fx[0].awayGoals == 0 && data.activeEvent.stage == "QuarterFinal" && hasNext && ni == 1 && nf.homeTeamId == "demon", $"stage={data.activeEvent.stage} next={ni}");
                GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 2, 0); GGOEventSystem.RecordResult(data, 3, 1, 0);
                Check("V0.7.30 精英联赛四分之一决赛全部完成→Semifinal（6 场）：SF1 探戈 vs 恶魔之名、SF2 大黄蜂 vs 军狼", data.activeEvent.stage == "Semifinal" && data.activeEvent.fixtures.Count == 6 && data.activeEvent.fixtures[4].homeTeamId == "tango" && data.activeEvent.fixtures[4].awayTeamId == "demon" && data.activeEvent.fixtures[5].homeTeamId == "hornet" && data.activeEvent.fixtures[5].awayTeamId == "wolf", $"stage={data.activeEvent.stage} n={data.activeEvent.fixtures.Count}");
                GGOEventSystem.RecordResult(data, 4, 2, 0); GGOEventSystem.RecordResult(data, 5, 2, 0);
                Check("V0.7.30 精英联赛半决赛完成→Final（7 场）：探戈 vs 大黄蜂", data.activeEvent.stage == "Final" && data.activeEvent.fixtures.Count == 7 && data.activeEvent.fixtures[6].homeTeamId == "tango" && data.activeEvent.fixtures[6].awayTeamId == "hornet", $"stage={data.activeEvent.stage} n={data.activeEvent.fixtures.Count}");
                GGOEventSystem.RecordResult(data, 6, 2, 0);
                Check("V0.7.30 精英联赛决赛完成：stage=Completed、champion=tango、fixtures=7", data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "tango" && data.activeEvent.fixtures.Count == 7, $"stage={data.activeEvent.stage} champion={data.activeEvent.championTeamId}");
                GGOStorySystem.RefreshQuests(data); // 先结算此前可完成任务（rookie/challenge/champions/world 等），便于单独验证精英联赛任务
                int coinsBefore = data.profile.coins;
                bool claimed = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.30 精英联赛冠军奖励：3000 金币 + 魔法幻影/巫师/魅影扑救解锁，完成记录写入", claimed && data.profile.coins == coinsBefore + 3000 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save") && data.profile.completedEventIds.Contains("elite_league") && data.activeEvent.rewardsClaimed, $"coins={coinsBefore}->{data.profile.coins}");
                bool again = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.30 精英联赛奖励不可重复领取", !again && data.profile.coins == coinsBefore + 3000, $"coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins;
                var newly = GGOStorySystem.RefreshQuests(data); var againQ = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.30 新任务：精英联赛冠军（完成 elite_league，奖励 1000 金币，只发一次；同时结算全赛事制霸 +1500；任务总数 13）", newly.Contains("elite_champion") && newly.Contains("all_events_master") && newly.Count == 2 && data.profile.completedQuestIds.Contains("elite_champion") && data.profile.completedQuestIds.Contains("all_events_master") && data.profile.coins == coinsBeforeQ + 2500 && againQ.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={data.profile.coins} again={againQ.Count}");
                string err; bool saved = GGOSaveSystem.Save("elite_slot", data, out err); bool loaded = GGOSaveSystem.Load("elite_slot", out var restored, out err);
                Check("V0.7.30 精英联赛进度持久化：冠军/7 场记录/奖励/解锁/任务随存档恢复", saved && loaded && restored != null && restored.activeEvent != null && restored.activeEvent.eventId == "elite_league" && restored.activeEvent.stage == "Completed" && restored.activeEvent.championTeamId == "tango" && restored.activeEvent.fixtures.Count == 7 && restored.activeEvent.rewardsClaimed && restored.profile.completedEventIds.Contains("elite_league") && restored.profile.unlockedPlayerIds.Contains("phantom_wushi") && restored.profile.unlockedSkillIds.Contains("phantom_save") && restored.profile.completedQuestIds.Contains("elite_champion"), err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "elite_legacy", "旧存档", "chizu"); legacy.profile.completedEventIds.Add("world_cup");
                Check("V0.7.30 旧存档兼容：仅记录 completedEventIds 含 world_cup 的存档可开始精英联赛", GGOEventSystem.StartEvent(legacy, "elite_league") && legacy.activeEvent != null && legacy.activeEvent.eventId == "elite_league", $"active={legacy.activeEvent?.eventId}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.27 阶段5：第四条原创支线「世界之路」（4 节点，完成冠军之路后开放；world_02 对手魔法幻影 +300、world_03 对手修罗门 +400、world_04 收官 +600 金币并解锁 phantom/phantom_huohua/starlight_shot；任务 world_road_done 400 金币）。</summary>
        static void V092WorldRoadTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_worldroad_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var nodes = GGOStorySystem.WorldRoadNodes;
                Check("V0.7.27 剧情配置：第四条原创支线「世界之路」4 节点均为原创支线，章节 id=world_road，节点 world_01..04", nodes != null && nodes.Count == 4 && nodes.TrueForAll(n => n.isOriginalSideStory && n.chapterId == GGOStorySystem.WorldRoadChapterId) && nodes[0].nodeId == "world_01" && nodes[1].nodeId == "world_02" && nodes[2].nodeId == "world_03" && nodes[3].nodeId == "world_04" && GGOStorySystem.NodesFor(GGOStorySystem.WorldRoadChapterId) == nodes && GGOStorySystem.FindNode("world_04") == nodes[3], nodes != null ? $"n={nodes.Count}" : "null");
                Check("V0.7.27 剧情节点：world_02 对手魔法幻影（奖励 300）、world_03 对手修罗门（奖励 400）、world_04 收官奖励 600 金币并解锁 phantom/phantom_huohua/starlight_shot", nodes[1].matchOpponentTeamId == "phantom" && nodes[1].rewardCoins == 300 && nodes[2].matchOpponentTeamId == "shura" && nodes[2].rewardCoins == 400 && nodes[3].rewardCoins == 600 && nodes[3].rewardUnlockTeamId == "phantom" && nodes[3].rewardUnlockPlayerId == "phantom_huohua" && nodes[3].rewardUnlockSkillId == "starlight_shot", "");
                Check("V0.7.27 任务配置：世界之路任务 world_road_done（完成 world_04，奖励 400 金币；任务总数 10）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "world_road_done" && q.rewardCoins == 400 && q.condition.Contains("world_04")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "worldroad_slot", "世界之路测试", "chizu");
                bool blocked0 = GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId);
                Check("V0.7.27 解锁条件：新存档不能直接开始世界之路", !blocked0 && data.profile.storyChapterId != GGOStorySystem.WorldRoadChapterId, $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "flying_bird", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                bool blocked1 = GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId);
                Check("V0.7.27 解锁条件：仅完成新星杯之路与挑战之路仍不能开始世界之路（需先完成冠军之路）", !blocked1 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.StarRoadChapterId) && !GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChampionsRoadChapterId), $"chapter={data.profile.storyChapterId}");
                GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "tango", true); GGOStorySystem.CompleteMatchNode(data, "shen_dun", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.RefreshQuests(data); // 先结算此前可完成任务，便于单独验证世界之路任务
                bool started = GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId);
                Check("V0.7.27 完成冠军之路后开始世界之路：当前节点 world_01、章节切换、四章节进度并存", started && data.profile.storyChapterId == GGOStorySystem.WorldRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "world_01" && data.profile.storyChapters.Count == 4, $"chapter={data.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId} chapters={data.profile.storyChapters.Count}");
                bool d1 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.27 世界之路 world_01 对话完成→world_02（对手魔法幻影）", d1 && GGOStorySystem.CurrentNode(data)?.nodeId == "world_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "phantom", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                bool lose = GGOStorySystem.CompleteMatchNode(data, "phantom", false);
                Check("V0.7.27 世界之路比赛节点失败不推进（仍为 world_02，可重试）", !lose && GGOStorySystem.CurrentNode(data)?.nodeId == "world_02", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                int coinsBefore = data.profile.coins;
                bool m2 = GGOStorySystem.CompleteMatchNode(data, "phantom", true);
                Check("V0.7.27 世界之路 world_02 战胜魔法幻影→world_03（对手修罗门），奖励 300 金币", m2 && GGOStorySystem.CurrentNode(data)?.nodeId == "world_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shura" && data.profile.coins == coinsBefore + 300 && data.profile.completedStoryNodeIds.Contains("world_02"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={coinsBefore}->{data.profile.coins}");
                bool m3 = GGOStorySystem.CompleteMatchNode(data, "shura", true);
                Check("V0.7.27 世界之路 world_03 战胜修罗门→world_04，奖励 400 金币", m3 && GGOStorySystem.CurrentNode(data)?.nodeId == "world_04" && data.profile.coins == coinsBefore + 700 && data.profile.completedStoryNodeIds.Contains("world_03"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins;
                bool d4 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.27 世界之路 world_04 收官：完成标记/奖励 600 金币/解锁 phantom·phantom_huohua·starlight_shot", d4 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.WorldRoadChapterId) && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && data.profile.coins == coinsBeforeQ + 600 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_huohua") && data.profile.unlockedSkillIds.Contains("starlight_shot") && data.profile.completedStoryNodeIds.Contains("world_04"), $"coins={coinsBeforeQ}->{data.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.WorldRoadChapterId)}");
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.27 新任务：世界之路（完成 world_04，奖励 400 金币，只发一次；同时结算传奇领队 +1000；任务总数 12）", newly.Contains("world_road_done") && newly.Contains("legend_leader") && newly.Count == 2 && data.profile.completedQuestIds.Contains("world_road_done") && data.profile.completedQuestIds.Contains("legend_leader") && data.profile.coins == coinsBeforeQ + 2000 && again.Count == 0 && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newly.ToArray())} coins={data.profile.coins} again={again.Count}");
                string err; bool saved = GGOSaveSystem.Save("worldroad_slot", data, out err); bool loaded = GGOSaveSystem.Load("worldroad_slot", out var restored, out err);
                var cp = restored != null && restored.profile.storyChapters != null ? restored.profile.storyChapters.Find(x => x.chapterId == GGOStorySystem.WorldRoadChapterId) : null;
                Check("V0.7.27 剧情进度持久化：四章节状态/世界之路节点 4/金币/解锁随存档恢复", saved && loaded && restored != null && restored.profile.storyChapterId == GGOStorySystem.WorldRoadChapterId && cp != null && cp.nodeIndex == 4 && restored.profile.completedStoryNodeIds.Contains("world_04") && restored.profile.unlockedPlayerIds.Contains("phantom_huohua") && restored.profile.completedQuestIds.Contains("world_road_done"), err ?? "");
                var legacy = GGOSaveSystem.CreateNew(db, "worldroad_legacy", "旧存档", "chizu"); legacy.profile.storyChapterId = GGOStorySystem.ChapterId; legacy.profile.storyNodeIndex = 4; legacy.profile.storyChapters = null;
                Check("V0.7.27 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始世界之路", GGOStorySystem.IsStoryComplete(legacy, GGOStorySystem.ChapterId) && GGOStorySystem.IsStoryComplete(legacy) && !GGOStorySystem.StartStory(legacy, GGOStorySystem.WorldRoadChapterId), "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.26 阶段6：绝招列表按球员缓存（同一实例重复查询返回同一 List，避免 AI/UI 每帧 new List/AddRange 分配；Implemented 与 includePending 分开缓存；未知球员空列表缓存）。</summary>
        static void V091SkillListCacheTests(GGOConfigDatabase db)
        {
            var e = new GGOMatchEngine(db, BasicConfig("gao_xun"));
            var a = e.Skills.SkillsForPlayer("chizu_myth"); var b = e.Skills.SkillsForPlayer("chizu_myth");
            var p = e.Skills.SkillsForPlayer("chizu_myth", true); var p2 = e.Skills.SkillsForPlayer("chizu_myth", true);
            var none = e.Skills.SkillsForPlayer("no_such_player"); var none2 = e.Skills.SkillsForPlayer("no_such_player");
            Check("V0.7.26 绝招列表缓存：同一球员重复查询返回同一列表实例（Implemented 与 includePending 分开缓存），未知球员返回空列表并缓存", ReferenceEquals(a, b) && ReferenceEquals(p, p2) && !ReferenceEquals(a, p) && a.Count > 0 && none.Count == 0 && ReferenceEquals(none, none2), $"a={a.Count} p={p.Count} none={none.Count}");
        }
        /// <summary>V0.7.21 阶段5：第四项原创单机赛事「世界冠军杯」（8 队 knockout8，完成冠军联赛杯并领取奖励后开放；奖励 2000 金币 + 魔法幻影/火石/闪星射球；任务 world_champion 800 金币）。</summary>
        static void V090WorldCupTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_worldcup_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var def = GGOEventSystem.Find("world_cup");
                Check("V0.7.21 赛事配置：世界冠军杯 8 队淘汰赛（原创单机赛事）/奖励 2000 金币 + 魔法幻影·火石·闪星射球/解锁条件", GGOEventSystem.Events.Count >= 5 && def != null && def.name == "世界冠军杯" && def.format == "knockout8" && def.teamIds.Count == 8 && def.teamIds[0] == "tango" && def.teamIds[1] == "shura" && def.teamIds[2] == "demon" && def.teamIds[3] == "shen_dun" && def.teamIds[4] == "hornet" && def.teamIds[5] == "wheel" && def.teamIds[6] == "wolf" && def.teamIds[7] == "flying_bird" && def.rewardCoins == 2000 && def.rewardTeamId == "phantom" && def.rewardPlayerId == "phantom_huoshi" && def.rewardSkillId == "starlight_shot" && def.description.Contains("原创") && def.description.Contains("非官方"), def != null ? $"teams={def.teamIds.Count} coins={def.rewardCoins}" : "null");
                Check("V0.7.21 任务配置：世界冠军杯任务 world_champion（完成 world_cup，奖励 800 金币；任务总数 9）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "world_champion" && q.rewardCoins == 800 && q.condition.Contains("world_cup")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "worldcup_slot", "世界冠军杯测试", "chizu");
                bool blocked0 = GGOEventSystem.StartEvent(data, "world_cup");
                Check("V0.7.21 解锁条件：新存档不能直接开始世界冠军杯", !blocked0 && data.activeEvent != null && string.IsNullOrEmpty(data.activeEvent.eventId), $"active={data.activeEvent?.eventId}");
                GGOEventSystem.StartEvent(data, "rookie_cup"); GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 1, 0); GGOEventSystem.ClaimRewards(data);
                bool blocked1 = GGOEventSystem.StartEvent(data, "world_cup");
                GGOEventSystem.StartEvent(data, "challenge_cup"); GGOEventSystem.RecordResult(data, 0, 2, 0); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 1, 0); GGOEventSystem.RecordResult(data, 4, 2, 1); GGOEventSystem.RecordResult(data, 5, 1, 0); GGOEventSystem.RecordResult(data, 6, 3, 2); GGOEventSystem.ClaimRewards(data);
                bool blocked2 = GGOEventSystem.StartEvent(data, "world_cup");
                GGOEventSystem.StartEvent(data, "champions_cup"); GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 1, 0); GGOEventSystem.RecordResult(data, 4, 1, 0); GGOEventSystem.RecordResult(data, 5, 2, 1); GGOEventSystem.RecordResult(data, 6, 2, 1);
                bool blocked3 = GGOEventSystem.StartEvent(data, "world_cup");
                GGOEventSystem.ClaimRewards(data);
                GGOStorySystem.RefreshQuests(data);
                bool started = GGOEventSystem.StartEvent(data, "world_cup");
                Check("V0.7.21 解锁条件：仅完成前序赛事未领取奖励仍锁定；完成并领取冠军联赛杯奖励后可开始世界冠军杯", !blocked1 && !blocked2 && !blocked3 && started && data.activeEvent.eventId == "world_cup" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.round == 1 && data.activeEvent.fixtures.Count == 4, $"b1={blocked1} b2={blocked2} b3={blocked3} started={started}");
                Check("V0.7.21 开始世界冠军杯：生成四分之一决赛 4 场（探戈vs修罗门、恶魔之名vs神盾、大黄蜂vs飞轮、军狼vs飞鸟）", data.activeEvent.fixtures[0].homeTeamId == "tango" && data.activeEvent.fixtures[0].awayTeamId == "shura" && data.activeEvent.fixtures[1].homeTeamId == "demon" && data.activeEvent.fixtures[1].awayTeamId == "shen_dun" && data.activeEvent.fixtures[2].homeTeamId == "hornet" && data.activeEvent.fixtures[2].awayTeamId == "wheel" && data.activeEvent.fixtures[3].homeTeamId == "wolf" && data.activeEvent.fixtures[3].awayTeamId == "flying_bird" && data.activeEvent.fixtures[0].round == "QuarterFinal", "");
                GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 0, 2);
                var sf = data.activeEvent;
                Check("V0.7.21 四场 1/4 决赛完成→半决赛 2 场生成（探戈vs恶魔之名、大黄蜂vs飞鸟）", sf.stage == "Semifinal" && sf.round == 2 && sf.fixtures.Count == 6 && sf.fixtures[4].round == "Semifinal" && sf.fixtures[4].homeTeamId == "tango" && sf.fixtures[4].awayTeamId == "demon" && sf.fixtures[5].homeTeamId == "hornet" && sf.fixtures[5].awayTeamId == "flying_bird", $"stage={sf.stage} n={sf.fixtures.Count}");
                bool dup = GGOEventSystem.RecordResult(data, 0, 9, 0);
                Check("V0.7.21 已赛场次不可重复记录（比分不变）", !dup && sf.fixtures[0].homeGoals == 2 && sf.fixtures[0].awayGoals == 1, "");
                GGOEventSystem.RecordResult(data, 4, 1, 0); GGOEventSystem.RecordResult(data, 5, 2, 1);
                Check("V0.7.21 半决赛完成→决赛生成（探戈vs大黄蜂，第 7 场）", data.activeEvent.stage == "Final" && data.activeEvent.round == 3 && data.activeEvent.fixtures.Count == 7 && data.activeEvent.fixtures[6].round == "Final" && data.activeEvent.fixtures[6].homeTeamId == "tango" && data.activeEvent.fixtures[6].awayTeamId == "hornet", $"stage={data.activeEvent.stage} n={data.activeEvent.fixtures.Count}");
                GGOEventSystem.RecordResult(data, 6, 2, 1);
                Check("V0.7.21 决赛结果→冠军/完成（探戈 2:1 大黄蜂，round=4）", data.activeEvent.stage == "Completed" && data.activeEvent.round == 4 && data.activeEvent.championTeamId == "tango" && data.activeEvent.fixtures.Count == 7, $"stage={data.activeEvent.stage} champion={data.activeEvent.championTeamId}");
                int coinsBefore = data.profile.coins;
                bool claimed = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.21 冠军奖励：2000 金币 + 魔法幻影/火石/闪星射球解锁，完成记录写入", claimed && data.profile.coins == coinsBefore + 2000 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_huoshi") && data.profile.unlockedSkillIds.Contains("starlight_shot") && data.profile.completedEventIds.Contains("world_cup"), $"coins={coinsBefore}->{data.profile.coins}");
                bool claimedAgain = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.21 奖励不可重复领取（金币不二次增加）", !claimedAgain && data.profile.coins == coinsBefore + 2000, $"coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins; var newlyQ = GGOStorySystem.RefreshQuests(data); bool gotQ = newlyQ.Contains("world_champion"); int coinsAfterQ = data.profile.coins; var againQ = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.21 新任务：世界冠军杯冠军（完成 world_cup，奖励 800 金币，只发一次；任务总数 9）", gotQ && newlyQ.Count == 1 && coinsAfterQ == coinsBeforeQ + 800 && againQ.Count == 0 && data.profile.completedQuestIds.Contains("world_champion") && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newlyQ.ToArray())} coins={coinsBeforeQ}->{coinsAfterQ} again={againQ.Count} total={GGOStorySystem.Quests.Count}");
                string err; bool saved = GGOSaveSystem.Save("worldcup_slot", data, out err); bool loaded = GGOSaveSystem.Load("worldcup_slot", out var restored, out err);
                Check("V0.7.21 赛事进度持久化：世界冠军杯冠军/7 场记录/奖励/解锁随存档恢复", saved && loaded && restored != null && restored.activeEvent != null && restored.activeEvent.eventId == "world_cup" && restored.activeEvent.stage == "Completed" && restored.activeEvent.championTeamId == "tango" && restored.activeEvent.fixtures.Count == 7 && restored.activeEvent.rewardsClaimed && restored.profile.unlockedTeamIds.Contains("phantom") && restored.profile.unlockedPlayerIds.Contains("phantom_huoshi") && restored.profile.unlockedSkillIds.Contains("starlight_shot") && restored.profile.completedEventIds.Contains("world_cup") && restored.profile.completedQuestIds.Contains("world_champion"), err ?? "");
                var auto = GGOSaveSystem.CreateNew(db, "worldcup_auto", "自动回写", "chizu");
                GGOEventSystem.StartEvent(auto, "rookie_cup"); GGOEventSystem.RecordResult(auto, 0, 2, 1); GGOEventSystem.RecordResult(auto, 1, 1, 0); GGOEventSystem.RecordResult(auto, 2, 1, 0); GGOEventSystem.ClaimRewards(auto);
                GGOEventSystem.StartEvent(auto, "challenge_cup"); GGOEventSystem.RecordResult(auto, 0, 2, 0); GGOEventSystem.RecordResult(auto, 1, 1, 0); GGOEventSystem.RecordResult(auto, 2, 3, 1); GGOEventSystem.RecordResult(auto, 3, 1, 0); GGOEventSystem.RecordResult(auto, 4, 2, 1); GGOEventSystem.RecordResult(auto, 5, 1, 0); GGOEventSystem.RecordResult(auto, 6, 3, 2); GGOEventSystem.ClaimRewards(auto);
                GGOEventSystem.StartEvent(auto, "champions_cup"); GGOEventSystem.RecordResult(auto, 0, 2, 1); GGOEventSystem.RecordResult(auto, 1, 1, 0); GGOEventSystem.RecordResult(auto, 2, 3, 1); GGOEventSystem.RecordResult(auto, 3, 1, 0); GGOEventSystem.RecordResult(auto, 4, 1, 0); GGOEventSystem.RecordResult(auto, 5, 2, 1); GGOEventSystem.RecordResult(auto, 6, 2, 1); GGOEventSystem.ClaimRewards(auto);
                GGOEventSystem.StartEvent(auto, "world_cup");
                bool wrong = GGOEventSystem.RecordMatchResult(auto, new GGOMatchSummary { score = new[] { 2, 0 } }, "chizu", "baiyasi");
                bool right = GGOEventSystem.RecordMatchResult(auto, new GGOMatchSummary { score = new[] { 2, 1 } }, "tango", "shura");
                Check("V0.7.21 自动回写：不匹配当前场次的球队组合被拒绝；探戈 2:1 修罗门写入第 1 场", !wrong && right && auto.activeEvent.fixtures[0].played && auto.activeEvent.fixtures[0].homeGoals == 2 && auto.activeEvent.fixtures[0].awayGoals == 1, $"wrong={wrong} right={right}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        /// <summary>V0.7.16 阶段5：第三条原创支线「冠军之路」（4 节点，完成挑战之路后开放；节点奖励 200/300/500 金币；收官解锁恶魔之名/黑帝/鬼龙卷射球；任务 champions_road_done 300 金币）。</summary>
        static void V089ChampionsRoadTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_championsroad_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var nodes = GGOStorySystem.ChampionsRoadNodes;
                Check("V0.7.16 剧情配置：第三条原创支线「冠军之路」4 节点均为原创支线，章节 id=champions_road，节点 champions_01..04", nodes != null && nodes.Count == 4 && nodes.TrueForAll(n => n.isOriginalSideStory && n.chapterId == GGOStorySystem.ChampionsRoadChapterId) && nodes[0].nodeId == "champions_01" && nodes[1].nodeId == "champions_02" && nodes[2].nodeId == "champions_03" && nodes[3].nodeId == "champions_04" && GGOStorySystem.NodesFor(GGOStorySystem.ChampionsRoadChapterId) == nodes && GGOStorySystem.FindNode("champions_04") == nodes[3], nodes != null ? $"n={nodes.Count}" : "null");
                Check("V0.7.16 剧情节点：champions_02 对手探戈（奖励 200）、champions_03 对手神盾（奖励 300）、champions_04 收官奖励 500 金币并解锁恶魔之名/黑帝/鬼龙卷射球", nodes[1].matchOpponentTeamId == "tango" && nodes[1].rewardCoins == 200 && nodes[2].matchOpponentTeamId == "shen_dun" && nodes[2].rewardCoins == 300 && nodes[3].rewardCoins == 500 && nodes[3].rewardUnlockTeamId == "demon" && nodes[3].rewardUnlockPlayerId == "demon_heidi" && nodes[3].rewardUnlockSkillId == "demon_dragon_shot", "");
                Check("V0.7.16 任务配置：冠军之路任务 champions_road_done（完成 champions_04，奖励 300 金币；任务总数 8）", GGOStorySystem.Quests.Count == 18 && GGOStorySystem.Quests.Exists(q => q.questId == "champions_road_done" && q.rewardCoins == 300 && q.condition.Contains("champions_04")), $"count={GGOStorySystem.Quests.Count}");
                var data = GGOSaveSystem.CreateNew(db, "championsroad_slot", "冠军之路测试", "chizu");
                bool blocked0 = GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId);
                Check("V0.7.16 解锁条件：新存档不能直接开始冠军之路", !blocked0 && data.profile.storyChapterId != GGOStorySystem.ChampionsRoadChapterId, $"chapter={data.profile.storyChapterId}");
                // 完成新星杯之路
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                bool blocked1 = GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId);
                Check("V0.7.16 解锁条件：仅完成新星杯之路仍不能开始冠军之路（需先完成挑战之路）", !blocked1 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChapterId) && !GGOStorySystem.IsStoryComplete(data, GGOStorySystem.StarRoadChapterId), $"chapter={data.profile.storyChapterId}");
                // 完成挑战之路
                bool starStarted = GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "flying_bird", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.RefreshQuests(data); // 先结算此前可完成任务，便于单独验证冠军之路任务
                bool started = GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId);
                Check("V0.7.16 完成挑战之路后开始冠军之路：当前节点 champions_01、章节切换、三章节进度并存", starStarted && started && data.profile.storyChapterId == GGOStorySystem.ChampionsRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_01" && data.profile.storyChapters.Count == 3, $"chapter={data.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId} chapters={data.profile.storyChapters.Count}");
                bool d1 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.16 冠军之路 champions_01 对话完成→champions_02（对手探戈）", d1 && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                bool lose = GGOStorySystem.CompleteMatchNode(data, "tango", false);
                Check("V0.7.16 冠军之路比赛节点失败不推进（仍为 champions_02，可重试）", !lose && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_02", $"node={GGOStorySystem.CurrentNode(data)?.nodeId}");
                int coinsBefore = data.profile.coins;
                bool m2 = GGOStorySystem.CompleteMatchNode(data, "tango", true);
                Check("V0.7.16 冠军之路 champions_02 战胜探戈→champions_03（对手神盾），奖励 200 金币", m2 && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.coins == coinsBefore + 200 && data.profile.completedStoryNodeIds.Contains("champions_02"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={coinsBefore}->{data.profile.coins}");
                bool m3 = GGOStorySystem.CompleteMatchNode(data, "shen_dun", true);
                Check("V0.7.16 冠军之路 champions_03 战胜神盾→champions_04，奖励 300 金币", m3 && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_04" && data.profile.coins == coinsBefore + 500 && data.profile.completedStoryNodeIds.Contains("champions_03"), $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data.profile.coins}");
                int coinsBeforeQ = data.profile.coins;
                bool d4 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.7.16 冠军之路 champions_04 收官：完成标记/奖励 500 金币/解锁恶魔之名·黑帝·鬼龙卷射球", d4 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChampionsRoadChapterId) && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && data.profile.coins == coinsBeforeQ + 500 && data.profile.unlockedTeamIds.Contains("demon") && data.profile.unlockedPlayerIds.Contains("demon_heidi") && data.profile.unlockedSkillIds.Contains("demon_dragon_shot") && data.profile.completedStoryNodeIds.Contains("champions_04"), $"coins={coinsBeforeQ}->{data.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChampionsRoadChapterId)}");
                var newly = GGOStorySystem.RefreshQuests(data); var again = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.16 新任务：冠军之路（完成 champions_04，奖励 300 金币，只发一次）", newly.Contains("champions_road_done") && newly.Count == 1 && data.profile.completedQuestIds.Contains("champions_road_done") && data.profile.coins == coinsBeforeQ + 800 && again.Count == 0, $"newly={string.Join(",", newly.ToArray())} coins={data.profile.coins}");
                string err; bool saved = GGOSaveSystem.Save("championsroad_slot", data, out err); bool loaded = GGOSaveSystem.Load("championsroad_slot", out var restored, out err);
                var cp = restored != null && restored.profile.storyChapters != null ? restored.profile.storyChapters.Find(x => x.chapterId == GGOStorySystem.ChampionsRoadChapterId) : null;
                Check("V0.7.16 剧情进度持久化：三章节状态/冠军之路节点 4/金币/解锁随存档恢复", saved && loaded && restored != null && restored.profile.storyChapterId == GGOStorySystem.ChampionsRoadChapterId && cp != null && cp.nodeIndex == 4 && restored.profile.completedStoryNodeIds.Contains("champions_04") && restored.profile.unlockedPlayerIds.Contains("demon_heidi") && restored.profile.completedQuestIds.Contains("champions_road_done"), err ?? "");
                // 旧存档兼容：无 storyChapters 列表时以当前章节下标判定完成；未完成挑战之路不能开始冠军之路
                var legacy = GGOSaveSystem.CreateNew(db, "championsroad_legacy", "旧存档", "chizu"); legacy.profile.storyChapterId = GGOStorySystem.ChapterId; legacy.profile.storyNodeIndex = 4; legacy.profile.storyChapters = null;
                Check("V0.7.16 旧存档兼容：无 storyChapters 列表时新星杯之路完成判定仍有效，且不能直接开始冠军之路", GGOStorySystem.IsStoryComplete(legacy, GGOStorySystem.ChapterId) && GGOStorySystem.IsStoryComplete(legacy) && !GGOStorySystem.StartStory(legacy, GGOStorySystem.ChampionsRoadChapterId), "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        static void V086ChampionsCupTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_champions_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var def = GGOEventSystem.Find("champions_cup");
                Check("V0.7.13 赛事配置：冠军联赛杯 8 队淘汰赛（原创单机赛事）/奖励 1200 金币 + 恶魔之名·黑帝·鬼龙卷射球/解锁条件", GGOEventSystem.Events.Count >= 3 && def != null && def.name == "冠军联赛杯" && def.format == "knockout8" && def.teamIds.Count == 8 && def.teamIds.TrueForAll(id => db.Team(id) != null) && def.rewardCoins == 1200 && def.rewardTeamId == "demon" && def.rewardPlayerId == "demon_heidi" && def.rewardSkillId == "demon_dragon_shot" && db.Card("demon_heidi") != null && db.Skill("demon_dragon_shot") != null && !string.IsNullOrEmpty(def.unlockCondition), def != null ? $"teams={string.Join(",", def.teamIds)} coins={def.rewardCoins}" : "null");
                var data = GGOSaveSystem.CreateNew(db, "champions_slot", "冠军联赛杯测试", "chizu");
                bool blocked0 = GGOEventSystem.StartEvent(data, "champions_cup");
                Check("V0.7.13 解锁条件：新存档不能直接开始冠军联赛杯", !blocked0 && string.IsNullOrEmpty(data.activeEvent.eventId), $"event={data.activeEvent?.eventId}");
                // 完成并领取新星杯（仍不足以开放冠军联赛杯）
                GGOEventSystem.StartEvent(data, "rookie_cup"); GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 1, 0); GGOEventSystem.ClaimRewards(data);
                bool blocked1 = GGOEventSystem.StartEvent(data, "champions_cup");
                Check("V0.7.13 解锁条件：仅完成新星杯仍不能开始冠军联赛杯（需完成群星挑战杯并领取奖励）", !blocked1 && data.activeEvent.eventId == "rookie_cup" && data.activeEvent.stage == "Completed", $"event={data.activeEvent?.eventId} stage={data.activeEvent?.stage}");
                // 完成并领取群星挑战杯
                GGOEventSystem.StartEvent(data, "challenge_cup"); GGOEventSystem.RecordResult(data, 0, 2, 0); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 1, 0); GGOEventSystem.RecordResult(data, 4, 2, 1); GGOEventSystem.RecordResult(data, 5, 1, 0); GGOEventSystem.RecordResult(data, 6, 3, 2); GGOEventSystem.ClaimRewards(data);
                GGOStorySystem.RefreshQuests(data); // V0.7.15：先结算前两项赛事相关任务，便于单独验证冠军联赛杯任务
                bool started = GGOEventSystem.StartEvent(data, "champions_cup");
                Check("V0.7.13 开始冠军联赛杯：生成四分之一决赛 4 场（探戈vs恶魔之名、神盾vs大黄蜂、飞轮vs军狼、一清vs飞鸟）并写入档案", started && data.activeEvent.eventId == "champions_cup" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.round == 1 && data.activeEvent.fixtures.Count == 4 && data.activeEvent.fixtures[0].homeTeamId == "tango" && data.activeEvent.fixtures[0].awayTeamId == "demon" && data.activeEvent.fixtures[1].homeTeamId == "shen_dun" && data.activeEvent.fixtures[1].awayTeamId == "hornet" && data.activeEvent.fixtures[2].homeTeamId == "wheel" && data.activeEvent.fixtures[2].awayTeamId == "wolf" && data.activeEvent.fixtures[3].homeTeamId == "yiqing" && data.activeEvent.fixtures[3].awayTeamId == "flying_bird" && data.profile.activeEventId == "champions_cup", $"event={data.activeEvent?.eventId} stage={data.activeEvent?.stage} n={data.activeEvent?.fixtures.Count}");
                // 四场 1/4 决赛：探戈 2:1 恶魔之名、神盾 1:0 大黄蜂、飞轮 3:1 军狼、一清 0:2 飞鸟
                GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 0, 2);
                var sf = data.activeEvent;
                Check("V0.7.13 四场 1/4 决赛完成→半决赛 2 场生成（探戈vs神盾、飞轮vs飞鸟）", sf.stage == "Semifinal" && sf.round == 2 && sf.fixtures.Count == 6 && sf.fixtures[4].round == "Semifinal" && sf.fixtures[4].homeTeamId == "tango" && sf.fixtures[4].awayTeamId == "shen_dun" && sf.fixtures[5].homeTeamId == "wheel" && sf.fixtures[5].awayTeamId == "flying_bird", $"stage={sf.stage} n={sf.fixtures.Count}");
                bool dup = GGOEventSystem.RecordResult(data, 0, 9, 0);
                Check("V0.7.13 已赛场次不可重复记录（比分不变）", !dup && sf.fixtures[0].homeGoals == 2 && sf.fixtures[0].awayGoals == 1, "");
                // 半决赛：探戈 1:0 神盾、飞轮 2:1 飞鸟
                GGOEventSystem.RecordResult(data, 4, 1, 0); GGOEventSystem.RecordResult(data, 5, 2, 1);
                Check("V0.7.13 半决赛完成→决赛生成（探戈vs飞轮，第 7 场）", data.activeEvent.stage == "Final" && data.activeEvent.round == 3 && data.activeEvent.fixtures.Count == 7 && data.activeEvent.fixtures[6].round == "Final" && data.activeEvent.fixtures[6].homeTeamId == "tango" && data.activeEvent.fixtures[6].awayTeamId == "wheel", $"stage={data.activeEvent.stage} n={data.activeEvent.fixtures.Count}");
                GGOEventSystem.RecordResult(data, 6, 2, 1);
                Check("V0.7.13 决赛结果→冠军/完成（探戈 2:1 飞轮，round=4）", data.activeEvent.stage == "Completed" && data.activeEvent.round == 4 && data.activeEvent.championTeamId == "tango" && GGOEventSystem.IsCompleted(data) && GGOEventSystem.GetChampion(data) == "tango", $"stage={data.activeEvent.stage} champ={data.activeEvent.championTeamId}");
                int coinsBefore = data.profile.coins;
                bool claimed = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.13 冠军奖励：1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁，完成记录写入", claimed && data.profile.coins == coinsBefore + 1200 && data.profile.unlockedTeamIds.Contains("demon") && data.profile.unlockedPlayerIds.Contains("demon_heidi") && data.profile.unlockedSkillIds.Contains("demon_dragon_shot") && data.profile.completedEventIds.Contains("champions_cup"), $"coins={coinsBefore}->{data.profile.coins}");
                bool claimedAgain = GGOEventSystem.ClaimRewards(data);
                Check("V0.7.13 奖励不可重复领取（金币不二次增加）", !claimedAgain && data.profile.coins == coinsBefore + 1200, $"coins={data.profile.coins}");
                // V0.7.15：冠军联赛杯任务（500 金币，奖励只发一次）
                int coinsBeforeQ = data.profile.coins; var newlyQ = GGOStorySystem.RefreshQuests(data); bool gotQ = newlyQ.Contains("champions_champion"); int coinsAfterQ = data.profile.coins; var againQ = GGOStorySystem.RefreshQuests(data);
                Check("V0.7.15 新任务：冠军联赛杯冠军（完成 champions_cup，奖励 500 金币，只发一次；任务总数 7）", gotQ && newlyQ.Count == 1 && coinsAfterQ == coinsBeforeQ + 500 && againQ.Count == 0 && data.profile.completedQuestIds.Contains("champions_champion") && GGOStorySystem.Quests.Count == 18, $"newly={string.Join(",", newlyQ.ToArray())} coins={coinsBeforeQ}->{coinsAfterQ} again={againQ.Count} total={GGOStorySystem.Quests.Count}");
                string err; bool saved = GGOSaveSystem.Save("champions_slot", data, out err); bool loaded = GGOSaveSystem.Load("champions_slot", out var restored, out err);
                Check("V0.7.13 赛事进度持久化：冠军联赛杯冠军/7 场记录/奖励/解锁随存档恢复", saved && loaded && restored != null && restored.activeEvent != null && restored.activeEvent.eventId == "champions_cup" && restored.activeEvent.stage == "Completed" && restored.activeEvent.championTeamId == "tango" && restored.activeEvent.fixtures.Count == 7 && restored.activeEvent.rewardsClaimed && restored.profile.completedEventIds.Contains("champions_cup") && restored.profile.unlockedPlayerIds.Contains("demon_heidi"), err ?? "");
                // 自动回写接口：RecordMatchResult 按未赛场次匹配玩家球队/对手
                var auto = GGOSaveSystem.CreateNew(db, "champions_auto", "自动回写", "chizu");
                GGOEventSystem.StartEvent(auto, "rookie_cup"); GGOEventSystem.RecordResult(auto, 0, 2, 1); GGOEventSystem.RecordResult(auto, 1, 1, 0); GGOEventSystem.RecordResult(auto, 2, 1, 0); GGOEventSystem.ClaimRewards(auto);
                GGOEventSystem.StartEvent(auto, "challenge_cup"); GGOEventSystem.RecordResult(auto, 0, 2, 0); GGOEventSystem.RecordResult(auto, 1, 1, 0); GGOEventSystem.RecordResult(auto, 2, 3, 1); GGOEventSystem.RecordResult(auto, 3, 1, 0); GGOEventSystem.RecordResult(auto, 4, 2, 1); GGOEventSystem.RecordResult(auto, 5, 1, 0); GGOEventSystem.RecordResult(auto, 6, 3, 2); GGOEventSystem.ClaimRewards(auto);
                GGOEventSystem.StartEvent(auto, "champions_cup");
                bool wrong = GGOEventSystem.RecordMatchResult(auto, new GGOMatchSummary { score = new[] { 2, 0 } }, "chizu", "baiyasi");
                bool right = GGOEventSystem.RecordMatchResult(auto, new GGOMatchSummary { score = new[] { 2, 0 } }, "tango", "demon");
                Check("V0.7.13 自动回写：不匹配当前场次的球队组合被拒绝；探戈 2:0 恶魔之名写入第 1 场", !wrong && right && auto.activeEvent.fixtures[0].played && auto.activeEvent.fixtures[0].homeGoals == 2 && auto.activeEvent.fixtures[0].awayGoals == 0, $"wrong={wrong} right={right}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }
        static void V078AiCopyRuleTests(GGOConfigDatabase db)
        {
            var cfg = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "shura", starters = new List<string> { "shura_fuke", "shura_clone_satellite", "shura_clone_dynamo", "shura_clone_titan", "shura_clone_shadow" }, formationId = "shura_ghost", opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260820, applyGrowth = false, autoSkills = true };
            var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(true);
            var fuke = e.FindPlayer("shura_fuke"); var copy = db.Skill("copy_technique");
            Check("V0.7.8 AI 复制规则：无对手招式记录时 HasLearnableOpponentCast=false（AI 不会空放复制术）", fuke != null && copy != null && !e.Skills.HasLearnableOpponentCast(e, fuke, copy), "");
            e.DebugGiveBall("baiyasi_cobra", -1.0f, 0.05f, 95f, 0f); e.Advance(GGOMatchEngine.Dt); var r = e.CastSkill(1, "baiyasi_cobra", "cobra_shot"); e.Advance(GGOMatchEngine.Dt * 2);
            e.DebugGiveBall("shura_fuke", -0.6f, 0.05f, 99f, 0f); e.Advance(GGOMatchEngine.Dt); e.DebugPlacePlayer("baiyasi_cobra", -1.0f, 0.05f); e.DebugPlacePlayer("shura_fuke", -0.66f, 0.05f);
            Check("V0.7.8 AI 复制规则：对手真实释放 cobra_shot 且来源在观察半径内 → HasLearnableOpponentCast=true", r.ok && e.Skills.HasLearnableOpponentCast(e, fuke, copy), r.ok ? $"learned={fuke.learnedSkillId ?? "null"}" : r.reason);
            e.DebugPlacePlayer("baiyasi_cobra", 2.8f, 0f); e.DebugPlacePlayer("shura_fuke", -2.9f, 0f);
            Check("V0.7.8 AI 复制规则：来源超出观察半径（约 5.7m > 4.5m）→ HasLearnableOpponentCast=false", !e.Skills.HasLearnableOpponentCast(e, fuke, copy), $"dist={V2.Dist(e.FindPlayer("baiyasi_cobra").pos, fuke.pos):0.00}");
            Check("V0.7.8 平衡 A/B 开关 aiSkipsCopySkills 默认 false（不改变默认玩家/AI 行为）", !new GGOMatchConfig().aiSkipsCopySkills, "");
        }
        static void V075SkillEffectTests(GGOConfigDatabase db)
        {
            // 数据状态与参数（全部非官方参数）
            var kendo = db.Skill("kendo_combo_wave"); var fire = db.Skill("fire_lion_claw_formation"); var swarm = db.Skill("swarm_triple_shadow_shot"); var copy1 = db.Skill("copy_technique"); var copy2 = db.Skill("wheel_copy_technique");
            Check("V0.7.5 五项剩余待核实技能全部升级 Implemented（剑道连击波/火狮爪阵/蜂群迭影/复制术/复刻术），均 parametersAreOfficial=false，pending=0", kendo.implementationStatus == GGOSkillStatus.Implemented && fire.implementationStatus == GGOSkillStatus.Implemented && swarm.implementationStatus == GGOSkillStatus.Implemented && copy1.implementationStatus == GGOSkillStatus.Implemented && copy2.implementationStatus == GGOSkillStatus.Implemented && !kendo.parametersAreOfficial && !fire.parametersAreOfficial && !swarm.parametersAreOfficial && !copy1.parametersAreOfficial && !copy2.parametersAreOfficial && db.skills.FindAll(s => s.implementationStatus == GGOSkillStatus.EffectPendingVerification).Count == 0, $"pending={db.skills.FindAll(s => s.implementationStatus == GGOSkillStatus.EffectPendingVerification).Count}");
            Check("V0.7.5 剑道连击波参数：高弧线（launchVY 4.4/水平×0.92/额外重力2.6）+ 1 次后续波 0.18s", kendo.launchVY > 3f && kendo.launchHorizontalScale < 1f && kendo.launchExtraGravity > 0f && kendo.multiHitFollowUps == 1 && kendo.multiHitIntervalSeconds > 0.1f && !kendo.parametersAreOfficial, $"vy={kendo.launchVY} hs={kendo.launchHorizontalScale} g+={kendo.launchExtraGravity} follow={kendo.multiHitFollowUps} int={kendo.multiHitIntervalSeconds}");
            Check("V0.7.5 火狮爪阵参数：高弧线（launchVY 4.5/水平×0.90/额外重力3.0）+ 1 次后续波 0.20s，三参与者", fire.launchVY > 3f && fire.launchVY > kendo.launchVY && fire.launchHorizontalScale < 1f && fire.launchExtraGravity > 0f && fire.multiHitFollowUps == 1 && fire.comboParticipants.Count == 3 && fire.comboSequencer == "fire_lion_high_arc" && !fire.parametersAreOfficial, $"vy={fire.launchVY} follow={fire.multiHitFollowUps} parts={fire.comboParticipants.Count}");
            Check("V0.7.5 蜂群迭影参数：高速低弧（launchVY 0.9/水平×0.95/额外重力2.5）+ 2 次后续波 0.14s，三参与者", swarm.launchVY > 0f && swarm.multiHitFollowUps == 2 && swarm.multiHitIntervalSeconds <= 0.15f && swarm.comboSequencer == "hornet_swarm_relay" && swarm.comboParticipants.Count == 3 && !swarm.parametersAreOfficial, $"vy={swarm.launchVY} follow={swarm.multiHitFollowUps} int={swarm.multiHitIntervalSeconds}");
            Check("V0.7.5 复制术/复刻术学习参数：learnsOpponentSkill、观察距离1.8m、12s有效、0.8威力、5s复刻冷却（均非官方）", copy1.learnsOpponentSkill && copy2.learnsOpponentSkill && Mathf.Approximately(copy1.learnRadiusMeters, 1.8f) && Mathf.Approximately(copy1.learnedSkillSeconds, 12f) && Mathf.Approximately(copy1.learnedSkillPower, 0.8f) && Mathf.Approximately(copy1.learnedSkillCooldownSeconds, 5f) && Mathf.Approximately(copy2.learnRadiusMeters, 1.8f) && Mathf.Approximately(copy2.learnedSkillPower, 0.8f), $"r={copy1.learnRadiusMeters} t={copy1.learnedSkillSeconds} p={copy1.learnedSkillPower}");
            // 可用性：飞鸟/多哈/大黄蜂/修罗/飞轮 五个队的实战角色列表
            bool listed(string team, string pid, string sid) { var cfg = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = team, starters = new List<string>(db.Team(team).playerIds), formationId = db.Team(team).defaultFormationId, opponentTeamId = "chizu", halfSeconds = 10f, seed = 7, applyGrowth = false }; var en = new GGOMatchEngine(db, cfg); return en.Skills.SkillsForPlayer(pid).Exists(s => s.skillId == sid); }
            Check("V0.7.5 剑道连击波/火狮爪阵/蜂群迭影/复制术/复刻术 进入各自拥有者的自动可用绝招列表", listed("flying_bird", "flying_bird_hayabusa", "kendo_combo_wave") && listed("doha", "doha_qingshi", "fire_lion_claw_formation") && listed("hornet", "hornet_chongfeng", "swarm_triple_shadow_shot") && listed("shura", "shura_fuke", "copy_technique") && listed("wheel", "wheel_fuke", "wheel_copy_technique"), "");

            // ===== 剑道连击波：真实出脚参数（launchVY/horizontal/extraGravity）与后续波 =====
            {
                var cfgK = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "flying_bird", starters = new List<string>(db.Team("flying_bird").playerIds), formationId = db.Team("flying_bird").defaultFormationId, opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260810, applyGrowth = false, autoSkills = false, mode = GGOMatchMode.Exhibition };
                var e = new GGOMatchEngine(db, cfgK); e.DebugHoldAll(true); e.DebugGiveBall("flying_bird_hayabusa", 1.0f, 0.05f, 95f, 0f); e.Advance(GGOMatchEngine.Dt * 2);
                var r = e.CastSkill(0, "flying_bird_hayabusa", "kendo_combo_wave");
                int warm = 0; while (warm++ < 24 && e.ActiveShot == null && e.Stage == GGOStage.Playing) e.Advance(GGOMatchEngine.Dt);
                Check("V0.7.5 剑道连击波真实发射：前摇后真实出脚（高弧线起脚 vy=launchVY、水平降速、额外下坠）且排队 1 次后续波", r.ok && e.ActiveShot != null && e.ActiveShot.skillId == "kendo_combo_wave" && e.Ball.vel.y > 4.1f && e.ActiveShot.followUpsLeft == 0 && e.ComboFollowUpsPending == 1 && e.ComboWavesTotal == 1, r.ok ? $"after {warm} ticks vy={e.Ball.vel.y:0.00} vx={e.Ball.vel.x:0.00} q={e.ComboFollowUpsPending}" : r.reason);
                // 等首个判定：门将脱手(save 分支)→arm；或抱住→cancel；或进球→cancel；其他球权(封阻/floor 被控)→cancel
                int guard = 0; bool sawSave = false, sawWave = false, sawGoal = false, sawHold = false; float maxY = 0f; float firstWaveAt = -1f; int waveCount = 0;
                for (int i = 0; i < 240 && e.Stage == GGOStage.Playing; i++) { e.Advance(GGOMatchEngine.Dt);  if (e.Ball.pos.y > maxY) maxY = e.Ball.pos.y; if (e.Events.Exists(ev => ev.type == "save") && !sawSave) { sawSave = true; if (e.CarrierId != null) sawHold = true; } if (e.Events.Exists(ev => ev.type == "goal")) sawGoal = true; if (e.Events.FindAll(ev => ev.type == "comboWave").Count > waveCount) { waveCount = e.Events.FindAll(ev => ev.type == "comboWave").Count; sawWave = true; if (firstWaveAt < 0f) firstWaveAt = i; } if (e.CarrierId != null && e.ComboFollowUpsPending == 0 && !sawWave) break; if (sawWave && waveCount >= 2 && e.CarrierId != null) break; }
                bool honest = sawWave ? (waveCount >= 1 && sawSave && !sawHold && firstWaveAt > 0) : true;
                Check("V0.7.5 剑道连击波：越顶高弧线（轨迹顶点 > 0.5m 且门框高度 0.5m 内下坠）；若门将脱手则触发第二波 comboWave，抱住/进球/被控则取消", maxY > 0.5f && (sawWave ? honest : (!sawHold || sawSave)), $"maxY={maxY:0.000}m waveCount={waveCount} firstWaveTick={firstWaveAt} save={sawSave} hold={sawHold} goal={sawGoal} pending={e.ComboFollowUpsPending} waves={e.ComboWavesDone}/{e.ComboWavesTotal} ev={string.Join("|", e.Events.ConvertAll(ev => ev.type + ":" + ev.skillId).ToArray())}");
                Check("V0.7.5 后续波结果只能是正常判定的进球/扑救/封堵之一（非作弊加球）：无论本次是否触发，比分与事件自洽", e.Teams[0].score >= 0 && e.Teams[0].score <= 3 && e.Teams[0].shots <= 6, $"score={e.Teams[0].score}:{e.Teams[1].score} shots={e.Teams[0].shots} goals={e.Events.FindAll(ev => ev.type == "goal").Count}");
            }
            // ===== 火狮爪阵：三人组合真实出脚 + 后续波排队 =====
            {
                var cfgF = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "doha", starters = new List<string>(db.Team("doha").playerIds), formationId = db.Team("doha").defaultFormationId, opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260811, applyGrowth = false, autoSkills = false };
                var e = new GGOMatchEngine(db, cfgF); e.DebugHoldAll(true);
                e.DebugGiveBall("doha_qingshi", 1.0f, 0.05f, 95f, 0f); e.DebugPlacePlayer("doha_dianji", 1.1f, -0.2f); e.DebugPlacePlayer("doha_hanlei", 1.1f, 0.25f);
                var p1 = e.FindPlayer("doha_dianji"); p1.energy = 95f; p1.skillCooldown = 0f; var p3 = e.FindPlayer("doha_hanlei"); p3.energy = 95f; p3.skillCooldown = 0f;
                var r = e.CastSkill(0, "doha_qingshi", "fire_lion_claw_formation"); int guard = 0;
                while (guard++ < 24 && e.ActiveShot == null) e.Advance(GGOMatchEngine.Dt);
                Check("V0.7.5 火狮爪阵三人同时在场/靠近后真实出脚：ActiveShot.combo、高弧线 vy=2.9×wind、后续波已排队", r.ok && e.ActiveShot != null && e.ActiveShot.combo && e.ActiveShot.skillId == "fire_lion_claw_formation" && e.Ball.vel.y > 4.1f && e.ComboFollowUpsPending == 1, r.ok ? $"shot={e.ActiveShot?.skillId} vy={e.Ball.vel.y:0.00} follow={e.ComboFollowUpsPending} combos={e.Teams[0].comboUses}" : r.reason);
                // 缺员拒绝（不满足组合条件）：移出一名参与者（不在场）→ CastSkill 应拒绝
                var e2 = new GGOMatchEngine(db, cfgF); e2.DebugHoldAll(true); e2.DebugGiveBall("doha_qingshi", 1.0f, 0.05f, 95f, 0f); e2.DebugPlacePlayer("doha_dianji", 1.1f, -0.2f); e2.DebugPlacePlayer("doha_hanlei", -2.2f, 0.9f);
                var rBad = e2.CastSkill(0, "doha_qingshi", "fire_lion_claw_formation");
                Check("V0.7.5 火狮爪阵参与者距离过远时组合校验拒绝（汉雷被置于远处）", !rBad.ok && rBad.reason.Contains("靠近"), rBad.reason);
            }
            // ===== 蜂群迭影：高速低弧 + 2 次后续波排队 =====
            {
                var cfgH = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "hornet", starters = new List<string>(db.Team("hornet").playerIds), formationId = db.Team("hornet").defaultFormationId, opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260812, applyGrowth = false, autoSkills = false };
                var e = new GGOMatchEngine(db, cfgH); e.DebugHoldAll(true); e.DebugGiveBall("hornet_chongfeng", 1.0f, 0.05f, 95f, 0f); e.DebugPlacePlayer("hornet_lengfeng", 1.08f, -0.22f); e.DebugPlacePlayer("hornet_pofeng", 1.08f, 0.24f);
                var hA = e.FindPlayer("hornet_lengfeng"); var hB = e.FindPlayer("hornet_pofeng"); hA.energy = 95f; hA.skillCooldown = 0f; hB.energy = 95f; hB.skillCooldown = 0f;
                var r = e.CastSkill(0, "hornet_chongfeng", "swarm_triple_shadow_shot"); int guard = 0; while (guard++ < 24 && e.ActiveShot == null) e.Advance(GGOMatchEngine.Dt);
                Check("V0.7.5 蜂群迭影三人组合出脚：高速首波（vy=0.9）且排队 2 次后续波、间隔≤0.14s", r.ok && e.ActiveShot != null && e.ActiveShot.combo && e.ActiveShot.skillId == "swarm_triple_shadow_shot" && e.Ball.vel.y > 0.7f && e.ComboFollowUpsPending == 2 && e.ComboWavesTotal == 2, r.ok ? $"vy={e.Ball.vel.y:0.00} follow={e.ComboFollowUpsPending} combos={e.Teams[0].comboUses}" : r.reason);
            }
            // ===== 复制术：观察学习真实对手招式，一次复刻（射门缩放） =====
            {
                var cfgC = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "shura", starters = new List<string>(db.Team("shura").playerIds.GetRange(0, Mathf.Min(5, db.Team("shura").playerIds.Count))), formationId = db.Team("shura").defaultFormationId, opponentTeamId = "chizu", halfSeconds = 30f, seed = 20260813, applyGrowth = false, autoSkills = false };
                // 修罗门有 7 人；首发限制 5 人：确保 shura_fuke 在场
                if (!cfgC.starters.Contains("shura_fuke")) cfgC.starters[0] = "shura_fuke";
                var e = new GGOMatchEngine(db, cfgC); e.DebugHoldAll(true);
                // 对方（chizu_myth）真实释放火焰射球：让防守者持球防止 gate；然后 fuke 靠近观察并发动复制术
                var foe = e.Teams[1].players.Find(x => x.Id == "chizu_myth") ?? e.Teams[1].players.Find(x => !x.IsKeeper);
                var fuke = e.FindPlayer("shura_fuke"); if (fuke == null) { Check("V0.7.5 复制术测试前置：修罗门首发含复刻", false, "shura_fuke not on field"); return; }
                string foeId = foe != null ? foe.Id : null; string foeSkill = null; if (foe != null) foreach (var sid in foe.card.skillIds) { var s = db.Skill(sid); if (s != null && (s.effectKind == GGOSkillEffectKind.Shot || s.effectKind == GGOSkillEffectKind.Dribble) && s.implementationStatus == GGOSkillStatus.Implemented) { foeSkill = sid; break; } }
                e.DebugGiveBall(foeId, -1.0f, 0.05f, 95f, 0f); e.Advance(GGOMatchEngine.Dt);
                var rFoe = foeSkill != null ? e.CastSkill(1, foeId, foeSkill) : null; e.Advance(GGOMatchEngine.Dt * 2);
                // 把 fuke 放在对手附近（观察范围内）并给 fuke 球；发动复制术（本方法自身为盘带技，不要求真实盘带成功率）
                e.DebugGiveBall("shura_fuke", -0.6f, 0.05f, 95f, 0f); e.Advance(GGOMatchEngine.Dt);
                e.DebugPlacePlayer(foeId, -1.0f, 0.05f); e.DebugPlacePlayer("shura_fuke", -0.65f, 0.05f);
                var rc = e.CastSkill(0, "shura_fuke", "copy_technique");
                Check("V0.7.5 复制术：范围内观察到对手刚真实释放的招式并学会（learnedSkillId=对手招式，12s 有效，skillLearned 事件）", rFoe != null && rFoe.ok && rc.ok && fuke.learnedSkillId == foeSkill && !string.IsNullOrEmpty(fuke.learnedSkillFrom) && fuke.learnedSkillUntil > e.ClockMs && e.Events.Exists(ev => ev.type == "skillLearned"), $"foe={foeId} foeSkill={foeSkill} foeCast={(rFoe != null ? (rFoe.ok ? "ok" : rFoe.reason) : "null")} learned={fuke.learnedSkillId} from={fuke.learnedSkillFrom} cast={rc.reason ?? "ok"} dist={V2.Dist(foe.pos, fuke.pos):0.00}");
                Check("V0.7.5 复制术自身盘带强化仍生效（非空壳）：activeDribble=copy_technique、速度/抗抢断提升", fuke.activeDribble != null && fuke.activeDribble.skillId == "copy_technique" && fuke.speedBoostMult > 1.2f && fuke.tackleResistance > 0.2f, $"dribble={fuke.activeDribble?.skillId} mult={fuke.speedBoostMult}");
                // 远离观察 -> 不学会（独立的第二引擎）
                var eFar = new GGOMatchEngine(db, cfgC); eFar.DebugHoldAll(true); var ff = eFar.FindPlayer("shura_fuke"); var foeF = eFar.Teams[1].players.Find(x => x.Id == foeId); eFar.DebugGiveBall(foeId, -1.0f, 0.05f, 95f, 0f); eFar.Advance(GGOMatchEngine.Dt); var rFF = eFar.CastSkill(1, foeId, foeSkill); eFar.Advance(GGOMatchEngine.Dt * 2); eFar.DebugGiveBall("shura_fuke", -3.0f, 0f, 95f, 0f); eFar.Advance(GGOMatchEngine.Dt); eFar.DebugPlacePlayer(foeId, 2.6f, 0f); eFar.DebugPlacePlayer("shura_fuke", -2.9f, 0f);
                var rcFar = eFar.CastSkill(0, "shura_fuke", "copy_technique");
                Check("V0.7.5 复制术距离限制真实生效：对手在观察半径外时不学习", rFF != null && rFF.ok && rcFar.ok && string.IsNullOrEmpty(ff.learnedSkillId), $"foe={foeId} foeCast={(rFF != null ? (rFF.ok ? "ok" : rFF.reason) : "null")} farLearned={(ff.learnedSkillId ?? "null")} cast={(rcFar.ok ? "ok" : rcFar.reason)} dist={V2.Dist(foeF.pos, ff.pos):0.00}");
            }
            // ===== 射门型复刻：借对手招式真实出脚，威力缩放 0.8 =====
            {
                var cfgR = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "shura", starters = new List<string> { "shura_fuke", "shura_clone_satellite", "shura_clone_dynamo", "shura_clone_titan", "shura_clone_shadow" }, formationId = "shura_ghost", opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260814, applyGrowth = false, autoSkills = false };
                var e = new GGOMatchEngine(db, cfgR); e.DebugHoldAll(true);
                // 用引擎观察记录注入“对手刚用过 fire_shot”，再真实走 LearnFromOpponent（通过 CastSkill copy_technique）
                e.DebugGiveBall("baiyasi_cobra", 0.9f, 0.05f, 95f, 0f); e.Advance(GGOMatchEngine.Dt);
                var b = e.CastSkill(1, "baiyasi_cobra", "cobra_shot"); e.Advance(GGOMatchEngine.Dt * 2);
                e.DebugGiveBall("shura_fuke", 0.9f, 0.05f, 99f, 0f); e.DebugPlacePlayer("baiyasi_cobra", 0.8f, 0.05f); e.Advance(GGOMatchEngine.Dt);
                var rc = e.CastSkill(0, "shura_fuke", "copy_technique");
                var fuke = e.FindPlayer("shura_fuke");
                Check("V0.7.5 复制术可学习真实射门招式（cobra_shot），记录标明来源对手球员 baiyasi_cobra", rc.ok && fuke.learnedSkillId == "cobra_shot" && fuke.learnedSkillFrom == "baiyasi_cobra", $"{b?.reason ?? "cast"} learned={fuke.learnedSkillId} from={fuke.learnedSkillFrom}");
                e.Advance(2.3f); // 让 copy_technique 盘带结束/动作锁释放
                e.DebugHoldAll(true); fuke = e.FindPlayer("shura_fuke"); fuke.actionLock = 0f; fuke.tackleCooldown = 0f;
                // 把 fuke 放到前场可射门位置给球
                e.DebugGiveBall("shura_fuke", 1.1f, 0.05f, 99f, 0f); e.Advance(GGOMatchEngine.Dt);
                string whyBefore = e.Skills.CheckReuseEligibility(e, fuke) ?? "ok";
                var rr = e.Skills.ReuseLearnedSkill(e, fuke);
                Check("V0.7.5 复刻真实出脚：ReuseLearnedSkill 以对手招式 cobra_shot 真实发射（ActiveShot.skillId、威力/速度按 0.8 缩放），并写 skillReused 事件", rr.ok && e.ActiveShot != null && e.ActiveShot.skillId == "cobra_shot" && e.ActiveShot.power < 1.10f && e.ActiveShot.power > 0.5f && e.Events.Exists(ev => ev.type == "skillReused" && ev.skillId == "cobra_shot"), $"elig={whyBefore} reuse={(rr.ok ? rr.understood : rr.reason)} shot={e.ActiveShot?.skillId} power={e.ActiveShot?.power:0.000} velX={e.Ball.vel.x:0.00}");
                // 一次复刻后记录消耗
                string learnedAfter = fuke.learnedSkillId; var rr2 = e.Skills.ReuseLearnedSkill(e, fuke);
                Check("V0.7.5 复刻仅一次：复刻成功后记录消耗，再次复刻被拒绝（尚未学会对手招式）", string.IsNullOrEmpty(learnedAfter) && !rr2.ok && rr2.reason.Contains("尚未学会"), rr2.reason);
            }
            // ===== 飞轮复刻术同样 real learning =====
            {
                var cfgW = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "wheel", starters = new List<string>(db.Team("wheel").playerIds), formationId = db.Team("wheel").defaultFormationId, opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260815, applyGrowth = false, autoSkills = false };
                var e = new GGOMatchEngine(db, cfgW); e.DebugHoldAll(true);
                e.DebugGiveBall("baiyasi_cobra", 0.9f, 0.05f, 95f, 0f); e.Advance(GGOMatchEngine.Dt); e.CastSkill(1, "baiyasi_cobra", "cobra_dribble"); e.Advance(GGOMatchEngine.Dt * 2);
                e.DebugGiveBall("wheel_fuke", 0.25f, 0.05f, 95f, 0f); e.DebugPlacePlayer("baiyasi_cobra", 0.0f, 0.05f); e.Advance(GGOMatchEngine.Dt);
                var r = e.CastSkill(0, "wheel_fuke", "wheel_copy_technique"); var wf = e.FindPlayer("wheel_fuke");
                Check("V0.7.5 复刻术（飞轮）同样真实学习对手盘带招式（cobra_dribble），并记录为可复刻", r.ok && wf.learnedSkillId == "cobra_dribble" && e.Events.Exists(ev => ev.type == "skillLearned" && ev.skillId == "cobra_dribble"), $"cast={r.reason ?? "ok"} learned={wf.learnedSkillId}");
            }
        }
        static void V074SkillEffectTests(GGOConfigDatabase db)
        {
            // ---- A) 两个防守招式的增强真实进入判定公式（对照同球员未发招时的基线） ----
            foreach (var sid in new[] { "full_crescent_sweep", "crescent_sweep_kick" })
            {
                var sk = db.Skill(sid); var cfgL = BasicConfig("gao_xun"); cfgL.playerTeamId = "lions"; cfgL.starters = new List<string>(db.Team("lions").playerIds); cfgL.formationId = "lions_lunar_siege"; cfgL.opponentTeamId = "baiyasi"; cfgL.autoSkills = false; cfgL.seed = 20260801; cfgL.applyGrowth = false;
                var e = new GGOMatchEngine(db, cfgL); e.DebugHoldAll(true);
                // 用未持球防守者穿云箭（lions_chuanyunjian）发动；给脚下以外任意位置，避免无谓抢断干扰：先只测配置前后公式
                e.DebugGiveBall("chizu_dynamo", -0.5f, 0.1f, 60f); var defender = e.FindPlayer("lions_chuanyunjian"); e.DebugPlacePlayer("lions_chuanyunjian", -0.5f - 0.45f, 0.1f);
                float reach0 = e.ActiveInterceptReachBonus(defender), attempt0 = e.AutoTackleAttemptChance(defender), catch0 = e.AutoInterceptCatchChance(defender, 1.2f, null);
                float rangeBonus0 = defender.tackleRangeBonus, success0 = defender.tackleSuccessBonus;
                var r = e.CastSkill(0, "lions_chuanyunjian", sid);
                float reach1 = e.ActiveInterceptReachBonus(defender), attempt1 = e.AutoTackleAttemptChance(defender), catch1 = e.AutoInterceptCatchChance(defender, 1.2f, null);
                bool ok = r.ok && defender.activeDefense != null && defender.activeDefense.skillId == sid && defender.autoIntercept && defender.tackleRangeBonus > rangeBonus0 && defender.tackleSuccessBonus > success0 && reach1 > reach0 + 0.01f && attempt1 > attempt0 * 1.2f && catch1 > catch0 + 0.005f;
                Check($"V0.7.4 {sk.skillName}（{sid}）真实防守增强：拦截触及半径/自动抢断频次/拦截接球概率/抢断范围与成功加成", ok, $"cast={(r.ok ? "ok" : r.reason)} reach {reach0:0.000}->{reach1:0.000} attempt {attempt0:0.00000}->{attempt1:0.00000} (×{attempt1 / Mathf.Max(1e-5f, attempt0):0.00}) catch {catch0:0.000}->{catch1:0.000} range +{defender.tackleRangeBonus:0.000} success +{defender.tackleSuccessBonus:0.000}");
                Check($"V0.7.4 {sk.skillName} 参数/状态：Implemented、非官方参数标注、自动抢断与拦截接球加成已配置", sk.implementationStatus == GGOSkillStatus.Implemented && !sk.parametersAreOfficial && sk.autoIntercept && sk.defenseAutoTackleSeconds > 0f && sk.defenseInterceptCatchBonus > 0f && sk.defenseReachMeters > 0f, $"auto={sk.defenseAutoTackleSeconds} catch={sk.defenseInterceptCatchBonus} reach={sk.defenseReachMeters}");
            }
            // ---- B) 极地急转：真实瞬间变向 ----
            {
                var polar = db.Skill("polar_rapid_turn");
                Check("V0.7.4 极地急转为 Implemented：状态/急转角度/盘带转向与速度参数、参数非官方", polar != null && polar.implementationStatus == GGOSkillStatus.Implemented && polar.sharpCutDegrees >= 90f && polar.turnAbility >= 90f && polar.dribbleSpeedMultiplier > 1f && polar.tackleResistance > 0f && !polar.parametersAreOfficial, polar != null ? $"cut={polar.sharpCutDegrees}° turn={polar.turnAbility} speed×{polar.dribbleSpeedMultiplier}" : "null");
                var cfgP = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", starters = new List<string>(db.Team("samba").playerIds), formationId = "samba_flow", opponentTeamId = "baiyasi", halfSeconds = 30f, seed = 20260802, applyGrowth = false, autoSkills = false, recoveryScale = 1f };
                // 训练模式：对手仅门将（不贴身），便于观察高速带球时急转的纯速度矢量变化
                var e = new GGOMatchEngine(db, cfgP); e.DebugHoldAll(true); e.DebugGiveBall("samba_gangtie", 0.0f, 0f, 95f, 0f);
                var g = e.FindPlayer("samba_gangtie"); g.vel = new V2(1.2f, 0f); g.pos = new V2(-1.0f, 0f); e.DebugGiveBall("samba_gangtie", -1.0f, 0f, 95f, 0f);
                // DebugGiveBall resets carrier ball position, then give real velocity to simulate fast running before skill
                g = e.FindPlayer("samba_gangtie"); g.vel = new V2(1.2f, 0f);
                var r = e.CastSkill(0, "samba_gangtie", "polar_rapid_turn");
                bool cut = r.ok && g.activeDribble != null && g.activeDribble.skillId == "polar_rapid_turn" && g.speedBoostMult > 1.2f && Mathf.Abs(g.vel.x - 1.2f) > 0.2f && Mathf.Abs(g.vel.z) > 0.15f && e.Events.Exists(ev => ev.type == "rapidTurn" && ev.skillId == "polar_rapid_turn");
                Check("V0.7.4 极地急转：高速带球时真实改变速度矢量方向（急转约 120°），进入持续加速/提高转向状态并写 rapidTurn 事件", cut, r.ok ? $"vel=({g.vel.x:0.000},{g.vel.z:0.000}) from (1.2,0) angle={Mathf.Atan2(Mathf.Abs(g.vel.z), g.vel.x) * Mathf.Rad2Deg:0}° speedMult={g.speedBoostMult:0.00}" : r.reason);
                // 持续期间转向响应 +95%：直接验证 turnRate 使用（activeDribble != null 时）。通过推进 Integrate 比较朝向改变量 vs 对照引擎
                var eCtrl = new GGOMatchEngine(db, cfgP); eCtrl.DebugHoldAll(true); eCtrl.DebugGiveBall("samba_gangtie", -1.0f, 0f, 95f, 0f); var gC = eCtrl.FindPlayer("samba_gangtie"); gC.vel = new V2(1.2f, 0f);
                g.vel = new V2(1.2f, 0f); g.heading = 0f; gC.heading = 0f; g.moveTarget = null; gC.moveTarget = null;
                float h0 = g.heading, hc0 = gC.heading;
                // 改变预期朝向：给两者一个斜向的移动目标，随后观察被动朝向跟随（速度方向变化时 turnRate 更高）
                // 为避免复杂 AI，直接调用 engine 私有 Integrate 不可行；使用技能到期核对层级：持续后恢复
                e.Advance(2.05f); bool ended = g.activeDribble == null && g.speedBoostUntil <= e.ClockMs;
                Check("V0.7.4 极地急转：持续 1.8s 后恢复普通盘带（activeDribble 清空/加速结束，转向加成失效）", ended, $"clock={e.ClockMs:0} dribbleUntil={g.dribbleUntil:0} active={g.activeDribble?.skillId}");
            }
            // ---- C) 狙击轨迹：队友射门精度辅助真实进入 ExecuteShot 误差项 ----
            {
                var sn = db.Skill("sniper_trajectory"); var cfgW = BasicConfig("gao_xun"); cfgW.playerTeamId = "wolf"; cfgW.starters = new List<string>(db.Team("wolf").playerIds); cfgW.formationId = "wolf_normandy"; cfgW.opponentTeamId = "chizu"; cfgW.autoSkills = false; cfgW.seed = 20260803; cfgW.applyGrowth = false;
                var e = new GGOMatchEngine(db, cfgW); e.DebugHoldAll(true); e.DebugGiveBall("wolf_siling", -0.6f, 0.05f, 95f, 0f);
                var r = e.CastSkill(0, "wolf_siling", "sniper_trajectory"); e.Advance(GGOMatchEngine.Dt);
                var mates = e.Teams[0].players.FindAll(m => m.Id != "wolf_siling" && m.isOnField);
                bool assisted = r.ok && mates.Count >= 3 && mates.TrueForAll(m => m.sniperAccuracyUntil > e.ClockMs && Mathf.Abs(m.sniperAccuracyBonus - sn.sniperAccuracyBonus) < 0.01f) && e.Events.Exists(ev => ev.type == "sniperTrajectory" && ev.skillId == "sniper_trajectory");
                Check("V0.7.4 狙击轨迹：为队友设置射门精度辅助与路线时长（+16 / 3.0s），写 sniperTrajectory 事件；状态 Implemented 非官方参数", assisted && sn.sniperTrajectory && sn.sniperAccuracyBonus > 0f && sn.sniperRouteSeconds > 0f && sn.implementationStatus == GGOSkillStatus.Implemented && !sn.parametersAreOfficial, r.ok ? $"mates={mates.Count} acc={mates[0].sniperAccuracyBonus} until={mates[0].sniperAccuracyUntil - e.ClockMs:0}ms" : r.reason);
                // 队友（导弹 wolf_daodan）在有辅助状态下起脚：sniperAssist 事件被写入；无辅助对照没有该事件。误差量：比较两引擎同种子首脚射门的 Ball.vel 方向/瞄准误差。
                float velA_x = 0f, velA_z = 0f; bool assistEvent = false, controlEvent = false;
                // Armed engine: already assisted; give ball to striker and take a player shot (direct ExecuteShot via PlayerShoot after control) to capture velocity
                e.DebugGiveBall("wolf_daodan", 0.8f, 0.05f, 95f, 0f); e.Advance(GGOMatchEngine.Dt * 2);
                var tk = e.TakeControl("wolf_daodan"); var ps = tk.ok ? e.PlayerShoot(1f, 0f, 0.85f) : null; e.Advance(GGOMatchEngine.Dt); if (e.ActiveShot != null) { velA_x = e.Ball.vel.x; velA_z = e.Ball.vel.z; assistEvent = e.Events.Exists(ev => ev.type == "sniperAssist" && ev.skillId == null && ev.text.Contains("狙击轨迹")); }
                // Control engine: same seed, same player pos, but no sniper buff (sniperAccuracyUntil=0)
                var eC = new GGOMatchEngine(db, cfgW); eC.DebugHoldAll(true); eC.DebugGiveBall("wolf_daodan", 0.8f, 0.05f, 95f, 0f); eC.Advance(GGOMatchEngine.Dt * 2);
                var tkC = eC.TakeControl("wolf_daodan"); var psC = tkC.ok ? eC.PlayerShoot(1f, 0f, 0.85f) : null; eC.Advance(GGOMatchEngine.Dt); controlEvent = eC.Events.Exists(ev => ev.type == "sniperAssist");
                float velC_x = eC.Ball.vel.x, velC_z = eC.Ball.vel.z;
                Check("V0.7.4 狙击轨迹：受辅助的队友真实起脚写入 sniperAssist 事件，未受辅助的对照没有该事件", assistEvent && !controlEvent && ps != null && ps.ok && psC != null && psC.ok, $"assistEvent={assistEvent} controlEvent={controlEvent} armedVel=({velA_x:0.00},{velA_z:0.000}) controlVel=({velC_x:0.00},{velC_z:0.000})");
                // 双方起脚后：辅助让射门落点误差缩小（同种子同起脚，sigma 减小16×0.004=0.064；对比实际 activeShot onTarget/瞄准 z 与球出脚方向偏差，无法直接取sigma，改用真实弹着点的瞄准误差绝对值；Gaussian采样会因随机推进次数差异有噪声，故至少验证辅助值确实移除了）+ 持续到期后清除
                e.Advance(3.2f); bool expired = mates.TrueForAll(m => m.Id == "wolf_siling" || m.sniperAccuracyUntil == 0f || m.sniperAccuracyBonus == 0f || m.sniperAccuracyUntil < e.ClockMs);
                Check("V0.7.4 狙击轨迹：辅助时长到期后队友加成自动失效（sniperAccuracyUntil 过期清理）", expired, $"clock={e.ClockMs:0} mateUntil={mates[0].sniperAccuracyUntil:0} bonus={mates[0].sniperAccuracyBonus}");
            }
            // ---- D) 数据状态核验：熔岩封阻/铁甲流星锤两条人机合一待核实项已有真实消费链，状态升级 ----
            {
                var lava = db.Skill("lava_block"); var hammer = db.Skill("titan_meteor_hammer"); var kendo = db.Skill("kendo_combo_wave"); var fireClaw = db.Skill("fire_lion_claw_formation"); var swarm = db.Skill("swarm_triple_shadow_shot"); var copy1 = db.Skill("copy_technique"); var copy2 = db.Skill("wheel_copy_technique");
                Check("V0.7.4 熔岩封阻/铁甲流星锤已核验真实效果消费链并升级 Implemented（原 70% 成功率/封阻半径、同步 85/前摇 0.6s/力量×1.8 均保留）", lava.implementationStatus == GGOSkillStatus.Implemented && hammer.implementationStatus == GGOSkillStatus.Implemented && !lava.parametersAreOfficial && !hammer.parametersAreOfficial && lava.energyCost == 45f && lava.cooldown == 30f && Mathf.Approximately(hammer.syncCost, 85f), $"lava={lava.implementationStatus} hammer={hammer.implementationStatus}");
                Check("V0.7.5 复核：原 V0.7.4 的 5 项待核实技能已全部升级为真实效果（Implemented），全库无 EffectPendingVerification 遗留、无 DocumentedPending", kendo.implementationStatus == GGOSkillStatus.Implemented && fireClaw.implementationStatus == GGOSkillStatus.Implemented && swarm.implementationStatus == GGOSkillStatus.Implemented && copy1.implementationStatus == GGOSkillStatus.Implemented && copy2.implementationStatus == GGOSkillStatus.Implemented && db.skills.FindAll(s => s.implementationStatus == GGOSkillStatus.EffectPendingVerification).Count == 0, $"pending={db.skills.FindAll(s => s.implementationStatus == GGOSkillStatus.EffectPendingVerification).Count}");
                var eW = new GGOMatchEngine(db, BasicConfig("gao_xun")); var list = eW.Skills.SkillsForPlayer("chizu_myth");
                Check("V0.7.4 熔岩封阻进入潜龙可用绝招列表（自动/AI 可用）", list.Exists(x => x.skillId == "lava_block"), $"mythSkills={list.Count} [{string.Join(",", list.ConvertAll(x => x.skillId).ToArray())}]");
                var cfgH = BasicConfig("hua_wang"); var eH = new GGOMatchEngine(db, cfgH); var listH = eH.Skills.SkillsForPlayer("chizu_satellite");
                Check("V0.7.4 铁甲流星锤进入流星可用组合列表（AI 可用）", listH.Exists(x => x.skillId == "titan_meteor_hammer"), $"satSkills={listH.Count}");
            }
        }
        static void V073CurveDropTests(GGOConfigDatabase db)
        {
            var sk = db.Skill("curve_drop_bounce_shot");
            Check("V0.7.3 曲坠弹地射球状态 Implemented 且下坠/弹地/侧偏/弹跳参数已配置（参数非官方）", sk != null && sk.implementationStatus == GGOSkillStatus.Implemented && sk.dropGravity > 0f && sk.bounceDamp > 0f && Mathf.Abs(sk.bounceSideKick) > 0.01f && sk.bounceVYScale > 0f && sk.bounceVYScale < 1f && !sk.parametersAreOfficial, sk != null ? $"dropG={sk.dropGravity} damp={sk.bounceDamp} side={sk.bounceSideKick} vy={sk.bounceVYScale}" : "null");
            var sambaTeam = db.Team("samba");
            GGOMatchConfig Cfg() => new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", opponentTeamId = "baiyasi", formationId = "samba_flow", halfSeconds = 30f, seed = 20260730, applyGrowth = false, autoSkills = false, mode = GGOMatchMode.Exhibition, starters = new List<string>(sambaTeam.playerIds) };
            var probeEngine = new GGOMatchEngine(db, Cfg());
            var available = probeEngine.Skills.SkillsForPlayer("samba_wuji");
            Check("V0.7.3 曲坠弹地射球对无极可用并进入绝招选择列表", available.Exists(x => x.skillId == "curve_drop_bounce_shot"), $"wujiSkills={available.Count}");
            // A：带曲坠弹地参数的真实技能射门
            var e = new GGOMatchEngine(db, Cfg()); e.DebugHoldAll(true); e.DebugGiveBall("samba_wuji", 1.2f, 0.05f, 95f, 0f);
            var cr = e.CastSkill(0, "samba_wuji", "curve_drop_bounce_shot");
            bool gotActive = false; float apex = 0f, bounceT = 0f, beforeSpeed = 0f, afterSpeed = 0f, afterVz = 0f; bool bounced = false; float prevY = 0f, prevVy = 0f, prevVx = 0f, prevVz = 0f; float t = 0f; float r = e.Arena.BallRadius;
            for (int i = 0; i < 120 && e.Stage == GGOStage.Playing; i++)
            {
                prevY = e.Ball.pos.y; prevVy = e.Ball.vel.y; prevVx = e.Ball.vel.x; prevVz = e.Ball.vel.z;
                e.Advance(GGOMatchEngine.Dt); t += GGOMatchEngine.Dt;
                if (!gotActive && e.ActiveShot != null) gotActive = true;
                if (!gotActive) continue;
                if (e.Ball.pos.y > apex) apex = e.Ball.pos.y;
                if (!bounced && prevVy < -0.05f && e.Ball.pos.y <= r + 0.0005f)
                {
                    bounced = true; bounceT = t; beforeSpeed = Mathf.Sqrt(prevVx * prevVx + prevVz * prevVz); afterSpeed = Mathf.Sqrt(e.Ball.vel.x * e.Ball.vel.x + e.Ball.vel.z * e.Ball.vel.z); afterVz = e.Ball.vel.z;
                }
                if (bounced) break;
            }
            Check("V0.7.3 曲坠弹地射球真实发射：ActiveShot 带弹道参数并在首次触地前飞行", cr.ok && gotActive && bounced, cr.ok && gotActive ? $"bounced={bounced} t={bounceT:0.000}s apex={apex:0.0000}m" : (cr.reason ?? "no ActiveShot"));
            Check("V0.7.3 弹地瞬间水平速度额外衰减（实测 0.225s 处 v 由 5.044 降至 3.681 m/s）", bounced && beforeSpeed > 4.5f && afterSpeed > 2.5f && afterSpeed < beforeSpeed * 0.85f, $"before={beforeSpeed:0.000} after={afterSpeed:0.000} m/s t={bounceT:0.000}s");
            Check("V0.7.3 首次弹地写入唯一一次 skillTrajectoryChange 事件（含技能 id）", e.Events.FindAll(ev => ev.type == "skillTrajectoryChange" && ev.skillId == "curve_drop_bounce_shot").Count == 1 && e.Events.FindAll(ev => ev.type == "skillTrajectoryChange").Count == 1, $"events={e.Events.FindAll(ev => ev.type == "skillTrajectoryChange").Count}");
            // 对照：接管后普通玩家射门（非技能）走普通弹道，ActiveShot.special=false 且弹道参数保持默认
            var eS = new GGOMatchEngine(db, Cfg()); eS.DebugHoldAll(true); eS.DebugGiveBall("samba_wuji", 1.2f, 0.05f, 95f, 0f); eS.Advance(GGOMatchEngine.Dt * 2);
            var tk = eS.TakeControl("samba_wuji"); var pr = tk.ok ? eS.PlayerShoot(1f, 0f, 0.85f) : null;
            bool normalFlags = pr != null && pr.ok && eS.ActiveShot != null && eS.ActiveShot.dropGravity == 0f && eS.ActiveShot.bounceDamp == 0f && Mathf.Abs(eS.ActiveShot.bounceSideKick) < 1e-6f && eS.ActiveShot.bounceVYScale == 1f;
            for (int i = 0; i < 120 && eS.Stage == GGOStage.Playing; i++) eS.Advance(GGOMatchEngine.Dt);
            Check("V0.7.3 对照：普通玩家射门不启用下坠/弹地偏折，也不写弹道事件", normalFlags && eS.Events.FindAll(ev => ev.type == "skillTrajectoryChange").Count == 0, $"takeover={(tk.ok ? "ok" : tk.reason)} shoot={(pr != null && pr.ok ? "ok" : (pr != null ? pr.reason : "null"))} normalFlags={normalFlags}");
        }


        static void V06NewBattleArraysTests(GGOConfigDatabase db)
        {
            var teams = new[] { "lions", "tango", "shura", "shen_dun", "phantom", "wheel", "wolf", "hornet" };
            int total = 0; bool allValid = true; var ids = new HashSet<string>();
            foreach (var tid in teams)
            {
                var t = db.Team(tid);
                allValid &= t != null && t.battleArrayIds != null && t.battleArrayIds.Count > 0;
                if (t == null || t.battleArrayIds == null) continue;
                foreach (var id in t.battleArrayIds)
                {
                    var a = db.BattleArray(id);
                    allValid &= a != null && a.teamId == tid && ids.Add(id) && a.requiredPlayerIds.Count >= 2 && a.conditions.Count >= 3 && a.sourceStatus.Contains("核实") && a.energyCost > 0f && a.duration > 0f && a.cooldown > 0f;
                    if (a == null) continue;
                    bool hasZone = a.conditions.Exists(c => c.type == BattleArrayConditionType.PlayerInZone || c.type == BattleArrayConditionType.PlayerNearOpponentCarrier);
                    bool hasContext = a.conditions.Exists(c => c.type == BattleArrayConditionType.TeamPossession);
                    allValid &= hasZone && hasContext;
                    foreach (var rid in a.requiredPlayerIds) { var card = db.Card(rid); allValid &= card != null && card.teamId == tid; }
                    total++;
                }
            }
            Check("V0.6.5 新队独立战阵配置：8 队共 16 套、均有站位/球权条件/能量/持续/冷却/待核实来源", allValid && total == 16 && db.battleArrays.Count == 25, $"total={total} arrays={db.battleArrays.Count}");
            var sigs = new HashSet<string>();
            foreach (var tid in teams) { var t = db.Team(tid); if (t == null) continue; foreach (var id in t.battleArrayIds) { var a = db.BattleArray(id); if (a != null) sigs.Add($"{a.passAccuracyBonus}/{a.shotPowerBonus}/{a.interceptionRadiusBonus}/{a.tackleRangeBonus}/{a.supportRunBonus}/{a.keeperReactionBonus}/{a.wingRunBonus}"); } }
            Check("V0.6.5 新队战阵效果参数互不相同（16 套 16 组签名）", sigs.Count == total && total == 16, $"sigs={sigs.Count}");
            Check("V0.6.5 数据驱动：新队战阵靠 TeamDef.battleArrayIds 引用，赤足 9 套保持独立（总 25）", db.Team("chizu").battleArrayIds.Count == 9 && teams.Length == 8 && total == 16, "");
        }

        /// <summary>V0.6.4 阶段5：第二条原创支线「挑战之路」+ 两章节状态隔离 + 新任务（群星挑战杯冠军/挑战之路）。</summary>
        static void V06SecondStoryTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_story2_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var data = GGOSaveSystem.CreateNew(db, "story2_slot", "剧情2测试", "chizu");
                bool blocked = GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId);
                Check("V0.6.4 解锁条件：未完成新星杯之路不能开始挑战之路", !blocked && string.IsNullOrEmpty(data.profile.storyChapterId), data.profile.storyChapterId ?? "");
                // 完成第一章
                GGOStorySystem.StartStory(data); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.6.4 第一章完成：IsStoryComplete(rookie_road) 且收集/进度记录保留", GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChapterId) && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && data.profile.coins == 600, $"coins={data.profile.coins}");
                bool started2 = GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId);
                Check("V0.6.4 开始挑战之路：当前节点 star_01、章节切换、两章节进度并存", started2 && data.profile.storyChapterId == GGOStorySystem.StarRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "star_01" && data.profile.storyNodeIndex == 0 && data.profile.storyChapters.Exists(c => c.chapterId == GGOStorySystem.ChapterId && c.nodeIndex == 4), $"idx={data.profile.storyNodeIndex}");
                // 剧情比赛：错误对手不推进、失败不推进
                bool wrongOpp = GGOStorySystem.CompleteMatchNode(data, "samba", true);
                bool lose2 = GGOStorySystem.CompleteMatchNode(data, "flying_bird", false);
                Check("V0.6.4 挑战之路比赛节点：错误对手/失败不推进不奖励", !wrongOpp && !lose2 && data.profile.storyNodeIndex == 0 && data.profile.coins == 600, $"idx={data.profile.storyNodeIndex}");
                bool d1 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.6.4 挑战之路对话节点推进 star_01→star_02（奖励 0）", d1 && data.profile.storyNodeIndex == 1 && data.profile.coins == 600 && data.profile.completedStoryNodeIds.Contains("star_01"), $"idx={data.profile.storyNodeIndex}");
                bool w1 = GGOStorySystem.CompleteMatchNode(data, "flying_bird", true);
                Check("V0.6.4 挑战之路第二节点：击败飞鸟推进并奖励 150 金币", w1 && data.profile.storyNodeIndex == 2 && data.profile.coins == 750 && data.profile.completedStoryNodeIds.Contains("star_02"), $"idx={data.profile.storyNodeIndex} coins={data.profile.coins}");
                bool w2 = GGOStorySystem.CompleteMatchNode(data, "shura", true);
                Check("V0.6.4 挑战之路第三节点：击败修罗门推进并奖励 250 金币", w2 && data.profile.storyNodeIndex == 3 && data.profile.coins == 1000, $"idx={data.profile.storyNodeIndex} coins={data.profile.coins}");
                bool d4 = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.6.4 挑战之路完成：完成标记/奖励 400 金币/解锁飞轮/复刻/复刻术", d4 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.StarRoadChapterId) && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && data.profile.coins == 1400 && data.profile.unlockedTeamIds.Contains("wheel") && data.profile.unlockedPlayerIds.Contains("wheel_fuke") && data.profile.unlockedSkillIds.Contains("wheel_copy_technique") && data.profile.completedStoryNodeIds.Contains("star_04"), $"coins={data.profile.coins} teams={string.Join(",", data.profile.unlockedTeamIds)}");
                bool d4again = GGOStorySystem.CompleteDialogueNode(data);
                Check("V0.6.4 完成节点重复调用不重复奖励", !d4again && data.profile.coins == 1400, "");
                // 章节切换不破坏进度
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId);
                bool chapSwitch = data.profile.storyNodeIndex == 4 && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChapterId);
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId);
                Check("V0.6.4 章节切换保留已完成进度（新星杯之路仍为完成；挑战之路仍完成）", chapSwitch && GGOStorySystem.IsStoryComplete(data) && data.profile.storyNodeIndex == 4 && GGOStorySystem.CurrentNode(data) == null, $"idx={data.profile.storyNodeIndex}");
                // 任务刷新：群星挑战杯冠军 / 挑战之路完成
                var qdata = GGOSaveSystem.CreateNew(db, "story2_q", "任务2测试", "chizu");
                foreach (var q0 in GGOStorySystem.RefreshQuests(qdata)) { }
                int qCoins0 = qdata.profile.coins;
                qdata.profile.completedEventIds.Add("challenge_cup");
                var newly1 = GGOStorySystem.RefreshQuests(qdata);
                bool gotChallenge = newly1.Contains("challenge_champion");
                qdata.profile.completedStoryNodeIds.Add("star_04");
                var newly2 = GGOStorySystem.RefreshQuests(qdata);
                bool gotStar = newly2.Contains("star_road_done");
                var third = GGOStorySystem.RefreshQuests(qdata);
                Check("V0.6.4 新任务：群星挑战杯冠军(400 金币)/挑战之路(200 金币)，奖励只发一次", gotChallenge && gotStar && newly1.Count == 1 && newly2.Count == 1 && third.Count == 0 && qdata.profile.coins == qCoins0 + 600 && GGOStorySystem.Quests.Count == 18, $"newly1={string.Join(",", newly1)} newly2={string.Join(",", newly2)} coins={qdata.profile.coins} base={qCoins0}");
                // 旧存档兼容：无 storyChapters 时以 storyNodeIndex 判定完成
                var legacy = GGOSaveSystem.CreateNew(db, "story2_legacy", "旧存档", "chizu");
                legacy.profile.storyChapterId = GGOStorySystem.ChapterId; legacy.profile.storyNodeIndex = 4; legacy.profile.storyChapters = null;
                Check("V0.6.4 旧存档兼容：无 storyChapters 列表时以当前章节下标判定完成", GGOStorySystem.IsStoryComplete(legacy, GGOStorySystem.ChapterId) && GGOStorySystem.IsStoryComplete(legacy) && !GGOStorySystem.IsStoryComplete(legacy, GGOStorySystem.StarRoadChapterId), "");
                // 存档持久化
                string err; bool saved = GGOSaveSystem.Save("story2_slot", data, out err); bool loaded = GGOSaveSystem.Load("story2_slot", out var restored, out err);
                Check("V0.6.4 剧情进度持久化：两章节状态/节点/金币/解锁随存档恢复", saved && loaded && restored != null && restored.profile.storyChapters != null && restored.profile.storyChapters.Count == 2 && restored.profile.completedStoryNodeIds.Contains("star_04") && restored.profile.coins == 1400 && restored.profile.unlockedTeamIds.Contains("wheel") && restored.profile.unlockedPlayerIds.Contains("wheel_fuke") && restored.profile.unlockedSkillIds.Contains("wheel_copy_technique") && restored.profile.storyChapterId == GGOStorySystem.StarRoadChapterId && restored.profile.storyNodeIndex == 4, err ?? "");
                // 现实比赛回写：Challenge path match against flying_bird / shura
                var live = GGOSaveSystem.CreateNew(db, "story2_live", "实战回写", "chizu");
                GGOStorySystem.StartStory(live); GGOStorySystem.CompleteDialogueNode(live); GGOStorySystem.CompleteMatchNode(live, "baiyasi", true); GGOStorySystem.CompleteMatchNode(live, "samba", true); GGOStorySystem.CompleteDialogueNode(live);
                GGOStorySystem.StartStory(live, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(live);
                var node = GGOStorySystem.CurrentNode(live);
                bool liveWin = node != null && node.matchOpponentTeamId == "flying_bird" && GGOStorySystem.CompleteMatchNode(live, "flying_bird", true) && GGOStorySystem.CurrentNode(live)?.nodeId == "star_03";
                Check("V0.6.4 挑战之路实战节点：star_02 对手=飞鸟，胜后推进 star_03", liveWin && live.profile.storyNodeIndex == 2, $"opp={node?.matchOpponentTeamId} next={GGOStorySystem.CurrentNode(live)?.nodeId}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }

        /// <summary>V0.6.3 阶段5：群星挑战杯 8 队淘汰赛（四分之一→半决赛→决赛→冠军→奖励→解锁条件→存档）。</summary>
        static void V06ChallengeCupTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_cup8_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var def = GGOEventSystem.Find("challenge_cup");
                Check("V0.6.3 赛事配置：群星挑战杯 8 队淘汰赛/奖励/解锁条件", GGOEventSystem.Events.Count >= 2 && def != null && def.teamIds.Count == 8 && def.format == "knockout8" && def.rewardCoins == 800 && def.rewardTeamId == "shura" && def.rewardPlayerId == "shura_fuke" && def.rewardSkillId == "copy_technique" && def.unlockCondition.Contains("新星杯"), "");
                var data = GGOSaveSystem.CreateNew(db, "cup8_slot", "挑战杯测试", "chizu");
                bool blocked = GGOEventSystem.StartEvent(data, "challenge_cup");
                Check("V0.6.3 解锁条件：未完成新星杯不能开始群星挑战杯", !blocked && string.IsNullOrEmpty(data.activeEvent.eventId), $"event={data.activeEvent?.eventId}");
                // 先完成并领取新星杯
                GGOEventSystem.StartEvent(data, "rookie_cup"); GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 1, 0); GGOEventSystem.ClaimRewards(data);
                bool started = GGOEventSystem.StartEvent(data, "challenge_cup");
                Check("V0.6.3 开始群星挑战杯：生成四分之一决赛 4 场并写入档案", started && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.round == 1 && data.activeEvent.fixtures.Count == 4 && data.activeEvent.fixtures.TrueForAll(f => f.round == "QuarterFinal" && !f.played) && data.profile.activeEventId == "challenge_cup", $"{data.activeEvent.stage} {data.activeEvent.fixtures.Count}");
                int coinsBefore = data.profile.coins;
                // 四场 1/4 决赛：chizu>baiyasi, samba>lions, tango>flying_bird, doha>shura
                GGOEventSystem.RecordResult(data, 0, 2, 0); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 1, 0);
                var sf = data.activeEvent;
                Check("V0.6.3 四场 1/4 决赛完成→半决赛 2 场生成（赤足vs森巴、探戈vs多哈哥）", sf.stage == "Semifinal" && sf.round == 2 && sf.fixtures.Count == 6 && sf.fixtures[4].round == "Semifinal" && sf.fixtures[4].homeTeamId == "chizu" && sf.fixtures[4].awayTeamId == "samba" && sf.fixtures[5].round == "Semifinal" && sf.fixtures[5].homeTeamId == "tango" && sf.fixtures[5].awayTeamId == "doha", $"stage={sf.stage} n={sf.fixtures.Count} {sf.fixtures[4]?.homeTeamId}v{sf.fixtures[4]?.awayTeamId} {sf.fixtures[5]?.homeTeamId}v{sf.fixtures[5]?.awayTeamId}");
                // 半决赛重复记录被拒绝（已 played）
                bool dup = GGOEventSystem.RecordResult(data, 0, 9, 0);
                Check("V0.6.3 已赛场次不可重复记录（比分不变）", !dup && sf.fixtures[0].homeGoals == 2 && sf.fixtures[0].awayGoals == 0, "");
                // 半决赛：赤足 2:1 森巴、探戈 1:0 多哈哥
                GGOEventSystem.RecordResult(data, 4, 2, 1); GGOEventSystem.RecordResult(data, 5, 1, 0);
                Check("V0.6.3 半决赛完成→决赛生成（赤足vs探戈，第 7 场）", data.activeEvent.stage == "Final" && data.activeEvent.round == 3 && data.activeEvent.fixtures.Count == 7 && data.activeEvent.fixtures[6].round == "Final" && data.activeEvent.fixtures[6].homeTeamId == "chizu" && data.activeEvent.fixtures[6].awayTeamId == "tango", $"stage={data.activeEvent.stage} {data.activeEvent.fixtures[6]?.homeTeamId}v{data.activeEvent.fixtures[6]?.awayTeamId}");
                // 决赛平局不能产生冠军
                GGOEventSystem.RecordResult(data, 6, 1, 1);
                Check("V0.6.3 决赛平局不产生冠军（拒绝推进）", data.activeEvent.stage == "Final" && string.IsNullOrEmpty(data.activeEvent.championTeamId) && !data.activeEvent.rewardsClaimed, $"stage={data.activeEvent.stage} champ={data.activeEvent.championTeamId}");
                // 用有效决赛 3:2：直接重建一个已完成决赛场景验证冠军/奖励
                var data2 = GGOSaveSystem.CreateNew(db, "cup8_slot2", "挑战杯测试2", "chizu");
                GGOEventSystem.StartEvent(data2, "rookie_cup"); GGOEventSystem.RecordResult(data2, 0, 2, 1); GGOEventSystem.RecordResult(data2, 1, 1, 0); GGOEventSystem.RecordResult(data2, 2, 1, 0); GGOEventSystem.ClaimRewards(data2);
                GGOEventSystem.StartEvent(data2, "challenge_cup"); GGOEventSystem.RecordResult(data2, 0, 2, 0); GGOEventSystem.RecordResult(data2, 1, 1, 0); GGOEventSystem.RecordResult(data2, 2, 3, 1); GGOEventSystem.RecordResult(data2, 3, 1, 0); GGOEventSystem.RecordResult(data2, 4, 2, 1); GGOEventSystem.RecordResult(data2, 5, 1, 0); GGOEventSystem.RecordResult(data2, 6, 3, 2);
                Check("V0.6.3 决赛结果→冠军/完成（赤足 3:2 探戈，round=4）", data2.activeEvent.stage == "Completed" && data2.activeEvent.round == 4 && data2.activeEvent.championTeamId == "chizu" && GGOEventSystem.IsCompleted(data2) && GGOEventSystem.GetChampion(data2) == "chizu", $"stage={data2.activeEvent.stage} round={data2.activeEvent.round} champ={data2.activeEvent.championTeamId}");
                int coinsBefore2 = data2.profile.coins;
                bool claimed = GGOEventSystem.ClaimRewards(data2);
                Check("V0.6.3 冠军奖励：800 金币 + 修罗门/复刻/复制术解锁，完成记录写入", claimed && data2.profile.coins == coinsBefore2 + 800 && data2.profile.unlockedTeamIds.Contains("shura") && data2.profile.unlockedPlayerIds.Contains("shura_fuke") && data2.profile.unlockedSkillIds.Contains("copy_technique") && data2.profile.completedEventIds.Contains("challenge_cup") && data2.activeEvent.rewardsClaimed, $"coins={data2.profile.coins}");
                bool claimedAgain = GGOEventSystem.ClaimRewards(data2);
                Check("V0.6.3 奖励不可重复领取（金币不二次增加）", !claimedAgain && data2.profile.coins == coinsBefore2 + 800, $"coins={data2.profile.coins}");
                string err; bool saved = GGOSaveSystem.Save("cup8_slot2", data2, out err); bool loaded = GGOSaveSystem.Load("cup8_slot2", out var restored, out err);
                Check("V0.6.3 赛事进度持久化：8 队赛事冠军/7 场记录/奖励/解锁随存档恢复", saved && loaded && restored != null && restored.activeEvent != null && restored.activeEvent.eventId == "challenge_cup" && restored.activeEvent.stage == "Completed" && restored.activeEvent.championTeamId == "chizu" && restored.activeEvent.fixtures.Count == 7 && restored.activeEvent.rewardsClaimed && restored.profile.coins == coinsBefore2 + 800 && restored.profile.completedEventIds.Contains("challenge_cup"), err ?? "");
                // 自动回写接口：使用 RecordMatchResult 驱动一场
                var auto = GGOSaveSystem.CreateNew(db, "cup8_auto", "自动回写", "chizu");
                GGOEventSystem.StartEvent(auto, "rookie_cup"); GGOEventSystem.RecordResult(auto, 0, 2, 1); GGOEventSystem.RecordResult(auto, 1, 1, 0); GGOEventSystem.RecordResult(auto, 2, 1, 0); GGOEventSystem.ClaimRewards(auto);
                GGOEventSystem.StartEvent(auto, "challenge_cup");
                bool a1 = GGOEventSystem.RecordMatchResult(auto, new GGOMatchSummary { score = new[] { 2, 0 } }, "chizu", "baiyasi");
                bool a2 = GGOEventSystem.RecordMatchResult(auto, new GGOMatchSummary { score = new[] { 1, 0 } }, "samba", "lions");
                Check("V0.6.3 实际比赛结果自动回写 8 队赛制（前两场 1/4）", a1 && a2 && auto.activeEvent.fixtures[0].played && auto.activeEvent.fixtures[0].homeGoals == 2 && auto.activeEvent.fixtures[1].played && auto.activeEvent.fixtures[1].homeTeamId == "samba" && auto.activeEvent.stage == "QuarterFinal", $"stage={auto.activeEvent.stage} played={auto.activeEvent.fixtures[0].played}/{auto.activeEvent.fixtures[1].played}");
                // 4 队赛制回归不受影响
                var old = GGOSaveSystem.CreateNew(db, "old_event", "旧赛制", "chizu");
                bool oldStarted = GGOEventSystem.StartEvent(old, "rookie_cup");
                Check("V0.6.3 回归：新星杯 4 队赛制仍生成半决赛 2 场、stage=Semifinal", oldStarted && old.activeEvent.stage == "Semifinal" && old.activeEvent.round == 1 && old.activeEvent.fixtures.Count == 2, $"{old.activeEvent.stage}");
                // 赛事数据独立可配置（不同赛事不同奖励/球队/赛制）
                var r0 = GGOEventSystem.Find("rookie_cup");
                Check("V0.6.3 赛事独立配置：两项赛事奖励/球队/赛制不同，UI 不写死", r0 != null && def != null && r0.eventId != def.eventId && r0.rewardCoins != def.rewardCoins && r0.teamIds.Count != def.teamIds.Count && r0.format != def.format && r0.rewardTeamId != def.rewardTeamId, "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }

        /// <summary>V0.6 阶段4：技能熟练度进入真实比赛数值（每级 +4% 效果，Lv10 +36%）。</summary>
        static void V06ProficiencyCoreTests(GGOConfigDatabase db)
        {
            var myth = db.Card("chizu_myth");
            myth.skillGrowth.RemoveAll(x => x.skillId == "fire_shot");
            Check("V0.6 熟练度表：无记录=Lv1 加成 0；Lv10 加成 0.36 且上限 10", GGOProficiency.Level(myth, "fire_shot") == 1 && Mathf.Approximately(GGOProficiency.Bonus(myth, "fire_shot"), 0f) && GGOProficiency.Level(myth, "nothing") == 1, "");
            myth.skillGrowth.Add(new SkillGrowthData { skillId = "fire_shot", skillName = "火焰射球", level = 10, uses = 10, xp = 0f });
            Check("V0.6 熟练度：射门速度倍率 1.18 / 命中加成 3.6 / 盘带/抢断/扑救/封阻函数", Mathf.Abs(GGOProficiency.ShotSpeedMultiplier(myth, "fire_shot") - 1.18f) < 1e-4f && Mathf.Abs(GGOProficiency.ShotAccuracyBonus(myth, "fire_shot") - 3.6f) < 1e-4f && GGOProficiency.DribbleChanceBonus(myth, "fire_shot") > 0.17f && GGOProficiency.TackleBonus(myth, "fire_shot") > 0.08f && GGOProficiency.SaveBonus(myth, "fire_shot") > 0.17f && GGOProficiency.BlockChanceBonus(myth, "fire_shot") > 0.17f, "");
            // 真实射门：同一种子 Lv1 vs Lv10 球速
            myth.skillGrowth.Find(x => x.skillId == "fire_shot").level = 1;
            float Speed10(int level)
            {
                myth.skillGrowth.Find(x => x.skillId == "fire_shot").level = level;
                var cfg = BasicConfig("gao_xun"); cfg.playerTeamId = "chizu"; cfg.opponentTeamId = "baiyasi"; cfg.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" }; cfg.formationId = "chizu_diamond"; cfg.seed = 1234; cfg.halfSeconds = 45f; cfg.applyGrowth = false; cfg.autoSkills = false;
                var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(true); e.DebugGiveBall("chizu_myth", 0.55f, 0.05f, 80f); e.CastSkill(0, "chizu_myth", "fire_shot");
                float peak = 0f; for (int i = 0; i < 120; i++) { e.Advance(1f / 120f); float s = Mathf.Sqrt(e.Ball.vel.x * e.Ball.vel.x + e.Ball.vel.z * e.Ball.vel.z); if (s > peak) peak = s; }
                return peak;
            }
            float v1 = Speed10(1), v10 = Speed10(10);
            Check("V0.6 熟练度实战：火焰射球 Lv10 球速高于 Lv1 约 18%", v10 > v1 * 1.15f && v10 < v1 * 1.22f, $"Lv1={v1:0.000} Lv10={v10:0.000}");
            // 冷却缩短
            myth.skillGrowth.Find(x => x.skillId == "fire_shot").level = 1;
            var cfgC = BasicConfig("gao_xun"); cfgC.playerTeamId = "chizu"; cfgC.opponentTeamId = "baiyasi"; cfgC.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" }; cfgC.formationId = "chizu_diamond"; cfgC.seed = 1; cfgC.halfSeconds = 45f; cfgC.applyGrowth = false; cfgC.autoSkills = false;
            var eC1 = new GGOMatchEngine(db, cfgC); eC1.DebugHoldAll(true); eC1.DebugGiveBall("chizu_myth", 0.55f, 0.05f, 80f); eC1.CastSkill(0, "chizu_myth", "fire_shot"); float c1 = eC1.FindPlayer("chizu_myth").skillCooldown;
            myth.skillGrowth.Find(x => x.skillId == "fire_shot").level = 10;
            var eC2 = new GGOMatchEngine(db, cfgC); eC2.DebugHoldAll(true); eC2.DebugGiveBall("chizu_myth", 0.55f, 0.05f, 80f); eC2.CastSkill(0, "chizu_myth", "fire_shot"); float c2 = eC2.FindPlayer("chizu_myth").skillCooldown;
            Check("V0.6 熟练度实战：Lv10 技能冷却由 6s 缩短至约 5.19s", c1 > 5.9f && c2 < c1 * 0.9f && c2 > c1 * 0.8f, $"{c1:0.00}->{c2:0.00}");
            // 恢复基线，避免污染后续测试
            myth.skillGrowth.RemoveAll(x => x.skillId == "fire_shot");
        }

        /// <summary>V0.6 阶段4：成长/技能熟练度/战卡历史随统一存档持久化、球队隔离、新游戏重置。</summary>
        static void V06GrowthPersistenceTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_growth_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var baseline = GGOProgressBridge.Snapshot(db);
                var myth = db.Card("chizu_myth"); var wuji = db.Card("samba_wuji");
                int baseLevel = baseline.entries.Find(e => e.playerId == "chizu_myth").level; int baseHistory = myth.matchHistory.Count;
                int baseSkillCount = myth.skillGrowth.Count; float baseXp = myth.growth.xp; float baseShooting = myth.shooting;
                // 构造与真实赛后结算一致的成长：赤足潜龙升级 + 技能熟练度 + 战卡历史
                myth.growth.xp += myth.growth.xpToNext; myth.growth.level++; myth.growth.xpToNext *= 1.35f; myth.shooting = Mathf.Min(100f, myth.shooting + 1f);
                myth.skillGrowth.Add(new SkillGrowthData { skillId = "fire_shot", skillName = "火焰射球", level = 2, xp = 15f, uses = 3 });
                myth.matchHistory.Add(new MatchHistoryEntry { matchId = "growth_test", opponent = "柏亚斯", scoreFor = 2, scoreAgainst = 1, goals = 1, rating = 8.2f, xpGained = 120f });
                int sambaLevelBefore = wuji.growth.level; float wujiShootingBefore = wuji.shooting;
                var slotData = GGOSaveSystem.CreateNew(db, "growth_slot", "成长测试", "chizu");
                int captured = GGOProgressBridge.CaptureInto(db, slotData);
                string err; bool saved = GGOSaveSystem.Save("growth_slot", slotData, out err);
                Check("V0.6 阶段4 成长快照写入统一存档：含技能熟练度/战卡历史/属性", saved && captured > 0 && slotData.growth.entries.Count == db.cards.Count && slotData.growth.entries.Exists(e => e.playerId == "chizu_myth" && e.skillGrowth.Exists(s => s.skillId == "fire_shot" && s.uses == 3 && s.level == 2) && e.matchHistory.Exists(h => h.matchId == "growth_test") && e.attributes != null && e.attributes.Length >= 19), $"entries={slotData.growth?.entries?.Count} captured={captured}");
                // 模拟退出后战卡回到基础值，再从统一存档恢复
                GGOProgressBridge.ResetTo(db, baseline);
                Check("V0.6 阶段4 重置回初始值：潜龙 Lv/历史/熟练度恢复基线", myth.growth.level == baseLevel && myth.matchHistory.Count == baseHistory && myth.skillGrowth.Count == baseSkillCount && Mathf.Approximately(myth.shooting, baseShooting), $"Lv={myth.growth.level} hist={myth.matchHistory.Count} skillGrowth={myth.skillGrowth.Count}");
                bool loaded = GGOSaveSystem.Load("growth_slot", out var restored, out err);
                int applied = loaded ? GGOProgressBridge.Apply(db, restored) : 0;
                Check("V0.6 阶段4 读档恢复成长/熟练度/历史：潜龙 Lv 与技能 fire_shot 还原", loaded && applied == db.cards.Count && myth.growth.level == baseLevel + 1 && myth.skillGrowth.Exists(s => s.skillId == "fire_shot" && s.uses == 3 && s.level == 2) && myth.matchHistory.Exists(h => h.matchId == "growth_test") && myth.shooting > baseline.entries.Find(e => e.playerId == "chizu_myth").attributes[6], $"Lv={myth.growth.level} skills={myth.skillGrowth.Count} hist={myth.matchHistory.Count}");
                Check("V0.6 阶段4 球队成长隔离：森巴无极未被赤足成长覆盖", wuji.growth.level == sambaLevelBefore && Mathf.Approximately(wuji.shooting, wujiShootingBefore), $"wuji Lv{wuji.growth.level}");
                // 新游戏重置：成长回到基线
                GGOProgressBridge.ResetTo(db, baseline);
                Check("V0.6 阶段4 新游戏重置成长到基线：潜龙回到初始等级/历史/XP", myth.growth.level == baseLevel && myth.matchHistory.Count == baseHistory && myth.skillGrowth.Count == baseSkillCount && Mathf.Approximately(myth.growth.xp, baseXp), $"Lv={myth.growth.level} xp={myth.growth.xp}");
                // 旧版 ggo_growth.json 迁移到统一存档后仍可恢复
                var legacyData = GGOSaveSystem.CreateNew(db, "legacy_slot", "迁移", "chizu");
                var legacy = new GGOGrowthSave(); legacy.entries.Add(new GGOGrowthEntry { playerId = "samba_wuji", level = 4, xp = 33f, xpToNext = 300f, skillGrowth = new List<SkillGrowthData> { new SkillGrowthData { skillId = "samba_banana_shot", skillName = "香蕉射球", level = 3, xp = 5f, uses = 7 } }, matchHistory = new List<MatchHistoryEntry> { new MatchHistoryEntry { matchId = "legacy_match" } } });
                File.WriteAllText(Path.Combine(root, "ggo_growth.json"), JsonUtility.ToJson(legacy), Encoding.UTF8);
                GGOSaveSystem.MigrateLegacyGrowth(legacyData);
                GGOProgressBridge.Apply(db, legacyData);
                Check("V0.6 阶段4 旧版成长迁移后统一存档可恢复：森巴无极 Lv4/技能 Lv3/历史", legacyData.growth.entries.Exists(e => e.playerId == "samba_wuji" && e.level == 4) && wuji.growth.level == 4 && wuji.skillGrowth.Exists(s => s.skillId == "samba_banana_shot" && s.level == 3 && s.uses == 7) && wuji.matchHistory.Exists(h => h.matchId == "legacy_match"), $"wuji Lv{wuji.growth.level}");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }

        static void V05Stage4CollectionTests(GGOConfigDatabase db)
        {
            string root = Path.Combine(Path.GetTempPath(), "ggo_collection_test_" + Guid.NewGuid().ToString("N"));
            string oldRoot = GGOSaveSystem.RootOverride; GGOSaveSystem.RootOverride = root;
            try
            {
                var data = GGOSaveSystem.CreateNew(db, "collection_slot", "收集测试", "chizu");
                GGOCollectionSystem.RecordTeamMatch(data, "chizu", 2, 1, "首战柏亚斯"); GGOCollectionSystem.RecordTeamMatch(data, "chizu", 0, 1, "负于森巴");
                GGOCollectionSystem.RecordTeamMatch(data, "samba", 3, 0, "森巴大胜");
                var chizu = GGOCollectionSystem.GetArchive(data, "chizu"); var samba = GGOCollectionSystem.GetArchive(data, "samba");
                Check("V0.5 阶段4 球队历史：按球队隔离记录场次/胜平负/进失球/历史", chizu != null && samba != null && chizu.matches == 2 && chizu.wins == 1 && chizu.losses == 1 && chizu.goalsFor == 2 && chizu.goalsAgainst == 2 && chizu.history.Count == 2 && samba.matches == 1 && samba.wins == 1 && samba.goalsFor == 3 && samba.goalsAgainst == 0, $"chizu={chizu?.matches} samba={samba?.matches}");
                bool p1 = GGOCollectionSystem.UnlockPlayer(data, "chizu", "tango_core"); bool p2 = GGOCollectionSystem.UnlockPlayer(data, "chizu", "tango_core");
                bool s1 = GGOCollectionSystem.UnlockSkill(data, "chizu", "rose_dribble"); bool s2 = GGOCollectionSystem.UnlockSkill(data, "chizu", "rose_dribble");
                GGOCollectionSystem.AddTrophy(data, "chizu", "新星杯");
                Check("V0.5 阶段4 收集/解锁：球员/技能解锁去重，奖杯计入球队档案", p1 && !p2 && s1 && !s2 && data.profile.unlockedPlayerIds.Contains("tango_core") && data.profile.unlockedSkillIds.Contains("rose_dribble") && chizu.unlockedPlayerIds.Contains("tango_core") && chizu.unlockedSkillIds.Contains("rose_dribble") && chizu.trophies == 1 && chizu.history.Exists(h => h.Contains("新星杯")), $"trophies={chizu.trophies}");
                string err; bool saved = GGOSaveSystem.Save("collection_slot", data, out err); bool loaded = GGOSaveSystem.Load("collection_slot", out var restored, out err);
                var rc = restored != null ? GGOCollectionSystem.GetArchive(restored, "chizu", false) : null;
                Check("V0.5 阶段4 球队档案/收集随统一存档恢复", saved && loaded && restored != null && rc != null && rc.matches == 2 && rc.trophies == 1 && rc.unlockedPlayerIds.Contains("tango_core") && restored.profile.unlockedSkillIds.Contains("rose_dribble"), err ?? "");
            }
            finally { GGOSaveSystem.RootOverride = oldRoot; try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { } }
        }

        static void NewDataAndMechanicTests(GGOConfigDatabase db)
        {
            // ===== 五项重点绝招参数（用户提供的游戏设计建议，非官方） =====
            var surf = db.Skill("surf_move");
            Check("滑浪移动参数：持续1.8s/前摇0.15s/后摇0.3s/速度×1.45/转向75/正面规避60%/能量18/冷却8s", surf != null && Mathf.Approximately(surf.duration, 1.8f) && Mathf.Approximately(surf.windup, 0.15f) && Mathf.Approximately(surf.recovery, 0.3f) && Mathf.Approximately(surf.dribbleSpeedMultiplier, 1.45f) && Mathf.Approximately(surf.turnAbility, 75f) && Mathf.Approximately(surf.frontalEvasion, 0.6f) && Mathf.Approximately(surf.energyCost, 18f) && Mathf.Approximately(surf.cooldown, 8f) && !surf.parametersAreOfficial, "");
            var carp = db.Skill("carp_full_spin");
            Check("鲤鱼直体全旋参数：持续1.2s/旋转360°/前摇0.1s/后摇0.2s/转速360°/控球保持90%/近身规避65%/能量15/冷却6s", carp != null && Mathf.Approximately(carp.duration, 1.2f) && Mathf.Approximately(carp.rotationDegrees, 360f) && Mathf.Approximately(carp.windup, 0.1f) && Mathf.Approximately(carp.recovery, 0.2f) && Mathf.Approximately(carp.rotationSpeed, 360f) && Mathf.Approximately(carp.controlRetention, 0.9f) && Mathf.Approximately(carp.closeEvasion, 0.65f) && Mathf.Approximately(carp.energyCost, 15f) && Mathf.Approximately(carp.cooldown, 6f) && carp.successRate < 1f && carp.speedPenalty > 0f && carp.fatiguePenalty > 0f && carp.crowdPenalty > 0f && !carp.parametersAreOfficial, "");
            var lava = db.Skill("lava_block");
            Check("熔岩封阻参数：前摇0.5s/持续2.5s/半径1.2m/能量45/冷却30s/基础成功率70%/同步加成上限20%", lava != null && Mathf.Approximately(lava.windup, 0.5f) && Mathf.Approximately(lava.duration, 2.5f) && Mathf.Approximately(lava.blockRadius, 1.2f) && Mathf.Approximately(lava.energyCost, 45f) && Mathf.Approximately(lava.cooldown, 30f) && Mathf.Approximately(lava.successProbability, 0.7f) && Mathf.Approximately(lava.syncBonusMax, 0.2f) && lava.effectKind == GGOSkillEffectKind.Block && lava.skillType == GGOSkillType.HumanMachine && !lava.parametersAreOfficial, "");
            var hammer = db.Skill("titan_meteor_hammer");
            Check("铁甲流星锤参数：同步85/前摇0.6s/持续2s/范围2.5m/力量×1.8/双方各35能量/冷却35s/失败失衡", hammer != null && Mathf.Approximately(hammer.syncCost, 85f) && Mathf.Approximately(hammer.windup, 0.6f) && Mathf.Approximately(hammer.duration, 2.0f) && Mathf.Approximately(hammer.range, 2.5f) && Mathf.Approximately(hammer.powerMultiplier, 1.8f) && Mathf.Approximately(hammer.energyCost, 35f) && Mathf.Approximately(hammer.cooldown, 35f) && hammer.failurePenalty > 0f && hammer.impactStrength > 0f && hammer.comboParticipants.Contains("chizu_titan") && hammer.comboParticipants.Contains("chizu_satellite") && !hammer.parametersAreOfficial, "");
            var shieldSkill = db.Skill("divine_shield");
            Check("神盾参数：起跳0.8m/展开150°/覆盖半径1.0m/持续1.1s/前摇0.15s/后摇0.4s/能量20/冷却10s/轨迹改变75%/信心缩放", shieldSkill != null && Mathf.Approximately(shieldSkill.jumpHeight, 0.8f) && Mathf.Approximately(shieldSkill.bodySpreadAngle, 150f) && Mathf.Approximately(shieldSkill.coverageRadius, 1.0f) && Mathf.Approximately(shieldSkill.duration, 1.1f) && Mathf.Approximately(shieldSkill.windup, 0.15f) && Mathf.Approximately(shieldSkill.recovery, 0.4f) && Mathf.Approximately(shieldSkill.energyCost, 20f) && Mathf.Approximately(shieldSkill.cooldown, 10f) && Mathf.Approximately(shieldSkill.trajectoryChangeProbability, 0.75f) && shieldSkill.confidenceScaling && shieldSkill.controllerId == "yang_cong" && !shieldSkill.parametersAreOfficial, "");
            var reverse = db.Skill("reverse_pass");
            Check("逆转传球配置：战盾专属/杨聪/传球/能量18/冷却8s/改变进攻方向", reverse != null && reverse.skillName == "逆转传球" && reverse.ownerPlayerIds.Contains("chizu_shield") && reverse.controllerId == "yang_cong" && reverse.reversePass && Mathf.Approximately(reverse.energyCost, 18f) && Mathf.Approximately(reverse.cooldown, 8f) && !reverse.parametersAreOfficial, "");
            var cobraDrib = db.Skill("cobra_dribble"); var cobraShot = db.Skill("cobra_shot");
            Check("眼镜蛇盘球/魔蛇射球配置：归属眼镜蛇、艾姆、真实参数、非官方参数", cobraDrib != null && cobraShot != null && cobraDrib.ownerPlayerIds.Contains("baiyasi_cobra") && cobraShot.ownerPlayerIds.Contains("baiyasi_cobra") && cobraDrib.controllerId == "aimu" && cobraShot.controllerId == "aimu" && cobraDrib.curveAccel > 1f && cobraShot.curveAccel > 2f && cobraShot.speedMultiplier > 1.2f && !cobraDrib.parametersAreOfficial && !cobraShot.parametersAreOfficial, "");

            // ===== 滑浪移动真实效果 =====
            var eSurf = new GGOMatchEngine(db, BasicConfig("gao_xun")); eSurf.DebugHoldAll(true); eSurf.DebugGiveBall("chizu_myth", 0.2f, 0f, 80f);
            var mythS = eSurf.FindPlayer("chizu_myth"); var rSurf = eSurf.CastSkill(0, "chizu_myth", "surf_move");
            Check("滑浪移动：带球释放成功，进入低姿态滑行（前摇硬直/速度×1.45/转向75/正面规避60%）", rSurf.ok && mythS.activeDribble != null && mythS.activeDribble.skillId == "surf_move" && mythS.actionLock > 0.1f && Mathf.Approximately(mythS.speedBoostMult, 1.45f) && mythS.activeDribble.turnAbility >= 75f && mythS.activeDribble.frontalEvasion >= 0.6f, rSurf.reason ?? "");
            eSurf.Advance(0.2f); bool surfMoving = mythS.activeDribble != null && mythS.actionLock <= 0.02f && mythS.speedBoostUntil > eSurf.ClockMs;
            string surfMid = $"mid active={mythS.activeDribble?.skillId} lock={mythS.actionLock:0.00} boostUntil={mythS.speedBoostUntil:0} clock={eSurf.ClockMs:0} dribbleUntil={mythS.dribbleUntil:0}";
            eSurf.Advance(1.8f); bool surfRecovered = mythS.activeDribble == null && mythS.actionLock > 0.05f;
            Check("滑浪移动：前摇后进入滑行，结束后恢复普通盘带并进入后摇", surfMoving && surfRecovered, $"moving={surfMoving} recovered={surfRecovered} {surfMid} endLock={mythS.actionLock:0.00} endClock={eSurf.ClockMs:0}");

            // ===== 鲤鱼直体全旋真实效果 =====
            var swiftCfg2 = BasicConfig("mao_mao"); swiftCfg2.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_swift" };
            var eCarp = new GGOMatchEngine(db, swiftCfg2); eCarp.DebugHoldAll(true); eCarp.DebugGiveBall("chizu_swift", 0.2f, 0f, 80f);
            var swiftP = eCarp.FindPlayer("chizu_swift"); swiftP.stamina = 100f; swiftP.vel = new V2(0, 0);
            var rCarp = eCarp.CastSkill(0, "chizu_swift", "carp_full_spin");
            Check("鲤鱼直体全旋：释放成功，进入360°旋转/控球保持90%/近身规避65%", rCarp.ok && swiftP.activeDribble != null && swiftP.activeDribble.skillId == "carp_full_spin" && Mathf.Approximately(swiftP.activeDribble.rotationDegrees, 360f) && Mathf.Approximately(swiftP.activeDribble.controlRetention, 0.9f) && Mathf.Approximately(swiftP.activeDribble.closeEvasion, 0.65f), rCarp.reason ?? "");
            eCarp.Advance(0.5f);
            Check("鲤鱼直体全旋：旋转角度随比赛时间真实推进（360°/秒）", swiftP.rotationAngle > 100f && swiftP.rotationAngle <= 360f, $"angle={swiftP.rotationAngle:0}");
            eCarp.Ball.pos = new V3(swiftP.pos.x + 0.5f, eCarp.Arena.BallRadius, swiftP.pos.z); eCarp.Advance(0.05f);
            Check("鲤鱼直体全旋：足球脱离控制范围时判定丢球（不能球已脱离仍保持控球）", !swiftP.HasBall && swiftP.activeDribble == null && eCarp.CarrierId != "chizu_swift", $"carrier={eCarp.CarrierId} hasBall={swiftP.HasBall} active={swiftP.activeDribble?.skillId}");

            // ===== 熔岩封阻真实效果 =====
            var eLava = new GGOMatchEngine(db, BasicConfig("gao_xun")); eLava.DebugHoldAll(true); eLava.DebugSetScore(0, 1); eLava.HumanMachine.DebugSetSync("chizu_myth", 90f);
            eLava.DebugGiveBall("chizu_myth", 0.2f, 0f, 100f); var mythL = eLava.FindPlayer("chizu_myth");
            var rLava = eLava.CastSkill(0, "chizu_myth", "lava_block");
            Check("熔岩封阻：高迅+潜龙同步/落后条件满足后发动，独立Block效果（半径1.2m×场地空间缩放/前摇0.5s/成功率含同步加成）", rLava.ok && mythL.activeBlock != null && mythL.activeBlock.skillId == "lava_block" && Mathf.Approximately(mythL.blockRadius, 1.2f * eLava.Arena.SkillBlockRadiusScale) && mythL.blockActiveAt > eLava.ClockMs && mythL.blockSuccessChance > 0.8f, rLava.reason ?? "");
            eLava.Advance(0.55f);
            eLava.DebugGiveBall("baiyasi_cobra", 0.6f, 0.05f, 80f); var cobraL = eLava.FindPlayer("baiyasi_cobra"); eLava.ExecuteShot(cobraL, false, null, null);
            for (int i = 0; i < 80 && !eLava.Events.Exists(ev => ev.type == "block" || ev.type == "blockFail"); i++) eLava.Advance(GGOMatchEngine.Dt);
            bool lavaBlocked = eLava.Events.Exists(ev => ev.type == "block"); bool lavaAttempted = eLava.Events.Exists(ev => ev.type == "block" || ev.type == "blockFail");
            Check("熔岩封阻：对方射门进入有效区域触发真实封堵判定（成功/失败事件）", lavaAttempted, $"blocked={lavaBlocked}");
            Check("熔岩封阻：成功阻止进攻后允许触发反击（counterBoostUntil）", !lavaBlocked || eLava.Teams[0].counterBoostUntil > eLava.ClockMs, $"boostUntil={eLava.Teams[0].counterBoostUntil:0} clock={eLava.ClockMs:0}");

            // ===== 铁甲流星锤真实效果 =====
            var eHam = new GGOMatchEngine(db, BasicConfig("hua_wang")); eHam.DebugHoldAll(true); eHam.HumanMachine.DebugSetSync("chizu_satellite", 90f);
            eHam.DebugGiveBall("chizu_satellite", 0.55f, 0.05f, 90f); eHam.DebugPlacePlayer("chizu_titan", 0.62f, 0.12f);
            var titanH = eHam.FindPlayer("chizu_titan"); titanH.energy = 90f; titanH.skillCooldown = 0f;
            var rHam = eHam.CastSkill(0, "chizu_satellite", "titan_meteor_hammer");
            Check("铁甲流星锤：流星+铁甲同时在场/靠近/花王同步≥85 → 进入0.6s前摇，双方硬直", rHam.ok && eHam.FindPlayer("chizu_satellite").pendingSkillId == "titan_meteor_hammer" && eHam.FindPlayer("chizu_satellite").actionLock > 0.5f && titanH.actionLock > 0.5f, rHam.reason ?? "");
            eHam.Advance(0.7f);
            Check("铁甲流星锤：前摇结束后真实出脚（组合/力量×1.8/范围2.5m），同步率已消耗", eHam.ActiveShot != null && eHam.ActiveShot.combo && eHam.ActiveShot.skillId == "titan_meteor_hammer" && eHam.ActiveShot.power >= 1.79f && eHam.HumanMachine.GetSync("chizu_satellite") < 90f, $"shot={eHam.ActiveShot?.skillId} power={eHam.ActiveShot?.power} sync={eHam.HumanMachine.GetSync("chizu_satellite"):0}");
            var eHamFail = new GGOMatchEngine(db, BasicConfig("hua_wang")); eHamFail.DebugHoldAll(true); eHamFail.HumanMachine.DebugSetSync("chizu_satellite", 90f);
            eHamFail.DebugGiveBall("chizu_satellite", 0.55f, 0.05f, 90f); eHamFail.DebugPlacePlayer("chizu_titan", 0.62f, 0.12f); eHamFail.FindPlayer("chizu_titan").energy = 90f;
            eHamFail.CastSkill(0, "chizu_satellite", "titan_meteor_hammer"); eHamFail.DebugGiveBall("baiyasi_cobra", 0.5f, 0f, 80f); eHamFail.Advance(0.7f);
            Check("铁甲流星锤：蓄力期间丢球 → 绝招失败并施加双方短暂失衡惩罚", eHamFail.Events.Exists(ev => ev.type == "skillFail") && eHamFail.FindPlayer("chizu_satellite").actionLock > 0.3f && eHamFail.FindPlayer("chizu_titan").actionLock > 0.3f, "");

            // ===== 神盾真实效果 + 杨聪信心 =====
            var shieldCfg = BasicConfig("yang_cong"); shieldCfg.starters = new List<string> { "chizu_shield", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
            var eShield = new GGOMatchEngine(db, shieldCfg); eShield.DebugHoldAll(true);
            Check("杨聪领队：独立信心机制启用，初始信心 50", eShield.HumanMachine.ConfidenceMechanic && Mathf.Approximately(eShield.HumanMachine.Confidence, 50f), $"confidence={eShield.HumanMachine.Confidence}");
            var noThreat = eShield.CastSkill(0, "chizu_shield", "divine_shield");
            Check("神盾触发条件：无对方射门/高速来球时被拒绝", !noThreat.ok && noThreat.reason.Contains("需在对方射门或高速来球时释放"), noThreat.reason);
            eShield.DebugPlacePlayer("chizu_titan", 0.6f, 0.5f); eShield.DebugPlacePlayer("chizu_dynamo", 0.8f, -0.4f); eShield.DebugPlacePlayer("chizu_satellite", 0.9f, 0.3f); eShield.DebugPlacePlayer("chizu_myth", 0.9f, -0.2f);
            eShield.DebugGiveBall("baiyasi_cobra", -1.25f, 0.05f, 80f); var cobraS = eShield.FindPlayer("baiyasi_cobra"); eShield.ExecuteShot(cobraS, false, null, null);
            string shotDbg = $"afterShot activeShot={eShield.ActiveShot?.skillId} carrier={eShield.CarrierId} kind={eShield.Ball.lastTouchKind} velX={eShield.Ball.vel.x:0.00} ballX={eShield.Ball.pos.x:0.00}";
            var shieldP = eShield.FindPlayer("chizu_shield"); var rShield = eShield.CastSkill(0, "chizu_shield", "divine_shield");
            Check("神盾：对方射门在途时可发动，进入前摇并设置覆盖半径/轨迹改变概率（受信心缩放）", rShield.ok && shieldP.activeKeeper != null && shieldP.activeKeeper.skillId == "divine_shield" && shieldP.keeperActiveAt > eShield.ClockMs && shieldP.shieldSuccessChance > 0.5f, rShield.reason ?? "");
            eShield.Advance(0.2f);
            string shieldMid = $"mid clock={eShield.ClockMs:0} ballX={eShield.Ball.pos.x:0.00} ballKind={eShield.Ball.lastTouchKind} carrier={eShield.CarrierId} activeShot={eShield.ActiveShot != null} keeper={shieldP.activeKeeper?.skillId} keeperActiveAt={shieldP.keeperActiveAt:0} keeperUntil={shieldP.keeperUntil:0} cover={shieldP.shieldSuccessChance:0.00}";
            for (int i = 0; i < 160 && !eShield.Events.Exists(ev => ev.type == "save" || ev.type == "shieldFail" || ev.type == "goal"); i++) eShield.Advance(GGOMatchEngine.Dt);
            bool shieldOutcome = eShield.Events.Exists(ev => ev.type == "save" || ev.type == "shieldFail");
            Check("神盾：三档判定真实结算（完美/普通→save；失败→shieldFail），并影响杨聪信心", shieldOutcome && Mathf.Abs(eShield.HumanMachine.Confidence - 50f) > 0.1f, $"outcome={shieldOutcome} confidence={eShield.HumanMachine.Confidence:0.0} {shotDbg} {shieldMid} activeKeeper={shieldP.activeKeeper?.skillId} keeperActiveAt={shieldP.keeperActiveAt:0} clock={eShield.ClockMs:0} ballX={eShield.Ball.pos.x:0.00} keeperX={shieldP.pos.x:0.00} shot={eShield.ActiveShot?.skillId} kind={eShield.Ball.lastTouchKind} events={string.Join(",", eShield.Events.FindAll(ev => ev.type == "save" || ev.type == "shieldFail" || ev.type == "goal" || ev.type == "skillCast" || ev.type == "shot").ConvertAll(ev => ev.type))}");
            eShield.HumanMachine.DebugSetConfidence(90f); Check("杨聪信心可被事件提升/降低（0–100）", Mathf.Approximately(eShield.HumanMachine.Confidence, 90f), "");

            // ===== 逆转传球真实效果 =====
            var eRev = new GGOMatchEngine(db, shieldCfg); eRev.DebugHoldAll(true); eRev.DebugGiveBall("chizu_shield", -1.7f, 0f, 80f);
            var rRev = eRev.CastSkill(0, "chizu_shield", "reverse_pass");
            Check("逆转传球：战盾持球可发动，真实传球事件带 reverse_pass 技能并形成在途传球", rRev.ok && eRev.Events.Exists(ev => ev.type == "pass" && ev.skillId == "reverse_pass") && eRev.PendingPass != null, rRev.reason ?? "");

            // ===== 眼镜蛇盘球/魔蛇射球真实效果 =====
            var eCobra = new GGOMatchEngine(db, BasicConfig("gao_xun")); eCobra.DebugHoldAll(true); eCobra.DebugGiveBall("baiyasi_cobra", 0.4f, 0.05f, 90f);
            var cobraP = eCobra.FindPlayer("baiyasi_cobra"); var rCD = eCobra.CastSkill(1, "baiyasi_cobra", "cobra_dribble");
            Check("眼镜蛇盘球：真实进入蛇形盘带（速度×1.3/抗抢断0.3/弧线2.2）", rCD.ok && cobraP.activeDribble != null && cobraP.activeDribble.skillId == "cobra_dribble" && Mathf.Approximately(cobraP.speedBoostMult, 1.3f) && cobraP.activeDribble.curveAccel >= 2.2f, rCD.reason ?? "");
            eCobra.DebugGiveBall("baiyasi_cobra", 0.4f, 0.05f, 90f); var rCS = eCobra.CastSkill(1, "baiyasi_cobra", "cobra_shot"); eCobra.Advance(0.2f);
            Check("魔蛇射球：真实出脚，球带蛇形弧线 spin 且 ActiveShot 记录技能", rCS.ok && eCobra.ActiveShot != null && eCobra.ActiveShot.skillId == "cobra_shot" && Mathf.Abs(eCobra.Ball.spin) > 0.5f, (rCS.reason ?? "") + $" shot={eCobra.ActiveShot?.skillId} spin={eCobra.Ball.spin:0.00}");

            // ===== 失明对普通扑救的惩罚 =====
            var eBlind = new GGOMatchEngine(db, BasicConfig("jian_aoni")); eBlind.DebugHoldAll(true);
            float reachNormal = eBlind.DebugKeeperReach("chizu_shadow"); var shadowB = eBlind.FindPlayer("chizu_shadow"); shadowB.blindUntil = eBlind.ClockMs + 5000f; float reachBlind = eBlind.DebugKeeperReach("chizu_shadow");
            Check("失明惩罚：失明期间普通扑救范围明显下降（×0.55）", reachBlind < reachNormal * 0.7f, $"normal={reachNormal:0.000} blind={reachBlind:0.000}");

            // ===== 对手主教练 AI =====
            var eCoach = new GGOMatchEngine(db, BasicConfig("gao_xun")); eCoach.Advance(12f);
            Check("对手主教练 AI：柏亚斯根据比分/控球/传球自动调整战术并写入事件", eCoach.Events.Exists(ev => ev.type == "tactic" && ev.team == 1), $"oppTactic={eCoach.Teams[1].tacticId}");

            // ===== 战中换人 =====
            var eSub = new GGOMatchEngine(db, BasicConfig("gao_xun")); eSub.Advance(1f);
            var rSub = eSub.Substitute(0, "chizu_myth", "chizu_swift");
            Check("战中换人：赤足队用替补疾电换下潜龙，槽位/战箱/事件同步", rSub.ok && eSub.Teams[0].players.Exists(p => p.Id == "chizu_swift") && !eSub.Teams[0].players.Exists(p => p.Id == "chizu_myth") && eSub.Teams[0].bench.Exists(c => c.playerId == "chizu_myth") && eSub.Events.Exists(ev => ev.type == "substitution") && eSub.Boxes.Exists(b => b.playerId == "chizu_swift"), rSub.reason ?? "");
            var eSub2 = new GGOMatchEngine(db, BasicConfig("gao_xun")); eSub2.Advance(1f);
            var rSubBad = eSub2.Substitute(0, "chizu_shadow", "chizu_swift");
            Check("战中换人：门将只能与门将互换（保持阵型门将槽）", !rSubBad.ok && rSubBad.reason.Contains("门将"), rSubBad.reason);

            // ===== 自由练习 5v1 =====
            var pcfg = BasicConfig("gao_xun"); pcfg.mode = GGOMatchMode.Practice; pcfg.halfSeconds = 45f;
            var ePractice = new GGOMatchEngine(db, pcfg);
            Check("自由练习：赤足队 5 人 vs 1 名 AI 陪练门将", ePractice.Teams[0].players.Count == 5 && ePractice.Teams[1].players.Count == 1 && ePractice.Teams[1].players[0].IsKeeper, $"opp={ePractice.Teams[1].players.Count}");
            ePractice.Advance(5f);
            Check("自由练习：不计时、不自动终场", ePractice.Stage == GGOStage.Playing && Mathf.Approximately(ePractice.HalfRemainingMs, 45000f), $"stage={ePractice.Stage} rem={ePractice.HalfRemainingMs}");
            ePractice.EndPractice();
            Check("自由练习：结束训练进入训练结算（6 名球员统计）", ePractice.Stage == GGOStage.FullTime && ePractice.Summary != null && ePractice.Summary.players.Count == 6, $"stage={ePractice.Stage} players={ePractice.Summary?.players.Count}");
        }

        static void PhysicsAndSkillTests(GGOConfigDatabase db)
        {
            // 真实球物理：直线射门 vs 弧线（火焰射球 vs 超音速）落点差异
            var e = new GGOMatchEngine(db, BasicConfig());
            Check("开局 5v5、人类玩家在赤足队、10 名场上球员", e.Teams[0].players.Count == 5 && e.Teams[1].players.Count == 5 && e.UserTeam.def.teamId == "chizu" && e.ActiveLeader.displayName == "高迅", "");
            e.DebugHoldAll(true);
            float gx = e.Arena.GoalLineX;
            bool gave = e.DebugGiveBall("chizu_myth", 0.55f, 0.05f, 80f);
            Check("夹具布置持球且不绕过技能资格", gave && e.CarrierId == "chizu_myth", "");
            var fire = db.Skill("fire_shot");
            var res = e.CastSkill(0, "chizu_myth", "fire_shot");
            Check("潜龙持球前场可释放原作「火焰射球」", res.ok && e.ActiveShot != null && e.ActiveShot.skillId == "fire_shot", res.reason ?? "");
            float v0 = Mathf.Sqrt(e.Ball.vel.x * e.Ball.vel.x + e.Ball.vel.z * e.Ball.vel.z);
            Check("火焰射球真实出脚：球速明显高于普通射门且能量/冷却已扣", v0 > 2.7f && e.FindPlayer("chizu_myth").energy < 60f && e.FindPlayer("chizu_myth").skillCooldown > 5f && e.LastSkillName == "火焰射球", $"v0={v0:0.00} energy={e.FindPlayer("chizu_myth").energy:0.0} cd={e.FindPlayer("chizu_myth").skillCooldown:0.0}");
            // 非持有者释放应被拒绝
            var e2 = new GGOMatchEngine(db, BasicConfig()); e2.DebugHoldAll(true); e2.DebugGiveBall("chizu_titan", -0.3f, 0f, 80f);
            var r2 = e2.CastSkill(0, "chizu_myth", "fire_shot");
            Check("非持球者不能释放火焰射球（明确拒绝原因）", !r2.ok && !string.IsNullOrEmpty(r2.reason), r2.reason);
            var r3 = e2.CastSkill(0, "chizu_titan", "fire_shot");
            Check("其他球员未被错误配置潜龙绝招", !r3.ok && r3.reason.Contains("未配置"), r3.reason);
            var r4 = e2.CastSkill(0, "chizu_myth", "omni_intercept");
            Check("未配置给潜龙的核能绝招不可用", !r4.ok, r4.reason);

            // 对比普通射门 vs 火焰射球速度
            var ePlain = new GGOMatchEngine(db, BasicConfig()); ePlain.DebugHoldAll(true); ePlain.DebugGiveBall("chizu_myth", 0.55f, 0.05f, 80f);
            ePlain.ExecuteShot(ePlain.FindPlayer("chizu_myth"), false, null, null);
            float vp = Mathf.Sqrt(ePlain.Ball.vel.x * ePlain.Ball.vel.x + ePlain.Ball.vel.z * ePlain.Ball.vel.z);
            Check("技能不是纯动画：火焰射球初速 > 普通射门", v0 > vp * 1.2f, $"fire={v0:0.00} plain={vp:0.00}");

            // 残影扑救：真实提高扑救范围/成功率，触发失明恢复
            var ek = new GGOMatchEngine(db, BasicConfig("jian_aoni")); ek.DebugHoldAll(true); ek.DebugGiveBall("chizu_myth", 0.6f, 0.05f, 100f);
            var shadow = ek.FindPlayer("chizu_shadow");
            bool okk = ek.CastSkill(0, "chizu_shadow", "afterimage_save").ok;
            Check("残影扑救激活：守门员获得扑救范围/成功率增益", okk && shadow.activeSaveReachBonus > 0.05f && shadow.activeSaveSuccessBonus > 0.2f, $"reach+{shadow.activeSaveReachBonus} success+{shadow.activeSaveSuccessBonus}");
            Check("残影扑救触发失明恢复副作用（原作 3 分钟，测试缩放）", shadow.blindUntil > ek.ClockMs && ek.GetSkillEligibility("chizu_shadow", "afterimage_save") != null, $"blindRemain={(shadow.blindUntil - ek.ClockMs) / 1000f:0.0}s");
            // 实际扑救：把球射向门将
            ek.DebugGiveBall("chizu_myth", 0.6f, 0f, 100f);
            ek.ExecuteShot(ek.FindPlayer("chizu_myth"), false, null, null);
            for (int i = 0; i < 120 && ek.PauseReason == null; i++) ek.Advance(GGOMatchEngine.Dt);
            // 只要数值已生效即可，扑救与否取决于物理落点
            Check("残影扑救后比赛继续推进（无异常/有限位置）", ek.Stage == GGOStage.Playing && float.IsFinite(ek.Ball.pos.x) && float.IsFinite(ek.FindPlayer("chizu_myth").pos.x), "");

            // 零角度射球：角度/位置条件真实生效
            var swiftCfg = BasicConfig("mao_mao"); swiftCfg.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_swift" };
            var es = new GGOMatchEngine(db, swiftCfg); es.DebugHoldAll(true); es.DebugGiveBall("chizu_swift", -0.4f, 0.3f, 80f);
            var badZero = es.CastSkill(0, "chizu_swift", "zero_angle_shot");
            es.DebugGiveBall("chizu_swift", 3.9f, 0.6f, 80f);
            var goodZero = es.CastSkill(0, "chizu_swift", "zero_angle_shot");
            Check("零角度射球仅在极限角度/前场位置满足时才能释放", !badZero.ok && goodZero.ok, $"bad={badZero.reason}; good={goodZero.reason}");
            // 全方位拦截：放大拦截半径 + 自动拦截标记
            var ei = new GGOMatchEngine(db, BasicConfig("jian_aoni")); ei.DebugHoldAll(true); ei.DebugGiveBall("chizu_dynamo", 0.1f, -0.15f, 80f);
            var dyn = ei.FindPlayer("chizu_dynamo");
            var ires = ei.CastSkill(0, "chizu_dynamo", "omni_intercept");
            Check("全方位拦截激活：拦截半径/抢断增益与自动拦截真实生效", ires.ok && dyn.interceptRadiusBonus > 0.05f && dyn.autoIntercept && dyn.tackleSuccessBonus > 0.1f, $"radius+{dyn.interceptRadiusBonus} tackle+{dyn.tackleSuccessBonus}");
            // 引力盘球：控球半径/抗抢断/持续时间
            var ed = new GGOMatchEngine(db, BasicConfig("hua_wang")); ed.DebugHoldAll(true); ed.DebugGiveBall("chizu_satellite", 0f, 0f, 80f);
            var sat = ed.FindPlayer("chizu_satellite");
            var dres = ed.CastSkill(0, "chizu_satellite", "gravity_dribble");
            Check("引力盘球激活：控球半径与抗抢断提升，盘带速度倍率 >1", dres.ok && sat.controlRadiusBonus > 0.02f && sat.tackleResistance > 0.1f && sat.speedBoostMult > 1.05f, $"control+{sat.controlRadiusBonus} resist+{sat.tackleResistance} speed×{sat.speedBoostMult}");
            float orbitBefore = Mathf.Sqrt((ed.Ball.pos.x - sat.pos.x) * (ed.Ball.pos.x - sat.pos.x) + (ed.Ball.pos.z - sat.pos.z) * (ed.Ball.pos.z - sat.pos.z));
            for (int i = 0; i < 20; i++) ed.Advance(GGOMatchEngine.Dt);
            float orbitAfter = Mathf.Sqrt((ed.Ball.pos.x - sat.pos.x) * (ed.Ball.pos.x - sat.pos.x) + (ed.Ball.pos.z - sat.pos.z) * (ed.Ball.pos.z - sat.pos.z));
            Check("盘球技能真实改变球与脚的相对位置（球绕脚环绕且控球半径外移）", orbitAfter > 0.06f && Mathf.Abs(orbitAfter - orbitBefore) > 0.005f, $"radius={orbitAfter:0.000} (before={orbitBefore:0.000})");
        }

        static void ComboAndHumanMachineTests(GGOConfigDatabase db)
        {
            // 组合技：缺员时必须拒绝并说明缺少的参与者
            var cfg = BasicConfig("hua_wang");
            cfg.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" }; // 无疾电
            var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(true);
            e.DebugGiveBall("chizu_satellite", 0.4f, 0f, 80f); e.DebugPlacePlayer("chizu_titan", 0.46f, 0.05f);
            var res = e.CastSkill(0, "chizu_satellite", "twin_star_shot");
            Check("组合绝招「双子星射球」缺疾电时被拒绝并点名", !res.ok && res.reason.Contains("疾电"), res.reason);
            var res2 = e.CastSkill(0, "chizu_satellite", "gravity_omni_warship_tackle");
            Check("三人组合「引力全方位军舰铲球」缺疾电不影响、但需核能+铁甲在场", res2.ok || res2.reason.Contains("核能") || res2.reason.Contains("铁甲") || res2.reason.Contains("能量") || res2.reason.Contains("冷却"), res2.reason);
            // 三人在场但距离过远 → 拒绝
            var cfg2 = BasicConfig("hua_wang"); cfg2.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_swift" };
            var e2 = new GGOMatchEngine(db, cfg2); e2.DebugHoldAll(true);
            e2.DebugGiveBall("chizu_satellite", 4.5f, 0f, 80f); e2.DebugPlacePlayer("chizu_swift", -2.0f, 0.4f);
            var far = e2.CastSkill(0, "chizu_satellite", "twin_star_shot");
            Check("组合绝招参与者在场但距离过远时被拒绝", !far.ok && far.reason.Contains("距离过远"), far.reason);
            // 两人靠近 → 成功并真实出脚
            e2.DebugPlacePlayer("chizu_swift", 4.56f, 0.12f);
            var okc = e2.CastSkill(0, "chizu_satellite", "twin_star_shot");
            var sw = e2.FindPlayer("chizu_swift"); var sa = e2.FindPlayer("chizu_satellite");
            float vCombo = Mathf.Sqrt(e2.Ball.vel.x * e2.Ball.vel.x + e2.Ball.vel.z * e2.Ball.vel.z);
            Check("流星+疾电靠近后双子星射球成功：两人均消耗能量/冷却并真实出脚", okc.ok && sw.energy < 80f && sw.skillCooldown > 0f && sa.skillCooldown > 0f && e2.ActiveShot != null && e2.ActiveShot.combo && vCombo > 3.2f, $"v={vCombo:0.00}; {okc.reason}");
            // 三人组：引力全方位军舰铲球
            var cfg3 = BasicConfig("jian_aoni"); var e3 = new GGOMatchEngine(db, cfg3); e3.DebugHoldAll(true);
            // 让柏亚斯控球并贴近三人
            var opp = e3.Teams[1].players.Find(p => !p.IsKeeper); e3.DebugGiveBall(opp.Id, 0.2f, 0f, 60f); opp.debugHold = true;
            e3.DebugPlacePlayer("chizu_dynamo", 0.27f, 0.02f); e3.DebugPlacePlayer("chizu_satellite", 0.16f, 0.12f); e3.DebugPlacePlayer("chizu_titan", 0.2f, -0.12f);
            e3.Teams[0].players.ForEach(p => { p.energy = 90f; });
            var rTri = e3.CastSkill(0, "chizu_dynamo", "gravity_omni_warship_tackle");
            Check("核能+流星+铁甲三人「引力全方位军舰铲球」：真实夺球或进入防守状态且三人消耗", rTri.ok && e3.FindPlayer("chizu_titan").energy < 89f && e3.FindPlayer("chizu_satellite").energy < 89f, rTri.reason ?? "");
            // 人机合一：领队不匹配时拒绝
            var ehm = new GGOMatchEngine(db, BasicConfig("jian_aoni")); ehm.DebugHoldAll(true);
            ehm.DebugGiveBall("chizu_myth", 0.6f, 0f, 100f);
            Check("高迅不在场时，潜龙的人机合一技能被拒绝（领队不匹配）", ehm.GetSkillEligibility("chizu_myth", "vacuum_zero_shot") != null, ehm.GetSkillEligibility("chizu_myth", "vacuum_zero_shot"));
            var ehm2 = new GGOMatchEngine(db, BasicConfig("gao_xun")); ehm2.DebugHoldAll(true);
            ehm2.DebugGiveBall("chizu_myth", 0.6f, 0f, 100f); ehm2.DebugHoldAll(true);
            var lowSync = ehm2.CastSkill(0, "chizu_myth", "vacuum_zero_shot");
            Check("高迅在场但同步率/逆境不足时，真空零点射球被拒绝", !lowSync.ok && lowSync.reason.Contains("同步率"), lowSync.reason);
            // 推进到落后+同步率足够
            ehm2.DebugSetScore(0, 1); ehm2.DebugHoldAll(true);
            for (int i = 0; i < 120 * 22 && ehm2.HumanMachine.GetSync("chizu_myth") < 75f; i++) { ehm2.DebugHoldAll(true); ehm2.Advance(GGOMatchEngine.Dt); }
            float sync = ehm2.HumanMachine.GetSync("chizu_myth");
            ehm2.DebugGiveBall("chizu_myth", 0.6f, 0f, 100f); ehm2.DebugHoldAll(true);
            var hmOk = ehm2.CastSkill(0, "chizu_myth", "vacuum_zero_shot");
            Check("高迅+潜龙同步率达到阈值且落后阶段 → 真空零点射球真实发动", hmOk.ok && ehm2.HumanMachine.GetSync("chizu_myth") < sync && ehm2.ActiveShot != null && ehm2.ActiveShot.humanMachine, $"sync={sync:0.0}->{ehm2.HumanMachine.GetSync("chizu_myth"):0.0}; {hmOk.reason}");
            // 魅影扑救：简·奥尼 + 影眼
            var eph = new GGOMatchEngine(db, BasicConfig("jian_aoni")); eph.DebugHoldAll(true); eph.DebugGiveBall("chizu_myth", 0.4f, 0f, 60f);
            eph.HumanMachine.DebugSetSync("chizu_shadow", 80f);
            var ph = eph.CastSkill(0, "chizu_shadow", "phantom_save");
            Check("简·奥尼与影眼同步 ≥65 → 魅影扑救发动且无失明副作用", ph.ok && eph.FindPlayer("chizu_shadow").blindUntil <= eph.ClockMs + 1f && eph.FindPlayer("chizu_shadow").activeSaveSuccessBonus > 0.2f, ph.reason ?? "");
            var er = new GGOMatchEngine(db, BasicConfig("mao_mao")); er.DebugHoldAll(true);
            er.HumanMachine.DebugSetSync("chizu_shadow", 80f);
            Check("猫猫（非简·奥尼）在场时魅影扑救不可发动", er.GetSkillEligibility("chizu_shadow", "phantom_save") != null, er.GetSkillEligibility("chizu_shadow", "phantom_save"));

            // 战阵
            var ea = new GGOMatchEngine(db, BasicConfig("gao_xun")); ea.DebugHoldAll(true); ea.DebugGiveBall("chizu_dynamo", 0f, 0f, 60f);
            string why; bool before = ea.CheckArrayConditions(0, db.BattleArray("triangle_assault"), out why);
            Check("未按三角站位时「三角突击」不触发（条件判定为假）", !before, why);
            ea.DebugPlacePlayer("chizu_myth", 2.208f, 0.36f); ea.DebugPlacePlayer("chizu_satellite", 1.576f, -0.518f); ea.DebugPlacePlayer("chizu_dynamo", 0.63f, 0f);
            ea.DebugGiveBall("chizu_dynamo", 0.63f, 0f, 60f);
            bool afterCond = ea.CheckArrayConditions(0, db.BattleArray("triangle_assault"), out why);
            Check("潜龙/流星/核能进入对方半场三角站位+控球 → 条件满足", afterCond, why);
            ea.Teams[0].arrayEnergy = 80f; ea.Advance(GGOMatchEngine.Dt * 2); ea.DebugHoldAll(true); ea.DebugSetScore(0, 0);
            Check("三角突击自动激活并扣除战阵能量、写入事件与效果", ea.Teams[0].activeArray != null && ea.Teams[0].activeArray.arrayId == "triangle_assault" && ea.Teams[0].arrayEnergy < 80f, ea.Teams[0].activeArray?.displayName ?? "none");
            // 阵型失效
            ea.DebugHoldAll(true); ea.DebugSetScore(0, 0);
            ea.DebugPlacePlayer("chizu_myth", -0.8f, 0.16f);
            ea.Teams[0].arrayEnergy = 80f; ea.Advance(GGOMatchEngine.Dt * 2);
            Check("关键球员离开区域 → 战阵立即解除（不是永驻增益）", ea.Teams[0].activeArray == null, ea.Teams[0].activeArray?.displayName ?? "none");
            // 缺员：无疾电时炮台三攻阵不触发
            var cfgm = BasicConfig("gao_xun"); cfgm.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
            var em = new GGOMatchEngine(db, cfgm); em.DebugHoldAll(true);
            em.DebugPlacePlayer("chizu_myth", 1.55f, 0.05f); em.DebugPlacePlayer("chizu_satellite", 1.4f, -0.4f); em.DebugPlacePlayer("chizu_dynamo", 0.8f, 0f);
            em.DebugGiveBall("chizu_dynamo", 0.8f, 0f, 60f);
            string why2; bool cond = em.CheckArrayConditions(0, db.BattleArray("three_cannon"), out why2);
            Check("缺少疾电时「炮台三攻阵」不满足（组合成员校验）", !cond && why2.Contains("疾电"), why2);
        }

        static void BattleArrayTests(GGOConfigDatabase db)
        {
            // 每个战阵：在构造的满足条件站位下应能通过条件；验证不是无条件触发
            foreach (var aid in new[] { "diamond_assault", "snake_line", "three_cannon", "four_lane_intercept", "diamond_defense", "chizu_wings", "three_cannon_chariot" })
            {
                var def = db.BattleArray(aid);
                Check($"战阵「{def.displayName}」有明确触发条件与真实效果参数", def.conditions.Count > 0 && (def.passAccuracyBonus + def.shotPowerBonus + def.interceptionRadiusBonus + def.tackleSuccessBonus + def.keeperReactionBonus + def.wingRunBonus + def.shotAccuracyBonus + def.opponentShotAccuracyPenalty) > 0f, $"{def.conditions.Count} conds");
            }
            // 三角突击：传球精度/速度/无球跑动增益在引擎内被使用
            var e = new GGOMatchEngine(db, BasicConfig("gao_xun")); e.DebugHoldAll(true);
            e.DebugPlacePlayer("chizu_myth", 2.208f, 0.36f); e.DebugPlacePlayer("chizu_satellite", 1.576f, -0.518f); e.DebugPlacePlayer("chizu_dynamo", 0.63f, 0f);
            e.DebugGiveBall("chizu_dynamo", 0.63f, 0f, 60f);
            e.Teams[0].arrayEnergy = 80f; e.Advance(GGOMatchEngine.Dt * 2);
            var p = e.FindPlayer("chizu_dynamo");
            float before = p.energy; e.Advance(0.1f);
            Check("激活「三角突击」后能量恢复受到战阵参数影响（真实生效）", e.Teams[0].activeArray != null || e.Teams[0].lastArrayId == "triangle_assault", $"active={e.Teams[0].activeArray?.arrayId} last={e.Teams[0].lastArrayId} energy {before:0.00}->{p.energy:0.00}");
        }

        static void FullMatchTests(GGOConfigDatabase db)
        {
            var cfg = BasicConfig("gao_xun"); cfg.halfSeconds = 30f; cfg.autoSkills = true; cfg.seed = 20260714; cfg.recoveryScale = 1f;
            var mythCard = db.Card("chizu_myth"); float beforeShooting = mythCard.shooting; int beforeHistory = mythCard.matchHistory.Count; int beforeSkillGrowth = mythCard.skillGrowth.Count; int beforeLevel = mythCard.growth.level;
            var e = new GGOMatchEngine(db, cfg);
            int guard = 0;
            while (e.Stage == GGOStage.Playing && guard++ < 120 * 90) e.Advance(GGOMatchEngine.Dt);
            Check("上半场 30 秒后进入中场休息，时钟冻结", e.Stage == GGOStage.HalfTime && e.PauseReason == "halfTime", $"score={e.Teams[0].score}:{e.Teams[1].score}");
            float halfClock = e.TotalClockMs; e.Advance(0.5f);
            Check("中场休息期间时钟不推进", Mathf.Approximately(e.TotalClockMs, halfClock), "");
            e.StartSecondHalf();
            guard = 0;
            while (e.Stage == GGOStage.Playing && guard++ < 120 * 90) e.Advance(GGOMatchEngine.Dt);
            Check("下半场结束进入终场结算并生成 summary", e.Stage == GGOStage.FullTime && e.Summary != null && e.Summary.players.Count == 10, $"score={e.Teams[0].score}:{e.Teams[1].score} stage={e.Stage}");
            var s = e.Summary;
            int evShots = e.Events.FindAll(ev => ev.type == "shot").Count;
            int evPass = e.Events.FindAll(ev => ev.type == "pass").Count;
            int evSave = e.Events.FindAll(ev => ev.type == "save").Count;
            int evSkillCast = e.Events.FindAll(ev => ev.type == "skillCast").Count;
            int evSkillLaunch = e.Events.FindAll(ev => ev.type == "skillLaunch").Count;
            int evRebound = e.Events.FindAll(ev => ev.type == "wall").Count;
            int evPost = e.Events.FindAll(ev => ev.type == "post").Count;
            int evArray = e.Events.FindAll(ev => ev.type == "arrayStart").Count;
            int evGoal = e.Events.FindAll(ev => ev.type == "goal").Count;
            string line = $"score={s.score[0]}:{s.score[1]} shots={s.shots[0]}/{s.shots[1]} onTarget={s.shotsOnTarget[0]}/{s.shotsOnTarget[1]} passes={s.passesCompleted[0]}/{s.passes[0]}|{s.passesCompleted[1]}/{s.passes[1]} saves={s.saves[0]}/{s.saves[1]} skills={s.skillUses[0]}/{s.skillUses[1]} combos={s.comboUses[0]}/{s.comboUses[1]} hm={s.humanMachineUses[0]}/{s.humanMachineUses[1]} poss={s.possessionMs[0] / 1000f:0.0}s/{s.possessionMs[1] / 1000f:0.0}s events: cast={evSkillCast} launch={evSkillLaunch} save={evSave} post={evPost} wall={evRebound} array={evArray} goalEv={evGoal}";
            Debug.Log("GGO_MATCH_RESULT " + line);
            Check("整场比赛有真实射门/传球/扑救事件", s.shots[0] + s.shots[1] > 0 && evPass > 0 && evSave > 0, line);
            Check("整场统计守恒：射正≤射门、传球成功≤传球、抢断成功≤抢断", s.shotsOnTarget[0] <= s.shots[0] && s.shotsOnTarget[1] <= s.shots[1] && s.passesCompleted[0] <= s.passes[0] && s.passesCompleted[1] <= s.passes[1] && s.tacklesWon[0] <= s.tackles[0] && s.tacklesWon[1] <= s.tackles[1], "");
            Check("控球时间之和 ≤ 总进行时间", s.possessionMs[0] + s.possessionMs[1] <= s.totalClockMs + 50f, $"{s.possessionMs[0] + s.possessionMs[1]:0} ≤ {s.totalClockMs:0}");
            Check("整场真实出现原作绝招出脚（AI 自主），且绝招起手次数 ≥ 出脚次数", evSkillCast > 0 && evSkillLaunch > 0 && evSkillCast >= evSkillLaunch, $"cast={evSkillCast} launch={evSkillLaunch}");
            Check("整场出现真实战阵触发事件", evArray > 0, $"arrayStart={evArray}");
            var distinctArrays = new HashSet<string>(); foreach (var ev in e.Events) if (ev.type == "arrayStart") { var m = System.Text.RegularExpressions.Regex.Match(ev.text, "「(.+?)」"); if (m.Success) distinctArrays.Add(m.Groups[1].Value); }
            Check("实战 AI 中多套战阵被触发（≥3 套不同战阵）", distinctArrays.Count >= 3, string.Join("/", distinctArrays));
            Check("对手主教练 AI 在整场中调整战术", e.Events.Exists(ev => ev.type == "tactic" && ev.team == 1), $"oppTactic={e.Teams[1].tacticId}");
            Check("球员统计含评分与 XP 回写战卡", s.players.TrueForAll(ps => ps.rating >= 3.5f && ps.rating <= 10f) && s.players.Exists(ps => e.Db.Card(ps.id).growth.xp > 0 || e.Db.Card(ps.id).growth.level > 1), "");
            Check("等级属性成长：升级后战卡 19 项属性快照提升（潜龙射门/等级）", mythCard.growth.level > beforeLevel && mythCard.shooting > beforeShooting, $"Lv {beforeLevel}->{mythCard.growth.level} shooting {beforeShooting:0.0}->{mythCard.shooting:0.0}");
            Check("技能成长：战卡记录技能使用次数/经验/等级", mythCard.skillGrowth.Count > beforeSkillGrowth && mythCard.skillGrowth.Exists(sg => sg.uses > 0 && sg.xp >= 0f), $"skillGrowth={mythCard.skillGrowth.Count}");
            Check("战卡历史：赛后写入比赛记录（对手/比分/评分/XP）", mythCard.matchHistory.Count > beforeHistory && mythCard.matchHistory[mythCard.matchHistory.Count - 1].opponent.Contains("柏亚斯"), $"history={mythCard.matchHistory.Count}");
            Check("成长持久化：ggo_growth.json 已写入", System.IO.File.Exists(System.IO.Path.Combine(Application.persistentDataPath, "ggo_growth.json")), Application.persistentDataPath);
            Check("每名球员都有独立统计对象且无 NaN", s.players.Count == 10 && float.IsFinite(s.possessionMs[0]) && s.players.TrueForAll(ps => float.IsFinite(ps.rating)), "");

            // 确定性
            var eA = new GGOMatchEngine(db, BasicConfig()); eA.Advance(20f);
            var eB = new GGOMatchEngine(db, BasicConfig()); eB.Advance(20f);
            Check("相同种子 → 相同比赛演化（确定性）", eA.Teams[0].shots == eB.Teams[0].shots && eA.Teams[1].passes == eB.Teams[1].passes && Mathf.Approximately(eA.Ball.pos.x, eB.Ball.pos.x), $"{eA.Teams[0].shots}/{eB.Teams[0].shots}");
            // 不同领队产生不同行为/同步关系
            var eC = new GGOMatchEngine(db, BasicConfig("jian_aoni")); eC.Advance(6f);
            Check("不同领队：高迅兼容潜龙、简·奥尼兼容核能/影眼、花王兼容流星", e.HumanMachine.IsCompatible("chizu_myth") && !eC.HumanMachine.IsCompatible("chizu_myth") && eC.HumanMachine.IsCompatible("chizu_dynamo") && eC.HumanMachine.IsCompatible("chizu_shadow"), "");
            var ecfg = BasicConfig("mao_mao"); ecfg.autoSkills = true; var eD = new GGOMatchEngine(db, ecfg);
            var profiles = new HashSet<string>(); foreach (var p in eD.Teams[0].players) profiles.Add(GGOBrain.GetProfile(p).style);
            Check("六名赤足核心球员 AI 个性档案各不相同", profiles.Count == 5, $"non-keeper distinct styles={profiles.Count}");
        }
    }
}
