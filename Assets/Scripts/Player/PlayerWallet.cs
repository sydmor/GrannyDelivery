

using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    public static PlayerWallet Instance { get; private set; }
    [SerializeField] private int startingMoney = 50;
    [SerializeField] private bool persistWithPlayerPrefs = true;

    private const string SaveKey = "PlayerMoney";
    private int currentMoney;

    public int CurrentMoney => currentMoney;
    public event Action<int> OnMoneyChanged;

    // Inventory of items purchased
    public List<ShopItem> inventory = new List<ShopItem>();
    private int inventoryCap = 10;

    // Here so we can boost speed
    [SerializeField] private PlayerMovementRootMotion playerMovement;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        currentMoney = persistWithPlayerPrefs
            ? PlayerPrefs.GetInt(SaveKey, startingMoney)
            : startingMoney;

        OnMoneyChanged?.Invoke(currentMoney);

        // set player
    }

    public bool CanAfford(int amount) => amount >= 0 && currentMoney >= amount;

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        currentMoney += amount;
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
    }

    public void SetMoney(int amount)
    {
        currentMoney = Mathf.Max(0, amount);
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
    }

    public bool SpendMoney(int amount)
    {
        if (!CanAfford(amount)) return false;

        // See if the user has space in their bag for a new item
        if (inventory.Count == inventoryCap) return false;
        currentMoney -= amount;
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
        return true;
    }

    //When caught by Bully, Player will lose money
    public void LoseMoney(int amount)
    {
        currentMoney -= amount;
        if(currentMoney < 0) currentMoney = 0;
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
    }

    public void addToInventory(ShopItem item) { 
        if (inventory.Count == inventoryCap) return;
        inventory.Add(item);

        // Check for win condition
        if (item.isDog) {
            // TODO: Add credit roll here/end game
            Debug.Log("You win!");
        }

        // Check to see if item increases inventory size
        // Switch statement to check for powerups
        switch (item.itemName) {
            case "Biggie Bag":
                inventoryCap += 10;
                Debug.Log("Increasing inventory by 10");
                break;
            case "Speedy Soda":
                playerMovement.ActivateSpeedBoost(1.5f, 30f);
                Debug.Log("Activating 30 second speed boost");
                break;
            case "Super Shoes":
                playerMovement.SetSpeed(1.5f);
                Debug.Log("Activating permamnet 1.5 speed boost");
                break;
        }
    }

    private void Save()
    {
        if (!persistWithPlayerPrefs) return;
        PlayerPrefs.SetInt(SaveKey, currentMoney);
        PlayerPrefs.Save();
    }
}
