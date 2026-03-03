using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryOptionsDialog : MonoBehaviour
{
    [SerializeField] private DeliveryInfoPanel deliveryInfoPanel;
    [SerializeField] private DeliveryOptionCard[] deliveryCards;
    [SerializeField] private Button submitButton;

    private DeliveryService _deliveryService;

    private int currIndex = 0;
    private int activeIndex = 0;
    private bool isShowing = false;
    private DeliveryModel _displayedDelivery;

    private Action _onClose;

    public void Display(Action onClose)
    {
        _onClose = onClose;
        if (isShowing) return;

        GameContext gameContext = GameContext.Instance;
        _deliveryService = gameContext.DeliveryService;
        List<DeliveryModel> options = _deliveryService.GetOptionsForNextDelivery();

        for (int i = 0; i < options.Count; i++)
        {
            DeliveryModel option = options[i];
            deliveryCards[i].RenderDeliveryCard(options[i]);
        }
        deliveryCards[0].UpdateOutlineColor("#ffffff");
        _displayedDelivery = options[0];
        deliveryInfoPanel.RenderDeliverDetails(_displayedDelivery);

        isShowing = true;

        gameObject.SetActive(true);
        Time.timeScale = 0f;

    }

    public void Close()
    {
        isShowing = false;
        _onClose.Invoke();
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Navigate(Vector2 direction)
    {
        if (!isShowing) return;

        if (direction == Vector2.up)
        {
            currIndex -= 1;
        }
        else if (direction == Vector2.down)
        {
            currIndex += 1;
        }

        // currIndex is clamped between 0 and 3 because elements 0 - 2 are delivery cards and element 3 is submit button
        currIndex = Mathf.Clamp(currIndex, 0, deliveryCards.Length - 1 + 1);

        UpdateSelection();
    }

    public void Submit()
    {
        activeIndex = currIndex;
        UpdateActive();
    }

    private void UpdateSelection()
    {
        for (int i = 0; i < deliveryCards.Length; i++)
        {
            bool isSelected = i == currIndex;

            if (isSelected)
            {
                deliveryCards[i].UpdateOutlineColor("#ffffff");
            }
            else
            {
                deliveryCards[i].UpdateOutlineColor("#5E4A86");
            }
        }

        Animator submitButtonAnim = submitButton.GetComponent<Animator>();
        if (currIndex == deliveryCards.Length)
        {
            submitButtonAnim.SetTrigger("Highlighted");
        }
        else
        {
            submitButtonAnim.SetTrigger("Normal");
        }
    }

    private void UpdateActive()
    {

        List<DeliveryModel> options = _deliveryService.GetOptionsForNextDelivery();

        for (int i = 0; i < deliveryCards.Length; i++)
        {
            bool isActive = i == activeIndex;
            DeliveryModel option = options[i];

            if (isActive)
            {
                _displayedDelivery = option;
                option.DeliveryLocation.DisplayMapMarkers();
                deliveryInfoPanel.RenderDeliverDetails(option);
            }
            else
            {
                option.DeliveryLocation.HideMapMarkers();
            }
        }

        if (currIndex == deliveryCards.Length)
        {
            Close();
            GameContext.Instance.DeliveryService.StartDelivery(_displayedDelivery);
            return;
        }

    }

}
