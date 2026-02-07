using System.Collections.Generic;
using UnityEngine;
/*
The blackboard is the context that is exposed for all parts of the behavior tree.

It exposes the Agent's gameObject and contains a Dictionary that can store data in key value pairs.
*/
public class Blackboard
{
    public GameObject Agent { get; }

    public Blackboard(GameObject agent)
    {
        Agent = agent;
    }

    private readonly Dictionary<string, object> _data = new();

    public void Set<T>(string key, T value)
    {
        _data[key] = value;
    }

    public T Get<T>(string key)
    {
        if (_data.ContainsKey(key))
        {
            return (T)_data[key];
        }
        else
        {
            throw new KeyNotFoundException($"Key '{key}' does not exist in the blackboard!");
        }
    }

    public T Get<T>(string key, T defaultValue)
    {
        if (_data.ContainsKey(key))
        {
            return (T)_data[key];
        }
        else
        {
            return defaultValue;
        }
    }
}
