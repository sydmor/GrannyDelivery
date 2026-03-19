// Contributor: Michael Klein

using System.Collections.Generic;
using UnityEngine;

public class SpriteManager : MonoBehaviour
{
    public static SpriteManager Instance { get; private set; }

    private Dictionary<string, Sprite> _sprites = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        LoadAllSprites();

    }

    void Start()
    {
    }

    private void LoadAllSprites()
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>("Sprites");

        foreach (Sprite sprite in sprites)
        {
            _sprites[sprite.name] = sprite;
        }

        Debug.Log("Preloaded " + sprites.Length + " sprites.");
    }

    public Sprite GetSprite(string name)
    {
        try
        {
            return _sprites[name];
        }
        catch (KeyNotFoundException ignore)
        {
            Debug.LogError("Unable to find sprite: " + name);
            return null;
        }
    }
}
