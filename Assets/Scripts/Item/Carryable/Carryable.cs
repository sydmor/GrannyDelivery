using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshObstacle))]
[RequireComponent(typeof(Interactable))]
public class Carryable : MonoBehaviour
{
    public List<CarryPose> CarryPoses;
    public CarryPose PreferredCarryPose;
    private Rigidbody _rb;
    private Collider _collider;
    private NavMeshObstacle _obstacle;

    public bool CanBePickedUp { private set; get; }

    public void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        _obstacle = GetComponent<NavMeshObstacle>();
        if (CarryPoses == null)
            Debug.Log(name + "does not have any carry poses set!");
    }

    public void Update()
    {
        float tiltAngle = Vector3.Angle(transform.up, Vector3.up);
        CanBePickedUp = tiltAngle > 1f ? false : true;
    }

    // To be invoked when Carrior successfully grabs Carryable
    public void OnGrab()
    {
        _rb.isKinematic = true;
        _rb.useGravity = false;
        _collider.enabled = false;
        _obstacle.enabled = false;
    }

    // To be invoked when Carrior successfully pickups Carryable.
    public void OnPickUp(Carrior carrior)
    {
        transform.SetParent(carrior.CarryAnchor);
        transform.localPosition = Vector3.zero;
        transform.localRotation = PreferredCarryPose.ForwardRotation;
    }

    // To be invoked when Carrior releases Carryable.
    public void OnRelease()
    {
        transform.SetParent(null);
        PreferredCarryPose = null;
        _rb.isKinematic = false;
        _rb.useGravity = true;
        _collider.enabled = true;
        _obstacle.enabled = true;
    }
}
