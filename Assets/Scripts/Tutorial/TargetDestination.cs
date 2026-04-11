using UnityEngine;

public class TargetDestination : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameEventBus.Instance.Emit(new DestinationReachedEvent(gameObject));
            gameObject.SetActive(false);
        }
    }
}