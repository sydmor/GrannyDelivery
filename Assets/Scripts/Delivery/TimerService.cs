// Contributor: Michael Klein

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TimerModel
{
    public string Id;
    public bool IsRunning;
    public float Duration;
    public float RemainingTime;
    public Action OnCompleted;
    private bool _onCompletedInvoked = false;
    private bool _isPaused = false;
    
    public void Pause() { _isPaused = true; }
    public void Resume() { _isPaused = false; }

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
        if (_isPaused) return;

        RemainingTime -= deltaTime;

        if (RemainingTime <= 0f)
        {
            IsRunning = false;
            RemainingTime = 0;
            if (!_onCompletedInvoked)
            {
                OnCompleted?.Invoke();
                _onCompletedInvoked = true;
            }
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

        /*  
        It is possible for a timer to be deleted while the for loop is executing.
        This will cause a checked exception to be thrown.

        To prevent this, we will create a copy of timers list and iterate through that.
        */
        List<TimerModel> timers = new List<TimerModel>(_timers.Values);
        foreach (var timer in timers)
        {
            timer.Update(deltaTime);
        }
    }

    public void StartTimer(string timerId, float duration)
    {
        StartTimer(timerId, duration, null);
    }

    public void StartTimer(string timerId, float duration, Action onCompleted)
    {
        TimerModel timerModel = new(timerId, duration, onCompleted);
        _timers[timerId] = timerModel;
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

    public void ChangeOnComplete(string timerId, Action onCompleted)
    {
        if (_timers.ContainsKey(timerId) && onCompleted != null)
        {
            TimerModel timerModel = _timers[timerId];
            timerModel.OnCompleted = onCompleted;
        }
    }

    public void StartPausedTimer(string timerId, float duration, Action onCompleted = null)
    {
        TimerModel timerModel = new(timerId, duration, onCompleted);
        timerModel.Pause();
        _timers[timerId] = timerModel;
    }

    public void ResumeTimer(string timerId)
    {
        if (_timers.ContainsKey(timerId))
        {
            _timers[timerId].Resume();
        }
    }

}