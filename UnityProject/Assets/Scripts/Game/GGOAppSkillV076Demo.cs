using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace GGO
{
    /// <summary>V0.7.6 阶段4：真实构建内运行时演示 —— 连击射门排队/高弧线（-combodemo）与复制术/复刻术学习+复刻按钮（-learnedsdemo）。
    /// 走真实部署 UI 入口 StartMatchFromSetup / SelectPlayerTeam、真实 CastSelectedSkill 与真实 ReuseLearned 按钮 onClick；脚本化演示不写用户存档。</summary>
    public partial class GGOApp
    {
        readonly List<string> skillV076Log = new List<string>();

        void LogV076(string name, bool ok, string detail)
        {
            string line = $"GGO_V076 {name} => {(ok ? "ok" : "fail")}" + (string.IsNullOrEmpty(detail) ? "" : " :: " + detail);
            skillV076Log.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-v076-smoke.log"), skillV076Log, Encoding.UTF8); } catch { }
        }

        IEnumerator RunComboDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-combo-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            SelectPlayerTeam("flying_bird"); leaderIdChoice = "gao_xun"; setupMode = GGOMatchMode.Exhibition; halfSecondsChoice = 12f;
            RebuildSetup(); yield return new WaitForSecondsRealtime(0.4f);
            LogV076("setup_flying_bird", playerTeamIdChoice == "flying_bird" && starters.Count == 5 && starters.Contains("flying_bird_hayabusa") && ValidateStarters() == null, $"team={playerTeamIdChoice} formation={previewFormationId} validate={ValidateStarters() ?? "ok"}");
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.3f);
            bool live = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "flying_bird";
            LogV076("match_started", live, engine != null ? $"{engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId}" : "engine null");
            if (!live) { yield return FinishV076(); yield break; }
            yield return WaitForLive();
            engine.DebugHoldAll(true); engine.DebugGiveBall("flying_bird_hayabusa", 1.0f, 0.05f, 95f, 0f); engine.Advance(GGOMatchEngine.Dt * 2);
            yield return null; SelectTarget("flying_bird_hayabusa"); yield return null;
            var list = engine.Skills.SkillsForPlayer("flying_bird_hayabusa");
            int idx = list.FindIndex(s => s.skillId == "kendo_combo_wave");
            LogV076("kendo_offered", idx >= 0, $"index={idx} total={list.Count} skills={string.Join(",", list.ConvertAll(s => s.skillId).ToArray())}");
            if (idx >= 0) selectedSkillIndex = idx;
            RefreshGameUi(); yield return null;
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "01-kendo-selected.png"); }
            int castBefore = engine.Events.FindAll(e => e.type == "skillCast" && e.skillId == "kendo_combo_wave").Count;
            CastSelectedSkill();
            float waitStart = Time.realtimeSinceStartup; bool launched = false; float maxY = 0f; float maxVy = 0f; int queueAtLaunch = -1; int totalAtLaunch = -1; bool sawWave = false, sawSave = false;
            while (Time.realtimeSinceStartup - waitStart < 1.2f && engine.Stage == GGOStage.Playing)
            {
                if (engine.ActiveShot != null && engine.ActiveShot.skillId == "kendo_combo_wave")
                {
                    if (!launched) { launched = true; queueAtLaunch = engine.ComboFollowUpsPending; totalAtLaunch = engine.ComboWavesTotal; }
                    maxY = Mathf.Max(maxY, engine.Ball.pos.y); maxVy = Mathf.Max(maxVy, engine.Ball.vel.y);
                }
                if (engine.Events.Exists(e => e.type == "comboWave")) sawWave = true;
                if (engine.Events.Exists(e => e.type == "save")) sawSave = true;
                yield return null;
            }
            int castAfter = engine.Events.FindAll(e => e.type == "skillCast" && e.skillId == "kendo_combo_wave").Count;
            LogV076("cast_via_ui", castAfter > castBefore, $"cast={castBefore}->{castAfter} launched={launched}");
            LogV076("kendo_queued_followup", launched && queueAtLaunch == 1 && totalAtLaunch == 1 && engine.Events.FindAll(e => e.type == "skillLaunch" && e.skillId == "kendo_combo_wave").Count >= 1, $"queueAtLaunch={queueAtLaunch} totalAtLaunch={totalAtLaunch} maxBallY={maxY:0.000}m maxVy={maxVy:0.00} wavesDone={engine.ComboWavesDone} save={sawSave} waveEvent={sawWave}");
            LogV076("kendo_high_arc", maxY > 0.3f || maxVy > 2.5f, $"maxBallY={maxY:0.000}m (门框高 0.5m) maxVy={maxVy:0.00}m/s");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "02-kendo-flight.png"); }
            LogV076("score_sane", engine.Teams[0].score >= 0 && engine.Teams[0].score <= 9 && engine.Stage == GGOStage.Playing, $"stage={engine.Stage} score={engine.Teams[0].score}:{engine.Teams[1].score} (普通判定得到的比分；后续波仅脱手/封堵改变方向时触发)");
            yield return FinishV076();
        }

        IEnumerator RunLearnedsDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-learneds-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            SelectPlayerTeam("shura"); leaderIdChoice = "gao_xun"; setupMode = GGOMatchMode.Exhibition; halfSecondsChoice = 12f;
            RebuildSetup(); yield return new WaitForSecondsRealtime(0.4f);
            LogV076("setup_shura", playerTeamIdChoice == "shura" && starters.Count == 5 && starters.Contains("shura_fuke") && ValidateStarters() == null, $"team={playerTeamIdChoice} formation={previewFormationId} starters={string.Join(",", starters)} validate={ValidateStarters() ?? "ok"}");
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.3f);
            bool live = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "shura";
            LogV076("match_started", live, engine != null ? $"{engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId}" : "engine null");
            if (!live) { yield return FinishV076(); yield break; }
            yield return WaitForLive();
            engine.DebugHoldAll(true);
            // 对手（柏亚斯·眼镜蛇）真实释放 cobra_shot —— 让学习者观察
            engine.DebugGiveBall("baiyasi_cobra", -1.0f, 0.05f, 95f, 0f); yield return null;
            var foeCast = engine.CastSkill(1, "baiyasi_cobra", "cobra_shot");
            LogV076("opponent_real_cast", foeCast.ok, $"cobra_shot={(foeCast.ok ? "ok" : foeCast.reason)}");
            // 观察必须在复制术本体之前：把复刻放到对方附近、持球并选中复制术
            engine.DebugGiveBall("shura_fuke", -0.6f, 0.05f, 99f, 0f); engine.Advance(GGOMatchEngine.Dt);
            engine.DebugPlacePlayer("baiyasi_cobra", -1.0f, 0.05f); engine.DebugPlacePlayer("shura_fuke", -0.66f, 0.05f);
            yield return null; SelectTarget("shura_fuke"); yield return null;
            var list = engine.Skills.SkillsForPlayer("shura_fuke");
            int idx = list.FindIndex(s => s.skillId == "copy_technique");
            LogV076("copy_offered", idx >= 0, $"index={idx} total={list.Count}");
            if (idx >= 0) selectedSkillIndex = idx;
            RefreshGameUi(); yield return null;
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "01-fuke-copy-selected.png"); }
            CastSelectedSkill();
            yield return new WaitForSecondsRealtime(0.05f);
            var fuke = engine.FindPlayer("shura_fuke");
            bool learned = fuke != null && fuke.learnedSkillId == "cobra_shot" && engine.Events.Exists(e => e.type == "skillLearned" && e.skillId == "cobra_shot");
            LogV076("learned_via_ui_cast", learned, $"learned={fuke?.learnedSkillId} from={fuke?.learnedSkillFrom} until={fuke?.learnedSkillUntil:0}ms events={(fuke != null && fuke.learnedSkillId == "cobra_shot" ? "skillLearned" : "none")}");
            // 等动作锁结束并由每帧 RefreshGameUi 更新“复刻”按钮状态
            yield return new WaitForSecondsRealtime(0.45f);
            Button rb = null; foreach (var b in Resources.FindObjectsOfTypeAll<Button>()) { if (b != null && b.gameObject.activeInHierarchy && b.name == "ReuseLearned") { rb = b; break; } }
            string label0 = rb != null ? GGOUiKit.LabelOf(rb).text : "missing";
            bool ready0 = rb != null && rb.interactable;
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "02-reuse-button-ready.png"); }
            LogV076("reuse_button_ready", rb != null && ready0 && label0.Contains("复刻"), $"label={label0} interactable={ready0} hasBall={fuke?.HasBall} lock={fuke?.actionLock:0.00} elig={(engine.Skills.CheckReuseEligibility(engine, fuke) ?? "ok")}");
            int reusedBefore = engine.Events.FindAll(e => e.type == "skillReused").Count;
            if (ready0) { rb.onClick.Invoke(); }
            yield return new WaitForSecondsRealtime(0.12f);
            int reusedAfter = engine.Events.FindAll(e => e.type == "skillReused").Count;
            bool reused = reusedAfter > reusedBefore && engine.Events.Exists(e => e.type == "skillReused" && e.skillId == "cobra_shot");
            LogV076("reuse_button_click_real_reuse", reused, $"events={reusedBefore}->{reusedAfter} activeShot={engine.ActiveShot?.skillId} power={engine.ActiveShot?.power:0.000} learnedAfter={fuke?.learnedSkillId ?? "consumed"}");
            // 复刻后记录已消耗 → 按钮随即变“未就绪”/不可点击
            yield return new WaitForSecondsRealtime(0.25f);
            string label1 = rb != null ? GGOUiKit.LabelOf(rb).text : "missing"; bool ready1 = rb != null && rb.interactable;
            LogV076("reuse_button_consumed", rb != null && !ready1 && (label1.Contains("未就绪") || label1.Contains("复刻")), $"label={label1} interactable={ready1}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "03-reuse-fired.png"); }
            LogV076("score_sane", engine.Stage == GGOStage.Playing && engine.Teams[0].score >= 0 && engine.Teams[0].score <= 9, $"stage={engine.Stage} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            yield return FinishV076();
        }

        /// <summary>V0.7.6 阶段4：运行时演示“门将脱手扑出 → 剑道连击波第二波”真实分支。
        /// 用 Time.timeScale=0 冻结实时循环，由演示手动 engine.Advance 驱动（确定性）；逐个 seed 重开真实比赛，直到真实 SaveByKeeper 脱手分支触发 comboWave。
        /// 不绕过任何判定：出脚走 engine.CastSkill（与 UI 同一入口），门将扑救/脱手/后续波全部由引擎真实计算。</summary>
        IEnumerator RunComboDropDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-combodrop-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            var team = db.Team("flying_bird");
            bool found = false; int foundSeed = 0; string foundDetail = "";
            for (int attempt = 0; attempt < 90 && !found; attempt++)
            {
                int seed = 20260810 + attempt;
                var cfg2 = new GGOMatchConfig { activeLeaderId = "gao_xun", playerTeamId = "flying_bird", starters = new List<string>(team.playerIds), formationId = team.defaultFormationId, opponentTeamId = "baiyasi", halfSeconds = 30f, seed = seed, applyGrowth = false, autoSkills = false, mode = GGOMatchMode.Exhibition };
                StartMatch(cfg2); yield return null; yield return null;
                Time.timeScale = 0f; // 冻结实时推进，改由本协程手动 Advance（确定性）
                engine.DebugHoldAll(true);
                // 门将保持开球默认站位（不移动）；不同 seed 改变射门误差，寻找真实门将扑救（脱手/抱住）分支
                engine.DebugGiveBall("flying_bird_hayabusa", 1.0f, 0.05f, 95f, 0f); engine.Advance(GGOMatchEngine.Dt * 2);
                var r = engine.CastSkill(0, "flying_bird_hayabusa", "kendo_combo_wave");
                bool launched = false, sawSave = false, sawDrop = false, sawHold = false, sawGoal = false, sawWave = false; int waveCount = 0; float maxY = 0f; int saveTick = -1, waveTick = -1;
                for (int i = 0; i < 300 && engine.Stage == GGOStage.Playing; i++)
                {
                    engine.Advance(GGOMatchEngine.Dt);
                    if (engine.ActiveShot != null && engine.ActiveShot.skillId == "kendo_combo_wave") { launched = true; maxY = Mathf.Max(maxY, engine.Ball.pos.y); }
                    if (!sawSave && engine.Events.Exists(e => e.type == "save")) { sawSave = true; saveTick = i; if (engine.CarrierId != null) sawHold = true; else sawDrop = true; }
                    if (engine.Events.Exists(e => e.type == "goal")) sawGoal = true;
                    int wc = engine.Events.FindAll(e => e.type == "comboWave").Count;
                    if (wc > waveCount) { waveCount = wc; sawWave = true; if (waveTick < 0) waveTick = i; }
                    if (sawWave) break;
                    if (sawSave && sawHold) break;
                    if (sawGoal) break;
                    if (sawSave && sawDrop && i - saveTick > 60) break; // 脱手后 0.5s 内应触发；未触发则记录
                }
                string outcome = $"seed={seed} cast={(r.ok ? "ok" : r.reason)} launched={launched} maxY={maxY:0.000} save={sawSave} drop={sawDrop} hold={sawHold} goal={sawGoal} wave={sawWave} waveCount={waveCount} saveTick={saveTick} waveTick={waveTick} pending={engine.ComboFollowUpsPending} wavesDone={engine.ComboWavesDone} score={engine.Teams[0].score}:{engine.Teams[1].score}";
                Debug.Log("GGO_V076_DROP_TRY " + outcome);
                if (sawWave && sawDrop && waveCount >= 1)
                {
                    found = true; foundSeed = seed; foundDetail = outcome;
                    LogV076("drop_branch_found", true, outcome);
                    LogV076("drop_save_then_wave", waveTick > saveTick && saveTick >= 0 && waveTick - saveTick >= 1, $"saveTick={saveTick} waveTick={waveTick} gapTicks={waveTick - saveTick} (0.18s≈{Mathf.RoundToInt(0.18f / GGOMatchEngine.Dt)} ticks)");
                    LogV076("second_wave_is_real_shot", engine.Events.FindAll(e => e.type == "comboWave" && e.skillId == "kendo_combo_wave").Count >= 1 && engine.Events.FindAll(e => e.type == "skillLaunch" && e.skillId == "kendo_combo_wave").Count >= 1, $"comboWaveEvents={engine.Events.FindAll(e => e.type == "comboWave").Count} skillLaunchEvents={engine.Events.FindAll(e => e.type == "skillLaunch" && e.skillId == "kendo_combo_wave").Count} wavesDone={engine.ComboWavesDone}");
                    if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "01-drop-followup-wave.png"); }
                }
                else if (attempt < 3 || sawSave) LogV076("drop_try_" + attempt, true, outcome);
                Time.timeScale = 1f;
            }
            LogV076("drop_branch_summary", found, found ? $"found at seed={foundSeed}: {foundDetail}" : "no drop-save scenario found in 90 seeds (honest: branch covered by core state-machine tests only)");
            Time.timeScale = 1f;
            yield return FinishV076();
        }
        IEnumerator FinishV076()
        {
            LogV076("skill_v076_demo_complete", true, "done");
            yield return new WaitForSecondsRealtime(0.25f); Application.Quit(0);
        }
    }
}
