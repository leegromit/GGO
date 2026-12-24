using System.Collections.Generic;
using UnityEngine;

namespace GGO.EditorTools
{
    /// <summary>V0.7.3 阶段4：曲坠弹地射球真实弹道验证（A/B 对照：保留 vs 关闭下坠/弹地参数，同种子同起脚）。</summary>
    public static class GGOV073CurveDropRunner
    {
        struct Trace
        {
            public float apexY, firstBounceT, firstBounceX, firstBounceZ, speedBeforeBounce, speedAfterBounce, zAfterBounce, vzAfterBounce, vxAfterBounce, speedAt0_3;
            public bool bounced, hitGoal, skillEvent;
            public int skillEvents;
            public string shotState;
        }

        static Trace Run(bool enableParams)
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase");
            var cfg = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", opponentTeamId = "baiyasi", formationId = "samba_flow", halfSeconds = 30f, seed = 20260730, applyGrowth = false, autoSkills = false, mode = GGOMatchMode.Exhibition };
            var team = db.Team("samba"); foreach (var id in team.playerIds) if (cfg.starters.Count < 5) cfg.starters.Add(id);
            var e = new GGOMatchEngine(db, cfg); e.DebugHoldAll(true);
            e.DebugGiveBall("samba_wuji", 1.2f, 0.05f, 95f, 0f);
            var r = e.CastSkill(0, "samba_wuji", "curve_drop_bounce_shot");
            if (!enableParams && e.ActiveShot != null) { e.ActiveShot = null; } // A/B: 完全不带曲坠弹道角色；仅在出脚后才有 ActiveShot，故在循环内首次出现时移除
            var tr = new Trace { firstBounceT = -1f, shotState = (r.ok ? "ok" : "fail:" + r.reason) };
            float rBall = e.Arena.BallRadius; float t = 0f; float prevY = e.Ball.pos.y; float prevVy = e.Ball.vel.y; float preSpeed = 0f, prevVx = 0f, prevVz = 0f; bool wasAirborne = false; bool launched = false;
            for (int i = 0; i < 150; i++)
            {
                if (e.Stage != GGOStage.Playing) break;
                prevY = e.Ball.pos.y; prevVy = e.Ball.vel.y; prevVx = e.Ball.vel.x; prevVz = e.Ball.vel.z;
                preSpeed = Mathf.Sqrt(prevVx * prevVx + prevVz * prevVz);
                e.Advance(GGOMatchEngine.Dt); t += GGOMatchEngine.Dt;
                var pos = e.Ball.pos; var vel = e.Ball.vel;
                if (!launched && e.ActiveShot != null) { launched = true; if (!enableParams) e.ActiveShot = null; }
                if (!launched) continue;
                if (pos.y > tr.apexY) tr.apexY = pos.y;
                // 首次触地：该次 Advance 内垂直速度由下降变为触地/反弹，球高度贴地（r）；记录触地瞬间前后的水平速度
                if (!tr.bounced && prevVy < -0.05f && pos.y <= rBall + 0.0005f)
                {
                    tr.bounced = true; tr.firstBounceT = t; tr.firstBounceX = pos.x; tr.firstBounceZ = pos.z; tr.vzAfterBounce = vel.z; tr.vxAfterBounce = vel.x; tr.zAfterBounce = pos.z; tr.speedBeforeBounce = preSpeed; tr.speedAfterBounce = Mathf.Sqrt(vel.x * vel.x + vel.z * vel.z);
                }
                if (e.Teams[0].score > 0 || e.RestartTimerMs > 0f) { tr.hitGoal = true; break; }
                if (Mathf.Abs(e.Ball.vel.x) < 0.05f && i > 30) break;
            }
            tr.skillEvents = e.Events.FindAll(ev => ev.type == "skillTrajectoryChange").Count; tr.skillEvent = tr.skillEvents > 0;
            return tr;
        }

