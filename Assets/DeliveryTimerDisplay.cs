using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class DeliveryTimerDisplay : MonoBehaviour
{
    private TextMeshProUGUI _deliveryTimerText;
    private GameContext _gameContext;

    void Awake()
    {
        _deliveryTimerText = GetComponent<TextMeshProUGUI>();
        _gameContext = GameContext.Instance;
    }

    void LateUpdate()
    {
        DeliveryService deliveryService = _gameContext.DeliveryService;
        TimerService timerService = _gameContext.TimerService;

        if (deliveryService.GetCurrentDeliveryStatus() == DeliveryStatus.IN_PROGRESS)
        {
            float timeRemaining = timerService.GetRemainingTime(TimerKeys.DELIVERY);
            int secondsRemaining = (int)Mathf.Floor(timeRemaining);
            _deliveryTimerText.text = TimeUtils.FormatTimer(secondsRemaining);
        }
        else
        {
            _deliveryTimerText.text = "";
        }
    }
}
