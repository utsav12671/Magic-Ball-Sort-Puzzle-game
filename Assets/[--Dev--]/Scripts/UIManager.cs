using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;
using DG.Tweening;

namespace MainMenu
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager i;
        [SerializeField] GameObject _HomePanel;
        [SerializeField] GameObject _GameModePanel;
        [SerializeField] LevelsPanel _LevelPanel;

        public CanvasGroup FadeImage;

        private void OnEnable()
        {
            AdManager.instance.ShowBanner();
            AdManager.instance.ShopAppOpen();
        }

        private void Awake()
        {
            i = this;
        }

        public void Play_ButtonClick()
        {
            StartCoroutine(FadeEffect(() =>
             {
                 _GameModePanel.SetActive(true);
                 _LevelPanel.gameObject.SetActive(false);
                 _HomePanel.SetActive(false);
             }));
        }

        IEnumerator FadeEffect(Action _action = null)
        {
            yield return new WaitForEndOfFrame();

            DOTween.To(() => FadeImage.alpha, x => FadeImage.alpha = x, 1f, .5f).OnComplete(() => {
                _action.Invoke();
                DOTween.To(() => FadeImage.alpha, x => FadeImage.alpha = x, 0f, .5f);
            });

        }


        public void ModeSelection_ButtonClick(int i)
        {

           StartCoroutine( FadeEffect(() =>
            {
                var levelsPanel = _LevelPanel;
                levelsPanel.GameMode = (GameMode)i;
                _LevelPanel.gameObject.SetActive(true);
                _GameModePanel.SetActive(false);
                _HomePanel.SetActive(false);
            }));
        }
    }
}
