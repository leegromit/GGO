using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GGO
{
    /// <summary>
    /// Unity 3D 呈现层：4.0×1.5×0.70m 科技战台、掌上微型 GGO 机器人、战箱插槽、足球、绝招/战阵/人机合一 VFX 与镜头。
    /// 只读引擎状态 + 消费事件，不参与规则判定。
    /// </summary>
    public class GGOView : MonoBehaviour
    {
        public const float ScaleM = 1f;
        public GGOArenaConfig Arena;
        public float L = 4.35f, W = 2.85f, GoalW = 0.70f, GoalH = 0.50f, GoalD = 0.45f;
        public Camera Cam;
        public RenderTexture PreviewRT;
        Camera previewCam;
        public Transform ArenaRoot, RobotsRoot, VfxRoot;
        public Transform BallTf;
        MeshRenderer ballMesh;
        TrailRenderer ballTrail;
        Light ballLight;
        public int CameraMode = 0;
        public bool FollowControlled = true;
        float camTheta, camPhi, shake;
        Vector3 camPos, camTarget, camBasePos, camBaseTarget;
        float camFov = 38f;
        GGOConfigDatabase db;
        GGOMatchEngine engine;
        readonly Dictionary<string, RobotView> robots = new Dictionary<string, RobotView>();
        readonly List<BoxView> boxes = new List<BoxView>();
        Transform[] slotsTeam0 = new Transform[5];
        Transform[] slotsTeam1 = new Transform[5];
        Transform selectRing, activeAura;
        Transform[] auras = new Transform[10];
        public string SelectedPlayerId;
        public float SelectedHue;
        float lastSkillFxAt = -10f;
        float lowFxBlend;
        readonly List<Particle> particles = new List<Particle>();
        readonly Stack<Particle> particlePool = new Stack<Particle>();
        readonly List<RingFx> rings = new List<RingFx>();
        readonly Stack<RingFx> ringPool = new Stack<RingFx>();
        readonly Stack<FlareFx> flarePool = new Stack<FlareFx>();
        readonly List<FlareFx> flares = new List<FlareFx>();
        Transform fxRoot;
        Material particleMatWhite, ringMat;
        Texture2D ringTex;
        Material glassMat, pitchMat, metalMat, goldMat, cyanMat, darkMat;
        Font labelFont;
        public bool HighFx = true;
        readonly Dictionary<string, Color> playerAccent = new Dictionary<string, Color>
        {
            { "chizu_myth", new Color(1f, 0.38f, 0.12f) }, { "chizu_dynamo", new Color(0.25f, 0.65f, 1f) }, { "chizu_satellite", new Color(1f, 0.35f, 0.75f) },
            { "chizu_titan", new Color(0.45f, 0.85f, 0.6f) }, { "chizu_swift", new Color(0.75f, 1f, 0.25f) }, { "chizu_shadow", new Color(0.72f, 0.45f, 1f) },
            { "chizu_shield", new Color(0.2f, 0.9f, 0.85f) }, { "baiyasi_shadow", new Color(0.72f, 0.5f, 1f) }, { "baiyasi_dynamo", new Color(0.45f, 0.55f, 1f) },
            { "baiyasi_cobra", new Color(1f, 0.35f, 0.6f) }, { "baiyasi_wildhorse", new Color(0.9f, 0.65f, 0.35f) }, { "baiyasi_glider", new Color(0.65f, 0.8f, 0.9f) },
            { "samba_wuji", new Color(1f, 0.82f, 0.2f) }, { "samba_gangtie", new Color(0.35f, 0.85f, 0.55f) }, { "samba_feisha", new Color(0.95f, 0.7f, 0.35f) },
            { "samba_shengjilong", new Color(0.3f, 0.8f, 0.95f) }, { "samba_longjuan", new Color(0.9f, 0.9f, 0.55f) },
            { "lions_shihou", new Color(0.95f, 0.3f, 0.3f) }, { "lions_xinyue", new Color(0.85f, 0.9f, 1f) }, { "lions_chuanyunjian", new Color(0.55f, 0.75f, 1f) },
            { "lions_chengbao", new Color(0.8f, 0.65f, 0.45f) }, { "lions_jintang", new Color(1f, 0.85f, 0.45f) },
            { "tango_core", new Color(0.55f, 0.75f, 1f) }, { "tango_jiandao", new Color(0.75f, 0.85f, 1f) }, { "tango_shujian", new Color(0.45f, 0.65f, 0.95f) },
            { "tango_tengman", new Color(0.65f, 0.7f, 0.95f) }, { "tango_jingji", new Color(0.9f, 0.9f, 1f) },
            { "flying_bird_hayabusa", new Color(0.95f, 0.95f, 1f) }, { "flying_bird_yingzhua", new Color(1f, 0.55f, 0.45f) }, { "flying_bird_fenghuang", new Color(1f, 0.75f, 0.35f) },
            { "flying_bird_tianhuo", new Color(1f, 0.45f, 0.35f) }, { "flying_bird_tieyu", new Color(0.8f, 0.85f, 0.95f) },
            { "doha_dianji", new Color(1f, 0.85f, 0.35f) }, { "doha_qingshi", new Color(0.55f, 0.85f, 0.75f) }, { "doha_hanlei", new Color(1f, 0.65f, 0.3f) },
            { "doha_huoyan", new Color(1f, 0.45f, 0.25f) }, { "doha_dongjie", new Color(0.65f, 0.85f, 1f) },
            { "shura_fuke", new Color(0.75f, 0.45f, 1f) }, { "shura_clone_satellite", new Color(0.9f, 0.35f, 0.75f) }, { "shura_clone_dynamo", new Color(0.35f, 0.65f, 1f) },
            { "shura_clone_titan", new Color(0.45f, 0.85f, 0.6f) }, { "shura_clone_shadow", new Color(0.72f, 0.45f, 1f) }, { "shura_clone_swift", new Color(0.75f, 1f, 0.25f) },
            { "shura_clone_shield", new Color(0.2f, 0.9f, 0.85f) },
            { "shen_dun_air_boss", new Color(0.3f, 0.9f, 1f) }, { "shen_dun_block", new Color(0.65f, 0.85f, 0.95f) }, { "shen_dun_intercept", new Color(0.45f, 0.75f, 0.9f) },
            { "shen_dun_yujun", new Color(0.55f, 0.8f, 0.95f) }, { "shen_dun_break", new Color(0.5f, 0.7f, 0.9f) },
            { "yiqing_leiting", new Color(0.35f, 0.65f, 1f) }, { "yiqing_tianwang", new Color(0.45f, 0.8f, 1f) }, { "yiqing_xuanfeng", new Color(0.55f, 0.75f, 1f) },
            { "yiqing_xunlei", new Color(0.65f, 0.85f, 1f) }, { "yiqing_fanshe", new Color(0.8f, 0.9f, 1f) },
            { "phantom_huoshi", new Color(1f, 0.55f, 0.3f) }, { "phantom_huohua", new Color(1f, 0.75f, 0.35f) }, { "phantom_hongzha", new Color(0.75f, 0.45f, 0.85f) },
            { "phantom_huihuai", new Color(0.65f, 0.4f, 0.8f) }, { "phantom_wushi", new Color(0.85f, 0.75f, 1f) },
            { "wheel_fuke", new Color(0.35f, 0.85f, 0.75f) }, { "wheel_lieying", new Color(0.55f, 0.9f, 0.65f) }, { "wheel_shentou", new Color(0.45f, 0.8f, 0.85f) },
            { "wheel_zhanfu", new Color(0.65f, 0.75f, 0.85f) }, { "wheel_tiemian", new Color(0.8f, 0.85f, 0.9f) },
            { "wolf_zhongpao", new Color(0.55f, 0.65f, 0.75f) }, { "wolf_siling", new Color(0.7f, 0.75f, 0.55f) }, { "wolf_daodan", new Color(0.65f, 0.7f, 0.8f) },
            { "wolf_yulei", new Color(0.45f, 0.65f, 0.75f) }, { "wolf_leida", new Color(0.75f, 0.8f, 0.85f) },
            { "hornet_chongfeng", new Color(1f, 0.85f, 0.2f) }, { "hornet_lengfeng", new Color(1f, 0.75f, 0.25f) }, { "hornet_pofeng", new Color(1f, 0.9f, 0.35f) },
            { "hornet_cizhen", new Color(0.85f, 0.7f, 0.25f) }, { "hornet_fengchao", new Color(0.95f, 0.85f, 0.45f) },
            { "demon_heidi", new Color(0.85f, 0.2f, 0.35f) }, { "demon_jianmie", new Color(0.65f, 0.25f, 0.45f) }, { "demon_baopo", new Color(0.9f, 0.35f, 0.5f) },
            { "demon_pohuai", new Color(0.55f, 0.2f, 0.35f) }, { "demon_gaishitaibao", new Color(0.75f, 0.3f, 0.45f) }
        };

        class RobotView
        {
            public GameObject root; public Transform body, head, wheelL, wheelR, bob; public TextMesh label; public MeshRenderer core; public Light glow;
            public Material accentMat, glowMat; public Vector3 lastPos; public float heading; public float spin;
            public List<Renderer> renderers = new List<Renderer>(); public float baseY; public Color color;
        }
        class BoxView
        {
            public string playerId; public int slot; public int team; public GameObject root; public GameObject boxObj; public MeshRenderer led; public TextMesh numberTf; public Material ledMat, boxMat;
            public bool inserted; public float yOffset; public float animT = -1f; public bool animating;
        }
        class Particle { public GameObject go; public Transform tf; public Vector3 vel; public float life, maxLife, gravity, drag, startScale, endScale; public Color color; }
        class RingFx { public GameObject go; public Transform tf; public Material mat; public float life, maxLife, r0, r1; public Color color; public bool vertical; }
        class FlareFx { public GameObject go; public Light light; public float life, maxLife, intensity; }

        // ---------- 材质/颜色工具 ----------
        public static Color Hex(string hex, float a = 1f)
        {
            if (string.IsNullOrEmpty(hex)) return Color.white;
            ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out var c);
            c.a = a; return c;
        }
        public static Material Std(Color c, float metal = 0.25f, float gloss = 0.55f, Color? emission = null, float emiss = 1f)
        {
            var m = new Material(Shader.Find("Standard") ?? Shader.Find("Sprites/Default"));
            m.color = c; m.SetFloat("_Metallic", metal); m.SetFloat("_Glossiness", gloss);
            if (emission.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emission.Value * emiss); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
            return m;
        }
        public static Material Unlit(Color c)
        {
            var m = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Standard")); m.color = c; return m;
        }
        public static Material AlphaStd(Color c, Color? emission = null, float emiss = 1f)
        {
            var m = Std(c, 0.1f, 0.6f, emission, emiss);
            m.SetFloat("_Mode", 3f); m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON"); m.EnableKeyword("_ALPHABLEND_ON"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON"); m.renderQueue = 3000;
            return m;
        }

        static GameObject Prim(PrimitiveType type, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, Quaternion? rot = null, string name = null)
        {
            var go = GameObject.CreatePrimitive(type);
            var col = go.GetComponent<Collider>(); if (col != null) Destroy(col);
            go.name = name ?? (type + "_part");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos; go.transform.localRotation = rot ?? Quaternion.identity; go.transform.localScale = localScale;
            var r = go.GetComponent<Renderer>(); if (r != null) { r.material = mat; r.shadowCastingMode = ShadowCastingMode.On; r.receiveShadows = true; }
            return go;
        }

        // ---------- 构建 ----------
        public void Build(GGOConfigDatabase database)
        {
            db = database;
            var swBuild = System.Diagnostics.Stopwatch.StartNew(); // V0.7.12：GGOView.Build 子阶段耗时定位（仅日志）
            Arena = Resources.Load<GGOArenaConfig>("GGOArenaConfig") ?? GGOArenaConfig.CreateDefault();
            L = Arena.ContainmentHalfL; W = Arena.ContainmentHalfW; GoalW = Arena.GoalHalfWidth; GoalH = Arena.GoalHeight; GoalD = Arena.GoalDepth;
            labelFont = null;
            try { labelFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei" }, 48); } catch { }
            gameObject.name = "GGOView";
            ArenaRoot = new GameObject("Arena").transform; ArenaRoot.SetParent(transform, false);
            RobotsRoot = new GameObject("Robots").transform; RobotsRoot.SetParent(transform, false);
            VfxRoot = new GameObject("VFX").transform; VfxRoot.SetParent(transform, false);
            fxRoot = new GameObject("FxPool").transform; fxRoot.SetParent(transform, false);

            metalMat = Std(new Color(0.09f, 0.11f, 0.13f), 0.85f, 0.62f);
            darkMat = Std(new Color(0.035f, 0.045f, 0.055f), 0.6f, 0.5f);
            goldMat = Std(new Color(1f, 0.74f, 0.36f), 0.3f, 0.55f, new Color(1f, 0.62f, 0.25f), 2.6f);
            cyanMat = Std(new Color(0.25f, 0.85f, 0.95f), 0.2f, 0.6f, new Color(0.2f, 0.8f, 0.95f), 2.4f);
            glassMat = AlphaStd(new Color(0.45f, 0.9f, 1f, 0.085f), new Color(0.2f, 0.7f, 0.9f), 0.3f);
            ringTex = MakeRingTexture();
            Debug.Log($"GGO_VIEW_BUILD_PHASE materialsRingTex ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();

            BuildEnvironment();
            Debug.Log($"GGO_VIEW_BUILD_PHASE environment ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
            BuildArena();
            Debug.Log($"GGO_VIEW_BUILD_PHASE arena ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
            BuildPitch();
            Debug.Log($"GGO_VIEW_BUILD_PHASE pitch ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
            BuildGoals();
            Debug.Log($"GGO_VIEW_BUILD_PHASE goals ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
            BuildBoxes();
            Debug.Log($"GGO_VIEW_BUILD_PHASE boxes ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
            BuildBall();
            Debug.Log($"GGO_VIEW_BUILD_PHASE ball ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
            BuildPools();
            Debug.Log($"GGO_VIEW_BUILD_PHASE pools ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
            SetupCamera();
            SetupPreviewCamera();
            UpdateCamera(0.5f, true);
            Debug.Log($"GGO_VIEW_BUILD_PHASE cameras ms={swBuild.ElapsedMilliseconds}"); swBuild.Restart();
        }

        void BuildEnvironment()
        {
            var lightGo = new GameObject("KeyLight"); lightGo.transform.SetParent(transform, false);
            var key = lightGo.AddComponent<Light>(); key.type = LightType.Directional; key.color = new Color(1f, 0.96f, 0.9f); key.intensity = 1.25f; key.shadows = LightShadows.Soft; key.shadowStrength = 0.72f; key.shadowBias = 0.02f; key.shadowNormalBias = 0.2f;
            lightGo.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
            float sx = Arena.ArenaLength / 4.0f, sz = Arena.ArenaWidth / 1.5f;
            var fill = new GameObject("FillLight").AddComponent<Light>(); fill.transform.SetParent(transform, false); fill.type = LightType.Point; fill.color = new Color(1f, 0.55f, 0.28f); fill.intensity = 2.2f; fill.range = 5.5f * sx; fill.transform.position = new Vector3(-1.7f * sx, 0.95f, 1.5f * sz);
            var rim = new GameObject("RimLight").AddComponent<Light>(); rim.transform.SetParent(transform, false); rim.type = LightType.Point; rim.color = new Color(0.25f, 0.8f, 1f); rim.intensity = 2.4f; rim.range = 6f * sx; rim.transform.position = new Vector3(1.9f * sx, 0.8f, -1.4f * sz);
            var top = new GameObject("TopLight").AddComponent<Light>(); top.transform.SetParent(transform, false); top.type = LightType.Point; top.color = new Color(0.85f, 0.95f, 1f); top.intensity = 2.0f; top.range = 5f * sx; top.transform.position = new Vector3(0f, 2.0f, 0.2f);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.23f, 0.27f, 0.33f);
            RenderSettings.fog = false;
            QualitySettings.shadows = ShadowQuality.All; QualitySettings.shadowResolution = ShadowResolution.High;
            // 地面
            var floorMat = Std(new Color(0.045f, 0.06f, 0.075f), 0.75f, 0.7f);
            var floor = Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(0, -0.705f, 0), new Vector3(26f * sx, 0.012f, 26f * sz), floorMat, null, "StudioFloor");
            floor.GetComponent<Renderer>().receiveShadows = true;
            // 同心光环
            foreach (var (r, c) in new[] { (3.05f * sx, new Color(0.32f, 0.72f, 0.82f, 0.55f)), (4.3f * sx, new Color(1f, 0.72f, 0.36f, 0.32f)), (6.4f * sx, new Color(0.32f, 0.72f, 0.82f, 0.18f)) })
                AddGroundRing(r, c, -0.69f);
            // 背面科技墙板
            var wall = Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, 2.6f, -7.5f * sz), new Vector3(26f * sx, 7.5f, 0.3f), Std(new Color(0.025f, 0.035f, 0.05f), 0.4f, 0.4f), null, "BackWall");
            wall.GetComponent<Renderer>().receiveShadows = false;
            for (int i = -6; i <= 6; i++)
            {
                Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(i * 1.9f * sx, 2.6f, -7.32f * sz), new Vector3(0.035f, 6.6f, 0.02f), (i % 2 == 0 ? cyanMat : goldMat), null, "WallStrip");
            }
        }

        void AddGroundRing(float r, Color c, float y)
        {
            int seg = 96; var go = new GameObject("GroundRing" + r); go.transform.SetParent(ArenaRoot, false);
            var lr = go.AddComponent<LineRenderer>(); lr.useWorldSpace = false; lr.loop = true; lr.positionCount = seg; lr.startWidth = 0.018f; lr.endWidth = 0.018f; lr.material = Unlit(c); lr.shadowCastingMode = ShadowCastingMode.Off; lr.receiveShadows = false;
            for (int i = 0; i < seg; i++) { float a = i / (float)seg * Mathf.PI * 2f; lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r)); }
            go.transform.localPosition = Vector3.zero;
        }

        void BuildArena()
        {
            // 台体：统一读取 GGOArenaConfig（8.80m × 5.80m × 0.70m；顶面 y=0，底部 y=-0.70）
            float AL = Arena.ArenaLength, AW = Arena.ArenaWidth, AH = Arena.ArenaHeight;
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -AH * 0.5f, 0), new Vector3(AL, AH - 0.09f, AW), Std(new Color(0.095f, 0.105f, 0.125f), 0.82f, 0.62f), null, "ArenaBody");
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -AH + 0.025f, 0), new Vector3(AL + 0.14f, 0.05f, AW + 0.14f), darkMat, null, "ArenaBase");
            // 顶沿金属框
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -0.012f, AW * 0.5f + 0.015f), new Vector3(AL, 0.024f, 0.07f), Std(new Color(0.16f, 0.18f, 0.21f), 0.9f, 0.68f), null, "RimFront");
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -0.012f, -AW * 0.5f - 0.015f), new Vector3(AL, 0.024f, 0.07f), Std(new Color(0.16f, 0.18f, 0.21f), 0.9f, 0.68f), null, "RimBack");
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -0.012f, 0), new Vector3(AL + 0.04f, 0.026f, AW), Std(new Color(0.07f, 0.09f, 0.1f), 0.8f, 0.55f), null, "RimTop");
            // 灯带
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -0.115f, AW * 0.5f + 0.032f), new Vector3(AL - 0.14f, 0.016f, 0.02f), goldMat, null, "GoldStrip");
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -0.545f, AW * 0.5f + 0.032f), new Vector3(AL - 0.14f, 0.014f, 0.02f), cyanMat, null, "CyanStrip");
            Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, -0.115f, -AW * 0.5f - 0.032f), new Vector3(AL - 0.14f, 0.016f, 0.02f), goldMat, null, "GoldStripBack");
            for (int s = -1; s <= 1; s += 2)
                Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(s * (AL * 0.5f + 0.006f), -0.38f, AW * 0.24f), new Vector3(0.03f, 0.36f, 0.035f), goldMat, null, "SideStrip");
            // 正面品牌字（世界空间 TextMesh，面向前方）
            var brand = new GameObject("BrandText"); brand.transform.SetParent(ArenaRoot, false);
            brand.transform.localPosition = new Vector3(AL * 0.32f, -0.29f, AW * 0.5f + 0.034f); brand.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var tm = brand.AddComponent<TextMesh>(); tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tm.text = "G G O  A R E N A"; tm.fontSize = 64; tm.characterSize = 0.0055f * (AL / 4.0f); tm.anchor = TextAnchor.MiddleLeft; tm.alignment = TextAlignment.Left; tm.color = new Color(1f, 0.82f, 0.55f);
            var br = brand.GetComponent<MeshRenderer>(); br.sharedMaterial = tm.font.material; tm.color = new Color(1f, 0.82f, 0.55f);
            // 围挡玻璃
            for (int s = -1; s <= 1; s += 2)
            {
                Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, 0.03f, s * (AW * 0.5f + 0.015f)), new Vector3(AL - 0.06f, 0.06f, 0.006f), glassMat, null, "GlassLong");
                Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(0, 0.062f, s * (AW * 0.5f + 0.015f)), new Vector3(AL - 0.05f, 0.006f, 0.02f), s > 0 ? goldMat : cyanMat, null, "GlassRail");
                // 两端玻璃（球门口留空）
                foreach (int zs in new[] { -1, 1 })
                {
                    float zc = s * (GoalW + (W - GoalW) * 0.5f - 0.004f); float len = W - GoalW - 0.02f;
                    Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(zs * (AL * 0.5f - 0.005f), 0.03f, zc), new Vector3(0.006f, 0.06f, len), glassMat, null, "GlassEnd");
                    Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(zs * (AL * 0.5f - 0.005f), 0.062f, zc), new Vector3(0.02f, 0.006f, len), cyanMat, null, "GlassEndRail");
                    Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(zs * Arena.GoalLineX, 0.03f, s * (GoalW + 0.005f)), new Vector3(0.022f, 0.07f, 0.022f), goldMat, null, "GoalPostColumn");
                }
            }
            // 入场坡道（两端外侧）
            for (int s = -1; s <= 1; s += 2)
            {
                Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(s * (AL * 0.5f + 0.42f), -0.58f, 0), new Vector3(0.72f, 0.035f, 0.5f), Std(new Color(0.07f, 0.085f, 0.1f), 0.75f, 0.6f), Quaternion.Euler(0, 0, s * 18f), "EntryRamp");
                for (int k = 0; k < 5; k++)
                    Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(s * (AL * 0.5f + 0.16f + k * 0.13f), -0.52f - k * 0.04f, 0), new Vector3(0.035f, 0.008f, 0.42f), k % 2 == 0 ? cyanMat : goldMat, Quaternion.Euler(0, 0, s * 18f), "RampStep");
            }
        }
        void BuildPitch()
        {
            // 草皮：统一读取 GGOArenaConfig（8.0 × 5.0m）；V0.7.12 贴图 1024×640 → 768×480（像素数 56%，双线性过滤下视觉差异小，生成耗时显著下降）
            var tex = MakePitchTexture(768, 480);
            pitchMat = Std(Color.white, 0.05f, 0.32f);
            pitchMat.mainTexture = tex;
            var quad = Prim(PrimitiveType.Quad, ArenaRoot, new Vector3(0, 0.003f, 0), new Vector3(Arena.FieldLength, Arena.FieldWidth, 1f), pitchMat, Quaternion.Euler(90f, 0, 0), "Pitch");
            quad.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            // 草皮外圈深色地毯（含 0.35m 边界缓冲区）
            Prim(PrimitiveType.Quad, ArenaRoot, new Vector3(0, 0.0015f, 0), new Vector3(Arena.ContainmentHalfL * 2f, Arena.ContainmentHalfW * 2f, 1f), Std(new Color(0.045f, 0.06f, 0.07f), 0.4f, 0.4f), Quaternion.Euler(90f, 0, 0), "PitchBorder");
        }

        static float SegDist(float px, float py, float ax, float ay, float bx, float by)
        {
            float vx = bx - ax, vy = by - ay; float wx = px - ax, wy = py - ay;
            float t = Mathf.Clamp01((wx * vx + wy * vy) / Mathf.Max(1e-6f, vx * vx + vy * vy));
            float dx = px - (ax + vx * t), dy = py - (ay + vy * t); return Mathf.Sqrt(dx * dx + dy * dy);
        }

        Texture2D MakePitchTexture(int w, int h)
        {
            var px = new Color32[w * h];
            float FL = Arena.FieldLength, FW = Arena.FieldWidth, halfL = FL * 0.5f, halfW = FW * 0.5f;
            float lineW = Arena.PitchLineWidth;
            float paDepth = FL * 0.15f, paHalfW = FW * 0.24f, gaDepth = FL * 0.06f, gaHalfW = FW * 0.12f, circleR = FW * 0.15f, spot = FL * 0.1125f;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float wx = (x + 0.5f) / w * FL - halfL, wz = (y + 0.5f) / h * FW - halfW;
                int stripe = Mathf.FloorToInt((wx + halfL) / 1.0f);
                Color c = (stripe % 2 == 0) ? new Color(0.12f, 0.42f, 0.24f) : new Color(0.10f, 0.36f, 0.21f);
                float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.06f; c.r += n; c.g += n; c.b += n;
                float ax = Mathf.Abs(wx), az = Mathf.Abs(wz);
                float d = Mathf.Min(Mathf.Abs(ax - halfL), Mathf.Abs(az - halfW));
                d = Mathf.Min(d, Mathf.Abs(wx));
                d = Mathf.Min(d, Mathf.Abs(Mathf.Sqrt(wx * wx + wz * wz) - circleR));
                d = Mathf.Min(d, Mathf.Sqrt(wx * wx + wz * wz) - 0.06f);
                // V0.7.12：禁区/球门区线段只在像素靠近对应区域时才计算（远处不可能成为最小距离），大幅减少 SegDist/Sqrt 调用
                if (ax > halfL - paDepth - 0.08f && az < paHalfW + 0.08f)
                {
                    d = Mathf.Min(d, SegDist(wx, wz, halfL - paDepth, -paHalfW, halfL - paDepth, paHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, halfL - paDepth, paHalfW, halfL, paHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, halfL - paDepth, -paHalfW, halfL, -paHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, -halfL + paDepth, -paHalfW, -halfL + paDepth, paHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, -halfL + paDepth, paHalfW, -halfL, paHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, -halfL + paDepth, -paHalfW, -halfL, -paHalfW));
                }
                // 球门区（小禁区）
                if (ax > halfL - gaDepth - 0.08f && az < gaHalfW + 0.08f)
                {
                    d = Mathf.Min(d, SegDist(wx, wz, halfL - gaDepth, -gaHalfW, halfL - gaDepth, gaHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, halfL - gaDepth, gaHalfW, halfL, gaHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, halfL - gaDepth, -gaHalfW, halfL, -gaHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, -halfL + gaDepth, -gaHalfW, -halfL + gaDepth, gaHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, -halfL + gaDepth, gaHalfW, -halfL, gaHalfW));
                    d = Mathf.Min(d, SegDist(wx, wz, -halfL + gaDepth, -gaHalfW, -halfL, -gaHalfW));
                }
                // 点球点与角球弧
                d = Mathf.Min(d, Mathf.Sqrt((ax - (halfL - spot)) * (ax - (halfL - spot)) + wz * wz) - 0.055f);
                d = Mathf.Min(d, Mathf.Abs(Mathf.Sqrt((ax - halfL) * (ax - halfL) + (az - halfW) * (az - halfW)) - 0.25f));
                float a = Mathf.Clamp01(1f - (d - lineW * 0.5f) / (lineW * 0.5f + 0.012f));
                c = Color.Lerp(c, new Color(0.92f, 0.96f, 0.92f), a * 0.9f);
                px[y * w + x] = c;
            }
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false); tex.SetPixels32(px); tex.Apply(); tex.wrapMode = TextureWrapMode.Clamp; tex.filterMode = FilterMode.Bilinear; return tex;
        }
        void BuildGoals()
        {
            var postMat = Std(new Color(0.9f, 0.92f, 0.95f), 0.75f, 0.75f, new Color(0.85f, 0.9f, 1f), 0.55f);
            var netMat = MakeNetMaterial();
            foreach (int sx in new[] { -1, 1 })
            {
                float gx = sx * Arena.GoalLineX;
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx, GoalH * 0.5f, GoalW), new Vector3(Arena.PostRadius, GoalH * 0.5f, Arena.PostRadius), postMat, null, "GoalPost");
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx, GoalH * 0.5f, -GoalW), new Vector3(Arena.PostRadius, GoalH * 0.5f, Arena.PostRadius), postMat, null, "GoalPost");
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx, GoalH, 0), new Vector3(Arena.CrossbarRadius, GoalW + 0.012f, Arena.CrossbarRadius), postMat, Quaternion.Euler(90f, 0, 0), "Crossbar");
                // 后支撑
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx + sx * GoalD, GoalH * 0.5f, GoalW), new Vector3(Arena.PostRadius * 0.6f, GoalH * 0.5f, Arena.PostRadius * 0.6f), postMat, null, "BackPost");
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx + sx * GoalD, GoalH * 0.5f, -GoalW), new Vector3(Arena.PostRadius * 0.6f, GoalH * 0.5f, Arena.PostRadius * 0.6f), postMat, null, "BackPost");
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx + sx * GoalD, GoalH, 0), new Vector3(Arena.CrossbarRadius * 0.6f, GoalW + 0.01f, Arena.CrossbarRadius * 0.6f), postMat, Quaternion.Euler(90f, 0, 0), "BackBar");
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx + sx * GoalD * 0.5f, GoalH + 0.012f, GoalW), new Vector3(Arena.CrossbarRadius * 0.5f, GoalD * 0.5f, Arena.CrossbarRadius * 0.5f), postMat, Quaternion.Euler(0, 0, 90f), "RoofBar");
                Prim(PrimitiveType.Cylinder, ArenaRoot, new Vector3(gx + sx * GoalD * 0.5f, GoalH + 0.012f, -GoalW), new Vector3(Arena.CrossbarRadius * 0.5f, GoalD * 0.5f, Arena.CrossbarRadius * 0.5f), postMat, Quaternion.Euler(0, 0, 90f), "RoofBar");
                // 网：后网/两侧网/顶网
                var back = Prim(PrimitiveType.Quad, ArenaRoot, new Vector3(gx + sx * (GoalD + 0.002f), GoalH * 0.5f, 0), new Vector3(GoalW * 2f, GoalH, 1f), netMat, Quaternion.Euler(0, -90f * sx, 0), "NetBack");
                back.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                foreach (int sz in new[] { -1, 1 })
                {
                    var side = Prim(PrimitiveType.Quad, ArenaRoot, new Vector3(gx + sx * GoalD * 0.5f, GoalH * 0.5f, sz * GoalW), new Vector3(GoalD, GoalH, 1f), netMat, Quaternion.Euler(0, 0, 0), "NetSide");
                    side.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                }
                var top = Prim(PrimitiveType.Quad, ArenaRoot, new Vector3(gx + sx * GoalD * 0.5f, GoalH, 0), new Vector3(GoalD, GoalW * 2f, 1f), netMat, Quaternion.Euler(90f, 0, 0), "NetTop");
                top.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                // 门后队伍色灯条
                Prim(PrimitiveType.Cube, ArenaRoot, new Vector3(gx + sx * (GoalD + 0.028f), 0.012f, 0), new Vector3(0.014f, 0.012f, GoalW * 2f + 0.06f), sx > 0 ? goldMat : cyanMat, null, "GoalLed");
            }
        }

        Material MakeNetMaterial()
        {
            int n = 32; var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                bool line = x % 4 == 0 || y % 4 == 0;
                px[y * n + x] = line ? new Color32(225, 240, 250, 210) : new Color32(225, 240, 250, 0);
            }
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false); tex.SetPixels32(px); tex.Apply(); tex.wrapMode = TextureWrapMode.Repeat; tex.filterMode = FilterMode.Bilinear;
            var m = Unlit(Color.white); m.mainTexture = tex; m.mainTextureScale = new Vector2(7f, 3f);
            return m;
        }

        void BuildBoxes()
        {
            float spacing = Arena.ArenaLength * 0.155f;
            float[] xs = { -2f * spacing, -spacing, 0f, spacing, 2f * spacing };
            float bs = Arena.RobotScale;
            for (int team = 0; team < 2; team++)
            {
                for (int i = 0; i < 5; i++)
                {
                    float z = team == 0 ? Arena.ArenaWidth * 0.5f + 0.007f : -Arena.ArenaWidth * 0.5f - 0.007f;
                    var root = new GameObject($"Slot_{team}_{i}").transform; root.SetParent(ArenaRoot, false); root.localPosition = new Vector3(xs[i], 0.0f, z);
                    Prim(PrimitiveType.Cube, root, new Vector3(0, 0.012f * bs, 0), new Vector3(0.17f * bs, 0.024f * bs, 0.09f * bs), Std(new Color(0.11f, 0.13f, 0.15f), 0.9f, 0.7f), null, "SlotBase");
                    Color ledColor = team == 0 ? new Color(1f, 0.45f, 0.2f) : new Color(0.3f, 0.8f, 1f);
                    var ledMat = Std(ledColor * 0.35f, 0.2f, 0.4f, ledColor, 1.8f);
                    Prim(PrimitiveType.Cube, root, new Vector3(0, 0.011f * bs, 0), new Vector3(0.15f * bs, 0.006f * bs, 0.012f * bs), ledMat, null, "SlotLed");
                    var bv = new BoxView { team = team, slot = i, inserted = false, ledMat = ledMat };
                    var boxGo = new GameObject("Box"); boxGo.transform.SetParent(root, false); boxGo.transform.localPosition = new Vector3(0, 0.07f * bs, 0); bv.boxObj = boxGo; bv.root = root.gameObject;
                    bv.boxMat = Std(team == 0 ? new Color(0.55f, 0.16f, 0.08f) : new Color(0.16f, 0.22f, 0.55f), 0.55f, 0.6f, ledColor, 0.35f);
                    Prim(PrimitiveType.Sphere, boxGo.transform, new Vector3(0, 0.0f, 0), new Vector3(0.13f * bs, 0.085f * bs, 0.086f * bs), bv.boxMat, null, "BoxShell");
                    Prim(PrimitiveType.Cube, boxGo.transform, new Vector3(0, 0.034f * bs, 0), new Vector3(0.10f * bs, 0.012f * bs, 0.058f * bs), darkMat, null, "BoxLid");
                    Prim(PrimitiveType.Cube, boxGo.transform, new Vector3(0, 0.018f * bs, (team == 0 ? 0.043f : -0.043f) * bs), new Vector3(0.09f * bs, 0.014f * bs, 0.006f * bs), Std(ledColor, 0.2f, 0.5f, ledColor, 2.4f), null, "BoxGlow");
                    Prim(PrimitiveType.Cube, boxGo.transform, new Vector3(0.056f * bs, 0.004f * bs, 0), new Vector3(0.008f * bs, 0.04f * bs, 0.065f * bs), goldMat, null, "BoxHinge");
                    Prim(PrimitiveType.Cylinder, boxGo.transform, new Vector3(-0.02f * bs, 0.046f * bs, 0), new Vector3(0.022f * bs, 0.01f * bs, 0.028f * bs), bv.boxMat, null, "BoxPodL");
                    Prim(PrimitiveType.Cylinder, boxGo.transform, new Vector3(0.022f * bs, 0.046f * bs, 0), new Vector3(0.022f * bs, 0.01f * bs, 0.028f * bs), bv.boxMat, null, "BoxPodR");
                    var numGo = new GameObject("BoxNumber"); numGo.transform.SetParent(boxGo.transform, false); numGo.transform.localPosition = new Vector3(-0.03f * bs, 0.06f * bs, 0.048f * bs); numGo.transform.localRotation = Quaternion.identity;
                    var tm = numGo.AddComponent<TextMesh>(); tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tm.fontSize = 42; tm.characterSize = 0.0016f * bs; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center; tm.color = ledColor; bv.numberTf = tm;
                    boxGo.SetActive(false);
                    boxes.Add(bv);
                }
            }
        }
        public void ShowSetupBoxes(GGOMatchConfig cfg, bool[] inserted)
        {
            if (engine != null) return;
            for (int i = 0; i < 10; i++)
            {
                var bv = boxes[i]; int team = bv.team; int idx = i % 5;
                string pid = null;
                if (team == 0 && cfg != null && cfg.starters != null && idx < cfg.starters.Count) pid = cfg.starters[idx];
                else if (team == 1) { var t = db.Team(cfg != null ? cfg.opponentTeamId : "baiyasi"); if (t != null && idx < t.playerIds.Count) pid = t.playerIds[idx]; }
                bv.playerId = pid; bv.inserted = pid != null && inserted != null && idx < inserted.Length && inserted[idx] && team == 0 ? true : (pid != null && team == 1);
                if (team == 1) { bv.boxObj.SetActive(pid != null); bv.animT = -1f; bv.yOffset = 0f; bv.inserted = pid != null; }
                else { bv.boxObj.SetActive(pid != null); bv.yOffset = 0.24f * Arena.RobotScale; bv.animT = -1f; }
                if (pid != null)
                {
                    var card = db.Card(pid);
                    Color accent = playerAccent.TryGetValue(pid, out var ac) ? ac : Color.white;
                    bv.ledMat.SetColor("_EmissionColor", accent * 2.2f); bv.ledMat.color = accent * 0.4f;
                    bv.boxMat.color = Color.Lerp(accent * 0.45f, new Color(0.1f, 0.12f, 0.14f), 0.35f);
                    bv.numberTf.text = card != null ? card.NumberLabel : "?";
                }
            }
            // setup 预览时对方机器人先不入场，全部隐藏
            foreach (var r in robots.Values) r.root.SetActive(false);
        }

        public void AnimateBoxInsert(int index)
        {
            if (index < 0 || index >= 5) return;
            var bv = boxes[index];
            bv.inserted = true; bv.boxObj.SetActive(true); bv.animT = 0f; bv.yOffset = 0.24f * Arena.RobotScale;
        }

        void BuildBall()
        {
            var go = new GameObject("MatchBall"); go.transform.SetParent(RobotsRoot, false); BallTf = go.transform;
            ballMesh = go.AddComponent<MeshRenderer>();
            // 足球：白色球体 + 深色贴片（程序化）；表现半径略大于物理半径以便观察
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(ball.GetComponent<Collider>()); ball.name = "BallSkin"; ball.transform.SetParent(go.transform, false); ball.transform.localScale = Vector3.one * Arena.BallRadius * 2f;
            var mat = Std(new Color(0.96f, 0.96f, 0.92f), 0.15f, 0.62f, new Color(0.3f, 0.32f, 0.3f), 0.18f); ball.GetComponent<Renderer>().material = mat; ballMesh = ball.GetComponent<MeshRenderer>();
            var patchMat = Std(new Color(0.06f, 0.07f, 0.09f), 0.35f, 0.5f);
            for (int i = 0; i < 12; i++)
            {
                float y = 1f - (i + 0.5f) / 12f * 2f; float r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)); float theta = i * 2.399963f;
                Vector3 dir = new Vector3(Mathf.Cos(theta) * r, y, Mathf.Sin(theta) * r);
                Prim(PrimitiveType.Quad, ball.transform, dir * 0.505f, new Vector3(0.22f, 0.22f, 1f), patchMat, Quaternion.LookRotation(-dir), "BallPatch");
            }
            var trailMat = Unlit(Color.white);
            ballTrail = go.AddComponent<TrailRenderer>(); ballTrail.material = trailMat; ballTrail.time = 0.22f; ballTrail.startWidth = 0.055f * Arena.BallVisualScale; ballTrail.endWidth = 0.005f * Arena.BallVisualScale; ballTrail.minVertexDistance = 0.015f * Arena.BallVisualScale; ballTrail.alignment = LineAlignment.View; ballTrail.shadowCastingMode = ShadowCastingMode.Off; ballTrail.textureMode = LineTextureMode.Stretch;
            var grad = new Gradient(); grad.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.9f, 0.7f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.2f), 1f) }, new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0f, 1f) }); ballTrail.colorGradient = grad; ballTrail.emitting = false;
            // 球灯
            var lg = new GameObject("BallLight"); lg.transform.SetParent(go.transform, false); ballLight = lg.AddComponent<Light>(); ballLight.type = LightType.Point; ballLight.color = new Color(1f, 0.65f, 0.3f); ballLight.intensity = 0.7f; ballLight.range = 0.48f * Arena.BallVisualScale; ballLight.enabled = false;
            // 脚下圆环贴图
            ringMat = Unlit(Color.white); ringMat.mainTexture = ringTex;
            selectRing = MakeRingQuad("SelectRing", new Color(1f, 0.86f, 0.45f, 0.95f), 0.105f * Arena.RobotScale); selectRing.gameObject.SetActive(false);
            for (int i = 0; i < auras.Length; i++) { var a = MakeRingQuad("Aura" + i, new Color(1f, 0.55f, 0.2f, 0.75f), 0.115f * Arena.RobotScale); a.gameObject.SetActive(false); auras[i] = a; }
        }

        Transform MakeRingQuad(string name, Color c, float size)
        {
            var mat = Unlit(c);
            var go = Prim(PrimitiveType.Quad, VfxRoot, new Vector3(0, 0.012f, 0), new Vector3(size, size, 1f), mat, Quaternion.Euler(90f, 0, 0), name);
            go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; go.SetActive(false); return go.transform;
        }

        Texture2D MakeRingTexture()
        {
            int n = 128; var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n - 0.5f, dy = (y + 0.5f) / n - 0.5f; float d = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
                float a = Mathf.Clamp01(1f - Mathf.Abs(d - 0.86f) / 0.085f);
                float glow = Mathf.Clamp01(1f - Mathf.Abs(d - 0.86f) / 0.22f) * 0.25f;
                px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a + glow) * 255f));
            }
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false); t.SetPixels32(px); t.Apply(); t.wrapMode = TextureWrapMode.Clamp; return t;
        }

        void BuildPools()
        {
            for (int i = 0; i < 140; i++)
            {
                var mat = Unlit(Color.white);
                var go = Prim(PrimitiveType.Sphere, fxRoot, Vector3.zero, Vector3.zero, mat, null, "PoolParticle");
                go.transform.localScale = Vector3.zero; go.GetComponent<Renderer>().material.renderQueue = 3100; go.SetActive(false);
                particlePool.Push(new Particle { go = go, tf = go.transform });
            }
            for (int i = 0; i < 18; i++)
            {
                var mat = Unlit(Color.white);
                var go = Prim(PrimitiveType.Quad, fxRoot, Vector3.zero, Vector3.one, mat, Quaternion.Euler(90f, 0, 0), "PoolRing");
                go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; go.SetActive(false);
                ringPool.Push(new RingFx { go = go, tf = go.transform, mat = mat });
            }
            for (int i = 0; i < 8; i++)
            {
                var go = new GameObject("PoolFlare"); go.transform.SetParent(fxRoot, false);
                var l = go.AddComponent<Light>(); l.type = LightType.Point; l.enabled = false;
                go.SetActive(false);
                flarePool.Push(new FlareFx { go = go, light = l });
            }
        }

        void SetupCamera()
        {
            var camGo = new GameObject("GGOCamera"); camGo.transform.SetParent(transform, false);
            Cam = camGo.AddComponent<Camera>(); Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = new Color(0.018f, 0.028f, 0.042f); Cam.fieldOfView = Arena.TacticalFov; Cam.nearClipPlane = 0.05f; Cam.farClipPlane = 120f;
            Cam.allowMSAA = true; Cam.allowHDR = true;
            camGo.AddComponent<AudioListener>();
            camPos = Arena.TacticalPosition; camTarget = Arena.TacticalTarget; camBasePos = camPos; camBaseTarget = camTarget;
            Cam.transform.position = camPos; Cam.transform.LookAt(camTarget);
        }

        void SetupPreviewCamera()
        {
            PreviewRT = new RenderTexture(640, 360, 16, RenderTextureFormat.ARGB32); PreviewRT.name = "GGO_PreviewRT"; PreviewRT.Create();
            var go = new GameObject("GGOPreviewCamera"); go.transform.SetParent(transform, false);
            previewCam = go.AddComponent<Camera>(); previewCam.clearFlags = CameraClearFlags.SolidColor; previewCam.backgroundColor = new Color(0.018f, 0.028f, 0.042f); previewCam.fieldOfView = Arena.PreviewFov; previewCam.nearClipPlane = 0.05f; previewCam.farClipPlane = 120f; previewCam.targetTexture = PreviewRT; previewCam.allowMSAA = true; previewCam.allowHDR = true;
            go.transform.position = Arena.PreviewPosition; go.transform.LookAt(Arena.PreviewTarget);
            previewCam.enabled = true;
        }

        // ---------- 微缩机器人 ----------
        RobotView BuildRobot(GGOPlayerRuntime p, Transform parent)
        {
            int team = p.team;
            var teamDef = db != null ? db.Team(p.card.teamId) : null;
            Color teamMain = teamDef != null ? Hex(teamDef.colorHex) : (team == 0 ? new Color(0.82f, 0.15f, 0.1f) : new Color(0.33f, 0.23f, 0.7f));
            Color teamSecond = teamDef != null ? Hex(teamDef.secondaryColorHex) : (team == 0 ? new Color(1f, 0.78f, 0.35f) : new Color(0.7f, 0.6f, 1f));
            Color accent = playerAccent.TryGetValue(p.Id, out var ac) ? ac : teamSecond;
            Color chassis = new Color(0.075f, 0.085f, 0.105f), shell = Color.Lerp(teamMain, Color.white, 0.16f);
            var rv = new RobotView { color = accent };
            var root = new GameObject("Robot_" + p.Id); root.transform.SetParent(parent, false); rv.root = root;
            var bob = new GameObject("Bob").transform; bob.SetParent(root.transform, false); rv.bob = bob;
            // 统一比例：高度 0.30m、宽度 0.21m（不改变碰撞/技能范围；碰撞半径由 GGOArenaConfig 派生）
            bob.localScale = new Vector3(Arena.RobotScale * 0.85f, Arena.RobotScale, Arena.RobotWidth / 0.21f);
            var bodyMat = Std(shell, 0.55f, 0.68f, teamMain, 0.12f);
            var darkPart = Std(chassis, 0.8f, 0.62f);
            var secondMat = Std(teamSecond, 0.5f, 0.6f, teamSecond, 0.18f);
            rv.accentMat = Std(accent, 0.35f, 0.62f, accent, 1.1f);
            rv.glowMat = Std(accent, 0.1f, 0.7f, accent, 3.2f);
            Action<GameObject> keep = go => { var rr = go.GetComponent<Renderer>(); if (rr != null) rv.renderers.Add(rr); };
            // 阴影贴片
            var shadow = Prim(PrimitiveType.Quad, root.transform, new Vector3(0, 0.004f, 0), new Vector3(0.125f * Arena.RobotScale, 0.1f * Arena.RobotScale, 1f), Unlit(new Color(0, 0, 0, 0.4f)), Quaternion.Euler(90f, 0, 0), "Shadow"); shadow.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            // 磁浮轮足
            rv.wheelL = Prim(PrimitiveType.Sphere, bob, new Vector3(-0.012f, 0.024f, -0.034f), new Vector3(0.054f, 0.046f, 0.036f), darkPart, null, "WheelL").transform; rv.wheelR = Prim(PrimitiveType.Sphere, bob, new Vector3(-0.012f, 0.024f, 0.034f), new Vector3(0.054f, 0.046f, 0.036f), darkPart, null, "WheelR").transform;
            keep(Prim(PrimitiveType.Sphere, rv.wheelL, Vector3.zero, Vector3.one * 0.55f, rv.glowMat, null, "HubL")); keep(Prim(PrimitiveType.Sphere, rv.wheelR, Vector3.zero, Vector3.one * 0.55f, rv.glowMat, null, "HubR"));
            keep(Prim(PrimitiveType.Sphere, bob, new Vector3(0.0f, 0.048f, 0), new Vector3(0.092f, 0.044f, 0.088f), darkPart, null, "Pelvis"));
            keep(Prim(PrimitiveType.Cylinder, bob, new Vector3(0.0f, 0.058f, 0), new Vector3(0.084f, 0.004f, 0.08f), rv.accentMat, null, "WaistRing"));
            // 躯干
            keep(Prim(PrimitiveType.Sphere, bob, new Vector3(0, 0.104f, 0), new Vector3(0.088f, 0.088f, 0.1f), bodyMat, null, "Torso"));
            keep(Prim(PrimitiveType.Cube, bob, new Vector3(0.038f, 0.108f, 0), new Vector3(0.022f, 0.048f, 0.068f), secondMat, null, "ChestArmor"));
            keep(Prim(PrimitiveType.Sphere, bob, new Vector3(0.05f, 0.112f, 0), new Vector3(0.018f, 0.024f, 0.024f), rv.glowMat, null, "Core"));
            // 肩/臂
            foreach (int s in new[] { -1, 1 })
            {
                keep(Prim(PrimitiveType.Sphere, bob, new Vector3(0.004f, 0.132f, s * 0.054f), new Vector3(0.046f, 0.04f, 0.038f), bodyMat, null, "Shoulder"));
                keep(Prim(PrimitiveType.Capsule, bob, new Vector3(0.018f, 0.098f, s * 0.064f), new Vector3(0.032f, 0.036f, 0.032f), darkPart, Quaternion.Euler(0, 0, s * 18f), "Arm"));
                keep(Prim(PrimitiveType.Sphere, bob, new Vector3(0.034f, 0.076f, s * 0.072f), new Vector3(0.034f, 0.03f, 0.034f), rv.accentMat, null, "Palm"));
            }
            // 头部（大头盔 + 面罩 + 发光目镜）
            keep(Prim(PrimitiveType.Cylinder, bob, new Vector3(0, 0.142f, 0), new Vector3(0.044f, 0.012f, 0.05f), darkPart, null, "Neck"));
            var headPivot = new GameObject("HeadPivot").transform; headPivot.SetParent(bob, false); headPivot.localPosition = new Vector3(0.004f, 0.158f, 0); rv.head = headPivot;
            keep(Prim(PrimitiveType.Sphere, headPivot, Vector3.zero, new Vector3(0.114f, 0.1f, 0.122f), Std(Color.Lerp(shell, Color.white, 0.1f), 0.6f, 0.72f, teamMain, 0.14f), null, "Helmet"));
            keep(Prim(PrimitiveType.Cube, headPivot, new Vector3(0.034f, 0.004f, 0), new Vector3(0.042f, 0.046f, 0.092f), Std(new Color(0.025f, 0.035f, 0.055f), 0.85f, 0.88f), null, "Visor"));
            for (int s = -1; s <= 1; s += 2) keep(Prim(PrimitiveType.Sphere, headPivot, new Vector3(0.056f, 0.006f, s * 0.026f), new Vector3(0.013f, 0.018f, 0.024f), rv.glowMat, null, "Eye"));
            keep(Prim(PrimitiveType.Cube, headPivot, new Vector3(0.003f, 0.042f, 0), new Vector3(0.088f, 0.012f, 0.02f), secondMat, null, "Brow"));
            // 位置专属特征（不靠文字区分角色）
            string role = p.card.position;
            if (p.IsKeeper)
            {
                // 门将：宽体头盔护盾 + 双角 + 厚肩
                keep(Prim(PrimitiveType.Cube, headPivot, new Vector3(0.006f, 0.034f, 0), new Vector3(0.088f, 0.018f, 0.152f), secondMat, null, "GKGuard"));
                foreach (int s in new[] { -1, 1 })
                {
                    keep(Prim(PrimitiveType.Cube, headPivot, new Vector3(-0.006f, 0.074f, s * 0.052f), new Vector3(0.03f, 0.038f, 0.016f), rv.accentMat, Quaternion.Euler(s * 28f, 0, -18f), "GKHorn"));
                    keep(Prim(PrimitiveType.Sphere, bob, new Vector3(0.008f, 0.122f, s * 0.058f), new Vector3(0.046f, 0.036f, 0.05f), secondMat, null, "GKPads"));
                }
            }
            else if (role == "CF")
            {
                // 中锋：两片后掠能量尾翼 + 鼻锥
                foreach (int s in new[] { -1, 1 })
                    keep(Prim(PrimitiveType.Cube, headPivot, new Vector3(-0.054f, 0.03f, s * 0.04f), new Vector3(0.09f, 0.012f, 0.018f), rv.accentMat, Quaternion.Euler(s * -22f, s * 16f, 26f), "StrikerFin"));
                keep(Prim(PrimitiveType.Sphere, bob, new Vector3(0.05f, 0.152f, 0), new Vector3(0.036f, 0.022f, 0.03f), secondMat, null, "NoseCone"));
            }
            else if (role == "WF")
            {
                // 边翼：侧掠翼刃 + 单侧通讯鳍
                foreach (int s in new[] { -1, 1 })
                    keep(Prim(PrimitiveType.Cube, bob, new Vector3(-0.028f, 0.14f, s * 0.055f), new Vector3(0.07f, 0.011f, 0.03f), rv.accentMat, Quaternion.Euler(0, s * 24f, -24f), "WingBlade"));
                keep(Prim(PrimitiveType.Sphere, headPivot, new Vector3(-0.01f, 0.074f, 0), new Vector3(0.085f, 0.012f, 0.016f), secondMat, Quaternion.Euler(0, 0, -12f), "WingCrest"));
            }
            else if (role == "DMF" || role == "SW")
            {
                // 中场/自由人：扫描天线 + 八面体信标 + 背部雷达盘
                keep(Prim(PrimitiveType.Cylinder, headPivot, new Vector3(-0.02f, 0.07f, 0.036f), new Vector3(0.008f, 0.036f, 0.008f), darkPart, null, "Antenna"));
                keep(Prim(PrimitiveType.Sphere, headPivot, new Vector3(-0.02f, 0.108f, 0.036f), new Vector3(0.022f, 0.022f, 0.022f), rv.glowMat, null, "Beacon"));
                keep(Prim(PrimitiveType.Cylinder, bob, new Vector3(-0.048f, 0.112f, 0), new Vector3(0.07f, 0.006f, 0.07f), rv.accentMat, Quaternion.Euler(0, 0, 24f), "RadarDisk"));
                keep(Prim(PrimitiveType.Cube, headPivot, new Vector3(0.0f, 0.05f, 0), new Vector3(0.03f, 0.01f, 0.09f), rv.accentMat, null, "MidSpoiler"));
            }
            else
            {
                // 后卫：厚肩装甲 + 正面盾板
                keep(Prim(PrimitiveType.Cube, bob, new Vector3(0.058f, 0.098f, 0), new Vector3(0.016f, 0.06f, 0.056f), rv.accentMat, null, "ShieldPlate"));
                foreach (int s in new[] { -1, 1 })
                    keep(Prim(PrimitiveType.Cube, bob, new Vector3(0.0f, 0.144f, s * 0.062f), new Vector3(0.064f, 0.022f, 0.038f), secondMat, Quaternion.Euler(0, 0, s * 14f), "ShoulderArmor"));
                keep(Prim(PrimitiveType.Cube, headPivot, new Vector3(0.01f, 0.05f, 0), new Vector3(0.04f, 0.016f, 0.11f), secondMat, null, "DefCrest"));
            }
            // 号码名牌（内置字体数字，始终可渲染；姓名/身份在 HUD 名单与战卡中展示）
            {
                var lg = new GameObject("Label"); lg.transform.SetParent(root.transform, false); lg.transform.localPosition = new Vector3(0, Arena.RobotHeight + 0.06f, 0);
                var tm = lg.AddComponent<TextMesh>(); tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tm.fontSize = 64; tm.characterSize = 0.00135f * Arena.RobotScale; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center; tm.color = Color.Lerp(accent, Color.white, 0.35f);
                tm.text = p.Number > 0 ? p.Number.ToString() : "?"; var mr = lg.GetComponent<MeshRenderer>(); mr.sharedMaterial = tm.font.material; mr.shadowCastingMode = ShadowCastingMode.Off; rv.label = tm;
            }
            // 核心发光微灯（仅玩家球队，避免灯光过多）
            if (team == 0 && HighFx)
            {
                var lig = new GameObject("Glow"); lig.transform.SetParent(root.transform, false); lig.transform.localPosition = new Vector3(0.06f * Arena.RobotScale, 0.12f * Arena.RobotScale, 0); rv.glow = lig.AddComponent<Light>(); rv.glow.type = LightType.Point; rv.glow.color = accent; rv.glow.intensity = 0.35f; rv.glow.range = 0.24f * Arena.RobotScale; rv.glow.enabled = false;
            }
            return rv;
        }

        public void ActivateMatch(GGOMatchEngine e)
        {
            engine = e;
            if (previewCam != null) previewCam.enabled = false;
            foreach (Transform t in RobotsRoot) if (t.name.StartsWith("Robot_") || t.name.StartsWith("PreviewRobot")) Destroy(t.gameObject);
            robots.Clear();
            foreach (var p in e.AllPlayers())
            {
                var rv = BuildRobot(p, RobotsRoot);
                rv.root.SetActive(true);
                rv.root.transform.position = new Vector3(p.pos.x, 0f, p.pos.z);
                rv.heading = p.heading; rv.lastPos = new Vector3(p.pos.x, 0f, p.pos.z);
                robots[p.Id] = rv;
            }
            // 战箱在比赛中保持插在台边（已插入状态）
            for (int i = 0; i < 10; i++)
            {
                var bv = boxes[i]; bv.inserted = bv.playerId != null; bv.yOffset = 0f; bv.animT = -1f;
                if (bv.team == 0) bv.boxObj.SetActive(bv.playerId != null);
                else bv.boxObj.SetActive(true);
            }
            lastSkillFxAt = -10f; lastGoalFxAt = -10f; lastArrayFxAt = -10f; lastSaveFxAt = -10f; lastKickFxAt = -10f; lastHmFxAt = -10f; lastTackleFxAt = -10f; lastInterceptFxAt = -10f; lastRejectFxAt = -10f;
            processedSeq = 0;
        }

        int processedSeq;
        float lastGoalFxAt = -10f, lastArrayFxAt = -10f, lastSaveFxAt = -10f, lastKickFxAt = -10f, lastHmFxAt = -10f, lastTackleFxAt = -10f, lastInterceptFxAt = -10f, lastRejectFxAt = -10f;
        public Action<GGOMatchEvent> OnEventForApp;

        public void ConsumeEvents()
        {
            if (engine == null) return;
            var evs = engine.Events;
            for (int i = 0; i < evs.Count; i++)
            {
                var ev = evs[i]; if (ev.seq <= processedSeq) continue; processedSeq = ev.seq;
                ReactToEvent(ev, engine);
                OnEventForApp?.Invoke(ev);
            }
        }

        void ReactToEvent(GGOMatchEvent ev, GGOMatchEngine e)
        {
            var accent = new Color(1f, 0.62f, 0.25f);
            switch (ev.type)
            {
                case "goal":
                {
                    lastGoalFxAt = Time.time;
                    var c = ev.team == 0 ? new Color(1f, 0.55f, 0.2f) : new Color(0.3f, 0.8f, 1f); if (ev.team < 0) c = accent;
                    Vector3 pos = new Vector3(ev.x, 0.1f, ev.z);
                    SpawnBurst(pos, c, 60, 1.6f, 0.12f, 0.7f, 0.6f, true, 1.8f);
                    SpawnBurst(pos + Vector3.up * 0.1f, Color.white, 24, 2.0f, 0.07f, 0.5f, 0.3f, true, 1.3f);
                    Ring(pos, c, 0.05f, 0.75f, 0.9f); Ring(pos, Color.white, 0.03f, 0.45f, 0.55f);
                    AddFlare(pos + Vector3.up * 0.15f, c, 3.2f, 5f, 1.4f);
                    if (HighFx) AddFlare(new Vector3(ev.team == 0 ? -1.0f : 1.0f, 0.35f, 0), c, 38f, 5.5f, 1.1f);
                    shake = Mathf.Max(shake, 0.032f);
                    break;
                }
                case "skillCast":
                {
                    var p = e.FindPlayer(ev.playerId); if (p == null) break;
                    Color c = SkillColor(ev.skillId, ev.special);
                    lastSkillFxAt = Time.time;
                    SpawnBurst(new Vector3(p.pos.x, 0.1f, p.pos.z), c, 26, 0.55f, 0.03f, 0.28f, -0.15f, true, 0.45f);
                    Ring(new Vector3(p.pos.x, 0.02f, p.pos.z), c, 0.03f, 0.3f, 0.5f);
                    AddFlare(new Vector3(p.pos.x, 0.17f, p.pos.z), c, 2.4f, 2.2f, 0.55f);
                    if (ev.skillId == "lava_block" || ev.skillId == "omni_dribble_hm" || ev.skillId == "omni_shot_hm" || ev.skillId == "vacuum_zero_shot" || ev.skillId == "phantom_save") { lastHmFxAt = Time.time; Ring(new Vector3(p.pos.x, 0.02f, p.pos.z), new Color(1f, 0.3f, 0.2f), 0.04f, 0.45f, 0.8f); }
                    break;
                }
                case "skillLaunch":
                {
                    lastSkillFxAt = Time.time; shake = Mathf.Max(shake, 0.012f);
                    var p = e.FindPlayer(ev.playerId);
                    Color c = SkillColor(ev.skillId, true);
                    if (p != null) { SpawnBurst(new Vector3(p.pos.x, 0.1f, p.pos.z), c, 24, 1.0f, 0.035f, 0.3f, 0.1f, true, 0.35f); Ring(new Vector3(p.pos.x, 0.02f, p.pos.z), c, 0.05f, 0.5f, 0.55f); }
                    break;
                }
                case "shot":
                {
                    lastKickFxAt = Time.time;
                    var p = e.FindPlayer(ev.playerId);
                    if (p != null && !ev.special) { SpawnBurst(new Vector3(p.pos.x, 0.08f, p.pos.z), new Color(1f, 0.92f, 0.75f), 8, 0.5f, 0.018f, 0.2f, 0.15f, false, 0.22f); }
                    break;
                }
                case "pass": case "kickoff":
                {
                    lastKickFxAt = Time.time;
                    var p = e.FindPlayer(ev.playerId);
                    if (p != null) SpawnBurst(new Vector3(p.pos.x, 0.06f, p.pos.z), new Color(0.85f, 0.95f, 1f), 6, 0.35f, 0.015f, 0.18f, 0.1f, false, 0.2f);
                    break;
                }
                case "tackle":
                {
                    lastTackleFxAt = Time.time; var p = e.FindPlayer(ev.playerId); Color c = ev.team == 0 ? new Color(1f, 0.55f, 0.2f) : new Color(0.3f, 0.8f, 1f);
                    if (p != null && ev.text.Contains("成功")) { SpawnBurst(new Vector3(ev.x, 0.06f, ev.z), c, 18, 0.8f, 0.022f, 0.25f, 0.1f, false, 0.32f); Ring(new Vector3(ev.x, 0.02f, ev.z), c, 0.03f, 0.28f, 0.35f); }
                    break;
                }
                case "intercept":
                {
                    lastInterceptFxAt = Time.time; var p = e.FindPlayer(ev.playerId); Color c = ev.team == 0 ? new Color(0.95f, 0.85f, 0.45f) : new Color(0.4f, 0.85f, 1f);
                    SpawnBurst(new Vector3(ev.x, 0.06f, ev.z), c, 16, 0.7f, 0.02f, 0.22f, 0.1f, true, 0.3f); Ring(new Vector3(ev.x, 0.02f, ev.z), c, 0.03f, 0.28f, 0.38f); break;
                }
                case "save":
                {
                    lastSaveFxAt = Time.time; Color c = ev.team == 0 ? new Color(1f, 0.8f, 0.35f) : new Color(0.55f, 0.8f, 1f); Vector3 pos = new Vector3(ev.x, 0.1f, ev.z);
                    SpawnBurst(pos, c, 26, 1.2f, 0.03f, 0.3f, 0.3f, true, 0.5f); Ring(pos, c, 0.04f, 0.42f, 0.5f); AddFlare(pos + Vector3.up * 0.05f, c, 2.4f, 2f, 0.4f); shake = Mathf.Max(shake, 0.014f); break;
                }
                case "post": case "wall":
                {
                    if (Time.time - lastKickFxAt < 0.02f) break;
                    lastKickFxAt = Time.time;
                    Vector3 pos = new Vector3(ev.x, Mathf.Max(0.06f, e.Ball.pos.y), ev.z);
                    SpawnBurst(pos, new Color(1f, 0.9f, 0.6f), 14, 0.8f, 0.017f, 0.22f, 0.25f, true, 0.3f);
                    if (ev.type == "post") { Ring(pos, new Color(1f, 0.85f, 0.5f), 0.03f, 0.3f, 0.35f); shake = Mathf.Max(shake, 0.02f); }
                    break;
                }
                case "arrayStart":
                {
                    lastArrayFxAt = Time.time; var a = e.Teams[ev.team].activeArray; Color c = a != null ? Hex(a.visualColorHex) : accent;
                    foreach (var p in e.Teams[ev.team].players) if (!p.IsKeeper)
                        {
                            Ring(new Vector3(p.pos.x, 0.02f, p.pos.z), c, 0.04f, 0.34f, 0.8f);
                            SpawnBurst(new Vector3(p.pos.x, 0.05f, p.pos.z), c, 10, 0.5f, 0.018f, 0.26f, -0.05f, true, 0.5f);
                        }
                    AddFlare(new Vector3(0, 0.6f, 0), c, 6f, 5f, 0.8f); break;
                }
                case "arrayEnd": case "skillRejected": break;
                case "halfEnd": case "fullTime": lastKickFxAt = Time.time; break;
            }
        }

        public static Color SkillColor(string skillId, bool special)
        {
            if (string.IsNullOrEmpty(skillId)) return new Color(1f, 0.72f, 0.3f);
            switch (skillId)
            {
                case "fire_shot": case "flame_barrage": case "bicycle_fire_shot": case "bicycle_flame_shot": case "lava_block": return new Color(1f, 0.42f, 0.1f);
                case "vacuum_zero_shot": return new Color(1f, 0.85f, 0.55f);
                case "variable_dribble": case "subsonic_dribble": case "surf_move": return new Color(1f, 0.6f, 0.25f);
                case "omni_intercept": case "omni_dribble": case "omni_drift_intercept": case "omni_pass": case "omni_shot": case "omni_dribble_hm": case "omni_shot_hm": return new Color(0.25f, 0.8f, 1f);
                case "gravity_dribble": case "satellite_dribble": case "meteor_trajectory": case "twin_star_shot": case "dual_polar_dash": return new Color(0.72f, 0.4f, 1f);
                case "gravity_chariot_tackle": case "gravity_warship_tackle": case "gravity_omni_warship_tackle": case "titan_meteor_hammer": return new Color(1f, 0.55f, 0.3f);
                case "chariot_tackle": case "warship_tackle": return new Color(0.55f, 0.9f, 0.6f);
                case "zero_angle_shot": case "extreme_dash": case "gale_feint": case "carp_full_spin": return new Color(0.75f, 1f, 0.3f);
                case "afterimage_save": return new Color(0.8f, 0.55f, 1f);
                case "phantom_save": return new Color(0.95f, 0.6f, 1f);
                case "divine_shield": return new Color(0.25f, 0.95f, 0.9f);
            }
            return special ? new Color(1f, 0.7f, 0.3f) : Color.white;
        }

        // ---------- VFX 基元 ----------
        public void SpawnBurst(Vector3 pos, Color color, int count, float speed, float size = 0.03f, float life = 0.5f, float gravity = 0f, bool additive = true, float spread = 1f)
        {
            if (!HighFx && count > 20) count = 20;
            for (int i = 0; i < count; i++)
            {
                if (particlePool.Count == 0) break;
                var p = particlePool.Pop();
                Vector3 dir = UnityEngine.Random.onUnitSphere; dir.y = Mathf.Abs(dir.y) * spread + 0.1f; dir.Normalize();
                p.go.SetActive(true); p.tf.position = pos + UnityEngine.Random.insideUnitSphere * 0.02f;
                p.vel = dir * speed * UnityEngine.Random.Range(0.35f, 1.25f);
                p.life = p.maxLife = life * UnityEngine.Random.Range(0.55f, 1.3f); p.gravity = gravity; p.drag = 1.2f; p.startScale = size * UnityEngine.Random.Range(0.6f, 1.3f); p.endScale = 0f; p.color = color;
                var r = p.go.GetComponent<Renderer>(); var c = color; c.a = 1f; r.material.color = new Color(c.r * 1.4f, c.g * 1.4f, c.b * 1.4f, 1f);
                p.tf.localScale = Vector3.one * p.startScale;
                particles.Add(p);
            }
        }
        public void Ring(Vector3 pos, Color color, float r0, float r1, float life)
        {
            if (ringPool.Count == 0) return;
            var r = ringPool.Pop(); r.go.SetActive(true); r.tf.position = pos; r.tf.localRotation = Quaternion.Euler(90f, 0, 0);
            r.life = r.maxLife = life; r.r0 = r0; r.r1 = r1; r.color = color; r.mat.color = color; r.tf.localScale = new Vector3(r0 * 2f, r0 * 2f, 1f); rings.Add(r);
        }
        public void AddFlare(Vector3 pos, Color c, float intensity, float range, float life)
        {
            if (flarePool.Count == 0) return;
            var f = flarePool.Pop();
            f.go.SetActive(true); f.go.transform.position = pos;
            f.light.enabled = true; f.light.color = c; f.light.intensity = intensity; f.light.range = range;
            f.life = f.maxLife = life; f.intensity = intensity;
            flares.Add(f);
        }

        // ---------- 每帧同步 ----------
        public void Sync(float dt)
        {
            UpdateVfx(dt);
            UpdateCamera(dt, false);
            if (engine == null) { foreach (var b in boxes) UpdateBox(b, dt, true); return; }
            // 球
            Vector3 bp = new Vector3(engine.Ball.pos.x, engine.Ball.pos.y + 0.002f, engine.Ball.pos.z);
            BallTf.position = Vector3.Lerp(BallTf.position, bp, 1f - Mathf.Exp(-26f * dt));
            float bspeed = Mathf.Sqrt(engine.Ball.vel.x * engine.Ball.vel.x + engine.Ball.vel.z * engine.Ball.vel.z);
            float height = engine.Ball.pos.y;
            BallTf.Rotate(Vector3.Cross(Vector3.up, new Vector3(engine.Ball.vel.x, 0, engine.Ball.vel.z)) * (dt * 150f), Space.World);
            bool skillFlight = (engine.Ball.lastTouchKind == "skill") && Time.time - lastSkillFxAt < 1.5f && bspeed > 0.25f;
            Color trailCol = skillFlight ? SkillColor(engine.ActiveShot?.skillId ?? engine.Events.FindLast(x => x.type == "skillLaunch")?.skillId, true) : new Color(1f, 0.86f, 0.6f, 0.8f);
            ballTrail.material.color = trailCol; ballTrail.time = skillFlight ? 0.42f : 0.17f; ballTrail.startWidth = (skillFlight ? 0.075f : 0.032f) * Arena.BallVisualScale; ballTrail.endWidth = 0.004f * Arena.BallVisualScale;
            ballTrail.emitting = bspeed > 0.4f || skillFlight;
            ballLight.enabled = skillFlight || engine.CarrierId != null;
            ballLight.color = skillFlight ? trailCol : new Color(1f, 0.7f, 0.4f); ballLight.intensity = skillFlight ? 2.6f : 0.55f; ballLight.range = (skillFlight ? 0.75f : 0.3f) * Arena.BallVisualScale;
            if (skillFlight)
            {
                ballTrail.colorGradient = Grad(trailCol, 0.95f);
                if (dt > 0f && UnityEngine.Random.value < dt * 90f)
                {
                    // 绝招真实弹道上的持续尾焰/粒子（不是简单动画：位置来自物理球）
                    for (int i = 0; i < 3; i++)
                    { SpawnTrailParticle(bp, trailCol, engine.Ball.vel); }
                }
            }
            // 机器人
            foreach (var p in engine.AllPlayers())
            {
                if (!robots.TryGetValue(p.Id, out var rv)) continue;
                Vector3 target = new Vector3(p.pos.x, 0f, p.pos.z);
                rv.lastPos = Vector3.Lerp(rv.lastPos, target, 1f - Mathf.Exp(-24f * dt));
                rv.root.transform.position = rv.lastPos;
                float targetHeading = p.heading * Mathf.Rad2Deg;
                rv.heading = Mathf.LerpAngle(rv.heading, targetHeading, 1f - Mathf.Exp(-14f * dt));
                rv.root.transform.rotation = Quaternion.Euler(0f, -rv.heading + 90f, 0f);
                float sp = p.vel.Length;
                float bobY = Mathf.Sin(Time.time * 6f + p.Number * 1.7f) * (0.002f + 0.004f * Mathf.Clamp01(sp)) * Arena.RobotScale;
                float lean = Mathf.Clamp01(sp / Mathf.Max(0.1f, p.maxSpeed)) * 10f;
                rv.bob.localPosition = new Vector3(0, bobY, 0); rv.bob.localRotation = Quaternion.Slerp(rv.bob.localRotation, Quaternion.Euler(0, 0, -lean), 1f - Mathf.Exp(-10f * dt));
                rv.spin += sp * dt * 950f; rv.wheelL.localRotation = Quaternion.Euler(rv.spin, 0, 0); rv.wheelR.localRotation = Quaternion.Euler(rv.spin, 0, 0);
                // 蓄力/施法发光增强
                bool activeSkill = p.activeSkillUntil > engine.ClockMs;
                bool castGlow = Time.time - lastSkillFxAt < 0.35f && engine.LastSkillName != "" && engine.LastSkillTeam == p.team;
                float glow = activeSkill ? 1f : 0f;
                if (rv.glow != null) { rv.glow.enabled = glow > 0.01f || castGlow; rv.glow.intensity = castGlow ? 1.6f : 0.55f; }
                if (rv.glowMat != null) rv.glowMat.SetColor("_EmissionColor", Color.Lerp(rv.color, Color.white, castGlow ? 0.4f : 0f) * (castGlow ? 5.2f : 3.2f + Mathf.Sin(Time.time * 4f + p.Number) * 0.4f));
                // 脚下光环：绝招持续 / 敌方控球时无
                var aura = auras[IndexForAura(p)]; if (aura != null)
                {
                    bool show = false; Color ac = rv.color;
                    if (p.activeDribble != null) { show = true; ac = SkillColor(p.activeDribble.skillId, true); }
                    else if (p.activeDefense != null) { show = true; ac = SkillColor(p.activeDefense.skillId, true); }
                    else if (p.activeKeeper != null) { show = true; ac = SkillColor(p.activeKeeper.skillId, true); }
                    else if (p.activeBlock != null) { show = true; ac = SkillColor(p.activeBlock.skillId, true); }
                    if (show) { aura.gameObject.SetActive(true); aura.position = target + Vector3.up * 0.013f; float pulse = 1f + Mathf.Sin(Time.time * 9f) * 0.14f; aura.localScale = new Vector3(0.25f * pulse * Arena.RobotScale, 0.25f * pulse * Arena.RobotScale, 1f); var m = aura.GetComponent<Renderer>().material; m.color = new Color(ac.r, ac.g, ac.b, 0.9f); }
                    else if (aura.gameObject.activeSelf) aura.gameObject.SetActive(false);
                }
                // 名牌朝向相机
                if (rv.label != null) { rv.label.transform.rotation = Quaternion.LookRotation(Cam.transform.position - rv.label.transform.position, Vector3.up); float dist = Vector3.Distance(Cam.transform.position, rv.root.transform.position); float s = Mathf.Clamp(dist / (4.6f * Arena.RobotScale), 0.75f, 1.4f); rv.label.transform.localScale = Vector3.one * s; }
            }
            // 选中环
            var selected = engine.FindPlayer(SelectedPlayerId);
            if (selected != null && selected.team == 0) { selectRing.gameObject.SetActive(true); selectRing.position = new Vector3(selected.pos.x, 0.014f, selected.pos.z); float pulse = (0.125f + Mathf.Sin(Time.time * 6f) * 0.01f) * Arena.RobotScale; selectRing.localScale = new Vector3(pulse, pulse, 1f); }
            else selectRing.gameObject.SetActive(false);
            foreach (var b in boxes) UpdateBox(b, dt, false);
        }

        int IndexForAura(GGOPlayerRuntime p) { return p.team == 0 ? p.slotIndex : 5 + p.slotIndex; }

        void SpawnTrailParticle(Vector3 pos, Color c, V3 vel)
        {
            if (particlePool.Count == 0) return;
            var p = particlePool.Pop(); p.go.SetActive(true); p.tf.position = pos + UnityEngine.Random.insideUnitSphere * 0.03f;
            p.vel = new Vector3(-vel.x * 0.15f, 0.18f + UnityEngine.Random.value * 0.25f, -vel.z * 0.15f) + UnityEngine.Random.insideUnitSphere * 0.22f;
            p.life = p.maxLife = 0.32f + UnityEngine.Random.value * 0.3f; p.gravity = -0.25f; p.drag = 1.4f; p.startScale = 0.03f + UnityEngine.Random.value * 0.028f; p.endScale = 0f; p.color = c;
            var lightC = Color.Lerp(c, Color.white, 0.35f); p.go.GetComponent<Renderer>().material.color = new Color(lightC.r * 1.6f, lightC.g * 1.6f, lightC.b * 1.6f, 1f);
            p.tf.localScale = Vector3.one * p.startScale; particles.Add(p);
        }

        Gradient Grad(Color c, float a) { var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.Lerp(c, Color.white, 0.3f), 0f), new GradientColorKey(c, 1f) }, new[] { new GradientAlphaKey(a, 0f), new GradientAlphaKey(0f, 1f) }); return g; }

        void UpdateBox(BoxView b, float dt, bool setupMode)
        {
            if (b.boxObj == null || !b.boxObj.activeSelf) return;
            if (b.animT >= 0f)
            {
                b.animT += dt;
                float t = Mathf.Clamp01(b.animT / 0.5f);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                float bs = Arena.RobotScale;
                b.yOffset = Mathf.Lerp(0.26f, 0f, ease) * bs;
                b.boxObj.transform.localPosition = new Vector3(0, 0.07f * bs + b.yOffset, 0);
                if (t >= 1f)
                {
                    b.animT = -1f; b.yOffset = 0f; b.boxObj.transform.localPosition = new Vector3(0, 0.07f * bs, 0);
                    SparkBox(b);
                }
            }
            else
            {
                float bs = Arena.RobotScale;
                float bobY = Mathf.Sin(Time.time * 3.0f + b.slot * 1.2f) * 0.003f * bs;
                float y = 0.07f * bs + bobY + (b.inserted ? 0f : 0.24f * bs);
                b.boxObj.transform.localPosition = new Vector3(0, y, 0);
            }
            float idle = b.inserted ? (0.55f + 0.25f * Mathf.Sin(Time.time * 2.4f + b.slot)) : 0.15f;
            if (b.ledMat != null) { var c = b.ledMat.GetColor("_EmissionColor"); float l = Mathf.Max(0.01f, c.maxColorComponent); /* keep hue */ }
        }

        void SparkBox(BoxView b)
        {
            Vector3 p = b.root.transform.position + Vector3.up * 0.1f;
            Color c = b.team == 0 ? new Color(1f, 0.55f, 0.22f) : new Color(0.3f, 0.8f, 1f);
            SpawnBurst(p, c, 12, 0.5f, 0.014f, 0.35f, -0.05f, true, 1f);
            Ring(p, c, 0.02f, 0.16f, 0.35f);
        }

        void UpdateVfx(float dt)
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                var p = particles[i]; p.life -= dt;
                if (p.life <= 0f) { p.go.SetActive(false); particles.RemoveAt(i); particlePool.Push(p); continue; }
                p.vel.y -= p.gravity * dt; p.vel *= Mathf.Exp(-p.drag * dt * 0.4f);
                p.tf.position += p.vel * dt;
                float t = p.life / p.maxLife; float s = Mathf.Lerp(p.endScale, p.startScale, t);
                p.tf.localScale = Vector3.one * s * (p.go.name.StartsWith("Pool") ? 1f : 1f);
            }
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                var r = rings[i]; r.life -= dt;
                if (r.life <= 0f) { r.go.SetActive(false); rings.RemoveAt(i); ringPool.Push(r); continue; }
                float t = 1f - r.life / r.maxLife; float rad = Mathf.Lerp(r.r0, r.r1, 1f - Mathf.Pow(1f - t, 2f));
                r.tf.localScale = new Vector3(rad * 2f, rad * 2f, 1f); var c = r.color; c.a = (1f - t) * 0.9f; r.mat.color = c;
            }
            for (int i = flares.Count - 1; i >= 0; i--)
            {
                var f = flares[i]; f.life -= dt;
                if (f.life <= 0f) { f.go.SetActive(false); f.light.enabled = false; flares.RemoveAt(i); flarePool.Push(f); continue; }
                f.light.intensity = f.intensity * (f.life / f.maxLife);
            }
            shake = M.Damp(shake, 0f, 6f, dt);
        }

        // ---------- 相机 ----------
        public void SetCameraMode(int mode) { CameraMode = mode; camTheta = 0f; camPhi = 0f; }
        public void Orbit(float dx, float dy) { camTheta = M.Clamp(camTheta - dx * 0.004f, -0.75f, 0.75f); camPhi = M.Clamp(camPhi + dy * 0.003f, -0.2f, 0.42f); }

        public Color GetAccent(string playerId) => playerAccent.TryGetValue(playerId, out var c) ? c : new Color(1f, 0.75f, 0.4f);

        /// <summary>赛前预览：在战台上摆放掌上机器人，展示已装入战卡与阵型站位（不影响比赛引擎）。</summary>
        public void ShowSetupPreview(GGOConfigDatabase db, List<string> starters, string formationId)
        {
            this.db = db;
            if (previewCam != null) previewCam.enabled = true;
            if (RobotsRoot == null) return;
            for (int i = RobotsRoot.childCount - 1; i >= 0; i--) { var ch = RobotsRoot.GetChild(i); if (ch.name.StartsWith("PreviewRobot")) Destroy(ch.gameObject); }
            for (int i = 0; i < 5; i++)
            {
                var bv = boxes[i]; bv.root.transform.localPosition = new Vector3(bv.root.transform.localPosition.x, 0f, Arena.ArenaWidth * 0.5f + 0.007f);
                bv.boxObj.transform.localPosition = new Vector3(0f, (0.07f + (bv.inserted ? 0f : 0.24f)) * Arena.RobotScale, 0f);
            }
            if (starters == null || starters.Count == 0) return;
            var f = db.Formation(formationId) ?? db.Formation("chizu_diamond");
            var cards = new List<GGOCard>(); foreach (var id in starters) { var c = db.Card(id); if (c != null) cards.Add(c); }
            if (cards.Count == 0) return;
            var assign = GGOFormationSystem.Assign(cards, f);
            for (int ci = 0; ci < cards.Count; ci++)
            {
                int si = assign[ci]; if (si >= f.slots.Count) continue; var slot = f.slots[si];
                float wx = slot.x * 2f * Arena.ContainmentHalfL - Arena.ContainmentHalfL, wz = slot.z * Arena.ContainmentHalfW;
                var tmp = new GGOPlayerRuntime { card = cards[ci], team = 0 };
                var rv = BuildRobot(tmp, RobotsRoot); rv.root.name = "PreviewRobot"; rv.root.transform.position = new Vector3(wx, 0f, wz);
                rv.heading = 0f; rv.root.transform.rotation = Quaternion.identity; rv.lastPos = new Vector3(wx, 0f, wz);
                rv.root.SetActive(true);
                if (rv.label != null) { rv.label.text = cards[ci].NumberLabel; rv.label.transform.rotation = Quaternion.LookRotation(Arena.PreviewPosition - rv.label.transform.position, Vector3.up); }
            }
        }

        public void ClearMatchVisuals()
        {
            engine = null;
            if (previewCam != null) previewCam.enabled = true;
            if (RobotsRoot != null)
            {
                for (int i = RobotsRoot.childCount - 1; i >= 0; i--) { var ch = RobotsRoot.GetChild(i); if (ch.name.StartsWith("Robot_") || ch.name.StartsWith("PreviewRobot")) Destroy(ch.gameObject); }
            }
            robots.Clear(); processedSeq = 0;
            if (selectRing != null) selectRing.gameObject.SetActive(false);
            foreach (var a in auras) if (a != null) a.gameObject.SetActive(false);
            if (BallTf != null) BallTf.position = new Vector3(0f, Arena.BallRadius, 0f);
            if (ballTrail != null) ballTrail.emitting = false;
            if (ballLight != null) ballLight.enabled = false;
            // 清空粒子/环
            foreach (var p in particles) { p.go.SetActive(false); particlePool.Push(p); } particles.Clear();
            foreach (var r in rings) { r.go.SetActive(false); ringPool.Push(r); } rings.Clear();
            for (int i = boxes.Count - 1; i >= 0; i--) { boxes[i].boxObj.SetActive(false); boxes[i].playerId = null; boxes[i].inserted = false; }
        }

        void UpdateCamera(float dt, bool instant)
        {
            Vector3 wantPos, wantTarget; float fov;
            if (CameraMode == 0)
            {
                float focusX = engine != null ? Mathf.Clamp(engine.Ball.pos.x * 0.08f, -0.32f, 0.32f) : 0f;
                wantTarget = Arena.TacticalTarget + new Vector3(camTheta * 0.4f + focusX, camPhi * 0.4f, 0f);
                wantPos = Arena.TacticalPosition + new Vector3(camTheta * 1.2f, -camPhi * 0.9f, 0f);
                fov = Arena.TacticalFov;
            }
            else if (CameraMode == 1)
            {
                Vector3 b = engine != null ? new Vector3(engine.Ball.pos.x, engine.Ball.pos.y, engine.Ball.pos.z) : Vector3.zero;
                Vector3 focus = b;
                if (engine != null && FollowControlled && !string.IsNullOrEmpty(engine.ControlledPlayerId))
                {
                    var cp = engine.FindPlayer(engine.ControlledPlayerId);
                    if (cp != null) focus = new Vector3(cp.pos.x, 0.15f, cp.pos.z);
                }
                wantPos = new Vector3(focus.x * 0.55f + Arena.FollowOffset.x + camTheta, Arena.FollowOffset.y + camPhi, Arena.FollowOffset.z + focus.z * 0.25f);
                wantPos.x = Mathf.Clamp(wantPos.x, -Arena.ContainmentHalfL * 0.85f, Arena.ContainmentHalfL * 0.85f);
                wantPos.z = Mathf.Clamp(wantPos.z, Arena.FollowOffset.z - Arena.ContainmentHalfW * 0.45f, Arena.FollowOffset.z + Arena.ContainmentHalfW * 0.45f);
                wantTarget = new Vector3(focus.x * 0.85f, 0.12f, focus.z * 0.75f); fov = Arena.FollowFov;
            }
            else
            {
                wantPos = Arena.SidePosition + new Vector3(camTheta, camPhi, 0f); wantTarget = Arena.SideTarget; fov = Arena.SideFov;
            }
            if (instant) { camPos = wantPos; camTarget = wantTarget; camFov = fov; }
            else { camPos = Vector3.Lerp(camPos, wantPos, 1f - Mathf.Exp(-(CameraMode == 1 ? 4.2f : 3.6f) * dt)); camTarget = Vector3.Lerp(camTarget, wantTarget, 1f - Mathf.Exp(-4.2f * dt)); camFov = Mathf.Lerp(camFov, fov, 1f - Mathf.Exp(-3f * dt)); }
            Vector3 shakeOffset = shake > 0.0001f ? new Vector3((Mathf.PerlinNoise(Time.time * 38f, 1.3f) - 0.5f) * shake, (Mathf.PerlinNoise(2.7f, Time.time * 41f) - 0.5f) * shake, 0f) : Vector3.zero;
            camBasePos = camPos; camBaseTarget = camTarget;
            if (Cam != null) { Cam.transform.position = camPos + shakeOffset; Cam.transform.LookAt(camTarget + shakeOffset * 0.5f); Cam.fieldOfView = camFov; }
        }
    }
}
