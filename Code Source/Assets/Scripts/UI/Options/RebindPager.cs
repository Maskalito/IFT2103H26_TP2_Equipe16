using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RebindPager : MonoBehaviour
{
    [Header("Pagination")]
    public int rowsPerPage = 5;
    public Button prevButton;
    public Button nextButton;
    public TMP_Text pageLabel;

    private RectTransform[] _rows;
    private int _page;
    private int _pageCount;

    private void OnEnable()
    {
        int childCount = transform.childCount;
        _rows = new RectTransform[childCount];
        for (int i = 0; i < childCount; i++)
            _rows[i] = transform.GetChild(i) as RectTransform;

        _pageCount = Mathf.CeilToInt(_rows.Length / (float)rowsPerPage);
        ShowPage(0);

        if (prevButton) prevButton.onClick.AddListener(PrevPage);
        if (nextButton) nextButton.onClick.AddListener(NextPage);
    }

    private void OnDisable()
    {
        if (prevButton) prevButton.onClick.RemoveListener(PrevPage);
        if (nextButton) nextButton.onClick.RemoveListener(NextPage);
    }

    private void PrevPage() => ShowPage(_page - 1);
    private void NextPage() => ShowPage(_page + 1);

    private void ShowPage(int page)
    {
        _page = Mathf.Clamp(page, 0, _pageCount - 1);
        int start = _page * rowsPerPage;

        for (int i = 0; i < _rows.Length; i++)
            _rows[i].gameObject.SetActive(i >= start && i < start + rowsPerPage);

        if (prevButton) prevButton.interactable = _page > 0;
        if (nextButton) nextButton.interactable = _page < _pageCount - 1;

        if (pageLabel) pageLabel.text = $"{_page + 1} / {_pageCount}";
    }
}
