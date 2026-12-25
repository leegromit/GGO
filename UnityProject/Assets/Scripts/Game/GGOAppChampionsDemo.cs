using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace GGO
{
    /// <summary>V0.7.14 阶段5：冠军联赛杯运行时 UI 全流程演示（-championsdemo）。
    /// 使用临时存档根目录（GGOSaveSystem.RootOverride）避免污染用户 slot1；真实点击主菜单 Events / PickChampions / Start / PlayNext / Claim 按钮。
    /// 第一场 1/4 决赛（探戈 vs 恶魔之名）由真实 PlayNext 启动真实比赛；为演示确定性用 DebugSetScore(2,0) 设定比分后手动推进到终场（真实终场回写/报告 UI）；
    /// 其余 6 场用 GGOEventSystem.RecordResult 核心 API 在临时存档上完成（混合路径，如实记录）。</summary>
    public partial class GGOApp
    {
        readonly List<string> championsLog = new List<string>();

        void LogChamp(string name, bool ok, string detail)
        {
            string line = $"GGO_CHAMPIONS {name} => {(ok ? "ok" : "fail")}" + (string.IsNullOrEmpty(detail) ? "" : " :: " + detail);
            championsLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-v0714-championsdemo.log"), championsLog, Encoding.UTF8); } catch { }
        }

        IEnumerator FinishChamp()
        {
            LogChamp("champions_demo_complete", true, "done");
            yield return new WaitForSecondsRealtime(0.25f); Application.Quit(0);
        }

        /// <summary>V0.7.17：从剧情菜单真实点击 Play 启动剧情比赛；为演示确定性用 DebugSetScore(2,0)+DebugHoldAll+Time.timeScale=0 手动推进到终场（真实终场回写/报告 UI），随后清报告回主菜单。</summary>
        IEnumerator PlayDeterministicStoryMatch(string oppId, string tag)
        {
            string d; bool clicked = ClickUi("Play", out d); yield return new WaitForSecondsRealtime(1.4f);
            bool live = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "chizu" && engine.Teams[1].def.teamId == oppId;
            LogChamp(tag + "_play_real_match", clicked && live, engine != null ? $"clicked={clicked} {engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId} stage={engine.Stage} half={engine.Config.halfSeconds}" : "engine null");
            if (!live) yield break;
            Time.timeScale = 0f; engine.DebugHoldAll(true); engine.DebugSetScore(2, 0);
            int guard = 0; while (engine.Stage == GGOStage.Playing && guard++ < 200000) engine.Advance(GGOMatchEngine.Dt);
            if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); guard = 0; while (engine.Stage == GGOStage.Playing && guard++ < 200000) engine.Advance(GGOMatchEngine.Dt); }
            Time.timeScale = 1f; yield return new WaitForSecondsRealtime(0.6f);
            LogChamp(tag + "_fulltime_report", engine.Stage == GGOStage.FullTime && reportShown, $"stage={engine.Stage} reportShown={reportShown} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            ClearOverlay(); ShowMainMenu(); yield return new WaitForSecondsRealtime(0.3f);
        }

        IEnumerator RunChampionsDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-champions-shots"); Directory.CreateDirectory(shotDir);
            string tempRoot = Path.Combine(Application.persistentDataPath, "champions_demo_" + System.Guid.NewGuid().ToString("N")); // 使用 persistentDataPath 下的临时子目录（可写；RootOverride 隔离用户 slot1）
            string oldRoot = GGOSaveSystem.RootOverride;
            GGOSaveSystem.RootOverride = tempRoot;
            try { Directory.CreateDirectory(tempRoot); } catch { }
            yield return new WaitForSecondsRealtime(1.2f);
            string err, d;
            var data = GGOSaveSystem.CreateNew(db, "slot1", "冠军联赛杯演示", "chizu");
            bool savedNew = GGOSaveSystem.Save("slot1", data, out err);
            LogChamp("temp_save_created", savedNew && data != null, $"root={tempRoot} save={savedNew} {err}");

            // 1) 真实点击主菜单 Events → 赛事菜单；PickChampions 应存在但未解锁（interactable=false）
            bool open = ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.3f);
            Button pc = null; var pcGo = GameObject.Find("PickChampions"); if (pcGo != null) pc = pcGo.GetComponent<Button>();
            bool menu = UiActive("EventMenuRoot") && pc != null;
            bool locked = pc != null && GGOUiKit.LabelOf(pc).text.Contains("完成群星挑战杯后开放"); // 锁定态：按钮可点但回调只提示，标签为“完成群星挑战杯后开放”
            LogChamp("events_menu_locked_button", open && menu && locked, $"open={open} menu={menu} interactable={(pc != null ? pc.interactable.ToString() : "missing")} label={(pc != null ? GGOUiKit.LabelOf(pc).text : "")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "01-events-locked.png"); }
            if (pc != null) pc.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.25f);
            LogChamp("locked_click_blocked", selectedEventId == "rookie_cup" && UiActive("EventMenuRoot"), $"selected={selectedEventId}");
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 2) 在临时存档上准备前置进度：完成并领取新星杯 + 群星挑战杯（核心 API，模拟玩家已完成前两项赛事）
            GGOSaveSystem.Load("slot1", out data, out err);
            if (data == null) { LogChamp("prereq_load_failed", false, err); GGOSaveSystem.RootOverride = oldRoot; yield return FinishChamp(); yield break; }
            GGOEventSystem.StartEvent(data, "rookie_cup"); GGOEventSystem.RecordResult(data, 0, 2, 1); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 1, 0); GGOEventSystem.ClaimRewards(data);
            GGOEventSystem.StartEvent(data, "challenge_cup"); GGOEventSystem.RecordResult(data, 0, 2, 0); GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 1, 0); GGOEventSystem.RecordResult(data, 4, 2, 1); GGOEventSystem.RecordResult(data, 5, 1, 0); GGOEventSystem.RecordResult(data, 6, 3, 2); GGOEventSystem.ClaimRewards(data);
            GGOSaveSystem.Save("slot1", data, out err);
            LogChamp("prereq_prepared", data.profile.completedEventIds.Contains("rookie_cup") && data.profile.completedEventIds.Contains("challenge_cup"), $"completed={string.Join(",", data.profile.completedEventIds.ToArray())} coins={data.profile.coins}");

            // 3) 再次真实点击 Events → PickChampions 应已解锁（interactable=true）→ 点击切换 → selectedEventId=champions_cup
            ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.3f);
            pcGo = GameObject.Find("PickChampions"); pc = pcGo != null ? pcGo.GetComponent<Button>() : null;
            bool unlocked = pc != null && GGOUiKit.LabelOf(pc).text.Contains("切换：冠军联赛杯");
            LogChamp("events_menu_unlocked_button", unlocked, $"interactable={(pc != null ? pc.interactable.ToString() : "missing")} label={(pc != null ? GGOUiKit.LabelOf(pc).text : "")}");
            if (pc != null) pc.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.3f);
            LogChamp("pick_champions_selected", selectedEventId == "champions_cup" && UiActive("EventMenuRoot"), $"selected={selectedEventId}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "02-events-unlocked.png"); }

            // 4) 真实点击 Start → 开始冠军联赛杯（临时存档写入 activeEvent）
            ClickUi("Start", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool started = data.activeEvent != null && data.activeEvent.eventId == "champions_cup" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures.Count == 4;
            LogChamp("start_event_via_ui", started, $"event={data.activeEvent?.eventId} stage={data.activeEvent?.stage} n={data.activeEvent?.fixtures.Count}");

            // 5) 真实点击 PlayNext → 启动真实比赛 探戈 vs 恶魔之名
            ClickUi("PlayNext", out d); yield return new WaitForSecondsRealtime(1.4f);
            bool live = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "tango" && engine.Teams[1].def.teamId == "demon";
            LogChamp("play_next_real_match", live, engine != null ? $"{engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId} stage={engine.Stage} half={engine.Config.halfSeconds}" : "engine null");
            if (!live) { GGOSaveSystem.RootOverride = oldRoot; yield return FinishChamp(); yield break; }

            // 6) 演示确定性：DebugSetScore(2,0) 设定比分 + DebugHoldAll(true)，Time.timeScale=0 手动推进到终场（真实 HalfTime→StartSecondHalf→FullTime→终场回写/报告 UI）
            Time.timeScale = 0f;
            engine.DebugHoldAll(true); engine.DebugSetScore(2, 0);
            int guard = 0; while (engine.Stage == GGOStage.Playing && guard++ < 200000) engine.Advance(GGOMatchEngine.Dt);
            if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); guard = 0; while (engine.Stage == GGOStage.Playing && guard++ < 200000) engine.Advance(GGOMatchEngine.Dt); }
            Time.timeScale = 1f;
            yield return new WaitForSecondsRealtime(0.6f);
            bool full = engine.Stage == GGOStage.FullTime && reportShown;
            LogChamp("match_fulltime_report", full, $"stage={engine.Stage} reportShown={reportShown} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "03-fulltime-report.png"); }
            GGOSaveSystem.Load("slot1", out data, out err);
            // 仅第 1 场 1/4 决赛已赛：阶段仍为 QuarterFinal（需四场全赛完才生成半决赛），fixture[0] 已写入 2:0
            bool recorded = data.activeEvent != null && data.activeEvent.eventId == "champions_cup" && data.activeEvent.fixtures[0].played && data.activeEvent.fixtures[0].homeGoals == 2 && data.activeEvent.fixtures[0].awayGoals == 0 && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures.Count == 4;
            LogChamp("event_result_recorded_on_fulltime", recorded, $"stage={data.activeEvent?.stage} f0={data.activeEvent?.fixtures[0].homeGoals}:{data.activeEvent?.fixtures[0].awayGoals} played={data.activeEvent?.fixtures[0].played} n={data.activeEvent?.fixtures.Count}");

            // 7) 其余 6 场用核心 API 在临时存档上完成（混合路径）：神盾>大黄蜂、飞轮>军狼、飞鸟>一清、探戈>神盾、飞轮>飞鸟、探戈>飞轮
            GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 0, 2);
            GGOEventSystem.RecordResult(data, 4, 1, 0); GGOEventSystem.RecordResult(data, 5, 2, 1); GGOEventSystem.RecordResult(data, 6, 2, 1);
            GGOSaveSystem.Save("slot1", data, out err);
            LogChamp("bracket_completed_core_api", data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "tango", $"stage={data.activeEvent.stage} champion={data.activeEvent.championTeamId} fixtures={data.activeEvent.fixtures.Count}");

            // 8) 回到主菜单 → 真实点击 Events → Claim 按钮应出现 → 点击领取奖励
            ClearOverlay(); ShowMainMenu(); yield return new WaitForSecondsRealtime(0.3f);
            ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.3f);
            bool claimVisible = UiActive("Claim");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "04-claim-ready.png"); }
            int coinsBefore = data.profile.coins;
            ClickUi("Claim", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool claimed = data.activeEvent.rewardsClaimed && data.profile.coins == coinsBefore + 1200 && data.profile.unlockedTeamIds.Contains("demon") && data.profile.unlockedPlayerIds.Contains("demon_heidi") && data.profile.unlockedSkillIds.Contains("demon_dragon_shot") && data.profile.completedEventIds.Contains("champions_cup");
            LogChamp("claim_rewards_via_ui", claimVisible && claimed, $"claimVisible={claimVisible} coins={coinsBefore}->{data.profile.coins} claimed={data.activeEvent.rewardsClaimed} completed={string.Join(",", data.profile.completedEventIds.ToArray())}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "05-claimed.png"); }

            // 8b) V0.7.15：Back → 主菜单 → 真实点击 Quests → 任务列表应显示 7 个任务并结算“冠军联赛杯冠军”任务（+500 金币）
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int coinsAfterClaim = data.profile.coins;
            bool openQuests = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool questDone = data != null && data.profile.completedQuestIds.Contains("champions_champion") && data.profile.coins == coinsAfterClaim + 500;
            bool questUi = UiActive("QuestMenuRoot") && UiActive("Q_champions_champion");
            LogChamp("quest_champions_champion_via_ui", openQuests && questDone && questUi, $"open={openQuests} questUi={questUi} coins={coinsAfterClaim}->{data?.profile.coins} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count} hasChampionsQuest={data?.profile.completedQuestIds.Contains("champions_champion")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "06-quests.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.2f);

            // 8b2) V0.7.21：第四项原创单机赛事「世界冠军杯」运行时 UI 验证——完成并领取冠军联赛杯后，真实点击 Events → PickWorldCup → Start
            bool openEvents2 = ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.35f);
            Button pwc = null; var pwcGo = GameObject.Find("PickWorldCup"); if (pwcGo != null) pwc = pwcGo.GetComponent<Button>();
            bool worldUnlocked = pwc != null && GGOUiKit.LabelOf(pwc).text.Contains("切换：世界冠军杯（8 队）");
            LogChamp("events_world_cup_unlocked_button", openEvents2 && worldUnlocked && UiActive("EventMenuRoot"), $"open={openEvents2} label={(pwc != null ? GGOUiKit.LabelOf(pwc).text : "missing")}");
            if (pwc != null) pwc.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            bool pickedWorld = selectedEventId == "world_cup";
            LogChamp("pick_world_cup_selected", pickedWorld, $"selected={selectedEventId}");
            bool startWorld = ClickUi("Start", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool worldStarted = data != null && data.activeEvent != null && data.activeEvent.eventId == "world_cup" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures != null && data.activeEvent.fixtures.Count == 4;
            LogChamp("start_world_cup_via_ui", startWorld && worldStarted, $"event={data?.activeEvent?.eventId} stage={data?.activeEvent?.stage} n={data?.activeEvent?.fixtures?.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "11-world-cup.png"); }

            // 8b3) V0.7.22：世界冠军杯完整 UI 流程——真实点击 PlayNext 启动第一场 1/4 决赛（探戈 vs 修罗门），确定性推进到终场并真实回写；其余 6 场核心 API 完成；回主菜单真实点击 Events → Claim 领取奖励；Quests 结算 world_champion
            ClickUi("PlayNext", out d); yield return new WaitForSecondsRealtime(1.4f);
            bool wcLive = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "tango" && engine.Teams[1].def.teamId == "shura";
            LogChamp("world_cup_play_next_real_match", wcLive, engine != null ? $"{engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId} stage={engine.Stage} half={engine.Config.halfSeconds}" : "engine null");
            if (!wcLive) { GGOSaveSystem.RootOverride = oldRoot; yield return FinishChamp(); yield break; }
            Time.timeScale = 0f; engine.DebugHoldAll(true); engine.DebugSetScore(2, 0);
            int wcGuard = 0; while (engine.Stage == GGOStage.Playing && wcGuard++ < 200000) engine.Advance(GGOMatchEngine.Dt);
            if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); wcGuard = 0; while (engine.Stage == GGOStage.Playing && wcGuard++ < 200000) engine.Advance(GGOMatchEngine.Dt); }
            Time.timeScale = 1f; yield return new WaitForSecondsRealtime(0.6f);
            bool wcFull = engine.Stage == GGOStage.FullTime && reportShown;
            LogChamp("world_cup_match_fulltime_report", wcFull, $"stage={engine.Stage} reportShown={reportShown} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "12-world-cup-fulltime.png"); }
            GGOSaveSystem.Load("slot1", out data, out err);
            bool wcRecorded = data.activeEvent != null && data.activeEvent.eventId == "world_cup" && data.activeEvent.fixtures[0].played && data.activeEvent.fixtures[0].homeGoals == 2 && data.activeEvent.fixtures[0].awayGoals == 0 && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures.Count == 4;
            LogChamp("world_cup_result_recorded_on_fulltime", wcRecorded, $"stage={data.activeEvent?.stage} f0={data.activeEvent?.fixtures[0].homeGoals}:{data.activeEvent?.fixtures[0].awayGoals} played={data.activeEvent?.fixtures[0].played} n={data.activeEvent?.fixtures?.Count}");
            // 其余 6 场核心 API：恶魔之名 1:0 神盾、大黄蜂 3:1 飞轮、军狼 0:2 飞鸟、探戈 1:0 恶魔之名、大黄蜂 2:1 飞鸟、探戈 2:1 大黄蜂
            GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 3, 1); GGOEventSystem.RecordResult(data, 3, 0, 2);
            GGOEventSystem.RecordResult(data, 4, 1, 0); GGOEventSystem.RecordResult(data, 5, 2, 1); GGOEventSystem.RecordResult(data, 6, 2, 1);
            GGOSaveSystem.Save("slot1", data, out err);
            LogChamp("world_cup_bracket_completed_core_api", data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "tango" && data.activeEvent.fixtures.Count == 7, $"stage={data.activeEvent.stage} champion={data.activeEvent.championTeamId} fixtures={data.activeEvent.fixtures.Count}");
            ClearOverlay(); ShowMainMenu(); yield return new WaitForSecondsRealtime(0.3f);
            ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.3f);
            bool wcClaimVisible = UiActive("Claim");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "13-world-cup-claim-ready.png"); }
            int wcCoinsBefore = data.profile.coins;
            ClickUi("Claim", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool wcClaimed = data.activeEvent.rewardsClaimed && data.profile.coins == wcCoinsBefore + 2000 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_huoshi") && data.profile.unlockedSkillIds.Contains("starlight_shot") && data.profile.completedEventIds.Contains("world_cup");
            LogChamp("world_cup_claim_rewards_via_ui", wcClaimVisible && wcClaimed, $"claimVisible={wcClaimVisible} coins={wcCoinsBefore}->{data.profile.coins} claimed={data.activeEvent.rewardsClaimed} completed={string.Join(",", data.profile.completedEventIds.ToArray())}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "14-world-cup-claimed.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int wcCoinsAfterClaim = data.profile.coins;
            bool wcOpenQuests = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool wcQuestDone = data != null && data.profile.completedQuestIds.Contains("world_champion") && data.profile.coins == wcCoinsAfterClaim + 800 && UiActive("Q_world_champion");
            LogChamp("quest_world_champion_via_ui", wcOpenQuests && wcQuestDone, $"open={wcOpenQuests} questUi={UiActive("Q_world_champion")} coins={wcCoinsAfterClaim}->{data?.profile.coins} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count} hasWorldQuest={data?.profile.completedQuestIds.Contains("world_champion")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "15-quests-9.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 8b4) V0.7.31：第五项原创单机赛事「精英联赛」完整 UI 流程——解锁按钮 → PickElite → Start → PlayNext 第一场（探戈 vs 修罗门）→ 终场回写 → 其余 6 场核心 API → Claim → Quests 11/11
            bool openElite = ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.35f);
            Button pe = null; var peGo = GameObject.Find("PickElite"); if (peGo != null) pe = peGo.GetComponent<Button>();
            bool eliteUnlocked = pe != null && GGOUiKit.LabelOf(pe).text.Contains("精英联赛（8 队）");
            LogChamp("elite_league_unlocked_button", openElite && eliteUnlocked && UiActive("EventMenuRoot"), $"open={openElite} label={(pe != null ? GGOUiKit.LabelOf(pe).text : "missing")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "15b-elite-league.png"); }
            if (pe != null) pe.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            bool eliteSelected = UiActive("EventMenuRoot") && UiActive("Start");
            LogChamp("elite_league_selected_via_ui", eliteSelected, $"selected={selectedEventId} startVisible={UiActive("Start")}");
            bool startElite = ClickUi("Start", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool eliteStarted = data != null && data.activeEvent != null && data.activeEvent.eventId == "elite_league" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures != null && data.activeEvent.fixtures.Count == 4;
            LogChamp("start_elite_league_via_ui", startElite && eliteStarted, $"event={data?.activeEvent?.eventId} stage={data?.activeEvent?.stage} n={data?.activeEvent?.fixtures?.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "15c-elite-league-start.png"); }
            ClickUi("PlayNext", out d); yield return new WaitForSecondsRealtime(1.4f);
            bool elLive = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "tango" && engine.Teams[1].def.teamId == "shura";
            LogChamp("elite_league_play_next_real_match", elLive, engine != null ? $"{engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId} stage={engine.Stage} half={engine.Config.halfSeconds}" : "engine null");
            if (!elLive) { GGOSaveSystem.RootOverride = oldRoot; yield return FinishChamp(); yield break; }
            Time.timeScale = 0f; engine.DebugHoldAll(true); engine.DebugSetScore(2, 0);
            int elGuard = 0; while (engine.Stage == GGOStage.Playing && elGuard++ < 200000) engine.Advance(GGOMatchEngine.Dt);
            if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); elGuard = 0; while (engine.Stage == GGOStage.Playing && elGuard++ < 200000) engine.Advance(GGOMatchEngine.Dt); }
            Time.timeScale = 1f; yield return new WaitForSecondsRealtime(0.6f);
            bool elFull = engine.Stage == GGOStage.FullTime && reportShown;
            LogChamp("elite_league_match_fulltime_report", elFull, $"stage={engine.Stage} reportShown={reportShown} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "15d-elite-league-fulltime.png"); }
            GGOSaveSystem.Load("slot1", out data, out err);
            bool elRecorded = data != null && data.activeEvent != null && data.activeEvent.eventId == "elite_league" && data.activeEvent.fixtures[0].played && data.activeEvent.fixtures[0].homeGoals == 2 && data.activeEvent.fixtures[0].awayGoals == 0 && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures.Count == 4;
            LogChamp("elite_league_result_recorded_on_fulltime", elRecorded, $"stage={data?.activeEvent?.stage} f0={data?.activeEvent?.fixtures[0].homeGoals}:{data?.activeEvent?.fixtures[0].awayGoals} played={data?.activeEvent?.fixtures[0].played} n={data?.activeEvent?.fixtures?.Count}");
            // 其余 6 场核心 API：恶魔之名 1:0 神盾、大黄蜂 2:0 飞轮、军狼 1:0 魔法幻影、探戈 2:0 恶魔之名、大黄蜂 2:0 军狼、探戈 2:0 大黄蜂
            GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 2, 0); GGOEventSystem.RecordResult(data, 3, 1, 0);
            GGOEventSystem.RecordResult(data, 4, 2, 0); GGOEventSystem.RecordResult(data, 5, 2, 0); GGOEventSystem.RecordResult(data, 6, 2, 0);
            GGOSaveSystem.Save("slot1", data, out err);
            LogChamp("elite_league_bracket_completed_core_api", data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "tango" && data.activeEvent.fixtures.Count == 7, $"stage={data.activeEvent.stage} champion={data.activeEvent.championTeamId} fixtures={data.activeEvent.fixtures.Count}");
            ClearOverlay(); ShowMainMenu(); yield return new WaitForSecondsRealtime(0.3f);
            ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.3f);
            bool elClaimVisible = UiActive("Claim");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "15e-elite-league-claim-ready.png"); }
            int elCoinsBefore = data.profile.coins;
            ClickUi("Claim", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool elClaimed = data != null && data.activeEvent != null && data.activeEvent.rewardsClaimed && data.profile.coins == elCoinsBefore + 3000 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save") && data.profile.completedEventIds.Contains("elite_league");
            LogChamp("elite_league_claim_rewards_via_ui", elClaimVisible && elClaimed, $"claimVisible={elClaimVisible} coins={elCoinsBefore}->{data?.profile.coins} claimed={data?.activeEvent?.rewardsClaimed} completed={string.Join(",", data?.profile.completedEventIds.ToArray())}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "15f-elite-league-claimed.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int elCoinsAfterClaim = data.profile.coins;
            bool elOpenQuests = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool elQuestDone = data != null && data.profile.completedQuestIds.Contains("elite_champion") && data.profile.completedQuestIds.Contains("all_events_master") && data.profile.coins == elCoinsAfterClaim + 2500 && UiActive("Q_elite_champion");
            LogChamp("quest_elite_champion_via_ui", elOpenQuests && elQuestDone, $"open={elOpenQuests} questUi={UiActive("Q_elite_champion")} coins={elCoinsAfterClaim}->{data?.profile.coins} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count} hasEliteQuest={data?.profile.completedQuestIds.Contains("elite_champion")}");
            bool allEventsQuest = data != null && data.profile.completedQuestIds.Contains("all_events_master") && UiActive("Q_all_events_master");
            LogChamp("quest_all_events_master_via_ui", elOpenQuests && allEventsQuest, $"questUi={UiActive("Q_all_events_master")} hasAllEventsQuest={data?.profile.completedQuestIds.Contains("all_events_master")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "15g-quests-11.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 8b2) V0.7.40：第六项原创单机赛事「巅峰联赛」完整 UI 流程——完成精英联赛并领取奖励后，真实点击 Events → PickPeakLeague → Start → PlayNext 第一场（探戈 vs 修罗门 2:0）→ 终场回写 → 其余 6 场核心 API → Claim +4000 金币 → Quests 18/18
            bool openPeak = ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.3f);
            Button pkl = null; var pklGo = GameObject.Find("PickPeakLeague"); if (pklGo != null) pkl = pklGo.GetComponent<Button>();
            bool peakLeagueUnlocked = pkl != null && GGOUiKit.LabelOf(pkl).text.Contains("巅峰联赛（8 队）");
            LogChamp("peak_league_unlocked_button", openPeak && peakLeagueUnlocked && UiActive("EventMenuRoot"), $"open={openPeak} label={(pkl != null ? GGOUiKit.LabelOf(pkl).text : "missing")}");
            if (pkl != null) pkl.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            bool peakSelected = UiActive("EventMenuRoot") && UiActive("Start");
            LogChamp("peak_league_selected_via_ui", peakSelected, $"selected={selectedEventId} startVisible={UiActive("Start")}");
            bool startPeak = ClickUi("Start", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool peakStarted = data != null && data.activeEvent != null && data.activeEvent.eventId == "peak_league" && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures != null && data.activeEvent.fixtures.Count == 4;
            LogChamp("start_peak_league_via_ui", startPeak && peakStarted, $"event={data?.activeEvent?.eventId} stage={data?.activeEvent?.stage} n={data?.activeEvent?.fixtures?.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "32-peak-league-start.png"); }
            ClickUi("PlayNext", out d); yield return new WaitForSecondsRealtime(1.4f);
            bool pkLive = engine != null && engine.Stage == GGOStage.Playing && engine.Teams[0].def.teamId == "tango" && engine.Teams[1].def.teamId == "shura";
            LogChamp("peak_league_play_next_real_match", pkLive, engine != null ? $"{engine.Teams[0].def.teamId} vs {engine.Teams[1].def.teamId} stage={engine.Stage} half={engine.Config.halfSeconds}" : "engine null");
            if (!pkLive) { GGOSaveSystem.RootOverride = oldRoot; yield return FinishChamp(); yield break; }
            Time.timeScale = 0f; engine.DebugHoldAll(true); engine.DebugSetScore(2, 0);
            int pkGuard = 0; while (engine.Stage == GGOStage.Playing && pkGuard++ < 200000) engine.Advance(GGOMatchEngine.Dt);
            if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); pkGuard = 0; while (engine.Stage == GGOStage.Playing && pkGuard++ < 200000) engine.Advance(GGOMatchEngine.Dt); }
            Time.timeScale = 1f; yield return new WaitForSecondsRealtime(0.6f);
            bool pkFull = engine.Stage == GGOStage.FullTime && reportShown;
            LogChamp("peak_league_match_fulltime_report", pkFull, $"stage={engine.Stage} reportShown={reportShown} score={engine.Teams[0].score}:{engine.Teams[1].score}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "33-peak-league-fulltime.png"); }
            GGOSaveSystem.Load("slot1", out data, out err);
            bool pkRecorded = data != null && data.activeEvent != null && data.activeEvent.eventId == "peak_league" && data.activeEvent.fixtures[0].played && data.activeEvent.fixtures[0].homeGoals == 2 && data.activeEvent.fixtures[0].awayGoals == 0 && data.activeEvent.stage == "QuarterFinal" && data.activeEvent.fixtures.Count == 4;
            LogChamp("peak_league_result_recorded_on_fulltime", pkRecorded, $"stage={data?.activeEvent?.stage} f0={data?.activeEvent?.fixtures[0].homeGoals}:{data?.activeEvent?.fixtures[0].awayGoals} played={data?.activeEvent?.fixtures[0].played} n={data?.activeEvent?.fixtures?.Count}");
            GGOEventSystem.RecordResult(data, 1, 1, 0); GGOEventSystem.RecordResult(data, 2, 2, 0); GGOEventSystem.RecordResult(data, 3, 1, 0);
            GGOEventSystem.RecordResult(data, 4, 2, 0); GGOEventSystem.RecordResult(data, 5, 2, 0); GGOEventSystem.RecordResult(data, 6, 2, 0);
            GGOSaveSystem.Save("slot1", data, out err);
            LogChamp("peak_league_bracket_completed_core_api", data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "tango" && data.activeEvent.fixtures.Count == 7, $"stage={data.activeEvent.stage} champion={data.activeEvent.championTeamId} fixtures={data.activeEvent.fixtures.Count}");
            ClearOverlay(); ShowMainMenu(); yield return new WaitForSecondsRealtime(0.3f);
            ClickUi("Events", out d); yield return new WaitForSecondsRealtime(0.3f);
            bool pkClaimVisible = UiActive("Claim");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "34-peak-league-claim-ready.png"); }
            int pkCoinsBefore = data.profile.coins;
            ClickUi("Claim", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool pkClaimed = data != null && data.activeEvent != null && data.activeEvent.rewardsClaimed && data.profile.coins == pkCoinsBefore + 4000 && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save") && data.profile.completedEventIds.Contains("peak_league");
            LogChamp("peak_league_claim_rewards_via_ui", pkClaimVisible && pkClaimed, $"claimVisible={pkClaimVisible} coins={pkCoinsBefore}->{data?.profile.coins} claimed={data?.activeEvent?.rewardsClaimed} completed={string.Join(",", data?.profile.completedEventIds.ToArray())}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "35-peak-league-claimed.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int pkCoinsAfterClaim = data.profile.coins;
            bool pkOpenQuests = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool pkQuestDone = data != null && data.profile.completedQuestIds.Contains("peak_champion") && data.profile.coins == pkCoinsAfterClaim + 1200 && UiActive("Q_peak_champion");
            LogChamp("quest_peak_champion_via_ui", pkOpenQuests && pkQuestDone, $"open={pkOpenQuests} questUi={UiActive("Q_peak_champion")} coins={pkCoinsAfterClaim}->{data?.profile.coins} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count} hasPeakChampionQuest={data?.profile.completedQuestIds.Contains("peak_champion")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "36-quests-18.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 8c) V0.7.16：第三条原创支线「冠军之路」运行时 UI 验证——在临时存档完成前两条支线后，真实点击 Story → PickChampionsStory → Next
            GGOSaveSystem.Load("slot1", out data, out err);
            if (data != null)
            {
                GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); GGOStorySystem.CompleteDialogueNode(data); GGOStorySystem.CompleteMatchNode(data, "flying_bird", true); GGOStorySystem.CompleteMatchNode(data, "shura", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOSaveSystem.Save("slot1", data, out err);
            }
            bool openStory = ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            Button pcs = null; var pcsGo = GameObject.Find("PickChampionsStory"); if (pcsGo != null) pcs = pcsGo.GetComponent<Button>();
            bool storyUnlocked = pcs != null && GGOUiKit.LabelOf(pcs).text.Contains("冠军之路（4 节点）");
            LogChamp("story_champions_unlocked_button", openStory && storyUnlocked && UiActive("StoryMenuRoot"), $"open={openStory} label={(pcs != null ? GGOUiKit.LabelOf(pcs).text : "missing")}");
            if (pcs != null) pcs.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool picked = data != null && data.profile.storyChapterId == GGOStorySystem.ChampionsRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_01";
            LogChamp("story_pick_champions_road", picked, $"chapter={data?.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "07-story-champions-road.png"); }
            bool nextOk = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            Button playBtn = null; var playGo = GameObject.Find("Play"); if (playGo != null) playBtn = playGo.GetComponent<Button>();
            bool atTango = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango" && playBtn != null && GGOUiKit.LabelOf(playBtn).text.Contains("探戈");
            LogChamp("story_next_to_tango_match_node", nextOk && atTango, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} playLabel={(playBtn != null ? GGOUiKit.LabelOf(playBtn).text : "missing")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "08-story-tango-node.png"); }

            // 8d) V0.7.17：真实点击 Play 完成 champions_02（vs 探戈）与 champions_03（vs 神盾）两场剧情比赛，再到 champions_04 收官与任务结算
            yield return PlayDeterministicStoryMatch("tango", "story_champions_02");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atShen = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.completedStoryNodeIds.Contains("champions_02");
            LogChamp("story_champions_02_won_to_shen_dun", atShen, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            yield return PlayDeterministicStoryMatch("shen_dun", "story_champions_03");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atFinale = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "champions_04" && data.profile.completedStoryNodeIds.Contains("champions_03");
            LogChamp("story_champions_03_won_to_finale", atFinale, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            int coinsBeforeFinale = data != null ? data.profile.coins : 0;
            bool nextFinale = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool completed = data != null && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChampionsRoadChapterId) && data.profile.completedStoryNodeIds.Contains("champions_04") && data.profile.coins >= coinsBeforeFinale + 800 && data.profile.completedQuestIds.Contains("champions_road_done") && data.profile.unlockedTeamIds.Contains("demon") && data.profile.unlockedPlayerIds.Contains("demon_heidi") && data.profile.unlockedSkillIds.Contains("demon_dragon_shot");
            LogChamp("story_champions_04_finale_rewards", nextFinale && completed, $"coins={coinsBeforeFinale}->{data?.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChampionsRoadChapterId)} unlocked={data?.profile.unlockedPlayerIds.Contains("demon_heidi")} roadQuest={data?.profile.completedQuestIds.Contains("champions_road_done")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "09-story-complete.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int coinsAfterFinale = data != null ? data.profile.coins : 0;
            bool openQ2 = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool roadQuest = data != null && data.profile.completedQuestIds.Contains("champions_road_done") && data.profile.coins == coinsAfterFinale && UiActive("Q_champions_road_done");
            LogChamp("quest_champions_road_done_via_ui", openQ2 && roadQuest, $"open={openQ2} coins={coinsAfterFinale}->{data?.profile.coins} hasRoadQuest={data?.profile.completedQuestIds.Contains("champions_road_done")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "10-quests-8.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.2f);

            // 8e) V0.7.27：第四条原创支线「世界之路」运行时 UI 验证——完成冠军之路后，真实点击 Story → PickWorldRoad → Next
            bool openStory2 = ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            Button pwr = null; var pwrGo = GameObject.Find("PickWorldRoad"); if (pwrGo != null) pwr = pwrGo.GetComponent<Button>();
            bool worldRoadUnlocked = pwr != null && GGOUiKit.LabelOf(pwr).text.Contains("世界之路（4 节点）");
            LogChamp("story_world_unlocked_button", openStory2 && worldRoadUnlocked && UiActive("StoryMenuRoot"), $"open={openStory2} label={(pwr != null ? GGOUiKit.LabelOf(pwr).text : "missing")}");
            if (pwr != null) pwr.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool pickedWorldRoad = data != null && data.profile.storyChapterId == GGOStorySystem.WorldRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "world_01";
            LogChamp("story_pick_world_road", pickedWorldRoad, $"chapter={data?.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "16-story-world-road.png"); }
            bool nextWorld = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            Button playWorld = null; var playWorldGo = GameObject.Find("Play"); if (playWorldGo != null) playWorld = playWorldGo.GetComponent<Button>();
            bool atPhantom = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "world_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "phantom" && playWorld != null && GGOUiKit.LabelOf(playWorld).text.Contains("魔法幻影");
            LogChamp("story_next_to_phantom_match_node", nextWorld && atPhantom, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} playLabel={(playWorld != null ? GGOUiKit.LabelOf(playWorld).text : "missing")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "17-story-phantom-node.png"); }

            // 8f) V0.7.28：真实点击 Play 完成 world_02（vs 魔法幻影）与 world_03（vs 修罗门）两场剧情比赛，再到 world_04 收官与任务结算
            yield return PlayDeterministicStoryMatch("phantom", "story_world_02");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atShura = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "world_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shura" && data.profile.completedStoryNodeIds.Contains("world_02");
            LogChamp("story_world_02_won_to_shura", atShura, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            yield return PlayDeterministicStoryMatch("shura", "story_world_03");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atWorldFinale = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "world_04" && data.profile.completedStoryNodeIds.Contains("world_03");
            LogChamp("story_world_03_won_to_finale", atWorldFinale, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            int coinsBeforeWorldFinale = data != null ? data.profile.coins : 0;
            bool nextWorldFinale = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool worldCompleted = data != null && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.WorldRoadChapterId) && data.profile.completedStoryNodeIds.Contains("world_04") && data.profile.coins >= coinsBeforeWorldFinale + 1000 && data.profile.completedQuestIds.Contains("world_road_done") && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_huohua") && data.profile.unlockedSkillIds.Contains("starlight_shot");
            LogChamp("story_world_04_finale_rewards", nextWorldFinale && worldCompleted, $"coins={coinsBeforeWorldFinale}->{data?.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.WorldRoadChapterId)} unlocked={data?.profile.unlockedPlayerIds.Contains("phantom_huohua")} roadQuest={data?.profile.completedQuestIds.Contains("world_road_done")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "18-story-world-complete.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int coinsAfterWorldFinale = data != null ? data.profile.coins : 0;
            bool openQ3 = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool worldRoadQuest = data != null && data.profile.completedQuestIds.Contains("world_road_done") && data.profile.coins == coinsAfterWorldFinale && UiActive("Q_world_road_done");
            LogChamp("quest_world_road_done_via_ui", openQ3 && worldRoadQuest, $"open={openQ3} coins={coinsAfterWorldFinale}->{data?.profile.coins} hasWorldRoadQuest={data?.profile.completedQuestIds.Contains("world_road_done")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "19-quests-10.png"); }
            bool legendQuest = data != null && data.profile.completedQuestIds.Contains("legend_leader") && UiActive("Q_legend_leader");
            LogChamp("quest_legend_leader_via_ui", openQ3 && legendQuest, $"questUi={UiActive("Q_legend_leader")} hasLegendQuest={data?.profile.completedQuestIds.Contains("legend_leader")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 8g) V0.7.34：第五条原创支线「传奇之路」运行时 UI 验证——完成世界之路后，真实点击 Story → PickLegendRoad → Next
            bool openStory3 = ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            Button plr = null; var plrGo = GameObject.Find("PickLegendRoad"); if (plrGo != null) plr = plrGo.GetComponent<Button>();
            bool legendRoadUnlocked = plr != null && GGOUiKit.LabelOf(plr).text.Contains("传奇之路（4 节点）");
            LogChamp("story_legend_unlocked_button", openStory3 && legendRoadUnlocked && UiActive("StoryMenuRoot"), $"open={openStory3} label={(plr != null ? GGOUiKit.LabelOf(plr).text : "missing")}");
            if (plr != null) plr.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool pickedLegend = data != null && data.profile.storyChapterId == GGOStorySystem.LegendRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_01";
            LogChamp("story_pick_legend_road", pickedLegend, $"chapter={data?.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "20-story-legend-road.png"); }
            bool nextLegend = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            Button playLegend = null; var playLegendGo = GameObject.Find("Play"); if (playLegendGo != null) playLegend = playLegendGo.GetComponent<Button>();
            bool atLegendTango = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango" && playLegend != null && GGOUiKit.LabelOf(playLegend).text.Contains("探戈");
            LogChamp("story_next_to_legend_tango_node", nextLegend && atLegendTango, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} playLabel={(playLegend != null ? GGOUiKit.LabelOf(playLegend).text : "missing")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "21-story-tango-node.png"); }

            // 8h) V0.7.35：真实点击 Play 完成 legend_02（vs 探戈）与 legend_03（vs 神盾）两场剧情比赛，再到 legend_04 收官与任务结算
            yield return PlayDeterministicStoryMatch("tango", "story_legend_02");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atLegendShenDun = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.completedStoryNodeIds.Contains("legend_02");
            LogChamp("story_legend_02_won_to_shen_dun", atLegendShenDun, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            yield return PlayDeterministicStoryMatch("shen_dun", "story_legend_03");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atLegendFinale = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "legend_04" && data.profile.completedStoryNodeIds.Contains("legend_03");
            LogChamp("story_legend_03_won_to_finale", atLegendFinale, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            int coinsBeforeLegendFinale = data != null ? data.profile.coins : 0;
            bool nextLegendFinale = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool legendCompleted = data != null && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.LegendRoadChapterId) && data.profile.completedStoryNodeIds.Contains("legend_04") && data.profile.coins >= coinsBeforeLegendFinale + 1300 && data.profile.completedQuestIds.Contains("legend_road_done") && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save");
            LogChamp("story_legend_04_finale_rewards", nextLegendFinale && legendCompleted, $"coins={coinsBeforeLegendFinale}->{data?.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.LegendRoadChapterId)} unlocked={data?.profile.unlockedPlayerIds.Contains("phantom_wushi")} roadQuest={data?.profile.completedQuestIds.Contains("legend_road_done")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "22-story-legend-complete.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int coinsAfterLegendFinale = data != null ? data.profile.coins : 0;
            bool openQ4 = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool legendRoadQuest = data != null && data.profile.completedQuestIds.Contains("legend_road_done") && data.profile.coins == coinsAfterLegendFinale && UiActive("Q_legend_road_done");
            LogChamp("quest_legend_road_done_via_ui", openQ4 && legendRoadQuest, $"open={openQ4} coins={coinsAfterLegendFinale}->{data?.profile.coins} hasLegendRoadQuest={data?.profile.completedQuestIds.Contains("legend_road_done")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "23-quests-14.png"); }
            bool allQuestsMaster = data != null && data.profile.completedQuestIds.Contains("all_quests_master") && UiActive("Q_all_quests_master");
            LogChamp("quest_all_quests_master_via_ui", openQ4 && allQuestsMaster, $"questUi={UiActive("Q_all_quests_master")} hasAllQuestsMaster={data?.profile.completedQuestIds.Contains("all_quests_master")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 8i) V0.7.37：第六条原创支线「巅峰之路」完整 UI 流程——完成传奇之路后，真实点击 Story → PickPeakRoad → Next → Play peak_02（vs 探戈）→ peak_03（vs 神盾）→ peak_04 收官 → Quests 16/16
            bool openStory4 = ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            Button ppr = null; var pprGo = GameObject.Find("PickPeakRoad"); if (pprGo != null) ppr = pprGo.GetComponent<Button>();
            bool peakRoadUnlocked = ppr != null && GGOUiKit.LabelOf(ppr).text.Contains("巅峰之路（4 节点）");
            LogChamp("story_peak_unlocked_button", openStory4 && peakRoadUnlocked && UiActive("StoryMenuRoot"), $"open={openStory4} label={(ppr != null ? GGOUiKit.LabelOf(ppr).text : "missing")}");
            if (ppr != null) ppr.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool pickedPeak = data != null && data.profile.storyChapterId == GGOStorySystem.PeakRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_01";
            LogChamp("story_pick_peak_road", pickedPeak, $"chapter={data?.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "24-story-peak-road.png"); }
            bool nextPeak = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            Button playPeak = null; var playPeakGo = GameObject.Find("Play"); if (playPeakGo != null) playPeak = playPeakGo.GetComponent<Button>();
            bool atPeakTango = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango" && playPeak != null && GGOUiKit.LabelOf(playPeak).text.Contains("探戈");
            LogChamp("story_next_to_peak_tango_node", nextPeak && atPeakTango, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} playLabel={(playPeak != null ? GGOUiKit.LabelOf(playPeak).text : "missing")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "25-story-peak-tango-node.png"); }
            yield return PlayDeterministicStoryMatch("tango", "story_peak_02");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atPeakShenDun = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.completedStoryNodeIds.Contains("peak_02");
            LogChamp("story_peak_02_won_to_shen_dun", atPeakShenDun, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            yield return PlayDeterministicStoryMatch("shen_dun", "story_peak_03");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atPeakFinale = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "peak_04" && data.profile.completedStoryNodeIds.Contains("peak_03");
            LogChamp("story_peak_03_won_to_finale", atPeakFinale, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            int coinsBeforePeakFinale = data != null ? data.profile.coins : 0;
            bool nextPeakFinale = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool peakCompleted = data != null && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.PeakRoadChapterId) && data.profile.completedStoryNodeIds.Contains("peak_04") && data.profile.coins >= coinsBeforePeakFinale + 1600 && data.profile.completedQuestIds.Contains("peak_road_done") && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save");
            LogChamp("story_peak_04_finale_rewards", nextPeakFinale && peakCompleted, $"coins={coinsBeforePeakFinale}->{data?.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.PeakRoadChapterId)} unlocked={data?.profile.unlockedPlayerIds.Contains("phantom_wushi")} roadQuest={data?.profile.completedQuestIds.Contains("peak_road_done")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "26-story-peak-complete.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int coinsAfterPeakFinale = data != null ? data.profile.coins : 0;
            bool openQ5 = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool peakRoadQuest = data != null && data.profile.completedQuestIds.Contains("peak_road_done") && data.profile.coins == coinsAfterPeakFinale && UiActive("Q_peak_road_done");
            LogChamp("quest_peak_road_done_via_ui", openQ5 && peakRoadQuest, $"open={openQ5} coins={coinsAfterPeakFinale}->{data?.profile.coins} hasPeakRoadQuest={data?.profile.completedQuestIds.Contains("peak_road_done")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "27-quests-16.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 8j) V0.7.38：第七条原创支线「荣耀之路」完整 UI 流程——完成巅峰之路后，真实点击 Story → PickGloryRoad → Next → Play glory_02（vs 探戈）→ glory_03（vs 神盾）→ glory_04 收官 → Quests 17/17
            bool openStory5 = ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            Button pgr = null; var pgrGo = GameObject.Find("PickGloryRoad"); if (pgrGo != null) pgr = pgrGo.GetComponent<Button>();
            bool gloryRoadUnlocked = pgr != null && GGOUiKit.LabelOf(pgr).text.Contains("荣耀之路（4 节点）");
            LogChamp("story_glory_unlocked_button", openStory5 && gloryRoadUnlocked && UiActive("StoryMenuRoot"), $"open={openStory5} label={(pgr != null ? GGOUiKit.LabelOf(pgr).text : "missing")}");
            if (pgr != null) pgr.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool pickedGlory = data != null && data.profile.storyChapterId == GGOStorySystem.GloryRoadChapterId && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_01";
            LogChamp("story_pick_glory_road", pickedGlory, $"chapter={data?.profile.storyChapterId} node={GGOStorySystem.CurrentNode(data)?.nodeId}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "28-story-glory-road.png"); }
            bool nextGlory = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            Button playGlory = null; var playGloryGo = GameObject.Find("Play"); if (playGloryGo != null) playGlory = playGloryGo.GetComponent<Button>();
            bool atGloryTango = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_02" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "tango" && playGlory != null && GGOUiKit.LabelOf(playGlory).text.Contains("探戈");
            LogChamp("story_next_to_glory_tango_node", nextGlory && atGloryTango, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} playLabel={(playGlory != null ? GGOUiKit.LabelOf(playGlory).text : "missing")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "29-story-glory-tango-node.png"); }
            yield return PlayDeterministicStoryMatch("tango", "story_glory_02");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atGloryShenDun = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_03" && GGOStorySystem.CurrentNode(data).matchOpponentTeamId == "shen_dun" && data.profile.completedStoryNodeIds.Contains("glory_02");
            LogChamp("story_glory_02_won_to_shen_dun", atGloryShenDun, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} opp={GGOStorySystem.CurrentNode(data)?.matchOpponentTeamId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            yield return PlayDeterministicStoryMatch("shen_dun", "story_glory_03");
            GGOSaveSystem.Load("slot1", out data, out err);
            bool atGloryFinale = data != null && GGOStorySystem.CurrentNode(data)?.nodeId == "glory_04" && data.profile.completedStoryNodeIds.Contains("glory_03");
            LogChamp("story_glory_03_won_to_finale", atGloryFinale, $"node={GGOStorySystem.CurrentNode(data)?.nodeId} coins={data?.profile.coins}");
            ClickUi("Story", out d); yield return new WaitForSecondsRealtime(0.35f);
            int coinsBeforeGloryFinale = data != null ? data.profile.coins : 0;
            bool nextGloryFinale = ClickUi("Next", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool gloryCompleted = data != null && GGOStorySystem.IsStoryComplete(data, GGOStorySystem.GloryRoadChapterId) && data.profile.completedStoryNodeIds.Contains("glory_04") && data.profile.coins >= coinsBeforeGloryFinale + 1900 && data.profile.completedQuestIds.Contains("glory_road_done") && data.profile.unlockedTeamIds.Contains("phantom") && data.profile.unlockedPlayerIds.Contains("phantom_wushi") && data.profile.unlockedSkillIds.Contains("phantom_save");
            LogChamp("story_glory_04_finale_rewards", nextGloryFinale && gloryCompleted, $"coins={coinsBeforeGloryFinale}->{data?.profile.coins} complete={GGOStorySystem.IsStoryComplete(data, GGOStorySystem.GloryRoadChapterId)} unlocked={data?.profile.unlockedPlayerIds.Contains("phantom_wushi")} roadQuest={data?.profile.completedQuestIds.Contains("glory_road_done")}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "30-story-glory-complete.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);
            int coinsAfterGloryFinale = data != null ? data.profile.coins : 0;
            bool openQ6 = ClickUi("Quests", out d); yield return new WaitForSecondsRealtime(0.35f);
            GGOSaveSystem.Load("slot1", out data, out err);
            bool gloryRoadQuest = data != null && data.profile.completedQuestIds.Contains("glory_road_done") && data.profile.coins == coinsAfterGloryFinale && UiActive("Q_glory_road_done");
            LogChamp("quest_glory_road_done_via_ui", openQ6 && gloryRoadQuest, $"open={openQ6} coins={coinsAfterGloryFinale}->{data?.profile.coins} hasGloryRoadQuest={data?.profile.completedQuestIds.Contains("glory_road_done")} completedQuests={data?.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "31-quests-17.png"); }
            ClickUi("Back", out d); yield return new WaitForSecondsRealtime(0.25f);

            // 9) 恢复存档根目录并确认用户真实 slot1 未被写入
            GGOSaveSystem.RootOverride = oldRoot;
            bool userIntact = GGOSaveSystem.Load("slot1", out var userData, out err) && userData != null && userData.profile.playerName == "领队" && userData.profile.matches == 0 && userData.profile.coins == 100;
            LogChamp("user_slot1_untouched", userIntact, userData != null ? $"player={userData.profile.playerName} matches={userData.profile.matches} coins={userData.profile.coins}" : err);
            try { if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, true); } catch { }
            yield return FinishChamp();
        }
    }
}
