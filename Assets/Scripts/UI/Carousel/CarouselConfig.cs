// Contributor: Michael Klein

public class CarouselConfig
{
    public bool DisplayCloseButton { get; private set; } = true;
    public bool FreezeTime { get; private set; } = true;

    public CarouselConfig() { }

    public CarouselConfig(bool displayCloseButton, bool freezeTime)
    {
        DisplayCloseButton = displayCloseButton;
        FreezeTime = freezeTime;
    }
}