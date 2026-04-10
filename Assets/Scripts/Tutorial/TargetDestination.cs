using UnityEngine;

public class TargetDestination : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameContext.Instance.GameEventBus.Emit(new DestinationReachedEvent(gameObject));
            gameObject.SetActive(false);
        }
    }
}