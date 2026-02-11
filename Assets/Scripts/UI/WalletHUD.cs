using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class WalletHUD : MonoBehaviour
{
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private string prefix = "$";

    private TextMeshProUGUI walletText;

    private void Awake()
    {
        walletText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        TryBindWallet();
        RefreshText();
    }

    private void Start()
    {
        if (wallet == null)
        {
            TryBindWallet();
            RefreshText();
        }
    }

    private void OnDisable()
    {
        UnbindWallet();
    }

    private void TryBindWallet()
    {
        if (wallet == null)
        {
            wallet = PlayerWallet.Instance;
        }

        if (wallet == null)
        {
            wallet = FindFirstObjectByType<PlayerWallet>();
        }

        if (wallet != null)
        {
            wallet.OnMoneyChanged -= HandleMoneyChanged;
            wallet.OnMoneyChanged += HandleMoneyChanged;
        }
    }

    private void UnbindWallet()
    {
        if (wallet != null)
        {
            wallet.OnMoneyChanged -= HandleMoneyChanged;
        }
    }

    private void HandleMoneyChanged(int currentMoney)
    {
        walletText.text = $"{prefix}{currentMoney}";
    }

    private void RefreshText()
    {
        if (wallet != null)
        {
            walletText.text = $"{prefix}{wallet.CurrentMoney}";
        }
        else
        {
            walletText.text = $"{prefix}0";
        }
    }
}
