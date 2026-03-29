using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory : MonoBehaviour
{
    public InventorySlot[] slots = new InventorySlot[3];
    public Transform inventoryDisplay;
    public Transform playerCamera;

    private float _dropDistance = 5f;

    private Sprite _blankItem;
    private int _selectedSlotIndex = 0;
    private RectTransform[] _slotTransforms;
    private readonly Vector3 _normalScale = Vector3.one;
    private readonly Vector3 _selectedScale = new(1.15f, 1.15f, 1f);

    public int SelectedSlotIndex => _selectedSlotIndex;

    private void Start()
    {
        _blankItem = inventoryDisplay.GetChild(0).Find("Icon").GetComponent<Image>().sprite;

        int slotCount = inventoryDisplay.childCount;
        _slotTransforms = new RectTransform[slotCount];

        for (int i = 0; i < slotCount; i++)
            _slotTransforms[i] = inventoryDisplay.GetChild(i).GetComponent<RectTransform>();

        for (int i = 0; i < slots.Length; i++)
            slots[i] = InventorySlot.Empty;

        LoadInventory();
        UpdateSlotSelection();
    }

    public void SelectSlot(int index)
    {
        if (index >= 0 && index < slots.Length)
        {
            _selectedSlotIndex = index;
            UpdateSlotSelection();
        }
    }

    private void UpdateSlotSelection()
    {
        for (int i = 0; i < _slotTransforms.Length; i++)
        {
            if (_slotTransforms[i] != null)
                _slotTransforms[i].localScale = i == _selectedSlotIndex ? _selectedScale : _normalScale;
        }
    }

    public void AddItem(ItemType itemType)
    {
        if (itemType == ItemType.GoldBar && ObjectiveSystem.Instance != null)
            ObjectiveSystem.Instance.CompleteObjective(ObjectiveId.CollectGold);

        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].IsEmpty && slots[i].itemType == itemType)
            {
                slots[i].amount++;
                LoadInventory();
                return;
            }
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].IsEmpty)
            {
                slots[i] = new InventorySlot(itemType, 1);
                LoadInventory();
                return;
            }
        }
    }

    public void LoadInventory()
    {
        if (inventoryDisplay == null) return;

        int slotCount = inventoryDisplay.childCount;

        for (int i = 0; i < slotCount; i++)
        {
            Transform slot = inventoryDisplay.GetChild(i);
            if (slot == null) continue;

            Transform iconTransform = slot.Find("Icon");
            Transform amountTransform = slot.Find("Amount");
            if (iconTransform == null || amountTransform == null) continue;

            Image iconImage = iconTransform.GetComponent<Image>();
            TextMeshProUGUI amountText = amountTransform.GetComponent<TextMeshProUGUI>();
            if (iconImage == null || amountText == null) continue;

            if (i >= slots.Length || slots[i].IsEmpty)
            {
                amountText.text = "";
                iconImage.sprite = _blankItem;
                iconImage.color = new Color(1, 1, 1, 0);
                continue;
            }

            amountText.text = "" + slots[i].amount;
            iconImage.sprite = slots[i].icon;
            iconImage.color = Color.white;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.RecalculateCash();
    }

    public bool DropSelectedItem()
    {
        if (slots[_selectedSlotIndex].IsEmpty) return false;
        if (GameManager.Instance == null) return false;

        InventorySlot slot = slots[_selectedSlotIndex];
        Vector3 spawnPosition = FindValidDropPosition();
        if (spawnPosition == Vector3.zero) return false;

        GameObject dropped = GameManager.Instance.SpawnItem(slot.itemType, spawnPosition, Quaternion.identity);
        if (dropped == null) return false;

        Rigidbody rb = dropped.GetComponent<Rigidbody>();
        if (rb == null)
            rb = dropped.AddComponent<Rigidbody>();
        rb.mass = 1f;

        slots[_selectedSlotIndex].amount--;

        if (slots[_selectedSlotIndex].amount <= 0)
            slots[_selectedSlotIndex] = InventorySlot.Empty;

        LoadInventory();
        return true;
    }

    public bool HasSelectedItem() => !slots[_selectedSlotIndex].IsEmpty;

    public InventorySlot GetSelectedSlot() => slots[_selectedSlotIndex];

    private Vector3 FindValidDropPosition()
    {
        Vector3 origin = playerCamera != null ? playerCamera.position : transform.position;
        Vector3 direction = playerCamera != null ? playerCamera.forward : transform.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, _dropDistance))
        {
            return hit.point - direction * 0.5f + Vector3.up * 0.5f;
        }

        Vector3 targetPosition = origin + direction * _dropDistance;
        if (Physics.Raycast(targetPosition + Vector3.up * 2f, Vector3.down, out RaycastHit groundHit, 10f))
        {
            return groundHit.point + Vector3.up * 0.5f;
        }

        if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit playerGroundHit, 5f))
        {
            return transform.position + direction * 2f + Vector3.up * 0.5f;
        }

        return Vector3.zero;
    }

    public int GetTotalValue()
    {
        int total = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].IsEmpty)
                total += slots[i].Value;
        }
        return total;
    }
}
