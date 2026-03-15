// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.UI;

public class DeliveryCompletedDialog : MonoBehaviour, IDialog, ISubmittable
{
    [SerializeField] private Button _button;
    public void Build()
    {
        _button.onClick.AddListener(() => GameContext.Instance.DialogManager.CloseDialog());
    }
    public void Display()
    {
        gameObject.SetActive(true);
    }
    public void OnSubmit()
    {
        _button.onClick.Invoke();
    }
    public void Reset()
    {
        gameObject.SetActive(false);
        _button.onClick.RemoveAllListeners();
    }
}