// Contributor: Michael Klein

using System;
using UnityEngine;

public class TutorialBoundary : MonoBehaviour
{

    [SerializeField] private string _tutorialStep;

    private void Start()
    {
        GameEventBus.Instance.Subscribe<TutorialStepCompletedEvent>(Remove);
    }

    private void Remove(TutorialStepCompletedEvent e)
    {
        if (!String.Equals(e.Step?.GetType()?.Name, _tutorialStep, StringComparison.OrdinalIgnoreCase)) return;
        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        GameEventBus.Instance.Unsubscribe<TutorialStepCompletedEvent>(Remove);
    }
}