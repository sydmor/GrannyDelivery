using UnityEngine;

[RequireComponent(typeof(PlayerWallet))]
public class InventoryHotbarHUD : MonoBehaviour
{
    [SerializeField] private bool showHotbar = true;
    [SerializeField] private float slotWidth = 110f;
    [SerializeField] private float slotHeight = 52f;
    [SerializeField] private float spacing = 8f;
    [SerializeField] private float bottomMargin = 24f;

    private PlayerWallet wallet;

    private void Awake()
    {
        wallet = GetComponent<PlayerWallet>();
    }

    private void OnGUI()
    {
        if (!showHotbar || wallet == null || wallet.HotbarSlots.Count == 0)
        {
            return;
        }

        float totalWidth = wallet.HotbarSlots.Count * slotWidth + (wallet.HotbarSlots.Count - 1) * spacing;
        float startX = (Screen.width - totalWidth) * 0.5f;
        float y = Screen.height - slotHeight - bottomMargin;

        for (int i = 0; i < wallet.HotbarSlots.Count; i++)
        {
            Rect slotRect = new Rect(startX + i * (slotWidth + spacing), y, slotWidth, slotHeight);
            DrawSlot(slotRect, i, wallet.HotbarSlots[i], i == wallet.SelectedHotbarIndex);
        }
    }

    private void DrawSlot(Rect rect, int index, HotbarSlot slot, bool isSelected)
    {
        Color previousColor = GUI.color;
        GUI.color = isSelected ? new Color(0.92f, 0.78f, 0.34f, 1f) : new Color(1f, 1f, 1f, 0.92f);
        GUI.Box(rect, GUIContent.none);
        GUI.color = previousColor;

        string label = $"{index + 1}";
        if (!slot.IsEmpty)
        {
            label = $"{index + 1}: {slot.item.itemName}\nQty: {slot.quantity}";
        }

        GUI.Label(new Rect(rect.x + 8f, rect.y + 6f, rect.width - 16f, rect.height - 12f), label);
    }
}
