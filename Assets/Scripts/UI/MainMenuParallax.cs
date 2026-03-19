using UnityEngine;

/// <summary>
/// Michael Halpin
/// </summary>
public class MainMenuParallax : MonoBehaviour
{
    private Material material;
    private float offset;
    
    public float speed = 0.03f;

    void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();

        material = renderer.material;
    }

    void Update()
    {
        if (material is not null)
        {
            offset += speed * Time.deltaTime;
            material.mainTextureOffset = new Vector2(offset, 0f);
        }
        else
        {
            Debug.LogWarning("Parallax material is null.");
        }
    }
}
