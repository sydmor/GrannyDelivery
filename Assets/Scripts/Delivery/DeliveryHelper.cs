// Contributor: Michael Klein

using UnityEngine;

public class DeliveryHelper
{
    public static DeliveryHelper Instance;

    public DeliveryHelper(SpriteManager spriteManager)
    {
        _spriteManager = spriteManager;
    }

    private SpriteManager _spriteManager;

    public Sprite GetDeliveryItemSprite(DeliveryItemType deliveryItemType)
    {
        if (deliveryItemType == DeliveryItemType.Box)
        {
            return _spriteManager.GetSprite("Box");
        }
        else if (deliveryItemType == DeliveryItemType.Bottle)
        {
            return _spriteManager.GetSprite("Bottle");
        }
        else if (deliveryItemType == DeliveryItemType.Basket)
        {
            return _spriteManager.GetSprite("Basket");
        }
        else if (deliveryItemType == DeliveryItemType.IceCream)
        {
            return _spriteManager.GetSprite("Milkshake");
        }
        else
        {
            Debug.LogWarning("A sprite is missing for: " + deliveryItemType);
            return _spriteManager.GetSprite("PlayerPin");
        }
    }

    public string GetDeliveryItemName(DeliveryItemType deliveryItemType)
    {
        if (deliveryItemType == DeliveryItemType.Box)
        {
            return "Heavy Box";
        }
        else if (deliveryItemType == DeliveryItemType.Bottle)
        {
            return "Fragile Bottle";
        }
        else if (deliveryItemType == DeliveryItemType.Basket)
        {
            return "Fruit Basket";
        }
        else if (deliveryItemType == DeliveryItemType.IceCream)
        {
            return "Ice Cream";
        }
        else
        {
            Debug.LogWarning("A name is missing for: " + deliveryItemType);
            return "MISSING";
        }
    }

    public string GetDeliveryItemRestrictionText(DeliveryItemType deliveryItemType)
    {
        if (deliveryItemType == DeliveryItemType.Box)
        {
            return "Move Slower While Carrying";
        }
        else if (deliveryItemType == DeliveryItemType.Bottle)
        {
            return "Cannot Drop";
        }
        else if (deliveryItemType == DeliveryItemType.Basket)
        {
            return "None";
        }
        else if (deliveryItemType == DeliveryItemType.IceCream)
        {
            return "Must Deliver Fast";
        }
        else
        {
            Debug.LogWarning("A name is missing for: " + deliveryItemType);
            return "MISSING";
        }
    }

}