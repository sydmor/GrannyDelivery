//Contributor: Xi Xia
//Contributor: Sydney Morisoli

using UnityEditor;
using UnityEngine;
using System.Collections;

public class BullyMusicManager : MonoBehaviour 
{
    public static BullyMusicManager Instance;
    public AudioSource backgroundMusic;
    private AudioSource audioSource;
    private int activeBullies = 0;

    public float fadeDuration = 1f;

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
            StartCoroutine(FadeVolume(0.0f));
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
            StartCoroutine(FadeVolume(0.6f));
        }
    }

    // Fade overworld music up/down so it's less jarring of a transition
    IEnumerator FadeVolume(float targetVolume)
    {
        float startVolume = backgroundMusic.volume;

        float time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            backgroundMusic.volume = Mathf.Lerp(startVolume, targetVolume, time / fadeDuration);
            yield return null;
        }

        backgroundMusic.volume = targetVolume;
    }
}
