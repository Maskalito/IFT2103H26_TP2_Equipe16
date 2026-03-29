using TMPro;
using UnityEngine;

public class TruckValueUI : MonoBehaviour
{
    public TextMeshProUGUI valueText;

    private void Start()
    {
        TruckStorage.OnStoredValueChanged += UpdateValueUI;
        UpdateValueUI(0);
    }

    private void OnDestroy()
    {
        TruckStorage.OnStoredValueChanged -= UpdateValueUI;
    }

    private void UpdateValueUI(int value)
    {
        if (valueText != null)
        {
            valueText.text = $"     Gold secured : ${value}";
        }
    }
}
