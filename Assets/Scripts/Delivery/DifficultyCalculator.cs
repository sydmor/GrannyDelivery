using UnityEngine;

public class DifficultyCalculator
{
    public float MediumThreshold = 4;
    public float HardThreshold = 8;

    private float _heavyCrateDifficultyWeight = 3f;
    private float _bottleDifficultyWeight = 3f;
    private float _iceCreamDifficultyWeight = 1.5f;
    private float _basketDifficultyWeight = 1f;

    private float _distanceDifficultyScaleFactor = 0.1f;


    public float CalculateDifficulty(DeliveryItemType itemType, float distance)
    {
        float score = 0f;
        score += GetDifficultyScoreForDeliveryItem(itemType);
        score += GetDifficultyScoreForDistance(distance);
        return score;
    }

    private float GetDifficultyScoreForDeliveryItem(DeliveryItemType deliveryItemType)
    {
        if (deliveryItemType == DeliveryItemType.Box)
        {
            return _heavyCrateDifficultyWeight;
        }
        else if (deliveryItemType == DeliveryItemType.Bottle)
        {
            return _bottleDifficultyWeight;
        }
        else if (deliveryItemType == DeliveryItemType.Basket)
        {
            return _iceCreamDifficultyWeight;
        }
        else if (deliveryItemType == DeliveryItemType.IceCream)
        {
            return _basketDifficultyWeight;
        }
        else
        {
            Debug.Log("The following Delivery Item has not been assigned a weight.  Defaulting to 1.  " + deliveryItemType);
            return 1f;
        }
    }

    private float GetDifficultyScoreForDistance(float distance)
    {
        return distance * _distanceDifficultyScaleFactor;
    }
}