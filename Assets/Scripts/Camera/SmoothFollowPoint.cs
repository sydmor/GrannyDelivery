// Contributer: Dev Patel
using UnityEngine;

public class SmoothFollowPoint : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.08f;
    public Vector3 offset = new Vector3(0f, 1.5f, 0f);

    private Vector3 velocity;

    private void Awake()
    {
        if (target != null)
            transform.position = target.position + offset;
    }

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}