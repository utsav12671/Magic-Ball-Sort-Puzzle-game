

using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public partial class SleekResourceManager : SleekSingleton<SleekResourceManager>
{
    public static event Action<int> SleekCoinsChanged;

    public static bool SleekEnableAds
    {
        get => SleekPrefManager.GetBool(nameof(SleekEnableAds), true);
        set => SleekPrefManager.SetBool(nameof(SleekEnableAds), value);
    }

    public static int SleekCoins
    {
        get => SleekPrefManager.GetInt(nameof(SleekCoins));
        set
        {
            SleekPrefManager.SetInt(nameof(SleekCoins), value);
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
        return SleekPrefManager.GetInt($"{mode}_Level_Complete");
    }

    public static void CompleteLevel(GameMode mode, int lvl)
    {
        if (GetLevel(mode).Number > lvl)
        {
            return;
        }

        SleekPrefManager.SetInt($"{mode}_Level_Complete", lvl);
    }

    public static bool HasLevel(GameMode mode, int lvl) => GetLevels(mode).Count() >= lvl;

    public static LevelType GetLevel(GameMode mode)
    {
        return GetLevel(mode, SleekPrefManager.GetInt($"{mode}_Level_Complete") + 1);
    }
}

public enum GameMode
{
    Easy, Normal, Hard
}
