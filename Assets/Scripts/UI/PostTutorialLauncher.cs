using UnityEngine;

public class PostTutorialLauncher : MonoBehaviour
{
    void Awake()
    {
        GameContext.Instance.CarouselManager.DisplayPostTutorialCarousel();
    }
}