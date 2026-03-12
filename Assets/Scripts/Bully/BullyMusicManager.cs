//Contributor: Xi Xia

using UnityEditor;
using UnityEngine;

public class BullyMusicManager : MonoBehaviour 
{
    public static BullyMusicManager Instance;
    private AudioSource audioSource;
    private int activeBullies = 0;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddBully()
    {
        activeBullies++;
        if(activeBullies == 1 && !audioSource.isPlaying){
            audioSource.Play();
        }
    }

    public void RemoveBully()
    {
        activeBullies--;
        if(activeBullies <= 0)
        {
            activeBullies = 0;
            audioSource.Stop();
        }
    }
}
