using System;
using UnityEngine;
using UnityEngine.Events;

public class Interactor : MonoBehaviour
{
    public float RaycastDistance = 1f;

    public Interactable Interactable;

    public bool DisplayButtonHints = false;
    public UnityEvent<string> DisplayButtonHintEvent;
    public UnityEvent ClearButtonHintEvent;

    private string _interactActionBinding;

    public void Interact()
    {
        Carrior carrior = GetComponent<Carrior>();
        // If Carrior is carrying a carryable, then drop instead of interact.
        if (carrior.CurrentCarryable != null)
        {
            carrior.Drop();
        }

        if (Interactable != null)
        {
            Debug.Log(gameObject.name + "is interacting with " + Interactable.Name);

            Carryable carryable = Interactable.GetComponent<Carryable>();

            if (carryable != null && carrior != null)
            {
                ClearInteractable();
                carrior.Pickup(carryable);
            }
        }
    }

    void Update()
    {
        if (ShouldListenForInteractables())
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, RaycastDistance);

            Interactable found = null;

            foreach (var hit in hits)
            {
                found = hit.GetComponent<Interactable>();
                if (found == null) continue;
                if (found != null) break;
            }

            if (found != Interactable)
            {
                if (found == null)
                {
                    ClearInteractable();
                }
                else
                {
                    SetInteractable(found);
                }
            }
        }
    }

    public void UpdateInteractButtonBinding(string interactButtonBinding)
    {
        _interactActionBinding = interactButtonBinding;
        if (Interactable != null)
        {
            UpdateHint(Interactable);
        }
    }

    private void SetInteractable(Interactable interactable)
    {
        Interactable = interactable;
        UpdateHint(interactable);
    }

    private void UpdateHint(Interactable interactable)
    {
        if (DisplayButtonHints)
        {
            String buttonHintTemplate = interactable.HintTemplate;
            string buttonHintText = buttonHintTemplate.Replace("[BUTTON]", _interactActionBinding);
            DisplayButtonHintEvent.Invoke(buttonHintText);
        }
    }

    private void UpdateHint()
    {
        if (DisplayButtonHints)
        {
            ClearButtonHintEvent.Invoke();
        }
    }

    private void ClearInteractable()
    {
        Interactable = null;
        UpdateHint();
    }

    private bool ShouldListenForInteractables()
    {
        Carrior carrior = GetComponent<Carrior>();
        return carrior.CurrentCarryable == null;
    }
}
