// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
    [SerializeField] private PlayerStamina _playerStamina;
    [SerializeField] private Image _fillImage;

    private Animator _anim;

    private void Awake()
    {
        _anim = _fillImage.GetComponent<Animator>();
    }

    private void Update()
    {
        SizeFillImage();
        UpdateAnimator();
    }

    private void SizeFillImage()
    {
        float currentStaminaNormalized = _playerStamina.CurrentStamina / _playerStamina.MaxStamina;

        Vector3 scale = _fillImage.transform.localScale;
        scale.x = currentStaminaNormalized;
        _fillImage.transform.localScale = scale;
    }

    private void UpdateAnimator()
    {
        float infiniteTimer = _playerStamina.InfiniteStaminaTimer;

        // Infinite stamina active
        bool infiniteActive = infiniteTimer > 0f;

        // Expiring window (last 5 seconds)
        bool infiniteExpiring = infiniteTimer > 0f && infiniteTimer < 5f;

        _anim.SetBool("infinite_active", infiniteActive);
        _anim.SetBool("infinite_expiring", infiniteExpiring);
    }
}