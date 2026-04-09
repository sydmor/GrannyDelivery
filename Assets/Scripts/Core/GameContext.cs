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
    public GameEventBus GameEventBus { get; private set; }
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
            Debug.LogError("PlayerWallet was not found.  Be sure there is a PlayerWallet in GameContext.");

        SpriteManager = GetComponentInChildren<SpriteManager>();
        if (SpriteManager == null)
            Debug.LogError("PlayerWallet was not found.  Be sure there is a PlayerWallet in GameContext.");

        RatingService = GetComponentInChildren<RatingService>();
        if (RatingService == null)
            Debug.LogError("RatingService was not found.  Be sure there is a RatingService in GameContext.");

        TimerService = GetComponentInChildren<TimerService>();
        if (TimerService == null)
            Debug.LogError("TimerService was not found.  Be sure there is a TimerService in GameContext.");

        StopwatchService = GetComponentInChildren<StopwatchService>();
        if (StopwatchService == null)
            Debug.LogError("StopwatchService was not found.  Be sure there is a StopwatchService in GameContext.");

        PlayerInputManager = GetComponentInChildren<PlayerInputManager>();
        if (PlayerInputManager == null)
            Debug.LogError("PlayerInputManager was not found.  Be sure there is a PlayerInputManager in GameContext.");

        DeliveryService = GetComponentInChildren<DeliveryService>();
        if (DeliveryService == null)
            Debug.LogError("DeliveryService was not found.  Be sure there is a DeliveryService in GameContext.");

        DialogManager = GetComponentInChildren<DialogManager>();
        if (DialogManager == null)
            Debug.LogError("DeliveryService was not found.  Be sure there is a DeliveryService in GameContext.");

        ToastService = GetComponentInChildren<ToastService>();
        if (ToastService == null)
            Debug.LogError("ToastService was not found.  Be sure there is a ToastService in GameContext.");

        CarouselManager = GetComponentInChildren<CarouselManager>();
        if (CarouselManager == null)
            Debug.LogError("CarouselManager was not found.  Be sure there is a CarouselManager in GameContext.");

        GameEventBus = GetComponentInChildren<GameEventBus>();
        if (CarouselManager == null)
            Debug.LogError("GameEventBus was not found.  Be sure there is a GameEventBus in GameContext.");

        ParticleService = GetComponentInChildren<ParticleService>();
        if (ParticleService == null)
            Debug.LogError("ParticleService was not found.  Be sure there is a ParticleService in GameContext.");
            
        DeliveryHelper = new DeliveryHelper(SpriteManager);
    }
}
