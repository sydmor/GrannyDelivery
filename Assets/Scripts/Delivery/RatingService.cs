// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.SceneManagement;

public class RatingService : MonoBehaviour
{
    public static RatingService Instance;
    [SerializeField] private int _initialRating = 3;
    private int _rating;
    private const int _minRating = 0;
    private const int _maxRating = 5;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("An instance of RatingService has already been created");
        }
        Instance = this;
        _rating = _initialRating;
    }

    public void IncreaseRating(int amount)
    {
        _rating = Mathf.Clamp(_rating + amount, _minRating, _maxRating);
    }

    public void DecreaseRating(int amount)
    {
        _rating = Mathf.Clamp(_rating - amount, _minRating, _maxRating);
        if (_rating == _minRating + 1)
        {
            string message = "Heads up! Hit 0 rating and your reputation is gone for good!";
            GameContext.Instance.ToastService.Display(message, ToastType.WARN, 5f);
        }
        if (_rating <= _minRating)
        {
            string title = "You Lose!";
            string message = "Your rating dropped too low and now no one trusts you to deliver their packages!  Start over and try to avoid cancelling or failing too many deliveries.";
            UIButton button = new("Restart", () => SceneController.Instance.ChangeScene("WorldMap"));

            GameContext.Instance.DialogManager.DisplayNotificationDialog(title, message, button);
        }
    }

    public int GetRating()
    {
        return _rating;
    }
}