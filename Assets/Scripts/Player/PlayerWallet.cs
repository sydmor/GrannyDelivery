

using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerWallet : MonoBehaviour
{
    public static PlayerWallet Instance { get; private set; }
    [SerializeField] private int startingMoney = 0;
    [SerializeField] private bool persistWithPlayerPrefs = true;

    private const string SaveKey = "PlayerMoney";
    private int currentMoney;

    public int CurrentMoney => currentMoney;
    public event Action<int> OnMoneyChanged;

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
    }

    public bool CanAfford(int amount) => amount >= 0 && currentMoney >= amount;

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        currentMoney += amount;
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
    }

    public bool SpendMoney(int amount)
    {
        if (!CanAfford(amount)) return false;
        currentMoney -= amount;
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
        return true;
    }

    private void Save()
    {
        if (!persistWithPlayerPrefs) return;
        PlayerPrefs.SetInt(SaveKey, currentMoney);
        PlayerPrefs.Save();
    }
}
