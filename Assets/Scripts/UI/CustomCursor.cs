using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Texture2D texture;
    public Vector2 hotspot = Vector2.zero;

    void Start()
    {
        Cursor.SetCursor(texture, hotspot, CursorMode.Auto);
    }
}