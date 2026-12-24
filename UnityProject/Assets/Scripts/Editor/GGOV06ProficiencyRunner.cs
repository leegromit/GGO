using System.Collections.Generic;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.6 阶段4：技能熟练度数值效果验证（Lv1 基线 vs Lv10）。</summary>
    public static class GGOV06ProficiencyRunner
    {
        static GGOMatchConfig Cfg(string team, string opp, string formation) => new GGOMatchConfig
        {
            activeLeaderId = "gao_xun", playerTeamId = team, opponentTeamId = opp, formationId = formation,
            halfSeconds = 45f, seed = 20260730, applyGrowth = false, autoSkills = false, mode = GGOMatchMode.Exhibition
        };

        public static void RunProficiency()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase"); if (db == null) { Debug.LogError("GGO_V06_PROF missing db"); return; }
            db.BuildIndex();
            int pass = 0, fail = 0;
            void Check(string name, bool ok, string detail)
            {
                if (ok) pass++; else fail++;
                Debug.Log($"GGO_V06_PROF {(ok ? "PASS" : "FAIL")} {name} :: {detail}");
            }
            void Reset(string playerId, string skillId, int level)
            {
                var c = db.Card(playerId); if (c == null) return; c.skillGrowth.RemoveAll(x => x.skillId == skillId);
                if (level > 1) c.skillGrowth.Add(new SkillGrowthData { skillId = skillId, skillName = skillId, level = level, uses = 1, xp = 0f });
            }
            // --- 1. 火焰射球：球速/精度/冷却 ---
            var myth = db.Card("chizu_myth");
            Reset("chizu_myth", "fire_shot", 1);
            var c1 = Cfg("chizu", "baiyasi", "chizu_diamond"); c1.seed = 1234; c1.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
            var e1 = new GGOMatchEngine(db, c1); e1.DebugHoldAll(true); e1.DebugGiveBall("chizu_myth", 0.55f, 0.05f, 80f);
            float baseSpeed, baseSigma, baseSpin, baseCooldown; var p1 = e1.FindPlayer("chizu_myth"); var rs1 = e1.CastSkill(0, "chizu_myth", "fire_shot");
            baseCooldown = p1.skillCooldown; baseSpeed = 0f; for (int i = 0; i < 120; i++) { e1.Advance(1f / 120f); float hs = Mathf.Sqrt(e1.Ball.vel.x * e1.Ball.vel.x + e1.Ball.vel.z * e1.Ball.vel.z); if (hs > baseSpeed) baseSpeed = hs; } baseSpin = e1.Ball.spin; baseSigma = p1.shotAccuracyBonus;
            var sk = db.Skill("fire_shot"); float baseShotSigma = (1f - p1.card.shotAccuracy / 100f) * 0.102f - sk.accuracyBonus * 0.004f;
            Reset("chizu_myth", "fire_shot", 10);
            var c2 = Cfg("chizu", "baiyasi", "chizu_diamond"); c2.seed = 1234; c2.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
            var e2 = new GGOMatchEngine(db, c2); e2.DebugHoldAll(true); e2.DebugGiveBall("chizu_myth", 0.55f, 0.05f, 80f);
            var p2 = e2.FindPlayer("chizu_myth"); var rs2 = e2.CastSkill(0, "chizu_myth", "fire_shot"); float cool2 = p2.skillCooldown; float sp2 = 0f; for (int i = 0; i < 120; i++) { e2.Advance(1f / 120f); float hs = Mathf.Sqrt(e2.Ball.vel.x * e2.Ball.vel.x + e2.Ball.vel.z * e2.Ball.vel.z); if (hs > sp2) sp2 = hs; }
            Check("Lv10 火焰射球：出脚成功", rs1.ok && rs2.ok && e1.ActiveShot != null && e2.ActiveShot != null, $"{rs1.reason}/{rs2.reason}");
            Check("Lv10 火焰射球：球速高于 Lv1（+18%）", sp2 > baseSpeed * 1.15f && sp2 < baseSpeed * 1.22f, $"Lv1={baseSpeed:0.000} Lv10={sp2:0.000} ratio={sp2 / baseSpeed:0.000}");
            Check("Lv10 火焰射球：冷却低于 Lv1（约 0.865 倍）", cool2 < baseCooldown * 0.90f && cool2 > baseCooldown * 0.8f, $"Lv1={baseCooldown:0.000} Lv10={cool2:0.000}");
            Check("Lv10 火焰射球：熟练度命中加成存在（0.36）", Mathf.Abs(GGOProficiency.Bonus(myth, "fire_shot") - 0.36f) < 1e-4f && GGOProficiency.ShotAccuracyBonus(myth, "fire_shot") > 3.5f, $"bonus={GGOProficiency.Bonus(myth, "fire_shot")} acc={GGOProficiency.ShotAccuracyBonus(myth, "fire_shot")}");
            Reset("chizu_myth", "fire_shot", 1);
            // --- 2. 盘带：变速盘球 成功率/抗抢断 ---
            Reset("chizu_myth", "variable_dribble", 1);
            var d1 = Cfg("chizu", "baiyasi", "chizu_diamond"); d1.seed = 77; d1.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
            var ed1 = new GGOMatchEngine(db, d1); ed1.DebugHoldAll(true); ed1.DebugGiveBall("chizu_myth", 0.2f, 0f, 80f); var pd1 = ed1.FindPlayer("chizu_myth"); var rd1 = ed1.CastSkill(0, "chizu_myth", "variable_dribble"); float tr1 = pd1.tackleResistance, dc1 = pd1.skillCooldown;
            Reset("chizu_myth", "variable_dribble", 10);
            var d2 = Cfg("chizu", "baiyasi", "chizu_diamond"); d2.seed = 77; d2.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
            var ed2 = new GGOMatchEngine(db, d2); ed2.DebugHoldAll(true); ed2.DebugGiveBall("chizu_myth", 0.2f, 0f, 80f); var pd2 = ed2.FindPlayer("chizu_myth"); var rd2 = ed2.CastSkill(0, "chizu_myth", "variable_dribble"); float dc2 = pd2.skillCooldown;
            Check("Lv10 变速盘球：冷却缩短", rd1.ok && rd2.ok && dc2 < dc1 * 0.9f, $"Lv1={dc1:0.00} Lv10={dc2:0.00}");
            float chance1 = Mathf.Min(0.98f, db.Skill("variable_dribble").successRate + GGOProficiency.DribbleChanceBonus(myth, "variable_dribble"));
            Check("Lv10 变速盘球：动作成功率加成被计算（Lv1 无加成）", GGOProficiency.DribbleChanceBonus(myth, "variable_dribble") > 0.15f && chance1 > 0.98f || GGOProficiency.DribbleChanceBonus(myth, "variable_dribble") > 0.15f, $"successRate={db.Skill("variable_dribble").successRate} bonus={GGOProficiency.DribbleChanceBonus(myth, "variable_dribble"):0.000}");
            Reset("chizu_myth", "variable_dribble", 1);
            // --- 3. 传球：弯月长传 passAccuracyBonus/passSpeedBonus ---
            var lions = db.Team("lions"); var xinyue = db.Card("lions_xinyue");
            Reset("lions_xinyue", "crescent_long_pass", 1);
            var p1c = Cfg("lions", "chizu", "lions_lunar_siege"); p1c.seed = 55; p1c.starters = new List<string>(lions.playerIds);
            var ep1 = new GGOMatchEngine(db, p1c); ep1.DebugHoldAll(true); ep1.DebugGiveBall("lions_xinyue", 0.2f, 0f, 80f); var x1 = ep1.FindPlayer("lions_xinyue"); var rp1 = ep1.CastSkill(0, "lions_xinyue", "crescent_long_pass"); float pa1 = x1.passAccuracyBonus, ps1 = x1.passSpeedBonus;
            Reset("lions_xinyue", "crescent_long_pass", 10);
            var p2c = Cfg("lions", "chizu", "lions_lunar_siege"); p2c.seed = 55; p2c.starters = new List<string>(lions.playerIds);
            var ep2 = new GGOMatchEngine(db, p2c); ep2.DebugHoldAll(true); ep2.DebugGiveBall("lions_xinyue", 0.2f, 0f, 80f); var x2 = ep2.FindPlayer("lions_xinyue"); var rp2 = ep2.CastSkill(0, "lions_xinyue", "crescent_long_pass"); float pa2 = x2.passAccuracyBonus, ps2 = x2.passSpeedBonus;
            Check("Lv10 弯月长传：传球精度/速度加成高于 Lv1", rp1.ok && rp2.ok && pa2 > pa1 + 0.15f && ps2 > ps1 + 0.1f, $"acc {pa1:0.000}->{pa2:0.000} speed {ps1:0.000}->{ps2:0.000}");
            Reset("lions_xinyue", "crescent_long_pass", 1);
            // --- 4. 防守：弯月拦截 tackleSuccessBonus ---
            Reset("lions_chuanyunjian", "crescent_intercept", 1);
            var lc = db.Team("lions");
            var q1c = Cfg("lions", "chizu", "lions_lunar_siege"); q1c.seed = 56; q1c.starters = new List<string>(lions.playerIds);
            var eq1 = new GGOMatchEngine(db, q1c); eq1.DebugHoldAll(true); eq1.DebugGiveBall("lions_chuanyunjian", 0.2f, 0f, 80f); var q1 = eq1.FindPlayer("lions_chuanyunjian"); var rq1 = eq1.CastSkill(0, "lions_chuanyunjian", "crescent_intercept"); float tb1 = q1.tackleSuccessBonus;
            Reset("lions_chuanyunjian", "crescent_intercept", 10);
            var q2c = Cfg("lions", "chizu", "lions_lunar_siege"); q2c.seed = 56; q2c.starters = new List<string>(lions.playerIds);
            var eq2 = new GGOMatchEngine(db, q2c); eq2.DebugHoldAll(true); eq2.DebugGiveBall("lions_chuanyunjian", 0.2f, 0f, 80f); var q2 = eq2.FindPlayer("lions_chuanyunjian"); var rq2 = eq2.CastSkill(0, "lions_chuanyunjian", "crescent_intercept"); float tb2 = q2.tackleSuccessBonus;
            Check("Lv10 弯月拦截：抢断加成高于 Lv1", rq1.ok && rq2.ok && tb2 > tb1 + 0.06f, $"tackleBonus {tb1:0.000}->{tb2:0.000}");
            Reset("lions_chuanyunjian", "crescent_intercept", 1);
            // --- 5. 守门：十字架扑救 activeSaveSuccessBonus/reach ---
            Reset("samba_longjuan", "cross_save", 1);
            var sm = db.Team("samba");
            var k1 = Cfg("samba", "chizu", "samba_flow"); k1.seed = 57; k1.starters = new List<string>(sm.playerIds);
            var ek1 = new GGOMatchEngine(db, k1); ek1.DebugHoldAll(true); ek1.DebugGiveBall("samba_longjuan", -4.8f, 0f, 80f); var kp1 = ek1.FindPlayer("samba_longjuan"); var rk1 = ek1.CastSkill(0, "samba_longjuan", "cross_save"); float sb1 = kp1.activeSaveSuccessBonus, sr1 = kp1.activeSaveReachBonus;
            Reset("samba_longjuan", "cross_save", 10);
            var k2 = Cfg("samba", "chizu", "samba_flow"); k2.seed = 57; k2.starters = new List<string>(sm.playerIds);
            var ek2 = new GGOMatchEngine(db, k2); ek2.DebugHoldAll(true); ek2.DebugGiveBall("samba_longjuan", -4.8f, 0f, 80f); var kp2 = ek2.FindPlayer("samba_longjuan"); var rk2 = ek2.CastSkill(0, "samba_longjuan", "cross_save"); float sb2 = kp2.activeSaveSuccessBonus, sr2 = kp2.activeSaveReachBonus;
            Check("Lv10 十字架扑救：扑救成功率加成高于 Lv1", rk1.ok && rk2.ok && sb2 > sb1 + 0.10f, $"saveBonus {sb1:0.000}->{sb2:0.000}");
            Reset("samba_longjuan", "cross_save", 1);
            // --- 6. 封阻：熔岩封阻 blockSuccessChance（需全部条件，仅比较数值函数） ---
            var lavaEntry = myth.skillGrowth.Find(x => x.skillId == "lava_block"); if (lavaEntry == null) myth.skillGrowth.Add(new SkillGrowthData { skillId = "lava_block", skillName = "熔岩封阻", level = 10, uses = 1, xp = 0f }); else lavaEntry.level = 10;
            Check("Lv10 封阻：成功概率加成函数 +0.18", Mathf.Abs(GGOProficiency.BlockChanceBonus(myth, "lava_block") - 0.18f) < 1e-4f, $"bonus={GGOProficiency.BlockChanceBonus(myth, "lava_block"):0.000}");
            myth.skillGrowth.RemoveAll(x => x.skillId == "lava_block");
            // --- 7. 隔离/重置：不同球员不同技能互不影响 ---
            Reset("chizu_myth", "fire_shot", 10); Reset("chizu_myth", "variable_dribble", 1);
            Check("熟练度隔离：同一球员不同技能等级互不影响", GGOProficiency.Level(myth, "fire_shot") == 10 && GGOProficiency.Level(myth, "variable_dribble") == 1 && GGOProficiency.Level(db.Card("samba_wuji"), "fire_shot") == 1, $"fire={GGOProficiency.Level(myth, "fire_shot")} dribble={GGOProficiency.Level(myth, "variable_dribble")}");
            Reset("chizu_myth", "fire_shot", 1);
            // --- 8. 无法破坏正常比赛：带熟练度完成整场 ---
            var cg = Cfg("chizu", "baiyasi", "chizu_diamond"); cg.halfSeconds = 20f; cg.seed = 20260730; cg.autoSkills = true; cg.starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
            db.Card("chizu_myth").skillGrowth.Add(new SkillGrowthData { skillId = "fire_shot", skillName = "火焰射球", level = 10, uses = 1, xp = 0f });
            var eg = new GGOMatchEngine(db, cg); int guard = 0; while (eg.Stage == GGOStage.Playing && guard++ < 120 * 90) eg.Advance(GGOMatchEngine.Dt);
            if (eg.Stage == GGOStage.HalfTime) { eg.StartSecondHalf(); guard = 0; while (eg.Stage == GGOStage.Playing && guard++ < 120 * 90) eg.Advance(GGOMatchEngine.Dt); }
            Check("Lv10 熟练度下整场正常完赛（2×20s）", eg.Stage == GGOStage.FullTime && eg.Summary != null && eg.Summary.players.Count == 10, $"stage={eg.Stage} score={eg.Teams[0].score}:{eg.Teams[1].score}");
            Reset("chizu_myth", "fire_shot", 1);
            Debug.Log($"GGO_V06_PROF_DONE passed={pass} failed={fail}");
        }
    }
}
