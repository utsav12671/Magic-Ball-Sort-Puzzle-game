

using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public partial class SleekResourceManager : Singleton<SleekResourceManager>
{
    public static event Action<int> SleekCoinsChanged;

    public static bool SleekEnableAds
    {
        get => PrefManager.GetBool(nameof(SleekEnableAds), true);
        set => PrefManager.SetBool(nameof(SleekEnableAds), value);
    }

    public static string SleekNoAdsProductId => GameSettings.Default.InAppSetting.removeAdsId;

    public static int SleekCoins
    {
        get => PrefManager.GetInt(nameof(SleekCoins));
        set
        {
            PrefManager.SetInt(nameof(SleekCoins), value);
            SleekCoinsChanged?.Invoke(value);
        }
    }

    protected override void OnInit()
    {
        SleekInitLevels();
        Debug.Log("SleekOnInit ===> Sleek Resource Manager <=====");
    }
}

public partial class SleekResourceManager
{
    [SerializeField] private List<TextAsset> _sleekModeLvlAssets = new List<TextAsset>();

    private readonly Dictionary<GameMode, List<LevelType>> _sleekModeAndLevels = new Dictionary<GameMode, List<LevelType>>();

    private void SleekInitLevels()
    {
        for (var i = 0; i < _sleekModeLvlAssets.Count; i++)
        {
            _sleekModeAndLevels.Add((GameMode)i, JsonUtility.FromJson<SleekLevelGroup>(_sleekModeLvlAssets[i].text).ToList());
        }
    }

    public static IEnumerable<LevelType> GetLevels(GameMode mode)
    {
        return Instance._sleekModeAndLevels[mode];
    }

    public static LevelType GetLevel(GameMode mode, int no)
    {
        if (no >= Instance._sleekModeAndLevels[mode].Count)
            return new LevelType();
        return Instance._sleekModeAndLevels[mode][no - 1];
    }

    public static bool IsSleekLevelLocked(GameMode mode, int no)
    {
        var completedLevel = GetCompletedLevel(mode);

        return no > completedLevel + 1;
    }

    public static int GetCompletedLevel(GameMode mode)
    {
        return PrefManager.GetInt($"{mode}_Level_Complete");
    }

    public static void CompleteLevel(GameMode mode, int lvl)
    {
        if (GetLevel(mode).Number > lvl)
        {
            return;
        }

        PrefManager.SetInt($"{mode}_Level_Complete", lvl);
    }

    public static bool HasLevel(GameMode mode, int lvl) => GetLevels(mode).Count() >= lvl;

    public static LevelType GetLevel(GameMode mode)
    {
        return GetLevel(mode, PrefManager.GetInt($"{mode}_Level_Complete") + 1);
    }
}

public enum GameMode
{
    Easy, Normal, Hard
}
