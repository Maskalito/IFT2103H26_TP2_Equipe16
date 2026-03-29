using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SplashScreenController : MonoBehaviour
{
    public float displayDuration = 3f;
    public bool waitForInput = true;
    public float fadeDuration = 1f;
    public Image fadeImage;

    private float _timer;
    private float _fadeTimer;
    private bool _canContinue;
    private bool _isFading;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        SetFadeAlpha(0f);
    }

    void Update()
    {
        if (_isFading)
        {
            _fadeTimer += Time.deltaTime;
            SetFadeAlpha(Mathf.Clamp01(_fadeTimer / fadeDuration));

            if (_fadeTimer >= fadeDuration)
                SceneManager.LoadScene("LoadingScene");
            return;
        }

        _timer += Time.deltaTime;

        if (_timer >= displayDuration)
            _canContinue = true;

        if (_canContinue && waitForInput && AnyInputPressed())
            StartFade();
        else if (_canContinue && !waitForInput)
            StartFade();
    }

    private bool AnyInputPressed()
    {
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
               (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
    }

    private void StartFade()
    {
        _isFading = true;
        _fadeTimer = 0f;
    }

    private void SetFadeAlpha(float alpha)
    {
        if (fadeImage != null)
            fadeImage.color = new Color(0f, 0f, 0f, alpha);
    }
}
