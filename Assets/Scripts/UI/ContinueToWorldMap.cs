// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.UI;

public class ContinueToWorldMap : MonoBehaviour
{
    [SerializeField] private Button _button;

    void Awake()
    {
        _button.onClick.AddListener(LoadTutorialScene);
    }

    void LoadTutorialScene()
    {
        SceneController.Instance.ChangeScene("WorldMap");
    }
}