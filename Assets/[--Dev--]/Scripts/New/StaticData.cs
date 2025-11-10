using System;
using System.Collections;
using UnityEngine;


public class StaticData
{
    public static Action<Action> Click_LevelButton_Action = delegate { };

    public static Action<Action> FadeEffect = delegate { };

    public static Action<string> LoadSceneAction = delegate { };

    public static Action<bool> IsAuidoEnableDisable = delegate { };

    private const string GameCoinKey = "GameCoin";

    public static int CurrantGameMode;

    public static int GameCoin
    {
        set => PlayerPrefs.SetInt(GameCoinKey, value);
        get => PlayerPrefs.GetInt(GameCoinKey);
    }

}
