// Contributor: Michael Klein

using UnityEngine;

public class ItemUsedEvent : GameEvent
{
    public ShopItem Item { get; }

    public ItemUsedEvent(GameObject source, ShopItem item) : base(source)
    {
        Item = item;
    }
}