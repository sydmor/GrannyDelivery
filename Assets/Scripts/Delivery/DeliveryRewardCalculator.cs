using System;

public class DeliveryRewardCalculator
{
    private float _difficultyToRewardScaler = 5f;

    public int CalculateReward(float difficultyScore)
    {
        return (int)Math.Floor(_difficultyToRewardScaler * difficultyScore);
    }
}