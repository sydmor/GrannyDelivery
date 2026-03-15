// Contributor: Michael Klein

using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class DeliveryTimerDisplay : MonoBehaviour
{
    private TextMeshProUGUI _deliveryTimerText;
    private GameContext _gameContext;

    [SerializeField] private Color _timerTimeColor;
    [SerializeField] private Color _stopwatchTimeColor;

    void Awake()
    {
        _deliveryTimerText = GetComponent<TextMeshProUGUI>();
        _gameContext = GameContext.Instance;
    }

    void LateUpdate()
    {
        DeliveryService deliveryService = _gameContext.DeliveryService;
        TimerService timerService = _gameContext.TimerService;
        StopwatchService stopwatchService = _gameContext.StopwatchService;

        if (deliveryService.GetCurrentDeliveryStatus() == DeliveryStatus.IN_PROGRESS)
        {
            int timerTime = (int)Mathf.Floor(timerService.GetRemainingTime(TimerKeys.DELIVERY));
            int stopwatchTime = (int)Mathf.Ceil(stopwatchService.GetCurrentTime(StopwatchKeys.DELIVERY));
            if (timerTime <= 0)
            {
                _deliveryTimerText.text = TimeUtils.FormatTimer(stopwatchTime);
                _deliveryTimerText.color = _stopwatchTimeColor;
            }
            else
            {
                _deliveryTimerText.text = TimeUtils.FormatTimer(timerTime);
                _deliveryTimerText.color = _timerTimeColor;
            }
        }
        else
        {
            _deliveryTimerText.text = "";
        }
    }
}
