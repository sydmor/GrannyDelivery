// Contributor: Michael Klein

using System;
using UnityEngine;

public class TimeLimitCalculator
{
    private const float MAX_TIME_LIMIT = 180f;
    private const float MIN_TIME_LIMIT = 20f;
    private const float PLAYER_MOVEMENT_SCALAR = 3f;

    public int CalculateTimeLimit(float distance, float playerSpeed, Difficulty difficulty)
    {
        float movementEfficiency = 1;
        if (difficulty == Difficulty.EASY)
        {
            // Must be moving for 50% of time
            movementEfficiency = 0.5f;
        }
        else if (difficulty == Difficulty.MED)
        {
            // Must be moving for 60% of time
            movementEfficiency = 0.6f;
        }
        else if (difficulty == Difficulty.HARD)
        {
            // Must be moving for 70% of time
            movementEfficiency = 0.7f;
        }
        else
        {
            Debug.Log("An unmapped difficulty was provided.  Movement Efficieny will assume to be 1;");
        }

        float playerBaseSpeed = playerSpeed * PLAYER_MOVEMENT_SCALAR;
        float travelTime = distance / playerBaseSpeed;
        float expectedTime = travelTime / movementEfficiency;

        expectedTime = Mathf.Ceil(expectedTime / 10f) * 10f;
        expectedTime = Mathf.Clamp(expectedTime, MIN_TIME_LIMIT, MAX_TIME_LIMIT);

        return (int)expectedTime;
    }

}