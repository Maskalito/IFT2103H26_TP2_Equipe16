using UnityEngine;
using UnityEngine.UI;

public class ThrowPowerBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform barBackground;
    [SerializeField] private RectTransform cursor;
    [SerializeField] private Image fillImage;

    [Header("Colors")]
    [SerializeField] private Color lowPowerColor = Color.green;
    [SerializeField] private Color midPowerColor = Color.yellow;
    [SerializeField] private Color highPowerColor = Color.red;

    [Header("Settings")]
    [SerializeField] private float barHeight = 200f;

    private CanvasGroup _canvasGroup;
    private float _currentPower;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        if (_canvasGroup != null)
            _canvasGroup.alpha = 1f;
    }

    public void Hide()
    {
        if (_canvasGroup != null)
            _canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }

    public void SetPower(float power)
    {
        _currentPower = Mathf.Clamp01(power);

        UpdateCursorPosition();
        UpdateFillColor();
    }

    private void UpdateCursorPosition()
    {
        if (cursor == null || barBackground == null) return;

        float yPos = Mathf.Lerp(-barHeight / 2f, barHeight / 2f, _currentPower);
        cursor.anchoredPosition = new Vector2(cursor.anchoredPosition.x, yPos);
    }

    private void UpdateFillColor()
    {
        if (fillImage == null) return;

        Color targetColor;
        if (_currentPower < 0.5f)
        {
            targetColor = Color.Lerp(lowPowerColor, midPowerColor, _currentPower * 2f);
        }
        else
        {
            targetColor = Color.Lerp(midPowerColor, highPowerColor, (_currentPower - 0.5f) * 2f);
        }

        fillImage.color = targetColor;
        fillImage.fillAmount = _currentPower;
    }

    public static ThrowPowerBar Create(Transform parent)
    {
        GameObject barObj = new GameObject("ThrowPowerBar");
        barObj.transform.SetParent(parent, false);

        RectTransform rect = barObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.9f, 0.3f);
        rect.anchorMax = new Vector2(0.95f, 0.7f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        ThrowPowerBar powerBar = barObj.AddComponent<ThrowPowerBar>();

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(barObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        powerBar.barBackground = bgRect;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(barObj.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2, 2);
        fillRect.offsetMax = new Vector2(-2, -2);
        Image fillImg = fillObj.AddComponent<Image>();
        fillImg.color = Color.green;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Vertical;
        fillImg.fillOrigin = 0;
        powerBar.fillImage = fillImg;

        GameObject cursorObj = new GameObject("Cursor");
        cursorObj.transform.SetParent(barObj.transform, false);
        RectTransform cursorRect = cursorObj.AddComponent<RectTransform>();
        cursorRect.sizeDelta = new Vector2(40f, 8f);
        cursorRect.anchoredPosition = Vector2.zero;
        Image cursorImg = cursorObj.AddComponent<Image>();
        cursorImg.color = Color.white;
        powerBar.cursor = cursorRect;

        powerBar.barHeight = 200f;
        powerBar.Hide();

        return powerBar;
    }
}
