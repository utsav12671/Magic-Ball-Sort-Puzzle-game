using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

namespace MainMenu
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager i;
        [SerializeField] GameObject _HomePanel;
        [SerializeField] GameObject _GameModePanel;
        [SerializeField] SleekLevelsPanel _LevelPanel;

        public List<Panels> AllPanel;
        [SerializeField] private TMPro.TextMeshProUGUI CoinText;

        private void OnEnable()
        {
            StaticData.Click_LevelButton_Action += Click_LevelButton;

            AdManager.instance.ShowBanner();

            SleekAudioManager.MusicSource.volume = 1;
            //AdManager.instance.ShopAppOpen();
            CoinText.text = StaticData.GameCoin.ToString();
        }

        private void Awake()
        {
            i = this;
        }

        public void EnableSinglePanel(PanelStat _state)
        {
            StaticData.FadeEffect?.Invoke(() =>
            {
                foreach (Panels item in AllPanel)
                    item.Panel.SetActive(false);
                AllPanel.Find(x => x.State == _state).Panel.SetActive(true);
            });
        }


        #region Button Click

        #region Home Screen
        public void Play_ButtonClick()
        {
            EnableSinglePanel(PanelStat.SelectionPanel);
        }
        #endregion

        #region SelectionScreen
        public void ModeSelection_ButtonClick(int i)
        {

            var levelsPanel = _LevelPanel;
            levelsPanel.GameMode = (GameMode)i;
            EnableSinglePanel(PanelStat.LevelPanel);
        }

        public void SelectionButton_back()
        {
            EnableSinglePanel(PanelStat.HomePanel);
        }

        #endregion

        #region LevelScreen
        public void LevelScreen_BackButton()
        {
            EnableSinglePanel(PanelStat.SelectionPanel);
        }

        public void Click_LevelButton(Action _action)
        {
           
                _action?.Invoke();
            
        }
        #endregion

        #endregion
    }

    public enum PanelStat
    {
        HomePanel,
        SelectionPanel,
        LevelPanel
    }


    [System.Serializable]
    public class Panels
    {
        public string Panelname;
        public GameObject Panel;
        public PanelStat State;
    }
}
