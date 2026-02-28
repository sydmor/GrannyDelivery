using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryOptionCard : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI deliverableTitle;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Image outline;

    public void RenderDeliveryCard(DeliveryDetails deliveryDetails)
    {
        icon.sprite = deliveryDetails.icon;
        deliverableTitle.text = deliveryDetails.deliverableName;
        rewardText.text = "$ " + deliveryDetails.rewards;
        timeText.text = deliveryDetails.time;
    }

    public void UpdateOutlineColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            outline.color = color;
        }
        else
        {
            Debug.LogWarning("Invalid hex color: " + hex);
        }
    }

}