

using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using System.Collections;

public class SleekLevelsPanel : MonoBehaviour
{
    [SerializeField] private SleekLevelTileUI _sleekLevelTileUIPrefab;
    [SerializeField] private RectTransform _sleekContent;

    private void OnEnable()
    {
            GameMode = (GameMode)StaticData.CurrantGameMode;

    }

    private void OnDisable()
    {
        foreach (SleekLevelTileUI item in _sleekTiles)
        {
            Destroy(item);
        }

        _sleekTiles.Clear();
    }


    public GameMode GameMode
    {
        get => _sleekGameMode;
        set
        {
            _sleekGameMode = value;
            StopAllCoroutines();
            StartCoroutine(SpawnLevelsCoroutine(value));

            //var sleekLevels = SleekResourceManager.GetLevels(value).ToList();

            //for (var i = 0; i < sleekLevels.Count; i++)
            //{
            //    var sleekLevel = sleekLevels[i];
            //    if (_sleekTiles.Count <= i)
            //    {
            //        var sleekLevelTileUI = Instantiate(_sleekLevelTileUIPrefab, _sleekContent);
            //         sleekLevelTileUI.transform.DOScale(Vector2.one, .5f).SetEase(Ease.OutFlash).SetDelay(i/10);
            //        sleekLevelTileUI.SleekClicked += LevelTileUIOnClicked;
            //        _sleekTiles.Add(sleekLevelTileUI);
            //    }

            //    _sleekTiles[i].MViewModel = new SleekLevelTileUI.SleekViewModel
            //    {
            //        SleekLevel = sleekLevel,
            //        SleekLocked = SleekResourceManager.IsSleekLevelLocked(value, sleekLevel.Number),
            //        SleekCompleted = SleekResourceManager.GetCompletedLevel(value) >= sleekLevel.Number
            //    };
            //}
        }
    }

    IEnumerator SpawnLevelsCoroutine(GameMode value)
    {
        var sleekLevels = SleekResourceManager.GetLevels(value).ToList();

        int j = 0;

        for (var i = 0; i < sleekLevels.Count; i++)
        {
            j++;
            var sleekLevel = sleekLevels[i];
            if (_sleekTiles.Count <= i)
            {
                var sleekLevelTileUI = Instantiate(_sleekLevelTileUIPrefab, _sleekContent);
                sleekLevelTileUI.transform.localScale = Vector3.zero;
                sleekLevelTileUI.transform
                               .DOScale(Vector2.one, 0.5f)
                               .SetEase(Ease.OutBack);  
                    sleekLevelTileUI.SleekClicked += LevelTileUIOnClicked;
                _sleekTiles.Add(sleekLevelTileUI);
            }

            _sleekTiles[i].MViewModel = new SleekLevelTileUI.SleekViewModel
            {
                SleekLevel = sleekLevel,
                SleekLocked = SleekResourceManager.IsSleekLevelLocked(value, sleekLevel.Number),
                SleekCompleted = SleekResourceManager.GetCompletedLevel(value) >= sleekLevel.Number
            };

            if (j == 4)
            {
                j = 0;
            yield return new WaitForSeconds(0.1f);
            }
        }
    }

    private readonly List<SleekLevelTileUI> _sleekTiles = new List<SleekLevelTileUI>();
    private GameMode _sleekGameMode;

    private void LevelTileUIOnClicked(SleekLevelTileUI sleekTileUI)
    {
        Debug.Log("Level Tile UI Called == > 1");
        if (sleekTileUI.MViewModel.SleekLocked)
        {
            Debug.Log("Level Tile UI Called == > 2");

            return;
        }
        Debug.Log("Level Tile UI Called == > 3");

        StaticData.Click_LevelButton_Action?.Invoke(() =>
        {
            SleekGameManager.SleekLoadGame(new SleekLoadGameData
            {
                SleekLevel = sleekTileUI.MViewModel.SleekLevel,
                SleekGameMode = GameMode
            });
        });
    }

}
