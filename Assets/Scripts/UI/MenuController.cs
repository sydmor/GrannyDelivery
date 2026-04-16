using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Michael Halpin
/// </summary>
public class MenuController : MonoBehaviour
{
    public void PlayGame()
    {
        Debug.Log("[DEBUG] Play button pressed");

        //SceneManager.LoadScene("WorldMap");
        SceneController.Instance.ChangeScene("DiaryIntro");
    }

    public void QuitGame()
    {
        Debug.Log("[DEBUG] Quit button pressed");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

}