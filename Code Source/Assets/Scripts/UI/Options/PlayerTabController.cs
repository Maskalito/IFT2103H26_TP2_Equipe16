using UnityEngine;
using UnityEngine.UI;

public class PlayerTabController : MonoBehaviour
{
    [Header("Boutons d'onglet")]
    public Button btnInputs;
    public Button btnAxis;

    [Header("Sections")]
    public GameObject inputsSection;
    public GameObject axisSection;

    [Header("Highlight Colors")]
    public Color selectedColor = new Color(0.83f, 0.40f, 0.04f, 1f);
    public Color deselectedColor = new Color(0.12f, 0.12f, 0.12f, 1f);

    private void OnEnable()
    {
        btnInputs.onClick.AddListener(ShowInputs);
        btnAxis.onClick.AddListener(ShowAxis);
        ShowInputs();
    }

    private void OnDisable()
    {
        btnInputs.onClick.RemoveListener(ShowInputs);
        btnAxis.onClick.RemoveListener(ShowAxis);
    }

    private void ShowInputs()
    {
        if (inputsSection != null) inputsSection.SetActive(true);
        if (axisSection != null) axisSection.SetActive(false);
        SetButtonColor(btnInputs, true);
        SetButtonColor(btnAxis, false);
    }

    private void ShowAxis()
    {
        if (inputsSection != null) inputsSection.SetActive(false);
        if (axisSection != null) axisSection.SetActive(true);
        SetButtonColor(btnInputs, false);
        SetButtonColor(btnAxis, true);
    }

    private void SetButtonColor(Button btn, bool selected)
    {
        if (btn == null) return;
        var img = btn.GetComponent<Image>();
        if (img != null) img.color = selected ? selectedColor : deselectedColor;
    }
}
