using UnityEngine;

public class Skinner : MonoBehaviour
{
    void Awake()
    {
        ActivateRandomSkin();
    }

    void ActivateRandomSkin()
    {
        int childCount = transform.childCount;

        // Collect valid skins (ignore "Root")
        System.Collections.Generic.List<GameObject> skins =
            new System.Collections.Generic.List<GameObject>();

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);

            if (child.name != "Root")
                skins.Add(child.gameObject);
        }

        if (skins.Count == 0)
            return;

        int randomIndex = Random.Range(0, skins.Count);

        for (int i = 0; i < skins.Count; i++)
            skins[i].SetActive(i == randomIndex);
    }
}