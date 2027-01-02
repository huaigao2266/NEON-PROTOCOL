#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates MainMenu and Combat scenes and registers them in the correct build order.</summary>
[InitializeOnLoad]
public static class EnsureBuildScene
{
    private const string MenuPath = "Assets/Scenes/MainMenu.unity";
    private const string OldMainPath = "Assets/Scenes/Main.unity";
    private const string CombatPath = "Assets/Scenes/Combat.unity";

    static EnsureBuildScene()
    {
        EditorApplication.delayCall += Ensure;
    }

    private static void Ensure()
    {
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");

        // Preserve the existing empty Main scene as the combat prototype scene.
        if (!File.Exists(CombatPath) && File.Exists(OldMainPath))
        {
            string error = AssetDatabase.MoveAsset(OldMainPath, CombatPath);
            if (!string.IsNullOrEmpty(error))
            {
                Debug.LogError("NEON PROTOCOL: Could not rename Main.unity to Combat.unity: " + error);
                return;
            }
        }

        if (!File.Exists(CombatPath))
        {
            Scene combat = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (!EditorSceneManager.SaveScene(combat, CombatPath))
            {
                Debug.LogError("NEON PROTOCOL: Could not create Combat scene.");
                return;
            }
        }

        // Put the combat bootstrap directly into Combat so loading this scene starts gameplay.
        Scene combatScene = EditorSceneManager.OpenScene(CombatPath, OpenSceneMode.Single);
        if (Object.FindObjectOfType<GameBootstrap>() == null)
        {
            new GameObject("NEON_CombatBootstrap").AddComponent<GameBootstrap>();
            EditorSceneManager.SaveScene(combatScene);
        }

        if (!File.Exists(MenuPath))
        {
            Scene menu = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("NEON_MainMenu");
            root.AddComponent<MainMenuBootstrap>();
            if (!EditorSceneManager.SaveScene(menu, MenuPath))
            {
                Debug.LogError("NEON PROTOCOL: Could not create MainMenu scene.");
                return;
            }
        }
        else
        {
            Scene menu = EditorSceneManager.OpenScene(MenuPath, OpenSceneMode.Single);
            if (Object.FindObjectOfType<MainMenuBootstrap>() == null)
            {
                new GameObject("NEON_MainMenu").AddComponent<MainMenuBootstrap>();
                EditorSceneManager.SaveScene(menu);
            }
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuPath, true),
            new EditorBuildSettingsScene(CombatPath, true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("NEON PROTOCOL: MainMenu is startup scene; Combat loads only after Start Mission.");
    }
}
#endif
