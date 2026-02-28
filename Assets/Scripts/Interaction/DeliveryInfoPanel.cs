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

    public void RenderDeliverDetails(DeliveryDetails deliveryDetails)
    {
        destinationPin.position = new Vector3(
            deliveryDetails.destination.x,
            destinationPin.position.y,
            deliveryDetails.destination.z
        );

        icon.sprite = deliveryDetails.icon;
        deliverableTitle.text = deliveryDetails.deliverableName;
        rewardText.text = "$ " + deliveryDetails.rewards;
        restrictionText.text = deliveryDetails.restriction;
        timeText.text = deliveryDetails.time;
        RenderDifficultyBadge(deliveryDetails.difficulty);
    }

    // TODO: Move this to Helper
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