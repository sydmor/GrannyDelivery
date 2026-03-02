using UnityEngine;

public enum ShopItemEffectType
{
    None,
    TemporarySpeedBoost,
    PermanentSpeedBoost,
    ExpandInventory
}

[CreateAssetMenu(menuName = "Shop/Item")]
public class ShopItem : ScriptableObject
{
    public string itemName;
    public int price;
    public GameObject item;
    public string description;
    public bool isDog;
    [Header("Inventory")]
    public bool addToHotbar;
    public bool stackable;
    public int maxStack = 1;

    [Header("Use Effect")]
    public ShopItemEffectType effectType = ShopItemEffectType.None;
    public float effectMagnitude = 1f;
    public float effectDurationSeconds;
    public int inventoryCapacityBonus;
    public string useAnimationTrigger = "drink";
}
