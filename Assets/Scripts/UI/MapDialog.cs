// Contributor: Michael Klein

using UnityEngine;

public class MapDialog : MonoBehaviour, IDialog
{
    public void Display()
    {
        gameObject.SetActive(true);
    }

    public void Reset()
    {
        gameObject.SetActive(false);
    }
}
