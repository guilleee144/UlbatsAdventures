#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

// Editor option: Tools > Play From Menu
// Enabled: pressing Play always starts in the Menu scene.
// Disabled: Play starts in the scene that is currently open (useful to test a specific level).
[InitializeOnLoad]
public static class PlayFromMenu
{
    const string MenuScenePath = "Assets/Scenes/Menu.unity";
    const string PrefKey = "Ulbat_PlayFromMenu_v3";
    const string ItemName = "Tools/Play From Menu";

    static bool Enabled
    {
        get { return EditorPrefs.GetBool(PrefKey, false); }
        set { EditorPrefs.SetBool(PrefKey, value); }
    }

    static PlayFromMenu()
    {
        Apply();
    }

    static void Apply()
    {
        if (Enabled)
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath);
        else
            EditorSceneManager.playModeStartScene = null;
    }

    [MenuItem(ItemName)]
    static void Toggle()
    {
        Enabled = !Enabled;
        Apply();
    }

    [MenuItem(ItemName, true)]
    static bool ToggleValidate()
    {
        Menu.SetChecked(ItemName, Enabled);
        return true;
    }
}
#endif
