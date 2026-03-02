using UnityEngine;

public class RatingService : MonoBehaviour
{
    public static RatingService Instance;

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
    }

    public void IncreaseRating(int amount)
    {
        _rating = Mathf.Clamp(_rating + amount, _minRating, _maxRating);
    }

    public void DecreaseRating(int amount)
    {
        _rating = Mathf.Clamp(_rating - amount, _minRating, _maxRating);
        if (_rating == _minRating)
        {
            // TODO: Trigger Lose Condition
        }
    }

    public int GetRating()
    {
        return _rating;
    }
}