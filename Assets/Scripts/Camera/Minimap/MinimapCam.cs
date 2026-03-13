using UnityEngine;

/// <summary>
/// Michael Halpin
/// </summary>
public class MinimapCam : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float height = 30f;

    private void LateUpdate()
    {
        if (!target) return;

        Vector3 targetPosition = target.position;
        targetPosition.y = height;

        transform.position = targetPosition;
    }
}