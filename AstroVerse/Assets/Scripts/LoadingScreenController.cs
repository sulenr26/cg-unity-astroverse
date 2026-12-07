using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LoadingScreenController : MonoBehaviour
{
    public Slider loadingBar;
    public TMP_Text percentageText;

    public string nextScene = "Museum";
    public float minimumLoadingTime = 3f;

    void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(LoadScene());
    }

    IEnumerator LoadScene()
    {
        loadingBar.value = 0f;
        percentageText.text = "0%";

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(nextScene);

        operation.allowSceneActivation = false;

        float elapsedTime = 0f;
        float progress = 0f;

        while (progress < 1f)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float realProgress =
                Mathf.Clamp01(operation.progress / 0.9f);

            float timeProgress =
                Mathf.Clamp01(elapsedTime / minimumLoadingTime);

            progress = Mathf.Min(realProgress, timeProgress);

            loadingBar.value = progress;

            percentageText.text =
                Mathf.FloorToInt(progress * 100f) + "%";

            yield return null;
        }

        percentageText.text = "100%";
        loadingBar.value = 1f;

        yield return new WaitForSecondsRealtime(0.3f);

        operation.allowSceneActivation = true;
    }
}