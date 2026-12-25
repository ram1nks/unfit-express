// Written with Claude; edited by Ramin: Play starts from the main menu in the editor
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>Makes Play start at the main menu, whichever scene is open. Switch it off in Tools > Unfit Express.</summary>
[InitializeOnLoad]
public static class PlayFromMainMenu
{
    private const string MenuPath = "Tools/Unfit Express/Play From Main Menu";
    private const string PrefKey = "unfit.playFromMainMenu";
    private const string MenuScene = "Assets/Scenes/MainMenu.unity";

    static PlayFromMainMenu()
    {
        EditorApplication.delayCall += Apply;
        EditorApplication.playModeStateChanged += change =>
        {
            if (change == PlayModeStateChange.EnteredEditMode)
            {
                Apply();
            }
        };
    }

    private static bool Enabled => EditorPrefs.GetBool(PrefKey, true);

    [MenuItem(MenuPath)]
    private static void Toggle()
    {
        EditorPrefs.SetBool(PrefKey, !Enabled);
        Apply();
    }

    private static void Apply()
    {
        Menu.SetChecked(MenuPath, Enabled);
        EditorSceneManager.playModeStartScene = Enabled ? AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScene) : null;
    }
}
