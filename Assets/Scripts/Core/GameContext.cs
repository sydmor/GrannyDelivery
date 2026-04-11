// Contributor: Michael Klein

using UnityEngine;

public class GameContext : MonoBehaviour
{
    public static GameContext Instance;

    public PlayerWallet PlayerWallet { get; private set; }
    public SpriteManager SpriteManager { get; private set; }
    public RatingService RatingService { get; private set; }
    public StopwatchService StopwatchService { get; private set; }
    public TimerService TimerService { get; private set; }
    public PlayerInputManager PlayerInputManager { get; private set; }
    public DeliveryService DeliveryService { get; private set; }
    public DeliveryHelper DeliveryHelper { get; private set; }
    public DialogManager DialogManager { get; private set; }
    public ToastService ToastService { get; private set; }
    public CarouselManager CarouselManager { get; private set; }
    public ParticleService ParticleService { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        PlayerWallet = GetComponentInChildren<PlayerWallet>();
        if (PlayerWallet == null)
            Debug.LogWarning("PlayerWallet was not found.  Be sure there is a PlayerWallet in GameContext.");

        SpriteManager = GetComponentInChildren<SpriteManager>();
        if (SpriteManager == null)
            Debug.LogWarning("PlayerWallet was not found.  Be sure there is a PlayerWallet in GameContext.");

        RatingService = GetComponentInChildren<RatingService>();
        if (RatingService == null)
            Debug.LogWarning("RatingService was not found.  Be sure there is a RatingService in GameContext.");

        TimerService = GetComponentInChildren<TimerService>();
        if (TimerService == null)
            Debug.LogWarning("TimerService was not found.  Be sure there is a TimerService in GameContext.");

        StopwatchService = GetComponentInChildren<StopwatchService>();
        if (StopwatchService == null)
            Debug.LogWarning("StopwatchService was not found.  Be sure there is a StopwatchService in GameContext.");

        PlayerInputManager = GetComponentInChildren<PlayerInputManager>();
        if (PlayerInputManager == null)
            Debug.LogWarning("PlayerInputManager was not found.  Be sure there is a PlayerInputManager in GameContext.");

        DeliveryService = GetComponentInChildren<DeliveryService>();
        if (DeliveryService == null)
            Debug.LogWarning("DeliveryService was not found.  Be sure there is a DeliveryService in GameContext.");

        DialogManager = GetComponentInChildren<DialogManager>();
        if (DialogManager == null)
            Debug.LogWarning("DeliveryService was not found.  Be sure there is a DeliveryService in GameContext.");

        ToastService = GetComponentInChildren<ToastService>();
        if (ToastService == null)
            Debug.LogWarning("ToastService was not found.  Be sure there is a ToastService in GameContext.");

        CarouselManager = GetComponentInChildren<CarouselManager>();
        if (CarouselManager == null)
            Debug.LogWarning("CarouselManager was not found.  Be sure there is a CarouselManager in GameContext.");

        ParticleService = GetComponentInChildren<ParticleService>();
        if (ParticleService == null)
            Debug.LogWarning("ParticleService was not found.  Be sure there is a ParticleService in GameContext.");

        DeliveryHelper = new DeliveryHelper(SpriteManager);
    }
}
