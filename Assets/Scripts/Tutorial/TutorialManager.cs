using UnityEngine;

public class TutorialManager : MonoBehaviour
{

    private TutorialStateManager _tutorialStateManager = new();

    void Start()
    {
        GameContext.Instance.GameEventBus.Subscribe<GameEvent>(HandleEvent);
    }

    void OnDestroy()
    {
        GameContext.Instance.GameEventBus.Unsubscribe<GameEvent>(HandleEvent);
    }

    public void HandleEvent(GameEvent gameEvent)
    {
        Debug.Log("Callback invoked!");
        var currState = _tutorialStateManager.CurrState;

        if (currState is ITutorialStep step)
        {
            if (gameEvent.GetType() == step.CompletionEventType)
            {
                _tutorialStateManager.Next();
            }
        }
    }
}
