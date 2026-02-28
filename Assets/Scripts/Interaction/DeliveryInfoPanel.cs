using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum Difficulty
{
    EASY, MED, HARD
}

public class DeliveryDetails
{
    public Sprite icon;
    public String deliverableName;
    public Difficulty difficulty;
    public int rewards;
    public string restriction;
    public string time;
}

public class DeliveryInfoPanel : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI deliverableTitle;
    public TextMeshProUGUI rewardText;
    public TextMeshProUGUI restrictionText;
    public TextMeshProUGUI timeText;

    public void RenderDeliverDetails(DeliveryDetails deliveryDetails)
    {

        icon.sprite = deliveryDetails.icon;
        deliverableTitle.text = deliveryDetails.deliverableName;
        rewardText.text = "$ " + deliveryDetails.rewards;
        restrictionText.text = deliveryDetails.restriction;
        timeText.text = deliveryDetails.time;
    }

}