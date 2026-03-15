// Contributor: Michael Klein

using System.Linq;
using UnityEngine;

public class CarouselManager : MonoBehaviour
{

    [SerializeField] private PlayerInputUIHandler _playerInputUIHandler;
    [SerializeField] private Carousel _howToPlayCarousel;
    [SerializeField] private float _panelChangeCooldown = 0.3f;

    private Carousel _carousel;
    private int _currentPanelIndex;
    private float _nextAllowedPanelChange;
    private bool _shouldClose;

    void Update()
    {
        if (_carousel == null) return;

        bool slideLeft = _playerInputUIHandler.Direction == Vector2.left;
        bool slideRight = _playerInputUIHandler.Direction == Vector2.right;

        if (Time.unscaledTime >= _nextAllowedPanelChange && (slideLeft || slideRight))
        {
            if (slideRight)
                _currentPanelIndex = Mathf.Clamp(_currentPanelIndex + 1, 0, _carousel.Panels.Count() - 1);
            else if (slideLeft)
                _currentPanelIndex = Mathf.Clamp(_currentPanelIndex - 1, 0, _carousel.Panels.Count() - 1);

            if (Time.unscaledTime >= _nextAllowedPanelChange)
                _nextAllowedPanelChange = Time.unscaledTime + _panelChangeCooldown;
        }

        if (_playerInputUIHandler.Submit)
        {
            if (_currentPanelIndex == _carousel.Panels.Count() - 1)
                _shouldClose = true;
            else
                _currentPanelIndex += 1;
            _playerInputUIHandler.ConsumeSubmit();
        }

        if (_playerInputUIHandler.Close)
        {
            _shouldClose = true;
            _playerInputUIHandler.ConsumeClose();
        }
    }

    void LateUpdate()
    {
        if (_carousel == null) return;

        if (_shouldClose)
        {
            Close();
            return;
        }

        UpdatePanels();
    }

    public void DisplayHowToPlayCarousel() => Display(_howToPlayCarousel);

    private void Display(Carousel carousel)
    {
        // Ensures that input values are reset before display
        _playerInputUIHandler.Reset();

        _carousel = carousel;
        _currentPanelIndex = 0;
        _carousel.gameObject.SetActive(true);
        UpdatePanels();
        GameContext.Instance?.PlayerInputManager.EnterUIMode();
    }

    public void Close()
    {
        if (_carousel)
            _carousel.gameObject.SetActive(false);
        _carousel = null;
        _currentPanelIndex = 0;
        _shouldClose = false;
        GameContext.Instance?.PlayerInputManager.EnterPlayMode();
    }

    private void UpdatePanels()
    {
        GameObject[] panels = _carousel.Panels;
        for (int i = 0; i < panels.Count(); i++)
        {
            panels[i].SetActive(i == _currentPanelIndex);
        }
    }

}