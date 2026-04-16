// Contributor: Michael Klein

using UnityEngine;

public class DeliveryGenerator
{
    private readonly DeliveryRewardCalculator _rewardCalc = new();
    private readonly DifficultyCalculator _difficultyCalc = new();
    private readonly TimeLimitCalculator _timeLimitCalc = new();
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
        DeliveryModel deliveryModel = new();

        DeliveryItemType deliveryItemType = getRandomItemType();
        DeliveryZone deliveryZone = _deliveryZonePicker.PickDeliveryZone(difficulty, _player.transform.position);

        float distance = CalculateDistanceForDelivery(deliveryZone, false);
        float difficultyScore = _difficultyCalc.CalculateDifficultyScore(deliveryItemType, difficulty);

        int reward = _rewardCalc.CalculateReward(difficultyScore, difficulty);

        float playerSpeed = _player.GetComponent<PlayerMovementRootMotion>().BaseSpeed;
        int timeLimit = _timeLimitCalc.CalculateTimeLimit(distance, playerSpeed, difficulty);

        deliveryModel.ItemType = deliveryItemType;
        deliveryModel.DeliveryLocation = deliveryZone;
        deliveryModel.InitialTimeLimit = timeLimit;
        deliveryModel.RewardAmount = reward;
        deliveryModel.Difficulty = difficulty;
        AddDeliveryEffects(deliveryModel);
        return deliveryModel;
    }

    private float CalculateDistanceForDelivery(DeliveryZone deliveryZone)
    {
        return CalculateDistanceForDelivery(deliveryZone, true);
    }

    private float CalculateDistanceForDelivery(DeliveryZone deliveryZone, bool useNavMesh)
    {
        Vector3 startPos = _deliveryItemSpawner.GetClosestSpawnPosition();
        Vector3 endPos = deliveryZone.transform.position;

        return useNavMesh ? NavMeshUtils.CalculatePathLength(startPos, endPos) : Vector3.Distance(startPos, endPos);
    }

    private DeliveryItemType getRandomItemType()
    {
        return (DeliveryItemType)Random.Range(0, 4);
    }

    private void AddDeliveryEffects(DeliveryModel delivery)
    {
        DeliveryItemType itemType = delivery.ItemType;
        if (itemType == DeliveryItemType.Bottle)
        {
            delivery.DeliveryItemEffects.Add(new PreventPlayerDropDeliveryItemEffect());
        }
        else if (itemType == DeliveryItemType.Box)
        {
            delivery.DeliveryItemEffects.Add(new SlowPlayerDeliveryItemEffect());
        }
        // else if (itemType == DeliveryItemType.IceCream)
        // {
        //     delivery.DeliveryItemEffects.Add(new CancelAfterDeliveryItemEffect());
        // }
    }

}