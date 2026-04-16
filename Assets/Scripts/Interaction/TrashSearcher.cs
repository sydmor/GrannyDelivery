// Contributor: Sydney Morisoli
// Contributor: Xi Xia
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

    [Header("Pity System")]
    [SerializeField] private int pityBonusPerMiss = 5;
    private static int totalMiss = 0;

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

    //add pity system to boost unlucky player loot chance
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

        int bonus = totalMiss * pityBonusPerMiss;

        int threshold1 = _moneyReward1Chance + bonus;
        int threshold2 = threshold1 + _moneyReward2Chance + bonus;
        int threshold3 = threshold2 + _speedySodaChance + bonus;
        int threshold4 = threshold3 + _dynamiteChance + bonus;

        if (roll < threshold1)
        {
            // Give $_moneyReward1
            message = "You found $" + _moneyReward1 + "!";
            playerInventory.AddMoney(_moneyReward1);
            totalMiss = 0;
        }
        else if (roll < threshold2)
        {
            // Give $_moneyReward2
            message = "You found $" + _moneyReward2 + "!";
            playerInventory.AddMoney(_moneyReward2);
            totalMiss = 0;
        }
        else if (roll < threshold3)
        {
            // Give soda
            message = "You found 1 Speedy Soda!";
            playerInventory.TryAddToHotbar(soda);
            totalMiss = 0;
        }
        else if (roll < threshold4)
        {
            // Give dynamite
            message = "You found 1 stick of dynamite!";
            playerInventory.TryAddToHotbar(dynamite);
            totalMiss = 0;
        }
        else
        {
            // Nothing happens
            message = "Drats! Nothing in here.";
            totalMiss++; //increase bonus if player rolled nothing
        }
        GameEventBus.Instance.Emit(new TrashRummagedEvent(gameObject));
        hasBeenSearched = true;
        GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f, true);
    }
}
