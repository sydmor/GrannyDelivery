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

    public void Build(YesNoDialogConfig config)
    {
        _titleText.text = config.Title;
        _messageText.text = config.Message;
    }

    public void Display()
    {
        gameObject.SetActive(true);
    }

    public void OnNavigate(Vector2 direction)
    {
        Debug.Log(direction);
        Animator yesAnim = _yesButton.GetComponent<Animator>();
        Animator noAnim = _noButton.GetComponent<Animator>();

        if (direction == Vector2.right)
        {
            yesAnim.SetTrigger("Highlighted");
            noAnim.SetTrigger("Normal");
        }
        else if (direction == Vector2.left)
        {
            noAnim.SetTrigger("Highlighted");
            yesAnim.SetTrigger("Normal");
        }
    }

    public void Reset()
    {
        gameObject.SetActive(false);
        _titleText.text = "";
        _messageText.text = "";

        Animator yesAnim = _yesButton.GetComponent<Animator>();
        Animator noAnim = _noButton.GetComponent<Animator>();
        yesAnim.SetTrigger("Normal");
        noAnim.SetTrigger("Normal");
    }
}
