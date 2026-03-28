// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.UI;

public class DeliveryCompletedDialog : MonoBehaviour, IDialog, ISubmittable
{
    public AudioSource backgroundMusic;
    public AudioSource completeMusic;
    [SerializeField] private Button _button;
    public void Build()
    {
        _button.onClick.AddListener(() => GameContext.Instance.DialogManager.CloseDialog());
    }
    public void Display()
    {
        backgroundMusic.volume = 0.0f;
        completeMusic.Play();
        gameObject.SetActive(true);
    }
    public void OnSubmit()
    {
        _button.onClick.Invoke();
    }
    public void Reset()
    {
        backgroundMusic.volume = 0.6f;
        gameObject.SetActive(false);
        _button.onClick.RemoveAllListeners();
    }
}