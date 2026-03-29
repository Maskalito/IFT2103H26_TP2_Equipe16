using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsTabController : MonoBehaviour
{
    [Header("Panneaux de contenu")]
    public GameObject p1Panel;
    public GameObject p2Panel;

    [Header("Boutons d'onglet")]
    public Button btnP1;
    public Button btnP2;

    [Header("Highlight Colors")]
    public Color selectedColor = new Color(0.83f, 0.40f, 0.04f, 1f);
    public Color deselectedColor = new Color(0.12f, 0.12f, 0.12f, 1f);

    private void Start()
    {
        bool isGameScene = SceneManager.GetActiveScene().name == "GameScene";
        bool showP2 = !isGameScene || GameManager.Instance == null || GameManager.Instance.IsMultiplayer;

        btnP1.onClick.AddListener(() => ShowPanel(0));

        if (showP2)
        {
            btnP2.onClick.AddListener(() => ShowPanel(1));
        }
        else
        {
            if (btnP2 != null) btnP2.gameObject.SetActive(false);
            if (p2Panel != null) p2Panel.SetActive(false);
        }

        ShowPanel(0);
    }

    private void ShowPanel(int playerIndex)
    {
        if (p1Panel != null) p1Panel.SetActive(playerIndex == 0);
        if (p2Panel != null) p2Panel.SetActive(playerIndex == 1);
        SetButtonColor(btnP1, playerIndex == 0);
        SetButtonColor(btnP2, playerIndex == 1);
    }

    private void SetButtonColor(Button btn, bool selected)
    {
        if (btn == null) return;
        var img = btn.GetComponent<Image>();
        if (img != null) img.color = selected ? selectedColor : deselectedColor;
    }
}
