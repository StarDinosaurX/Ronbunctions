#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoadAttribute]
public static class DefaultSceneLoader
{
    static DefaultSceneLoader()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Tools/Set Bootstraper Scene")]
    public static void SetStartScene()
    {
        // Load the scene asset from your project path
        SceneAsset targetScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Management.unity");
        UnityEngine.Debug.Log("Trying to set start scene");
        if (targetScene != null)
        {
            // Force Unity to boot into this scene when entering Play Mode
            EditorSceneManager.playModeStartScene = targetScene;
            UnityEngine.Debug.Log($"Play Mode start scene set to: {targetScene.name}");
        } else
        {
            UnityEngine.Debug.Log("It didnt work");
        }
    }

    [MenuItem("Tools/Clear Start Scene")]
    public static void ClearStartScene()
    {
        // Reset to default behavior (opens the currently active scene)
        EditorSceneManager.playModeStartScene = null;
        UnityEngine.Debug.Log("Clearing the start scene");
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        // Execute right before the engine spins up the state
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            string scenePath = "Assets/Scenes/Management.unity"; // Update your path
            SceneAsset startScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);

            if (startScene != null)
            {
                // Assigning this forces the target scene asset onto the internal engine state
                EditorSceneManager.playModeStartScene = startScene;
            }
            else
            {
                UnityEngine.Debug.LogWarning($"[ForceStartScene] Could not locate start scene at: {scenePath}");
            }
        }
    }


}
#endif