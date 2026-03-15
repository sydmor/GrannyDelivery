// Contributor: Michael Klein

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class YesNoDialogConfig
{
    public string Title { get; private set; }
    public string Message { get; private set; }
    public Action OnNo { get; private set; }
    public Action OnYes { get; private set; }

    public YesNoDialogConfig(String title, String message, Action onYes, Action onNo)
    {
        Title = title;
        Message = message;
        OnYes = onYes;
        OnNo = onNo;
    }
}

public class YesNoDialog : MonoBehaviour, IDialog, INavigatable
{
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _yesButton;
    [SerializeField] private Button _noButton;

    private Button _selectedButton;

    public void Build(YesNoDialogConfig config)
    {
        _titleText.text = config.Title;
        _messageText.text = config.Message;
        _yesButton.onClick.AddListener(() => config.OnYes.Invoke());
        _noButton.onClick.AddListener(() => config.OnNo.Invoke());
    }

    public void Display()
    {
        gameObject.SetActive(true);
    }

    public void OnNavigate(Vector2 direction)
    {
        Animator yesAnim = _yesButton.GetComponent<Animator>();
        Animator noAnim = _noButton.GetComponent<Animator>();

        if (direction == Vector2.right)
        {
            _selectedButton = _yesButton;
            yesAnim.SetTrigger("Highlighted");
            noAnim.SetTrigger("Normal");
        }
        else if (direction == Vector2.left)
        {
            _selectedButton = _noButton;
            noAnim.SetTrigger("Highlighted");
            yesAnim.SetTrigger("Normal");
        }
    }

    public void OnSubmit()
    {
        if (_selectedButton == _yesButton)
        {
            _yesButton.onClick.Invoke();
        }
        else if (_selectedButton == _noButton)
        {
            _noButton.onClick.Invoke();
        }
    }

    public void Reset()
    {
        gameObject.SetActive(false);
        _titleText.text = "";
        _messageText.text = "";
        _yesButton.onClick.RemoveAllListeners();
        _noButton.onClick.RemoveAllListeners();

        Animator yesAnim = _yesButton.GetComponent<Animator>();
        Animator noAnim = _noButton.GetComponent<Animator>();
        yesAnim.SetTrigger("Normal");
        noAnim.SetTrigger("Normal");
    }
}
