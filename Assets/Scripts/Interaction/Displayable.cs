using System.Linq;
using UnityEngine;

public class Displayable : MonoBehaviour
{
    [SerializeField] private GameObject popupCanvas;
    private GameContext _gameContext;

    [SerializeField]
    private DeliveryOptionCard[] deliveryCards;

    public DeliveryInfoPanel deliveryInfoPanel;

    private int currIndex = 0;
    private int activeIndex = 0;
    private bool isShowing = false;

    void Awake()
    {
        if (!deliveryInfoPanel)
            Debug.Log("A DeliveryInfoPanel has not been assigned to " + name);
        _gameContext = FindFirstObjectByType<GameContext>();
        if (!_gameContext)
            Debug.LogError("A GameManager component cannot be found in scene.");
    }

    void Start()
    {

    }


    public void Display()
    {
        if (isShowing) return;

        for (int i = 0; i < deliveryCards.Count(); i++)
        {
            DeliveryDetails deliveryDetails = _gameContext.GetCurrentDeliveryOptions()[i];
            deliveryCards[i].RenderDeliveryCard(deliveryDetails);
        }

        deliveryCards[0].UpdateOutlineColor("#ffffff");
        deliveryInfoPanel.RenderDeliverDetails(_gameContext.GetCurrentDeliveryOptions()[0]);

        isShowing = true;

        popupCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Close()
    {
        isShowing = false;

        popupCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Navigate(Vector2 direction)
    {
        Debug.Log("Navigating!");
        if (!isShowing) return;

        if (direction == Vector2.up)
        {
            currIndex -= 1;
        }
        else if (direction == Vector2.down)
        {
            currIndex += 1;
        }

        currIndex = Mathf.Clamp(currIndex, 0, deliveryCards.Length - 1);
        UpdateSelection();
    }

    public void Submit()
    {
        Debug.Log("SUBMITTING TEST");
        activeIndex = currIndex;
        UpdateActive();
    }

    private void UpdateSelection()
    {
        for (int i = 0; i < deliveryCards.Count(); i++)
        {
            bool isSelected = i == currIndex;

            if (isSelected)
            {
                // Change color of outline to white
                deliveryCards[i].UpdateOutlineColor("#ffffff");
            }
            else
            {
                deliveryCards[i].UpdateOutlineColor("#5E4A86");
            }

        }
    }


    private void UpdateActive()
    {
        for (int i = 0; i < deliveryCards.Count(); i++)
        {
            bool isActive = i == activeIndex;


            if (isActive)
            {
                // TODO: Render Minimap Markers
                DeliveryDetails deliveryDetails = _gameContext.GetCurrentDeliveryOptions()[i];
                deliveryInfoPanel.RenderDeliverDetails(deliveryDetails);
            }
        }
    }
}