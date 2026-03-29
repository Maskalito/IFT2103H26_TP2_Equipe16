using TMPro;
using UnityEngine;

public class CashCounter : MonoBehaviour
{
    public TextMeshProUGUI cashText;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCashChanged += UpdateCashUI;
            UpdateCashUI(GameManager.Instance.TotalCash);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCashChanged -= UpdateCashUI;
        }
    }

    private void UpdateCashUI(int newCash)
    {
        if (cashText != null)
        {
            cashText.text = $"${newCash}";
        }
    }
}