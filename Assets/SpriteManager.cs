using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpriteManager : MonoBehaviour
{

    private Dictionary<string, Sprite> _sprites = new();

    void Start()
    {
        LoadAllSprites();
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
