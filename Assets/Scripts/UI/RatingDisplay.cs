// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.UI;

public class RatingDisplay : MonoBehaviour
{

    [SerializeField] private Image _star1;
    [SerializeField] private Image _star2;
    [SerializeField] private Image _star3;
    [SerializeField] private Image _star4;
    [SerializeField] private Image _star5;

    private Sprite _filledStarSprite;
    private Sprite _unfilledStarSprite;

    private int _currentDisplayedRating;

    void Start()
    {
        SpriteManager spriteManager = GameContext.Instance.SpriteManager;
        _filledStarSprite = spriteManager.GetSprite("filled_star");
        _unfilledStarSprite = spriteManager.GetSprite("unfilled_star");
    }

    void LateUpdate()
    {
        int rating = GameContext.Instance.RatingService.GetRating();
        if (rating != _currentDisplayedRating)
        {
            _star1.sprite = rating >= 1 ? _filledStarSprite : _unfilledStarSprite;
            _star2.sprite = rating >= 2 ? _filledStarSprite : _unfilledStarSprite;
            _star3.sprite = rating >= 3 ? _filledStarSprite : _unfilledStarSprite;
            _star4.sprite = rating >= 4 ? _filledStarSprite : _unfilledStarSprite;
            _star5.sprite = rating >= 5 ? _filledStarSprite : _unfilledStarSprite;
            _currentDisplayedRating = rating;
        }
    }
}
