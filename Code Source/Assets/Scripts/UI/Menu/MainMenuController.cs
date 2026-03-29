using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public CanvasGroup mainMenuPanel;
    public CanvasGroup optionsPanel;

    [Header("Buttons")]
    public Button singlePlayerButton;
    public Button multiPlayerButton;
    public Button optionButton;
    public Button quitButton;
    public Button backButton;

    private const float TRANSITION_DURATION = 0.3f;
    private bool _isTransitioning;

    void Start()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.SetPreferredControlScheme(0, "Keyboard&Mouse");
            InputManager.Instance.SetPreferredControlScheme(1, "Gamepad");
            InputManager.Instance.SaveSettings(0);
            InputManager.Instance.SaveSettings(1);
        }

        singlePlayerButton.onClick.AddListener(OnSinglePlayerClicked);
        multiPlayerButton.onClick.AddListener(OnMultiPlayerClicked);
        optionButton.onClick.AddListener(OnOptionClicked);
        quitButton.onClick.AddListener(OnQuitClicked);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);

        if (optionsPanel != null)
            optionsPanel.gameObject.SetActive(true);

        ShowPanel(mainMenuPanel);
        HidePanel(optionsPanel);
    }

    private void OnSinglePlayerClicked()
    {
        PlayerPrefs.SetInt("IsMultiplayer", 0);
        SceneFadeManager.Instance.LoadSceneWithFade("GameScene");
    }

    private void OnMultiPlayerClicked()
    {
        PlayerPrefs.SetInt("IsMultiplayer", 1);
        SceneFadeManager.Instance.LoadSceneWithFade("GameScene");
    }

    private void OnOptionClicked()
    {
        if (!_isTransitioning)
            StartCoroutine(TransitionToOptions());
    }

    private void OnBackClicked()
    {
        if (!_isTransitioning)
            StartCoroutine(TransitionToMainMenu());
    }

    private void OnQuitClicked()
    {
        Application.Quit();
    }

    private IEnumerator TransitionToOptions()
    {
        _isTransitioning = true;
        yield return FadePanel(mainMenuPanel, 1f, 0f);
        SetPanelInteractable(mainMenuPanel, false);
        SetPanelInteractable(optionsPanel, true);
        yield return FadePanel(optionsPanel, 0f, 1f);
        _isTransitioning = false;
    }

    private IEnumerator TransitionToMainMenu()
    {
        _isTransitioning = true;
        yield return FadePanel(optionsPanel, 1f, 0f);
        SetPanelInteractable(optionsPanel, false);
        SetPanelInteractable(mainMenuPanel, true);
        yield return FadePanel(mainMenuPanel, 0f, 1f);
        _isTransitioning = false;
    }

    private IEnumerator FadePanel(CanvasGroup panel, float from, float to)
    {
        if (panel == null) yield break;

        float timer = 0f;
        while (timer < TRANSITION_DURATION)
        {
            timer += Time.deltaTime;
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
