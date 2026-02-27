using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DeveloperMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private TMP_InputField moneyInputField;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Behavior")]
    [SerializeField] private bool pauseGameWhenOpen = false;

    private PlayerWallet wallet;
    private bool isOpen;

    private void Awake()
    {
        wallet = PlayerWallet.Instance != null ? PlayerWallet.Instance : FindFirstObjectByType<PlayerWallet>();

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

    private void PrepopulateMoneyInput()
    {
        if (wallet != null && moneyInputField != null)
        {
            moneyInputField.text = wallet.CurrentMoney.ToString();
        }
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
