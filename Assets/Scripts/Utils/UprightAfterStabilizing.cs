// Contributor: Michael Klein

using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class UprightAfterStabilizing : MonoBehaviour
{
    public float RotationSpeed = 10f;
    public float StabilizeDelay = 0.5f;
    public float VelocityThreshold = 0.05f;
    public float AngularThreshold = 0.05f;
    public float UprightAngleThreshold = 10f;

    private Rigidbody _rb;
    private bool _isUprighting = false;
    private bool _disableUpright = false;
    private Coroutine _uprightingCoroutine;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        if (_rb == null)
            Debug.Log("A rigidbody component has not been attached to " + name);
    }

    void FixedUpdate()
    {
        if (_isUprighting || _disableUpright) return;

        // Check to see if item has stopped moving...
        if (_rb.linearVelocity.magnitude < VelocityThreshold && _rb.angularVelocity.magnitude < AngularThreshold)
        {
            // Check to see if item is not upright...
            float tiltAngle = Vector3.Angle(transform.up, Vector3.up);
            if (tiltAngle > UprightAngleThreshold)
            {
                // Invoke coroutine to move item upright
                _uprightingCoroutine = StartCoroutine(UprightRoutine());
            }
        }
    }

    private IEnumerator UprightRoutine()
    {
        _isUprighting = true;
        _rb.isKinematic = true;
        _rb.useGravity = false;

        yield return new WaitForSeconds(StabilizeDelay);

        // smoothly interpolate the rotation of the object to the target rotation
        Quaternion targetRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, RotationSpeed * Time.deltaTime);
            yield return null;
        }
        transform.rotation = targetRotation;

        _isUprighting = false;
        _rb.isKinematic = false;
        _rb.useGravity = true;
        yield return null;
    }

    public void CancelUprightCaroutine()
    {
        _disableUpright = true;
        if (_uprightingCoroutine != null)
        {
            StopCoroutine(_uprightingCoroutine);
            _uprightingCoroutine = null;
        }
    }

    public void EnableUpright()
    {
        _disableUpright = false;
    }
}