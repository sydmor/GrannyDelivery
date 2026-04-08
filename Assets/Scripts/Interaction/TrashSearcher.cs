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
    public void Search() {
        string message = "You have already searched this trash can.";
        if (hasBeenSearched) {
            // Print warning
            GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f);
            return;
        }
        audioSource.PlayOneShot(trashSound);
        int roll = Random.Range(0, 100);

        if (roll < 25)
        {
            // Give $1
            message = "You found $1!";
            playerInventory.AddMoney(1);
        }
        else if (roll < 40)
        {
            // Give $2
            message = "You found $2!";
            playerInventory.AddMoney(2);
        }
        else if (roll < 50)
        {
            // Give soda
            message = "You found 1 Speedy Soda!";
            playerInventory.TryAddToHotbar(soda);
        }
        else if (roll < 60)
        {
            // Give dynamite
            message = "You found 1 stick of dynamite!";
            playerInventory.TryAddToHotbar(dynamite);
        }
        else {
            // Nothing happens
            message = "Drats! Nothing in here.";
        }
        hasBeenSearched = true;
        GameContext.Instance.ToastService.Display(message, ToastType.INFO, 2.0f);
    }
}
