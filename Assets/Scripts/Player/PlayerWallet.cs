//Contributor: Xi Xia
// Contributor: Sydney Morisoli
// Contributor: Dev Patel
// Contributor: Michael Klein

using System;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[Serializable]
public class HotbarSlot
{
    public ShopItem item;
    public int quantity;

    public bool IsEmpty => item == null || quantity <= 0;
}

public class PlayerWallet : MonoBehaviour
{
    public static PlayerWallet Instance { get; private set; }

    [Header("Wallet")]
    [SerializeField] private int startingMoney = 50;
    [SerializeField] private bool persistWithPlayerPrefs = true;

    [Header("Inventory")]
    [SerializeField] private int inventoryCap = 10;
    [SerializeField] private int hotbarSize = 3;

    [Header("References")]
    [SerializeField] private PlayerMovementRootMotion playerMovement;

    private const string SaveKey = "PlayerMoney";

    private int currentMoney;
    private int selectedHotbarIndex;
    private Dictionary<ShopItem, int> purchaseCounts = new Dictionary<ShopItem, int>();

    public int CurrentMoney => currentMoney;
    public int InventoryCap => inventoryCap;
    public int SelectedHotbarIndex => selectedHotbarIndex;
    public List<ShopItem> inventory = new List<ShopItem>();
    public List<HotbarSlot> HotbarSlots { get; } = new List<HotbarSlot>();

    public event Action<int> OnMoneyChanged;
    public event Action OnInventoryChanged;
    public event Action<int> OnHotbarSelectionChanged;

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

        if (playerMovement == null)
        {
            playerMovement = GetComponent<PlayerMovementRootMotion>();
        }

