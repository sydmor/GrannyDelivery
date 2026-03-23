using UnityEngine;

/// <summary>
/// Michael Halpin
/// 
/// Script to control the sound of player footsteps
/// </summary>
public class PlayerFootstepsHandler : BaseHumanoid
{
    [Header("Audio Sources")]
    public AudioSource audioSource;
    public AudioClip[] grassSounds;
    public AudioClip[] roadSounds;

    public override void OnFootstep()
    {
        PlayFootstep();
    }

    void PlayFootstep()
    {
        AudioClip[] sounds = GetSoundsForSurface();

        if (sounds is null || sounds.Length == 0) return;

        audioSource.PlayOneShot(sounds[Random.Range(0, sounds.Length)]);
    }

    AudioClip[] GetSoundsForSurface()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f))
        {
            string tag = GetParentTag(hit.collider.transform);

            return tag switch
            {
                "Grass" => grassSounds,
                "Road" => roadSounds,
                _ => roadSounds,
            };
        }

        return roadSounds;
    }

    string GetParentTag(Transform transform)
    {
        while (transform != null)
        {
            if (!transform.CompareTag("Untagged")) return transform.tag;

            transform = transform.parent;
        }

        return "Untagged";
    }
}