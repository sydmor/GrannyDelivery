// Contributor: Michael Klein

using UnityEngine;

public class DiaryLauncher : MonoBehaviour
{
    void Awake()
    {
        GameContext.Instance.CarouselManager.DisplayIntroDiaryCarousel(new(false, false));
    }

}