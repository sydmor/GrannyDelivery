using System;
using System.Collections.Generic;
using UnityEngine;

public class TimerModel
{
    public string Id;
    public bool IsRunning;
    public float Duration;
    public float RemainingTime;
    public Action OnCompleted;

    public TimerModel(string id, float duration)
    {
        Id = id;
        Duration = duration;
        RemainingTime = duration;
    }

    public TimerModel(string id, float duration, Action onCompleted)
    {
        Id = id;
        Duration = duration;
        RemainingTime = duration;
        OnCompleted = onCompleted;
    }

    public void Start()
    {
        IsRunning = true;
    }

    public void Stop()
    {
        IsRunning = false;
    }

    public void Update(float deltaTime)
    {
        if (IsRunning) return;

        RemainingTime -= deltaTime;

        if (RemainingTime <= 0f)
        {
            IsRunning = false;
            RemainingTime = 0;
            OnCompleted?.Invoke();
        }
    }

    public bool IsCompleted()
    {
        return RemainingTime <= 0;
    }
}

public static class TimerKeys
{
    public readonly static string DELIVERY = "DELIVERY";
    public readonly static string TOAST = "TOAST";
}


public class TimerService : MonoBehaviour
{
    public static TimerService Instance;
    private Dictionary<string, TimerModel> _timers = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("An instance of TimerService has already been created");
        }
        else
        {
            Instance = this;
        }
    }

    void Update()
    {
        float deltaTime = Time.deltaTime;

        foreach (var timer in _timers.Values)
        {
            timer.Update(deltaTime);
            if ()
        }
    }

    public void StartTimer(string timerId, float duration)
    {
        StartTimer(timerId, duration, null);
    }

    public void StartTimer(string timerId, float duration, Action onCompleted)
    {
        TimerModel timerModel = new TimerModel(timerId, duration, onCompleted);
        _timers.Add(timerId, timerModel);
    }

    public void RemoveTimer(string timerId)
    {
        if (_timers.ContainsKey(timerId))
        {
            _timers.Remove(timerId);
        }
    }

    public float GetRemainingTime(string timerId)
    {
        if (_timers.ContainsKey(timerId))
        {
            TimerModel timerModel = _timers[timerId];
            return timerModel.RemainingTime;
        }
        else
        {
            return float.PositiveInfinity;
        }
    }

    public bool IsRunning(string timerId)
    {
        float remainingTime = GetRemainingTime(timerId);
        return remainingTime > 0 && remainingTime != float.PositiveInfinity;
    }

    public bool IsCompleted(string timerId)
    {
        TimerModel timerModel = _timers[timerId];
        if (timerModel != null)
        {
            return timerModel.IsCompleted();
        }
        return true;
    }

}