// Contributor: Sydney Morisoli
// Contributor: Dev Patel

using UnityEngine;

public enum ShopItemEffectType
{
    None,
    TemporarySpeedBoost,
    PermanentSpeedBoost,
    ExpandInventory,
    DeployPrefab,
    ExpandHotbar
}

[CreateAssetMenu(menuName = "Shop/Item")]
public class ShopItem : ScriptableObject
{
    public string itemName;
    public int price;
    public GameObject item;
    public Texture2D hotbarIcon;
    public string description;
    public bool isDog;

    [Header("Purchase Limit")]
    public int buyLimit = 0; // 0 = unlimited 

    [Header("Inventory")]
    public bool addToHotbar;
    public bool stackable;
    public int maxStack = 1;

    [Header("Use Effect")]
    public ShopItemEffectType effectType = ShopItemEffectType.None;
    public float effectMagnitude = 1f;
    public float effectDurationSeconds;
    public int inventoryCapacityBonus;
    public int hotbarCapacityBonus;
    public string useAnimationTrigger = "drink";
    public float deployForwardDistance = 1.25f;
    public float deployUpwardOffset = 0.25f;
    public float deployForwardImpulse = 4f;
    public float deployUpwardImpulse = 1.5f;
}
