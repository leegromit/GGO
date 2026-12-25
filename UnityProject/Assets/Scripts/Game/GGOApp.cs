using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GGO
{
    /// <summary>
    /// Unity 游戏总入口：部署（选领队→配球员/战卡→战箱插入→阵型→开赛）→ 比赛（耳机指令/战术/阵型/绝招/人机合一/战阵）→ 结算与成长。
    /// </summary>
    public partial class GGOApp : MonoBehaviour
    {
        public enum Screen { Setup, Game }
        public Screen CurrentScreen = Screen.Setup;
        GGOConfigDatabase db;
        GGOView view;
        GGOGrowthSave baselineGrowth;
        GGOMatchEngine engine;
        Canvas canvas;
        RectTransform rootUi;
        Camera uiCam;

        // 部署状态
        public GGOMatchConfig cfg = new GGOMatchConfig();
        readonly List<string> starters = new List<string> { "chizu_shadow", "chizu_titan", "chizu_dynamo", "chizu_satellite", "chizu_myth" };
        readonly bool[] boxInserted = new bool[5];
        string selectedRosterCardId;
        string previewFormationId = "chizu_diamond";
        string playerTeamIdChoice = "chizu";
        string opponentTeamIdChoice = "baiyasi";
        RectTransform teamSelectRoot;
        RectTransform mainMenuRoot;
        float halfSecondsChoice = 45f;
        GGOMatchMode setupMode = GGOMatchMode.Exhibition;
        bool setupNight = false;

        // UI 缓存（比赛）
        Text scoreText, halfText, clockText, possText, shotsText, leaderText, feedText, selectedText, squadEnergyText;
        Image timeBar, possBar0, possBar1;
        readonly List<Text> rosterStatus = new List<Text>();
        readonly List<Image> rosterBars = new List<Image>();
        readonly List<Image> rosterHoldDots = new List<Image>();
        readonly List<Image> rosterRows = new List<Image>();
        Text[] cmdLabels = new Text[12];
        Button[] cmdButtons = new Button[12];
        readonly Button[] tacticButtons = new Button[9];
        readonly Text[] tacticNames = new Text[9];
        readonly Button[] formationButtons = new Button[3];
        Button btnTeamAll, btnAce, btnPause, btnAudio, btnVoice, btnCamera, btnSkillMain, btnReuseSkill;
        readonly Button[] camButtons = new Button[3];
        Text skillCardTitle, skillCardBody, tacticSummary, arrayStatusText, hmText, intelText, hpSyncText;
        Image hmSyncFill, arrayEnergyFill, focusEnergyFill;
        Text[] feedItems = new Text[3];
        // V0.7.20：比赛 UI 文本引用缓存（避免每次周期刷新重复 Transform.Find/GetComponentInChildren 产生托管分配）；gameRoot 重建时按引用变化自动失效
        Transform uiTextCacheRoot;
        Text uiHomeName, uiAwayName, uiLeftTitle, uiLeaderBadgeText, uiBannerText, uiAceLabel;
        Text uiTakeoverLabel, uiFollowLabel, uiTeamAllLabel, uiSkillMainLabel, uiReuseLabel;
        GameObject uiBannerRoot;
        Text[] uiRosterDot, uiRosterMeta;
        // V0.7.23：文本脏检查缓存——仅当显示值变化时才重建字符串/赋值 Text.text，减少周期刷新的托管分配
        int uiLastScoreHome = -1, uiLastScoreAway = -1, uiLastClockKey = -1, uiLastPossHome = -1, uiLastPossAway = -1;
        int uiLastShotsHome = -1, uiLastShotsAway = -1, uiLastSotHome = -1, uiLastSotAway = -1;
        int uiLastSkillHome = -1, uiLastSkillAway = -1, uiLastComboHome = -1, uiLastHmHome = -1, uiLastSavesHome = -1, uiLastSavesAway = -1;
        int uiLastFeedCount = -1;
        int[] uiLastRosterMode, uiLastRosterHold; string[] uiLastRosterLabel; string[] uiLastRosterNumber, uiLastRosterReason; // V0.7.39：名单号码/状态原因脏检查
        GGOTeamDef uiLastHomeDef, uiLastAwayDef; string uiLastLeaderName, uiLastLeaderStyle;
        // V0.7.24：扩大脏检查范围——选中详情/技能卡、战术摘要、战阵状态、王牌/释放按钮标签；人机合一与对手分析节流到约 0.45s
        string uiLastSelTargetId = "__INIT__", uiLastSelSkillId, uiLastSelWhy; int uiLastSelSkillIndex = -1; bool uiLastSelControlled;
        string uiLastTacticId; int uiLastTacticRemain = -1;
        string uiLastArrayId; int uiLastArrayTenths = -999;
        float uiLastSlowTime = -999f;
        readonly StringBuilder uiHmBuilder = new StringBuilder(512), uiIntelBuilder = new StringBuilder(512), uiThreatBuilder = new StringBuilder(128); // V0.7.41：人机合一/对手分析文本复用 StringBuilder
        string uiLastSkillMainName, uiLastAceId;
        string uiLastReuseSkillId; bool uiLastReuseReady, uiLastReuseHasLearned;
        // V0.7.29：缓存按钮背景 Image 与阵型 id，避免周期刷新重复 GetComponent<Image>() 与 name.Replace 字符串分配
        Image[] uiTacticBg, uiFormationBg, uiCamBg; Image uiTakeoverBg, uiTeamAllBg, uiReuseBg; string[] uiFormationIds;
        RectTransform setupRoot, gameRoot, reportRoot; Image overlayRoot;
        RectTransform boxLibraryRoot; Image subRoot;
        Button btnSub, btnPracticeReset, btnPracticeEnd;
        Button btnTakeover, btnPersonal, btnFollow;
        Text selSubText;
        RectTransform nameplateRoot;
        readonly Dictionary<string, Text> nameplateTexts = new Dictionary<string, Text>();
        Image personalRoot;
        float shootCharge; bool shootCharging;
        float inputMoveX, inputMoveZ;
        bool demoInputOverride; float demoForward, demoRight; bool demoSprint;
        string subOutId, subInId;
        string commandTargetId = null;
        int selectedSkillIndex = 0;
        float uiTick;
        bool paused;
        bool reportShown;
        bool audioMuted;
        AudioSource musicSource, sfxSource;
        AudioClip bgmClip;
        GGOSaveSettings audioSettings = new GGOSaveSettings();
        readonly GGOAudioPool audioPool = new GGOAudioPool(16);
        readonly GGOPerformanceMonitor perfMonitor = new GGOPerformanceMonitor(600);
        float perfLogUntil;
        bool musicStarted;
        float lastSkillShownAt = -10f, lastGoalShownAt = -10f;
        string bannerText = ""; float bannerUntil;
        bool builtSetup;
        int previewIndexHash;
        float lastFeedUpdate = -1f;
        int lastEventSeqSeen;
        readonly List<(string label, Color c, float until)> toasts = new List<(string, Color, float)>();
        // 自动演示（无 GPU headless / 冒烟验收）
        bool demoMode;
        bool featureDemo;
        bool controlDemo;
        bool teamDemo;
        bool nameDemo;
        bool e2eDemo;
        string e2eRestartPhase = "";
        bool perfDemo;
        bool startupLogged; // V0.7.10：首帧启动耗时日志只打印一次
        bool cameraDemo;
        bool longPerfDemo;
        bool longPerfDemo90;
        bool uiFlowDemo;
        bool curveDropDemo;
        bool comboDemo;
        bool learnedsDemo;
        bool comboDropDemo;
        bool championsDemo;
        float demoTime;
        int demoStep;
        string smokeState = "boot";
        bool headlessSmoke;
        public bool debugAutoSkills = true;
        string leaderIdChoice = "gao_xun";

        static readonly Color CBg = new Color(0.07f, 0.11f, 0.145f, 0.94f);
        static readonly Color CBtn = new Color(0.1f, 0.155f, 0.2f, 0.95f);
        static readonly Color CBtnHot = new Color(0.2f, 0.32f, 0.38f, 0.98f);
        static readonly Color CGold = new Color(1f, 0.75f, 0.38f);
        static readonly Color CAccent = new Color(0.48f, 0.88f, 0.98f);

        void Awake()
        {
            // V0.7.10 启动耗时定位：记录引擎初始化到 Awake 开始/结束的实时时间与 Awake 自身耗时（仅日志，不改变行为）
            float awakeStartRealtime = Time.realtimeSinceStartup;
            var swPhase = System.Diagnostics.Stopwatch.StartNew();
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            GGOUiKit.Init();
            Debug.Log($"GGO_STARTUP_PHASE uiKit ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            db = Resources.Load<GGOConfigDatabase>("GGOConfigDatabase");
            if (db == null) { Debug.LogError("GGO_FATAL missing GGOConfigDatabase in Resources"); return; }
            db.BuildIndex();
            baselineGrowth = GGOProgressBridge.Snapshot(db);
            Debug.Log($"GGO_STARTUP_PHASE dbLoadIndexSnapshot ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            // 解析命令行参数（用于自动化验收/低配/快速冒烟）
            var args = Environment.GetCommandLineArgs();
            foreach (var a in args)
            {
                if (a == "-smoke") headlessSmoke = true;
                if (a == "-autodemo") { demoMode = true; }
                if (a == "-featuredemo") { featureDemo = true; }
                if (a == "-controldemo") { controlDemo = true; }
                if (a == "-teamdemo") { teamDemo = true; }
                if (a == "-namedemo") { nameDemo = true; }
                if (a == "-e2edemo") { e2eDemo = true; }
                if (a.StartsWith("-e2erestart=")) e2eRestartPhase = a.Substring("-e2erestart=".Length);
                if (a == "-perfdemo") perfDemo = true;
                if (a == "-camerademo") cameraDemo = true;
                if (a == "-longperfdemo") longPerfDemo = true;
                if (a == "-longperfdemo90") longPerfDemo90 = true;
                if (a == "-uiflowdemo") uiFlowDemo = true;
                if (a == "-curvedropdemo") curveDropDemo = true;
                if (a == "-combodemo") comboDemo = true;
                if (a == "-learnedsdemo") learnedsDemo = true;
                if (a == "-combodropdemo") comboDropDemo = true;
                if (a == "-championsdemo") championsDemo = true;
                if (a == "-uiflowdemo=read") { uiFlowDemo = true; uiFlowReadOnly = true; }
                if (a.StartsWith("-half=")) float.TryParse(a.Substring(6), out halfSecondsChoice);
            }
            string envHalf = Environment.GetEnvironmentVariable("GGO_HALF_SECONDS"); if (!string.IsNullOrEmpty(envHalf) && float.TryParse(envHalf, out var eh)) halfSecondsChoice = eh;
            LoadGrowth();
            Debug.Log($"GGO_STARTUP_PHASE loadGrowth ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            BuildCanvas();
            Debug.Log($"GGO_STARTUP_PHASE buildCanvas ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            // V0.7.11：3D 视图延迟到进入部署/比赛时按需构建（EnsureView），主菜单首帧不再承担 GGOView.Build ≈0.82s
            Debug.Log($"GGO_STARTUP_PHASE buildViewDeferred ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            try { if (GGOSaveSystem.Load("slot1", out var savedAudio, out _) && savedAudio != null) { audioSettings = savedAudio.settings; ApplyAudioSettings(audioSettings); } } catch { }
            Debug.Log($"GGO_STARTUP_PHASE loadSlot1Audio ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            EnsureMusic();
            Debug.Log($"GGO_STARTUP_PHASE ensureMusic ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            for (int i = 0; i < 5; i++) boxInserted[i] = true;
            cfg.starters = starters;
            leaderIdChoice = "gao_xun";
            // V0.7.11：仅演示/自动化模式在 Awake 里预构建部署 UI（含 EnsureView）；正常启动与 -uiflowdemo 先显示主菜单，点击入口后再 RebuildSetup→EnsureView（uiflowdemo 因此可验证延迟构建路径）
            bool demoLike = demoMode || headlessSmoke || featureDemo || controlDemo || teamDemo || nameDemo || e2eDemo || perfDemo || cameraDemo || longPerfDemo || longPerfDemo90 || curveDropDemo || comboDemo || learnedsDemo || comboDropDemo || championsDemo || !string.IsNullOrEmpty(e2eRestartPhase);
            if (demoLike) BuildSetup();
            Debug.Log($"GGO_STARTUP_PHASE buildSetup ms={swPhase.ElapsedMilliseconds} deferred={!demoLike}"); swPhase.Restart();
            if (!(demoMode || headlessSmoke || featureDemo || controlDemo || teamDemo || nameDemo)) ShowMainMenu();
            Debug.Log($"GGO_STARTUP_PHASE showMainMenu ms={swPhase.ElapsedMilliseconds}"); swPhase.Restart();
            if (demoMode || headlessSmoke) StartCoroutine(RunAutoDemo());
            if (featureDemo) StartCoroutine(RunFeatureDemo());
            if (controlDemo) StartCoroutine(RunControlDemo());
            if (teamDemo) StartCoroutine(RunTeamDemo());
            if (nameDemo) StartCoroutine(RunNameDemo());
            if (e2eDemo) StartCoroutine(RunE2EDemo());
            if (!string.IsNullOrEmpty(e2eRestartPhase)) StartCoroutine(RunE2ERestartDemo());
            if (perfDemo) StartCoroutine(RunPerfDemo());
            if (cameraDemo) StartCoroutine(RunCameraDemo());
            if (longPerfDemo) StartCoroutine(RunLongPerfDemo());
            if (longPerfDemo90) StartCoroutine(RunLongPerfDemo90());
            if (uiFlowDemo) StartCoroutine(RunUiFlowDemo());
            if (curveDropDemo) StartCoroutine(RunCurveDropDemo());
            if (comboDemo) StartCoroutine(RunComboDemo());
            if (learnedsDemo) StartCoroutine(RunLearnedsDemo());
            if (comboDropDemo) StartCoroutine(RunComboDropDemo());
            if (championsDemo) StartCoroutine(RunChampionsDemo());
            Debug.Log($"GGO_STARTUP awakeStartRealtimeMs={awakeStartRealtime * 1000f:0} awakeEndRealtimeMs={Time.realtimeSinceStartup * 1000f:0} awakeDurationMs={(Time.realtimeSinceStartup - awakeStartRealtime) * 1000f:0}");
        }

        void buildView()
        {
            EnsureView();
        }

        /// <summary>V0.7.11：延迟构建 3D 视图（GGOView.Build 约 0.82s）。主菜单仅 UI，不阻塞首帧；进入部署（BuildSetup）或比赛（StartMatch）时按需构建一次。</summary>
        void EnsureView()
        {
            if (view != null) return;
            var vg = new GameObject("GGOView"); vg.transform.SetParent(transform, false);
            view = vg.AddComponent<GGOView>();
            view.HighFx = !headlessSmoke && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
            view.Build(db);
            view.OnEventForApp = OnGameEvent;
        }

        void BuildCanvas()
        {
            var cg = new GameObject("GGOCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            cg.transform.SetParent(transform, false); canvas = cg.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
            var scaler = cg.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1600, 900); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; scaler.matchWidthOrHeight = 0.5f;
            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)); es.transform.SetParent(transform, false);
            }
            rootUi = new GameObject("UIRoot", typeof(RectTransform)).GetComponent<RectTransform>(); rootUi.SetParent(canvas.transform, false); rootUi.anchorMin = Vector2.zero; rootUi.anchorMax = Vector2.one; rootUi.offsetMin = Vector2.zero; rootUi.offsetMax = Vector2.zero;
        }

        // 输入映射
        void Update()
        {
            if (!startupLogged) { startupLogged = true; Debug.Log($"GGO_STARTUP firstUpdateRealtimeMs={Time.realtimeSinceStartup * 1000f:0} firstFrameDeltaMs={Time.unscaledDeltaTime * 1000f:0}"); }
            perfMonitor.Sample(Time.unscaledDeltaTime * 1000f, GC.CollectionCount(0), GC.GetTotalMemory(false));
            if (Time.unscaledTime > perfLogUntil)
            {
                perfLogUntil = Time.unscaledTime + 5f;
                Debug.Log($"GGO_PERF avgMs={perfMonitor.averageMs:0.00} maxMs={perfMonitor.maxMs:0.00} samples={perfMonitor.sampleCount} steadyAvgMs={perfMonitor.steadyAverageMs:0.00} steadyMaxMs={perfMonitor.steadyMaxMs:0.00} steadySamples={perfMonitor.steadySamples} hitches={perfMonitor.hitchCount} spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount} gcDelta={perfMonitor.gcDelta} peakMemMB={perfMonitor.peakMemoryBytes / 1048576f:0.0}");
            }
            if (engine == null)
            {
                // 部署界面预览：让战箱上下浮动
                if (view != null) view.Sync(Time.unscaledDeltaTime);
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape)) { if (engine.Stage == GGOStage.Playing) TogglePause(); }
            if (engine.Stage == GGOStage.Playing && !paused)
            {
                if (engine.ControlledPlayerId != null)
                {
                    float forwardInput = demoInputOverride ? demoForward : (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
                    float rightInput = demoInputOverride ? demoRight : (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
                    bool sprintInput = demoInputOverride ? demoSprint : (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
                    Vector3 camFwd = view != null && view.Cam != null ? view.Cam.transform.forward : Vector3.forward;
                    Vector3 camRight = view != null && view.Cam != null ? view.Cam.transform.right : Vector3.right;
                    engine.SetPlayerMoveFromCamera(forwardInput, rightInput, camFwd, camRight, sprintInput);
                    inputMoveX = engine.PlayerMoveX; inputMoveZ = engine.PlayerMoveZ;
                    if (Input.GetKeyDown(KeyCode.G)) { shootCharging = true; shootCharge = 0.35f; }
                    if (shootCharging)
                    {
                        shootCharge = Mathf.Min(1f, shootCharge + Time.deltaTime * 1.2f);
                        if (Input.GetKeyUp(KeyCode.G))
                        {
                            shootCharging = false;
                            var sr = engine.PlayerShoot(inputMoveX, inputMoveZ, shootCharge);
                            if (!sr.ok) Toast("无法射门：" + sr.reason, GGOUiKit.Warn); else Toast(sr.understood, CGold);
                        }
                    }
                }
                else { engine.SetPlayerMove(0f, 0f, false); inputMoveX = 0f; inputMoveZ = 0f; shootCharging = false; }
                HandleHotkeys();
                view.Sync(Time.deltaTime);
                view.ConsumeEvents();
                engine.Advance(Time.deltaTime);
                view.ConsumeEvents();
            }
            else
            {
                if (engine.Stage == GGOStage.HalfTime && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))) StartSecondHalf();
                if (engine.Stage == GGOStage.FullTime && Input.GetKeyDown(KeyCode.Return) && reportShown) RestartMatch();
                view.Sync(paused ? 0f : Time.deltaTime * 0.35f);
                view.ConsumeEvents();
            }
            UpdateNameplates();
            uiTick += Time.unscaledDeltaTime;
            if (uiTick > 0.09f) { uiTick = 0f; RefreshGameUi(); } // V0.7.18：UI 刷新节流 45ms→90ms（约 11Hz），降低每帧字符串/Text 重建的托管分配与 GC 压力
            HandleMouse();
        }

        void HandleHotkeys()
        {
            bool controlled = engine.ControlledPlayerId != null;
            float mx = inputMoveX, mz = inputMoveZ;
            if (!controlled)
            {
                if (Input.GetKeyDown(KeyCode.W)) IssueCommand(GGOCommandType.Advance); if (Input.GetKeyDown(KeyCode.S)) IssueCommand(GGOCommandType.Retreat);
                if (Input.GetKeyDown(KeyCode.A)) IssueCommand(GGOCommandType.Left); if (Input.GetKeyDown(KeyCode.D)) IssueCommand(GGOCommandType.Right);
                if (Input.GetKeyDown(KeyCode.LeftShift)) IssueCommand(GGOCommandType.Sprint); if (Input.GetKeyDown(KeyCode.C)) IssueCommand(GGOCommandType.Slow);
                if (Input.GetKeyDown(KeyCode.G)) IssueCommand(GGOCommandType.Shoot);
            }
            else if (Input.GetKeyDown(KeyCode.C)) ToggleFollowCamera();
            if (Input.GetKeyDown(KeyCode.E)) ToggleTakeover();
            if (Input.GetKeyDown(KeyCode.F))
            {
                if (controlled) { var pr = engine.PlayerPass(mx, mz); if (!pr.ok) Toast("无法传球：" + pr.reason, GGOUiKit.Warn); else Toast(pr.understood, CAccent); }
                else IssueCommand(GGOCommandType.Pass);
            }
            if (Input.GetKeyDown(KeyCode.V))
            {
                if (controlled) { var tr = engine.PlayerTackle(); if (!tr.ok) Toast("无法抢断：" + tr.reason, GGOUiKit.Warn); else Toast(tr.understood, CAccent); }
                else IssueCommand(GGOCommandType.Tackle);
            }
            if (Input.GetKeyDown(KeyCode.B))
            {
                if (controlled) { var ir = engine.PlayerIntercept(); if (!ir.ok) Toast("无法拦截：" + ir.reason, GGOUiKit.Warn); else Toast(ir.understood, CAccent); }
                else IssueCommand(GGOCommandType.Intercept);
            }
            if (controlled && Input.GetKeyDown(KeyCode.Space)) { var dr = engine.PlayerDribble(); if (!dr.ok) Toast("无法盘带：" + dr.reason, GGOUiKit.Warn); else Toast(dr.understood, CAccent); }
            if (Input.GetKeyDown(KeyCode.H)) IssueCommand(GGOCommandType.Recover); if (Input.GetKeyDown(KeyCode.J)) IssueCommand(GGOCommandType.Keeper);
            if (Input.GetKeyDown(KeyCode.T)) SelectAce();
            if (Input.GetKeyDown(KeyCode.R)) CastSelectedSkill();
            if (Input.GetKeyDown(KeyCode.K)) TryReuseLearnedSkill(); // V0.7.5：复刻已学会的对手招式
            if (Input.GetKeyDown(KeyCode.Z)) CycleFormation();
            if (Input.GetKeyDown(KeyCode.M)) ToggleAudio();
            KeyCode[] tk = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8 };
            for (int i = 0; i < tk.Length; i++) if (Input.GetKeyDown(tk[i])) IssueTactic(GGOTactics.CommandOrder[i]);
            if (Input.GetKeyDown(KeyCode.Alpha0)) IssueTactic(GGOTacticId.Standard);
            if (Input.GetKeyDown(KeyCode.Tab)) SmartSwitch();
            if (Input.GetKeyDown(KeyCode.Q)) CycleTarget();
        }

        bool dragging; Vector3 lastMouse;
        void HandleMouse()
        {
            if (Input.GetMouseButtonDown(0)) { dragging = true; lastMouse = Input.mousePosition; }
            if (Input.GetMouseButtonUp(0))
            {
                dragging = false;
                if (view != null && view.Cam != null && !PointerOnUi() && engine != null && engine.Stage == GGOStage.Playing && !paused)
                {
                    var ray = view.Cam.ScreenPointToRay(Input.mousePosition); float best = 0.13f; string pick = null;
                    foreach (var p in engine.Teams[0].players)
                    {
                        Vector3 wp = new Vector3(p.pos.x, 0.1f, p.pos.z);
                        float t = (wp - ray.origin).z / ray.direction.z; if (t <= 0f) continue;
                        Vector3 hit = ray.origin + ray.direction * t; float d = Vector2.Distance(new Vector2(hit.x, hit.z), new Vector2(wp.x, wp.z));
                        if (d < best) { best = d; pick = p.Id; }
                    }
                    if (pick != null) SelectTarget(pick);
                }
            }
            if (dragging && Input.GetMouseButton(0) && view != null && !PointerOnUi())
            {
                Vector3 delta = Input.mousePosition - lastMouse;
                if (delta.sqrMagnitude > 0.5f) view.Orbit(delta.x, delta.y);
                lastMouse = Input.mousePosition;
            }
        }

        static bool PointerOnUi()
        {
            var es = EventSystem.current; if (es == null) return false;
            var ped = new PointerEventData(es) { position = Input.mousePosition }; var results = new List<RaycastResult>(); es.RaycastAll(ped, results);
            foreach (var r in results) if (r.gameObject.GetComponentInParent<Canvas>() != null) return true;
            return false;
        }

        // ==================== 部署界面 ====================
        public static string LeaderName(GGOConfigDatabase db, string id)
        {
            var l = db.Leader(id); return l != null ? l.displayName : id == "aimu" ? "艾姆" : "待核实";
        }
        string LeaderName(string id) => LeaderName(db, id);

        static string teamId(GGOFormationDef f) { return !string.IsNullOrEmpty(f.teamId) ? f.teamId : (f.formationId.StartsWith("baiyasi") ? "baiyasi" : "chizu"); }

        void RebuildSetup()
        {
            // 轻量重建：销毁部署 UI 后按当前状态重建
            if (setupRoot != null) Destroy(setupRoot.gameObject);
            teamSelectRoot = null;
            setupRoot = null; BuildSetup();
        }

        void SyncBoxFlag() { for (int i = 0; i < 5; i++) boxInserted[i] = i < starters.Count; }
        void ToggleRoster(string pid)
        {
            var myTeam = db.Team(playerTeamIdChoice) ?? db.Team("chizu");
            if (starters.Contains(pid)) { starters.Remove(pid); }
            else
            {
                if (starterCount >= 5) starters.RemoveAt(starters.FindIndex(id => db.Card(id)?.position != "GK"));
                if (starters.Count >= 5) starters.RemoveAt(0);
                starters.Add(pid);
                // 若撤掉/替换后无门将，自动补回
                if (!starters.Exists(id => db.Card(id)?.position == "GK"))
                {
                    string gk = myTeam != null ? myTeam.playerIds.Find(id => db.Card(id)?.position == "GK") : null;
                    if (!string.IsNullOrEmpty(gk)) starters.Insert(0, gk);
                }
                if (starters.Count > 5) starters.RemoveAt(starters.Count - 1);
            }
            SyncBoxFlag(); RebuildSetup();
        }
        int starterCount => starters.Count;
        string ValidateStarters()
        {
            if (starters.Count != 5) return $"需要恰好 5 名场上球员（当前 {starters.Count}/5）";
            if (!starters.Exists(id => db.Card(id)?.position == "GK")) return "至少需要 1 名守门员";
            if (new HashSet<string>(starters).Count != 5) return "球员重复";
            var myTeam = db.Team(playerTeamIdChoice);
            if (myTeam == null || !myTeam.isUnlocked) return "当前球队未解锁或不存在";
            foreach (var id in starters) { var c = db.Card(id); if (c == null || c.teamId != myTeam.teamId) return $"球员 {id} 不属于 {myTeam.displayName}"; }
            var form = db.Formation(previewFormationId);
            if (form == null || teamId(form) != myTeam.teamId) return "阵型不属于当前球队";
            if (string.IsNullOrEmpty(leaderIdChoice)) return "尚未选择领队";
            if (previewFormationId == "chizu_wings" && !starters.Contains("chizu_swift")) { /* 可选，不强制 */ }
            return null;
        }

        void ResetTeamSetup(GGOTeamDef team)
        {
            if (team == null) return;
            starters.Clear();
            for (int i = 0; i < team.playerIds.Count && starters.Count < 5; i++) starters.Add(team.playerIds[i]);
            previewFormationId = !string.IsNullOrEmpty(team.defaultFormationId) ? team.defaultFormationId : (team.formationIds.Count > 0 ? team.formationIds[0] : "chizu_diamond");
            if (db.Leader(team.coachId) != null) leaderIdChoice = team.coachId;
            if (string.IsNullOrEmpty(leaderIdChoice) || db.Leader(leaderIdChoice) == null) leaderIdChoice = "gao_xun";
            selectedRosterCardId = starters.Count > 0 ? starters[0] : null;
            SyncBoxFlag();
        }

        void SelectPlayerTeam(string teamIdValue)
        {
            var t = db.Team(teamIdValue); if (t == null || !t.isUnlocked) return;
            string old = playerTeamIdChoice;
            playerTeamIdChoice = t.teamId;
            if (opponentTeamIdChoice == t.teamId) opponentTeamIdChoice = old != t.teamId && db.Team(old) != null && db.Team(old).isUnlocked ? old : "baiyasi";
            ResetTeamSetup(t); CloseTeamSelect(); RebuildSetup();
        }

        void SelectOpponentTeam(string teamIdValue)
        {
            var t = db.Team(teamIdValue); if (t == null || !t.isUnlocked || t.teamId == playerTeamIdChoice) return;
            opponentTeamIdChoice = t.teamId; CloseTeamSelect(); RebuildSetup();
        }

        void CloseTeamSelect() { if (teamSelectRoot != null) { Destroy(teamSelectRoot.gameObject); teamSelectRoot = null; } }

        void CloseMainMenu() { if (mainMenuRoot != null) { Destroy(mainMenuRoot.gameObject); mainMenuRoot = null; } }

        /// <summary>V0.5 阶段5：主菜单入口（新游戏/继续/单场/训练；赛事/资料库/设置后续接入）。</summary>
        void ShowMainMenu()
        {
            CloseMainMenu();
            SetMusicScene("menu");
            mainMenuRoot = GGOUiKit.Stretch("MainMenuRoot", rootUi, 0, 0, 0, 0);
            GGOUiKit.Fill(mainMenuRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.9f));
            var panel = GGOUiKit.Img(mainMenuRoot, "Panel", 0.5f, 0.5f, 0, 0, 760, 880, new Color(0.04f, 0.07f, 0.098f, 0.99f));
            GGOUiKit.Img(panel.transform, "TopLine", 0.5f, 1, 0, -2, 720, 3, CGold, false);
            GGOUiKit.Txt(panel.transform, "Title", "GGO 超智能足球", 0.5f, 1, 0, -26, 700, 52, 38, CGold, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Sub", $"单机版 · 选择入口 · V{Application.version}", 0.5f, 1, 0, -82, 700, 26, 16, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            float y = -140f;
            GGOUiKit.Btn(panel.transform, "NewGame", "开始新游戏", 0.5f, 1, 0, y, 420, 56, () => {
                var data = GGOSaveSystem.CreateNew(db, "slot1", "领队", "chizu");
                GGOProgressBridge.ResetTo(db, baselineGrowth);
                string err; if (GGOSaveSystem.Save("slot1", data, out err)) { playerTeamIdChoice = "chizu"; CloseMainMenu(); RebuildSetup(); Toast("新游戏已创建 · 存档 slot1", GGOUiKit.Good); }
                else Toast("创建存档失败：" + err, GGOUiKit.Warn);
            }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 20, Color.white); y -= 72f;
            GGOUiKit.Btn(panel.transform, "Continue", "继续游戏", 0.5f, 1, 0, y, 420, 56, () => {
                string err; if (GGOSaveSystem.Load("slot1", out var data, out err) && data != null) { GGOSaveSystem.MigrateLegacyGrowth(data); GGOProgressBridge.Apply(db, data); playerTeamIdChoice = data.profile.currentTeamId; CloseMainMenu(); RebuildSetup(); Toast($"继续游戏 · {data.profile.playerName} · {data.profile.matches} 场", CAccent); }
                else Toast("没有可继续的存档：" + err, GGOUiKit.Warn);
            }, CBtn, 20, CAccent); y -= 72f;
            GGOUiKit.Btn(panel.transform, "Single", "单场比赛", 0.5f, 1, 0, y, 420, 56, () => { CloseMainMenu(); RebuildSetup(); }, CBtn, 20, GGOUiKit.Text); y -= 72f;
            GGOUiKit.Btn(panel.transform, "Practice", "训练模式", 0.5f, 1, 0, y, 420, 56, () => { setupMode = GGOMatchMode.Practice; CloseMainMenu(); RebuildSetup(); }, CBtn, 20, GGOUiKit.Text); y -= 72f;
            GGOUiKit.Btn(panel.transform, "Events", "赛事模式（新星杯）", 0.5f, 1, 0, y, 420, 56, () => { CloseMainMenu(); ShowEventMenu(); }, CBtn, 20, CGold); y -= 72f;
            GGOUiKit.Btn(panel.transform, "Story", "剧情模式（原创支线）", 0.5f, 1, 0, y, 420, 56, () => { CloseMainMenu(); ShowStoryMenu(); }, CBtn, 20, CGold); y -= 72f;
            GGOUiKit.Btn(panel.transform, "Library", "球队档案 / 资料库", 0.5f, 1, 0, y, 420, 56, () => { CloseMainMenu(); ShowArchiveMenu(); }, CBtn, 20, GGOUiKit.Text); y -= 72f;
            GGOUiKit.Btn(panel.transform, "Settings", "设置", 0.5f, 1, 0, y, 420, 56, () => { CloseMainMenu(); ShowSettingsMenu(); }, CBtn, 20, GGOUiKit.Text);
            y -= 72f;
            GGOUiKit.Btn(panel.transform, "Quests", "任务列表 / 成就", 0.5f, 1, 0, y, 420, 56, () => { CloseMainMenu(); ShowQuestMenu(); }, CBtn, 20, CGold);
        }

        string selectedEventId = "rookie_cup";

        void ShowEventMenu()
        {
            string err; GGOSaveData data;
            if (!GGOSaveSystem.Load("slot1", out data, out err) || data == null) data = GGOSaveSystem.CreateNew(db, "slot1", "领队", "chizu");
            if (data.activeEvent != null && !string.IsNullOrEmpty(data.activeEvent.eventId) && data.activeEvent.stage != "Completed") selectedEventId = data.activeEvent.eventId;
            if (GGOEventSystem.Find(selectedEventId) == null) selectedEventId = "rookie_cup";
            var def = GGOEventSystem.Find(selectedEventId);
            mainMenuRoot = GGOUiKit.Stretch("EventMenuRoot", rootUi, 0, 0, 0, 0);
            GGOUiKit.Fill(mainMenuRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.9f));
            var panel = GGOUiKit.Img(mainMenuRoot, "Panel", 0.5f, 0.5f, 0, 0, 760, 800, new Color(0.04f, 0.07f, 0.098f, 0.99f)); // V0.7.40：六项赛事需要更高面板（800）
            GGOUiKit.Txt(panel.transform, "Title", "赛事模式 · " + (def != null ? def.name : "新星杯"), 0.5f, 1, 0, -24, 700, 44, 30, CGold, TextAnchor.MiddleCenter);
            // V0.6.3 赛事选择：新星杯 / 群星挑战杯（后者需完成新星杯）
            bool cupUnlocked = data.profile.completedEventIds.Contains("rookie_cup");
            GGOUiKit.Btn(panel.transform, "PickCup8", cupUnlocked ? "切换：群星挑战杯（8 队）" : "群星挑战杯：完成新星杯后开放", 0.5f, 1, 0, -152, 560, 40, () => {
                if (!cupUnlocked) { Toast("需先完成新星杯并领取奖励", GGOUiKit.Warn); return; }
                selectedEventId = "challenge_cup"; CloseMainMenu(); ShowEventMenu();
            }, CBtn, 15, cupUnlocked ? CAccent : GGOUiKit.Dim);
            GGOUiKit.Btn(panel.transform, "PickRookie", "切换：新星杯（4 队）", 0.5f, 1, 0, -194, 560, 40, () => { selectedEventId = "rookie_cup"; CloseMainMenu(); ShowEventMenu(); }, CBtn, 15, CGold);
            // V0.7.13 赛事选择：第三项原创赛事——冠军联赛杯（8 队，需完成群星挑战杯并领取奖励）
            bool championsUnlocked = data.profile.completedEventIds.Contains("challenge_cup");
            GGOUiKit.Btn(panel.transform, "PickChampions", championsUnlocked ? "切换：冠军联赛杯（8 队）" : "冠军联赛杯：完成群星挑战杯后开放", 0.5f, 1, 0, -236, 560, 40, () => {
                if (!championsUnlocked) { Toast("需先完成群星挑战杯并领取奖励", GGOUiKit.Warn); return; }
                selectedEventId = "champions_cup"; CloseMainMenu(); ShowEventMenu();
            }, CBtn, 15, championsUnlocked ? CAccent : GGOUiKit.Dim);
            // V0.7.21 赛事选择：第四项原创赛事——世界冠军杯（8 队，需完成冠军联赛杯并领取奖励）
            bool worldUnlocked = data.profile.completedEventIds.Contains("champions_cup");
            GGOUiKit.Btn(panel.transform, "PickWorldCup", worldUnlocked ? "切换：世界冠军杯（8 队）" : "世界冠军杯：完成冠军联赛杯后开放", 0.5f, 1, 0, -278, 560, 40, () => {
                if (!worldUnlocked) { Toast("需先完成冠军联赛杯并领取奖励", GGOUiKit.Warn); return; }
                selectedEventId = "world_cup"; CloseMainMenu(); ShowEventMenu();
            }, CBtn, 15, worldUnlocked ? CAccent : GGOUiKit.Dim);
            // V0.7.30 赛事选择：第五项原创赛事——精英联赛（8 队，需完成世界冠军杯并领取奖励）
            bool eliteUnlocked = data.profile.completedEventIds.Contains("world_cup");
            GGOUiKit.Btn(panel.transform, "PickElite", eliteUnlocked ? "切换：精英联赛（8 队）" : "精英联赛：完成世界冠军杯后开放", 0.5f, 1, 0, -320, 560, 40, () => {
                if (!eliteUnlocked) { Toast("需先完成世界冠军杯并领取奖励", GGOUiKit.Warn); return; }
                selectedEventId = "elite_league"; CloseMainMenu(); ShowEventMenu();
            }, CBtn, 15, eliteUnlocked ? CAccent : GGOUiKit.Dim);
            // V0.7.40 赛事选择：第六项原创赛事——巅峰联赛（8 队，需完成精英联赛并领取奖励）
            bool peakLeagueUnlocked = data.profile.completedEventIds.Contains("elite_league");
            GGOUiKit.Btn(panel.transform, "PickPeakLeague", peakLeagueUnlocked ? "切换：巅峰联赛（8 队）" : "巅峰联赛：完成精英联赛后开放", 0.5f, 1, 0, -362, 560, 40, () => {
                if (!peakLeagueUnlocked) { Toast("需先完成精英联赛并领取奖励", GGOUiKit.Warn); return; }
                selectedEventId = "peak_league"; CloseMainMenu(); ShowEventMenu();
            }, CBtn, 15, peakLeagueUnlocked ? CAccent : GGOUiKit.Dim);
            GGOUiKit.Txt(panel.transform, "Desc", def != null ? def.description : "", 0.5f, 1, 0, -76, 680, 44, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Teams", def != null ? "参赛：" + string.Join(" / ", def.teamIds) : "", 0.5f, 1, 0, -126, 680, 26, 14, GGOUiKit.Text, TextAnchor.MiddleCenter);
            bool active = data.activeEvent != null && !string.IsNullOrEmpty(data.activeEvent.eventId) && data.activeEvent.eventId == selectedEventId;
            GGOUiKit.Txt(panel.transform, "State", active ? $"当前进度：{data.activeEvent.stage} · 第 {data.activeEvent.round} 轮 · 冠军 {(string.IsNullOrEmpty(data.activeEvent.championTeamId) ? "未决出" : data.activeEvent.championTeamId)}" : "尚未开始赛事", 0.5f, 1, 0, -406, 680, 26, 15, active ? CAccent : GGOUiKit.Dim, TextAnchor.MiddleCenter);
            int nextIdx = -1; GGOEventFixture nextFixture = null;
            bool hasNext = active && GGOEventSystem.NextFixture(data, out nextIdx, out nextFixture);
            if (hasNext)
            {
                string homeId = nextFixture.homeTeamId, awayId = nextFixture.awayTeamId; int fixtureIdx = nextIdx;
                GGOUiKit.Btn(panel.transform, "PlayNext", $"进行下一场：{db.Team(homeId)?.shortName} vs {db.Team(awayId)?.shortName}", 0.5f, 1, 0, -444, 520, 54, () => {
                    playerTeamIdChoice = homeId; opponentTeamIdChoice = awayId;
                    var home = db.Team(homeId); starters.Clear(); if (home != null) for (int i = 0; i < home.playerIds.Count && i < 5; i++) starters.Add(home.playerIds[i]);
                    previewFormationId = home != null ? home.defaultFormationId : "chizu_diamond"; setupMode = GGOMatchMode.Exhibition; halfSecondsChoice = 30f;
                    CloseMainMenu(); StartMatchFromSetup();
                }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 19, Color.white);
            }
            GGOUiKit.Btn(panel.transform, "Start", active ? "继续赛事（查看进度）" : "开始" + (def != null ? def.name : "新星杯"), 0.5f, 1, 0, hasNext ? -498 : -444, 420, 54, () => {
                if (!active) { if (!GGOEventSystem.StartEvent(data, selectedEventId)) { Toast(selectedEventId == "challenge_cup" ? "需先完成新星杯并领取奖励" : selectedEventId == "champions_cup" ? "需先完成群星挑战杯并领取奖励" : selectedEventId == "world_cup" ? "需先完成冠军联赛杯并领取奖励" : selectedEventId == "elite_league" ? "需先完成世界冠军杯并领取奖励" : selectedEventId == "peak_league" ? "需先完成精英联赛并领取奖励" : "无法开始赛事", GGOUiKit.Warn); return; } string e; GGOSaveSystem.Save("slot1", data, out e); }
                CloseMainMenu(); ShowEventMenu();
            }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 19, Color.white);
            if (active && data.activeEvent.stage == "Completed" && !data.activeEvent.rewardsClaimed)
            {
                GGOUiKit.Btn(panel.transform, "Claim", "领取赛事奖励", 0.5f, 1, 0, -498, 420, 54, () => {
                    if (GGOEventSystem.ClaimRewards(data)) { string e; GGOSaveSystem.Save("slot1", data, out e); Toast(selectedEventId == "challenge_cup" ? "已领取：800 金币 + 修罗门/复刻/复制术解锁" : selectedEventId == "champions_cup" ? "已领取：1200 金币 + 恶魔之名/黑帝/鬼龙卷射球解锁" : selectedEventId == "world_cup" ? "已领取：2000 金币 + 魔法幻影/火石/闪星射球解锁" : selectedEventId == "elite_league" ? "已领取：3000 金币 + 魔法幻影/巫师/魅影扑救解锁" : selectedEventId == "peak_league" ? "已领取：4000 金币 + 魔法幻影/巫师/魅影扑救解锁" : "已领取：500 金币 + 探戈队/核心/玫瑰盘球解锁", GGOUiKit.Good); }
                    CloseMainMenu(); ShowEventMenu();
                }, new Color(0.2f, 0.45f, 0.3f, 0.98f), 19, Color.white);
            }
            GGOUiKit.Btn(panel.transform, "Back", "返回主菜单", 0.5f, 0, 0, 14, 300, 44, () => { CloseMainMenu(); ShowMainMenu(); }, CBtn, 17);
        }

        void ShowStoryMenu()
        {
            string err; GGOSaveData data;
            if (!GGOSaveSystem.Load("slot1", out data, out err) || data == null) data = GGOSaveSystem.CreateNew(db, "slot1", "领队", "chizu");
            if (string.IsNullOrEmpty(data.profile.storyChapterId)) GGOStorySystem.StartStory(data);
            var node = GGOStorySystem.CurrentNode(data);
            mainMenuRoot = GGOUiKit.Stretch("StoryMenuRoot", rootUi, 0, 0, 0, 0);
            GGOUiKit.Fill(mainMenuRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.9f));
            var panel = GGOUiKit.Img(mainMenuRoot, "Panel", 0.5f, 0.5f, 0, 0, 760, 900, new Color(0.04f, 0.07f, 0.098f, 0.99f)); // V0.7.38：七条原创支线需要更高面板（900）
            GGOUiKit.Txt(panel.transform, "Title", "剧情模式 · 原创支线", 0.5f, 1, 0, -24, 700, 44, 30, CGold, TextAnchor.MiddleCenter);
            // V0.6.4/V0.7.16/V0.7.27 阶段5：四条原创支线可切换（挑战之路需先完成新星杯之路；冠军之路需先完成挑战之路；世界之路需先完成冠军之路）
            bool starUnlocked = GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChapterId);
            bool championsUnlocked = GGOStorySystem.IsStoryComplete(data, GGOStorySystem.StarRoadChapterId);
            bool worldUnlocked = GGOStorySystem.IsStoryComplete(data, GGOStorySystem.ChampionsRoadChapterId);
            bool legendUnlocked = GGOStorySystem.IsStoryComplete(data, GGOStorySystem.WorldRoadChapterId);
            bool peakUnlocked = GGOStorySystem.IsStoryComplete(data, GGOStorySystem.LegendRoadChapterId);
            bool gloryUnlocked = GGOStorySystem.IsStoryComplete(data, GGOStorySystem.PeakRoadChapterId);
            string chap = data.profile.storyChapterId == GGOStorySystem.GloryRoadChapterId ? GGOStorySystem.GloryRoadChapterId : (data.profile.storyChapterId == GGOStorySystem.PeakRoadChapterId ? GGOStorySystem.PeakRoadChapterId : (data.profile.storyChapterId == GGOStorySystem.LegendRoadChapterId ? GGOStorySystem.LegendRoadChapterId : (data.profile.storyChapterId == GGOStorySystem.WorldRoadChapterId ? GGOStorySystem.WorldRoadChapterId : (data.profile.storyChapterId == GGOStorySystem.ChampionsRoadChapterId ? GGOStorySystem.ChampionsRoadChapterId : (data.profile.storyChapterId == GGOStorySystem.StarRoadChapterId ? GGOStorySystem.StarRoadChapterId : GGOStorySystem.ChapterId)))));
            GGOUiKit.Btn(panel.transform, "PickRookie", "新星杯之路（4 节点）", 0.5f, 1, 0, -70, 340, 38, () => { GGOStorySystem.StartStory(data, GGOStorySystem.ChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu(); }, CBtn, 14, chap == GGOStorySystem.ChapterId ? CGold : GGOUiKit.Dim);
            GGOUiKit.Btn(panel.transform, "PickStar", starUnlocked ? "挑战之路（4 节点）" : "挑战之路：完成新星杯之路后开放", 0.5f, 1, 0, -112, 480, 38, () => {
                if (!starUnlocked) { Toast("需先完成原创支线「新星杯之路」", GGOUiKit.Warn); return; }
                GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu();
            }, CBtn, 14, chap == GGOStorySystem.StarRoadChapterId ? CAccent : GGOUiKit.Dim);
            GGOUiKit.Btn(panel.transform, "PickChampionsStory", championsUnlocked ? "冠军之路（4 节点）" : "冠军之路：完成挑战之路后开放", 0.5f, 1, 0, -154, 480, 38, () => {
                if (!championsUnlocked) { Toast("需先完成原创支线「挑战之路」", GGOUiKit.Warn); return; }
                GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu();
            }, CBtn, 14, chap == GGOStorySystem.ChampionsRoadChapterId ? CAccent : GGOUiKit.Dim);
            GGOUiKit.Btn(panel.transform, "PickWorldRoad", worldUnlocked ? "世界之路（4 节点）" : "世界之路：完成冠军之路后开放", 0.5f, 1, 0, -196, 480, 38, () => {
                if (!worldUnlocked) { Toast("需先完成原创支线「冠军之路」", GGOUiKit.Warn); return; }
                GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu();
            }, CBtn, 14, chap == GGOStorySystem.WorldRoadChapterId ? CAccent : GGOUiKit.Dim);
            GGOUiKit.Btn(panel.transform, "PickLegendRoad", legendUnlocked ? "传奇之路（4 节点）" : "传奇之路：完成世界之路后开放", 0.5f, 1, 0, -238, 480, 38, () => {
                if (!legendUnlocked) { Toast("需先完成原创支线「世界之路」", GGOUiKit.Warn); return; }
                GGOStorySystem.StartStory(data, GGOStorySystem.LegendRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu();
            }, CBtn, 14, chap == GGOStorySystem.LegendRoadChapterId ? CAccent : GGOUiKit.Dim);
            GGOUiKit.Btn(panel.transform, "PickPeakRoad", peakUnlocked ? "巅峰之路（4 节点）" : "巅峰之路：完成传奇之路后开放", 0.5f, 1, 0, -280, 480, 38, () => {
                if (!peakUnlocked) { Toast("需先完成原创支线「传奇之路」", GGOUiKit.Warn); return; }
                GGOStorySystem.StartStory(data, GGOStorySystem.PeakRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu();
            }, CBtn, 14, chap == GGOStorySystem.PeakRoadChapterId ? CAccent : GGOUiKit.Dim);
            GGOUiKit.Btn(panel.transform, "PickGloryRoad", gloryUnlocked ? "荣耀之路（4 节点）" : "荣耀之路：完成巅峰之路后开放", 0.5f, 1, 0, -322, 480, 38, () => {
                if (!gloryUnlocked) { Toast("需先完成原创支线「巅峰之路」", GGOUiKit.Warn); return; }
                GGOStorySystem.StartStory(data, GGOStorySystem.GloryRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu();
            }, CBtn, 14, chap == GGOStorySystem.GloryRoadChapterId ? CAccent : GGOUiKit.Dim);
            string chapName = chap == GGOStorySystem.GloryRoadChapterId ? "荣耀之路" : (chap == GGOStorySystem.PeakRoadChapterId ? "巅峰之路" : (chap == GGOStorySystem.LegendRoadChapterId ? "传奇之路" : (chap == GGOStorySystem.WorldRoadChapterId ? "世界之路" : (chap == GGOStorySystem.ChampionsRoadChapterId ? "冠军之路" : (chap == GGOStorySystem.StarRoadChapterId ? "挑战之路" : "新星杯之路")))));
            GGOUiKit.Txt(panel.transform, "ChapterNow", "当前章节：" + chapName + "（原创支线，非官方剧情）", 0.5f, 1, 0, -364, 700, 22, 13, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            if (node == null || GGOStorySystem.IsStoryComplete(data))
            {
                GGOUiKit.Txt(panel.transform, "Text", "原创支线已完成。感谢游玩，更多球队与赛事等待探索。", 0.5f, 1, 0, -408, 660, 80, 18, GGOUiKit.Text, TextAnchor.MiddleCenter);
                if (starUnlocked && chap != GGOStorySystem.StarRoadChapterId)
                    GGOUiKit.Btn(panel.transform, "GoStar", "体验第二条原创支线：挑战之路", 0.5f, 1, 0, -498, 460, 50, () => { GGOStorySystem.StartStory(data, GGOStorySystem.StarRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu(); }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
                if (championsUnlocked && chap != GGOStorySystem.ChampionsRoadChapterId)
                    GGOUiKit.Btn(panel.transform, "GoChampions", "体验第三条原创支线：冠军之路", 0.5f, 1, 0, -552, 460, 50, () => { GGOStorySystem.StartStory(data, GGOStorySystem.ChampionsRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu(); }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
                if (worldUnlocked && chap != GGOStorySystem.WorldRoadChapterId)
                    GGOUiKit.Btn(panel.transform, "GoWorld", "体验第四条原创支线：世界之路", 0.5f, 1, 0, -606, 460, 50, () => { GGOStorySystem.StartStory(data, GGOStorySystem.WorldRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu(); }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
                if (legendUnlocked && chap != GGOStorySystem.LegendRoadChapterId)
                    GGOUiKit.Btn(panel.transform, "GoLegend", "体验第五条原创支线：传奇之路", 0.5f, 1, 0, -660, 460, 50, () => { GGOStorySystem.StartStory(data, GGOStorySystem.LegendRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu(); }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
                if (peakUnlocked && chap != GGOStorySystem.PeakRoadChapterId)
                    GGOUiKit.Btn(panel.transform, "GoPeak", "体验第六条原创支线：巅峰之路", 0.5f, 1, 0, -714, 460, 50, () => { GGOStorySystem.StartStory(data, GGOStorySystem.PeakRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu(); }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
                if (gloryUnlocked && chap != GGOStorySystem.GloryRoadChapterId)
                    GGOUiKit.Btn(panel.transform, "GoGlory", "体验第七条原创支线：荣耀之路", 0.5f, 1, 0, -768, 460, 50, () => { GGOStorySystem.StartStory(data, GGOStorySystem.GloryRoadChapterId); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowStoryMenu(); }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
                GGOUiKit.Btn(panel.transform, "Back", "返回主菜单", 0.5f, 0, 0, 24, 300, 46, () => { CloseMainMenu(); ShowMainMenu(); }, CBtn, 17);
                return;
            }
            GGOUiKit.Txt(panel.transform, "NodeTitle", node.title, 0.5f, 1, 0, -408, 680, 34, 22, CAccent, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Speaker", "讲述：" + node.speaker, 0.5f, 1, 0, -450, 680, 24, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Text", node.text, 0.5f, 1, 0, -494, 640, 90, 16, GGOUiKit.Text, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Reward", node.rewardCoins > 0 ? $"节点奖励：{node.rewardCoins} 金币" + (string.IsNullOrEmpty(node.rewardUnlockTeamId) ? "" : " · 解锁 " + node.rewardUnlockTeamId) : "对话节点", 0.5f, 1, 0, -598, 680, 24, 13, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            if (string.IsNullOrEmpty(node.matchOpponentTeamId))
            {
                GGOUiKit.Btn(panel.transform, "Next", "继续对话", 0.5f, 1, 0, -640, 420, 54, () => {
                    if (GGOStorySystem.CompleteDialogueNode(data)) { GGOStorySystem.RefreshQuests(data); string e; GGOSaveSystem.Save("slot1", data, out e); }
                    CloseMainMenu(); ShowStoryMenu();
                }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 19, Color.white);
            }
            else
            {
                string opp = node.matchOpponentTeamId;
                GGOUiKit.Btn(panel.transform, "Play", $"进行剧情比赛：赤足 vs {db.Team(opp)?.shortName}", 0.5f, 1, 0, -640, 520, 54, () => {
                    playerTeamIdChoice = "chizu"; opponentTeamIdChoice = opp; var home = db.Team("chizu"); starters.Clear(); if (home != null) for (int i = 0; i < home.playerIds.Count && i < 5; i++) starters.Add(home.playerIds[i]);
                    previewFormationId = "chizu_diamond"; setupMode = GGOMatchMode.Exhibition; halfSecondsChoice = 30f; CloseMainMenu(); StartMatchFromSetup();
                }, new Color(0.76f, 0.45f, 0.16f, 0.98f), 19, Color.white);
            }
            GGOUiKit.Btn(panel.transform, "Back", "返回主菜单", 0.5f, 0, 0, 10, 300, 42, () => { CloseMainMenu(); ShowMainMenu(); }, CBtn, 17);
        }

        void ApplySettings(GGOSaveData data)
        {
            if (data == null || data.settings == null) return;
            ApplyAudioSettings(data.settings);
            if (view != null) view.SetCameraMode(Mathf.Clamp(data.settings.cameraMode, 0, 2));
        }

        void ApplyAudioSettings(GGOSaveSettings s)
        {
            if (s == null) return;
            audioSettings = s;
            AudioListener.volume = GGOAudioMix.Master(s);
            if (sfxSource != null) sfxSource.volume = Mathf.Clamp01(s.sfxVolume);
            if (musicSource != null) musicSource.volume = Mathf.Clamp01(s.musicVolume);
        }

        void EnsureMusic()
        {
            if (musicStarted || musicSource != null) return;
            try
            {
                var go = new GameObject("Music"); go.transform.SetParent(transform, false);
                musicSource = go.AddComponent<AudioSource>(); musicSource.loop = true; musicSource.playOnAwake = false;
                bgmClip = MakeMusicClip(); musicSource.clip = bgmClip; musicSource.volume = GGOAudioMix.Music(audioSettings); musicSource.Play();
                musicStarted = true;
            }
            catch (Exception e) { Debug.LogWarning("GGO_MUSIC_START_SKIPPED " + e.Message); }
        }

        static AudioClip MakeMusicClip()
        {
            int sr = 22050; int n = sr * 8; var data = new float[n];
            float[] notes = { 220f, 277.18f, 329.63f, 440f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sr; int bar = (int)(t / 2f) % notes.Length; float local = t % 2f;
                float env = Mathf.Min(1f, local * 4f) * Mathf.Min(1f, (2f - local) * 4f);
                data[i] = (Mathf.Sin(2f * Mathf.PI * notes[bar] * t) * 0.045f + Mathf.Sin(2f * Mathf.PI * notes[bar] * 0.5f * t) * 0.025f) * env;
            }
            var clip = AudioClip.Create("GGO_BGM", n, 1, sr, false); clip.SetData(data, 0); return clip;
        }

        void SetMusicScene(string scene)
        {
            if (musicSource == null) return;
            musicSource.pitch = scene == "match" ? 1.04f : scene == "report" ? 0.96f : 1f;
        }

        void ShowSettingsMenu()
        {
            string err; GGOSaveData data;
            if (!GGOSaveSystem.Load("slot1", out data, out err) || data == null) data = GGOSaveSystem.CreateNew(db, "slot1", "领队", "chizu");
            ApplySettings(data);
            mainMenuRoot = GGOUiKit.Stretch("SettingsMenuRoot", rootUi, 0, 0, 0, 0);
            GGOUiKit.Fill(mainMenuRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.9f));
            var panel = GGOUiKit.Img(mainMenuRoot, "Panel", 0.5f, 0.5f, 0, 0, 760, 700, new Color(0.04f, 0.07f, 0.098f, 0.99f));
            GGOUiKit.Txt(panel.transform, "Title", "设置", 0.5f, 1, 0, -24, 700, 44, 30, CGold, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Info", $"主音量 {data.settings.masterVolume * 100f:0}% · 音乐 {data.settings.musicVolume * 100f:0}% · 音效 {data.settings.sfxVolume * 100f:0}% · 静音 {(data.settings.muted ? "开" : "关")} · 镜头 {data.settings.cameraMode} · 姓名牌 {(data.settings.showNameplates ? "开" : "关")}", 0.5f, 1, 0, -80, 700, 26, 13, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            float y = -130f;
            GGOUiKit.Btn(panel.transform, "Master", "主音量：100% / 70% / 40%", 0.5f, 1, 0, y, 520, 46, () => { data.settings.masterVolume = data.settings.masterVolume > 0.85f ? 0.7f : data.settings.masterVolume > 0.55f ? 0.4f : 1f; ApplySettings(data); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowSettingsMenu(); }, CBtn, 16, GGOUiKit.Text); y -= 58f;
            GGOUiKit.Btn(panel.transform, "Music", "音乐音量：100% / 50% / 0%", 0.5f, 1, 0, y, 520, 46, () => { data.settings.musicVolume = data.settings.musicVolume > 0.75f ? 0.5f : data.settings.musicVolume > 0.25f ? 0f : 1f; string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowSettingsMenu(); }, CBtn, 16, GGOUiKit.Text); y -= 58f;
            GGOUiKit.Btn(panel.transform, "Sfx", "音效音量：100% / 50% / 0%", 0.5f, 1, 0, y, 520, 46, () => { data.settings.sfxVolume = data.settings.sfxVolume > 0.75f ? 0.5f : data.settings.sfxVolume > 0.25f ? 0f : 1f; string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowSettingsMenu(); }, CBtn, 16, GGOUiKit.Text); y -= 58f;
            GGOUiKit.Btn(panel.transform, "Mute", "静音：开 / 关", 0.5f, 1, 0, y, 520, 46, () => { data.settings.muted = !data.settings.muted; ApplySettings(data); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowSettingsMenu(); }, CBtn, 16, GGOUiKit.Text); y -= 58f;
            GGOUiKit.Btn(panel.transform, "Camera", "镜头：战术俯瞰 / 追球转播 / 场边直拍", 0.5f, 1, 0, y, 520, 46, () => { data.settings.cameraMode = (data.settings.cameraMode + 1) % 3; ApplySettings(data); string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowSettingsMenu(); }, CBtn, 16, GGOUiKit.Text); y -= 58f;
            GGOUiKit.Btn(panel.transform, "Nameplates", "姓名牌：开 / 关", 0.5f, 1, 0, y, 520, 46, () => { data.settings.showNameplates = !data.settings.showNameplates; string e; GGOSaveSystem.Save("slot1", data, out e); CloseMainMenu(); ShowSettingsMenu(); }, CBtn, 16, GGOUiKit.Text);
            GGOUiKit.Btn(panel.transform, "Back", "返回主菜单", 0.5f, 0, 0, 24, 300, 46, () => { CloseMainMenu(); ShowMainMenu(); }, CBtn, 17);
        }

        void ShowQuestMenu()
        {
            string err; GGOSaveData data;
            if (!GGOSaveSystem.Load("slot1", out data, out err) || data == null) data = GGOSaveSystem.CreateNew(db, "slot1", "领队", "chizu");
            var newly = GGOStorySystem.RefreshQuests(data); if (newly.Count > 0) GGOSaveSystem.Save("slot1", data, out err);
            mainMenuRoot = GGOUiKit.Stretch("QuestMenuRoot", rootUi, 0, 0, 0, 0);
            GGOUiKit.Fill(mainMenuRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.9f));
            var panel = GGOUiKit.Img(mainMenuRoot, "Panel", 0.5f, 0.5f, 0, 0, 760, 900, new Color(0.04f, 0.07f, 0.098f, 0.99f)); // V0.7.36：15 个任务需要更高面板（900；起始 -84、行距 48，第 15 项描述底部约 -808，返回按钮顶部约 -830）
            GGOUiKit.Txt(panel.transform, "Title", "任务列表 / 成就", 0.5f, 1, 0, -24, 700, 44, 30, CGold, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Info", $"已完成 {data.profile.completedQuestIds.Count}/{GGOStorySystem.Quests.Count} · 金币 {data.profile.coins}", 0.5f, 1, 0, -76, 680, 26, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            float y = -62f; // V0.7.40：18 个任务按 42px 行距排列（面板 900；第 18 项标题 -776、描述 -804 底部约 -828，返回按钮顶部约 -834，留 6px 间距）
            foreach (var q in GGOStorySystem.Quests)
            {
                bool done = data.profile.completedQuestIds.Contains(q.questId);
                GGOUiKit.Txt(panel.transform, "Q_" + q.questId, q.title + (done ? "  ✓ 已完成" : "  ○ 未完成"), 0, 1, 40, y, 420, 28, 18, done ? GGOUiKit.Good : GGOUiKit.Text, TextAnchor.UpperLeft);
                GGOUiKit.Txt(panel.transform, "D_" + q.questId, q.description + $" · 奖励 {q.rewardCoins} 金币", 0, 1, 40, y - 28, 660, 24, 13, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
                y -= 42f;
            }
            GGOUiKit.Btn(panel.transform, "Back", "返回主菜单", 0.5f, 0, 0, 24, 300, 42, () => { CloseMainMenu(); ShowMainMenu(); }, CBtn, 17);
        }

        void ShowArchiveMenu()
        {
            string err; GGOSaveData data;
            if (!GGOSaveSystem.Load("slot1", out data, out err) || data == null) data = GGOSaveSystem.CreateNew(db, "slot1", "领队", "chizu");
            mainMenuRoot = GGOUiKit.Stretch("ArchiveMenuRoot", rootUi, 0, 0, 0, 0);
            GGOUiKit.Fill(mainMenuRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.9f));
            var panel = GGOUiKit.Img(mainMenuRoot, "Panel", 0.5f, 0.5f, 0, 0, 820, 780, new Color(0.04f, 0.07f, 0.098f, 0.99f));
            GGOUiKit.Txt(panel.transform, "Title", "球队档案 / 收藏", 0.5f, 1, 0, -24, 760, 44, 30, CGold, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Info", $"金币 {data.profile.coins} · 已解锁球员 {data.profile.unlockedPlayerIds.Count} · 已解锁技能 {data.profile.unlockedSkillIds.Count} · 已完成任务 {data.profile.completedQuestIds.Count}", 0.5f, 1, 0, -76, 760, 26, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            float y = -120f; int shown = 0;
            if (data.teamArchives != null)
            {
                foreach (var a in data.teamArchives)
                {
                    if (shown >= 4) break; var t = db.Team(a.teamId);
                    GGOUiKit.Txt(panel.transform, "A_" + a.teamId, $"{t?.displayName ?? a.teamId}  {a.matches} 场 · {a.wins}胜{a.draws}平{a.losses}负 · 进{a.goalsFor}/失{a.goalsAgainst} · 奖杯{a.trophies}", 0, 1, 40, y, 740, 28, 17, GGOUiKit.Text, TextAnchor.UpperLeft);
                    GGOUiKit.Txt(panel.transform, "B_" + a.teamId, $"解锁球员 {a.unlockedPlayerIds.Count} · 解锁技能 {a.unlockedSkillIds.Count} · 历史 {a.history.Count} 条", 0, 1, 40, y - 26, 740, 22, 12, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
                    y -= 78f; shown++;
                }
            }
            if (shown == 0) GGOUiKit.Txt(panel.transform, "Empty", "暂无球队比赛档案。完成一场比赛后会自动记录。", 0.5f, 1, 0, -180, 700, 40, 17, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "GrowthTitle", "球员成长 / 技能熟练度", 0, 1, 40, y - 8, 740, 26, 18, CGold, TextAnchor.UpperLeft);
            var grown = db.cards.FindAll(c => c.growth.level > 1 || c.growth.xp > 0f || c.skillGrowth.Count > 0);
            if (grown.Count == 0) GGOUiKit.Txt(panel.transform, "GrowthEmpty", "暂无成长记录。完成比赛并启用成长后会自动记录。", 0, 1, 40, y - 40, 740, 24, 13, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            else
            {
                for (int i = 0; i < grown.Count && i < 3; i++)
                {
                    var c = grown[i];
                    GGOUiKit.Txt(panel.transform, "G_" + c.playerId, $"{c.displayName} · Lv{c.growth.level} · XP {c.growth.xp:0}/{c.growth.xpToNext:0} · 技能成长 {c.skillGrowth.Count} 项", 0, 1, 40, y - 40 - i * 28, 740, 24, 13, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false);
                }
                // V0.6.2 技能熟练度明细：显示首个成长球员的逐技能等级（最多 3 项）
                var detail = grown[0];
                float sy = y - 40 - 3 * 28 - 4;
                if (detail.skillGrowth != null && detail.skillGrowth.Count > 0)
                {
                    for (int k = 0; k < detail.skillGrowth.Count && k < 3; k++)
                    {
                        var sg = detail.skillGrowth[k];
                        float bonusPct = Mathf.Clamp(sg.level - 1, 0, GGOProficiency.MaxLevel - 1) * GGOProficiency.PerLevel * 100f;
                        GGOUiKit.Txt(panel.transform, "SG_" + k, $"  · {sg.skillName} Lv{sg.level}（熟练加成 +{bonusPct:0}%）· 使用 {sg.uses} 次", 0, 1, 40, sy - k * 24, 740, 22, 12, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
                    }
                }
                else GGOUiKit.Txt(panel.transform, "SGEmpty", $"  · {detail.displayName} 暂无技能熟练度记录（Lv1，无加成）", 0, 1, 40, sy, 740, 22, 12, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            }
            GGOUiKit.Btn(panel.transform, "Back", "返回主菜单", 0.5f, 0, 0, 24, 300, 46, () => { CloseMainMenu(); ShowMainMenu(); }, CBtn, 17);
        }

        void ShowTeamSelectOverlay(bool opponent)
        {
            if (setupRoot == null) return;
            CloseTeamSelect();
            teamSelectRoot = GGOUiKit.Stretch("TeamSelectRoot", setupRoot, 0, 0, 0, 0);
            GGOUiKit.Fill(teamSelectRoot, "Dim", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.88f));
            var panel = GGOUiKit.Img(teamSelectRoot, "Panel", 0.5f, 0.5f, 0, 0, 1240, 820, new Color(0.04f, 0.07f, 0.098f, 0.99f));
            GGOUiKit.Txt(panel.transform, "Title", opponent ? "选择对手球队" : "选择我方球队", 0, 1, 26, -16, 700, 38, 28, CGold, TextAnchor.UpperLeft);
            GGOUiKit.Txt(panel.transform, "Sub", "V0.5 多球队：赤足队 / 柏亚斯队 / 巴西森巴队 / 英格兰三狮队 / 阿根廷探戈队可选；其余球队仅显示锁定状态与解锁条件，不生成虚构球员或技能。", 0, 1, 28, -54, 1160, 22, 13, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            int idx = 0;
            foreach (var t in db.teams)
            {
                if (opponent && t.teamId == playerTeamIdChoice) continue;
                int col = idx % 3, row = idx / 3; idx++;
                float x = 26 + col * 400f, y = -92 - row * 172f;
                bool selectable = t.isUnlocked && t.playerIds.Count >= 5;
                var card = GGOUiKit.Img(panel.transform, "TeamCard_" + t.teamId, 0, 1, x, y, 384, 160, selectable ? new Color(0.065f, 0.1f, 0.13f, 0.96f) : new Color(0.04f, 0.055f, 0.07f, 0.9f));
                GGOUiKit.Img(card.transform, "Stripe", 0, 1, 0, 0, 384, 5, GGOUiKit.Hex(t.colorHex), false);
                GGOUiKit.Img(card.transform, "LogoBg", 0, 1, 14, -18, 52, 52, GGOUiKit.Hex(t.colorHex) * 0.35f, false);
                GGOUiKit.Txt(card.transform, "Logo", t.teamLogoText, 0, 1, 14, -18, 52, 52, 26, GGOUiKit.Hex(t.colorHex), TextAnchor.MiddleCenter, FontStyle.Bold, false);
                GGOUiKit.Txt(card.transform, "Name", t.displayName, 0, 1, 78, -18, 290, 30, 22, selectable ? GGOUiKit.Text : GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(card.transform, "Style", t.playStyle + " · " + t.playerIds.Count + " 名球员", 0, 1, 78, -48, 290, 20, 12, GGOUiKit.Hex(t.colorHex), TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(card.transform, "Desc", t.description, 0, 1, 14, -78, 356, 38, 10, new Color(0.72f, 0.8f, 0.84f), TextAnchor.UpperLeft, FontStyle.Normal, true);
                string state = selectable ? (t.teamId == playerTeamIdChoice ? "● 当前我方球队" : (t.teamId == opponentTeamIdChoice ? "● 当前对手" : "○ 已解锁 · 点击选择")) : "锁定：" + t.unlockCondition;
                GGOUiKit.Txt(card.transform, "State", state, 0, 1, 14, -118, 250, 20, 10, selectable ? GGOUiKit.Good : GGOUiKit.Warn, TextAnchor.UpperLeft, FontStyle.Normal, false);
                GGOUiKit.Txt(card.transform, "Source", t.sourceStatus, 0, 1, 14, -138, 250, 22, 9, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, true);
                if (selectable)
                {
                    string tid = t.teamId;
                    GGOUiKit.Btn(card.transform, "Pick", opponent ? "设为对手" : "使用该队", 1, 0, -12, 8, 120, 30, () => { if (opponent) SelectOpponentTeam(tid); else SelectPlayerTeam(tid); }, new Color(0.42f, 0.28f, 0.1f, 0.96f), 12, CGold);
                }
            }
            GGOUiKit.Btn(panel.transform, "CloseTeamSelect", "关闭", 0.5f, 0, 0, 16, 220, 40, CloseTeamSelect, CBtn, 16);
        }

        void SelectAce()
        {
            if (engine == null) return;
            var me = engine.Teams[0];
            var ace = me.players.Find(p => p.Id == "chizu_myth") ?? me.players.Find(p => !p.IsKeeper) ?? (me.players.Count > 0 ? me.players[0] : null);
            if (ace != null) SelectTarget(ace.Id);
        }

        public void SyncSetupToView()
        {
            if (view == null) return;
            // 预览：把我方已装入战卡生成掌上机器人并摆在阵型站位上（只读视觉预览，不启动比赛）
            cfg.starters = new List<string>(starters); cfg.formationId = previewFormationId; cfg.activeLeaderId = leaderIdChoice; cfg.halfSeconds = halfSecondsChoice; cfg.seed = 20260714; cfg.playerTeamId = playerTeamIdChoice; cfg.opponentTeamId = opponentTeamIdChoice;
            view.ShowSetupBoxes(cfg, boxInserted);
            view.ShowSetupPreview(db, starters, previewFormationId);
        }

        void BuildMiniPitch(Transform parent, float px, float py, float w, float h, string formationId)
        {
            var bg = GGOUiKit.Img(parent, "MiniPitch", 0, 1, px, py, w, h, new Color(0.055f, 0.2f, 0.16f, 0.96f));
            GGOUiKit.Img(bg.transform, "MidLine", 0.5f, 0.5f, 0, 0, 2, h - 16, new Color(0.75f, 0.9f, 0.85f, 0.5f), false);
            var cc = GGOUiKit.Img(bg.transform, "CenterCircle", 0.5f, 0.5f, 0, 0, 46, 46, new Color(0.75f, 0.9f, 0.85f, 0.24f), false); cc.sprite = null; cc.type = Image.Type.Simple;
            GGOUiKit.Img(bg.transform, "LBox", 0, 0.5f, 6, 0, 44, 110, new Color(0.75f, 0.9f, 0.85f, 0.16f), false); GGOUiKit.Img(bg.transform, "RBox", 1, 0.5f, -6, 0, 44, 110, new Color(0.75f, 0.9f, 0.85f, 0.16f), false);
            GGOUiKit.Txt(bg.transform, "DirL", "← 赤足防守", 0, 0, 8, 5, 120, 18, 11, new Color(0.7f, 0.88f, 0.82f, 0.8f), TextAnchor.LowerLeft, FontStyle.Normal, false);
            GGOUiKit.Txt(bg.transform, "DirR", "进攻 →", 1, 0, -8, 5, 80, 18, 11, new Color(0.7f, 0.88f, 0.82f, 0.8f), TextAnchor.LowerRight, FontStyle.Normal, false);
            var f = db.Formation(formationId); if (f == null) return;
            var cards = new List<GGOCard>(); foreach (var id in starters) { var c = db.Card(id); if (c != null) cards.Add(c); }
            var assign = GGOFormationSystem.Assign(cards, f);
            for (int ci = 0; ci < cards.Count; ci++)
            {
                int si = assign[ci]; var slot = f.slots[si];
                float xx = 44f + slot.x * (w - 88f), yy = (h - 18f) * 0.5f - slot.z * (h - 44f) * 0.5f - 8f;
                Color ac = view != null ? view.GetAccent(cards[ci].playerId) : Color.white; bool reserve = cards[ci].isReserve;
                var dot = GGOUiKit.Img(bg.transform, "Player", 0, 0.5f, xx - 15, yy, 30, 30, new Color(0.04f, 0.06f, 0.075f, 0.96f)); dot.sprite = null;
                GGOUiKit.Txt(dot.transform, "N", cards[ci].jerseyNumber.ToString(), 0.5f, 0.5f, 0, 0, 30, 30, 14, reserve ? GGOUiKit.Warn : ac, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(bg.transform, "Nm", cards[ci].displayName, 0.5f, 0, (xx) / w, 0, 80, 16, 11, GGOUiKit.Text, TextAnchor.LowerCenter, FontStyle.Normal, false).rectTransform.anchoredPosition = new Vector2(xx - w * 0.5f, 1f);
            }
        }

        void StartMatchFromSetup()
        {
            string why = ValidateStarters(); if (why != null) { Debug.LogWarning("GGO_START_REJECT " + why); return; }
            cfg.starters = new List<string>(starters); cfg.formationId = previewFormationId; cfg.activeLeaderId = leaderIdChoice; cfg.halfSeconds = halfSecondsChoice; cfg.seed = 20260714; cfg.autoSkills = true;
            cfg.mode = setupMode; cfg.playerTeamId = playerTeamIdChoice; cfg.opponentTeamId = opponentTeamIdChoice; cfg.halfSeconds = halfSecondsChoice;
            StartMatch(cfg);
        }

        public void StartMatch(GGOMatchConfig config)
        {
            EnsureView(); // V0.7.11：若从赛事/剧情等入口直接开赛，确保 3D 视图已构建
            cfg = config; cfg.starters = new List<string>(config.starters);
            if (setupRoot != null) { Destroy(setupRoot.gameObject); setupRoot = null; }
            CurrentScreen = Screen.Game; paused = false; reportShown = false; demoStep = 0;
            engine = new GGOMatchEngine(db, config);
            view.ClearMatchVisuals();
            view.ActivateMatch(engine);
            commandTargetId = null; selectedSkillIndex = 0; lastEventSeqSeen = 0;
            ClearOverlay();
            CloseMainMenu();
            BuildGameUi();
            BuildNameplates();
            RefreshGameUi();
            SetMusicScene("match");
        }

        // ==================== 比赛界面 ====================
        readonly GGOCommandType[] CmdOrder = { GGOCommandType.Advance, GGOCommandType.Retreat, GGOCommandType.Left, GGOCommandType.Right, GGOCommandType.Sprint, GGOCommandType.Slow, GGOCommandType.Pass, GGOCommandType.Shoot, GGOCommandType.Tackle, GGOCommandType.Intercept, GGOCommandType.Recover, GGOCommandType.Keeper };
        readonly string[] CmdHotkeys = { "W", "S", "A", "D", "Shift", "C", "F", "G", "V", "B", "H", "J" };
        readonly string[] CmdIcon = { "▲", "▼", "◀", "▶", "»", "▸", "F", "G", "V", "B", "H", "J" };

        void BuildGameUi()
        {
            try { BuildGameUiInner(); } catch (Exception e) { Debug.LogError("GGO_BUILD_GAME_UI_FAILED " + e); throw; }
        }
        void BuildGameUiInner()
        {
            rowNames.Clear(); rowStatusRects.Clear();
            nameplateRoot = null; nameplateTexts.Clear();
            ClosePersonalOverlay();
            if (gameRoot != null) Destroy(gameRoot.gameObject);
            if (overlayRoot != null) Destroy(overlayRoot.gameObject); overlayRoot = null;
            if (reportRoot != null) { Destroy(reportRoot.gameObject); reportRoot = null; }
            if (subRoot != null) { Destroy(subRoot.gameObject); subRoot = null; }
            gameRoot = GGOUiKit.Stretch("GameRoot", rootUi, 0, 0, 0, 0);
            // 顶栏
            var top = GGOUiKit.Fill(gameRoot, "TopBar", 0, 0, 0, 834, new Color(0.025f, 0.045f, 0.065f, 0.94f));
            SaveDebugLog("GGO_UI_STEP topbar");
            GGOUiKit.Img(gameRoot, "TopLine", 0, 0, 0, 0, 1600, 2, new Color(1f, 0.75f, 0.38f, 0.55f), false).rectTransform.anchoredPosition = new Vector2(800, 850);
            GGOUiKit.Txt(top.transform, "Brand", "GGO", 0, 0.5f, 26, 0, 80, 40, 32, CGold, TextAnchor.MiddleLeft, FontStyle.Normal);
            GGOUiKit.Txt(top.transform, "Brand2", "超智能足球", 0, 0.5f, 100, 2, 150, 26, 17, new Color(0.9f, 0.94f, 0.95f), TextAnchor.MiddleLeft, FontStyle.Normal, false);
            GGOUiKit.Txt(top.transform, "LeaderBadge", "", 0, 0.5f, 260, 0, 280, 26, 13, CGold, TextAnchor.MiddleLeft, FontStyle.Normal, false).name = "LeaderBadge";
            // 记分牌
            var sb = GGOUiKit.Img(top.transform, "Scoreboard", 0.5f, 0.5f, 0, 0, 480, 62, new Color(0.05f, 0.085f, 0.11f, 0.96f));
            GGOUiKit.Txt(sb.transform, "HomeName", "赤足队", 0, 0.5f, 16, 0, 150, 26, 19, GGOUiKit.Chizu, TextAnchor.MiddleLeft, FontStyle.Normal, false);
            GGOUiKit.Txt(sb.transform, "AwayName", "柏亚斯队", 1, 0.5f, -16, 0, 150, 26, 19, GGOUiKit.Baiyasi, TextAnchor.MiddleRight, FontStyle.Normal, false);
            scoreText = GGOUiKit.Txt(sb.transform, "Score", "0 : 0", 0.5f, 0.5f, 0, -1, 150, 48, 40, Color.white, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            halfText = GGOUiKit.Txt(sb.transform, "Half", "上半场", 0, 0.5f, 104, 0, 80, 24, 13, GGOUiKit.Dim, TextAnchor.MiddleLeft, FontStyle.Normal, false);
            clockText = GGOUiKit.Txt(sb.transform, "Clock", "00:45", 1, 0.5f, -98, 0, 84, 24, 18, CAccent, TextAnchor.MiddleRight, FontStyle.Normal, false);
            GGOUiKit.Bar(sb.transform, "TimeBar", 0.5f, 0, 0, 2, 300, 3, CGold, new Color(0.15f, 0.2f, 0.24f, 0.9f), out timeBar);
            // 右侧镜头/音效/暂停
            string[] camNames = { "战术俯瞰", "追球转播", "场边直拍" };
            for (int i = 0; i < 3; i++) { int ci = i; camButtons[i] = GGOUiKit.Btn(top.transform, "Cam" + i, camNames[i], 1, 0.5f, -452 + i * 84, 0, 80, 34, () => { view.SetCameraMode(ci); }, CBtn, 13); }
            btnAudio = GGOUiKit.Btn(top.transform, "Audio", "♪ 开", 1, 0.5f, -196, 0, 62, 34, ToggleAudio, CBtn, 13);
            btnVoice = GGOUiKit.Btn(top.transform, "Voice", "◉ 耳机待命", 1, 0.5f, -72, 0, 116, 34, ToggleVoice, new Color(0.1f, 0.22f, 0.24f, 0.95f), 13, CAccent);
            btnPause = GGOUiKit.Btn(top.transform, "Pause", "Ⅱ", 1, 0.5f, -20, 0, 44, 34, TogglePause, CBtn, 16);

            // 左侧名单面板
            var left = GGOUiKit.Fill(gameRoot, "LeftPanel", 12, 1330, 56, 12, new Color(0.035f, 0.06f, 0.085f, 0.9f), true);
            SaveDebugLog("GGO_UI_STEP leftpanel");
            GGOUiKit.Txt(left.transform, "LT", "赤足队 · 场上球员", 0, 1, 14, -10, 200, 26, 16, CGold, TextAnchor.UpperLeft, FontStyle.Normal, false);
            GGOUiKit.Txt(left.transform, "LT2", "点选 = 指挥对象；状态来自大脑 AI", 0, 1, 14, -34, 250, 20, 11, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            rosterStatus.Clear(); rosterBars.Clear(); rosterHoldDots.Clear(); rosterRows.Clear();
            for (int i = 0; i < 5; i++)
            {
                int idx = i; var rowBg = GGOUiKit.Img(left.transform, "Row" + i, 0, 1, 8, -50 - i * 62, 258, 58, new Color(0.065f, 0.1f, 0.13f, 0.94f)); var rb = rowBg.gameObject.AddComponent<Button>(); rb.targetGraphic = rowBg; rb.onClick.AddListener(() => SelectTarget(RosterId(idx)));
                rosterRows.Add(rowBg);
                GGOUiKit.Txt(rowBg.transform, "PosDot", "", 0, 0.5f, 8, 0, 30, 30, 13, CAccent, TextAnchor.MiddleCenter, FontStyle.Normal, false).name = "RowDot";
                rosterStatus.Add(GGOUiKit.Txt(rowBg.transform, "RowStatus", "—", 0, 1, 44, -12, 190, 16, 11, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false));
                var holdDot = GGOUiKit.Img(rowBg.transform, "Hold", 1, 1, -12, -10, 8, 8, new Color(0.1f, 0.16f, 0.18f, 0.8f)); rosterHoldDots.Add(holdDot);
                GGOUiKit.Txt(rowBg.transform, "RowMeta", "", 0, 1, 44, -27, 190, 14, 10, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false).name = "RowMeta";
                GGOUiKit.Bar(rowBg.transform, "Energy", 0, 0, 44, 7, 88, 5, CGold, Color.white, out Image eb); rosterBars.Add(eb);
                GGOUiKit.Txt(rowBg.transform, "EnergyL", "EN", 0, 0, 10, 3, 26, 14, 9, GGOUiKit.Dim, TextAnchor.LowerLeft, FontStyle.Normal, false);
                GGOUiKit.Bar(rowBg.transform, "Stamina", 0, 0, 164, 7, 82, 5, CAccent, Color.white, out Image sb2); rosterBars.Add(sb2);
                GGOUiKit.Txt(rowBg.transform, "StaminaL", "ST", 0, 0, 136, 3, 26, 14, 9, GGOUiKit.Dim, TextAnchor.LowerLeft, FontStyle.Normal, false);
            }
            // 选中球员/战卡
            var card = GGOUiKit.Img(left.transform, "SelectedCard", 0, 0, 8, 8, 258, 366, new Color(0.05f, 0.085f, 0.11f, 0.94f));
            SaveDebugLog("GGO_UI_STEP card");
            selectedText = GGOUiKit.Txt(card.transform, "SelTitle", "全队指挥", 0, 1, 10, -8, 238, 24, 16, CGold, TextAnchor.UpperLeft, FontStyle.Normal, false);
            selSubText = GGOUiKit.Txt(card.transform, "SelSub", "按 E 自动接管持球者/最近球员；点选后 E 接管；Tab 智能切换 / Q 手动切换", 0, 1, 10, -31, 240, 18, 10, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            skillCardTitle = GGOUiKit.Txt(card.transform, "SkillTitle", "", 0, 1, 10, -54, 240, 22, 14, Color.white, TextAnchor.UpperLeft, FontStyle.Normal, false);
            skillCardBody = GGOUiKit.Txt(card.transform, "SkillBody", "", 0, 1, 10, -78, 238, 190, 11, new Color(0.75f, 0.83f, 0.87f));
            GGOUiKit.Bar(card.transform, "FocusEnergy", 0, 0, 10, 108, 238, 6, CGold, null, out focusEnergyFill);
            GGOUiKit.Btn(card.transform, "CastSkillMain2", "释放选中绝招（R）", 0, 0, 8, 48, 242, 34, CastSelectedSkill, new Color(0.38f, 0.25f, 0.1f, 0.96f), 15, CGold);
            GGOUiKit.Btn(card.transform, "HmInfoBtn", "人机合一 / 同步状态", 0, 0, 8, 8, 242, 32, () => { }, new Color(0.1f, 0.18f, 0.2f, 0.95f), 14, CAccent);
            // 左下角人机合一

            // 右侧：战术 + 阵型 + 战阵 + 对手分析
            var right = GGOUiKit.Fill(gameRoot, "RightPanel", 1322, 12, 56, 12, new Color(0.035f, 0.06f, 0.085f, 0.9f), true);
            SaveDebugLog("GGO_UI_STEP rightpanel");
            GGOUiKit.Txt(right.transform, "RT", "临场战术 · 领队耳机指令", 0, 1, 14, -10, 240, 24, 16, CGold, TextAnchor.UpperLeft, FontStyle.Normal, false);
            tacticSummary = GGOUiKit.Txt(right.transform, "TacSummary", "", 0, 1, 14, -34, 240, 40, 11, GGOUiKit.Dim, TextAnchor.UpperLeft);
            for (int i = 0; i < 8; i++)
            {
                var tid = GGOTactics.CommandOrder[i]; int col = i % 4, row = i / 4; float bx = 10 + col * 63f, by = -78 - row * 36f;
                var b = GGOUiKit.Btn(right.transform, "Tactic_" + tid, $"{i + 1} {GGOTactics.Get(tid).name}", 0, 1, bx, by, 60, 32, () => IssueTactic(tid), CBtn, 11);
                tacticButtons[i] = b; tacticNames[i] = GGOUiKit.LabelOf(b);
            }
            tacticButtons[8] = GGOUiKit.Btn(right.transform, "Tactic_Standard", "0 回均衡", 0, 1, 10, -150, 120, 28, () => IssueTactic(GGOTacticId.Standard), new Color(0.11f, 0.16f, 0.2f, 0.95f), 13);
            int teamTacticSlot = 0;
            if (engine.Teams[0].def != null)
            {
                foreach (var tidName in engine.Teams[0].def.tacticIds)
                {
                    if (!Enum.TryParse<GGOTacticId>(tidName, out var tid)) continue;
                    if (Array.IndexOf(GGOTactics.TeamTacticOrder, tid) < 0 || teamTacticSlot >= 2) continue;
                    var tt = tid; float tx = 134 + teamTacticSlot * 62f;
                    GGOUiKit.Btn(right.transform, "TeamTactic_" + tidName, GGOTactics.Get(tt).name, 0, 1, tx, -150, 60, 28, () => IssueTactic(tt), new Color(0.32f, 0.22f, 0.1f, 0.96f), 10, CGold);
                    teamTacticSlot++;
                }
            }
            // 阵型
            GGOUiKit.Txt(right.transform, "FT", "阵型站位（Z 轮换）", 0, 1, 14, -190, 240, 22, 15, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
            int fi = 0; string myTeamId = engine.Teams[0].def != null ? engine.Teams[0].def.teamId : "chizu"; for (int i = 0; i < db.formations.Count; i++) { var f = db.formations[i]; if (teamId(f) != myTeamId) continue; int idx = fi++; string fid = f.formationId; formationButtons[idx] = GGOUiKit.Btn(right.transform, "Formation_" + fid, f.displayName, 0, 1, 10 + idx * 83f, -216, 79, 30, () => IssueFormation(fid), CBtn, 12); }
            // 战阵状态
            GGOUiKit.Txt(right.transform, "AT", "GGO 战阵 · 站位/配合自动触发", 0, 1, 14, -258, 250, 22, 15, CGold, TextAnchor.UpperLeft, FontStyle.Normal, false);
            arrayStatusText = GGOUiKit.Txt(right.transform, "ArrayStatus", "", 0, 1, 14, -282, 240, 54, 11, new Color(0.75f, 0.85f, 0.8f));
            GGOUiKit.Bar(right.transform, "ArrayEnergy", 0, 1, 14, -340, 240, 6, CGold, null, out arrayEnergyFill);
            // 人机合一
            GGOUiKit.Txt(right.transform, "HMT", "人机合一 · 领队 × 球员", 0, 1, 14, -358, 250, 22, 15, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
            hmText = GGOUiKit.Txt(right.transform, "HMText", "", 0, 1, 14, -382, 240, 96, 10, new Color(0.78f, 0.85f, 0.88f));
            GGOUiKit.Bar(right.transform, "HMSync", 0, 1, 14, -486, 240, 5, CAccent, null, out hmSyncFill);
            // 对手分析
            GGOUiKit.Txt(right.transform, "IT", "对手分析 · 实时", 0, 1, 14, -504, 250, 22, 15, GGOUiKit.Baiyasi, TextAnchor.UpperLeft, FontStyle.Normal, false);
            intelText = GGOUiKit.Txt(right.transform, "Intel", "", 0, 1, 14, -528, 246, 144, 11, new Color(0.76f, 0.83f, 0.88f));
            btnSub = GGOUiKit.Btn(right.transform, "SubBtn", "换人调整", 0, 0, 14, 14, 110, 32, OpenSubOverlay, new Color(0.12f, 0.22f, 0.28f, 0.96f), 13, CAccent);
            btnPracticeReset = GGOUiKit.Btn(right.transform, "PracticeReset", "重置练习", 0, 0, 14, 14, 110, 32, ResetPractice, new Color(0.12f, 0.22f, 0.28f, 0.96f), 13, CAccent);
            btnPracticeEnd = GGOUiKit.Btn(right.transform, "PracticeEnd", "结束训练", 0, 0, 130, 14, 110, 32, EndPractice, new Color(0.42f, 0.25f, 0.1f, 0.96f), 13, CGold);
            btnPracticeReset.gameObject.SetActive(false); btnPracticeEnd.gameObject.SetActive(false);
            btnTakeover = GGOUiKit.Btn(right.transform, "TakeoverBtn", "接管 (E)", 0, 0, 14, 54, 110, 32, ToggleTakeover, new Color(0.12f, 0.22f, 0.28f, 0.96f), 13, CAccent);
            btnPersonal = GGOUiKit.Btn(right.transform, "PersonalBtn", "个人指令", 0, 0, 130, 54, 110, 32, OpenPersonalOverlay, new Color(0.12f, 0.22f, 0.28f, 0.96f), 13, CAccent);
            btnFollow = GGOUiKit.Btn(right.transform, "FollowBtn", "镜头跟随：开", 0, 0, 14, 94, 226, 30, ToggleFollowCamera, new Color(0.1f, 0.18f, 0.2f, 0.95f), 12, CAccent);

            // 底部指令坞
            var bottom = GGOUiKit.Img(gameRoot, "BottomDock", 0.5f, 0f, 0, 12, 920, 222, new Color(0.03f, 0.055f, 0.08f, 0.94f));
            SaveDebugLog("GGO_UI_STEP bottomdock");
            // 顶部摘要：控球/射门
            var strip = GGOUiKit.Img(gameRoot, "MatchStrip", 0.5f, 1f, 0, -56, 920, 30, new Color(0.03f, 0.05f, 0.07f, 0.86f));
            possText = GGOUiKit.Txt(strip.transform, "Poss", "控球 0% · 0%", 0, 0.5f, 14, 0, 180, 24, 13, new Color(0.8f, 0.88f, 0.9f), TextAnchor.MiddleLeft, FontStyle.Normal, false);
            shotsText = GGOUiKit.Txt(strip.transform, "Shots", "射门 0 / 0", 0.5f, 0.5f, 0, 0, 200, 24, 13, CGold, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            leaderText = GGOUiKit.Txt(strip.transform, "LeaderInfo", "", 1, 0.5f, -14, 0, 300, 24, 12, GGOUiKit.Dim, TextAnchor.MiddleRight, FontStyle.Normal, false);
            // 战报流
            GGOUiKit.Txt(bottom.transform, "FeedTitle", "战报流 · 耳机回执", 0, 1, 14, -7, 200, 18, 12, GGOUiKit.Amber, TextAnchor.UpperLeft, FontStyle.Normal, false);
            for (int i = 0; i < 3; i++) feedItems[i] = GGOUiKit.Txt(bottom.transform, "Feed" + i, "", 0, 1, 14, -26 - i * 20, 300, 20, 11, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false);
            // 指挥对象切换
            GGOUiKit.Txt(bottom.transform, "TargetL", "指挥对象", 0, 1, 326, -8, 100, 20, 11, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            btnTeamAll = GGOUiKit.Btn(bottom.transform, "TargetAll", "全队", 0, 1, 326, -28, 64, 30, () => SelectTarget(null), CBtn, 13);
            btnAce = GGOUiKit.Btn(bottom.transform, "TargetAce", "王牌 (T)", 0, 1, 394, -28, 140, 30, () => SelectAce(), new Color(0.38f, 0.23f, 0.09f, 0.96f), 13, CGold);
            btnSkillMain = GGOUiKit.Btn(bottom.transform, "CastSkillMain", "释放绝招 (R)", 0, 1, 326, -62, 140, 30, CastSelectedSkill, new Color(0.36f, 0.23f, 0.08f, 0.96f), 13, CGold);
            GGOUiKit.Btn(bottom.transform, "NextSkill", "换绝招 ▸", 0, 1, 470, -62, 64, 30, () => { selectedSkillIndex++; }, CBtn, 11);
            // V0.7.5：复刻已学会的对手招式（仅对拥有复制术/复刻术且已学会招式的球员显示可点击；一次复刻后恢复不可用）
            btnReuseSkill = GGOUiKit.Btn(bottom.transform, "ReuseLearned", "复刻 (K)", 0, 1, 326, -94, 140, 30, () => TryReuseLearnedSkill(), new Color(0.22f, 0.16f, 0.34f, 0.96f), 12, GGOUiKit.Text);
            // 12 指令按钮（2 行各 6）
            for (int i = 0; i < 12; i++)
            {
                var t = CmdOrder[i]; int col = i % 6, row = i / 6; float bx = 540 + col * 63f, by = -10 - row * 56f;
                bool hot = t == GGOCommandType.Pass || t == GGOCommandType.Shoot || t == GGOCommandType.Tackle;
                var b = GGOUiKit.Btn(bottom.transform, "Cmd_" + t.ToString().ToLowerInvariant(), "", 0, 1, bx, by, 61, 48, () => IssueCommand(t), hot ? new Color(0.24f, 0.19f, 0.12f, 0.96f) : CBtn);
                cmdButtons[i] = b; cmdLabels[i] = GGOUiKit.LabelOf(b);
                GGOUiKit.Txt(b.transform, "Glyph", CmdIcon[i], 0, 0.5f, 4, 0, 18, 22, 14, i >= 6 && i <= 7 ? CGold : CAccent, TextAnchor.MiddleLeft, FontStyle.Normal, false);
                var lab = GGOUiKit.Txt(b.transform, "Name", GMatchEngineCommandName(t), 0.5f, 0.5f, 9, 1, 38, 22, 12, GGOUiKit.Text, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(b.transform, "Key", CmdHotkeys[i], 1, 0, -3, 2, 40, 12, 9, GGOUiKit.Dim, TextAnchor.LowerRight, FontStyle.Normal, false);
            }
            // 提示行
            GGOUiKit.Txt(gameRoot, "HintLine", "W前进 S后退 A左移 D右移 Shift加速 C减速 F传球 G射门 V抢断 B拦截 H回防 J守门 · R释放绝招 · Z阵型 · 1-8战术 · 0均衡 · Esc暂停 · 拖拽鼠标环绕镜头", 0.5f, 0, 0, 238, 920, 16, 10, new Color(0.62f, 0.72f, 0.78f, 0.9f), TextAnchor.MiddleCenter, FontStyle.Normal, false);
            // 顶部提示体制
            var banner = GGOUiKit.Img(gameRoot, "Banner", 0.5f, 1, 0, -62, 760, 46, new Color(0.08f, 0.12f, 0.15f, 0.94f)); banner.gameObject.name = "BannerRoot"; banner.gameObject.SetActive(false);
            GGOUiKit.Txt(banner.transform, "T", "", 0.5f, 0.5f, 0, 0, 730, 40, 20, CGold, TextAnchor.MiddleCenter, FontStyle.Normal, false).name = "BannerText";
            SaveDebugLog("GGO_UI_STEP done");
        }

        static string GMatchEngineCommandName(GGOCommandType t) => GGOMatchEngine.CommandLabel(t);
        GGOPlayerRuntime ggoPlayerAt(List<GGOPlayerRuntime> list, int idx) => idx >= 0 && idx < list.Count ? list[idx] : null;
        string RosterId(int uiIndex) => engine != null && engine.Teams[0].players.Count > uiIndex ? engine.Teams[0].players[uiIndex].Id : null;

        public void SelectTarget(string playerId)
        {
            if (engine == null) return;
            if (playerId != null) { var p = engine.FindPlayer(playerId); if (p == null || p.team != 0) return; }
            if (engine.ControlledPlayerId != null && playerId != null && playerId != engine.ControlledPlayerId)
            {
                var cr = engine.TakeControl(playerId);
                if (!cr.ok) Toast("无法切换接管：" + cr.reason, GGOUiKit.Warn);
            }
            commandTargetId = playerId;
            if (playerId != null) { var sk = engine.Skills.SkillsForPlayer(playerId); if (sk.Count > 0 && selectedSkillIndex >= sk.Count) selectedSkillIndex = 0; }
            view.SelectedPlayerId = playerId;
            RefreshGameUi();
        }

        void CycleTarget()
        {
            if (engine == null) return;
            int cur = -1; for (int i = 0; i < engine.Teams[0].players.Count; i++) if (engine.Teams[0].players[i].Id == commandTargetId) cur = i;
            int next = cur + 1; if (next >= engine.Teams[0].players.Count) next = -1;
            string nid = next < 0 ? null : engine.Teams[0].players[next].Id;
            if (engine.ControlledPlayerId != null && nid != null)
            {
                var r = engine.TakeControl(nid); if (!r.ok) { Toast("无法切换接管：" + r.reason, GGOUiKit.Warn); return; }
                SelectTarget(nid); Toast("实时接管 → " + engine.FindPlayer(nid)?.Name, CAccent); return;
            }
            SelectTarget(nid);
        }

        void ToggleTakeover()
        {
            if (engine == null) return;
            if (engine.ControlledPlayerId != null)
            {
                var r = engine.ReleaseControl("玩家释放控制权");
                Toast(r.understood, CAccent); RefreshGameUi(); return;
            }
            string pid = commandTargetId;
            if (string.IsNullOrEmpty(pid)) pid = engine.RecommendSwitchId();
            if (string.IsNullOrEmpty(pid) && engine.Teams[0].players.Count > 0) pid = engine.Teams[0].players[0].Id;
            if (string.IsNullOrEmpty(pid)) { Toast("当前没有可接管的己方球员", GGOUiKit.Warn); return; }
            var tr = engine.TakeControl(pid);
            if (!tr.ok)
            {
                string fallback = engine.RecommendSwitchId();
                if (!string.IsNullOrEmpty(fallback) && fallback != pid) { pid = fallback; tr = engine.TakeControl(pid); }
            }
            if (!tr.ok) { Toast("无法接管：" + tr.reason, GGOUiKit.Warn); return; }
            SelectTarget(pid); Toast(tr.understood, CGold); RefreshGameUi();
        }

        void SmartSwitch()
        {
            if (engine == null) return;
            string rec = engine.RecommendSwitchId();
            if (string.IsNullOrEmpty(rec)) { Toast("当前没有可切换的己方球员", GGOUiKit.Warn); return; }
            if (engine.ControlledPlayerId != null)
            {
                var r = engine.TakeControl(rec); if (!r.ok) { Toast("无法切换接管：" + r.reason, GGOUiKit.Warn); return; }
                SelectTarget(rec); Toast("智能切换 → 实时接管 " + engine.FindPlayer(rec)?.Name, CAccent);
            }
            else { SelectTarget(rec); Toast("智能推荐 → " + engine.FindPlayer(rec)?.Name + "（按 E 接管）", CAccent); }
        }

        void ToggleFollowCamera()
        {
            if (view == null) return;
            view.FollowControlled = !view.FollowControlled;
            Toast(view.FollowControlled ? "追球转播：跟随接管球员" : "追球转播：跟随足球", CAccent);
        }

        void OpenPersonalOverlay()
        {
            if (engine == null) return;
            if (engine.ControlledPlayerId != null) { Toast("实时接管中，个人指令暂不生效；按 E 释放后恢复 AI 指挥", GGOUiKit.Warn); return; }
            ClosePersonalOverlay();
            personalRoot = GGOUiKit.Fill(gameRoot, "PersonalOverlay", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.78f));
            var panel = GGOUiKit.Img(personalRoot.transform, "Panel", 0.5f, 0.5f, 0, 0, 720, 430, new Color(0.045f, 0.075f, 0.105f, 0.99f));
            GGOUiKit.Txt(panel.transform, "T", "个人指令 · 指定目标球员", 0, 1, 24, -18, 600, 34, 24, CGold, TextAnchor.UpperLeft);
            GGOUiKit.Txt(panel.transform, "S", "个人指令由 AI 执行（CommandControlled），不等同于实时接管；实时接管中请先按 E 释放。", 0, 1, 24, -54, 660, 22, 12, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            GGOCommandType[] types = { GGOCommandType.Advance, GGOCommandType.Recover, GGOCommandType.Support, GGOCommandType.Wide, GGOCommandType.Mark, GGOCommandType.Press, GGOCommandType.Hold };
            for (int i = 0; i < types.Length; i++)
            {
                var t = types[i]; int col = i % 2, row = i / 2;
                GGOUiKit.Btn(panel.transform, "PC" + i, GGOMatchEngine.CommandLabel(t), 0, 1, 24 + col * 340, -92 - row * 54, 320, 44, () => { IssueCommand(t); ClosePersonalOverlay(); }, CBtn, 16, CAccent);
            }
            GGOUiKit.Btn(panel.transform, "PCClose", "关闭", 0.5f, 0, 0, 18, 180, 40, ClosePersonalOverlay, CBtn, 16);
        }
        void ClosePersonalOverlay() { if (personalRoot != null) { Destroy(personalRoot.gameObject); personalRoot = null; } }

        public void IssueCommand(GGOCommandType t)
        {
            if (engine == null) return;
            var r = engine.IssueCommand(0, commandTargetId, t);
            if (!r.ok) { Toast("耳机指令未执行：" + r.reason, GGOUiKit.Warn); SpeakFeedback(); }
            else { Toast($"耳机 → {(commandTargetId == null ? "全队" : engine.FindPlayer(commandTargetId)?.Name)}：{GGOMatchEngine.CommandLabel(t)}", CAccent); if (t == GGOCommandType.Keeper || t == GGOCommandType.Recover) view.AddFlare(new Vector3(0, 0.3f, 0), CAccent, 1.2f, 3f, 0.25f); }
            RefreshGameUi();
        }
        public void IssueTactic(GGOTacticId id)
        {
            if (engine == null) return; var r = engine.IssueTactic(0, id);
            if (!r.ok) Toast("战术未执行：" + r.reason, GGOUiKit.Warn); else Toast($"耳机 → 全队战术：{GGOTactics.Get(id).name}", CGold);
            RefreshGameUi();
        }
        public void IssueFormation(string fid)
        {
            if (engine == null) return; var r = engine.SetFormation(0, fid);
            if (!r.ok) Toast("阵型未变更：" + r.reason, GGOUiKit.Warn); else Toast($"阵型 → {db.Formation(fid).displayName}", CAccent);
            RefreshGameUi();
        }
        void CycleFormation()
        {
            if (engine == null) return; string myTid = engine.Teams[0].def != null ? engine.Teams[0].def.teamId : "chizu"; var chizu = db.formations.FindAll(f => teamId(f) == myTid); int cur = chizu.FindIndex(f => f.formationId == engine.Teams[0].formation.formationId);
            var nxt = chizu[(cur + 1) % chizu.Count]; IssueFormation(nxt.formationId);
        }
        void ToggleAudio()
        {
            audioMuted = !audioMuted; AudioListener.volume = audioMuted ? 0f : GGOAudioMix.Master(audioSettings);
            if (btnAudio != null) GGOUiKit.LabelOf(btnAudio).text = audioMuted ? "♪ 关" : "♪ 开";
        }
        bool voiceOn = true;
        void ToggleVoice() { voiceOn = !voiceOn; if (btnVoice != null) GGOUiKit.LabelOf(btnVoice).text = voiceOn ? "◉ 耳机在线" : "◎ 耳机静默"; }
        void SpeakFeedback() { /* 可扩展语音播报；当前使用战报流 + 音效反馈 */ }

        public void CastSelectedSkill()
        {
            if (engine == null) return;
            string pid = engine.ControlledPlayerId ?? commandTargetId ?? (engine.CarrierId != null && engine.CarrierTeam == 0 ? engine.CarrierId : (engine.Teams[0].players.Find(x => !x.IsKeeper)?.Id ?? engine.Teams[0].players[0].Id));
            var p = engine.FindPlayer(pid); if (p == null || p.team != 0) { Toast("先选中一名己方球员或王牌", GGOUiKit.Warn); return; }
            var sk = engine.Skills.SkillsForPlayer(pid); if (sk.Count == 0) { Toast($"{p.Name} 没有可释放的原作绝招", GGOUiKit.Warn); return; }
            var skill = sk[selectedSkillIndex % sk.Count];
            var r = engine.CastSkill(0, pid, skill.skillId);
            if (!r.ok) { Toast($"无法释放「{skill.skillName}」：{r.reason}", GGOUiKit.Warn); }
            else { Toast($"{p.Name} 释放「{skill.skillName}」", CGold); lastSkillShownAt = Time.time; }
            RefreshGameUi();
        }

        /// <summary>V0.7.5：复刻已学会的对手招式（真实复用，见 GGOSkillSystem.ReuseLearnedSkill；按钮由 RefreshGameUi 按记录/冷却更新可点击态）。</summary>
        public void TryReuseLearnedSkill()
        {
            if (engine == null) return;
            string pid = engine.ControlledPlayerId ?? commandTargetId ?? (engine.CarrierId != null && engine.CarrierTeam == 0 ? engine.CarrierId : (engine.Teams[0].players.Find(x => !x.IsKeeper)?.Id ?? engine.Teams[0].players[0].Id));
            var p = engine.FindPlayer(pid); if (p == null || p.team != 0) { Toast("先选中一名己方球员或王牌", GGOUiKit.Warn); return; }
            var r = engine.Skills.ReuseLearnedSkill(engine, p);
            if (!r.ok) Toast("无法复刻：" + r.reason, GGOUiKit.Warn);
            else { Toast($"{p.Name} 复刻成功：{r.understood}", CGold); lastSkillShownAt = Time.time; }
            RefreshGameUi();
        }

        void Toast(string text, Color c) { toasts.Add((text, c, Time.unscaledTime + 2.6f)); if (toasts.Count > 4) toasts.RemoveAt(0); }

        // ==================== 事件 → 声音/横幅 ====================
        void OnGameEvent(GGOMatchEvent ev)
        {
            if (ev.type == "goal") { bannerText = ev.text; bannerUntil = Time.unscaledTime + 2.2f; lastGoalShownAt = Time.time; PlaySfx("goal", 1f); }
            else if (ev.type == "skillCast" || ev.type == "skillLaunch") PlaySfx("skill", 0.7f);
            else if (ev.type == "save") PlaySfx("save", 0.55f);
            else if (ev.type == "post") PlaySfx("post", 0.55f);
            else if (ev.type == "shot") PlaySfx("shot", 0.45f);
            else if (ev.type == "pass") PlaySfx("pass", 0.3f);
            else if (ev.type == "tackle" || ev.type == "wall") PlaySfx("tackle", 0.35f);
            else if (ev.type == "arrayStart") { bannerText = ev.text; bannerUntil = Time.unscaledTime + 2.0f; PlaySfx("array", 0.55f); }
            else if (ev.type == "halfEnd") { bannerText = "上半场结束 · " + ev.text; bannerUntil = Time.unscaledTime + 2.5f; PlaySfx("whistle", 0.5f); }
            else if (ev.type == "fullTime") { bannerText = ev.text; bannerUntil = Time.unscaledTime + 2.5f; PlaySfx("whistle", 0.55f); }
            else if (ev.type == "skillRejected") PlaySfx("reject", 0.35f);
        }

        readonly Dictionary<string, AudioClip> sfxClips = new Dictionary<string, AudioClip>();
        void PlaySfx(string type, float vol)
        {
            if (audioMuted) return;
            float effective = GGOAudioMix.Sfx(audioSettings, vol);
            if (effective <= 0.0001f) return;
            if (!audioPool.TryAcquire()) return;
            if (!sfxClips.TryGetValue(type, out var clip)) { clip = MakeSfx(type); sfxClips[type] = clip; }
            if (sfxSource == null) { var go = new GameObject("Sfx"); go.transform.SetParent(transform, false); sfxSource = go.AddComponent<AudioSource>(); sfxSource.playOnAwake = false; }
            sfxSource.PlayOneShot(clip, effective);
            StartCoroutine(ReleaseAudioVoice(Mathf.Max(0.05f, clip.length)));
        }

        IEnumerator ReleaseAudioVoice(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            audioPool.Release();
        }

        static AudioClip MakeSfx(string type)
        {
            int sr = 22050; float dur = type == "goal" || type == "array" ? 1.0f : type == "skill" ? 0.55f : 0.28f; int n = Mathf.CeilToInt(sr * dur); float[] data = new float[n]; var rng = new GGORng(type.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sr; float env = Mathf.Exp(-t * (type == "goal" ? 2.2f : 8f)); float v = 0f; float noise = rng.Next() * 2f - 1f;
                switch (type)
                {
                    case "goal": v = (Mathf.Sin(2 * Mathf.PI * 392 * t) + Mathf.Sin(2 * Mathf.PI * 523 * t) + Mathf.Sin(2 * Mathf.PI * 659 * t) + noise * 0.3f) * 0.22f * env; break;
                    case "whistle": v = Mathf.Sin(2 * Mathf.PI * (2480 + 200 * Mathf.Sin(t * 30)) * t) * 0.3f * env; break;
                    case "skill": v = (Mathf.Sign(Mathf.Sin(2 * Mathf.PI * (140 + 900 * t) * t)) * 0.2f + Mathf.Sin(2 * Mathf.PI * 110 * t) * 0.45f) * env; break;
                    case "shot": v = (Mathf.Sin(2 * Mathf.PI * (140 - 90 * t) * t) * 0.7f + noise * 0.25f) * env; break;
                    case "pass": v = (Mathf.Sin(2 * Mathf.PI * (240 - 120 * t) * t) * 0.5f + noise * 0.15f) * env; break;
                    case "save": v = (Mathf.Sin(2 * Mathf.PI * 340 * t) * 0.35f + noise * 0.35f) * env; break;
                    case "post": v = (Mathf.Sin(2 * Mathf.PI * 1420 * t) + Mathf.Sin(2 * Mathf.PI * 2280 * t) * 0.7f + Mathf.Sin(2 * Mathf.PI * 3670 * t) * 0.4f) * 0.2f * Mathf.Exp(-t * 14f); break;
                    case "tackle": v = (noise * 0.5f + Mathf.Sin(2 * Mathf.PI * 110 * t) * 0.4f) * env; break;
                    case "array": v = (Mathf.Sin(2 * Mathf.PI * 523 * t) * 0.3f + Mathf.Sin(2 * Mathf.PI * 784 * t) * 0.25f + Mathf.Sin(2 * Mathf.PI * 1046 * t) * 0.2f + Mathf.Sin(2 * Mathf.PI * (300 + 500 * t) * t) * 0.12f) * env; break;
                    case "reject": v = Mathf.Sin(2 * Mathf.PI * 180 * t) * 0.4f * env; break;
                    default: v = noise * 0.1f * env; break;
                }
                data[i] = Mathf.Clamp(v, -1f, 1f);
            }
            var clip = AudioClip.Create("GGO_" + type, n, 1, sr, false); clip.SetData(data, 0); return clip;
        }

        AudioClip MakeBgm()
        {
            int sr = 22050; float dur = 8f; int n = (int)(sr * dur); float[] data = new float[n]; float[] notes = { 110f, 146.83f, 164.81f, 130.81f, 110f, 146.83f, 174.61f, 164.81f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sr; int beat = (int)(t * 2f) % notes.Length; float local = t * 2f - Mathf.Floor(t * 2f);
                float bass = Mathf.Sin(2 * Mathf.PI * notes[beat] * t) * 0.12f * Mathf.Exp(-local * 2.4f);
                float arp = Mathf.Sin(2 * Mathf.PI * notes[beat] * 2f * t) * 0.045f * Mathf.Exp(-local * 4f);
                float pad = Mathf.Sin(2 * Mathf.PI * 220f * t) * 0.025f + Mathf.Sin(2 * Mathf.PI * 329.63f * t) * 0.018f;
                float fade = Mathf.Clamp01(t / 0.3f) * Mathf.Clamp01((dur - t) / 0.5f);
                data[i] = (bass + arp + pad) * fade;
            }
            var clip = AudioClip.Create("GGO_Bgm", n, 1, sr, false); clip.SetData(data, 0); return clip;
        }

        // ==================== 场上球员姓名牌（屏幕空间，中文可读） ====================
        void BuildNameplates()
        {
            if (gameRoot == null || engine == null) return;
            if (nameplateRoot != null) { Destroy(nameplateRoot.gameObject); nameplateRoot = null; }
            nameplateTexts.Clear();
            nameplateRoot = GGOUiKit.Stretch("Nameplates", gameRoot, 0, 0, 0, 0);
            nameplateRoot.SetAsLastSibling();
            foreach (var p in engine.AllPlayers())
            {
                var t = GGOUiKit.Txt(nameplateRoot, "NP_" + p.Id, "", 0.5f, 0.5f, 0, 0, 170, 22, 14, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, false);
                t.raycastTarget = false;
                t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                t.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                var outline = t.gameObject.AddComponent<Outline>(); outline.effectColor = new Color(0f, 0f, 0f, 0.96f); outline.effectDistance = new Vector2(1.6f, -1.6f);
                var shadow = t.gameObject.AddComponent<Shadow>(); shadow.effectColor = new Color(0f, 0f, 0f, 0.85f); shadow.effectDistance = new Vector2(2f, -2f);
                nameplateTexts[p.Id] = t;
            }
        }

        void UpdateNameplates()
        {
            if (nameplateRoot == null || engine == null || view == null || view.Cam == null || gameRoot == null) return;
            // 用实际激活状态判断覆盖层，避免已销毁/残留引用把姓名牌永久隐藏。
            bool overlayActive = overlayRoot != null && overlayRoot.gameObject != null && overlayRoot.gameObject.activeInHierarchy;
            bool subActive = subRoot != null && subRoot.gameObject != null && subRoot.gameObject.activeInHierarchy;
            bool personalActive = personalRoot != null && personalRoot.gameObject != null && personalRoot.gameObject.activeInHierarchy;
            bool show = engine.Stage == GGOStage.Playing && !paused && !overlayActive && !subActive && !personalActive;
            if (nameplateRoot.gameObject.activeSelf != show) nameplateRoot.gameObject.SetActive(show);
            if (!show) return;
            float labelY = (view.Arena != null ? view.Arena.RobotHeight : 0.30f) + 0.10f;
            var candidates = new List<(GGOPlayerRuntime p, Text t, Vector2 local)>();
            foreach (var p in engine.AllPlayers())
            {
                if (!nameplateTexts.TryGetValue(p.Id, out var t)) continue;
                if (!p.isOnField) { if (t.gameObject.activeSelf) t.gameObject.SetActive(false); continue; }
                Vector3 sp = view.Cam.WorldToScreenPoint(new Vector3(p.pos.x, labelY, p.pos.z));
                if (sp.z <= 0.05f || sp.x < 350f || sp.x > 1250f || sp.y < 95f || sp.y > 640f) { if (t.gameObject.activeSelf) t.gameObject.SetActive(false); continue; }
                Vector2 local;
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(gameRoot, sp, null, out local)) { if (t.gameObject.activeSelf) t.gameObject.SetActive(false); continue; }
                candidates.Add((p, t, local));
            }
            // 按屏幕位置排序并做简单避让：球员扎堆时姓名牌向上错开，避免互相覆盖
            candidates.Sort((a, b) => a.local.x != b.local.x ? a.local.x.CompareTo(b.local.x) : a.local.y.CompareTo(b.local.y));
            var placed = new List<Vector2>();
            foreach (var c in candidates)
            {
                var p = c.p; var t = c.t;
                if (!t.gameObject.activeSelf) t.gameObject.SetActive(true);
                Vector2 pos = c.local + new Vector2(0f, 18f);
                for (int tries = 0; tries < 5; tries++)
                {
                    bool overlap = false;
                    foreach (var q in placed) if (Mathf.Abs(pos.x - q.x) < 104f && Mathf.Abs(pos.y - q.y) < 19f) { overlap = true; break; }
                    if (!overlap) break;
                    pos.y += 19f;
                }
                placed.Add(pos);
                t.rectTransform.anchoredPosition = pos;
                bool ctrl = engine.ControlledPlayerId == p.Id; bool sel = commandTargetId == p.Id;
                t.text = (ctrl ? "▶ " : sel ? "◆ " : "") + $"{p.card.NumberLabel} {p.Name}";
                t.color = ctrl ? new Color(0.35f, 1f, 0.95f) : p.team == 0 ? new Color(1f, 0.88f, 0.5f) : new Color(0.80f, 0.74f, 1f);
                t.fontSize = ctrl ? 16 : 14;
            }
        }

        // ==================== 刷新 UI ====================
        void RefreshGameUi()
        {
            if (engine == null || gameRoot == null || scoreText == null) return;
            try { RefreshGameUiInner(); } catch (Exception e) { Debug.LogError("GGO_REFRESH_UI_FAILED " + e); SaveDebugLog("GGO_REFRESH_UI_FAILED " + e.StackTrace); }
        }
        void RefreshGameUiInner()
        {
            var me = engine.Teams[0]; var opp = engine.Teams[1];
            // V0.7.20：按 gameRoot 引用惰性建立/刷新文本引用缓存（每场比赛 UI 重建后自动失效）
            if (uiTextCacheRoot != gameRoot)
            {
                uiTextCacheRoot = gameRoot;
                uiHomeName = gameRoot.Find("TopBar/Scoreboard/HomeName")?.GetComponent<Text>();
                uiAwayName = gameRoot.Find("TopBar/Scoreboard/AwayName")?.GetComponent<Text>();
                uiLeftTitle = gameRoot.Find("LeftPanel/LT")?.GetComponent<Text>();
                var lbT = gameRoot.Find("TopBar/LeaderBadge"); uiLeaderBadgeText = lbT != null ? lbT.GetComponent<Text>() : null;
                var bnT = gameRoot.Find("BannerRoot"); uiBannerRoot = bnT != null ? bnT.gameObject : null; uiBannerText = bnT != null ? bnT.Find("BannerText")?.GetComponent<Text>() : null;
                uiAceLabel = btnAce != null ? btnAce.GetComponentInChildren<Text>() : null;
                uiTakeoverLabel = btnTakeover != null ? GGOUiKit.LabelOf(btnTakeover) : null;
                uiFollowLabel = btnFollow != null ? GGOUiKit.LabelOf(btnFollow) : null;
                uiTeamAllLabel = btnTeamAll != null ? GGOUiKit.LabelOf(btnTeamAll) : null;
                uiSkillMainLabel = btnSkillMain != null ? GGOUiKit.LabelOf(btnSkillMain) : null;
                uiReuseLabel = btnReuseSkill != null ? GGOUiKit.LabelOf(btnReuseSkill) : null;
                int rn = rosterRows.Count; uiRosterDot = new Text[rn]; uiRosterMeta = new Text[rn];
                for (int i = 0; i < rn; i++) { uiRosterDot[i] = rosterRows[i].transform.Find("RowDot")?.GetComponent<Text>(); uiRosterMeta[i] = rosterRows[i].transform.Find("RowMeta")?.GetComponent<Text>(); }
                // V0.7.23：新比赛 UI 重建时重置脏检查缓存，确保首帧全部文本刷新
                uiLastScoreHome = -1; uiLastScoreAway = -1; uiLastClockKey = -1; uiLastPossHome = -1; uiLastPossAway = -1;
                uiLastShotsHome = -1; uiLastShotsAway = -1; uiLastSotHome = -1; uiLastSotAway = -1;
                uiLastSkillHome = -1; uiLastSkillAway = -1; uiLastComboHome = -1; uiLastHmHome = -1; uiLastSavesHome = -1; uiLastSavesAway = -1;
                uiLastFeedCount = -1;
                uiLastRosterMode = new int[rn]; uiLastRosterHold = new int[rn]; uiLastRosterLabel = new string[rn]; uiLastRosterNumber = new string[rn]; uiLastRosterReason = new string[rn];
                for (int i = 0; i < rn; i++) { uiLastRosterMode[i] = -999; uiLastRosterHold[i] = -1; uiLastRosterLabel[i] = null; uiLastRosterNumber[i] = null; uiLastRosterReason[i] = null; }
                uiLastHomeDef = null; uiLastAwayDef = null; uiLastLeaderName = null; uiLastLeaderStyle = null;
                uiLastSelTargetId = "__INIT__"; uiLastSelSkillId = null; uiLastSelWhy = null; uiLastSelSkillIndex = -1; uiLastSelControlled = false;
                uiLastTacticId = null; uiLastTacticRemain = -1; uiLastArrayId = null; uiLastArrayTenths = -999; uiLastSlowTime = -999f; uiLastSkillMainName = null; uiLastAceId = null;
                uiLastReuseSkillId = null; uiLastReuseReady = false; uiLastReuseHasLearned = false;
                // V0.7.29：缓存按钮背景 Image 与阵型 id（随 gameRoot 重建刷新）
                int tn = tacticButtons.Length; uiTacticBg = new Image[tn]; for (int i = 0; i < tn; i++) uiTacticBg[i] = tacticButtons[i] != null ? GGOUiKit.Bg(tacticButtons[i]) : null;
                int fn = formationButtons.Length; uiFormationBg = new Image[fn]; uiFormationIds = new string[fn]; for (int i = 0; i < fn; i++) { if (formationButtons[i] == null) continue; uiFormationBg[i] = GGOUiKit.Bg(formationButtons[i]); uiFormationIds[i] = formationButtons[i].name.Replace("Formation_", ""); }
                int cn = camButtons.Length; uiCamBg = new Image[cn]; for (int i = 0; i < cn; i++) uiCamBg[i] = camButtons[i] != null ? GGOUiKit.Bg(camButtons[i]) : null;
                uiTakeoverBg = btnTakeover != null ? GGOUiKit.Bg(btnTakeover) : null; uiTeamAllBg = btnTeamAll != null ? GGOUiKit.Bg(btnTeamAll) : null; uiReuseBg = btnReuseSkill != null ? GGOUiKit.Bg(btnReuseSkill) : null;
            }
            if (uiLastHomeDef != me.def) { uiLastHomeDef = me.def; if (uiHomeName != null) uiHomeName.text = me.def != null ? (string.IsNullOrEmpty(me.def.shortName) ? me.def.displayName : me.def.shortName) : "主队"; if (uiLeftTitle != null) uiLeftTitle.text = (me.def != null ? me.def.displayName : "我方") + " · 场上球员"; }
            if (uiLastAwayDef != opp.def) { uiLastAwayDef = opp.def; if (uiAwayName != null) uiAwayName.text = opp.def != null ? (string.IsNullOrEmpty(opp.def.shortName) ? opp.def.displayName : opp.def.shortName) : "客队"; }
            if (me.score != uiLastScoreHome || opp.score != uiLastScoreAway) { scoreText.text = $"{me.score} : {opp.score}"; uiLastScoreHome = me.score; uiLastScoreAway = opp.score; }
            bool practice = engine.Config.mode == GGOMatchMode.Practice;
            halfText.text = practice ? "自由练习" : (engine.Stage == GGOStage.HalfTime ? "中场休息" : engine.Stage == GGOStage.FullTime ? "全场结束" : engine.Half == 1 ? "上半场" : "下半场");
            float rem = engine.Stage == GGOStage.Playing ? engine.HalfRemainingMs / 1000f : 0f;
            int clockKey = (int)engine.Stage * 100000 + engine.Half * 10000 + (practice ? Mathf.RoundToInt(engine.TotalClockMs / 1000f) : (engine.Stage == GGOStage.Playing ? Mathf.FloorToInt(rem) : 0));
            if (clockKey != uiLastClockKey) { clockText.text = practice ? $"{engine.TotalClockMs / 1000f:0}s" : (engine.Stage == GGOStage.Playing ? $"{Mathf.FloorToInt(rem / 60f):00}:{Mathf.FloorToInt(rem % 60f):00}" : (engine.Stage == GGOStage.HalfTime ? "HT" : "FT")); uiLastClockKey = clockKey; }
            GGOUiKit.SetBar(timeBar, practice ? 1f : (engine.Stage == GGOStage.Playing ? rem / engine.Config.halfSeconds : 0f));
            float totalPoss = Mathf.Max(0.001f, me.possessionMs + opp.possessionMs);
            int possHome = Mathf.FloorToInt(me.possessionMs / Mathf.Max(1f, engine.TotalClockMs) * 100f + 0.5f), possAway = Mathf.FloorToInt(opp.possessionMs / Mathf.Max(1f, engine.TotalClockMs) * 100f + 0.5f);
            if (possHome != uiLastPossHome || possAway != uiLastPossAway) { possText.text = $"控球 {possHome}% · {possAway}%"; uiLastPossHome = possHome; uiLastPossAway = possAway; }
            if (me.shots != uiLastShotsHome || opp.shots != uiLastShotsAway || me.shotsOnTarget != uiLastSotHome || opp.shotsOnTarget != uiLastSotAway) { shotsText.text = $"射门 {me.shots} / {opp.shots}  射正 {me.shotsOnTarget} / {opp.shotsOnTarget}"; uiLastShotsHome = me.shots; uiLastShotsAway = opp.shots; uiLastSotHome = me.shotsOnTarget; uiLastSotAway = opp.shotsOnTarget; }
            if (uiLeaderBadgeText != null && (uiLastLeaderName != engine.ActiveLeader.displayName || uiLastLeaderStyle != engine.ActiveLeader.style)) { uiLastLeaderName = engine.ActiveLeader.displayName; uiLastLeaderStyle = engine.ActiveLeader.style; uiLeaderBadgeText.text = $"◉ 耳机：{engine.ActiveLeader.displayName} · {engine.ActiveLeader.style}"; }
            if (me.skillUses != uiLastSkillHome || opp.skillUses != uiLastSkillAway || me.comboUses != uiLastComboHome || me.humanMachineUses != uiLastHmHome || me.saves != uiLastSavesHome || opp.saves != uiLastSavesAway) { leaderText.text = $"绝招 {me.skillUses}/{opp.skillUses} · 组合 {me.comboUses} · 人机合一 {me.humanMachineUses} · 扑救 {me.saves}/{opp.saves}"; uiLastSkillHome = me.skillUses; uiLastSkillAway = opp.skillUses; uiLastComboHome = me.comboUses; uiLastHmHome = me.humanMachineUses; uiLastSavesHome = me.saves; uiLastSavesAway = opp.saves; }
            // 名单
            for (int i = 0; i < 5 && i < me.players.Count; i++)
            {
                var p = me.players[i]; bool selected = commandTargetId == p.Id; bool holding = engine.CarrierId == p.Id;
                rosterRows[i].color = selected ? new Color(0.22f, 0.27f, 0.24f, 0.98f) : new Color(0.065f, 0.1f, 0.13f, 0.94f);
                var dot = uiRosterDot != null && i < uiRosterDot.Length ? uiRosterDot[i] : null; if (dot != null) { if (uiLastRosterNumber == null || i >= uiLastRosterNumber.Length || uiLastRosterNumber[i] != p.card.NumberLabel) { uiLastRosterNumber[i] = p.card.NumberLabel; dot.text = $"#{p.card.NumberLabel}"; } dot.color = view.GetAccent(p.Id); }
                int holdKey = holding ? 1 : 0; int modeKey = (int)p.mode;
                if (uiLastRosterMode == null || i >= uiLastRosterMode.Length || uiLastRosterMode[i] != modeKey || uiLastRosterHold[i] != holdKey || uiLastRosterLabel[i] != p.slot.label)
                {
                    rosterStatus[i].text = $"{p.slot.label}  <color=#{ColorUtility.ToHtmlStringRGB(holding ? GGOUiKit.Good : GGOUiKit.Dim)}>{(holding ? "● 持球" : ModeName(p.mode))}</color>";
                    uiLastRosterMode[i] = modeKey; uiLastRosterHold[i] = holdKey; uiLastRosterLabel[i] = p.slot.label;
                }
                rosterHoldDots[i].color = holding ? GGOUiKit.Good : new Color(0.1f, 0.16f, 0.18f, 0.8f);
                var meta = uiRosterMeta != null && i < uiRosterMeta.Length ? uiRosterMeta[i] : null; if (meta != null && (uiLastRosterReason == null || i >= uiLastRosterReason.Length || uiLastRosterReason[i] != p.reason)) { uiLastRosterReason[i] = p.reason; meta.text = p.reason; }
                GGOUiKit.SetBar(rosterBars[i * 2], p.energy / 100f); GGOUiKit.SetBar(rosterBars[i * 2 + 1], p.stamina / 100f);
                // 名字放在状态行前
                var row = rosterRows[i]; PlaceRowName(row, p);
            }
            // 选中详情
            var target = commandTargetId != null ? engine.FindPlayer(commandTargetId) : null;
            if (target != null && target.team == 0)
            {
                var skills = engine.Skills.SkillsForPlayer(target.Id); if (skills.Count == 0) skills = engine.Skills.SkillsForPlayer(target.Id, true);
                var skill = skills.Count > 0 ? skills[selectedSkillIndex % skills.Count] : null;
                bool controlledTarget = engine.ControlledPlayerId == target.Id;
                string why = skill != null ? engine.GetSkillEligibility(target.Id, skill.skillId) : "该球员没有配置绝招";
                string skillId = skill != null ? skill.skillId : "";
                if (uiLastSelTargetId != target.Id || uiLastSelSkillIndex != selectedSkillIndex || uiLastSelControlled != controlledTarget || uiLastSelSkillId != skillId || uiLastSelWhy != (why ?? ""))
                {
                    uiLastSelTargetId = target.Id; uiLastSelSkillIndex = selectedSkillIndex; uiLastSelControlled = controlledTarget; uiLastSelSkillId = skillId; uiLastSelWhy = why ?? "";
                    selectedText.text = $"{(controlledTarget ? "● 实时接管" : "○ AI/教练")} #{target.card.NumberLabel} {target.Name} · {target.card.position}";
                    skillCardTitle.text = skill != null ? $"绝招 [{(selectedSkillIndex % skills.Count) + 1}/{skills.Count}]：{skill.skillName} · {SkillTypeName(skill.skillType)}" : "无可释放绝招";
                    var sb = new StringBuilder(); if (skill != null)
                    {
                        sb.Append(skill.description).Append("\n");
                        if (skill.skillType == GGOSkillType.Combo) sb.Append($"<color=#FFBE6B>组合校验：</color>需要 {NamesOf(skill.comboParticipants)} 同时在场且靠近\n");
                        if (skill.skillType == GGOSkillType.HumanMachine) sb.Append($"<color=#FFBE6B>人机合一：</color>{LeaderName(skill.requiredLeaderId)} · 同步率 ≥ {skill.syncCost:0}{(skill.comebackOnly ? " · 落后/关键阶段" : "")}\n");
                        sb.Append($"<color=#FFBE6B>状态：</color>{(why == null ? "✓ 条件满足，可释放" : "✗ " + why)}\n");
                        sb.Append($"能量消耗 {skill.energyCost:0} · 冷却 {skill.cooldown:0}s · {skill.sourceStatus}");
                    }
                    skillCardBody.text = sb.ToString();
                }
                GGOUiKit.SetBar(focusEnergyFill, target.energy / 100f);
            }
            else { if (uiLastSelTargetId != "__ALL__") { uiLastSelTargetId = "__ALL__"; selectedText.text = "全队指挥模式"; skillCardTitle.text = "选中王牌释放专属绝招"; skillCardBody.text = "当前指挥对象：全队。\n点击左侧球员/场上机器人，或按 T 选潜龙；R 释放绝招。\n全队状态下指令会下发给每名球员，由各自 AI 按场上角色理解执行。"; } GGOUiKit.SetBar(focusEnergyFill, 0f); }
            // 战术面板
            var tactic = GGOTactics.Get(me.tacticId);
            float tacRemain = float.IsFinite(me.tacticUntil) ? Mathf.Max(0f, (me.tacticUntil - engine.TotalClockMs) / 1000f) : 0f;
            int tacKey = tacRemain > 0f ? Mathf.Max(1, Mathf.FloorToInt(tacRemain + 0.5f)) : 0;
            if (uiLastTacticId != tactic.id || uiLastTacticRemain != tacKey) { uiLastTacticId = tactic.id; uiLastTacticRemain = tacKey; tacticSummary.text = $"当前：<color=#FFBE6B>{tactic.name}</color>{(tacRemain > 0f ? $"（剩 {tacRemain:0}s）" : "")}\n{tactic.summary}"; }
            for (int i = 0; i < 8; i++) { bool act = me.tacticId == GGOTactics.CommandOrder[i]; if (uiTacticBg != null && uiTacticBg[i] != null) uiTacticBg[i].color = act ? new Color(0.36f, 0.25f, 0.12f, 0.98f) : CBtn; tacticNames[i].color = act ? CGold : GGOUiKit.Text; }
            if (uiTacticBg != null && uiTacticBg[8] != null) uiTacticBg[8].color = me.tacticId == GGOTacticId.Standard ? new Color(0.2f, 0.3f, 0.34f, 0.96f) : new Color(0.11f, 0.16f, 0.2f, 0.95f);
            for (int i = 0; i < formationButtons.Length; i++) { if (formationButtons[i] == null) continue; var f = db.Formation(uiFormationIds != null && i < uiFormationIds.Length ? uiFormationIds[i] : formationButtons[i].name.Replace("Formation_", "")); bool act = me.formation != null && f != null && me.formation.formationId == f.formationId; if (uiFormationBg != null && uiFormationBg[i] != null) uiFormationBg[i].color = act ? CBtnHot : CBtn; }
            // 战阵状态
            var arr = me.activeArray;
            int arrTenths = arr != null ? Mathf.FloorToInt(Mathf.Max(0f, (me.activeArrayUntil - engine.TotalClockMs) / 1000f) * 10f + 0.5f) : -1;
            if (uiLastArrayId != (arr != null ? arr.arrayId : "") || uiLastArrayTenths != arrTenths) { uiLastArrayId = arr != null ? arr.arrayId : ""; uiLastArrayTenths = arrTenths; arrayStatusText.text = arr != null ? $"<color=#7FF0B4>● 已触发：{arr.displayName}</color>（剩 {Mathf.Max(0f, (me.activeArrayUntil - engine.TotalClockMs) / 1000f):0.0}s）\n{arr.actionPattern}：{arr.effectDescription}" : "○ 未触发：移动球员形成站位/配合（如潜龙+流星+核能压入对方半场成三角）。"; }
            GGOUiKit.SetBar(arrayEnergyFill, me.arrayEnergy / 100f);
            // 人机合一 / 对手分析（V0.7.24：节流到约 0.45s 重建一次，降低每 90ms 的 StringBuilder 与字符串分配）
            if (Time.unscaledTime - uiLastSlowTime > 0.45f)
            {
                uiLastSlowTime = Time.unscaledTime;
                var hs = uiHmBuilder; hs.Clear(); hs.Append($"压力 {engine.HumanMachine.Pressure:0} · 斗志 {engine.HumanMachine.Morale:0} · 第 {engine.Half} 半场\n");
                float firstSync = 0f; bool first = true;
                bool leaderCompatInTeam = engine.ActiveLeader.compatiblePlayerIds.Exists(pid => me.players.Exists(p => p.Id == pid));
                if (!leaderCompatInTeam) hs.Append("该队领队/人机合一资料待核实（暂用现有领队，无已核实人机合一绝招）\n");
                else foreach (var pid in engine.ActiveLeader.compatiblePlayerIds) { float sv = engine.HumanMachine.GetSync(pid); if (first) { firstSync = sv; first = false; } var c = db.Card(pid); hs.Append($"{c?.displayName} 同步 {sv:0}"); foreach (var sid in engine.ActiveLeader.humanMachineSkillIds) { var sk = db.Skill(sid); if (sk != null && (sk.ownerPlayerIds.Contains(pid) || sk.comboParticipants.Contains(pid))) hs.Append($"「{sk.skillName}」"); } hs.Append("\n"); }
                if (leaderCompatInTeam && engine.ActiveLeader.humanMachineSkillIds.Count == 0) hs.Append(engine.HumanMachine.ConfidenceMechanic ? "领队信心机制（无独立人机合一绝招）\n" : $"{engine.ActiveLeader.displayName} 未配置人机合一绝招（资料未列出，不擅自新增）\n");
                if (engine.HumanMachine.ConfidenceMechanic) hs.Append($"<color=#7FD8FF>杨聪信心 {engine.HumanMachine.Confidence:0}/100</color>（影响战盾判断/神盾成功率）\n");
                hmText.text = hs.ToString(); GGOUiKit.SetBar(hmSyncFill, engine.HumanMachine.ConfidenceMechanic ? engine.HumanMachine.ConfidenceRatio : firstSync / 100f);
                // 对手分析
                var os = uiIntelBuilder; os.Clear(); var oppTactic = GGOTactics.Get(opp.tacticId);
                os.Append($"对方战术：{oppTactic.name}\n阵型：{opp.formation.displayName}（{opp.formation.shape}）\n");
                var threat = uiThreatBuilder; threat.Clear(); foreach (var p in opp.players) if (!p.IsKeeper) threat.Append($"{p.Name} "); os.Append($"威胁点：{threat}\n");
                os.Append($"对方绝招：{opp.skillUses} · 扑救：{opp.saves} · 抢断：{opp.tacklesWon}/{opp.tackles}\n");
                os.Append($"传球：{me.passesCompleted}/{me.passes} vs {opp.passesCompleted}/{opp.passes}\n抢断：{me.tacklesWon}/{me.tackles} vs {opp.tacklesWon}/{opp.tackles}\n拦截：{me.interceptions} vs {opp.interceptions}\n");
                os.Append($"控球时间：{me.possessionMs / 1000f:0.0}s vs {opp.possessionMs / 1000f:0.0}s\n");
                intelText.text = os.ToString();
            }
            if (btnSub != null) btnSub.gameObject.SetActive(!practice);
            if (btnPracticeReset != null) btnPracticeReset.gameObject.SetActive(practice);
            if (btnPracticeEnd != null) btnPracticeEnd.gameObject.SetActive(practice);
            bool controlledNow = engine.ControlledPlayerId != null;
            if (selSubText != null) selSubText.text = controlledNow ? "实时接管 · WASD按镜头方向移动 Shift加速 F传 G射 V抢 B拦 空格盘带 R绝招 E释放" : "按 E 自动接管持球者/最近球员；点选后 E 接管；Tab 智能切换 / Q 手动切换";
            if (btnTakeover != null) { if (uiTakeoverLabel != null) uiTakeoverLabel.text = controlledNow ? "释放 (E)" : "接管 (E)"; if (uiTakeoverBg != null) uiTakeoverBg.color = controlledNow ? new Color(0.42f, 0.25f, 0.1f, 0.96f) : new Color(0.12f, 0.22f, 0.28f, 0.96f); }
            if (btnFollow != null && uiFollowLabel != null) uiFollowLabel.text = view != null && view.FollowControlled ? "镜头跟随：开" : "镜头跟随：关";
            // 战报流（V0.7.23：仅当 Feed 条数变化时重建 3 行文本）
            if (engine.Feed.Count != uiLastFeedCount)
            {
                for (int i = 0; i < 3; i++)
                {
                    int fi = engine.Feed.Count - 1 - i; if (fi < 0) { feedItems[i].text = ""; continue; }
                    var item = engine.Feed[fi]; Color fc = item.tone == "good" ? GGOUiKit.Good : item.tone == "warn" ? GGOUiKit.Warn : new Color(0.82f, 0.88f, 0.9f);
                    feedItems[i].text = $"<color=#{ColorUtility.ToHtmlStringRGB(fc)}>▸</color> {item.text}"; feedItems[i].color = i == 0 ? Color.white : GGOUiKit.A( GGOUiKit.Dim, i == 1 ? 0.9f : 0.6f);
                }
                uiLastFeedCount = engine.Feed.Count;
            }
            // 底部高亮
            var targetIsAll = commandTargetId == null;
            if (uiTeamAllLabel != null) uiTeamAllLabel.color = targetIsAll ? CGold : GGOUiKit.Text; if (uiTeamAllBg != null) uiTeamAllBg.color = targetIsAll ? new Color(0.24f, 0.31f, 0.34f, 0.96f) : CBtn;
            var aceP = me.players.Find(p => p.Id == "chizu_myth") ?? me.players.Find(p => !p.IsKeeper) ?? (me.players.Count > 0 ? me.players[0] : null);
            if (aceP != null && uiAceLabel != null && uiLastAceId != aceP.Id) { uiLastAceId = aceP.Id; uiAceLabel.text = $"王牌 #{aceP.card.NumberLabel} {aceP.Name} (T)"; }
            var selSkillName = target != null && target.team == 0 ? SkillShortName(target, selectedSkillIndex) : "绝招"; if (uiSkillMainLabel != null && uiLastSkillMainName != selSkillName) { uiLastSkillMainName = selSkillName; uiSkillMainLabel.text = $"释放：{selSkillName} (R)"; }
            if (btnReuseSkill != null)
            {
                // V0.7.5：复刻按钮状态——已学会且未过期/未冷却/已持球/能量足 → 显示“复刻：技能名”；学会但暂不可用给出原因；未学会隐藏/禁用
                // V0.7.25：仅当已学技能/就绪状态变化时才重建标签字符串
                bool reuseReady = false, hasLearned = false; string learnedId = null;
                if (me != null) foreach (var rp in me.players) { if (!string.IsNullOrEmpty(rp.learnedSkillId) && rp.isOnField) { hasLearned = true; learnedId = rp.learnedSkillId; reuseReady = (engine.Skills.CheckReuseEligibility(engine, rp) ?? "") == ""; break; } }
                if (uiLastReuseHasLearned != hasLearned || uiLastReuseReady != reuseReady || uiLastReuseSkillId != learnedId)
                {
                    uiLastReuseHasLearned = hasLearned; uiLastReuseReady = reuseReady; uiLastReuseSkillId = learnedId;
                    string reuseLabel = "复刻 (K)";
                    if (hasLearned) { var lsk = db.Skill(learnedId); reuseLabel = $"复刻:{lsk?.skillName ?? learnedId}"; }
                    if (uiReuseLabel != null) uiReuseLabel.text = hasLearned ? (reuseReady ? reuseLabel + " (K)" : "未就绪") : "复刻 (K)";
                }
                if (btnReuseSkill != null) { btnReuseSkill.interactable = reuseReady; if (uiReuseBg != null) uiReuseBg.color = reuseReady ? new Color(0.38f, 0.25f, 0.58f, 0.98f) : new Color(0.1f, 0.12f, 0.17f, 0.9f); if (uiReuseLabel != null) uiReuseLabel.color = reuseReady ? Color.white : GGOUiKit.Dim; }
            }
            for (int i = 0; i < camButtons.Length; i++) { if (uiCamBg != null && uiCamBg[i] != null) uiCamBg[i].color = view.CameraMode == i ? CBtnHot : CBtn; }
            // 横幅 / 提示
            var banner = uiBannerRoot; if (banner != null)
            {
                string txt = null; Color tc = CGold;
                if (Time.unscaledTime < bannerUntil && !string.IsNullOrEmpty(bannerText)) { txt = bannerText; }
                if (toasts.Count > 0) { while (toasts.Count > 0 && toasts[0].until < Time.unscaledTime) toasts.RemoveAt(0); if (toasts.Count > 0) { txt = "◉ " + toasts[toasts.Count - 1].label; tc = toasts[toasts.Count - 1].c; } }
                banner.SetActive(txt != null); if (txt != null && uiBannerText != null) { uiBannerText.text = txt; uiBannerText.color = tc; }
            }
            // 覆盖层状态机
            if (paused) ShowPauseOverlay();
            else if (engine.Stage == GGOStage.HalfTime && overlayRoot == null) ShowHalfTimeOverlay();
            else if (engine.Stage == GGOStage.FullTime && !reportShown) { if (!ScriptedDemoActive || uiFlowDemo || championsDemo) { RecordActiveProfileResult(); RecordActiveEventResult(); RecordActiveStoryResult(); RecordActiveTeamArchive(); } SaveGrowth(); ShowReportOverlay(); }
        }

        /// <summary>脚本化演示模式（非正常游玩）：不把演示比赛写入玩家档案/赛事/剧情/球队档案，避免污染用户存档。</summary>
        bool ScriptedDemoActive => demoMode || headlessSmoke || featureDemo || controlDemo || teamDemo || nameDemo || e2eDemo || perfDemo || cameraDemo || longPerfDemo || longPerfDemo90 || curveDropDemo || comboDemo || learnedsDemo || comboDropDemo || championsDemo || !string.IsNullOrEmpty(e2eRestartPhase);
        /// <summary>V0.7.2：真实比赛终场把结果写入玩家档案（场次/胜平负/进球/失球/时长），并刷新比赛类任务与保存 slot1。</summary>
        void RecordActiveProfileResult()
        {
            if (engine == null || engine.Summary == null) return;
            try
            {
                string err; if (!GGOSaveSystem.Load("slot1", out var data, out err) || data == null) return;
                GGOSaveSystem.RecordMatch(data, engine.Summary, 0);
                GGOStorySystem.RefreshQuests(data);
                GGOSaveSystem.Save("slot1", data, out err);
            }
            catch (Exception e) { Debug.LogWarning("GGO_PROFILE_RECORD_FAILED " + e.Message); }
        }

        void RecordActiveEventResult()
        {
            if (engine == null || engine.Summary == null) return;
            try
            {
                string err; if (!GGOSaveSystem.Load("slot1", out var data, out err) || data == null) return;
                if (GGOEventSystem.RecordMatchResult(data, engine.Summary, engine.Teams[0].def.teamId, engine.Teams[1].def.teamId))
                {
                    GGOSaveSystem.Save("slot1", data, out err);
                    Toast("赛事结果已回写：" + data.activeEvent.stage + (string.IsNullOrEmpty(data.activeEvent.championTeamId) ? "" : " · 冠军 " + data.activeEvent.championTeamId), CAccent);
                }
            }
            catch (Exception e) { Debug.LogWarning("GGO_EVENT_RECORD_FAILED " + e.Message); }
        }

        void RecordActiveStoryResult()
        {
            if (engine == null || engine.Summary == null) return;
            try
            {
                string err; if (!GGOSaveSystem.Load("slot1", out var data, out err) || data == null) return;
                var node = GGOStorySystem.CurrentNode(data); if (node == null || string.IsNullOrEmpty(node.matchOpponentTeamId)) return;
                if (engine.Teams[0].def.teamId != "chizu" || engine.Teams[1].def.teamId != node.matchOpponentTeamId) return;
                bool won = engine.Summary.score[0] > engine.Summary.score[1];
                if (GGOStorySystem.CompleteMatchNode(data, node.matchOpponentTeamId, won))
                {
                    GGOStorySystem.RefreshQuests(data); GGOSaveSystem.Save("slot1", data, out err);
                    Toast("剧情推进：" + (GGOStorySystem.CurrentNode(data)?.title ?? "原创支线完成"), GGOUiKit.Good);
                }
                else if (!won) Toast("剧情比赛未获胜，可重试本节点", GGOUiKit.Warn);
            }
            catch (Exception e) { Debug.LogWarning("GGO_STORY_RECORD_FAILED " + e.Message); }
        }

        void RecordActiveTeamArchive()
        {
            if (engine == null || engine.Summary == null) return;
            try
            {
                string err; if (!GGOSaveSystem.Load("slot1", out var data, out err) || data == null) return;
                string me = engine.Teams[0].def.teamId, opp = engine.Teams[1].def.teamId;
                int gf = engine.Summary.score[0], ga = engine.Summary.score[1];
                GGOCollectionSystem.RecordTeamMatch(data, me, gf, ga, $"vs {opp} {gf}:{ga}");
                GGOCollectionSystem.RecordTeamMatch(data, opp, ga, gf, $"vs {me} {ga}:{gf}");
                if (data.activeEvent != null && data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == me) GGOCollectionSystem.AddTrophy(data, me, "新星杯");
                GGOSaveSystem.Save("slot1", data, out err);
            }
            catch (Exception e) { Debug.LogWarning("GGO_TEAM_ARCHIVE_RECORD_FAILED " + e.Message); }
        }

        string NamesOf(List<string> ids) { var l = new List<string>(); foreach (var id in ids) { var c = db.Card(id); l.Add(c != null ? c.displayName : id); } return string.Join("、", l); }
        int IndexInTeam(List<GGOPlayerRuntime> list, GGOPlayerRuntime p) { for (int i = 0; i < list.Count; i++) if (list[i] == p) return i; return 0; }
        string SkillShortName(GGOPlayerRuntime p, int index) { var sk = engine.Skills.SkillsForPlayer(p.Id); if (sk.Count == 0) return "无"; return sk[index % sk.Count].skillName; }

        readonly Dictionary<string, Text> rowNames = new Dictionary<string, Text>();
        readonly Dictionary<string, RectTransform> rowStatusRects = new Dictionary<string, RectTransform>(); // V0.7.25：缓存 RowStatus RectTransform，避免每次刷新 Find/GetComponent
        void PlaceRowName(Image row, GGOPlayerRuntime p)
        {
            if (!rowNames.TryGetValue(row.name, out var t))
            {
                t = GGOUiKit.Txt(row.transform, "RowName", "", 0, 1, 44, 5, 190, 20, 14, GGOUiKit.Text, TextAnchor.UpperLeft, FontStyle.Normal, false); rowNames[row.name] = t;
            }
            if (t.text != p.Name) t.text = p.Name;
            if (!rowStatusRects.TryGetValue(row.name, out var st))
            {
                var stT = row.transform.Find("RowStatus"); st = stT != null ? stT.GetComponent<RectTransform>() : null; rowStatusRects[row.name] = st;
                if (st != null) { st.anchoredPosition = new Vector2(44, -12); st.sizeDelta = new Vector2(190, 16); }
            }
        }

        static string ModeName(GGOBrainMode m)
        {
            switch (m)
            {
                case GGOBrainMode.Kickoff: return "等待开球"; case GGOBrainMode.Chase: return "追球"; case GGOBrainMode.Support: return "接应跑位"; case GGOBrainMode.Carry: return "带球推进";
                case GGOBrainMode.Pass: return "传球"; case GGOBrainMode.Shoot: return "射门"; case GGOBrainMode.Tackle: return "上抢"; case GGOBrainMode.Intercept: return "预判拦截";
                case GGOBrainMode.Cover: return "防守落位"; case GGOBrainMode.Keeper: return "守门"; case GGOBrainMode.Skill: return "释放绝招"; case GGOBrainMode.Stunned: return "硬直";
            }
            return m.ToString();
        }
        static string SkillTypeName(GGOSkillType t)
        {
            switch (t) { case GGOSkillType.Shot: return "射门"; case GGOSkillType.Pass: return "传球"; case GGOSkillType.Dribble: return "盘带"; case GGOSkillType.Defense: return "防守"; case GGOSkillType.Keeper: return "守门"; case GGOSkillType.HumanMachine: return "人机合一"; case GGOSkillType.Combo: return "组合"; }
            return t.ToString();
        }

        // ==================== 覆盖层：暂停 / 中场 / 终场报告 ====================
        void ClearOverlay() { if (overlayRoot != null) { Destroy(overlayRoot.gameObject); overlayRoot = null; } if (reportRoot != null) { Destroy(reportRoot.gameObject); reportRoot = null; } }

        void CloseSubOverlay() { if (subRoot != null) { Destroy(subRoot.gameObject); subRoot = null; } }
        void OpenSubOverlay()
        {
            if (engine == null || engine.Stage != GGOStage.Playing || engine.PauseReason != null) { Toast("死球/停表期间不可换人", GGOUiKit.Warn); return; }
            subOutId = null; subInId = null; BuildSubOverlay();
        }
        void BuildSubOverlay()
        {
            CloseSubOverlay();
            subRoot = GGOUiKit.Fill(gameRoot, "SubOverlay", 0, 0, 0, 0, new Color(0.01f, 0.02f, 0.03f, 0.78f));
            var panel = GGOUiKit.Img(subRoot.transform, "Panel", 0.5f, 0.5f, 0, 0, 760, 520, new Color(0.045f, 0.075f, 0.105f, 0.99f));
            GGOUiKit.Txt(panel.transform, "T", "战中换人 · " + (engine.Teams[0].def != null ? engine.Teams[0].def.displayName : "我方"), 0, 1, 26, -18, 500, 36, 26, CGold, TextAnchor.UpperLeft);
            GGOUiKit.Txt(panel.transform, "Sub", "先点选换下球员，再点选替补席球员；门将只能与门将互换，换人后保持阵型槽位。", 0, 1, 26, -54, 700, 22, 12, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            GGOUiKit.Txt(panel.transform, "L1", "场上球员（换下）", 0, 1, 26, -88, 300, 22, 15, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
            for (int i = 0; i < engine.Teams[0].players.Count; i++)
            {
                var p = engine.Teams[0].players[i]; bool sel = subOutId == p.Id;
                GGOUiKit.Btn(panel.transform, "SubOut" + i, $"#{p.card.NumberLabel} {p.Name} · {p.slot.label} · 能量 {p.energy:0}", 0, 1, 26, -116 - i * 46, 340, 40, () => { subOutId = p.Id; BuildSubOverlay(); }, sel ? new Color(0.36f, 0.25f, 0.12f, 0.98f) : CBtn, 14, sel ? CGold : GGOUiKit.Text);
            }
            GGOUiKit.Txt(panel.transform, "L2", "替补席（换上）", 0, 1, 396, -88, 300, 22, 15, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
            for (int i = 0; i < engine.Teams[0].bench.Count; i++)
            {
                var c = engine.Teams[0].bench[i]; bool sel = subInId == c.playerId;
                GGOUiKit.Btn(panel.transform, "SubIn" + i, $"#{c.NumberLabel} {c.displayName} · {c.position} · {c.playerType}", 0, 1, 396, -116 - i * 46, 330, 40, () => { subInId = c.playerId; BuildSubOverlay(); }, sel ? new Color(0.36f, 0.25f, 0.12f, 0.98f) : CBtn, 14, sel ? CGold : GGOUiKit.Text);
            }
            if (engine.Teams[0].bench.Count == 0) GGOUiKit.Txt(panel.transform, "NoBench", "替补席已无可用球员", 0, 1, 396, -120, 300, 24, 14, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            GGOUiKit.Txt(panel.transform, "Sel", $"换下：{(subOutId != null ? engine.FindPlayer(subOutId)?.Name : "未选择")}    换上：{(subInId != null ? db.Card(subInId)?.displayName : "未选择")}", 0, 0, 26, 74, 500, 24, 14, GGOUiKit.Amber, TextAnchor.UpperLeft, FontStyle.Normal, false);
            GGOUiKit.Btn(panel.transform, "SubConfirm", "确认换人", 0, 0, 26, 20, 180, 42, ConfirmSub, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
            GGOUiKit.Btn(panel.transform, "SubClose", "取消", 1, 0, -26, 20, 140, 42, CloseSubOverlay, CBtn, 16);
        }
        void ConfirmSub()
        {
            if (engine == null) return;
            if (string.IsNullOrEmpty(subOutId) || string.IsNullOrEmpty(subInId)) { Toast("请先选择换下与换上球员", GGOUiKit.Warn); return; }
            var r = engine.Substitute(0, subOutId, subInId);
            if (!r.ok) { Toast("换人未执行：" + r.reason, GGOUiKit.Warn); return; }
            Toast(r.understood, GGOUiKit.Good); CloseSubOverlay(); RefreshGameUi();
        }
        public void ResetPractice()
        {
            if (engine == null || engine.Config.mode != GGOMatchMode.Practice) return;
            StartMatch(new GGOMatchConfig { activeLeaderId = engine.ActiveLeader.leaderId, playerTeamId = engine.Teams[0].def.teamId, starters = new List<string>(starters), formationId = engine.Teams[0].formation.formationId, opponentTeamId = engine.Teams[1].def.teamId, halfSeconds = 45f, seed = 20260714, recoveryScale = 1f, autoSkills = true, mode = GGOMatchMode.Practice });
        }
        public void EndPractice()
        {
            if (engine == null || engine.Config.mode != GGOMatchMode.Practice) return;
            engine.EndPractice(); RefreshGameUi();
        }

        void TogglePause()
        {
            if (engine == null || engine.Stage != GGOStage.Playing) return;
            if (engine.PauseReason == "goal" || engine.PauseReason == "foul") { Toast("死球/庆祝中，稍候再暂停", GGOUiKit.Warn); return; }
            if (!paused && engine.ControlledPlayerId != null) { engine.ReleaseControl("暂停，自动释放控制权"); Toast("已暂停：实时接管已释放，恢复后由 AI 控制", CAccent); }
            paused = !paused; engine.PauseUserPaused = paused; if (paused) ShowPauseOverlay(); else ClearOverlay();
        }

        void ShowPauseOverlay()
        {
            if (overlayRoot != null && overlayRoot.name == "PauseOverlay") return;
            ClearOverlay();
            overlayRoot = GGOUiKit.Fill(gameRoot, "PauseOverlay", 0, 0, 0, 0, new Color(0.015f, 0.03f, 0.045f, 0.74f));
            var panel = GGOUiKit.Img(overlayRoot.transform, "Panel", 0.5f, 0.5f, 0, 0, 520, 360, new Color(0.05f, 0.08f, 0.11f, 0.98f));
            GGOUiKit.Txt(panel.transform, "T", "比赛暂停", 0.5f, 1, 0, -26, 400, 44, 32, CGold, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "D", $"领队 {engine.ActiveLeader.displayName} · 比分 {engine.Teams[0].score}:{engine.Teams[1].score}\n时钟与所有动作已冻结。可继续、重置本场或返回部署。", 0.5f, 1, 0, -84, 440, 60, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            GGOUiKit.Btn(panel.transform, "Resume", "继续比赛 (Esc)", 0.5f, 1, 0, -166, 360, 48, TogglePause, new Color(0.76f, 0.45f, 0.16f, 0.98f), 20, Color.white);
            GGOUiKit.Btn(panel.transform, "Reset", "重置本场", 0.5f, 1, 0, -224, 360, 42, () => { paused = false; ClearOverlay(); StartMatchFromSetup(); }, CBtn, 17);
            GGOUiKit.Btn(panel.transform, "BackSetup", "返回部署界面", 0.5f, 1, 0, -274, 360, 42, () => { paused = false; ClearOverlay(); BackToSetup(); }, CBtn, 17);
        }

        void ShowHalfTimeOverlay()
        {
            ClearOverlay();
            overlayRoot = GGOUiKit.Fill(gameRoot, "HalfTimeOverlay", 0, 0, 0, 0, new Color(0.015f, 0.03f, 0.045f, 0.8f));
            var panel = GGOUiKit.Img(overlayRoot.transform, "Panel", 0.5f, 0.5f, 0, 0, 780, 560, new Color(0.045f, 0.075f, 0.105f, 0.985f));
            GGOUiKit.Txt(panel.transform, "T", "中场休息 · 复盘", 0.5f, 1, 0, -22, 500, 44, 32, CGold, TextAnchor.MiddleCenter);
            var me = engine.Teams[0]; var opp = engine.Teams[1];
            GGOUiKit.Txt(panel.transform, "Score", $"{me.score}  :  {opp.score}", 0.5f, 1, 0, -74, 500, 52, 44, Color.white, TextAnchor.MiddleCenter);
            GGOUiKit.Txt(panel.transform, "Info", $"领队 {engine.ActiveLeader.displayName} · {me.def.displayName}（{me.formation.displayName}）vs {opp.def.displayName}（{opp.formation.displayName}）\n耳机战术：{GGOTactics.Get(me.tacticId).name} · 对手战术：{GGOTactics.Get(opp.tacticId).name}", 0.5f, 1, 0, -132, 700, 44, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter);
            string[,] rows =
            {
                { "控球时间", $"{me.possessionMs / 1000f:0.0}s", $"{opp.possessionMs / 1000f:0.0}s" },
                { "射门 / 射正", $"{me.shots} / {me.shotsOnTarget}", $"{opp.shots} / {opp.shotsOnTarget}" },
                { "传球 / 成功", $"{me.passes} / {me.passesCompleted}", $"{opp.passes} / {opp.passesCompleted}" },
                { "抢断 / 成功", $"{me.tackles} / {me.tacklesWon}", $"{opp.tackles} / {opp.tacklesWon}" },
                { "拦截", $"{me.interceptions}", $"{opp.interceptions}" },
                { "门将扑救", $"{me.saves}", $"{opp.saves}" },
                { "绝招使用（含组合/人机）", $"{me.skillUses}（组合 {me.comboUses} · 人机 {me.humanMachineUses}）", $"{opp.skillUses}（组合 {opp.comboUses} · 人机 {opp.humanMachineUses}）" },
                { "已触发战阵次数", $"{engine.Events.FindAll(ev => ev.type == "arrayStart" && ev.team == 0).Count}", $"{engine.Events.FindAll(ev => ev.type == "arrayStart" && ev.team == 1).Count}" },
            };
            GGOUiKit.Txt(panel.transform, "H1", me.def.displayName, 0.5f, 1, -200, -190, 200, 22, 16, GGOUiKit.Chizu, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            GGOUiKit.Txt(panel.transform, "H2", opp.def.displayName, 0.5f, 1, 200, -190, 200, 22, 16, GGOUiKit.Baiyasi, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            GGOUiKit.Txt(panel.transform, "H3", "统计项", 0.5f, 1, 0, -190, 160, 22, 13, GGOUiKit.Dim, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            for (int i = 0; i < rows.GetLength(0); i++)
            {
                float y = -222 - i * 30f; GGOUiKit.Img(panel.transform, "rowbg" + i, 0.5f, 1, 0, y - 2, 700, 28, new Color(0.065f, 0.1f, 0.13f, i % 2 == 0 ? 0.85f : 0.65f));
                GGOUiKit.Txt(panel.transform, "r" + i + "a", rows[i, 1], 0.5f, 1, -200, y, 220, 24, 15, GGOUiKit.Text, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(panel.transform, "r" + i + "b", rows[i, 0], 0.5f, 1, 0, y, 200, 24, 14, GGOUiKit.Dim, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(panel.transform, "r" + i + "c", rows[i, 2], 0.5f, 1, 200, y, 240, 24, 15, GGOUiKit.Text, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            }
            GGOUiKit.Btn(panel.transform, "StartSecondHalf", "开始下半场 · 交换开球权 (Space)", 0.5f, 0, 0, 22, 430, 48, StartSecondHalf, new Color(0.76f, 0.45f, 0.16f, 0.98f), 20, Color.white);
        }
        public void StartSecondHalf()
        {
            if (engine == null || engine.Stage != GGOStage.HalfTime) return;
            engine.ReleaseControl("下半场开始，控制权重置为 AI");
            ClearOverlay(); engine.StartSecondHalf(); Toast("下半场开始 · 双方交换开球权", CAccent); RefreshGameUi();
        }

        public void ShowReportOverlay()
        {
            ClearOverlay(); reportShown = true;
            SetMusicScene("report");
            if (engine.Summary == null) engine.Summary = engine.BuildSummary();
            var s = engine.Summary;
            overlayRoot = GGOUiKit.Fill(gameRoot, "ReportOverlay", 0, 0, 0, 0, new Color(0.012f, 0.025f, 0.04f, 0.9f));
            reportRoot = GGOUiKit.Stretch("ReportRoot", overlayRoot.transform, 0, 0, 0, 0);
            var panel = GGOUiKit.Img(reportRoot, "Panel", 0.5f, 0.5f, 0, 0, 1060, 800, new Color(0.04f, 0.07f, 0.098f, 0.99f));
            GGOUiKit.Img(panel.transform, "TopLine", 0.5f, 1, 0, -2, 1010, 3, CGold, false);
            bool practiceReport = engine.Config.mode == GGOMatchMode.Practice;
            GGOUiKit.Txt(panel.transform, "Title", practiceReport ? "训练结算报告" : "全场结算报告", 0, 1, 28, -18, 400, 40, 30, CGold, TextAnchor.UpperLeft);
            GGOUiKit.Txt(panel.transform, "Sub", $"领队 {s.leaderName} · 阵型 {s.formationName} · vs {s.opponentName} · 比赛时间 {s.totalClockMs / 1000f:0.0}s · seed {engine.Config.seed}", 0, 1, 30, -58, 800, 22, 14, GGOUiKit.Dim, TextAnchor.UpperLeft, FontStyle.Normal, false);
            string title = practiceReport ? "训练完成" : (s.score[0] > s.score[1] ? "胜  利" : s.score[0] < s.score[1] ? "惜  败" : "平  局");
            Color tc = s.score[0] > s.score[1] ? GGOUiKit.Good : s.score[0] < s.score[1] ? GGOUiKit.Warn : GGOUiKit.Amber;
            GGOUiKit.Txt(panel.transform, "BigScore", $"{s.score[0]}  :  {s.score[1]}", 0.5f, 1, 0, -16, 300, 56, 46, Color.white, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            GGOUiKit.Txt(panel.transform, "Result", title, 1, 1, -36, -24, 180, 40, 30, tc, TextAnchor.UpperRight, FontStyle.Normal, false);
            // 团队数据对比
            string[][] teamRows =
            {
                new[] { "控球时间", $"{s.possessionMs[0] / 1000f:0.0}s", $"{s.possessionMs[1] / 1000f:0.0}s" },
                new[] { "传球 / 成功（成功率）", $"{s.passes[0]} / {s.passesCompleted[0]}（{(s.passes[0] > 0 ? 100f * s.passesCompleted[0] / s.passes[0] : 0f):0}%）", $"{s.passes[1]} / {s.passesCompleted[1]}（{(s.passes[1] > 0 ? 100f * s.passesCompleted[1] / s.passes[1] : 0f):0}%）" },
                new[] { "射门 / 射正", $"{s.shots[0]} / {s.shotsOnTarget[0]}", $"{s.shots[1]} / {s.shotsOnTarget[1]}" },
                new[] { "抢断 / 成功", $"{s.tackles[0]} / {s.tacklesWon[0]}", $"{s.tackles[1]} / {s.tacklesWon[1]}" },
                new[] { "拦截", $"{s.interceptions[0]}", $"{s.interceptions[1]}" },
                new[] { "门将扑救", $"{s.saves[0]}", $"{s.saves[1]}" },
                new[] { "绝招使用（专属/组合/人机合一）", $"{s.skillUses[0]}（{s.skillUses[0] - s.comboUses[0] - s.humanMachineUses[0]}/{s.comboUses[0]}/{s.humanMachineUses[0]}）", $"{s.skillUses[1]}（{s.skillUses[1] - s.comboUses[1] - s.humanMachineUses[1]}/{s.comboUses[1]}/{s.humanMachineUses[1]}）" },
            };
            GGOUiKit.Txt(panel.transform, "TH", s.opponentName, 0.5f, 1, 240, -92, 240, 20, 14, GGOUiKit.Baiyasi, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            GGOUiKit.Txt(panel.transform, "TT", "团队数据", 0.5f, 1, 0, -92, 200, 20, 13, GGOUiKit.Dim, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            GGOUiKit.Txt(panel.transform, "HH", engine.Teams[0].def != null ? engine.Teams[0].def.displayName : "我方", 0.5f, 1, -240, -92, 240, 20, 14, GGOUiKit.Chizu, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            for (int i = 0; i < teamRows.Length; i++)
            {
                float y = -118 - i * 25f; GGOUiKit.Txt(panel.transform, "ta" + i, teamRows[i][1], 0.5f, 1, -240, y, 300, 22, 14, GGOUiKit.Text, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(panel.transform, "tb" + i, teamRows[i][0], 0.5f, 1, 0, y, 200, 22, 13, GGOUiKit.Dim, TextAnchor.MiddleCenter, FontStyle.Normal, false);
                GGOUiKit.Txt(panel.transform, "tc" + i, teamRows[i][2], 0.5f, 1, 240, y, 300, 22, 14, GGOUiKit.Text, TextAnchor.MiddleCenter, FontStyle.Normal, false);
            }
            // 球员表现表
            float tableY = -312f;
            GGOUiKit.Txt(panel.transform, "PT", "球员表现（独立身份 / 原作绝招 / 成长回写）", 0, 1, 28, tableY, 460, 24, 16, CAccent, TextAnchor.UpperLeft, FontStyle.Normal, false);
            string[] heads = { "球队", "球员", "位置", "进球", "射门/正", "传球/成", "抢断/成", "拦截", "扑救", "绝招", "组合", "人机", "评分", "XP→Lv" };
            float[] widths = { 82, 110, 62, 46, 70, 74, 74, 46, 46, 46, 46, 46, 56, 78 }; float hx = 28f; float headY = tableY - 30f;
            for (int c = 0; c < heads.Length; c++) { GGOUiKit.Txt(panel.transform, "ph" + c, heads[c], 0, 1, hx, headY, widths[c], 20, 12, GGOUiKit.Amber, TextAnchor.MiddleCenter, FontStyle.Normal, false); hx += widths[c]; }
            for (int r = 0; r < s.players.Count; r++)
            {
                var ps = s.players[r]; float ry = headY - 24f - r * 27f;
                GGOUiKit.Img(panel.transform, "prbg" + r, 0, 1, 22, ry - 1, 1010, 26, new Color(0.07f, 0.11f, 0.14f, r % 2 == 0 ? 0.9f : 0.62f));
                string[] cells = { engine.Teams[ps.team].def != null ? engine.Teams[ps.team].def.displayName : (ps.team == 0 ? "我方" : "对手"), $"#{ps.numberLabel ?? ps.number.ToString()} {ps.name}", ps.position, ps.goals.ToString(), $"{ps.shots}/{ps.shotsOnTarget}", $"{ps.passes}/{ps.passesCompleted}", $"{ps.tackles}/{ps.tacklesWon}", ps.interceptions.ToString(), ps.saves.ToString(), ps.skillUses.ToString(), ps.comboUses.ToString(), ps.humanMachineUses.ToString(), ps.rating.ToString("0.0"), $"+{ps.xpGained:0}→{ps.levelAfter}" };
                float cx2 = 28f;
                for (int c = 0; c < cells.Length; c++)
                {
                    Color cc = c == 1 ? (ps.team == 0 ? GGOUiKit.Text : new Color(0.83f, 0.79f, 0.98f)) : c == 12 ? (ps.rating >= 7.5f ? CGold : GGOUiKit.Text) : c == 13 ? GGOUiKit.Good : (ps.team == 0 ? new Color(0.86f, 0.9f, 0.9f) : new Color(0.74f, 0.79f, 0.86f));
                    if (ps.id == s.mvpPlayerId) cc = CGold;
                    GGOUiKit.Txt(panel.transform, $"pc{r}_{c}", cells[c], 0, 1, cx2, ry + 3, widths[c], 20, c == 1 ? 13 : 12, cc, TextAnchor.MiddleCenter, FontStyle.Normal, false); cx2 += widths[c];
                }
            }
            // 核心链路核验（真实事件计数）
            int cmdEv = engine.Events.FindAll(ev => ev.type == "command").Count; int varEv = engine.Events.FindAll(ev => ev.type == "arrayStart").Count;
            int skillCast = engine.Events.FindAll(ev => ev.type == "skillCast").Count; int launch = engine.Events.FindAll(ev => ev.type == "skillLaunch").Count; int goals = engine.Events.FindAll(ev => ev.type == "goal").Count;
            string note = $"链路核验：耳机指令 {cmdEv} 次 · 绝招起手 {skillCast} / 出脚 {launch} · 战阵触发 {varEv} 次 · 进球事件 {goals} · 传球 {s.passes[0] + s.passes[1]} · 扑救 {s.saves[0] + s.saves[1]} · 组合 {s.comboUses[0] + s.comboUses[1]} · 人机合一 {s.humanMachineUses[0] + s.humanMachineUses[1]}";
            GGOUiKit.Txt(panel.transform, "Chain", note, 0, 1, 30, 90, 1000, 20, 12, new Color(0.71f, 0.82f, 0.86f), TextAnchor.UpperLeft, FontStyle.Normal, false);
            GGOUiKit.Btn(panel.transform, "ExportJson", "导出 JSON 战报", 0, 0, 28, 18, 190, 42, () => ExportReport(), new Color(0.12f, 0.24f, 0.3f, 0.96f), 16, CAccent);
            GGOUiKit.Btn(panel.transform, "BackSetup", "返回部署界面", 1, 0, -332, 18, 170, 42, BackToSetup, CBtn, 16);
            GGOUiKit.Btn(panel.transform, "Again", "再来一场 (Enter)", 1, 0, -28, 18, 280, 42, RestartMatch, new Color(0.76f, 0.45f, 0.16f, 0.98f), 17, Color.white);
        }

        public void ExportReport()
        {
            if (engine == null) return;
            try
            {
                var json = BuildReportJson();
                string dir = ArtifactsDir(); Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, "unity-match-report.json"); File.WriteAllText(path, json, Encoding.UTF8);
                string pdir = Path.Combine(Application.persistentDataPath, "reports"); Directory.CreateDirectory(pdir); File.WriteAllText(Path.Combine(pdir, $"report_seed{engine.Config.seed}.json"), json, Encoding.UTF8);
                Toast("JSON 战报已导出：" + path, GGOUiKit.Good); Debug.Log("GGO_REPORT_EXPORTED " + path);
            }
            catch (Exception e) { Debug.LogError("GGO_REPORT_EXPORT_FAILED " + e); }
        }

        string BuildGrowthJson(GGOCard card)
        {
            if (card == null) return "{}";
            var g = new StringBuilder();
            g.Append("{\"xpTotal\":").Append(card.growth.xp.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
            g.Append(",\"level\":").Append(card.growth.level);
            g.Append(",\"growthRate\":").Append(card.growth.growthRate.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            g.Append(",\"attributes\":[").Append(string.Join(",", Array.ConvertAll(GGOMatchEngine.SnapshotAttributes(card), v => v.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)))).Append("]");
            g.Append(",\"skillGrowth\":[");
            for (int i = 0; i < card.skillGrowth.Count; i++)
            {
                var sg = card.skillGrowth[i]; if (i > 0) g.Append(",");
                g.Append("{\"skillId\":\"").Append(sg.skillId).Append("\",\"skillName\":\"").Append(Esc(sg.skillName)).Append("\",\"level\":").Append(sg.level).Append(",\"uses\":").Append(sg.uses).Append(",\"xp\":").Append(sg.xp.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append("}");
            }
            g.Append("],\"matchHistory\":[");
            for (int i = 0; i < card.matchHistory.Count; i++)
            {
                var mh = card.matchHistory[i]; if (i > 0) g.Append(",");
                g.Append("{\"opponent\":\"").Append(Esc(mh.opponent)).Append("\",\"scoreFor\":").Append(mh.scoreFor).Append(",\"scoreAgainst\":").Append(mh.scoreAgainst).Append(",\"goals\":").Append(mh.goals).Append(",\"rating\":").Append(mh.rating.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(",\"xpGained\":").Append(mh.xpGained.ToString("0", System.Globalization.CultureInfo.InvariantCulture)).Append("}");
            }
            g.Append("]}");
            return g.ToString();
        }

        public string BuildReportJson()
        {
            var sb = new StringBuilder(); var s = engine.Summary ?? engine.BuildSummary(); var me = engine.Teams[0]; var opp = engine.Teams[1];
            sb.Append("{\n  \"schema\": \"ggo.unity-match-report/1.0\",\n  \"engine\": \"Unity " + Application.unityVersion + " · GGO Arena\",\n");
            sb.Append($"  \"generatedAt\": \"{DateTime.UtcNow:o}\",\n  \"seed\": {engine.Config.seed},\n  \"leader\": {{\"id\":\"{engine.ActiveLeader.leaderId}\",\"name\":\"{engine.ActiveLeader.displayName}\",\"style\":\"{Esc(engine.ActiveLeader.style)}\"}},\n");
            sb.Append($"  \"formation\": \"{Esc(me.formation.displayName)}\",\n  \"totalClockMs\": {s.totalClockMs:0.0},\n  \"score\": [{s.score[0]},{s.score[1]}],\n  \"winner\": {(s.winner < 0 ? "null" : s.winner.ToString())},\n");
            sb.Append($"  \"possessionMs\": [{s.possessionMs[0]:0.0},{s.possessionMs[1]:0.0}],\n  \"shots\": [{s.shots[0]},{s.shots[1]}], \"shotsOnTarget\": [{s.shotsOnTarget[0]},{s.shotsOnTarget[1]}],\n");
            sb.Append($"  \"passes\": [{s.passes[0]},{s.passes[1]}], \"passesCompleted\": [{s.passesCompleted[0]},{s.passesCompleted[1]}],\n  \"tackles\": [{s.tackles[0]},{s.tackles[1]}], \"tacklesWon\": [{s.tacklesWon[0]},{s.tacklesWon[1]}],\n");
            sb.Append($"  \"interceptions\": [{s.interceptions[0]},{s.interceptions[1]}], \"saves\": [{s.saves[0]},{s.saves[1]}],\n  \"skillUses\": [{s.skillUses[0]},{s.skillUses[1]}], \"comboUses\": [{s.comboUses[0]},{s.comboUses[1]}], \"humanMachineUses\": [{s.humanMachineUses[0]},{s.humanMachineUses[1]}],\n");
            sb.Append($"  \"boxes\": ["); for (int i = 0; i < engine.Boxes.Count; i++) { var b = engine.Boxes[i]; if (i > 0) sb.Append(","); sb.Append($"{{\"boxId\":\"{b.boxId}\",\"playerId\":\"{b.playerId}\",\"inserted\":{(b.inserted ? "true" : "false")},\"status\":\"{Esc(b.status)}\"}}"); } sb.Append("],\n");
            sb.Append("  \"players\": [\n");
            for (int i = 0; i < s.players.Count; i++)
            {
                var p = s.players[i]; var card = db.Card(p.id);
                string growthJson = BuildGrowthJson(card); sb.Append($"    {{\"id\":\"{p.id}\",\"name\":\"{p.name}\",\"number\":{p.number},\"numberLabel\":\"{Esc(p.numberLabel ?? p.number.ToString())}\",\"team\":{p.team},\"position\":\"{Esc(p.position)}\",\"goals\":{p.goals},\"shots\":{p.shots},\"shotsOnTarget\":{p.shotsOnTarget},\"passes\":{p.passes},\"passesCompleted\":{p.passesCompleted},\"tackles\":{p.tackles},\"tacklesWon\":{p.tacklesWon},\"interceptions\":{p.interceptions},\"saves\":{p.saves},\"skillUses\":{p.skillUses},\"comboUses\":{p.comboUses},\"humanMachineUses\":{p.humanMachineUses},\"rating\":{p.rating:0.0},\"xpGained\":{p.xpGained:0},\"levelAfter\":{p.levelAfter},\"growth\":{growthJson},\"skills\":[");
                var sks = card != null ? engine.Skills.SkillsForPlayer(p.id, true) : new List<GGOSkillDef>();
                for (int k = 0; k < sks.Count; k++) { if (k > 0) sb.Append(","); sb.Append($"\"{Esc(sks[k].skillName)}\""); }
                sb.Append("]}"); sb.AppendLine(i < s.players.Count - 1 ? "," : "");
            }
            sb.Append("  ],\n  \"arrayActivations\": ["); int ac = 0; foreach (var ev in engine.Events) if (ev.type == "arrayStart") { if (ac++ > 0) sb.Append(","); sb.Append($"{{\"team\":{ev.team},\"text\":\"{Esc(ev.text)}\",\"clockMs\":{ev.clockMs:0}}}"); } sb.Append("],\n");
            sb.Append("  \"events\": ["); int ec = 0; foreach (var ev in engine.Events) { if (ev.type != "goal" && ev.type != "skillCast" && ev.type != "skillLaunch" && ev.type != "arrayStart" && ev.type != "command" && ev.type != "tactic" && ev.type != "formation") continue; if (ec++ > 0) sb.Append(","); sb.Append($"{{\"type\":\"{ev.type}\",\"clockMs\":{ev.clockMs:0},\"team\":{ev.team},\"text\":\"{Esc(ev.text)}\",\"skillId\":\"{ev.skillId ?? ""}\"}}"); } sb.Append("]\n}\n");
            return sb.ToString();
        }
        static string Esc(string s) => (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");

        public static string ArtifactsDir()
        {
            string p = Application.dataPath;
            string root = Application.isEditor ? Path.GetFullPath(Path.Combine(p, "..", "..")) : Path.GetFullPath(Path.Combine(p, "..", "..", ".."));
            return Path.Combine(root, "artifacts");
        }
        void SaveDebugLog(string msg) { try { Directory.CreateDirectory(ArtifactsDir()); File.AppendAllText(Path.Combine(ArtifactsDir(), "unity-ui-debug.log"), msg + "\n", Encoding.UTF8); } catch { } }

        void SaveGrowth()
        {
            try
            {
                string err; if (!GGOSaveSystem.Load("slot1", out var data, out err) || data == null) data = GGOSaveSystem.CreateNew(db, "slot1", "领队", playerTeamIdChoice);
                GGOProgressBridge.CaptureInto(db, data);
                if (GGOSaveSystem.Save("slot1", data, out err)) Debug.Log("GGO_GROWTH saved player count=" + db.cards.FindAll(c => c.growth.log.Count > 0).Count);
                else Debug.LogWarning("GGO_GROWTH save failed: " + err);
            }
            catch (Exception e) { Debug.LogWarning("GGO_GROWTH save skipped: " + e.Message); }
        }
        void LoadGrowth()
        {
            try
            {
                string err; if (!GGOSaveSystem.Load("slot1", out var data, out err) || data == null) { GGOProgressBridge.ResetTo(db, baselineGrowth); return; }
                GGOSaveSystem.MigrateLegacyGrowth(data);
                int applied = GGOProgressBridge.Apply(db, data);
                Debug.Log("GGO_GROWTH loaded entries=" + applied);
            }
            catch (Exception e) { Debug.LogWarning("GGO_GROWTH load skipped: " + e.Message); }
        }

        public void RestartMatch()
        {
            ClearOverlay(); CloseSubOverlay(); ClosePersonalOverlay(); reportShown = false; paused = false;
            // 用相同配置重开（包括首发/阵型/领队）
            StartMatch(new GGOMatchConfig { activeLeaderId = leaderIdChoice, playerTeamId = playerTeamIdChoice, starters = new List<string>(starters), formationId = previewFormationId, opponentTeamId = opponentTeamIdChoice, halfSeconds = (setupMode == GGOMatchMode.Practice ? 1e9f : halfSecondsChoice), seed = 20260714, recoveryScale = 1f, autoSkills = true, mode = setupMode });
        }

        public void BackToSetup()
        {
            engine = null; paused = false; reportShown = false; ClearOverlay(); CloseSubOverlay();
            ClosePersonalOverlay();
            CloseMainMenu();
            SetMusicScene("menu");
            if (boxLibraryRoot != null) { Destroy(boxLibraryRoot.gameObject); boxLibraryRoot = null; }
            if (gameRoot != null) { Destroy(gameRoot.gameObject); gameRoot = null; }
            if (view != null) view.ClearMatchVisuals();
            if (setupRoot != null) { Destroy(setupRoot.gameObject); setupRoot = null; }
            CurrentScreen = Screen.Setup; BuildSetup();
        }

        void OnApplicationQuit() { SaveGrowth(); }

        // ==================== 自动化演示/冒烟（仅 -autodemo / -smoke 启动，正常游戏不启用） ====================
        IEnumerator RunAutoDemo()
        {
            bool capture = Array.Exists(Environment.GetCommandLineArgs(), a => a == "-capture");
            string shotDir = Path.Combine(ArtifactsDir(), "unity-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            // 1) 部署界面截图（先选领队 高迅；展示默认配置）
            yield return new WaitForEndOfFrame();
            if (headlessSmoke) { LogAutoStep("booted", null); yield break; }
            if (!capture)
            {
                // 无头模式（-batchmode 无图形）：只执行状态/冒烟断言，不需要截图
            }
            else
            {
                yield return Capture(shotDir, "01-setup.png");
                leaderIdChoice = "jian_aoni"; RebuildSetup(); yield return new WaitForSecondsRealtime(0.5f); yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "02-setup-leader-jian.png");
                leaderIdChoice = "gao_xun"; RebuildSetup(); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForEndOfFrame();
            }
            // 2) 配置球员：点选战卡潜龙，展示详情；证明6选5
            selectedRosterCardId = "chizu_myth"; RebuildSetup(); yield return new WaitForSecondsRealtime(0.4f);
            if (capture) yield return Capture(shotDir, "03-setup-card-myth.png");
            // 3) 模拟插入战箱：先卸下核能 → 验证 4/5 禁用；再选核能装回（也可测试用战盾替换）
            ToggleRoster("chizu_dynamo"); yield return new WaitForSecondsRealtime(0.4f);
            var startBtn = setupRoot != null ? FindDeep(setupRoot, "StartMatch") : null;
            LogAutoStep("roster_4_of_5_disabled", startBtn != null && !startBtn.GetComponent<Button>().interactable ? "ok" : "fail");
            if (capture) yield return Capture(shotDir, "04-setup-4of5-disabled.png");
            ToggleRoster("chizu_dynamo"); yield return new WaitForSecondsRealtime(0.4f);
            startBtn = setupRoot != null ? FindDeep(setupRoot, "StartMatch") : null;
            LogAutoStep("roster_5_of_5_enabled", startBtn != null && startBtn.GetComponent<Button>().interactable ? "ok" : "fail");
            // 用候补疾电替换铁甲，便于演示流星+疾电的双人组合绝招（6 选 5 的真实配置流程）
            ToggleRoster("chizu_swift"); yield return new WaitForSecondsRealtime(0.4f);
            LogAutoStep("roster_swap_swift_for_titan", starters.Contains("chizu_swift") && !starters.Contains("chizu_titan") && starters.Count == 5 ? "ok" : "fail");
            if (capture) yield return Capture(shotDir, "04b-setup-swift-configured.png");
            // 切换阵型预览
            previewFormationId = "chizu_diamond"; RebuildSetup(); yield return new WaitForSecondsRealtime(0.3f);
            // 4) 开始比赛（半场 30s 用于冒烟；如通过 -half= 指定则用指定）
            if (halfSecondsChoice <= 0f || halfSecondsChoice > 1e8f) halfSecondsChoice = 30f;
            StartMatchFromSetup();
            yield return new WaitForSecondsRealtime(1.3f);
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "05-match-tactical.png"); }
            var snap0 = engine.Teams[0];
            LogAutoStep("match_started_score_0_0", engine.Stage == GGOStage.Playing && engine.Teams[0].score == 0 && engine.Teams[1].score == 0 ? "ok" : "fail");
            yield return new WaitForSecondsRealtime(2.2f);
            // 5) 选人：潜龙
            SelectTarget("chizu_myth"); yield return new WaitForSecondsRealtime(0.35f);
            LogAutoStep("select_myth_card", commandTargetId == "chizu_myth" && selectedText.text.Contains("潜龙") ? "ok" : "fail");
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "06-match-selected-myth.png"); }
            // 6) 耳机指令：先全队高位压迫，再选潜龙下达前进
            yield return WaitForLive();
            GGOCommandResult tr = null; for (int k = 0; k < 12; k++) { tr = engine.IssueTactic(0, GGOTacticId.HighPress); if (tr.ok) break; yield return new WaitForSecondsRealtime(0.15f); yield return WaitForLive(); }
            yield return new WaitForSecondsRealtime(0.4f);
            LogAutoStep("headset_tactic_high_press", engine.Teams[0].tacticId == GGOTacticId.HighPress ? "ok" : "fail:" + (tr?.reason ?? ""));
            yield return WaitForLive();
            GGOCommandResult cr = null; for (int k = 0; k < 12; k++) { cr = engine.IssueCommand(0, commandTargetId, GGOCommandType.Advance); if (cr.ok) break; yield return new WaitForSecondsRealtime(0.15f); yield return WaitForLive(); }
            yield return new WaitForSecondsRealtime(0.2f);
            LogAutoStep("headset_command_advance", cr != null && cr.ok && engine.Events.Exists(ev => ev.type == "command" && ev.text.Contains("前进")) ? "ok" : "fail:" + (cr?.reason ?? ""));
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "07-tactic-high-press.png"); }
            yield return new WaitForSecondsRealtime(1.4f);
            // 7) 真实手动绝招：等到潜龙在可释放位置/球权则尝试；用夹具布置（与 Unity 自动化验收一致）
            yield return WaitForLive(); 
            bool gave = engine.DebugGiveBall("chizu_myth", 0.78f, 0.08f, 70f, 0f); Debug.Log("GGO_DEMO_DEBUGGIVE " + gave);
            yield return null;
            SelectTarget("chizu_myth"); yield return null;
            // 选中火焰射球（索引按配置顺序：潜龙技能列表首位）
            selectedSkillIndex = 0; var mythSkills = engine.Skills.SkillsForPlayer("chizu_myth");
            int fireIdx = mythSkills.FindIndex(s => s.skillId == "fire_shot"); if (fireIdx >= 0) selectedSkillIndex = fireIdx;
            CastSelectedSkill(); yield return new WaitForSecondsRealtime(0.12f);
            string elig = engine.GetSkillEligibility("chizu_myth", "fire_shot");
            LogAutoStep("manual_fire_shot_cast", engine.ActiveShot != null && engine.ActiveShot.skillId == "fire_shot" ? "ok" : "fail:" + (elig ?? "no active shot"));
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "08-fire-shot-release.png"); }
            yield return new WaitForSecondsRealtime(0.22f);
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "09-fire-shot-flight.png"); }
            yield return new WaitForSecondsRealtime(1.8f);
            engine.DebugHoldAll(false);
            // 7b) 组合绝招：流星 + 疾电同时在场并靠近 → 双子星射球（缺员/过远会被引擎拒绝）
            yield return WaitForLive();
            engine.DebugGiveBall("chizu_satellite", 0.55f, 0.05f, 85f, 0f); engine.DebugPlacePlayer("chizu_swift", 0.62f, 0.12f);
            var swP = engine.FindPlayer("chizu_swift"); if (swP != null) { swP.energy = 90f; swP.skillCooldown = 0f; }
            var satP = engine.FindPlayer("chizu_satellite"); if (satP != null) { satP.energy = 90f; satP.skillCooldown = 0f; }
            yield return null; SelectTarget("chizu_satellite"); yield return null;
            var satSkills = engine.Skills.SkillsForPlayer("chizu_satellite"); int twinIdx = satSkills.FindIndex(s => s.skillId == "twin_star_shot"); if (twinIdx >= 0) selectedSkillIndex = twinIdx;
            // V0.7.2 演示稳定性：等待前一段动作硬直结束（仅等待真实引擎状态，不绕过校验）
            float comboWait = 0f; while (comboWait < 2.5f && (satP == null || satP.actionLock > 0.02f || engine.Stage != GGOStage.Playing || engine.CarrierId != "chizu_satellite")) { yield return new WaitForSecondsRealtime(0.05f); comboWait += 0.05f; }
            if (satP != null) { satP.energy = 90f; satP.skillCooldown = 0f; } if (swP != null) { swP.energy = 90f; swP.skillCooldown = 0f; }
            CastSelectedSkill();
            // V0.7.7 演示稳定性：组合绝招有前摇（windup），需等待真实 ActiveShot 出现再判定（此前固定 0.12s 在 windup 未结束时误报“动作硬直中”）
            float comboCastWait = 0f; while (comboCastWait < 0.9f && engine.ActiveShot == null && engine.Stage == GGOStage.Playing) { yield return new WaitForSecondsRealtime(0.03f); comboCastWait += 0.03f; }
            LogAutoStep("combo_twin_star_shot", engine.ActiveShot != null && engine.ActiveShot.combo && engine.ActiveShot.skillId == "twin_star_shot" ? "ok" : "fail:" + (engine.GetSkillEligibility("chizu_satellite", "twin_star_shot") ?? "no active combo shot"));
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "10-combo-twin-star.png"); }
            yield return new WaitForSecondsRealtime(0.25f);
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "10b-combo-flight.png"); }
            yield return new WaitForSecondsRealtime(1.6f);
            engine.DebugHoldAll(false);
            // 8) 追球镜头
            view.SetCameraMode(1); yield return new WaitForSecondsRealtime(1.2f);
            if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "11-follow-camera.png"); }
            view.SetCameraMode(0); yield return new WaitForSecondsRealtime(0.5f);
            // 9) 人机合一：高迅 + 潜龙，落后阶段同步率达到阈值 → 真空零点射球
            float hmStart = Time.realtimeSinceStartup;
            float hmMaxWait = Mathf.Min(engine.Config.halfSeconds * 0.78f, 36f);
            while (engine.Stage == GGOStage.Playing && (engine.HumanMachine.GetSync("chizu_myth") < 75f || !engine.HumanMachine.ComebackConditionMet(engine)) && Time.realtimeSinceStartup - hmStart < hmMaxWait) yield return new WaitForSecondsRealtime(0.25f);
            float syncNow = engine.HumanMachine.GetSync("chizu_myth");
            if (engine.Stage == GGOStage.Playing)
            {
                yield return WaitForLive();
                bool gaveHm = false;
                for (int k = 0; k < 20 && !gaveHm; k++) { yield return WaitForLive(); gaveHm = engine.DebugGiveBall("chizu_myth", 0.72f, 0.05f, 100f, 0f); if (!gaveHm) yield return new WaitForSecondsRealtime(0.1f); }
                yield return null; SelectTarget("chizu_myth"); yield return null;
                var ms2 = engine.Skills.SkillsForPlayer("chizu_myth"); int vacIdx = ms2.FindIndex(s => s.skillId == "vacuum_zero_shot"); if (vacIdx >= 0) selectedSkillIndex = vacIdx;
                CastSelectedSkill(); yield return new WaitForSecondsRealtime(0.12f);
                LogAutoStep("human_machine_vacuum_zero_shot", engine.ActiveShot != null && engine.ActiveShot.humanMachine && engine.ActiveShot.skillId == "vacuum_zero_shot" ? $"ok sync={syncNow:0.0}" : $"fail sync={syncNow:0.0} " + (engine.GetSkillEligibility("chizu_myth", "vacuum_zero_shot") ?? "no active hm shot"));
                if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "12-human-machine-vacuum.png"); }
                yield return new WaitForSecondsRealtime(0.25f);
                if (capture) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "12b-human-machine-flight.png"); }
                yield return new WaitForSecondsRealtime(1.4f);
                engine.DebugHoldAll(false);
            }
            else LogAutoStep("human_machine_vacuum_zero_shot", "fail:not playing sync=" + syncNow);
            // 10) 中段自然比赛截图，再轮询直到中场
            float waitStartRoom = Time.realtimeSinceStartup;
            int maxDemoWait = 8;
            while (engine.Stage == GGOStage.Playing && Time.realtimeSinceStartup - waitStartRoom < maxDemoWait)
            {
                if (capture && demoStep == 0 && Time.realtimeSinceStartup - waitStartRoom > 2.5f) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "13-mid-match.png"); demoStep++; }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            // 若还未中场且设置了更长时间，直接快进（演示用）
            int guard = 0; while (engine.Stage == GGOStage.Playing && guard++ < 120 * 60) { engine.Advance(0.05f); view.ConsumeEvents(); }
            yield return new WaitForSecondsRealtime(0.8f); yield return new WaitForEndOfFrame();
            LogAutoStep("reached_halftime", engine.Stage == GGOStage.HalfTime ? "ok" : "fail:" + engine.Stage);
            RefreshGameUi();
            if (capture) yield return Capture(shotDir, "14-halftime.png");
            if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); yield return new WaitForSecondsRealtime(1.0f); }
            // 下半场快进到终场
            guard = 0; while (engine.Stage == GGOStage.Playing && guard++ < 120 * 120) { engine.Advance(0.05f); view.ConsumeEvents(); }
            yield return new WaitForSecondsRealtime(0.6f); yield return new WaitForEndOfFrame();
            LogAutoStep("reached_fulltime", engine.Stage == GGOStage.FullTime ? "ok" : "fail:" + engine.Stage);
            RefreshGameUi(); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForEndOfFrame();
            if (engine.Stage == GGOStage.FullTime && overlayRoot == null) { ShowReportOverlay(); RefreshGameUi(); }
            if (capture) yield return Capture(shotDir, "15-full-time-report.png");
            int evCmd = engine.Events.FindAll(ev => ev.type == "command").Count, evCast = engine.Events.FindAll(ev => ev.type == "skillCast").Count, evLaunch = engine.Events.FindAll(ev => ev.type == "skillLaunch").Count, evArr = engine.Events.FindAll(ev => ev.type == "arrayStart").Count, evSave = engine.Events.FindAll(ev => ev.type == "save").Count, evGoal = engine.Events.FindAll(ev => ev.type == "goal").Count;
            var s = engine.Summary;
            LogAutoStep("full_match_summary", s != null ? $"ok score={s.score[0]}:{s.score[1]} shots={s.shots[0]}/{s.shots[1]} passes={s.passes[0]}/{s.passes[1]} saves={s.saves[0]}/{s.saves[1]} skills={s.skillUses[0]}/{s.skillUses[1]} combos={s.comboUses[0]}/{s.comboUses[1]} hm={s.humanMachineUses[0]}/{s.humanMachineUses[1]} arrayEvents={evArr} goalEvents={evGoal}" : "fail");
            LogAutoStep("events_command_skill", evCmd > 0 && evCast > 0 && evLaunch > 0 ? $"ok cmd={evCmd} cast={evCast} launch={evLaunch}" : $"fail cmd={evCmd} cast={evCast} launch={evLaunch}");
            if (capture) { ExportReport(); yield return new WaitForSecondsRealtime(0.3f); }
            LogAutoStep("smoke_complete", "ok");
            if (capture) { yield return new WaitForSecondsRealtime(0.4f); Application.Quit(0); }
        }

        readonly List<string> nameLog = new List<string>();
        void LogNameStep(string name, string value)
        {
            string line = $"GGO_NAME {name} => {value ?? "ok"}";
            nameLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-name-smoke.log"), nameLog, Encoding.UTF8); } catch { }
        }
        bool NameplatesVisible()
        {
            if (nameplateRoot == null || !nameplateRoot.gameObject.activeSelf) return false;
            int active = 0; foreach (var t in nameplateTexts.Values) if (t != null && t.gameObject.activeSelf) active++;
            return active > 0;
        }
        /// <summary>V0.4.1 姓名牌回归：暂停/恢复、中场/下半场、终场/再来一场后仍显示。</summary>
        IEnumerator RunNameDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-name-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            halfSecondsChoice = 2f; setupMode = GGOMatchMode.Exhibition; StartMatchFromSetup(); yield return new WaitForSecondsRealtime(0.8f);
            engine.DebugHoldAll(true); yield return new WaitForSecondsRealtime(0.3f);
            LogNameStep("match_visible", NameplatesVisible() ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "01-match.png");
            TogglePause(); yield return new WaitForSecondsRealtime(0.35f);
            LogNameStep("pause_hidden", !NameplatesVisible() ? "ok" : "fail");
            TogglePause(); yield return new WaitForSecondsRealtime(0.45f);
            LogNameStep("resume_visible", NameplatesVisible() ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "02-resumed.png");
            while (engine != null && engine.Stage == GGOStage.Playing) yield return new WaitForSecondsRealtime(0.1f);
            yield return new WaitForSecondsRealtime(0.35f);
            LogNameStep("halftime_overlay", engine != null && engine.Stage == GGOStage.HalfTime && !NameplatesVisible() ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "03-halftime.png");
            StartSecondHalf(); yield return new WaitForSecondsRealtime(0.55f);
            LogNameStep("second_half_visible", NameplatesVisible() ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "04-second-half.png");
            while (engine != null && engine.Stage == GGOStage.Playing) yield return new WaitForSecondsRealtime(0.1f);
            yield return new WaitForSecondsRealtime(0.35f);
            LogNameStep("report_overlay", engine != null && engine.Stage == GGOStage.FullTime && !NameplatesVisible() ? "ok" : "fail");
            RestartMatch(); yield return new WaitForSecondsRealtime(0.9f);
            LogNameStep("restart_visible", NameplatesVisible() ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "05-restarted.png");
            LogNameStep("name_demo_complete", "ok");
            if (captureEnabled) { yield return new WaitForSecondsRealtime(0.4f); Application.Quit(0); }
        }

        readonly List<string> e2eLog = new List<string>();
        void LogE2EStep(string name, string value)
        {
            string line = $"GGO_E2E {name} => {value ?? "ok"}";
            e2eLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-e2e-smoke.log"), e2eLog, Encoding.UTF8); } catch { }
        }
        /// <summary>V0.5 阶段5 端到端核心流程：新游戏→保存/读取→新星杯→剧情→任务→再保存/读取。</summary>
        IEnumerator RunE2EDemo()
        {
            yield return new WaitForSecondsRealtime(0.8f);
            string slot = "e2e_slot"; string err;
            var data = GGOSaveSystem.CreateNew(db, slot, "E2E领队", "chizu");
            LogE2EStep("new_game", data != null && data.profile.playerName == "E2E领队" && data.profile.unlockedTeamIds.Count == 15 ? "ok" : "fail");
            bool saved = GGOSaveSystem.Save(slot, data, out err); bool loaded = GGOSaveSystem.Load(slot, out var restored, out err);
            LogE2EStep("save_load", saved && loaded && restored != null && restored.profile.playerName == "E2E领队" ? "ok" : "fail:" + err);
            bool evStart = GGOEventSystem.StartEvent(data, "rookie_cup");
            bool ev1 = GGOEventSystem.RecordMatchResult(data, new GGOMatchSummary { score = new[] { 2, 1 } }, "chizu", "baiyasi");
            bool ev2 = GGOEventSystem.RecordMatchResult(data, new GGOMatchSummary { score = new[] { 1, 0 } }, "samba", "lions");
            bool ev3 = GGOEventSystem.RecordMatchResult(data, new GGOMatchSummary { score = new[] { 1, 0 } }, "chizu", "samba");
            bool claimed = GGOEventSystem.ClaimRewards(data);
            LogE2EStep("event_flow", evStart && ev1 && ev2 && ev3 && claimed && data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "chizu" ? "ok" : "fail");
            bool st = GGOStorySystem.StartStory(data); bool d1 = GGOStorySystem.CompleteDialogueNode(data);
            bool m1 = GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); bool m2 = GGOStorySystem.CompleteMatchNode(data, "samba", true); bool d4 = GGOStorySystem.CompleteDialogueNode(data);
            var quests = GGOStorySystem.RefreshQuests(data);
            LogE2EStep("story_quest_flow", st && d1 && m1 && m2 && d4 && GGOStorySystem.IsStoryComplete(data) && quests.Count >= 1 ? "ok" : "fail");
            bool saved2 = GGOSaveSystem.Save(slot, data, out err); bool loaded2 = GGOSaveSystem.Load(slot, out var finalData, out err);
            bool persist = saved2 && loaded2 && finalData != null && finalData.activeEvent.stage == "Completed" && finalData.activeEvent.championTeamId == "chizu" && finalData.profile.storyNodeIndex == 4 && finalData.profile.completedStoryNodeIds.Count == 4 && finalData.profile.completedQuestIds.Count >= 1 && finalData.profile.coins > 0;
            LogE2EStep("progress_persisted", persist ? "ok" : "fail");
            LogE2EStep("e2e_complete", "ok");
            try { File.Delete(GGOSaveSystem.SlotPath(slot)); File.Delete(GGOSaveSystem.BackupPath(slot)); } catch { }
            yield return new WaitForSecondsRealtime(0.3f); Application.Quit(0);
        }

        void LogE2ERestartStep(string name, string value)
        {
            string line = $"GGO_E2E_RESTART {e2eRestartPhase} {name} => {value ?? "ok"}";
            Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.AppendAllLines(Path.Combine(ArtifactsDir(), "unity-e2e-restart.log"), new[] { line }, Encoding.UTF8); } catch { }
        }
        /// <summary>V0.5 阶段5 真实退出重启恢复：write 进程写完整进度后退出；read 进程重新启动后读取并验证。</summary>
        IEnumerator RunE2ERestartDemo()
        {
            yield return new WaitForSecondsRealtime(0.8f);
            string slot = "e2e_restart"; string err;
            if (e2eRestartPhase == "write")
            {
                var data = GGOSaveSystem.CreateNew(db, slot, "重启验收领队", "chizu");
                GGOEventSystem.StartEvent(data, "rookie_cup");
                GGOEventSystem.RecordMatchResult(data, new GGOMatchSummary { score = new[] { 2, 1 } }, "chizu", "baiyasi");
                GGOEventSystem.RecordMatchResult(data, new GGOMatchSummary { score = new[] { 1, 0 } }, "samba", "lions");
                GGOEventSystem.RecordMatchResult(data, new GGOMatchSummary { score = new[] { 1, 0 } }, "chizu", "samba");
                GGOEventSystem.ClaimRewards(data);
                GGOStorySystem.StartStory(data); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.CompleteMatchNode(data, "baiyasi", true); GGOStorySystem.CompleteMatchNode(data, "samba", true); GGOStorySystem.CompleteDialogueNode(data);
                GGOStorySystem.RefreshQuests(data);
                bool saved = GGOSaveSystem.Save(slot, data, out err);
                LogE2ERestartStep("write_saved", saved ? "ok" : "fail:" + err);
                yield return new WaitForSecondsRealtime(0.3f); Application.Quit(0); yield break;
            }
            if (e2eRestartPhase == "read")
            {
                bool loaded = GGOSaveSystem.Load(slot, out var data, out err);
                bool ok = loaded && data != null && data.profile.playerName == "重启验收领队" && data.profile.currentTeamId == "chizu" && data.activeEvent != null && data.activeEvent.stage == "Completed" && data.activeEvent.championTeamId == "chizu" && data.activeEvent.rewardsClaimed && data.profile.storyNodeIndex == 4 && data.profile.completedStoryNodeIds.Count == 4 && data.profile.completedQuestIds.Count >= 1 && data.profile.coins > 0;
                LogE2ERestartStep("read_restored", ok ? "ok" : "fail:" + err);
                try { File.Delete(GGOSaveSystem.SlotPath(slot)); File.Delete(GGOSaveSystem.BackupPath(slot)); } catch { }
                yield return new WaitForSecondsRealtime(0.3f); Application.Quit(0); yield break;
            }
            LogE2ERestartStep("invalid_phase", "fail"); yield return new WaitForSecondsRealtime(0.2f); Application.Quit(1);
        }

        readonly List<string> perfLog = new List<string>();
        void LogPerfStep(string name, string value)
        {
            string line = $"GGO_PERF_DEMO {name} => {value ?? "ok"}";
            perfLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-perf-smoke.log"), perfLog, Encoding.UTF8); } catch { }
        }
        /// <summary>V0.5 阶段6 多场连续性能采样：3 场 2×5s 连续比赛，记录累计帧时间/GC/内存峰值。</summary>
        IEnumerator RunPerfDemo()
        {
            yield return new WaitForSecondsRealtime(1.0f);
            halfSecondsChoice = 5f; setupMode = GGOMatchMode.Exhibition; playerTeamIdChoice = "chizu"; opponentTeamIdChoice = "baiyasi";
            var home = db.Team("chizu"); starters.Clear(); if (home != null) for (int i = 0; i < home.playerIds.Count && i < 5; i++) starters.Add(home.playerIds[i]);
            previewFormationId = "chizu_diamond"; StartMatchFromSetup(); yield return new WaitForSecondsRealtime(0.5f);
            for (int m = 0; m < 3; m++)
            {
                int guard = 0;
                while (engine != null && guard++ < 300)
                {
                    if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); yield return new WaitForSecondsRealtime(0.2f); continue; }
                    if (engine.Stage == GGOStage.FullTime) break;
                    yield return new WaitForSecondsRealtime(0.1f);
                }
                yield return new WaitForSecondsRealtime(0.3f);
                LogPerfStep($"match_{m + 1}", $"avgMs={perfMonitor.averageMs:0.00} maxMs={perfMonitor.maxMs:0.00} samples={perfMonitor.sampleCount} steadyAvgMs={perfMonitor.steadyAverageMs:0.00} steadyMaxMs={perfMonitor.steadyMaxMs:0.00} steadySamples={perfMonitor.steadySamples} hitches={perfMonitor.hitchCount} spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount} gcDelta={perfMonitor.gcDelta} peakMemMB={perfMonitor.peakMemoryBytes / 1048576f:0.0}");
                if (m < 2) { RestartMatch(); yield return new WaitForSecondsRealtime(0.5f); }
            }
            LogPerfStep("perf_demo_complete", "ok");
            yield return new WaitForSecondsRealtime(0.3f); Application.Quit(0);
        }

        readonly List<string> cameraLog = new List<string>();
        void LogCameraStep(string name, string value)
        {
            string line = $"GGO_CAMERA_DEMO {name} => {value ?? "ok"}";
            cameraLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-camera-smoke.log"), cameraLog, Encoding.UTF8); } catch { }
        }
        /// <summary>V0.5 阶段6 镜头频繁切换专项：比赛中每 0.5s 切换战术/追球/场边镜头，记录帧时间/GC/内存。</summary>
        IEnumerator RunCameraDemo()
        {
            yield return new WaitForSecondsRealtime(1.0f);
            halfSecondsChoice = 30f; setupMode = GGOMatchMode.Exhibition; playerTeamIdChoice = "chizu"; opponentTeamIdChoice = "baiyasi";
            var home = db.Team("chizu"); starters.Clear(); if (home != null) for (int i = 0; i < home.playerIds.Count && i < 5; i++) starters.Add(home.playerIds[i]);
            previewFormationId = "chizu_diamond"; StartMatchFromSetup(); yield return new WaitForSecondsRealtime(0.5f);
            for (int i = 0; i < 12; i++) { if (view != null) view.SetCameraMode(i % 3); yield return new WaitForSecondsRealtime(0.5f); }
            LogCameraStep("camera_switches", $"avgMs={perfMonitor.averageMs:0.00} maxMs={perfMonitor.maxMs:0.00} samples={perfMonitor.sampleCount} steadyAvgMs={perfMonitor.steadyAverageMs:0.00} steadyMaxMs={perfMonitor.steadyMaxMs:0.00} steadySamples={perfMonitor.steadySamples} hitches={perfMonitor.hitchCount} spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount} gcDelta={perfMonitor.gcDelta} peakMemMB={perfMonitor.peakMemoryBytes / 1048576f:0.0}");
            LogCameraStep("camera_demo_complete", "ok");
            yield return new WaitForSecondsRealtime(0.3f); Application.Quit(0);
        }

        /// <summary>V0.5 阶段6 长时性能：单场 2×45s 完整比赛，记录帧时间/GC/内存峰值。</summary>
        IEnumerator RunLongPerfDemo()
        {
            yield return new WaitForSecondsRealtime(1.0f);
            halfSecondsChoice = 45f; setupMode = GGOMatchMode.Exhibition; playerTeamIdChoice = "chizu"; opponentTeamIdChoice = "baiyasi";
            var home = db.Team("chizu"); starters.Clear(); if (home != null) for (int i = 0; i < home.playerIds.Count && i < 5; i++) starters.Add(home.playerIds[i]);
            previewFormationId = "chizu_diamond"; StartMatchFromSetup(); yield return new WaitForSecondsRealtime(0.5f);
            int guard = 0;
            while (engine != null && guard++ < 1600)
            {
                if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); yield return new WaitForSecondsRealtime(0.2f); continue; }
                if (engine.Stage == GGOStage.FullTime) break;
                yield return new WaitForSecondsRealtime(0.1f);
            }
            yield return new WaitForSecondsRealtime(0.3f);
            LogPerfStep("long_match_45", $"avgMs={perfMonitor.averageMs:0.00} maxMs={perfMonitor.maxMs:0.00} samples={perfMonitor.sampleCount} steadyAvgMs={perfMonitor.steadyAverageMs:0.00} steadyMaxMs={perfMonitor.steadyMaxMs:0.00} steadySamples={perfMonitor.steadySamples} hitches={perfMonitor.hitchCount} spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount} gcDelta={perfMonitor.gcDelta} peakMemMB={perfMonitor.peakMemoryBytes / 1048576f:0.0}");
            LogPerfStep("long_perf_complete", "ok");
            yield return new WaitForSecondsRealtime(0.3f); Application.Quit(0);
        }

        /// <summary>V0.5 阶段6 长时性能：单场 2×90s 完整比赛，记录帧时间/GC/内存峰值。</summary>
        IEnumerator RunLongPerfDemo90()
        {
            yield return new WaitForSecondsRealtime(1.0f);
            halfSecondsChoice = 90f; setupMode = GGOMatchMode.Exhibition; playerTeamIdChoice = "chizu"; opponentTeamIdChoice = "baiyasi";
            var home = db.Team("chizu"); starters.Clear(); if (home != null) for (int i = 0; i < home.playerIds.Count && i < 5; i++) starters.Add(home.playerIds[i]);
            previewFormationId = "chizu_diamond"; StartMatchFromSetup(); yield return new WaitForSecondsRealtime(0.5f);
            int guard = 0;
            while (engine != null && guard++ < 3000)
            {
                if (engine.Stage == GGOStage.HalfTime) { StartSecondHalf(); yield return new WaitForSecondsRealtime(0.2f); continue; }
                if (engine.Stage == GGOStage.FullTime) break;
                yield return new WaitForSecondsRealtime(0.1f);
            }
            yield return new WaitForSecondsRealtime(0.3f);
            LogPerfStep("long_match_90", $"avgMs={perfMonitor.averageMs:0.00} maxMs={perfMonitor.maxMs:0.00} samples={perfMonitor.sampleCount} steadyAvgMs={perfMonitor.steadyAverageMs:0.00} steadyMaxMs={perfMonitor.steadyMaxMs:0.00} steadySamples={perfMonitor.steadySamples} hitches={perfMonitor.hitchCount} spikes={perfMonitor.spikeCount} spikeGc={perfMonitor.spikeWithGcCount} gcDelta={perfMonitor.gcDelta} peakMemMB={perfMonitor.peakMemoryBytes / 1048576f:0.0}");
            LogPerfStep("long_perf90_complete", "ok");
            yield return new WaitForSecondsRealtime(0.3f); Application.Quit(0);
        }

        readonly List<string> teamLog = new List<string>();
        void LogTeamStep(string name, string value)
        {
            string line = $"GGO_TEAM {name} => {value ?? "ok"}";
            teamLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-team-smoke.log"), teamLog, Encoding.UTF8); } catch { }
        }

        /// <summary>V0.3 多球队实机演示：球队选择界面、森巴/三狮部署、森巴 vs 三狮、三狮 vs 森巴、锁定球队展示。</summary>
        IEnumerator RunTeamDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-team-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            if (captureEnabled) yield return Capture(shotDir, "01-setup-chizu.png");
            ShowTeamSelectOverlay(false); yield return new WaitForSecondsRealtime(0.45f);
            if (captureEnabled) yield return Capture(shotDir, "02-team-select.png");
            LogTeamStep("team_select_overlay", db.teams.Count == 15 && db.teams.FindAll(t => t.isUnlocked).Count == 15 && db.teams.FindAll(t => !t.isUnlocked).Count == 0 ? "ok" : "fail");
            SelectPlayerTeam("samba"); yield return new WaitForSecondsRealtime(0.55f);
            LogTeamStep("select_samba", playerTeamIdChoice == "samba" && starters.Count == 5 && starters.TrueForAll(id => db.Card(id)?.teamId == "samba") && previewFormationId == "samba_siege" ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "03-setup-samba.png");
            ShowTeamSelectOverlay(true); yield return new WaitForSecondsRealtime(0.45f);
            if (captureEnabled) yield return Capture(shotDir, "04-opponent-select.png");
            SelectOpponentTeam("lions"); yield return new WaitForSecondsRealtime(0.55f);
            LogTeamStep("select_lions_opponent", opponentTeamIdChoice == "lions" ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "05-setup-samba-vs-lions.png");
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.4f);
            LogTeamStep("match_samba_vs_lions", engine != null && engine.Teams[0].def.teamId == "samba" && engine.Teams[1].def.teamId == "lions" && engine.Teams[0].players.Count == 5 && engine.Teams[1].players.Count == 5 && engine.Teams[0].formation.formationId == "samba_siege" ? "ok" : "fail");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "06-match-samba-vs-lions.png"); }
            yield return new WaitForSecondsRealtime(1.8f);
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "07-match-samba-action.png"); }
            BackToSetup(); yield return new WaitForSecondsRealtime(0.55f);
            ShowTeamSelectOverlay(false); yield return new WaitForSecondsRealtime(0.35f);
            SelectPlayerTeam("lions"); yield return new WaitForSecondsRealtime(0.55f);
            ShowTeamSelectOverlay(true); yield return new WaitForSecondsRealtime(0.35f);
            SelectOpponentTeam("samba"); yield return new WaitForSecondsRealtime(0.55f);
            LogTeamStep("select_lions_vs_samba", playerTeamIdChoice == "lions" && opponentTeamIdChoice == "samba" && starters.TrueForAll(id => db.Card(id)?.teamId == "lions") && previewFormationId == "lions_lunar_siege" ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "08-setup-lions-vs-samba.png");
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.4f);
            LogTeamStep("match_lions_vs_samba", engine != null && engine.Teams[0].def.teamId == "lions" && engine.Teams[1].def.teamId == "samba" && engine.Teams[0].players.Count == 5 && engine.Teams[1].players.Count == 5 ? "ok" : "fail");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "09-match-lions-vs-samba.png"); }
            yield return new WaitForSecondsRealtime(1.5f);
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "10-match-lions-action.png"); }
            BackToSetup(); yield return new WaitForSecondsRealtime(0.55f);
            ShowTeamSelectOverlay(false); yield return new WaitForSecondsRealtime(0.45f);
            if (captureEnabled) yield return Capture(shotDir, "11-team-select-locked.png");
            LogTeamStep("locked_teams_displayed", db.teams.FindAll(t => !t.isUnlocked).Count == 0 ? "ok" : "fail");
            CloseTeamSelect();
            LogTeamStep("team_demo_complete", "ok");
            if (captureEnabled) { yield return new WaitForSecondsRealtime(0.4f); Application.Quit(0); }
        }

        readonly List<string> controlLog = new List<string>();
        void LogControlStep(string name, string value)
        {
            string line = $"GGO_CONTROL {name} => {value ?? "ok"}";
            controlLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-control-smoke.log"), controlLog, Encoding.UTF8); } catch { }
        }

        IEnumerator WaitForTeamPossession(int team, float maxSeconds)
        {
            float t = 0f;
            while (t < maxSeconds && engine != null && engine.Stage == GGOStage.Playing)
            {
                if (engine.PauseReason != null) { yield return new WaitForSecondsRealtime(0.08f); t += 0.08f; continue; }
                if (engine.CarrierTeam == team && !string.IsNullOrEmpty(engine.CarrierId))
                {
                    var c = engine.FindPlayer(engine.CarrierId);
                    if (c != null && c.actionLock <= 0.02f && engine.IsOperable(c)) yield break;
                }
                yield return new WaitForSecondsRealtime(0.08f); t += 0.08f;
            }
        }

        /// <summary>V0.2 实机操作演示：真实比赛状态（不使用 DebugGiveBall/DebugPlacePlayer/DebugHoldAll），展示接管、移动、传球、射门、抢断、镜头跟随与释放。</summary>
        IEnumerator RunControlDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-control-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.2f);
            demoInputOverride = false; demoForward = 0f; demoRight = 0f; demoSprint = false;
            SelectTarget(null); ToggleTakeover(); yield return new WaitForSecondsRealtime(0.35f);
            string ctrl0 = engine.ControlledPlayerId;
            LogControlStep("takeover", !string.IsNullOrEmpty(ctrl0) ? "ok:" + ctrl0 : "fail");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "01-control-takeover.png"); }
            var ctrlP = engine.FindPlayer(engine.ControlledPlayerId);
            var startPos = ctrlP != null ? ctrlP.pos : new V2(0f, 0f);
            demoInputOverride = true; demoForward = 1f; demoRight = 0f; demoSprint = false; yield return new WaitForSecondsRealtime(0.65f);
            LogControlStep("move_forward", ctrlP != null && V2.Dist(startPos, ctrlP.pos) > 0.1f && ctrlP.pos.z < startPos.z - 0.05f ? "ok" : $"fail start=({startPos.x:0.00},{startPos.z:0.00}) end=({ctrlP?.pos.x:0.00},{ctrlP?.pos.z:0.00}) dist={(ctrlP != null ? V2.Dist(startPos, ctrlP.pos) : 0f):0.00}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "02-control-move.png"); }
            demoSprint = true; yield return new WaitForSecondsRealtime(0.45f);
            LogControlStep("sprint", ctrlP != null && ctrlP.stamina < 100f ? "ok" : "fail");
            demoForward = 0f; demoRight = 0f; demoSprint = false; demoInputOverride = false; yield return new WaitForSecondsRealtime(0.1f);
            // 真实比赛等待己方球权后接管持球者完成传球/射门
            yield return WaitForTeamPossession(0, 14f);
            if (engine.CarrierTeam == 0 && !string.IsNullOrEmpty(engine.CarrierId))
            {
                string cid = engine.CarrierId; engine.TakeControl(cid); SelectTarget(cid); yield return new WaitForSecondsRealtime(0.25f);
                for (float t = 0f; t < 1.0f && engine.FindPlayer(engine.ControlledPlayerId)?.actionLock > 0.02f; t += 0.05f) yield return new WaitForSecondsRealtime(0.05f);
                if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "03-control-ball.png"); }
                GGOCommandResult pr = null;
                for (int attempt = 0; attempt < 8; attempt++)
                {
                    if (engine.CarrierTeam != 0 || string.IsNullOrEmpty(engine.CarrierId)) yield return WaitForTeamPossession(0, 4f);
                    if (engine.CarrierTeam == 0 && !string.IsNullOrEmpty(engine.CarrierId))
                    {
                        string cidNow = engine.CarrierId;
                        if (engine.ControlledPlayerId != cidNow) { engine.TakeControl(cidNow); SelectTarget(cidNow); }
                        for (float t = 0f; t < 0.8f && engine.FindPlayer(engine.ControlledPlayerId)?.actionLock > 0.02f; t += 0.05f) yield return new WaitForSecondsRealtime(0.05f);
                        pr = engine.PlayerPass(engine.PlayerMoveX, engine.PlayerMoveZ);
                        if (pr.ok) break;
                    }
                    yield return new WaitForSecondsRealtime(0.12f);
                }
                yield return new WaitForSecondsRealtime(0.35f);
                LogControlStep("player_pass", pr.ok ? "ok:" + pr.understood : "fail:" + pr.reason);
                if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "04-control-pass.png"); }
                GGOCommandResult sr = null;
                for (int attempt = 0; attempt < 8; attempt++)
                {
                    if (engine.CarrierTeam != 0 || string.IsNullOrEmpty(engine.CarrierId)) yield return WaitForTeamPossession(0, 4f);
                    if (engine.CarrierTeam == 0 && !string.IsNullOrEmpty(engine.CarrierId))
                    {
                        string sid = engine.CarrierId;
                        if (engine.ControlledPlayerId != sid) { engine.TakeControl(sid); SelectTarget(sid); }
                        for (float t = 0f; t < 0.8f && engine.FindPlayer(engine.ControlledPlayerId)?.actionLock > 0.02f; t += 0.05f) yield return new WaitForSecondsRealtime(0.05f);
                        sr = engine.PlayerShoot(engine.PlayerMoveX, engine.PlayerMoveZ, 0.85f);
                        if (sr.ok) break;
                    }
                    yield return new WaitForSecondsRealtime(0.12f);
                }
                yield return new WaitForSecondsRealtime(0.12f);
                LogControlStep("player_shoot", sr != null && sr.ok ? "ok:" + sr.understood : "fail:" + (sr != null ? sr.reason : "no_team_possession"));
                if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "05-control-shoot.png"); }
            }
            else LogControlStep("player_pass", "skip:no_team_possession");
            // 追球转播跟随接管球员
            if (engine.ControlledPlayerId == null && engine.CarrierTeam == 0 && !string.IsNullOrEmpty(engine.CarrierId)) { engine.TakeControl(engine.CarrierId); SelectTarget(engine.CarrierId); }
            view.SetCameraMode(1); view.FollowControlled = true; yield return new WaitForSecondsRealtime(0.9f);
            LogControlStep("follow_camera", engine.ControlledPlayerId != null ? "ok:" + engine.ControlledPlayerId : "skip:no_control");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "06-control-follow.png"); }
            view.SetCameraMode(0); yield return new WaitForSecondsRealtime(0.4f);
            // 真实比赛等待对方持球后接管最近防守者并主动抢断（最多重试 3 次，避免对方在追击途中丢球）
            string tackleResult = "skip:no_opponent_possession";
            for (int attempt = 0; attempt < 10 && !tackleResult.StartsWith("ok"); attempt++)
            {
                yield return WaitForLive();
                yield return WaitForTeamPossession(1, 6f);
                if (engine.CarrierTeam != 1 || string.IsNullOrEmpty(engine.CarrierId)) continue;
                var carrierNow = engine.FindPlayer(engine.CarrierId);
                if (carrierNow == null || carrierNow.IsKeeper) { yield return new WaitForSecondsRealtime(0.35f); continue; }
                // 选择最接近持球者未来位置的可操作己方球员（优先球门侧/前方拦截，而不是只按当前最近）。
                var own = new List<GGOPlayerRuntime>();
                foreach (var q in engine.Teams[0].players) if (!q.IsKeeper && q.isOnField && engine.IsOperable(q)) own.Add(q);
                V2 future = carrierNow.pos + carrierNow.vel * 0.25f;
                own.Sort((a, b) => V2.Dist(a.pos, future).CompareTo(V2.Dist(b.pos, future)));
                string rec = own.Count > 0 ? own[0].Id : engine.RecommendSwitchId();
                engine.TakeControl(rec); SelectTarget(rec); yield return new WaitForSecondsRealtime(0.12f);
                if (engine.ControlledPlayerId != rec) continue;
                for (float t = 0f; t < 0.5f && engine.FindPlayer(engine.ControlledPlayerId)?.actionLock > 0.02f; t += 0.05f) yield return new WaitForSecondsRealtime(0.05f);
                bool inRange = false;
                for (float t = 0f; t < 4.8f; t += 0.06f)
                {
                    if (engine.PauseReason != null) break;
                    if (engine.CarrierTeam != 1 || string.IsNullOrEmpty(engine.CarrierId)) break;
                    var p = engine.FindPlayer(engine.ControlledPlayerId); var c = engine.FindPlayer(engine.CarrierId);
                    if (p == null || c == null) break;
                    var d = c.pos - p.pos; float dist = d.Length; float range = engine.Arena.TackleRange + p.tackleRangeBonus;
                    if (dist <= range * 0.95f) { inRange = true; break; }
                    var dir = d.Normalized;
                    Vector3 cf = view.Cam.transform.forward; cf.y = 0f; cf.Normalize();
                    Vector3 cr = view.Cam.transform.right; cr.y = 0f; cr.Normalize();
                    demoInputOverride = true; demoForward = dir.x * cf.x + dir.z * cf.z; demoRight = dir.x * cr.x + dir.z * cr.z; demoSprint = true;
                    yield return new WaitForSecondsRealtime(0.06f);
                }
                demoForward = 0f; demoRight = 0f; demoSprint = false; demoInputOverride = false; yield return new WaitForSecondsRealtime(0.05f);
                if (!inRange) { tackleResult = "retry:out_of_range"; continue; }
                var tr = engine.PlayerTackle(); yield return new WaitForSecondsRealtime(0.2f);
                bool tackleWon = tr.ok && tr.understood != null && tr.understood.Contains("抢断成功");
                tackleResult = tackleWon ? "ok:" + tr.understood : "retry:" + (tr.ok ? tr.understood : tr.reason);
                if (tackleWon && captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "07-control-tackle.png"); }
                if (!tackleWon) yield return new WaitForSecondsRealtime(0.65f);
            }
            LogControlStep("player_tackle", tackleResult);
            var rel = engine.ReleaseControl("演示结束释放"); yield return new WaitForSecondsRealtime(0.35f);
            demoInputOverride = false; demoForward = 0f; demoRight = 0f; demoSprint = false;
            LogControlStep("release_ai", rel.ok && engine.ControlledPlayerId == null ? "ok" : "fail");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "08-control-release.png"); }
            LogControlStep("control_demo_complete", "ok");
            if (captureEnabled) { yield return new WaitForSecondsRealtime(0.4f); Application.Quit(0); }
        }

        readonly List<string> featureLog = new List<string>();
        void LogFeatureStep(string name, string value)
        {
            string line = $"GGO_FEATURE {name} => {value ?? "ok"}";
            featureLog.Add(line); Debug.Log(line);
            try { Directory.CreateDirectory(ArtifactsDir()); File.WriteAllLines(Path.Combine(ArtifactsDir(), "unity-feature-smoke.log"), featureLog, Encoding.UTF8); } catch { }
        }

        /// <summary>补充资料/新机制实机演示：杨聪+战盾（神盾/逆转传球/信心）、战中换人、眼镜蛇盘球/魔蛇射球、战箱库、自由练习 5v1。</summary>
        IEnumerator RunFeatureDemo()
        {
            string shotDir = Path.Combine(ArtifactsDir(), "unity-feature-shots"); Directory.CreateDirectory(shotDir);
            yield return new WaitForSecondsRealtime(1.2f);
            // 1) 部署：选择杨聪、战盾进入首发
            leaderIdChoice = "yang_cong"; selectedRosterCardId = "chizu_shield"; RebuildSetup(); yield return new WaitForSecondsRealtime(0.5f);
            if (captureEnabled) yield return Capture(shotDir, "01-setup-yangcong-shield.png");
            LogFeatureStep("leader_yang_cong_selectable", db.Leader("yang_cong") != null && db.Leader("yang_cong").confidenceMechanic ? "ok" : "fail");
            ShowBoxLibrary(); yield return new WaitForSecondsRealtime(0.4f);
            if (captureEnabled) yield return Capture(shotDir, "02-box-library.png");
            LogFeatureStep("box_library", boxLibraryRoot != null && db.Card("chizu_shield").boxId == "GGO_BOX_CHIZU_SHIELD" && db.Card("baiyasi_cobra").jerseyNumber == 6 && db.Card("baiyasi_cobra").jerseyNumberText == "6" && db.Card("baiyasi_cobra").numberStatus.Contains("固定6") ? "ok" : "fail");
            if (boxLibraryRoot != null) { Destroy(boxLibraryRoot.gameObject); boxLibraryRoot = null; }
            ToggleRoster("chizu_shadow"); yield return new WaitForSecondsRealtime(0.25f);
            ToggleRoster("chizu_shield"); yield return new WaitForSecondsRealtime(0.35f);
            LogFeatureStep("shield_starter_configured", starters.Contains("chizu_shield") && !starters.Contains("chizu_shadow") && starters.Count == 5 ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "03-setup-shield-starter.png");
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.2f);
            LogFeatureStep("match_yang_cong_confidence", engine.ActiveLeader.leaderId == "yang_cong" && engine.HumanMachine.ConfidenceMechanic && engine.HumanMachine.Confidence >= 45f ? $"ok confidence={engine.HumanMachine.Confidence:0.0}" : $"fail leader={engine.ActiveLeader.leaderId} mech={engine.HumanMachine.ConfidenceMechanic} confidence={engine.HumanMachine.Confidence:0.0}");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "04-match-yang-cong.png"); }
            if (captureEnabled)
            {
                view.SetCameraMode(1); yield return new WaitForSecondsRealtime(0.9f); yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "04b-follow-camera.png");
                view.SetCameraMode(2); yield return new WaitForSecondsRealtime(0.9f); yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "04c-side-camera.png");
                view.SetCameraMode(0); yield return new WaitForSecondsRealtime(0.6f);
            }
            // 2) 神盾：对方射门在途时释放
            yield return WaitForLive();
            engine.DebugPlacePlayer("chizu_titan", 0.6f, 0.5f); engine.DebugPlacePlayer("chizu_dynamo", 0.8f, -0.4f); engine.DebugPlacePlayer("chizu_satellite", 0.9f, 0.3f); engine.DebugPlacePlayer("chizu_myth", 0.9f, -0.2f);
            engine.DebugGiveBall("baiyasi_cobra", -1.25f, 0.05f, 80f); var cobraF = engine.FindPlayer("baiyasi_cobra"); engine.ExecuteShot(cobraF, false, null, null);
            SelectTarget("chizu_shield"); yield return null;
            var shieldSkills = engine.Skills.SkillsForPlayer("chizu_shield"); int dsIdx = shieldSkills.FindIndex(s => s.skillId == "divine_shield"); if (dsIdx >= 0) selectedSkillIndex = dsIdx;
            CastSelectedSkill(); yield return new WaitForSecondsRealtime(0.08f);
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "05-shield-cast.png"); }
            yield return new WaitForSecondsRealtime(0.55f);
            bool shieldSaved = engine.Events.Exists(ev => ev.type == "save" && ev.skillId == "divine_shield"); bool shieldFailed = engine.Events.Exists(ev => ev.type == "shieldFail");
            LogFeatureStep("divine_shield_outcome", (shieldSaved || shieldFailed) ? $"ok saved={shieldSaved} failed={shieldFailed} confidence={engine.HumanMachine.Confidence:0.0}" : "fail");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "06-shield-outcome.png"); }
            // 3) 逆转传球
            yield return WaitForLive(); engine.DebugHoldAll(false);
            engine.DebugGiveBall("chizu_shield", -1.7f, 0f, 80f); SelectTarget("chizu_shield"); yield return null;
            var ss2 = engine.Skills.SkillsForPlayer("chizu_shield"); int rpIdx = ss2.FindIndex(s => s.skillId == "reverse_pass"); if (rpIdx >= 0) selectedSkillIndex = rpIdx;
            CastSelectedSkill(); yield return new WaitForSecondsRealtime(0.25f);
            LogFeatureStep("reverse_pass_cast", engine.Events.Exists(ev => ev.type == "pass" && ev.skillId == "reverse_pass") ? "ok" : "fail:" + (engine.GetSkillEligibility("chizu_shield", "reverse_pass") ?? "no pass event"));
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "07-reverse-pass.png"); }
            // 4) 战中换人
            yield return WaitForLive(); engine.DebugHoldAll(false); OpenSubOverlay(); yield return new WaitForSecondsRealtime(0.25f);
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "08-sub-overlay.png"); }
            subOutId = "chizu_myth"; subInId = "chizu_swift"; BuildSubOverlay(); yield return new WaitForSecondsRealtime(0.15f); ConfirmSub(); yield return new WaitForSecondsRealtime(0.35f);
            LogFeatureStep("mid_match_substitution", engine.Teams[0].players.Exists(p => p.Id == "chizu_swift") && !engine.Teams[0].players.Exists(p => p.Id == "chizu_myth") && engine.Events.Exists(ev => ev.type == "substitution") ? "ok" : "fail");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "09-after-substitution.png"); }
            // 5) 眼镜蛇盘球 / 魔蛇射球（柏亚斯）
            yield return WaitForLive(); engine.DebugHoldAll(false);
            engine.DebugGiveBall("baiyasi_cobra", 0.4f, 0.05f, 90f); var rCobraD = engine.CastSkill(1, "baiyasi_cobra", "cobra_dribble"); yield return new WaitForSecondsRealtime(0.15f);
            LogFeatureStep("cobra_dribble", rCobraD.ok && engine.FindPlayer("baiyasi_cobra").activeDribble != null && engine.FindPlayer("baiyasi_cobra").activeDribble.skillId == "cobra_dribble" ? "ok" : "fail:" + rCobraD.reason);
            engine.DebugGiveBall("baiyasi_cobra", 0.4f, 0.05f, 90f); var rCobraS = engine.CastSkill(1, "baiyasi_cobra", "cobra_shot"); yield return new WaitForSecondsRealtime(0.22f);
            LogFeatureStep("cobra_shot", rCobraS.ok && engine.ActiveShot != null && engine.ActiveShot.skillId == "cobra_shot" && Mathf.Abs(engine.Ball.spin) > 0.5f ? "ok" : "fail:" + rCobraS.reason);
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "10-cobra-shot.png"); }
            // 6) 自由练习 5v1
            yield return WaitForLive(); BackToSetup(); yield return new WaitForSecondsRealtime(0.5f);
            setupMode = GGOMatchMode.Practice; RebuildSetup(); yield return new WaitForSecondsRealtime(0.35f);
            if (captureEnabled) yield return Capture(shotDir, "11-setup-practice.png");
            StartMatchFromSetup(); yield return new WaitForSecondsRealtime(1.2f);
            LogFeatureStep("practice_5v1", engine.Config.mode == GGOMatchMode.Practice && engine.Teams[0].players.Count == 5 && engine.Teams[1].players.Count == 1 && engine.Teams[1].players[0].IsKeeper ? "ok" : "fail");
            if (captureEnabled) { yield return new WaitForEndOfFrame(); yield return Capture(shotDir, "12-practice-5v1.png"); }
            yield return new WaitForSecondsRealtime(1.5f); ResetPractice(); yield return new WaitForSecondsRealtime(0.8f);
            LogFeatureStep("practice_reset", engine.Stage == GGOStage.Playing && engine.Config.mode == GGOMatchMode.Practice && engine.Teams[1].players.Count == 1 ? "ok" : "fail");
            EndPractice(); yield return new WaitForSecondsRealtime(0.6f); RefreshGameUi(); yield return new WaitForEndOfFrame();
            LogFeatureStep("practice_end_report", engine.Stage == GGOStage.FullTime && engine.Summary != null && engine.Summary.players.Count == 6 ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "13-practice-report.png");
            // 回归：训练结算后直接重置练习，确认姓名牌仍显示（防止旧 reportRoot 引用导致隐藏）
            ResetPractice(); yield return new WaitForSecondsRealtime(0.8f); RefreshGameUi(); yield return new WaitForEndOfFrame();
            LogFeatureStep("practice_reset_after_report_nameplates", engine.Stage == GGOStage.Playing && nameplateRoot != null && nameplateRoot.gameObject.activeSelf && nameplateTexts.Count >= 6 ? "ok" : "fail");
            if (captureEnabled) yield return Capture(shotDir, "14-practice-reset-nameplates.png");
            LogFeatureStep("feature_demo_complete", "ok");
            if (captureEnabled) { yield return new WaitForSecondsRealtime(0.4f); Application.Quit(0); }
        }

        bool captureEnabled => Array.Exists(Environment.GetCommandLineArgs(), a => a == "-capture");

        IEnumerator WaitForLive(int maxTicks = 200)
        {
            int guard = 0; while (engine != null && engine.PauseReason != null && guard++ < maxTicks) yield return new WaitForSecondsRealtime(0.05f);
        }

        IEnumerator Capture(string dir, string file)
        {
            yield return new WaitForEndOfFrame();
            string path = Path.Combine(dir, file);
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForSecondsRealtime(0.15f);
            Debug.Log("GGO_CAPTURE " + path);
        }

        GameObject FindDeep(Transform root, string name)
        {
            foreach (Transform t in root) { if (t.name == name) return t.gameObject; var r = FindDeep(t, name); if (r != null) return r; }
            return null;
        }

        readonly List<string> autoLog = new List<string>();
        void LogAutoStep(string name, string value)
        {
            string line = $"GGO_AUTO {name} => {value ?? "ok"}";
            autoLog.Add(line); Debug.Log(line);
            try
            {
                string dir = ArtifactsDir(); Directory.CreateDirectory(dir);
                File.WriteAllLines(Path.Combine(dir, "unity-runtime-smoke.log"), autoLog, Encoding.UTF8);
            }
            catch { }
        }
    }
}
