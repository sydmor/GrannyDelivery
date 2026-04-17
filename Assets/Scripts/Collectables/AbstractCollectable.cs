// Contributor: Michael Klein
using UnityEngine;

public abstract class AbstractCollectable : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 50f;

    protected virtual void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        OnCollected(other);
    }

    protected abstract void OnCollected(Collider player);
}