// Contributor: Michael Klein
using UnityEngine;
using UnityEngine.Events;

public class SkateboardCollectable : AbstractCollectable
{

    [SerializeField] private UnityEvent _collectedSkateboardEvent;

    protected override void OnCollected(Collider player)
    {
        player.GetComponent<PlayerMovementRootMotion>().StartSkateboarding();
        _collectedSkateboardEvent.Invoke();
        Destroy(this.gameObject);
    }
}
