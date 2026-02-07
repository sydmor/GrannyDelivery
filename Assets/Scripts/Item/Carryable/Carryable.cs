using System.Collections.Generic;
using UnityEngine;

public class Carryable : MonoBehaviour
{
    public List<CarryPose> CarryPoses;
    public CarryPose PreferredCarryPose;
    public bool IsPickedUp = false;

    private Rigidbody _rb;
    private Collider _collider;

    public void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        if (CarryPoses == null)
            Debug.Log(name + "does not have any carry poses set!");
    }

    public void Update()
    {
        if (_rb != null)
        {
            _rb.isKinematic = !IsPickedUp;
            _rb.useGravity = !IsPickedUp;
        }
        if (_collider != null)
            _collider.enabled = !IsPickedUp;
    }

    public void OnPickUp()
    {
        IsPickedUp = true;
    }

    public void OnDrop()
    {
        IsPickedUp = false;
    }
}
