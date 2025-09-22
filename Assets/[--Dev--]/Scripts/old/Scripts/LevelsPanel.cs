
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelsPanel : MonoBehaviour
{
    [SerializeField] private LevelTileUI _levelTileUIPrefab;
    [SerializeField] private RectTransform _content;



    public GameMode GameMode
    {
        get => _gameMode;
        set
        {
            _gameMode = value;

            var levels = SleekResourceManager.GetLevels(value).ToList();

            for (var i = 0; i < levels.Count; i++)
            {
                var level = levels[i];
                if (_tiles.Count <= i)
                {
                    var levelTileUI = Instantiate(_levelTileUIPrefab, _content);
                    levelTileUI.Clicked += LevelTileUIOnClicked;
                    _tiles.Add(levelTileUI);
                }

                _tiles[i].MViewModel = new LevelTileUI.ViewModel
                {
                    Level = level,
                    Locked = SleekResourceManager.IsSleekLevelLocked(value, level.Number),
                    Completed = SleekResourceManager.GetCompletedLevel(value) >= level.Number
                };
            }

        }
    }



    private readonly List<LevelTileUI> _tiles = new List<LevelTileUI>();
    private GameMode _gameMode;


    private void LevelTileUIOnClicked(LevelTileUI tileUI)
    {

        if (tileUI.MViewModel.Locked)
        {
            return;
        }
        StaticData.Click_LevelButton_Action?.Invoke(() =>
        {
            SleekGameManager.SleekLoadGame(new SleekLoadGameData
            {
                SleekLevel = tileUI.MViewModel.Level,
                SleekGameMode = GameMode
            });
        });
    }
}