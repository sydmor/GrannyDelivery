// Contributor: Michael Klein

using UnityEngine;

public class TargetDestination : MonoBehaviour
{

    [SerializeField] private string _enableOnTutorialStep = "";
    [SerializeField] private bool _disableUponTriggerEnter = true;

    void Start()
    {
        if (!_enableOnTutorialStep.Equals(""))
        {
            gameObject.SetActive(false);
            GameEventBus.Instance.Subscribe<TutorialStepCompletedEvent>(OnTutorialStepCompleted);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }

    void OnTutorialStepCompleted(TutorialStepCompletedEvent tutorialStepCompletedEvent)
    {
        if (tutorialStepCompletedEvent.Step.GetType().Name.Equals(_enableOnTutorialStep, System.StringComparison.OrdinalIgnoreCase))
        {
            gameObject.SetActive(true);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameEventBus.Instance.Emit(new DestinationReachedEvent(gameObject));
            if (_disableUponTriggerEnter) gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        GameEventBus.Instance.Unsubscribe<TutorialStepCompletedEvent>(OnTutorialStepCompleted);
    }
}