using System;
using DG.Tweening;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class FadeEffect : MonoBehaviour
{
    public static FadeEffect i;

    public CanvasGroup _canvasGroup;

    public void OnEnable()
    {
        StaticData.FadeEffect += Doanim;
        StaticData.LoadSceneAction += SceneLoad;

    }

    private void OnDisable()
    {
        StaticData.FadeEffect -= Doanim;
        StaticData.LoadSceneAction -= SceneLoad;

    }

    private void Awake()
    {
        if (i == null)
        {
            i = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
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

    void SceneLoad(string scenename)
    {
        Debug.Log("Load scene ==> " + scenename);
        StaticData.FadeEffect?.Invoke(() =>
        {
        SceneManager.LoadScene(scenename);
        });
        //StartCoroutine(LoadSceneAsync(scenename));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;
        Debug.Log("Running Oparation " + operation.isDone);

        while (!operation.isDone)
        {
            Debug.Log("Running Oparation " + operation.isDone);

            Debug.Log("opration Is Not Done  " + sceneName);

            yield return null;
        }

        Debug.Log("Running Oparation " + operation.isDone);

        if (operation.isDone)
        {
            Debug.Log("opration Is Done  ");

            StaticData.FadeEffect?.Invoke(() =>
            {
                operation.allowSceneActivation = true;
            });
        }


    }
}


