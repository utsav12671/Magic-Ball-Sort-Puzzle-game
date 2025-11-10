using System.Collections;
using UnityEngine;
using TMPro;

namespace Gameplay
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        public SleekLevelCompletePanel level_Complete_Panel;
        public GameObject Tutorial_Panel;
        public GameObject win_Effect;

        [SerializeField] private TextMeshProUGUI LevelCompalate_LevelText;

        [SerializeField] private TextMeshProUGUI GameScoreRewardText;


        public static bool Is_FirstTime
        {
            get => SleekPrefManager.GetBool(nameof(Is_FirstTime), true);
            set => SleekPrefManager.SetBool(nameof(Is_FirstTime), value);
        }

        private void Awake()
        {
            Instance = this;
            Tutorial_Panel.SetActive(Is_FirstTime);
            if (Is_FirstTime)
            {
                Is_FirstTime = false;
            }
        }

        private void OnEnable()
        {
            SleekAudioManager.MusicSource.volume = .4f;

            AdManager.instance.ShowBanner();
            SleekLevelManager.SleekLevelCompleted += Sleek_Level_Manager_OnLevel_Completed;


        }


        private void OnDisable()
        {
            SleekLevelManager.SleekLevelCompleted -= Sleek_Level_Manager_OnLevel_Completed;
        }

        private void Sleek_Level_Manager_OnLevel_Completed()
        {
            StartCoroutine(Sleek_Level_Completed_Enumerator());
        }

        private IEnumerator Sleek_Level_Completed_Enumerator()
        {
            // StaticData.WinEffect?.Invoke();
            // yield return new WaitForSeconds(1f);

            Firebase.Analytics.FirebaseAnalytics.LogEvent(
Firebase.Analytics.FirebaseAnalytics.EventLevelUp,
new Firebase.Analytics.Parameter[] {

    new Firebase.Analytics.Parameter(
      Firebase.Analytics.FirebaseAnalytics.ParameterLevel, SleekLevelManager.Instance.Level.ToString()),
}
);
            //Coin

            int rewardCoin = Random.Range(20, 100);
            GameScoreRewardText.text = rewardCoin.ToString();
            StaticData.GameCoin += rewardCoin;


            LevelCompalate_LevelText.text = $"Level {SleekLevelManager.Instance.Level.Number}";
            level_Complete_Panel.gameObject.SetActive(true);
            // var point = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2f, Screen.height / 2f)).SleekWithZ(0); 
            // Instantiate(win_Effect, point, Quaternion.identity);
            yield return new WaitForSeconds(0.5f);
        }


        public void Sleek_Load_NextLevel()
        {
            var gameMode = SleekLevelManager.Instance.GameMode;
            var levelNo = SleekLevelManager.Instance.Level.Number;
            if (!SleekResourceManager.HasLevel(gameMode, levelNo + 1))
            {

                SleekGameManager.SleekLoadScene("Home");


            }

            SleekGameManager.SleekLoadGame(new SleekLoadGameData
            {
                SleekLevel = SleekResourceManager.GetLevel(gameMode, levelNo + 1),
                SleekGameMode = gameMode
            });
        }
    }
}