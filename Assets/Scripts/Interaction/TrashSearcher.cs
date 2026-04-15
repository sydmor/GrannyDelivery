// Contributor: Sydney Morisoli
using UnityEngine;

public class TrashSearcher : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource audioSource;
    public AudioClip trashSound;

    // Player info (wallet/inventory)
    [Header("Inventory")]
    [SerializeField] private PlayerWallet playerInventory;
    [SerializeField] private ShopItem soda;
    [SerializeField] private ShopItem dynamite;

    [Header("MoneyRewards")]
    [SerializeField] private int _moneyReward1 = 1;
    [SerializeField] private int _moneyReward2 = 2;

    [Header("Probabilities")]
    [SerializeField] private int _moneyReward1Chance = 25;
    [SerializeField] private int _moneyReward2Chance = 15;
    [SerializeField] private int _speedySodaChance = 10;
    [SerializeField] private int _dynamiteChance = 10;

    private bool hasBeenSearched = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // Randomly decides if the player will obtain, $1, $2, soda, firecracker, or nothing
    // Weighted odds for each reward is as follows:
    // $1: 25%
    // $2: 15%
    // Soda: 10%
    // Dynamite: 10%
    // Nothing: 40%
    public void Search()
    {
        string message = "You have already searched this trash can.";
        if (hasBeenSearched)
        {
            // Print warning
            GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f);
            return;
        }
        audioSource.PlayOneShot(trashSound);
        int roll = Random.Range(0, 100);

        int threshold1 = _moneyReward1Chance;
        int threshold2 = threshold1 + _moneyReward2Chance;
        int threshold3 = threshold2 + _speedySodaChance;
        int threshold4 = threshold3 + _dynamiteChance;

        if (roll < threshold1)
        {
            // Give $_moneyReward1
            message = "You found $" + _moneyReward1 + "!";
            playerInventory.AddMoney(_moneyReward1);
        }
        else if (roll < threshold2)
        {
            // Give $_moneyReward2
            message = "You found $" + _moneyReward2 + "!";
            playerInventory.AddMoney(_moneyReward2);
        }
        else if (roll < threshold3)
        {
            // Give soda
            message = "You found 1 Speedy Soda!";
            playerInventory.TryAddToHotbar(soda);
        }
        else if (roll < threshold4)
        {
            // Give dynamite
            message = "You found 1 stick of dynamite!";
            playerInventory.TryAddToHotbar(dynamite);
        }
        else
        {
            // Nothing happens
            message = "Drats! Nothing in here.";
        }
        GameEventBus.Instance.Emit(new TrashRummagedEvent(gameObject));
        hasBeenSearched = true;
        GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f, true);
    }
}
