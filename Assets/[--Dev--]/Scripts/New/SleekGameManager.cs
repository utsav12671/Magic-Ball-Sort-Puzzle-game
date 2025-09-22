using UnityEngine;

public partial class SleekGameManager : MonoBehaviour
{
    public static int SleekTotalGameCount
    {
        get => PrefManager.GetInt(nameof(SleekTotalGameCount));
        set => PrefManager.SetInt(nameof(SleekTotalGameCount), value);
    }

    public static SleekLoadGameData SleekLoadGameData { get; set; }

    protected void SleekOnInit()
    {
        Application.targetFrameRate = 60;
    }
}

public partial class SleekGameManager
{
    // ReSharper disable once FlagArgument
    public static void SleekLoadScene(string sceneName)
    {
        StaticData.LoadSceneAction?.Invoke(sceneName);
        // SceneManager.LoadScene(sceneName);
    }

    public static void SleekLoadGame(SleekLoadGameData data)
    {
        SleekLoadGameData = data;
        SleekLoadScene("Main");
    }
}

public struct SleekLoadGameData
{
    public GameMode SleekGameMode { get; set; }
    public LevelType SleekLevel { get; set; }
}
