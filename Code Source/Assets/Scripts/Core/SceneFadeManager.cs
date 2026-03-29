using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SceneFadeManager : MonoBehaviour
{
    public static SceneFadeManager Instance { get; private set; }

    public Image fadeImage;

    private const float FADE_DURATION = 0.5f;
    private bool _isFading;

    void Awake()
    {
        Instance = this;
        if (Application.isPlaying)
        {
            SetFadeAlpha(1f);
            SetRaycastBlock(true);
        }
    }

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    public IEnumerator FadeIn()
    {
        yield return Fade(1f, 0f);
        SetRaycastBlock(false);
    }

    public void LoadSceneWithFade(string sceneName)
    {
        if (!_isFading)
            StartCoroutine(FadeOutAndLoad(sceneName));
    }

    private IEnumerator FadeOutAndLoad(string sceneName)
    {
        _isFading = true;
        SetRaycastBlock(true);
        yield return Fade(0f, 1f);
        SceneLoader.LoadScene(sceneName);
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

    private void SetRaycastBlock(bool block)
    {
        if (fadeImage != null)
            fadeImage.raycastTarget = block;
    }
}
