// Contributor: Michael Klein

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

    public void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        _obstacle = GetComponent<NavMeshObstacle>();
        if (CarryPoses == null)
            Debug.Log(name + "does not have any carry poses set!");
    }

    // To be invoked when Carrior successfully grabs Carryable
    public void OnGrab()
    {
        GetComponent<UprightAfterStabilizing>().CancelUprightCaroutine();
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
        GetComponent<UprightAfterStabilizing>().EnableUpright();
        transform.SetParent(null);
        PreferredCarryPose = null;
        _rb.isKinematic = false;
        _rb.useGravity = true;
        _collider.enabled = true;
        _obstacle.enabled = true;
    }
}
