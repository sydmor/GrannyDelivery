using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Michael Halpin
/// 
/// Randomly assing the possible skins to the NPCs for 
/// added variation.
/// </summary>
public class Skinner : MonoBehaviour
{
    void Awake()
    {
        ActivateRandomSkin();
    }

    /// <summary>
    /// Activate a random skin in the NPC variant prefab.
    /// </summary>
    void ActivateRandomSkin()
    {
        int childCount = transform.childCount;

        List<GameObject> skins = new List<GameObject>();

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);

            if (child.name != "Root")
                skins.Add(child.gameObject);
        }

        if (skins.Count == 0)
            return;

        int skin = Random.Range(0, skins.Count);

        for (int i = 0; i < skins.Count; i++)
            skins[i].SetActive(i == skin);
    }
}