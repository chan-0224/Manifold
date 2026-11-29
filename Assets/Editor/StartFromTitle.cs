using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class StartFromTitle
{
    static StartFromTitle()
    {
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Title.unity");
    }
}
