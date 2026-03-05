using System.Collections.Generic;
using UnityEngine;

public class StopwatchModel
{
    public string Id { get; private set; }
    public float Time { get; private set; }
    public bool Paused { get; private set; }

    public StopwatchModel(string id)
    {
        Id = id;
    }

    public void Update(float deltaTime)
    {
        Time += deltaTime;
    }

    public void Pause()
    {
        Paused = true;
    }

    public void Resume()
    {
        Paused = false;
    }
}

public static class StopwatchKeys
{
    public static string DELIVERY = "DELIVERY";
}

public class StopwatchService : MonoBehaviour
{
    private readonly Dictionary<string, StopwatchModel> _stopwatches = new();

    void Update()
    {
        float deltaTime = Time.deltaTime;
        foreach (StopwatchModel stopwatch in _stopwatches.Values)
        {
            if (!stopwatch.Paused)
                stopwatch.Update(deltaTime);
        }
    }

    public void AddStopwatch(string id)
    {
        _stopwatches[id] = new(id);
    }

    public float GetTime(string id)
    {
        if (_stopwatches.ContainsKey(id))
        {
            return _stopwatches[id].Time;
        }
        return float.NegativeInfinity;
    }

    public void Pause(string id)
    {
        if (_stopwatches.ContainsKey(id))
        {
            _stopwatches[id].Pause();
        }
    }

    public void Resume(string id)
    {
        if (_stopwatches.ContainsKey(id))
        {
            _stopwatches[id].Resume();
        }
    }

    public void Remove(string id)
    {
        if (_stopwatches.ContainsKey(id))
        {
            _stopwatches.Remove(id);
        }
    }
}