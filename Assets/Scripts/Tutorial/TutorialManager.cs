using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{

    private TutorialStateManager _tutorialStateManager;

    [SerializeField] private TutorialInstructionPanel tutorialUI;
    [SerializeField] private ThirdPersonCamera camera;

    private StateContext _stateContext;


    void Awake()
    {
        StateContext context = new(gameObject, null);
        _stateContext = context;
        _tutorialStateManager = new(_stateContext);
    }


    void Start()
    {
        GameContext.Instance.GameEventBus.Subscribe<GameEvent>(HandleEvent);
    }

    void Update()
    {
        _tutorialStateManager.Tick(_stateContext);
    }

    void OnDestroy()
    {
        GameContext.Instance.GameEventBus.Unsubscribe<GameEvent>(HandleEvent);
    }

    public void HandleEvent(GameEvent gameEvent)
    {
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
