using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    [Header("Main Panel")]
    public GameObject gameOverPanel;
    public CanvasGroup panelCanvasGroup;

    [Header("Title")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI subtitleText;

    [Header("Stats Rows")]
    public GameObject goldRow;
    public TextMeshProUGUI goldLabel;
    public TextMeshProUGUI goldValue;

    public GameObject bonusRow;
    public TextMeshProUGUI bonusLabel;
    public TextMeshProUGUI bonusValue;

    public GameObject totalRow;
    public TextMeshProUGUI totalLabel;
    public TextMeshProUGUI totalValue;

    [Header("Buttons")]
    public GameObject buttonsContainer;
    public Button restartButton;
    public Button mainMenuButton;

    [Header("Settings")]
    public float rowAppearDelay = 0.5f;
    public float countDuration = 1.5f;
    public float panelFadeDuration = 0.3f;

    private bool _isSubscribed;

    private readonly string[] _victoryMessages = {
        "PAYDAY!", "HEIST COMPLETE!", "CLEAN GETAWAY!", "MISSION ACCOMPLISHED!"
    };

    private readonly string[] _defeatMessages = {
        "BUSTED!", "GAME OVER", "WASTED!", "YOU GOT CAUGHT!"
    };

    private readonly string[] _victorySubtitles = {
        "You made it out with the loot!", "The crew escaped successfully!",
        "Nobody saw you coming!", "Another successful heist!"
    };

    private readonly string[] _defeatSubtitles = {
        "All crew members were captured.", "The guards got you.",
        "Better luck next time.", "You'll need a better plan."
    };

    void Awake()
    {
        TrySubscribe();
    }

    void OnEnable()
    {
        TrySubscribe();
    }

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        HideAllRows();
        TrySubscribe();
    }

    void Update()
    {
        if (!_isSubscribed)
            TrySubscribe();
    }

    void TrySubscribe()
    {
        if (GameManager.Instance != null && !_isSubscribed)
        {
            GameManager.Instance.OnGameEnd += ShowGameOver;
            _isSubscribed = true;
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null && _isSubscribed)
            GameManager.Instance.OnGameEnd -= ShowGameOver;

        if (restartButton != null)
            restartButton.onClick.RemoveListener(OnRestartButtonClick);
        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(OnMainMenuButtonClick);
    }

    void HideAllRows()
    {
        if (goldRow != null) goldRow.SetActive(false);
        if (bonusRow != null) bonusRow.SetActive(false);
        if (totalRow != null) totalRow.SetActive(false);
        if (buttonsContainer != null) buttonsContainer.SetActive(false);
        if (subtitleText != null) subtitleText.gameObject.SetActive(false);
    }

    void ShowGameOver(int lootValue, bool isVictory)
    {
        gameObject.SetActive(true);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        SetupButtons();
        StartCoroutine(ShowGameOverSequence(lootValue, isVictory));
    }

    void SetupButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(OnRestartButtonClick);
            restartButton.interactable = true;
        }
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(OnMainMenuButtonClick);
            mainMenuButton.interactable = true;
        }
    }

    IEnumerator ShowGameOverSequence(int lootValue, bool isVictory)
    {
        HideAllRows();

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = true;
            panelCanvasGroup.blocksRaycasts = true;
        }

        yield return StartCoroutine(FadePanel(0f, 1f));

        int msgIndex = Random.Range(0, isVictory ? _victoryMessages.Length : _defeatMessages.Length);

        if (titleText != null)
        {
            titleText.text = isVictory ? _victoryMessages[msgIndex] : _defeatMessages[msgIndex];
            titleText.color = isVictory ? new Color(1f, 0.84f, 0f) : new Color(1f, 0.2f, 0.2f);
        }

        yield return new WaitForSecondsRealtime(rowAppearDelay);

        if (subtitleText != null)
        {
            subtitleText.gameObject.SetActive(true);
            subtitleText.text = isVictory
                ? _victorySubtitles[msgIndex % _victorySubtitles.Length]
                : _defeatSubtitles[msgIndex % _defeatSubtitles.Length];
        }

        yield return new WaitForSecondsRealtime(rowAppearDelay);

        if (isVictory)
        {
            if (goldRow != null)
            {
                goldRow.SetActive(true);
                if (goldLabel != null) goldLabel.text = "GOLD COLLECTED";
                yield return StartCoroutine(CountUp(goldValue, 0, lootValue, "$"));
            }

            yield return new WaitForSecondsRealtime(rowAppearDelay);

            int bonus = CalculateBonus(lootValue);
            if (bonusRow != null && bonus > 0)
            {
                bonusRow.SetActive(true);
                if (bonusLabel != null) bonusLabel.text = "STEALTH BONUS";
                yield return StartCoroutine(CountUp(bonusValue, 0, bonus, "+$"));
            }

            yield return new WaitForSecondsRealtime(rowAppearDelay);

            int total = lootValue + bonus;
            if (totalRow != null)
            {
                totalRow.SetActive(true);
                if (totalLabel != null) totalLabel.text = "TOTAL EARNINGS";
                yield return StartCoroutine(CountUp(totalValue, 0, total, "$"));
            }
        }
        else
        {
            if (goldRow != null)
            {
                goldRow.SetActive(true);
                if (goldLabel != null) goldLabel.text = "GOLD LOST";
                if (goldValue != null)
                {
                    goldValue.text = "$0";
                    goldValue.color = new Color(1f, 0.3f, 0.3f);
                }
            }

            yield return new WaitForSecondsRealtime(rowAppearDelay);

            if (totalRow != null)
            {
                totalRow.SetActive(true);
                if (totalLabel != null) totalLabel.text = "TOTAL EARNINGS";
                if (totalValue != null)
                {
                    totalValue.text = "$0";
                    totalValue.color = new Color(1f, 0.3f, 0.3f);
                }
            }
        }

        yield return new WaitForSecondsRealtime(rowAppearDelay * 2);

        if (buttonsContainer != null)
            buttonsContainer.SetActive(true);
    }

    int CalculateBonus(int lootValue)
    {
        if (NightGuardManager.Instance != null)
        {
            float multiplier = NightGuardManager.Instance.StealthMultiplier;
            return Mathf.RoundToInt(lootValue * 0.5f * multiplier);
        }
        return 0;
    }

    IEnumerator CountUp(TextMeshProUGUI textElement, int from, int to, string prefix = "")
    {
        if (textElement == null) yield break;

        float elapsed = 0f;
        while (elapsed < countDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / countDuration;
            t = t * t * (3f - 2f * t);

            int current = Mathf.RoundToInt(Mathf.Lerp(from, to, t));
            textElement.text = prefix + current.ToString("N0");
            yield return null;
        }

        textElement.text = prefix + to.ToString("N0");
    }

    IEnumerator FadePanel(float from, float to)
    {
        if (panelCanvasGroup == null) yield break;

        float elapsed = 0f;
        while (elapsed < panelFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / panelFadeDuration);
            yield return null;
        }
        panelCanvasGroup.alpha = to;
    }

    public void OnRestartButtonClick()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartGame();
    }

    public void OnMainMenuButtonClick()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToMainMenu();
    }
}
