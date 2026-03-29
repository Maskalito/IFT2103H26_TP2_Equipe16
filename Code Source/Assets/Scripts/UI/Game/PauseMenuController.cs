using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class PauseMenuController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [Header("Canvas Root")]
    public GameObject canvasRoot;

    [Header("Panels")]
    public CanvasGroup pauseMenuPanel;
    public CanvasGroup optionsPanel;

    [Header("Buttons")]
    public Button resumeButton;
    public Button optionsButton;
    public Button mainMenuButton;
    public Button backButton;

    private const float TRANSITION_DURATION = 0.3f;
    private bool _isTransitioning;

    void Start()
    {
        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);
        if (optionsButton != null)
            optionsButton.onClick.AddListener(OpenOptions);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(BackToMenu);
        if (backButton != null)
            backButton.onClick.AddListener(CloseOptions);

        if (optionsPanel != null)
            optionsPanel.gameObject.SetActive(true);

        HidePanel(pauseMenuPanel);
        HidePanel(optionsPanel);

        if (canvasRoot != null)
            canvasRoot.SetActive(false);
    }

    void OnDestroy()
    {
        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(Resume);
        if (optionsButton != null)
            optionsButton.onClick.RemoveListener(OpenOptions);
        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(BackToMenu);
        if (backButton != null)
            backButton.onClick.RemoveListener(CloseOptions);
    }

    void Update()
    {
        if (RebindActionUI.IsRebinding) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            HandleEscape();
        }
    }

    private bool IsGameOverVisible()
    {
        var root = canvasRoot != null ? canvasRoot : gameObject;
        var gameOverUI = root.GetComponentInChildren<GameOverUI>(true);
        if (gameOverUI != null && gameOverUI.gameOverPanel != null)
            return gameOverUI.gameOverPanel.activeSelf;
        return false;
    }

    private void HandleEscape()
    {
        if (_isTransitioning) return;

        if (IsGameOverVisible()) return;

        if (optionsPanel != null && optionsPanel.alpha > 0.5f)
        {
            CloseOptions();
        }
        else if (IsPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        if (IsGameOverVisible()) return;

        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (canvasRoot != null)
            canvasRoot.SetActive(true);

        HidePanel(optionsPanel);
        ShowPanel(pauseMenuPanel);
    }

    public void Resume()
    {
        if (_isTransitioning) return;

        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        HidePanel(pauseMenuPanel);
        HidePanel(optionsPanel);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (canvasRoot != null && !IsGameOverVisible())
            canvasRoot.SetActive(false);
    }

    public void OpenOptions()
    {
        if (!_isTransitioning)
            StartCoroutine(TransitionToOptions());
    }

    public void CloseOptions()
    {
        if (!_isTransitioning)
            StartCoroutine(TransitionToPauseMenu());
    }

    public void BackToMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToMainMenu();
    }

    private IEnumerator TransitionToOptions()
    {
        _isTransitioning = true;
        yield return FadePanel(pauseMenuPanel, 1f, 0f);
        SetPanelInteractable(pauseMenuPanel, false);
        SetPanelInteractable(optionsPanel, true);
        yield return FadePanel(optionsPanel, 0f, 1f);
        _isTransitioning = false;
    }

    private IEnumerator TransitionToPauseMenu()
    {
        _isTransitioning = true;
        yield return FadePanel(optionsPanel, 1f, 0f);
        SetPanelInteractable(optionsPanel, false);
        SetPanelInteractable(pauseMenuPanel, true);
        yield return FadePanel(pauseMenuPanel, 0f, 1f);
        _isTransitioning = false;
    }

    private IEnumerator FadePanel(CanvasGroup panel, float from, float to)
    {
        if (panel == null) yield break;

        float timer = 0f;
        while (timer < TRANSITION_DURATION)
        {
            timer += Time.unscaledDeltaTime;
            panel.alpha = Mathf.Lerp(from, to, timer / TRANSITION_DURATION);
            yield return null;
        }
        panel.alpha = to;
    }

    private void ShowPanel(CanvasGroup panel)
    {
        if (panel == null) return;
        panel.alpha = 1f;
        SetPanelInteractable(panel, true);
    }

    private void HidePanel(CanvasGroup panel)
    {
        if (panel == null) return;
        panel.alpha = 0f;
        SetPanelInteractable(panel, false);
    }

    private void SetPanelInteractable(CanvasGroup panel, bool interactable)
    {
        if (panel == null) return;
        panel.interactable = interactable;
        panel.blocksRaycasts = interactable;
    }
}