        EnsureHotbarSlots();
        EnsureHotbarHud();
        OnMoneyChanged?.Invoke(currentMoney);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        HandleHotbarSelectionInput();
    }

    public bool CanAfford(int amount) => amount >= 0 && currentMoney >= amount;

    public bool HasInventorySpace(ShopItem item) => CanStorePurchasedItem(item);

    public bool HasReachedBuyLimit(ShopItem item)
    {
        if (item.buyLimit <= 0) return false;
        int count = purchaseCounts.TryGetValue(item, out int c) ? c : 0;
        return count >= item.buyLimit;
    }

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

        currentMoney -= amount;
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
        return true;
    }

    public bool TryPurchaseItem(ShopItem item)
    {
        if (item == null || !CanAfford(item.price))
        {
            return false;
        }

        if (!CanStorePurchasedItem(item))
        {
            return false;
        }

        if (!SpendMoney(item.price))
        {
            return false;
        }

        if (!StorePurchasedItem(item))
        {
            AddMoney(item.price);
            return false;
        }

        if (item.buyLimit > 0)
        {
            purchaseCounts[item] = (purchaseCounts.TryGetValue(item, out int c) ? c : 0) + 1;
        }
        GameEventBus.Instance.Emit(new ItemPurchasedEvent(gameObject, item));
        return true;
    }

    public void LoseMoney(int amount)
    {
        currentMoney -= amount;
        if (currentMoney < 0) currentMoney = 0;
        Save();
        OnMoneyChanged?.Invoke(currentMoney);
    }

    public void addToInventory(ShopItem item)
    {
        TryPurchaseItem(item);
    }

    public bool UseSelectedHotbarItem()
    {
        EnsureHotbarSlots();

        if (selectedHotbarIndex < 0 || selectedHotbarIndex >= HotbarSlots.Count)
        {
            return false;
        }

        HotbarSlot slot = HotbarSlots[selectedHotbarIndex];
        if (slot.IsEmpty)
        {
            return false;
        }

        ShopItem item = slot.item;

        if (playerMovement != null)
        {
            playerMovement.PlayItemUseAnimation(item.useAnimationTrigger);
        }

        if (!ApplyItemEffect(item))
        {
            return false;
        }

        slot.quantity--;
        RemoveStoredInventoryEntry(item);

        if (slot.quantity <= 0)
        {
            slot.item = null;
            slot.quantity = 0;
        }

        NotifyInventoryChanged();
        GameEventBus.Instance.Emit(new ItemUsedEvent(gameObject, item));
        return true;
    }

    public void SelectHotbarIndex(int index)
    {
        EnsureHotbarSlots();

        if (index < 0 || index >= HotbarSlots.Count)
        {
            return;
        }

        if (selectedHotbarIndex == index)
        {
            return;
        }

        selectedHotbarIndex = index;
        OnHotbarSelectionChanged?.Invoke(selectedHotbarIndex);
    }

    public bool OnHotbarSlotClicked(int index)
    {
        EnsureHotbarSlots();

        if (index < 0 || index >= HotbarSlots.Count)
        {
            return false;
        }

        if (selectedHotbarIndex != index)
        {
            SelectHotbarIndex(index);
            return false;
        }

        return UseSelectedHotbarItem();
    }

    private void EnsureHotbarSlots()
    {
        int clampedHotbarSize = Mathf.Clamp(hotbarSize, 1, 9);

        while (HotbarSlots.Count < clampedHotbarSize)
        {
            HotbarSlots.Add(new HotbarSlot());
        }

        while (HotbarSlots.Count > clampedHotbarSize)
        {
            HotbarSlots.RemoveAt(HotbarSlots.Count - 1);
        }

        selectedHotbarIndex = Mathf.Clamp(selectedHotbarIndex, 0, HotbarSlots.Count - 1);
    }

    private void EnsureHotbarHud()
    {
        if (GetComponent<InventoryHotbarHUD>() == null)
        {
            gameObject.AddComponent<InventoryHotbarHUD>();
        }
    }

    private bool CanStorePurchasedItem(ShopItem item)
    {
        if (item.isDog)
        {
            return true;
        }

        if (item.addToHotbar)
        {
            return FindSlotForItem(item) >= 0;
        }

        if (item.effectType != ShopItemEffectType.None)
        {
            return true;
        }

        return inventory.Count < inventoryCap;
    }

    private bool StorePurchasedItem(ShopItem item)
    {
        if (item.isDog)
        {
            DialogManager dialogManager = GameContext.Instance.DialogManager;
            string title = "You Win!";
            string message = "Congrats! All your hard work has earned you a new best friend! \n\nThanks for playing!"
            + "Feel free to keep playing and maybe even get your new dog a friend!";
            UIButton button = new("Yay!", null);

            dialogManager.DisplayNotificationDialog(title, message, button);
            return true;
        }

        if (item.addToHotbar)
        {
            return TryAddToHotbar(item);
        }

        if (item.effectType != ShopItemEffectType.None)
        {
            ApplyItemEffect(item);
            NotifyInventoryChanged();
            return true;
        }

        if (inventory.Count >= inventoryCap)
        {
            return false;
        }

        inventory.Add(item);
        NotifyInventoryChanged();
        return true;
    }

    public bool TryAddToHotbar(ShopItem item)
    {
        int slotIndex = FindSlotForItem(item);
        if (slotIndex < 0)
        {
            return false;
        }

        HotbarSlot slot = HotbarSlots[slotIndex];

        if (slot.IsEmpty)
        {
            slot.item = item;
            slot.quantity = 1;
        }
        else
        {
            slot.quantity++;
        }

        inventory.Add(item);

        if (slot.quantity == 1)
        {
            SelectHotbarIndex(slotIndex);
        }

        NotifyInventoryChanged();
        return true;
    }

    private int FindSlotForItem(ShopItem item)
    {
        EnsureHotbarSlots();

        if (item.stackable)
        {
            for (int i = 0; i < HotbarSlots.Count; i++)
            {
                HotbarSlot slot = HotbarSlots[i];
                if (!slot.IsEmpty && slot.item == item && slot.quantity < Mathf.Max(1, item.maxStack))
                {
                    return i;
                }
            }
        }

        for (int i = 0; i < HotbarSlots.Count; i++)
        {
            if (HotbarSlots[i].IsEmpty)
            {
                return i;
            }
        }

        return -1;
    }

    private bool ApplyItemEffect(ShopItem item)
    {
        if (item == null)
        {
            return false;
        }

        switch (item.effectType)
        {
            case ShopItemEffectType.TemporarySpeedBoost:
                if (playerMovement == null)
                {
                    Debug.LogWarning("Tried to use a speed boost item, but PlayerMovementRootMotion was not found.");
                    return false;
                }

                // playerMovement.ActivateSpeedBoost(item.effectMagnitude, item.effectDurationSeconds);
                PlayerStamina playerStamina = playerMovement.GetComponent<PlayerStamina>();
                playerStamina.ActivateInfiniteStamina(item.effectDurationSeconds);
                Debug.Log($"Activating {item.effectDurationSeconds} second speed boost");
                return true;
            case ShopItemEffectType.PermanentSpeedBoost:
                if (playerMovement == null)
                {
                    Debug.LogWarning("Tried to use a permanent speed item, but PlayerMovementRootMotion was not found.");
                    return false;
                }

                playerMovement.SetSpeed(item.effectMagnitude);
                Debug.Log($"Activating permanent {item.effectMagnitude}x speed boost");
                return true;
            case ShopItemEffectType.ExpandInventory:
                inventoryCap += Mathf.Max(0, item.inventoryCapacityBonus);
                Debug.Log($"Increasing inventory by {item.inventoryCapacityBonus}");
                return true;
            case ShopItemEffectType.ExpandHotbar:
                hotbarSize += Mathf.Max(0, item.hotbarCapacityBonus);
                EnsureHotbarSlots();
                Debug.Log($"Expanding hotbar by {item.hotbarCapacityBonus}");
                return true;
            case ShopItemEffectType.DeployPrefab:
                return TryDeployPrefab(item);
            default:
                return true;
        }
    }

    private bool TryDeployPrefab(ShopItem item)
    {
        if (item.item == null)
        {
            Debug.LogWarning($"Tried to deploy {item.itemName}, but no prefab is assigned.");
            return false;
        }

        Transform deployOrigin = playerMovement != null ? playerMovement.transform : transform;

        Vector3 forward = Vector3.ProjectOnPlane(deployOrigin.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < 0.001f)
        {
            forward = Vector3.forward;
        }

        Vector3 spawnPosition = deployOrigin.position
            + forward * item.deployForwardDistance
            + Vector3.up * item.deployUpwardOffset;

        GameObject deployedObject = Instantiate(item.item, spawnPosition, Quaternion.identity);

        if (deployedObject.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
        {
            Vector3 impulse = forward * item.deployForwardImpulse + Vector3.up * item.deployUpwardImpulse;
            rigidbody.AddForce(impulse, ForceMode.Impulse);
        }

        return true;
    }

    private void RemoveStoredInventoryEntry(ShopItem item)
    {
        int itemIndex = inventory.FindIndex(storedItem => storedItem == item);
        if (itemIndex >= 0)
        {
            inventory.RemoveAt(itemIndex);
        }
    }

    private void HandleHotbarSelectionInput()
    {
        for (int i = 0; i < HotbarSlots.Count; i++)
        {
            if (WasHotbarKeyPressed(i))
            {
                SelectHotbarIndex(i);
                return;
            }
        }
    }

    private bool WasHotbarKeyPressed(int hotbarIndex)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null)
        {
            return false;
        }

        switch (hotbarIndex)
        {
            case 0: return Keyboard.current.digit1Key.wasPressedThisFrame;
            case 1: return Keyboard.current.digit2Key.wasPressedThisFrame;
            case 2: return Keyboard.current.digit3Key.wasPressedThisFrame;
            case 3: return Keyboard.current.digit4Key.wasPressedThisFrame;
            case 4: return Keyboard.current.digit5Key.wasPressedThisFrame;
            case 5: return Keyboard.current.digit6Key.wasPressedThisFrame;
            case 6: return Keyboard.current.digit7Key.wasPressedThisFrame;
            case 7: return Keyboard.current.digit8Key.wasPressedThisFrame;
            case 8: return Keyboard.current.digit9Key.wasPressedThisFrame;
            default: return false;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + hotbarIndex));
#else
        return false;
#endif
    }

    private void NotifyInventoryChanged()
    {
        OnInventoryChanged?.Invoke();
    }

    private void Save()
    {
        if (!persistWithPlayerPrefs) return;

        PlayerPrefs.SetInt(SaveKey, currentMoney);
        PlayerPrefs.Save();
    }
}
