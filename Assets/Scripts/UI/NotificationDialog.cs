// Contributor: Michael Klein

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationDialogConfig
{
    public string Title;
    public string Message;
    public UIButton Button;

    public NotificationDialogConfig(string title, string message, UIButton button)
    {
        Title = title;
        Message = message;
        Button = button;
    }
}

public class NotificationDialog : MonoBehaviour, IDialog
{

    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _buttonText;

    public void Build(NotificationDialogConfig config)
    {
        _titleText.text = config.Title;
        _messageText.text = config.Message;
        _button.onClick.AddListener(() => config.Button.Action.Invoke());
        _buttonText.text = config.Button.Text;
    }

    public void Display()
    {
        gameObject.SetActive(true);
    }

    public void Reset()
    {
        gameObject.SetActive(false);
        _titleText.text = "";
        _messageText.text = "";
        _button.onClick.RemoveAllListeners();
        _buttonText.text = "";
    }
}