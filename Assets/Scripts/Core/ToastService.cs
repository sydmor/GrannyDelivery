// Contributor: Michael Klein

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
        toaster.Message = message;
        toaster.Type = type;
        toaster.Duration = duration;
        toaster.Show = true;
    }

}