// Contributor: Michael Klein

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
    [SerializeField] private GameObject EasyDifficultyBadge;
    [SerializeField] private GameObject MedDifficultyBadge;
    [SerializeField] private GameObject HardDifficultyBadge;

    public void RenderDeliveryCard(DeliveryModel delivery)
    {
        DeliveryHelper deliveryHelper = GameContext.Instance.DeliveryHelper;
        icon.sprite = deliveryHelper.GetDeliveryItemSprite(delivery.ItemType);
        deliverableTitle.text = deliveryHelper.GetDeliveryItemName(delivery.ItemType);
        rewardText.text = "$ " + delivery.RewardAmount;
        timeText.text = TimeUtils.FormatTimer(delivery.InitialTimeLimit);
        RenderDifficultyBadge(delivery.Difficulty);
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