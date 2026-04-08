// Contributor: Michael Klein

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CarouselManager : MonoBehaviour
{

    [SerializeField] private PlayerInputUIHandler _playerInputUIHandler;
    [SerializeField] private GameObject[] _howToPlayCarouselPanelPrefabs;
    [SerializeField] private float _panelChangeCooldown = 0.3f;

    [SerializeField] private Carousel _carousel;
    private int _currentPanelIndex;
    private float _nextAllowedPanelChange;
    private bool _shouldClose;

    void Update()
    {
        if (_carousel == null || !_carousel.isActiveAndEnabled) return;

        bool slideLeft = _playerInputUIHandler.Direction == Vector2.left;
        bool slideRight = _playerInputUIHandler.Direction == Vector2.right;

        if (Time.unscaledTime >= _nextAllowedPanelChange && (slideLeft || slideRight))
        {
            if (slideRight)
                _carousel.OnSlideRight();
            else if (slideLeft)
                _carousel.OnSlideLeft();

            if (Time.unscaledTime >= _nextAllowedPanelChange)
                _nextAllowedPanelChange = Time.unscaledTime + _panelChangeCooldown;
        }

        if (_playerInputUIHandler.Close)
        {
            _shouldClose = true;
            _playerInputUIHandler.ConsumeClose();
        }
    }

    void LateUpdate()
    {
        if (_shouldClose)
        {
            Close();
            return;
        }
    }

    public void DisplayHowToPlayCarousel() => Display(_howToPlayCarouselPanelPrefabs);

    private void Display(GameObject[] carouselPanelPrefabs)
    {
        // Ensures that input values are reset before display
        _playerInputUIHandler.Reset();
        _carousel.Build(carouselPanelPrefabs, Close);
        _carousel.gameObject.SetActive(true);
        Time.timeScale = 0f;
        GameContext.Instance?.PlayerInputManager.EnterUIMode();
    }

    public void Close()
    {
        _carousel.gameObject.SetActive(false);
        _currentPanelIndex = 0;
        _shouldClose = false;
        Time.timeScale = 1f;
        GameContext.Instance?.PlayerInputManager.EnterPlayMode();
    }

}