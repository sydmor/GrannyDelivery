using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class DeliveryZone : MonoBehaviour
{

    public UnityEvent DeliveryCompletedEvent;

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
            DeliveryCompletedEvent?.Invoke();
        }
    }
}
