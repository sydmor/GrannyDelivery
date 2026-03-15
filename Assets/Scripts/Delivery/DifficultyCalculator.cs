// Contributor: Michael Klein
using UnityEngine;

public class DifficultyCalculator
{
    public float _easyDifficultyWeight = 1;
    public float _mediumDifficultyWeight = 2;
    public float _hardDifficultyWeight = 3;

    private float _heavyCrateWeight = 2.5f;
    private float _bottleWeight = 2f;
    private float _iceCreamWeight = 1.5f;
    private float _basketWeight = 1.0f;

    public float CalculateDifficultyScore(DeliveryItemType itemType, Difficulty difficulty)
    {
        float score = 0f;
        score += AddDifficultyScoreForDeliveryItem(itemType);
        score += AddDifficultyScoreForDifficulty(difficulty);
        return score;
    }

    private float AddDifficultyScoreForDeliveryItem(DeliveryItemType deliveryItemType)
    {
        if (deliveryItemType == DeliveryItemType.Box)
        {
            return _heavyCrateWeight;
        }
        else if (deliveryItemType == DeliveryItemType.Bottle)
        {
            return _bottleWeight;
        }
        else if (deliveryItemType == DeliveryItemType.Basket)
        {
            return _iceCreamWeight;
        }
        else if (deliveryItemType == DeliveryItemType.IceCream)
        {
            return _basketWeight;
        }
        else
        {
            Debug.Log("The following Delivery Item has not been assigned a weight.  Defaulting to 1.  " + deliveryItemType);
            return 1f;
        }
    }

    private float AddDifficultyScoreForDifficulty(Difficulty difficulty)
    {
        if (difficulty == Difficulty.EASY)
        {
            return _easyDifficultyWeight;
        }
        else if (difficulty == Difficulty.MED)
        {
            return _mediumDifficultyWeight;
        }
        else if (difficulty == Difficulty.HARD)
        {
            return _hardDifficultyWeight;
        }
        else
        {
            Debug.Log("The following Delivery Item has not been assigned a weight.  Defaulting to 1.  " + difficulty);
            return 1f;
        }
    }

}