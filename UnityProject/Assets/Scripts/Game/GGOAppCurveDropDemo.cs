using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

namespace GGO
{
    /// <summary>V0.7.3 阶段4：真实 Windows 构建内的曲坠弹地射球演示（-curvedropdemo）。走真实 UI 绝招选择/CastSelectedSkill 与比赛引擎，
    /// 观察飞行下坠、首次触地速度突变、唯一 skillTrajectoryChange 事件。属于脚本化演示，不改写玩家档案/任务。</summary>
    public partial class GGOApp
    {
        readonly System.Collections.Generic.List<string> curveDropLog = new System.Collections.Generic.List<string>();

        void LogCurveDropStep(string name, bool ok, string detail)
        {
            string line = $"GGO_CURVEDROP {name} => {(ok ? "ok" : "fail")}" + (string.IsNullOrEmpty(detail) ? "" : " :: " + detail);
            curveDropLog.Add(line); Debug.Log(line);
            try
            {
                Directory.CreateDirectory(ArtifactsDir());
                File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-curvedrop-smoke.log"), curveDropLog, Encoding.UTF8);
            }
            catch { }
        }

        IEnumerator RunCurveDropDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-curvedrop-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            // 1) 部署界面选择森巴队（与 UI 的球队选择同一路径 SelectPlayerTeam）、领队高迅、2×15s
            SelectPlayerTeam("samba"); leaderIdChoice = "gao_xun"; setupMode = GGOMatchMode.Exhibition; halfSecondsChoice = 15f;
            RebuildSetup(); yield return new WaitForSecondsRealtime(0.45f);
            bool setupOk = playerTeamIdChoice == "samba" && starters.Count == 5 && starters.Exists(id => id == "samba_wuji") && previewFormationId.StartsWith("samba_") && ValidateStarters() == null;
            LogCurveDropStep("setup_samba_leader", setupOk, $"starters={starters.Count} formation={previewFormationId} leader={leaderIdChoice} validate={ValidateStarters() ?? "ok"}");
            if (captureEnabled)
            {
                yield return new WaitForSecondsRealtime(0.25f); yield return Capture(shotDir, "01-setup-samba.png");
            }
            // 2) 开赛
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.3f);
            bool live = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "samba";
            LogCurveDropStep("match_started_samba", live, engine != null ? $"{engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId} leader={engine.Config.activeLeaderId}" : "engine null");
            if (!live) { yield return FinishCurveDropDemo(); yield break; }
            yield return WaitForLive();
            // 3) 只布置球权/位置/能量与暂停 AI 判定（标准演示夹具，不绕过技能校验）；用真实 UI 名单选择与绝招按钮释放
            engine.DebugHoldAll(true);
            engine.DebugGiveBall("samba_wuji", 1.2f, 0.05f, 95f, 0f);
            engine.Advance(GGOMatchEngine.Dt * 2);
            yield return null;
            SelectTarget("samba_wuji"); yield return null;
            var list = engine.Skills.SkillsForPlayer("samba_wuji");
            int idx = list.FindIndex(s => s.skillId == "curve_drop_bounce_shot");
            bool offered = idx >= 0;
            if (offered) selectedSkillIndex = idx;
            yield return null;
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "02-wuji-skill-selected.png"); }
            LogCurveDropStep("skill_offered_in_wuji_list", offered, $"index={idx} total={list.Count} selected={selectedSkillIndex}");
            int castBefore = engine.Events.FindAll(e => e.type == "skillCast" && e.skillId == "curve_drop_bounce_shot").Count;
            CastSelectedSkill(); yield return new WaitForSecondsRealtime(0.05f);
            int castAfter = engine.Events.FindAll(e => e.type == "skillCast" && e.skillId == "curve_drop_bounce_shot").Count;
            // 4) 轮询真实飞行：记录起脚后 ActiveShot 的弹道参数、观测到的事件与轨迹变化
            bool launched = false, sawDropFlags = false, sawBounceEvent = false, leftGround = false, bounceAgain = false; float apex = 0f, minSpeedAfterBounce = float.MaxValue, maxYBeforeBounce = 0f;
            int trajEvents = 0; float t = 0f; float startReal = Time.realtimeSinceStartup; float shotStart = engine.TotalClockMs; float bounceAtClock = -1f; float shotPowerSpeed = 0f;
            var prevVel = engine.Ball.vel; float prevY = engine.Ball.pos.y;
            while (Time.realtimeSinceStartup - startReal < 4.5f && engine.Stage == GGOStage.Playing)
            {
                var a = engine.ActiveShot;
                if (a != null && a.skillId == "curve_drop_bounce_shot")
                {
                    if (!launched) { launched = true; shotPowerSpeed = Mathf.Sqrt(engine.Ball.vel.x * engine.Ball.vel.x + engine.Ball.vel.z * engine.Ball.vel.z); }
                    if (a.dropGravity > 0f && a.bounceDamp > 0f && Mathf.Abs(a.bounceSideKick) > 0.01f && a.bounceVYScale < 1f) sawDropFlags = true;
                    if (a.bounceDone) { if (!sawBounceEvent) { bounceAtClock = engine.TotalClockMs - shotStart; trajEvents = engine.Events.FindAll(e => e.type == "skillTrajectoryChange" && e.skillId == "curve_drop_bounce_shot").Count; } sawBounceEvent = true; }
                }
                if (engine.Ball.pos.y > apex) apex = engine.Ball.pos.y;
                if (!leftGround && engine.Ball.pos.y > engine.Arena.BallRadius + 0.008f) leftGround = true;
                yield return null;
            }
            int totalTraj = engine.Events.FindAll(e => e.type == "skillTrajectoryChange" && e.skillId == "curve_drop_bounce_shot").Count;
            LogCurveDropStep("cast_via_ui_success", castAfter > castBefore, $"castEvents={castBefore}->{castAfter} launched={launched}");
            LogCurveDropStep("active_shot_has_drop_bounce_params", launched && sawDropFlags, $"apex={apex:0.000}m flightSpeedStart={shotPowerSpeed:0.00}m/s leftGround={leftGround}");
            LogCurveDropStep("bounce_trajectory_event_once", sawBounceEvent && totalTraj == 1, $"skillTrajectoryChange={totalTraj} bounceAfterShotMs={bounceAtClock:0} totalSkillsLaunched={engine.Events.FindAll(e => e.type == "skillLaunch").Count}");
            LogCurveDropStep("match_still_running", engine.Stage == GGOStage.Playing && engine.TickCount > 0, $"stage={engine.Stage} half={engine.Half} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            engine.DebugHoldAll(false);
            // 5) 让本场自然打完（2×15s），验证带曲坠弹地射球的森巴队正常完赛且终场不写用户存档
            float waitStart = Time.realtimeSinceStartup;
            while (engine.Stage == GGOStage.Playing && Time.realtimeSinceStartup - waitStart < 34f) yield return new WaitForSecondsRealtime(0.25f);
            if (engine.Stage == GGOStage.HalfTime) { yield return new WaitForSecondsRealtime(0.4f); StartSecondHalf(); }
            waitStart = Time.realtimeSinceStartup;
            while (engine.Stage == GGOStage.Playing && Time.realtimeSinceStartup - waitStart < 34f) yield return new WaitForSecondsRealtime(0.25f);
            yield return new WaitForSecondsRealtime(0.5f);
            LogCurveDropStep("full_time_reached", engine.Stage == GGOStage.FullTime && reportShown, $"stage={engine.Stage} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            yield return FinishCurveDropDemo();
        }

        string previewTeamIdForDemo() => playerTeamIdChoice;

        IEnumerator FinishCurveDropDemo()
        {
            LogCurveDropStep("curvedrop_demo_complete", true, "V0.7.3 curve drop bounce shot runtime demo done");
            yield return new WaitForSecondsRealtime(0.3f);
            Application.Quit(0);
        }
    }
}
