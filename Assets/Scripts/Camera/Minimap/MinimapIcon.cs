using UnityEngine;

/// <summary>
/// Michael Halpin
/// </summary>
public class MinimapIcon : MonoBehaviour
{
    // lock rotation of icons on the map
    void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}