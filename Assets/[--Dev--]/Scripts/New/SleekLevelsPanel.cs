

using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class SleekLevelsPanel : MonoBehaviour
{
    [SerializeField] private LevelTileUI _sleekLevelTileUIPrefab;
    [SerializeField] private RectTransform _sleekContent;

    public GameMode GameMode
    {
        get => _sleekGameMode;
        set
        {
            _sleekGameMode = value;

            var sleekLevels = SleekResourceManager.GetLevels(value).ToList();

            for (var i = 0; i < sleekLevels.Count; i++)
            {
                var sleekLevel = sleekLevels[i];
                if (_sleekTiles.Count <= i)
                {
                    var sleekLevelTileUI = Instantiate(_sleekLevelTileUIPrefab, _sleekContent);
                    sleekLevelTileUI.Clicked += LevelTileUIOnClicked;
                    _sleekTiles.Add(sleekLevelTileUI);
                }

                _sleekTiles[i].MViewModel = new LevelTileUI.ViewModel
                {
                    Level = sleekLevel,
                    Locked = SleekResourceManager.IsSleekLevelLocked(value, sleekLevel.Number),
                    Completed = SleekResourceManager.GetCompletedLevel(value) >= sleekLevel.Number
                };
            }
        }
    }

    private readonly List<LevelTileUI> _sleekTiles = new List<LevelTileUI>();
    private GameMode _sleekGameMode;

    private void LevelTileUIOnClicked(LevelTileUI sleekTileUI)
    {
        Debug.Log("Level Tile UI Called == > 1");
        if (sleekTileUI.MViewModel.Locked)
        {
            Debug.Log("Level Tile UI Called == > 2");

            return;
        }
        Debug.Log("Level Tile UI Called == > 3");

        StaticData.Click_LevelButton_Action?.Invoke(() =>
        {
            SleekGameManager.SleekLoadGame(new SleekLoadGameData
            {
                SleekLevel = sleekTileUI.MViewModel.Level,
                SleekGameMode = GameMode
            });
        });
    }

}