        public static void RunCurveDrop()
        {
            var db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase"); if (db == null) { Debug.LogError("GGO_V073 missing db"); return; }
            db.BuildIndex();
            int pass = 0, fail = 0;
            void Check(string name, bool ok, string detail) { if (ok) pass++; else fail++; Debug.Log($"GGO_V073 {(ok ? "PASS" : "FAIL")} {name} :: {detail}"); }
            var sk = db.Skill("curve_drop_bounce_shot");
            Check("曲坠弹地射球参数与状态：Implemented，dropGravity/bounceDamp/bounceSideKick/bounceVYScale 均配置", sk != null && sk.implementationStatus == GGOSkillStatus.Implemented && sk.effectKind == GGOSkillEffectKind.Shot && sk.dropGravity > 0f && sk.bounceDamp > 0f && Mathf.Abs(sk.bounceSideKick) > 0.01f && sk.bounceVYScale > 0f && sk.bounceVYScale < 1f, sk != null ? $"status={sk.implementationStatus} dropG={sk.dropGravity} damp={sk.bounceDamp} side={sk.bounceSideKick} vyScale={sk.bounceVYScale}" : "null");
            var cfg = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", opponentTeamId = "baiyasi", formationId = "samba_flow", halfSeconds = 30f, seed = 1, applyGrowth = false, autoSkills = false };
            var probe = new GGOMatchEngine(db, cfg);
            var list = probe.Skills.SkillsForPlayer("samba_wuji");
            Check("曲坠弹地射球进入自动绝招可用列表（不再被非 Implemented 过滤）", list.Exists(x => x.skillId == "curve_drop_bounce_shot"), $"wujiSkills={list.Count}");
            Trace on = Run(true), off = Run(false);
            Check("同种子同起脚：射门成功发射且技能状态被置入 ActiveShot", on.shotState == "ok" && off.shotState == "ok", $"{on.shotState}/{off.shotState}");
            Check("A/B 基础一致：两次未强制开启参数对照均能完成飞行并触地", on.bounced && off.bounced, $"bounced {on.bounced}/{off.bounced} t={on.firstBounceT:0.000}/{off.firstBounceT:0.000}");
            Check("曲坠：额外下坠使首次触地更早（dropGravity>0 时 t 更小）", on.firstBounceT > 0f && off.firstBounceT > 0f && on.firstBounceT < off.firstBounceT - 0.005f, $"drop t={on.firstBounceT:0.000}s vs control t={off.firstBounceT:0.000}s; apex {on.apexY:0.0000}/{off.apexY:0.0000}m");
            Check("曲坠：飞行最高点低于对照（下坠可见）", on.apexY < off.apexY, $"apex {on.apexY:0.0000}m < {off.apexY:0.0000}m");
            Check("弹地：首次触地水平速度额外衰减超过普通过程（弹地改变轨迹）", on.bounced && off.bounced && on.speedAfterBounce < off.speedAfterBounce - 0.02f && on.speedAfterBounce > 0f, $"vAfter drop={on.speedAfterBounce:0.000} vs control={off.speedAfterBounce:0.000} m/s (before {on.speedBeforeBounce:0.000})");
            Check("弹地：首次触地侧向速度发生一次性偏折（vz 比对照更正/更大）", Mathf.Abs(on.vzAfterBounce - off.vzAfterBounce) > 0.03f, $"vzAfter drop={on.vzAfterBounce:0.000} vs control={off.vzAfterBounce:0.000}");
            Check("弹地：写入 skillTrajectoryChange 事件且仅一次", on.skillEvent && on.skillEvents == 1, $"events={on.skillEvents} text={(on.skillEvent ? "yes" : "no")}");
            // 正常无技能射门不触发弹道事件、不设置弹道参数
            var eN = new GGOMatchEngine(db, new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", opponentTeamId = "baiyasi", formationId = "samba_flow", halfSeconds = 30f, seed = 20260730, applyGrowth = false, autoSkills = false, starters = new List<string>(db.Team("samba").playerIds) });
            eN.DebugHoldAll(true); eN.DebugGiveBall("samba_wuji", 1.2f, 0.05f, 95f, 0f); eN.ExecuteShot(eN.FindPlayer("samba_wuji"), false, null, null);
            bool normalFlag = eN.ActiveShot != null && eN.ActiveShot.dropGravity == 0f && eN.ActiveShot.bounceDamp == 0f && eN.ActiveShot.bounceVYScale == 1f && !eN.ActiveShot.special;
            for (int i = 0; i < 100 && eN.Stage == GGOStage.Playing; i++) eN.Advance(GGOMatchEngine.Dt);
            Check("对照：普通射门（无技能）不启用下坠/弹地偏折，也不写弹道事件", normalFlag && eN.Events.FindAll(ev => ev.type == "skillTrajectoryChange").Count == 0, $"normalActive={normalFlag}");
            // 曲坠弹地射球可以自动绝招路径被 AI 选用：跑一场带 autoSkills 的短赛确认无异常（不保证本场一定触发）
            var eAuto = new GGOMatchEngine(db, new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "samba", opponentTeamId = "baiyasi", formationId = "samba_flow", halfSeconds = 15f, seed = 20260730, applyGrowth = false, autoSkills = true, starters = new List<string>(db.Team("samba").playerIds) });
            int guard = 0; while (eAuto.Stage == GGOStage.Playing && guard++ < 120 * 60) eAuto.Advance(GGOMatchEngine.Dt); if (eAuto.Stage == GGOStage.HalfTime) { eAuto.StartSecondHalf(); guard = 0; while (eAuto.Stage == GGOStage.Playing && guard++ < 120 * 60) eAuto.Advance(GGOMatchEngine.Dt); }
            var sum = eAuto.Summary ?? eAuto.BuildSummary();
            int uses = eAuto.Events.FindAll(ev => ev.type == "skillLaunch" && ev.skillId == "curve_drop_bounce_shot").Count;
            Check("带曲坠弹地射球的森巴自动对局正常完赛（2×15s）", eAuto.Stage == GGOStage.FullTime && sum.players.Count == 10 && eAuto.Teams[0].def.teamId == "samba", $"stage={eAuto.Stage} score={sum.score[0]}:{sum.score[1]} 曲坠弹地射球出脚={uses}");
            Debug.Log($"GGO_V073_DONE passed={pass} failed={fail}");
        }
    }
}
