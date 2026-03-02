using UnityEngine;

public class DeliveryGenerator
{
    private readonly DeliveryRewardCalculator _rewardCalc = new();
    private readonly DifficultyCalculator _difficultyCalc = new();
    private readonly DeliveryZonePicker _deliveryZonePicker;
    private readonly DeliveryItemSpawner _deliveryItemSpawner;
    private readonly GameObject _player;

    public DeliveryGenerator(DeliveryZonePicker deliveryZonePicker, DeliveryItemSpawner deliveryItemSpawner, GameObject player)
    {
        _deliveryZonePicker = deliveryZonePicker;
        _deliveryItemSpawner = deliveryItemSpawner;
        _player = player;
    }

    public DeliveryModel GenerateDeliveryWithDifficulty(Difficulty difficulty)
    {
        // TODO: Calculate timeLimit based on difficulty
        DeliveryModel deliveryModel = new();

        DeliveryItemType deliveryItemType = getRandomItemType();
        DeliveryZone deliveryZone = _deliveryZonePicker.PickRandomDeliveryZone();

        float distance = CalculateDistanceForDelivery(deliveryZone);
        float difficultyScore = _difficultyCalc.CalculateDifficulty(deliveryItemType, distance);
        int timeLimit = CreateTimeLimit(distance);
        int reward = _rewardCalc.CalculateReward(difficultyScore);

        deliveryModel.ItemType = deliveryItemType;
        deliveryModel.DeliveryLocation = deliveryZone;
        deliveryModel.InitialTimeLimit = timeLimit;
        deliveryModel.RewardAmount = reward;
        deliveryModel.Difficulty = difficulty;
        return deliveryModel;
    }

    private float CalculateDistanceForDelivery(DeliveryZone deliveryZone)
    {
        Vector3 startPos = _deliveryItemSpawner.GetClosestSpawnPosition();
        Vector3 endPos = deliveryZone.transform.position;

        return NavMeshUtils.CalculatePathLength(startPos, endPos);
    }

    private int CreateTimeLimit(float distance)
    {
        float playerBaseSpeed = _player.GetComponent<PlayerMovementRootMotion>().BaseRootMovementSpeed;
        float expectedTime = distance / playerBaseSpeed * 2f;
        expectedTime = Mathf.Ceil(expectedTime / 10f) * 10f;

        return (int)expectedTime;
    }


    /*
        To ensure target difficulty, we will adjust the time based on the current difficulty's delivery
    */
    private float AdjustTimeLimit(float difficultyScore, Difficulty targetDifficulty)
    {


        float medium = _difficultyCalc.MediumThreshold;
        float hard = _difficultyCalc.HardThreshold;

        float adjustmentStrength = 0.2f;
        float multiplier = 1f;

        if (targetDifficulty == Difficulty.EASY)
        {
            // If score is too high for easy, increase time
            float amountOver = Mathf.Max(0f, difficultyScore - medium);
            multiplier += amountOver * adjustmentStrength;
        }
        else if (targetDifficulty == Difficulty.MED)
        {
            // Push toward middle of MED band
            float midPoint = (medium + hard) / 2f;
            float difference = midPoint - difficultyScore;
            multiplier += difference * adjustmentStrength;
        }
        else if (targetDifficulty == Difficulty.HARD)
        {
            // If score is too low for hard, decrease time
            float amountUnder = Mathf.Max(0f, hard - difficultyScore);
            multiplier -= amountUnder * adjustmentStrength;
        }

        // Prevent ridiculous times
        multiplier = Mathf.Clamp(multiplier, 0.5f, 2.5f);

        return multiplier;
        //        return expectedTime * multiplier;
    }

    private DeliveryItemType getRandomItemType()
    {
        return (DeliveryItemType)Random.Range(0, 4);
    }

}