using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GGO.EditorTools
{
    /// <summary>
    /// 一键生成 Unity 工程资产：原作配置 ScriptableObject、URP 管线、启动场景、构建设置、Windows 可执行文件。
    /// 批处理入口：-executeMethod GGO.EditorTools.GGOProjectBuilder.BuildAll / BuildWindows
    /// </summary>
    public static class GGOProjectBuilder
    {
        const string ConfigDir = "Assets/Config/Generated";
        const string ResourcesDir = "Assets/Resources";
        const string ScenePath = "Assets/Scenes/GGOArena.unity";
        const string SettingsDir = "Assets/Settings";
        const string DatabasePath = "Assets/Resources/GGOConfigDatabase.asset";

        static void EnsureDir(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }

        static T SaveAsset<T>(T obj, string path) where T : ScriptableObject
        {
            if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(obj, path);
            return obj;
        }

        [MenuItem("GGO/Build All (Config + URP + Scene)")]
        public static void BuildAll()
        {
            try
            {
                EnsureDir(ConfigDir);
                EnsureDir(ResourcesDir);
                EnsureDir(SettingsDir);
                EnsureDir("Assets/Scenes");
                AssetDatabase.Refresh();

                // 1) 原作数据资产
                var cards = GGODatabaseSeeder.Cards();
                var skills = GGODatabaseSeeder.Skills();
                var leaders = GGODatabaseSeeder.Leaders();
                var formations = GGODatabaseSeeder.Formations();
                var arrays = GGODatabaseSeeder.BattleArrays();
                var teams = GGODatabaseSeeder.Teams();

                var savedCards = new List<GGOCard>();
                foreach (var c in cards) savedCards.Add(SaveAsset(c, $"{ConfigDir}/Card_{c.playerId}.asset"));
                var savedSkills = new List<GGOSkillDef>();
                foreach (var s in skills) savedSkills.Add(SaveAsset(s, $"{ConfigDir}/Skill_{s.skillId}.asset"));
                var savedLeaders = new List<GGOLeaderDef>();
                foreach (var l in leaders) savedLeaders.Add(SaveAsset(l, $"{ConfigDir}/Leader_{l.leaderId}.asset"));
                var savedFormations = new List<GGOFormationDef>();
                foreach (var f in formations) savedFormations.Add(SaveAsset(f, $"{ConfigDir}/Formation_{f.formationId}.asset"));
                var savedArrays = new List<GGOBattleArrayDef>();
                foreach (var a in arrays) savedArrays.Add(SaveAsset(a, $"{ConfigDir}/Array_{a.arrayId}.asset"));
                var savedTeams = new List<GGOTeamDef>();
                foreach (var t in teams) savedTeams.Add(SaveAsset(t, $"{ConfigDir}/Team_{t.teamId}.asset"));

                // 2) 把技能引用回填到战卡（按 ownerPlayerIds / comboParticipants）
                foreach (var c in savedCards)
                {
                    c.skillIds.Clear(); c.comboSkillIds.Clear(); c.humanMachineSkillIds.Clear();
                    foreach (var s in savedSkills)
                    {
                        bool owner = s.ownerPlayerIds.Contains(c.playerId);
                        bool participant = s.comboParticipants.Contains(c.playerId);
                        if (!owner && !participant) continue;
                        if (s.skillType == GGOSkillType.Combo) c.comboSkillIds.Add(s.skillId);
                        else if (s.skillType == GGOSkillType.HumanMachine) c.humanMachineSkillIds.Add(s.skillId);
                        else c.skillIds.Add(s.skillId);
                        if (s.skillType == GGOSkillType.Combo && (s.syncCost > 0 || s.requiredLeaderIds.Count > 0 || !string.IsNullOrEmpty(s.requiredLeaderId)))
                            c.humanMachineSkillIds.Add(s.skillId);
                    }
                    if (c.playerId == "baiyasi_wildhorse" || c.playerId == "baiyasi_glider")
                        c.pendingSkillNotes.Add("目前没有可靠资料确认专属绝招，不配置未经证实的技能");
                    if (c.playerId == "chizu_shield")
                        c.pendingSkillNotes.Add("神盾/逆转传球已配置；三档神盾判定与参数为游戏设计建议非官方；黑暗神盾为修罗门克隆版本，不配置给原版战盾");
                    EditorUtility.SetDirty(c);
                }

                // 3) 配置总库
                var db = ScriptableObject.CreateInstance<GGOConfigDatabase>();
                db.cards = savedCards; db.skills = savedSkills; db.leaders = savedLeaders;
                db.formations = savedFormations; db.battleArrays = savedArrays; db.teams = savedTeams;
                SaveAsset(db, DatabasePath);
                db.BuildIndex();

                // 第二阶段统一场地配置（场景/引擎/AI/技能/摄像机统一读取）
                var arenaCfg = GGOArenaConfig.CreateDefault();
                SaveAsset(arenaCfg, ResourcesDir + "/GGOArenaConfig.asset");

                // 将运行时用到的内置 shader 通过 Resources 材质桥接进构建（否则 Shader.Find 在 Player 中返回 null）
                var stdMat = new Material(Shader.Find("Standard")); stdMat.name = "GGO_StdBridge";
                string stdPath = ResourcesDir + "/GGO_StdBridge.mat";
                if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(stdPath) != null) AssetDatabase.DeleteAsset(stdPath);
                AssetDatabase.CreateAsset(stdMat, stdPath);
                var unlitMat = new Material(Shader.Find("Sprites/Default")); unlitMat.name = "GGO_UnlitBridge";
                string unlitPath = ResourcesDir + "/GGO_UnlitBridge.mat";
                if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(unlitPath) != null) AssetDatabase.DeleteAsset(unlitPath);
                AssetDatabase.CreateAsset(unlitMat, unlitPath);

                // 4) URP 管线
                SetupURP();

                // 5) 启动场景
                BuildScene();

                // 6) 项目设置
                PlayerSettings.productName = "GGO 超智能足球";
                PlayerSettings.companyName = "GGO Prototype";
                PlayerSettings.defaultScreenWidth = 1600;
                PlayerSettings.defaultScreenHeight = 900;
                PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
                PlayerSettings.resizableWindow = true;
                PlayerSettings.runInBackground = true;
                PlayerSettings.colorSpace = ColorSpace.Linear;
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.ggo.prototype");

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"GGO_BUILD_ALL_OK cards={savedCards.Count} skills={savedSkills.Count} leaders={savedLeaders.Count} formations={savedFormations.Count} arrays={savedArrays.Count} teams={savedTeams.Count}");
            }
            catch (Exception e)
            {
                Debug.LogError("GGO_BUILD_ALL_FAILED " + e);
                throw;
            }
        }

        static void SetupURP()
        {
            // 使用 Unity 内置前向渲染管线（Standard shader + 实时阴影 + 自定义程序化材质/泛光）。
            // 不通过脚本生成 URP RendererData（其内部 ShaderResources/PostProcessData 引用无法由脚本可靠初始化）。
            try
            {
                string rendererPath = $"{SettingsDir}/GGO_URP_Renderer.asset";
                string pipelinePath = $"{SettingsDir}/GGO_URP_Pipeline.asset";
                if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(rendererPath) != null) AssetDatabase.DeleteAsset(rendererPath);
                if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(pipelinePath) != null) AssetDatabase.DeleteAsset(pipelinePath);
                GraphicsSettings.renderPipelineAsset = null;
                QualitySettings.renderPipeline = null;
                AssetDatabase.SaveAssets();
                Debug.Log("GGO_RENDERER_OK Builtin forward renderer (no URP asset)");
            }
            catch (Exception e)
            {
                Debug.LogWarning("GGO_RENDERER_SETUP_WARNING " + e.Message);
            }
        }

        static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("GGOApp");
            go.AddComponent<GGOApp>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("GGO_SCENE_OK " + ScenePath);
        }

        [MenuItem("GGO/Build Windows Player")]
        public static void BuildWindows()
        {
            try
            {
                if (!File.Exists(ScenePath)) BuildAll();
                string buildDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Build"));
                EnsureDir(buildDir);
                string exePath = Path.Combine(buildDir, "GGOArena.exe");
                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = exePath,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                };
                var report = BuildPipeline.BuildPlayer(options);
                Debug.Log($"GGO_BUILD_WINDOWS_RESULT {report.summary.result} size={report.summary.totalSize} time={report.summary.totalTime} errors={report.summary.totalErrors}");
                if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                    throw new Exception("Windows build failed: " + report.summary.result);
                Debug.Log("GGO_BUILD_WINDOWS_OK " + exePath);
            }
            catch (Exception e)
            {
                Debug.LogError("GGO_BUILD_WINDOWS_FAILED " + e);
                throw;
            }
        }
    }
}
