// Contributor: Dev Patel

using UnityEngine;

[RequireComponent(typeof(PlayerWallet))]
public class InventoryHotbarHUD : MonoBehaviour
{
    [SerializeField] private bool showHotbar = true;
    [SerializeField] private float slotWidth = 132f;
    [SerializeField] private float slotHeight = 64f;
    [SerializeField] private float spacing = 10f;
    [SerializeField] private float bottomMargin = 24f;
    [SerializeField] private float selectedScaleMultiplier = 1.08f;
    [SerializeField] private Color normalSlotColor = new Color(1f, 1f, 1f, 0.92f);
    [SerializeField] private Color selectedSlotColor = new Color(1f, 0.78f, 0.18f, 1f);
    [SerializeField] private Color selectedOutlineColor = new Color(1f, 0.45f, 0.05f, 1f);
    [SerializeField] private float iconPadding = 3f;
    [SerializeField] private float iconScaleMultiplier = 1.45f;
    [SerializeField] private int itemFontSize = 12;
    [SerializeField] private int quantityFontSize = 11;
    [SerializeField] private int keyFontSize = 10;
    [SerializeField] private float keyBadgeSize = 16f;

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
        if (isSelected)
        {
            float scaledWidth = rect.width * selectedScaleMultiplier;
            float scaledHeight = rect.height * selectedScaleMultiplier;
            rect = new Rect(
                rect.center.x - scaledWidth * 0.5f,
                rect.center.y - scaledHeight * 0.5f,
                scaledWidth,
                scaledHeight
            );

            Color outlineColor = GUI.color;
            GUI.color = selectedOutlineColor;
            GUI.Box(new Rect(rect.x - 4f, rect.y - 4f, rect.width + 8f, rect.height + 8f), GUIContent.none);
            GUI.color = outlineColor;
        }

        Color previousColor = GUI.color;
        GUI.color = isSelected ? selectedSlotColor : normalSlotColor;
        GUI.Box(rect, GUIContent.none);
        GUI.color = previousColor;

        Rect keyBadgeRect = new Rect(rect.x + 4f, rect.y + 4f, keyBadgeSize, keyBadgeSize);

        Color badgeColor = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.Box(keyBadgeRect, GUIContent.none);
        GUI.color = badgeColor;

        GUIStyle keyStyle = new GUIStyle(GUI.skin.label);
        keyStyle.alignment = TextAnchor.MiddleCenter;
        keyStyle.fontSize = keyFontSize;
        keyStyle.fontStyle = FontStyle.Bold;
        keyStyle.normal.textColor = new Color(1f, 1f, 1f, 0.9f);
        GUI.Label(keyBadgeRect, $"{index + 1}", keyStyle);

        if (!slot.IsEmpty)
        {
            DrawItemContents(rect, slot, isSelected);
        }
        else
        {
            GUIStyle emptyStyle = new GUIStyle(GUI.skin.label);
            emptyStyle.alignment = TextAnchor.MiddleCenter;
            emptyStyle.fontSize = itemFontSize;
            emptyStyle.normal.textColor = new Color(1f, 1f, 1f, 0.45f);
            GUI.Label(new Rect(rect.x + 8f, rect.y + 8f, rect.width - 16f, rect.height - 16f), "Empty", emptyStyle);
        }

        if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
        {
            wallet.OnHotbarSlotClicked(index);
        }
    }

    private void DrawItemContents(Rect rect, HotbarSlot slot, bool isSelected)
    {
        Rect contentRect = new Rect(
            rect.x + iconPadding + 4f,
            rect.y + iconPadding + 4f,
            rect.width - iconPadding * 2f - 8f,
            rect.height - iconPadding * 2f - 8f
        );

        if (slot.item.hotbarIcon != null)
        {
            float iconSize = Mathf.Min(contentRect.height, rect.width - 30f) * iconScaleMultiplier;
            iconSize = Mathf.Min(iconSize, rect.height - 12f);
            Rect iconRect = new Rect(
                rect.center.x - iconSize * 0.5f,
                rect.center.y - iconSize * 0.5f + 3f,
                iconSize,
                iconSize
            );
            GUI.DrawTexture(iconRect, slot.item.hotbarIcon, ScaleMode.ScaleToFit, true);
        }
        else
        {
            GUIStyle nameStyle = new GUIStyle(GUI.skin.label);
            nameStyle.alignment = TextAnchor.MiddleCenter;
            nameStyle.fontStyle = isSelected ? FontStyle.Bold : FontStyle.Normal;
            nameStyle.fontSize = itemFontSize;
            nameStyle.normal.textColor = Color.white;
            GUI.Label(contentRect, slot.item.itemName, nameStyle);
        }

        GUIStyle quantityStyle = new GUIStyle(GUI.skin.label);
        quantityStyle.alignment = TextAnchor.LowerRight;
        quantityStyle.fontSize = quantityFontSize;
        quantityStyle.fontStyle = FontStyle.Bold;
        quantityStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(rect.x + 6f, rect.y + 6f, rect.width - 12f, rect.height - 12f), $"x{slot.quantity}", quantityStyle);
    }
}
