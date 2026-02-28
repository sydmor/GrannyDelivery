using UnityEngine;

public class GameContext : MonoBehaviour
{

    public SpriteManager SpriteManager { get; private set; }

    void Awake()
    {
        SpriteManager = FindFirstObjectByType<SpriteManager>();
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

        option2.time = "2:30";
        option2.rewards = 300;
        option2.difficulty = Difficulty.HARD;
        option2.deliverableName = "Heavy Crate";
        option2.icon = SpriteManager.GetSprite("Box");
        option2.restriction = "Move Slower While Carrying";

        option3.time = "3:50";
        option3.rewards = 200;
        option3.difficulty = Difficulty.MED;
        option3.deliverableName = "Fragile Bottle";
        option3.icon = SpriteManager.GetSprite("Bottle");
        option3.restriction = "Damage If Dropped";


        return new[] { option1, option2, option3 };
    }
}
