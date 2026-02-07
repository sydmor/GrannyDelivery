using UnityEngine;

public class Interactor : MonoBehaviour
{
    // TODO: Create different Raycast types. For example, raycast cone in front of 
    // game object to simulate eye sight.

    public float RaycastDistance = 1f;

    public Interactable interactable;

    public void Interact()
    {
        if (interactable != null)
        {
            Debug.Log(gameObject.name + "is interacting with " + interactable.Name);

            Carryable carryable = interactable.GetComponent<Carryable>();
            Carrior carrior = GetComponent<Carrior>();

            if (carryable != null && carrior != null)
            {
                carrior.Pickup(carryable);
            }
        }
        interactable = null;
    }

    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, RaycastDistance);

        foreach (var hit in hits)
        {
            interactable = hit.GetComponent<Interactable>();
            if (interactable == null) continue;

            // TODO: Display Hint on UI

            return;
        }
    }
}
