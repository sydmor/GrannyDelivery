// Contributor: Michael Klein

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DeliveryOptionsDialog : MonoBehaviour, IDialog
// , INavigatable, ISubmittable
{
    [SerializeField] private DeliveryInfoPanel _deliveryInfoPanel;
    [SerializeField] private DeliveryOptionCard[] _deliveryCards;
    [SerializeField] private Button _submitButton;

    private int currIndex = 0;
    private DeliveryModel _displayedDelivery;
    // private List<DeliveryModel> _options;

    public void Build()
    {
        List<DeliveryModel> options = GameContext.Instance.DeliveryService.GetOptionsForNextDelivery();
        // _options = options;

        for (int i = 0; i < options.Count; i++)
        {
            _deliveryCards[i].RenderDeliveryCard(options[i]);
        }
        _deliveryCards[0].UpdateOutlineColor("#ffffff");
        _displayedDelivery = options[0];
        _deliveryInfoPanel.RenderDeliverDetails(_displayedDelivery);
        _displayedDelivery.DeliveryLocation.DisplayFullMapMarker();

        void onSubmit()
        {
            GameContext gameContext = GameContext.Instance;
            DeliveryService deliveryService = gameContext.DeliveryService;
            DialogManager dialogManager = gameContext.DialogManager;

            if (DeliveryStatus.IN_PROGRESS == deliveryService.GetCurrentDeliveryStatus())
            {
                string title = "Cancel Current Delivery?";
                string message = "You already have an active delivery.  " +
                    "Are you sure you want to start a new one? \n" +
                    "Cancelling will decrease your rating by 1.";
                void onYes()
                {
                    deliveryService.CancelDelivery();
                    deliveryService.StartDelivery(_displayedDelivery);
                }
                dialogManager.DisplayYesNoDialog(title, message, onYes, null);
            }
            else
            {
                GameContext.Instance.DeliveryService.StartDelivery(_displayedDelivery);
                GameContext.Instance.DialogManager.CloseDialog();
            }
        }
        _submitButton.onClick.AddListener(onSubmit);
    }

    public void Display()
    {
        gameObject.SetActive(true);
    }

    public void Reset()
    {
        DeliveryModel activeDelivery = GameContext.Instance.DeliveryService.GetActiveDelivery();
        if (_displayedDelivery != null && _displayedDelivery != activeDelivery)
            _displayedDelivery.DeliveryLocation.HideFullMapMarker();

        gameObject.SetActive(false);
        for (int i = 0; i < _deliveryCards.Length; i++)
        {
            _deliveryCards[i].UpdateOutlineColor("#5E4A86");
        }
        currIndex = 0;

        _submitButton.onClick.RemoveAllListeners();
    }

    // public void OnNavigate(Vector2 direction)
    // {
    //     if (direction == Vector2.up)
    //     {
    //         currIndex -= 1;
    //     }
    //     else if (direction == Vector2.down)
    //     {
    //         currIndex += 1;
    //     }

    //     // currIndex is clamped between 0 and 3 because elements 0 - 2 are delivery cards and element 3 is submit button
    //     currIndex = Mathf.Clamp(currIndex, 0, _deliveryCards.Length - 1 + 1);

    //     UpdateSelection();
    // }

    public void OnSubmit()
    {
        // If Submit occurs on one of the delivery cards...
        if (currIndex < 3)
        {
            List<DeliveryModel> options = GameContext.Instance.DeliveryService.GetOptionsForNextDelivery();

            for (int i = 0; i < _deliveryCards.Length; i++)
            {
                bool isActive = i == currIndex;
                DeliveryModel option = options[i];

                if (isActive)
                {
                    _displayedDelivery = option;
                    option.DeliveryLocation.DisplayFullMapMarker();
                    _deliveryInfoPanel.RenderDeliverDetails(option);
                }
                else
                {
                    option.DeliveryLocation.HideFullMapMarker();
                }
            }
        }
        // If the Submit occurs on the submit button...
        else
        {
            _submitButton.onClick.Invoke();
        }
    }

    public void OnClickCard(int index)
    {
        currIndex = index;
        UpdateSelection();
        OnSubmit();
    }

    private void UpdateSelection()
    {
        for (int i = 0; i < _deliveryCards.Length; i++)
        {
            bool isSelected = i == currIndex;

            if (isSelected)
            {
                _deliveryCards[i].UpdateOutlineColor("#ffffff");
                // if (_options != null)
                // {
                //     _displayedDelivery = _options[i];
                //     _deliveryInfoPanel.RenderDeliverDetails(_displayedDelivery);
                //     for (int j = 0; j < _deliveryCards.Length; j++)
                //     {
                //         if (j == i) _options[j].DeliveryLocation.DisplayFullMapMarker();
                //         else _options[j].DeliveryLocation.HideFullMapMarker();
                //     }
                // }
            }
            else
            {
                _deliveryCards[i].UpdateOutlineColor("#5E4A86");
            }
        }

        Animator submitButtonAnim = _submitButton.GetComponent<Animator>();
        if (currIndex == _deliveryCards.Length)
        {
            submitButtonAnim.SetTrigger("Highlighted");
        }
        else
        {
            submitButtonAnim.SetTrigger("Normal");
        }
    }


}
