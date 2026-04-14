// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.SceneManagement;

public enum ToastType
{
    INFO,
    WARN,
    ERROR
}

public class ToastService : MonoBehaviour
{

    [SerializeField] private Toaster toaster;


    public void Display(string message, ToastType type, float duration, bool displayInTutorial = false)
    {
        if (!displayInTutorial && SceneManager.GetActiveScene().name.Equals("Tutorial", System.StringComparison.OrdinalIgnoreCase))
            return;

        toaster.Message = message;
        toaster.Type = type;
        toaster.Duration = duration;
        toaster.Show = true;
    }

}