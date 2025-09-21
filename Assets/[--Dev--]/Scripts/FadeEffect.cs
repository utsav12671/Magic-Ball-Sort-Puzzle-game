using System;
using DG.Tweening;
using UnityEngine;
using System.Collections;

public class FadeEffect : MonoBehaviour
{
    public static FadeEffect i;

    public CanvasGroup _canvasGroup;

    public void OnEnable()
    {
        StaticData.FadeEffect += Doanim;
    }

    private void OnDisable()
    {
        StaticData.FadeEffect -= Doanim;
    }

    private void Awake()
    {
        if (i == null)
        {
            i = this;
            DontDestroyOnLoad(this);
        }
    }

    void Doanim(Action _action = null)
    {
        StartCoroutine(FadeAnimation(_action));
    }
    IEnumerator FadeAnimation(Action _action = null)
    {

        yield return new WaitForEndOfFrame();

        DOTween.To(() => _canvasGroup.alpha, x => _canvasGroup.alpha = x, 1f, .5f).OnComplete(() =>
        {
            _action.Invoke();
            DOTween.To(() => _canvasGroup.alpha, x => _canvasGroup.alpha = x, 0f, .5f);
        });

    }

}
