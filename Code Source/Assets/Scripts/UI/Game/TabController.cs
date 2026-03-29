using System;
using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Serializable]
    public class Tab
    {
        public string label;
        public Button button;
        public GameObject panel;
    }

    public Tab[] tabs;
    public int defaultTabIndex = 0;

    [Header("Highlight Colors")]
    public Color selectedColor = new Color(0.83f, 0.40f, 0.04f, 1f);
    public Color deselectedColor = new Color(0.12f, 0.12f, 0.12f, 1f);

    private void Start()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            int idx = i;
            if (tabs[i].button != null)
                tabs[i].button.onClick.AddListener(() => ShowTab(idx));
        }
        ShowTab(defaultTabIndex);
    }

    public void ShowTab(int index)
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            if (tabs[i].panel != null)
                tabs[i].panel.SetActive(i == index);
            SetButtonColor(tabs[i].button, i == index);
        }
    }

    private void SetButtonColor(Button btn, bool selected)
    {
        if (btn == null) return;
        var img = btn.GetComponent<Image>();
        if (img != null) img.color = selected ? selectedColor : deselectedColor;
    }
}
