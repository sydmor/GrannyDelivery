using UnityEngine;

public class GameContext : MonoBehaviour
{
    public static GameContext Instance;
    [SerializeField] public SpriteManager SpriteManager { get; private set; }
    [SerializeField] public DeliveryService DeliveryService { get; private set; }
    [SerializeField] public DeliveryHelper DeliveryHelper { get; private set; }
    [SerializeField] public TimerService TimerService { get; private set; }


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        SpriteManager = GetComponentInChildren<SpriteManager>();
        if (SpriteManager == null)
            Debug.LogError("SpriteManager was not found.  Be sure there is a SpriteManager in scene.");
        DeliveryService = GetComponentInChildren<DeliveryService>();
        if (DeliveryService == null)
            Debug.LogError("DeliveryService was not found.  Be sure there is a DeliveryService in scene.");
        TimerService = GetComponentInChildren<TimerService>();
        if (TimerService == null)
            Debug.LogError("TimerService was not found.  Be sure there is a TimerService in scene.");

        DeliveryHelper = new DeliveryHelper(SpriteManager);
    }

        public DeliveryDetails[] GetCurrentDeliveryOptions()
    {
        DeliveryDetails option1 = new();
        DeliveryDetails option2 = new();
        DeliveryDetails option3 = new();

        option1.time = "4:30";
        option1.rewards = 100;
        option1.difficulty = Difficulty.EASY;
        option1.deliverableName = "Fruit Basket";
        option1.icon = SpriteManager.GetSprite("Basket");
        option1.restriction = "None";
        option1.destination = new Vector3(-90.8f, 0, -67.9f);

        option2.time = "2:30";
        option2.rewards = 300;
        option2.difficulty = Difficulty.HARD;
        option2.deliverableName = "Heavy Crate";
        option2.icon = SpriteManager.GetSprite("Box");
        option2.restriction = "Move Slower While Carrying";
        option2.destination = new Vector3(-127.2f, 0, 88.8f);

        option3.time = "3:50";
        option3.rewards = 200;
        option3.difficulty = Difficulty.MED;
        option3.deliverableName = "Fragile Bottle";
        option3.icon = SpriteManager.GetSprite("Bottle");
        option3.restriction = "Damage If Dropped";
        option3.destination = new Vector3(49, 0, 31.7f);


        return new[] { option1, option2, option3 };
    }
}
