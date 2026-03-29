using UnityEngine;
using UnityEngine.UI;
public class GameplaySettingsUI : MonoBehaviour
{
    [Header("Difficulty Buttons")]
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;

    [Header("Highlight Colors")]
    public Color selectedColor   = new Color(0.83f, 0.40f, 0.04f, 1f);
    public Color deselectedColor = new Color(0.12f, 0.12f, 0.12f, 1f);

    private void OnEnable()
    {
        Populate();
        easyButton.onClick.AddListener(OnEasyClicked);
        mediumButton.onClick.AddListener(OnMediumClicked);
        hardButton.onClick.AddListener(OnHardClicked);
    }

    private void OnDisable()
    {
        easyButton.onClick.RemoveListener(OnEasyClicked);
        mediumButton.onClick.RemoveListener(OnMediumClicked);
        hardButton.onClick.RemoveListener(OnHardClicked);
    }

    private void Populate()
    {
        if (DifficultyManager.Instance == null) return;
        HighlightSelected(DifficultyManager.Instance.CurrentDifficulty);
    }

    private void OnEasyClicked()
    {
        DifficultyManager.Instance?.SetDifficulty(Difficulty.Easy);
        HighlightSelected(Difficulty.Easy);
    }

    private void OnMediumClicked()
    {
        DifficultyManager.Instance?.SetDifficulty(Difficulty.Medium);
        HighlightSelected(Difficulty.Medium);
    }

    private void OnHardClicked()
    {
        DifficultyManager.Instance?.SetDifficulty(Difficulty.Hard);
        HighlightSelected(Difficulty.Hard);
    }

    private void HighlightSelected(Difficulty selected)
    {
        SetButtonColor(easyButton,   selected == Difficulty.Easy);
        SetButtonColor(mediumButton, selected == Difficulty.Medium);
        SetButtonColor(hardButton,   selected == Difficulty.Hard);
    }

    private void SetButtonColor(Button btn, bool isSelected)
    {
        if (btn == null) return;
        var img = btn.GetComponent<Image>();
        if (img != null)
            img.color = isSelected ? selectedColor : deselectedColor;
    }
}
