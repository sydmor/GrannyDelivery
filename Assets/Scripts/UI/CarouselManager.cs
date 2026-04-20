// Contributor: Michael Klein
using UnityEngine;

public class CarouselManager : MonoBehaviour
{

    [SerializeField] private PlayerInputUIHandler _playerInputUIHandler;
    [SerializeField] private GameObject[] _howToPlayCarouselPanelPrefabs;
    [SerializeField] private GameObject[] _diaryCarouselPanelPrefabs;
    [SerializeField] private GameObject[] _bullyTutorialPanelPrefabs;
    [SerializeField] private GameObject[] _postTutorialPanelPrefabs;
    [SerializeField] private GameObject[] _firecrackerTutorialPanelPrefabs;
    [SerializeField] private GameObject[] _creditsPanelPrefabs;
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
    public void DisplayIntroDiaryCarousel(CarouselConfig config) => Display(_diaryCarouselPanelPrefabs, config);
    public void DisplayBullyTutorialCarousel(CarouselConfig config) => Display(_bullyTutorialPanelPrefabs, config);
    public void DisplayFirecracker(CarouselConfig config) => Display(_firecrackerTutorialPanelPrefabs, config);
    public void DisplayPostTutorialCarousel() => Display(_postTutorialPanelPrefabs, new(false, false));
    public void DisplayCreditsCarousel() => Display(_creditsPanelPrefabs, new(true, false));
    private void Display(GameObject[] carouselPanelPrefabs, CarouselConfig config = null)
    {
        if (config == null)
        {
            config = new();
        }

        // Ensures that input values are reset before display
        _playerInputUIHandler.Reset();
        _carousel.Build(carouselPanelPrefabs, Close, config);
        _carousel.gameObject.SetActive(true);
        Time.timeScale = config.FreezeTime ? 0f : 1f;
        GameContext.Instance?.PlayerInputManager.EnterUIMode();
    }

    public void Close()
    {
        _carousel.gameObject.SetActive(false);
        _currentPanelIndex = 0;
        _shouldClose = false;
        Time.timeScale = 1f;
        GameContext.Instance?.PlayerInputManager.EnterPlayMode();
        GameEventBus.Instance.Emit(new CarouselClosedEvent(gameObject));
    }

}