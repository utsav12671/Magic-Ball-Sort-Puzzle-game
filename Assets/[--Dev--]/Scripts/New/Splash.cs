using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Splash : MonoBehaviour
{
    public static bool IsLoad = false;

 
    [Header("UI References")]
    public Slider progressBar;   // Assign a UI Slider
    public TMPro.TextMeshProUGUI progressText;    // Assign a UI Text (optional)

    private float targetProgress = 0f;

    public void Start()
    {
        Application.targetFrameRate = 90;
        StaticData.FadeEffect?.Invoke(() =>
        {
            StartCoroutine(LoadSceneAsync("Home"));
        });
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
                float speed = Random.Range(.1f, 1f);
                progressBar.value += Time.deltaTime * speed; // speed of fill
                progressBar.value = Mathf.Min(progressBar.value, targetProgress);

                if (progressText != null)
                    progressText.text = "Loading..." + (progressBar.value * 100f).ToString("F0") + "%";

                yield return null;
            }

            if (progress >= 1f)
            {
                //yield return new WaitUntil(() => IsLoad);
                yield return new WaitForSeconds(Random.Range(.5f, 1.5f)); // small delay
                Debug.Log("load scene active === >  ");
                StaticData.FadeEffect?.Invoke(() =>
                {
                    operation.allowSceneActivation = true;
                });
            }

            yield return null;
        }
    }
}