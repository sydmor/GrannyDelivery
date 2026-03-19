// Contributor: Michael Klein

using UnityEngine;

public class TimeLimitCalculator
{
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

        float playerBaseSpeed = playerSpeed;
        float travelTime = distance / playerBaseSpeed;
        float expectedTime = travelTime / movementEfficiency;

        expectedTime = Mathf.Ceil(expectedTime / 10f) * 10f;

        return (int)expectedTime;
    }

}