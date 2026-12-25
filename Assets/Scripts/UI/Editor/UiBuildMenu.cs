// Written with Claude; edited by Ahmet: Build UI editor command
using System.Collections.Generic;
using UnfitExpress.Audio;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace UnfitExpress.UI.EditorTools
{
    /// <summary>
    /// Rebuilds the whole UI from code. Running it again replaces everything under the game scene's canvas,
    /// the screens in Assets/UI/Screens and the MainMenu scene, so make lasting changes in the builders.
    /// </summary>
    internal static class UiBuildMenu
    {
        private const string GameScene = "Assets/Scenes/PortoTransit.unity";
        private const string MenuScene = "Assets/Scenes/MainMenu.unity";

        [MenuItem("Tools/Unfit Express/Build UI")]
        private static void Build()
        {
            if (Application.isPlaying)
            {
                Debug.LogError("Stop play mode before building the UI.");
                return;
            }

            var game = EditorSceneManager.GetActiveScene();
            if (game.path != GameScene)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    return;
                }

                game = EditorSceneManager.OpenScene(GameScene);
            }

            UiArtBaker.BakeSprites();
            RoadMap map = UiArtBaker.BakeCityMap();
            AddQualityLevels();
            SubScreen howTo = MenuUiBuilder.BuildHowTo();
            SubScreen settings = MenuUiBuilder.BuildSettings();
            SubScreen credits = MenuUiBuilder.BuildCredits();

            GameUiBuilder.Build(map, howTo, settings);
            EditorSceneManager.MarkSceneDirty(game);
            EditorSceneManager.SaveScene(game);

            var session = new SerializedObject(Object.FindFirstObjectByType<GameSession>());
            var facts = new MenuUiBuilder.RunFacts { Stops = StopNames(), Seconds = session.FindProperty("runDuration").floatValue };
            MenuUiBuilder.BuildMainMenuScene(MenuScene, facts, Object.FindFirstObjectByType<AudioManager>(), howTo, settings, credits);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MenuScene, true), new EditorBuildSettingsScene(GameScene, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Unfit Express UI built.");
        }

        private static string[] StopNames()
        {
            var items = new List<CargoItem>(Object.FindObjectsByType<CargoItem>(FindObjectsSortMode.None));
            items.Sort((a, b) => a.WeightKg.CompareTo(b.WeightKg));
            return items.ConvertAll(item => item.Destination.DoorstepName).ToArray();
        }

        /// <summary>"PC Low" and "PC High" beside the existing "PC" level, for the Graphics setting.</summary>
        private static void AddQualityLevels()
        {
            UniversalRenderPipelineAsset low = CopyPipeline("PC_Low_RPAsset", asset =>
            {
                asset.FindProperty("m_RenderScale").floatValue = 0.8f;
                asset.FindProperty("m_MainLightShadowmapResolution").intValue = 1024;
                asset.FindProperty("m_ShadowDistance").floatValue = 35f;
                asset.FindProperty("m_ShadowCascadeCount").intValue = 1;
            });
            UniversalRenderPipelineAsset high = CopyPipeline("PC_High_RPAsset", asset =>
            {
                asset.FindProperty("m_MSAA").intValue = 4;
                asset.FindProperty("m_MainLightShadowmapResolution").intValue = 4096;
                asset.FindProperty("m_ShadowDistance").floatValue = 90f;
            });

            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            SerializedProperty levels = settings.FindProperty("m_QualitySettings");
            AddLevel(levels, "PC Low", low);
            AddLevel(levels, "PC High", high);
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        private static UniversalRenderPipelineAsset CopyPipeline(string name, System.Action<SerializedObject> edit)
        {
            string path = $"Assets/Settings/{name}.asset";
            var copy = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (copy != null)
            {
                return copy;
            }

            AssetDatabase.CopyAsset("Assets/Settings/PC_RPAsset.asset", path);
            copy = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            var data = new SerializedObject(copy);
            edit(data);
            data.ApplyModifiedPropertiesWithoutUndo();
            return copy;
        }

        private static void AddLevel(SerializedProperty levels, string name, UniversalRenderPipelineAsset pipeline)
        {
            int source = -1;
            for (int i = 0; i < levels.arraySize; i++)
            {
                string existing = levels.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue;
                if (existing == name)
                {
                    return;
                }

                if (existing == "PC")
                {
                    source = i;
                }
            }

            // A new element starts as a copy of the last one, so move a copy of "PC" to the end.
            levels.GetArrayElementAtIndex(source).DuplicateCommand();
            levels.MoveArrayElement(source + 1, levels.arraySize - 1);
            SerializedProperty level = levels.GetArrayElementAtIndex(levels.arraySize - 1);
            level.FindPropertyRelative("name").stringValue = name;
            level.FindPropertyRelative("customRenderPipeline").objectReferenceValue = pipeline;
        }
    }
}
