// Contributor: Michael Klein
// Contributor: Xi Xia


using System;
using UnityEngine;

public class DeliveryRewardCalculator
{
    private float _easyDifficultyScale = 1f;
    private float _medDifficultyScale = 2f;
    private float _hardDifficultyScale = 3f;

    public int CalculateReward(float difficultyScore, Difficulty difficulty)
    {
        //float scale = 1f;
        //if (difficulty == Difficulty.EASY)
        //{
        //    scale = _easyDifficultyScale;
        //}
        //else if (difficulty == Difficulty.MED)
        //{
        //    scale = _medDifficultyScale;
        //}
        //else if (difficulty == Difficulty.HARD)
        //{
        //    scale = _hardDifficultyScale;
        //}
        //else
        //{
        //    Debug.Log("The following Delivery Item has not been assigned a weight.  Defaulting to 1.  " + difficulty);
        //}

        //return (int)Math.Floor(scale * difficultyScore);

        //Hard code delivery rewards
        if(difficulty == Difficulty.EASY)
        {
            return 5;
        }
        else if(difficulty == Difficulty.MED)
        {
            return 10;
        }
        else if( difficulty == Difficulty.HARD)
        {
            return 15;
        }

        return 5;
    }
}