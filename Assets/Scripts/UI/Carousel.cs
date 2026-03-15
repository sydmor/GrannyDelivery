// Contributor: Michael Klein

using System.Linq;
using UnityEngine;

public class Carousel : MonoBehaviour
{
    public GameObject[] Panels;

    void OnEnable()
    {
        for (int i = 0; i < Panels.Count(); i++)
        {
            Panels[i].SetActive(i == 0);
        }
    }
}