using UnityEditor;
using UnityEditor.SceneManagement;

public class SceneChangeManager
{
    [MenuItem("Scene/Splash")] // Splash
    public static void SplasScene()
    {
        OpenScene("Assets/Scenes/Splash.unity");
    }

     [MenuItem("Scene/Home")] // Main Menu
    public static void MainMenuScene()
    {
        OpenScene("Assets/Scenes/Home.unity");
    }

    [MenuItem("Scene/Game")] // Game
    public static void GameScene()
    {
        OpenScene("Assets/Scenes/Game.unity");
    }

     private static void OpenScene(string scenePath)
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            EditorSceneManager.OpenScene(scenePath);
        }
    }
}
