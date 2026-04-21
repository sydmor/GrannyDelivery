// Contributor: Michael Klein
// Contributor: Sydney Morisoli
// Contributor: Dev Patel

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
        Displayer displayer = GetComponent<Displayer>();

        // If Carrior is carrying a carryable, then drop instead of interact.
        if (carrior.CurrentCarryable != null)
        {
            carrior.Drop();
        }

        if (Interactable != null)
        {
            Debug.Log(gameObject.name + "is interacting with " + Interactable.Name);

            Carryable carryable = Interactable.GetComponent<Carryable>();
            IDisplayable displayable = Interactable.GetComponent<IDisplayable>();

            TrashSearcher searcher = Interactable.GetComponent<TrashSearcher>();
            GiftBoxOpener giftBox = Interactable.GetComponent<GiftBoxOpener>();

            if (carryable != null && carrior != null)
            {
                ClearInteractable();
                carrior.Pickup(carryable);
                return;
            }

            if (displayable != null && displayer != null)
            {
                ClearInteractable();
                displayable.Display();
                return;
            }

            if (searcher != null)
            {
                ClearInteractable();
                searcher.Search();
                return;
            }

            if (giftBox != null)
            {
                ClearInteractable();
                giftBox.Open();
                return;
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
            UpdateHint();
        }
    }

    private void SetInteractable(Interactable interactable)
    {
        Interactable = interactable;
        UpdateHint();
    }


    private void UpdateHint()
    {
        if (DisplayButtonHints)
        {
            if (Interactable == null)
            {
                ClearButtonHintEvent.Invoke();
            }
            else
            {
                string buttonHintTemplate = Interactable.HintTemplate;
                string buttonHintText = buttonHintTemplate.Replace("[BUTTON]", _interactActionBinding);
                DisplayButtonHintEvent.Invoke(buttonHintText);
            }
        }
    }

    private void ClearInteractable()
    {
        Interactable = null;
        // Ensures button hint is updated once 
        // Interactable is not longer able to be interacted with.
        UpdateHint();
    }

    private bool ShouldListenForInteractables()
    {
        // If Interactor is already carrying a deliverable, then they should
        // not be able to interact with anything.
        Carrior carrior = GetComponent<Carrior>();
        return carrior.CurrentCarryable == null;
    }
}
