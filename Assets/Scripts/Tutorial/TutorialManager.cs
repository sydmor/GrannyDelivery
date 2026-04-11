using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{

    private TutorialStateManager _tutorialStateManager;
    private StateContext _stateContext;

    void Start()
    {
        GameEventBus.Instance.Subscribe<SceneFadeInFinishedEvent>(OnSceneFadeInFinished);
        GameEventBus.Instance.Subscribe<GameEvent>(OnGameEvent);
    }

    void Update()
    {
        _tutorialStateManager?.Tick(_stateContext);
    }

    void OnDestroy()
    {
        GameEventBus.Instance.Unsubscribe<SceneFadeInFinishedEvent>(OnSceneFadeInFinished);
        GameEventBus.Instance.Unsubscribe<GameEvent>(OnGameEvent);
    }

    private void OnSceneFadeInFinished(SceneFadeInFinishedEvent e)
    {
        StateContext context = new(gameObject, null);
        _stateContext = context;
        _tutorialStateManager = new(_stateContext);
    }

    public void OnGameEvent(GameEvent gameEvent)
    {
        if (_tutorialStateManager == null) return;
        
        IState currState = _tutorialStateManager.CurrentState;

        if (currState is ITutorialStep step)
        {
            if (step.CompletionEventType.IsAssignableFrom(gameEvent.GetType()))
            {
                _tutorialStateManager.Next();
            }
        }
    }
}
