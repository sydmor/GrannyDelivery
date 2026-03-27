// Contributor: Michael Halpin
// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;

    private bool isPaused = false;

    private void Update()
    {
        DialogManager dialogManager = GameContext.Instance.DialogManager;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && dialogManager.CurrentDialog == null)
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;

        pauseCanvas.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        Debug.Log("[DEBUG] Resume button pressed");
        Unpause();
    }

    public void QuitGame()
    {
        Debug.Log("[DEBUG] Quit button pressed");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void Unpause()
    {
        isPaused = false;
        pauseCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenHowToPlay()
    {
        Unpause();
        GameContext.Instance.CarouselManager.DisplayHowToPlayCarousel();
    }
}