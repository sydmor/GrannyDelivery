using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class DeliveryZone : MonoBehaviour
{

    public UnityEvent DeliveryCompletedEvent;

    private MinimapFollow _minimapIcon;
    [SerializeField] private GameObject _fullmapIcon;

    void Awake()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning(name + "does not have a RigidBody component attached. "
            + " In order to detect carryable trigger, it must have a RigidBody Component");
            return;
        }
        rb.isKinematic = true;
        rb.useGravity = false;
    }


    void OnTriggerEnter(Collider other)
    {
        // If carryable is placed in delivery zone, then emit DeliveryCompletedEvent
        Carryable carryable = other.GetComponent<Carryable>();
        if (carryable != null)
        {
            GameContext.Instance.DeliveryService.CompleteDelivery();
            DeliveryCompletedEvent?.Invoke();
        }
    }

    public void Enable()
    {
        gameObject.SetActive(true);
    }

    public void Disable()
    {
        gameObject.SetActive(false);
    }

    public void DisplayMapMarkers()
    {
        _fullmapIcon.transform.position = new Vector3(
            transform.position.x, _fullmapIcon.transform.position.y, transform.position.z);
        _fullmapIcon.gameObject.SetActive(true);
    }

    public void HideMapMarkers()
    {
        _fullmapIcon.gameObject.SetActive(false);
    }
}
