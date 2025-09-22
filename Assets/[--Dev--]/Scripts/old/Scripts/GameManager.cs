using UnityEngine;
using UnityEngine.SceneManagement;

    public partial class GameManager : MonoBehaviour
    {
        public static int TOTAL_GAME_COUNT
        {
            get => PrefManager.GetInt(nameof(TOTAL_GAME_COUNT));
            set => PrefManager.SetInt(nameof(TOTAL_GAME_COUNT),value);
        }

        public static LoadGameData LoadGameData { get; set; }


        protected  void OnInit()
        {
            Application.targetFrameRate = 60;
        }
    }

    public partial class GameManager
    {
        

        // ReSharper disable once FlagArgument
        public static void LoadScene(string sceneName)
        {
        StaticData.LoadSceneAction?.Invoke(sceneName);
                    //SceneManager.LoadScene(sceneName);
         
        }


        public static void LoadGame(LoadGameData data)
        {
            LoadGameData = data;
            LoadScene("Main");
        }

    }


public struct LoadGameData
{
    public GameMode GameMode { get; set; }
    public LevelType Level { get; set; }
}