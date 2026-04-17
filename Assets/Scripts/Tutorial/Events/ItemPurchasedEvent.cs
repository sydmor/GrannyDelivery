// Contributor: Michael Klein

using UnityEngine;

public class ItemPurchasedEvent : GameEvent
{

    public ShopItem Item { get; }

    public ItemPurchasedEvent(GameObject source, ShopItem item) : base(source)
    {
        Item = item;
    }
}