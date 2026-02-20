using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    public string Name;
    public string HintTemplate;

    public void Awake()
    {
        InputSystem.onDeviceChange += OnDeviceChange;
    }

    private void OnDeviceChange(InputDevice inputDevice, InputDeviceChange change)
    {
        Debug.Log(change);
    }
}
