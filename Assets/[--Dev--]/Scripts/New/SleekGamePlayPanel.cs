using UnityEngine;
using UnityEngine.UI;
using Gameplay;

public class SleekGamePlayPanel : MonoBehaviour
{
    [SerializeField] private Button Sleek_undoBtn;
    [SerializeField] private TMPro.TextMeshProUGUI Sleek_lvlTxt;

    private void Start()
    {
        Sleek_lvlTxt.text = $"Level {SleekLevelManager.Instance.Level.Number}";
    }

    public void SleekOnClickUndo()
    {
        SleekLevelManager.Instance.SleekOnClickUndo();
    }

    public void SleekOnClickRestart()
    {
        SleekGameManager.SleekLoadGame(new SleekLoadGameData
        {
            SleekLevel = SleekLevelManager.Instance.Level,
            SleekGameMode = SleekLevelManager.Instance.GameMode,
        });
    }

    public void SleekOnClickSkip()
    {
        SleekResourceManager.CompleteLevel(SleekLevelManager.Instance.GameMode, SleekLevelManager.Instance.Level.Number);
        UIManager.Instance.LoadNextLevel();
    }

    public void SleekOnClickMenu()
    {

        SleekGameManager.SleekLoadScene("MainMenu");
    }

    private void Update()
    {
        Sleek_undoBtn.interactable = SleekLevelManager.Instance.HaveUndo;
    }
}