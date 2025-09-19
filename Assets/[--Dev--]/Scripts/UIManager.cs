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
        [SerializeField] LevelsPanel _LevelPanel;

        public CanvasGroup FadeImage;

        public List<Panels> AllPanel;

        private void OnEnable()
        {
            StaticData.Click_LevelButton_Action += Click_LevelButton;

            AdManager.instance.ShowBanner();
            //AdManager.instance.ShopAppOpen();
        }

        private void Awake()
        {
            i = this;
        }

        IEnumerator FadeEffect(Action _action = null)
        {
            yield return new WaitForEndOfFrame();

            DOTween.To(() => FadeImage.alpha, x => FadeImage.alpha = x, 1f, .5f).OnComplete(() =>
            {
                _action.Invoke();
                DOTween.To(() => FadeImage.alpha, x => FadeImage.alpha = x, 0f, .5f);
            });
        }


        public void EnableSinglePanel(PanelStat _state)
        {
            StartCoroutine(FadeEffect(() =>
            {
                foreach (Panels item in AllPanel)
                    item.Panel.SetActive(false);
                AllPanel.Find(x => x.State == _state).Panel.SetActive(true);
            }));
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
        #endregion

        #region LevelScreen
        public void LevelScreen_BackButton()
        {
            EnableSinglePanel(PanelStat.SelectionPanel);
        }

        public void Click_LevelButton(Action _action)
        {
            StartCoroutine(FadeEffect(() => {
                _action?.Invoke();
            }));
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
