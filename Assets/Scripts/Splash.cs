using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class Splash : MonoBehaviour
{
    public static Splash instance;
    public static bool IsLoad = false;

    public RectTransform Logo;

    private void Awake()
    {
        instance = this;
    }

    [Header("UI References")]
    public Slider progressBar;   // Assign a UI Slider
    public TMPro.TextMeshProUGUI progressText;    // Assign a UI Text (optional)

    private float targetProgress = 0f;

    public void Start()
    {
        Application.targetFrameRate = 90;
        StartCoroutine(LoadSceneAsync("MainMenu"));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            // Unity progress (0–0.9f range)
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            targetProgress = progress;

            // Smooth fill
            while (progressBar.value < targetProgress)
            {
                float speed = Random.Range(.1f,1f);
                progressBar.value += Time.deltaTime * speed; // speed of fill
                progressBar.value = Mathf.Min(progressBar.value, targetProgress);

                if (progressText != null)
                    progressText.text = "Loading..." + (progressBar.value * 100f).ToString("F0") + "%";

                yield return null;
            }

            if (progress >= 1f)
            {

                yield return new WaitUntil(() => IsLoad);
                yield return new WaitForSeconds(Random.Range(.5f,1.5f)); // small delay
                Debug.Log("load scene active === >  ");

                Logo.transform.DOLocalMoveY(1200,1f).SetEase(Ease.InBack).OnComplete(() =>
                {

                operation.allowSceneActivation = true;
                });
            }

            yield return null;
        }
    }
}