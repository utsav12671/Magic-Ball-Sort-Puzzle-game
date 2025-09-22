using UnityEngine;
using UnityEngine.UI;
using Gameplay;

public class GamePlayPanel : MonoBehaviour
{
    [SerializeField] private Button _undoBtn;
    [SerializeField] private TMPro.TextMeshProUGUI _lvlTxt;

    private void Start()
    {
        _lvlTxt.text = $"Level {LevelManager.Instance.Level.Number}";
    }

    public void OnClickUndo()
    {
        LevelManager.Instance.OnClickUndo();
    }

    public void OnClickRestart()
    {
        SleekGameManager.SleekLoadGame(new SleekLoadGameData
        {
            SleekLevel = LevelManager.Instance.Level,
            SleekGameMode = LevelManager.Instance.GameMode,
        });
    }

    public void OnClickSkip()
    {
        SleekResourceManager.CompleteLevel(LevelManager.Instance.GameMode, LevelManager.Instance.Level.Number);
        UIManager.Instance.LoadNextLevel();
    }

    public void OnClickMenu()
    {

        SleekGameManager.SleekLoadScene("MainMenu");
    }

    private void Update()
    {
        _undoBtn.interactable = LevelManager.Instance.HaveUndo;
    }
}