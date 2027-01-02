#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Creates and registers a saved entry scene before CI builds.
/// The actual prototype arena is spawned by GameBootstrap at runtime.
/// </summary>
[InitializeOnLoad]
public static class EnsureBuildScene
{
    private const string ScenePath = "Assets/Scenes/Main.unity";

    static EnsureBuildScene()
    {
        // Wait until the editor has finished loading its project state.
        EditorApplication.delayCall += Ensure;
    }

    private static void Ensure()
    {
        if (!Directory.Exists("Assets/Scenes"))
            Directory.CreateDirectory("Assets/Scenes");

        if (!File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError("NEON PROTOCOL: Failed to create Assets/Scenes/Main.unity");
                return;
            }

            AssetDatabase.Refresh();
            Debug.Log("NEON PROTOCOL: Created Assets/Scenes/Main.unity.");
        }

        var scenes = EditorBuildSettings.scenes;
        foreach (var entry in scenes)
        {
            if (entry.path == ScenePath && entry.enabled)
                return;
        }

        var updated = new EditorBuildSettingsScene[scenes.Length + 1];
        for (int i = 0; i < scenes.Length; i++)
            updated[i] = scenes[i];

        updated[scenes.Length] = new EditorBuildSettingsScene(ScenePath, true);
        EditorBuildSettings.scenes = updated;
        Debug.Log("NEON PROTOCOL: Added Main.unity to the build scene list.");
    }
}
#endif
