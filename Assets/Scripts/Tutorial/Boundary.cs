using UnityEngine;

public class Boundary : MonoBehaviour
{

    [SerializeField] private string _boundaryId;

    private void Start()
    {
        GameContext.Instance.GameEventBus.Subscribe<ClearBoundaryEvent>(Remove);
    }

    private void Remove(ClearBoundaryEvent e)
    {
        if (e.BoundaryId != _boundaryId) return;
        gameObject.SetActive(false);
    }
}