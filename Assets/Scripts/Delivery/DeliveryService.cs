
using System.Collections.Generic;
using UnityEngine;

public class DeliveryService : MonoBehaviour
{
    public static DeliveryService Instance;
    private RatingService _ratingService;
    private PlayerWallet _playerWallet;
    private DeliveryGenerator _deliveryGenerator;

    [SerializeField] private DeliveryZonePicker _deliveryZonePicker;
    [SerializeField] private DeliveryItemSpawner _deliveryItemSpawner;


    private readonly DeliverySession _currentSession = new();
    private readonly List<DeliveryModel> _deliveryOptions = new();


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("An instance of RatingService has already been created");
        }
        else
        {
            Instance = this;

            _ratingService = RatingService.Instance;
            _playerWallet = PlayerWallet.Instance;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            _deliveryGenerator = new(_deliveryZonePicker, _deliveryItemSpawner, player);
            // _deliveryItemSpawner = DeliveryItemSpawner.Instance;
        }
    }

    public List<DeliveryModel> GetOptionsForNextDelivery()
    {
        if (_deliveryOptions.Count == 0)
        {
            RefreshDeliveryOptions();
        }
        return _deliveryOptions;
    }

    public void StartDelivery(DeliveryModel delivery)
    {
        RefreshDeliveryOptions();
        _deliveryItemSpawner.Spawn(delivery.ItemType);
        _currentSession.Start(delivery);

    }

    public DeliveryStatus GetCurrentDeliveryStatus()
    {
        return _currentSession.GetStatus();
    }

    public void CancelDelivery()
    {
        DeliveryModel cancelledDelivery = _currentSession.Cancel();
        _ratingService.DecreaseRating(1);
    }

    public void CompleteDelivery()
    {
        DeliveryModel completedDelivery = _currentSession.Complete();
        _ratingService.IncreaseRating(1);
        _playerWallet.AddMoney(completedDelivery.RewardAmount);
    }

    public void RefreshDeliveryOptions()
    {
        _deliveryOptions.Clear();
        DeliveryModel easy = _deliveryGenerator.GenerateDeliveryWithDifficulty(Difficulty.EASY);
        DeliveryModel med = _deliveryGenerator.GenerateDeliveryWithDifficulty(Difficulty.MED);
        DeliveryModel hard = _deliveryGenerator.GenerateDeliveryWithDifficulty(Difficulty.HARD);
        _deliveryOptions.AddRange(new List<DeliveryModel> { easy, med, hard });
    }
}