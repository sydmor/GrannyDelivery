using UnityEngine;

public enum ToastType
{
    INFO,
    WARN,
    ERROR
}

public class ToastService : MonoBehaviour
{

    [SerializeField] private Toaster toaster;

    public void Display(string message, ToastType type, float duration)
    {
        TimerService timerService = GameContext.Instance.TimerService;

        toaster.Message = message;
        toaster.Type = type;
        toaster.Show = true;
        
        timerService.StartTimer(TimerKeys.TOAST, duration, Clear);
    }

    public void Hide()
    {
        Clear();
    }

    private void Clear()
    {
        toaster.Message = "";
        toaster.Type = ToastType.INFO;
        toaster.Show = false;

        TimerService timerService = GameContext.Instance.TimerService;
        if (timerService.IsRunning(TimerKeys.TOAST))
        {
            timerService.RemoveTimer(TimerKeys.TOAST);
        }
    }

}