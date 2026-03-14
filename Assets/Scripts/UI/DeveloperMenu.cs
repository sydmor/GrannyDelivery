// Contributor: Dev Patel

using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.EventSystems;
#endif
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DeveloperMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private TMP_InputField moneyInputField;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI speedText;

    [Header("Behavior")]
    [SerializeField] private bool pauseGameWhenOpen = false;

    private PlayerWallet wallet;
    private PlayerMovementRootMotion playerMovement;
    private bool isOpen;

    private void Awake()
    {
        wallet = PlayerWallet.Instance != null ? PlayerWallet.Instance : FindFirstObjectByType<PlayerWallet>();
        playerMovement = FindFirstObjectByType<PlayerMovementRootMotion>();

        if (menuRoot != null)
        {
            menuRoot.SetActive(false);
        }
    }

    private void Update()
    {
        if (WasTogglePressed())
        {
            ToggleMenu();
        }

        if (isOpen)
        {
            RefreshSpeedDisplay();
        }
    }

    public void ToggleMenu()
    {
        isOpen = !isOpen;

        if (menuRoot != null)
        {
            menuRoot.SetActive(isOpen);
        }

        if (pauseGameWhenOpen)
        {
            Time.timeScale = isOpen ? 0f : 1f;
        }

        if (isOpen)
        {
            PrepopulateMoneyInput();
            ClearMoneyFieldFocus();
            RefreshSpeedDisplay();
            SetStatus(string.Empty);
        }
    }

    public void ApplyMoneyValue()
    {
        if (wallet == null)
        {
            wallet = PlayerWallet.Instance != null ? PlayerWallet.Instance : FindFirstObjectByType<PlayerWallet>();
        }

        if (wallet == null)
        {
            SetStatus("Wallet not found in scene.");
            return;
        }

        if (moneyInputField == null)
        {
            SetStatus("Money input field is not assigned.");
            return;
        }

        string rawValue = moneyInputField.text.Trim();
        if (!int.TryParse(rawValue, out int parsedMoney))
        {
            SetStatus("Enter a valid whole number.");
            return;
        }

        wallet.SetMoney(parsedMoney);
        SetStatus($"Money set to ${wallet.CurrentMoney}");
    }

    public void ResetPowerupEffects()
    {
        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovementRootMotion>();
        }

        if (playerMovement == null)
        {
            SetStatus("Player movement was not found.");
            RefreshSpeedDisplay();
            return;
        }

        playerMovement.ResetPowerupEffects();
        RefreshSpeedDisplay();
        SetStatus("Cleared active powerup effects and reset player speed.");
    }

    public void IncreaseSpeed()
    {
        AdjustSpeedBy(0.5f);
    }

    public void DecreaseSpeed()
    {
        AdjustSpeedBy(-0.5f);
    }

    private void PrepopulateMoneyInput()
    {
        if (wallet != null && moneyInputField != null)
        {
            moneyInputField.text = wallet.CurrentMoney.ToString();
        }
    }

    private void ClearMoneyFieldFocus()
    {
        if (moneyInputField != null)
        {
            moneyInputField.DeactivateInputField();
            moneyInputField.ReleaseSelection();
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void AdjustSpeedBy(float delta)
    {
        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovementRootMotion>();
        }

        if (playerMovement == null)
        {
            SetStatus("Player movement was not found.");
            RefreshSpeedDisplay();
            return;
        }

        playerMovement.AdjustBaseSpeedBy(delta);
        RefreshSpeedDisplay();
        SetStatus($"Adjusted player speed by {delta:+0.0;-0.0}. Current speed: {playerMovement.CurrentSpeed:0.00}");
    }

    private void RefreshSpeedDisplay()
    {
        if (speedText == null)
        {
            return;
        }

        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovementRootMotion>();
        }

        if (playerMovement == null)
        {
            speedText.text = "Speed: N/A";
            return;
        }

        speedText.text = $"Speed: {playerMovement.CurrentSpeed:0.00}";
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }

    private bool WasTogglePressed()
    {
        #if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame;
        #elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.P);
        #else
        return false;
        #endif
    }
}
