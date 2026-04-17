// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.Events;

public class SkateboardRingGame : MonoBehaviour
{
    [SerializeField] private SkateboardCollectable skateboardCollectable;
    [SerializeField] private SkateRing[] skateRings;
    [SerializeField] private float timeLimit;
    [SerializeField] private AudioClip successAudioClip;
    [SerializeField] private AudioSource playerAudioSource;
    [SerializeField] private UnityEvent skateboardGameEndEvent;

    private int _enteredRings = 0;
    private bool _started = false;

    void Update()
    {
        if (!_started) return;

        if (GameContext.Instance.TimerService.IsCompleted("skateboardRingGame"))
        {
            OnGameFail();
        }
        if (_enteredRings == skateRings.Length)
        {
            OnGameSuccess();
        }
    }

    public void Begin()
    {
        GameContext.Instance.TimerService.StartTimer("skateboardRingGame", timeLimit);
        foreach (SkateRing skateRing in skateRings)
        {
            skateRing.gameObject.SetActive(true);
        }

        _started = true;
    }

    public void End()
    {
        foreach (SkateRing skateRing in skateRings)
        {
            skateRing.ResetAndHide();
        }
        skateboardGameEndEvent.Invoke();
    }

    public void OnRingEntered()
    {
        _enteredRings += 1;
        playerAudioSource.PlayOneShot(successAudioClip);
    }

    private void OnGameSuccess()
    {
        Debug.Log("Player has successfully completed ring game");
        End();

    }

    private void OnGameFail()
    {
        Debug.Log("Player has failed to complet ring game");
        End();
    }



}