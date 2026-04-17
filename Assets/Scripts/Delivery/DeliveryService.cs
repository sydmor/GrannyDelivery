// Contributor: Michael Klein
// COntributor: Xi Xia

using System.Collections.Generic;
using UnityEngine;

public class DeliveryService : MonoBehaviour
{
    private static DeliveryService Instance;

    [SerializeField] private GameObject _player;
    [SerializeField] private DeliveryZonePicker _deliveryZonePicker;
    [SerializeField] private DeliveryItemSpawner _deliveryItemSpawner;
    private DeliveryItemEffectController _deliveryItemEffectController;
    private DeliveryGenerator _deliveryGenerator;

    private readonly DeliverySession _currentSession = new();
    private readonly List<DeliveryModel> _deliveryOptions = new();

    private GameObject _deliverable;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("An instance of RatingService has already been created");
        }
        else
        {
            Instance = this;
            _deliveryGenerator = new(_deliveryZonePicker, _deliveryItemSpawner, _player);
        }
    }

    void Update()
    {
        DeliveryModel activeDelivery = GetActiveDelivery();
        if (activeDelivery != null)
        {
            activeDelivery.DeliveryLocation.DisplayFullMapMarker();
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
        //RefreshDeliveryOptions();
        _deliverable = _deliveryItemSpawner.Spawn(delivery.ItemType);
        RefreshDeliveryOptions();

        _currentSession.Start(delivery);
        _deliveryItemEffectController = new DeliveryItemEffectController(_player, delivery);
        foreach (IDeliveryItemEffect effect in delivery.DeliveryItemEffects)
        {
            _deliveryItemEffectController.AddDeliveryEffect(effect);
        }

        // void startStopwatch()
        // {
        //     GameContext.Instance.StopwatchService.StartStopwatch(StopwatchKeys.DELIVERY);
        // }

        void toastAndCancel()
        {
            string message = "You failed to deliver item in time.  You're rating decreased by one";
            if (GameContext.Instance.RatingService.GetRating() == 1)
                message = "Careful!  If you lose one more rating, no one will hire you";
            GameContext.Instance.ToastService.Display(message, ToastType.ERROR, 3.0f);
            CancelDelivery();
        }

        GameContext.Instance.TimerService.StartPausedTimer(TimerKeys.DELIVERY, delivery.InitialTimeLimit, toastAndCancel);

        void startTimer()
        {
            GameContext.Instance.TimerService.ResumeTimer(TimerKeys.DELIVERY);
        }

        if (ThirdPersonCamera.Instance != null && _deliverable != null)
        {
            ThirdPersonCamera.Instance.FocusOnPoint(_deliverable.transform.position, startTimer);
        }
        else
        {
            startTimer();
        }
        GameEventBus.Instance.Emit(new DeliveryStartedEvent(gameObject));
    }

    public DeliveryModel GetActiveDelivery()
    {
        return _currentSession.Get();
    }

    public DeliveryStatus GetCurrentDeliveryStatus()
    {
        return _currentSession.GetStatus();
    }

    public GameObject GetCurrentDeliveryItem()
    {
        if (!_deliverable) return null;
        return _deliverable;
    }

    public void CancelDelivery()
    {
        GameContext.Instance.TimerService.RemoveTimer(TimerKeys.DELIVERY);
        GameContext.Instance.StopwatchService.RemoveStopwatch(StopwatchKeys.DELIVERY);
        DeliveryModel cancelledDelivery = _currentSession.Cancel();
        GameContext.Instance.RatingService.DecreaseRating(1);
        _deliveryItemEffectController.Clear();
        DestroyDeliverable();
        _deliveryOptions.Clear();
    }

    public void CompleteDelivery()
    {
        DeliveryModel completedDelivery = _currentSession.Complete();

        int rewardAmount = completedDelivery.RewardAmount;
        // If delivery timer ran out, then player will be awarded half of the original reward.
        // In addition, rating will NOT incrase if player doesn't complete delivery before timer runs out
        if (!GameContext.Instance.TimerService.IsRunning(TimerKeys.DELIVERY))
        {
            rewardAmount /= 2;
        }
        else
        {
            GameContext.Instance.RatingService.IncreaseRating(1);
        }
        GameContext.Instance.PlayerWallet.AddMoney(rewardAmount);

        GameContext.Instance.DialogManager.DisplayDeliveryCompletedDialog();

        //give player 30s grace period from bully after complete a delivery
        BullyAI.GracePeriodEndTime = Time.time + 30f;
        GameContext.Instance.ToastService.Display("Granny's gratitude will shield you from bully for 30s.", ToastType.INFO, 5.0f);

        _deliveryItemEffectController.Clear();
        DestroyDeliverable(5);
        GameContext.Instance.TimerService.RemoveTimer(TimerKeys.DELIVERY);
        GameContext.Instance.StopwatchService.RemoveStopwatch(StopwatchKeys.DELIVERY);
        GameEventBus.Instance.Emit(new DeliveryCompletedEvent(gameObject));
        _deliveryOptions.Clear();
    }

    public void RefreshDeliveryOptions()
    {
        _deliveryOptions.Clear();
        DeliveryModel easy = _deliveryGenerator.GenerateDeliveryWithDifficulty(Difficulty.EASY);
        DeliveryModel med = _deliveryGenerator.GenerateDeliveryWithDifficulty(Difficulty.MED);
        DeliveryModel hard = _deliveryGenerator.GenerateDeliveryWithDifficulty(Difficulty.HARD);
        _deliveryOptions.AddRange(new List<DeliveryModel> { easy, med, hard });
    }

    public void ApplyDeliveryItemsEffects()
    {
        _deliveryItemEffectController.ApplyDeliveryEffects();
    }

    public void RemoveDeliveryItemEffects()
    {
        _deliveryItemEffectController.RemoveDeliveryEffects();
    }

    private void DestroyDeliverable()
    {
        DestroyDeliverable(0);
    }

    private void DestroyDeliverable(float seconds)
    {
        if (!_deliverable) return;

        void destroyGameObject()
        {
            Destroy(_deliverable);
            _deliverable = null;
        }

        if (seconds > 0)
            GameContext.Instance.TimerService.StartTimer(
                gameObject.GetInstanceID().ToString(), seconds, destroyGameObject);
        else
            destroyGameObject();
    }
}