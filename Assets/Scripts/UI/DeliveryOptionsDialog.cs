using System;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryOptionsDialog : MonoBehaviour
{
    [SerializeField] private DeliveryInfoPanel deliveryInfoPanel;
    [SerializeField] private DeliveryOptionCard[] deliveryCards;
    [SerializeField] private Button submitButton;

    [SerializeField] private GameContext _gameContext;

    private int currIndex = 0;
    private int activeIndex = 0;
    private bool isShowing = false;

    private Action _onClose;

    void Awake()
    {
        if (!deliveryInfoPanel)
            Debug.Log("A DeliveryInfoPanel has not been assigned to " + name);
    }

    public void Display(Action onClose)
    {
        _onClose = onClose;
        if (isShowing) return;

        for (int i = 0; i < deliveryCards.Length; i++)
        {
            DeliveryDetails deliveryDetails = _gameContext.GetCurrentDeliveryOptions()[i];
            deliveryCards[i].RenderDeliveryCard(deliveryDetails);
        }

        deliveryCards[0].UpdateOutlineColor("#ffffff");
        deliveryInfoPanel.RenderDeliverDetails(_gameContext.GetCurrentDeliveryOptions()[0]);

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
        for (int i = 0; i < deliveryCards.Length; i++)
        {
            bool isActive = i == activeIndex;

            if (isActive)
            {
                // TODO: Render Minimap Markers
                DeliveryDetails deliveryDetails = _gameContext.GetCurrentDeliveryOptions()[i];
                deliveryInfoPanel.RenderDeliverDetails(deliveryDetails);
            }
        }

        if (currIndex == deliveryCards.Length)
        {
            Close();
            return;
        }

    }

}
