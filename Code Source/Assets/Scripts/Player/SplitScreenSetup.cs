using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SplitScreenSetup : MonoBehaviour
{
    public GameObject player2;

    private void Start()
    {
        bool isMultiplayer = GameManager.Instance != null && GameManager.Instance.IsMultiplayer;

        if (player2 != null)
            player2.SetActive(isMultiplayer);

        if (isMultiplayer)
            SetupSplitScreenCameras();
    }

    private void SetupSplitScreenCameras()
    {
        PlayerInput[] players = FindObjectsByType<PlayerInput>(FindObjectsSortMode.None);

        if (players.Length < 2) return;

        System.Array.Sort(players, (a, b) => a.playerIndex.CompareTo(b.playerIndex));

        float[] inventoryAnchorX = new float[] { 0.25f, 0.75f };

        for (int i = 0; i < players.Length; i++)
        {
            Camera cam = players[i].GetComponentInChildren<Camera>();
            if (cam == null) continue;

            cam.rect = i == 0
                ? new Rect(0f, 0f, 0.5f, 1f)
                : new Rect(0.5f, 0f, 0.5f, 1f);

            Canvas hud = players[i].GetComponentInChildren<Canvas>(true);
            if (hud != null)
            {
                RawImage rawImage = hud.GetComponentInChildren<RawImage>(true);
                if (rawImage != null)
                {
                    RectTransform rawRT = rawImage.GetComponent<RectTransform>();
                    rawRT.anchorMin = new Vector2(i == 0 ? 0f : 0.5f, 0f);
                    rawRT.anchorMax = new Vector2(i == 0 ? 0.5f : 1f, 1f);
                    rawRT.offsetMin = Vector2.zero;
                    rawRT.offsetMax = Vector2.zero;
                    rawImage.uvRect = new Rect(i == 0 ? 0f : 0.5f, 0f, 0.5f, 1f);
                }
            }

            Inventory inv = players[i].GetComponentInChildren<Inventory>(true);
            if (inv == null || inv.inventoryDisplay == null) continue;

            if (inv.inventoryDisplay.parent is not RectTransform outerRT) continue;

            float ax = inventoryAnchorX[i];
            outerRT.anchorMin = new Vector2(ax, 0f);
            outerRT.anchorMax = new Vector2(ax, 0f);
            outerRT.anchoredPosition = new Vector2(0f, 50f);
        }
    }
}
