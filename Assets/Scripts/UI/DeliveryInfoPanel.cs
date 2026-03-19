// Contributor: Michael Klein

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DeliveryDetails
{
    public Sprite icon;
    public String deliverableName;
    public Difficulty difficulty;
    public int rewards;
    public string restriction;
    public string time;
    public Vector3 destination;
}

public class DeliveryInfoPanel : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI deliverableTitle;
    public TextMeshProUGUI rewardText;
    public TextMeshProUGUI restrictionText;
    public TextMeshProUGUI timeText;

    public GameObject EasyDifficultyBadge;
    public GameObject MedDifficultyBadge;
    public GameObject HardDifficultyBadge;

    [SerializeField] private Transform playerPin;
    [SerializeField] private Transform destinationPin;

    public void RenderDeliverDetails(DeliveryModel delivery)
    {
        DeliveryHelper _deliveryHelper = GameContext.Instance.DeliveryHelper;
        destinationPin.position = new Vector3(
            delivery.DeliveryLocation.transform.position.x,
            destinationPin.position.y,
            delivery.DeliveryLocation.transform.position.z
        );

        icon.sprite = _deliveryHelper.GetDeliveryItemSprite(delivery.ItemType);
        deliverableTitle.text = _deliveryHelper.GetDeliveryItemName(delivery.ItemType);
        rewardText.text = "$ " + delivery.RewardAmount;
        restrictionText.text = _deliveryHelper.GetDeliveryItemRestrictionText(delivery.ItemType);
        timeText.text = TimeUtils.FormatTimer(delivery.InitialTimeLimit);
        RenderDifficultyBadge(delivery.Difficulty);
    }

    private void RenderDifficultyBadge(Difficulty difficulty)
    {
        EasyDifficultyBadge.SetActive(false);
        MedDifficultyBadge.SetActive(false);
        HardDifficultyBadge.SetActive(false);

        if (Difficulty.EASY == difficulty)
        {
            EasyDifficultyBadge.SetActive(true);
        }
        else if (Difficulty.MED == difficulty)
        {
            MedDifficultyBadge.SetActive(true);
        }
        else if (Difficulty.HARD == difficulty)
        {
            HardDifficultyBadge.SetActive(true);
        }
        else
        {
            Debug.Log("A difficult was not set. Difficulty Badge will not be added");
        }
    }

}