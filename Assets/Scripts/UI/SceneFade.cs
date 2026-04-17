// Contributor: Michael Klein

using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SceneFade : MonoBehaviour
{

    private Animator _anim;

    void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    public void FadeIn()
    {

    }

    public void FadeOut()
    {

    }

    private void EmitSceneFadeInStartedEvent()
    {
        GameEventBus.Instance.Emit(new SceneFadeInStartedEvent(gameObject));
    }

    void EmitSceneFadeInFinishedEvent()
    {
        GameEventBus.Instance.Emit(new SceneFadeInFinishedEvent(gameObject));
    }

    void EmitSceneFadeOutStartedEvent()
    {
        GameEventBus.Instance.Emit(new SceneFadeOutStartedEvent(gameObject));
    }

    void EmitSceneFadeOutFinishedEvent()
    {
        GameEventBus.Instance.Emit(new SceneFadeOutFinishedEvent(gameObject));
    }
}
