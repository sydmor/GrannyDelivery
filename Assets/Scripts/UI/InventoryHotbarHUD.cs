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

        float scale = Screen.height / 1080f;
        float scaledSlotWidth = slotWidth * scale;
        float scaledSlotHeight = slotHeight * scale;
        float scaledSpacing = spacing * scale;
        float scaledBottomMargin = bottomMargin * scale;

        float totalWidth = wallet.HotbarSlots.Count * scaledSlotWidth + (wallet.HotbarSlots.Count - 1) * scaledSpacing;
        float startX = (Screen.width - totalWidth) * 0.5f;
        float y = Screen.height - scaledSlotHeight - scaledBottomMargin;

        for (int i = 0; i < wallet.HotbarSlots.Count; i++)
        {
            Rect slotRect = new Rect(startX + i * (scaledSlotWidth + scaledSpacing), y, scaledSlotWidth, scaledSlotHeight);
            DrawSlot(slotRect, i, wallet.HotbarSlots[i], i == wallet.SelectedHotbarIndex, scale);
        }
    }

    private void DrawSlot(Rect rect, int index, HotbarSlot slot, bool isSelected, float scale)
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
            GUI.Box(new Rect(rect.x - 4f * scale, rect.y - 4f * scale, rect.width + 8f * scale, rect.height + 8f * scale), GUIContent.none);
            GUI.color = outlineColor;
        }

        Color previousColor = GUI.color;
        GUI.color = isSelected ? selectedSlotColor : normalSlotColor;
        GUI.Box(rect, GUIContent.none);
        GUI.color = previousColor;

        Rect keyBadgeRect = new Rect(rect.x + 4f * scale, rect.y + 4f * scale, keyBadgeSize * scale, keyBadgeSize * scale);

        Color badgeColor = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.Box(keyBadgeRect, GUIContent.none);
        GUI.color = badgeColor;

        GUIStyle keyStyle = new GUIStyle(GUI.skin.label);
        keyStyle.alignment = TextAnchor.MiddleCenter;
        keyStyle.fontSize = (int)(keyFontSize * scale);
        keyStyle.fontStyle = FontStyle.Bold;
        keyStyle.normal.textColor = new Color(1f, 1f, 1f, 0.9f);
        GUI.Label(keyBadgeRect, $"{index + 1}", keyStyle);

        if (!slot.IsEmpty)
        {
            DrawItemContents(rect, slot, isSelected, scale);
        }
        else
        {
            GUIStyle emptyStyle = new GUIStyle(GUI.skin.label);
            emptyStyle.alignment = TextAnchor.MiddleCenter;
            emptyStyle.fontSize = (int)(itemFontSize * scale);
            emptyStyle.normal.textColor = new Color(1f, 1f, 1f, 0.45f);
            GUI.Label(new Rect(rect.x + 8f * scale, rect.y + 8f * scale, rect.width - 16f * scale, rect.height - 16f * scale), "Empty", emptyStyle);
        }

        if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
        {
            wallet.OnHotbarSlotClicked(index);
        }
    }

    private void DrawItemContents(Rect rect, HotbarSlot slot, bool isSelected, float scale)
    {
        Rect contentRect = new Rect(
            rect.x + iconPadding * scale + 4f * scale,
            rect.y + iconPadding * scale + 4f * scale,
            rect.width - iconPadding * 2f * scale - 8f * scale,
            rect.height - iconPadding * 2f * scale - 8f * scale
        );

        if (slot.item.hotbarIcon != null)
        {
            float iconSize = Mathf.Min(contentRect.height, rect.width - 30f * scale) * iconScaleMultiplier;
            iconSize = Mathf.Min(iconSize, rect.height - 12f * scale);
            Rect iconRect = new Rect(
                rect.center.x - iconSize * 0.5f,
                rect.center.y - iconSize * 0.5f + 3f * scale,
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
            nameStyle.fontSize = (int)(itemFontSize * scale);
            nameStyle.normal.textColor = Color.white;
            GUI.Label(contentRect, slot.item.itemName, nameStyle);
        }

        GUIStyle quantityStyle = new GUIStyle(GUI.skin.label);
        quantityStyle.alignment = TextAnchor.LowerRight;
        quantityStyle.fontSize = (int)(quantityFontSize * scale);
        quantityStyle.fontStyle = FontStyle.Bold;
        quantityStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(rect.x + 6f * scale, rect.y + 6f * scale, rect.width - 12f * scale, rect.height - 12f * scale), $"x{slot.quantity}", quantityStyle);
    }
}
