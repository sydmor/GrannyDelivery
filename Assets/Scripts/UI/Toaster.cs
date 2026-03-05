using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
public class Toaster : MonoBehaviour
{
    public bool Show;
    public string Message;
    public ToastType Type = ToastType.INFO;

    [SerializeField] private Image _messagePanel;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Color _infoColor;
    [SerializeField] private Color _warnColor;
    [SerializeField] private Color _errorColor;

    private bool _showing = false;
    private Animator _anim;


    void LateUpdate()
    {
        if (IsAlreadyShowingAnotherToast)
        {
            ChangeToastMessage();
            ChangeToastColor();
            _showing = true;
            Show = false;
        }

        if (IsNewToast)
        {
            ChangeToastMessage();
            ChangeToastColor();
            FadeIn();
            _showing = true;
            Show = false;
        }

        if (ShouldCloseToast)
        {
            FadeOut();
            _showing = false;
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

        _messagePanel.color = color;
    }

    private void FadeIn()
    {
        _anim.SetTrigger("fadeIn");
    }

    private void FadeOut()
    {
        _anim.SetTrigger("fadeIn");
    }

    private void ChangeToastMessage()
    {
        _messageText.text = Message;
    }

    private bool IsAlreadyShowingAnotherToast => Show && _showing;
    private bool IsNewToast => Show && !_showing;
    private bool ShouldCloseToast => !Show && _showing;
}