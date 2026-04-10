// Contributor: Michael Klein

using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DeliveryZone : MonoBehaviour
{
    [SerializeField] private GameObject _minimapIcon;
    [SerializeField] private GameObject _fullmapIcon;

    public bool IsPlayerInZone { get; private set; }

    void OnTriggerEnter(Collider other)
    {
        // If carryable is placed in delivery zone, then emit DeliveryCompletedEvent
        Carryable carryable = other.GetComponent<Carryable>();
        if (carryable != null)
        {
            GameContext.Instance.DeliveryService.CompleteDelivery();
            return;
        }

        if (other.CompareTag("Player"))
        {
            GameContext.Instance.GameEventBus.Emit(new PlayerReachedDeliveryDestinationEvent(gameObject));
            IsPlayerInZone = true;
        }

    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            IsPlayerInZone = false;
        }
    }

    public void EnableZone()
    {
        gameObject.SetActive(true);
        DisplayMinimapMarker();
        DisplayFullMapMarker();
    }

    public void DisableZone()
    {
        gameObject.SetActive(false);
        HideMinimapMarker();
        HideFullMapMarker();
    }

    public bool IsActive()
    {
        return enabled;
    }

    public void DisplayMinimapMarker()
    {
        _minimapIcon.transform.position = new Vector3(
            transform.position.x, _minimapIcon.transform.position.y, transform.position.z);
        _minimapIcon.SetActive(true);
    }

    public void HideMinimapMarker()
    {
        _minimapIcon.SetActive(false);
    }

    public void DisplayFullMapMarker()
    {
        _fullmapIcon.transform.position = new Vector3(
            transform.position.x, _fullmapIcon.transform.position.y, transform.position.z);
        _fullmapIcon.gameObject.SetActive(true);
    }

    public void HideFullMapMarker()
    {
        _fullmapIcon.gameObject.SetActive(false);
    }
}
