// Contributor: Michael Klein

using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float regenRate = 40f;
    [SerializeField] private float sprintDrainRate = 10f;
    [SerializeField] private float rollCost = 20f;

    [Header("Behavior")]
    [SerializeField] private float regenDelay = 1f;

    private float currentStamina;
    private float infiniteStaminaTimer = 0f;
    private float timeSinceLastConsumption = 0f;

    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;
    public bool HasInfiniteStamina => infiniteStaminaTimer > 0f;
    public float InfiniteStaminaTimer => infiniteStaminaTimer;

    private void Awake()
    {
        currentStamina = maxStamina;
        timeSinceLastConsumption = regenDelay;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (infiniteStaminaTimer > 0f)
        {
            infiniteStaminaTimer -= dt;
            currentStamina = maxStamina;
            return;
        }

        timeSinceLastConsumption += dt;

        if (timeSinceLastConsumption >= regenDelay)
        {
            Regenerate(dt);
        }
    }

    public bool CanSprint()
    {
        return HasInfiniteStamina || currentStamina > 0f;
    }

    public void DrainSprint(float deltaTime)
    {
        if (HasInfiniteStamina) return;

        currentStamina -= sprintDrainRate * deltaTime;
        Clamp();
        timeSinceLastConsumption = 0f;
    }

    public bool CanRoll()
    {
        return HasInfiniteStamina || currentStamina >= rollCost;
    }

    public void ConsumeRoll()
    {
        if (HasInfiniteStamina) return;

        currentStamina -= rollCost;
        Clamp();
        timeSinceLastConsumption = 0f;
    }

    private void Regenerate(float deltaTime)
    {
        if (currentStamina >= maxStamina) return;

        currentStamina += regenRate * deltaTime;
        Clamp();
    }

    public void ActivateInfiniteStamina(float duration)
    {
        infiniteStaminaTimer = duration;
        currentStamina = maxStamina;
    }

    private void Clamp()
    {
        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
    }
}