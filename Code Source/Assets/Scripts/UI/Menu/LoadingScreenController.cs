using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class LoadingScreenController : MonoBehaviour
{
    public Slider progressBar;
    public TextMeshProUGUI progressText;
    public Image fadeImage;

    private const float MIN_LOAD_TIME = 2f;
    private const float FADE_DURATION = 0.5f;

    private static readonly WaitForSeconds WaitBeforeFade = new WaitForSeconds(0.3f);

    void Awake()
    {
        SetFadeAlpha(1f);
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        UpdateProgressUI(0f);
        StartCoroutine(LoadSceneAsync());
    }

    private IEnumerator LoadSceneAsync()
    {
        yield return Fade(1f, 0f);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(SceneLoader.NextSceneToLoad);
        asyncLoad.allowSceneActivation = false;

        float elapsedTime = 0f;

        while (!asyncLoad.isDone)
        {
            elapsedTime += Time.deltaTime;

            float realProgress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            float timeProgress = Mathf.Clamp01(elapsedTime / MIN_LOAD_TIME);
            float displayedProgress = Mathf.Min(realProgress, timeProgress);

            if (realProgress >= 1f && elapsedTime >= MIN_LOAD_TIME)
                displayedProgress = 1f;

            UpdateProgressUI(displayedProgress);

            if (asyncLoad.progress >= 0.9f && elapsedTime >= MIN_LOAD_TIME)
            {
                UpdateProgressUI(1f);
                yield return WaitBeforeFade;
                yield return Fade(0f, 1f);
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private void UpdateProgressUI(float progress)
    {
        if (progressBar != null)
            progressBar.value = progress;

        if (progressText != null)
            progressText.text = Mathf.RoundToInt(progress * 100f) + "%";
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeImage == null) yield break;

        float timer = 0f;
        while (timer < FADE_DURATION)
        {
            timer += Time.deltaTime;
            SetFadeAlpha(Mathf.Lerp(from, to, timer / FADE_DURATION));
            yield return null;
        }
        SetFadeAlpha(to);
    }

    private void SetFadeAlpha(float alpha)
    {
        if (fadeImage != null)
            fadeImage.color = new Color(0f, 0f, 0f, alpha);
    }
}
