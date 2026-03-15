// Contributor: Michael Klein

using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Toaster : MonoBehaviour
{
    public bool Show;
    public string Message;
    public ToastType Type = ToastType.INFO;
    public float Duration = 0f;

    [SerializeField] private Image _messagePanel;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Color _infoColor;
    [SerializeField] private Color _warnColor;
    [SerializeField] private Color _errorColor;
    [SerializeField] private float _fadeSpeed = 5f;

    private bool _showing = false;
    private float _targetAlpha = 0f;
    private float _currAlpha = 0f;

    void Start()
    {
        Color panelColor = _messagePanel.color;
        panelColor.a = _currAlpha;
        _messagePanel.color = panelColor;

        Color textColor = _messageText.color;
        textColor.a = _currAlpha;
        _messageText.color = textColor;
    }

    void Update()
    {
        _currAlpha = Mathf.Lerp(_currAlpha, _targetAlpha, _fadeSpeed * Time.deltaTime);

        Color panelColor = _messagePanel.color;
        panelColor.a = _currAlpha;
        _messagePanel.color = panelColor;

        Color textColor = _messageText.color;
        textColor.a = _currAlpha;
        _messageText.color = textColor;
    }


    void LateUpdate()
    {
        if (IsAlreadyShowingAnotherToast)
        {
            ChangeToastMessage();
            ChangeToastColor();
            ResetTimer();
            StartTimer();
            _showing = true;
            Show = false;
        }

        if (IsNewToast)
        {
            ChangeToastMessage();
            ChangeToastColor();
            StartTimer();
            FadeIn();
            _showing = true;
            Show = false;
        }

        if (ShouldCloseToast && GameContext.Instance.TimerService.IsCompleted(TimerKeys.TOAST))
        {
            FadeOut();
            _showing = false;
        }


    }

    private void StartTimer()
    {
        TimerService timerService = GameContext.Instance.TimerService;
        timerService.StartTimer(TimerKeys.TOAST, Duration);
    }

    private void ResetTimer()
    {
        TimerService timerService = GameContext.Instance.TimerService;
        if (timerService.IsRunning(TimerKeys.TOAST))
        {
            timerService.RemoveTimer(TimerKeys.TOAST);
        }
    }

    private void ChangeToastColor()
    {
        Color color = Color.white;
        if (Type == ToastType.INFO)
        {
            color = _infoColor;
        }
        else if (Type == ToastType.WARN)
        {
            color = _warnColor;
        }
        else if (Type == ToastType.ERROR)
        {
            color = _errorColor;
        }
        else
        {
            Debug.Log("ToastType." + Type + " has not been mapped to a color.");
        }

        color.a = _currAlpha;
        _messagePanel.color = color;
    }

    private void FadeIn()
    {
        _targetAlpha = 1f;
    }

    private void FadeOut()
    {
        _targetAlpha = 0f;
    }

    private void ChangeToastMessage()
    {
        _messageText.text = Message;
    }

    private bool IsAlreadyShowingAnotherToast => Show && _showing;
    private bool IsNewToast => Show && !_showing;
    private bool ShouldCloseToast => !Show && _showing;
}