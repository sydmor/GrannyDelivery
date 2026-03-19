// Contributor: Michael Klein

using System.Collections.Generic;
using UnityEngine;
/*
The blackboard is the context that is exposed for all parts of the behavior tree.

It exposes the Agent's gameObject and contains a Dictionary that can store data in key value pairs.

It can also place and retrieve key/values from different dictionaries based on specified
scope.  This is useful to manage the lifetime of specific data.  For example,
data set in _taskData will be cleared between each task so that data does not interfere
with future tasks.  _globalData will not reset and will be alive for the whole tree.
*/
public class Blackboard
{

    public enum Scope { GLOBAL, TASK }
    public GameObject Actor { get; }

    public Blackboard(GameObject agent)
    {
        Actor = agent;
    }

    private readonly Dictionary<string, object> _globalData = new();
    private readonly Dictionary<string, object> _taskData = new();

    public void Set<T>(string key, T value)
    {
        Set(key, value, Scope.GLOBAL);
    }

    public void Set<T>(string key, T value, Scope scope)
    {
        Dictionary<string, object> dict = ResolveDictFromScope(scope);
        dict[key] = value;
    }

    public T Get<T>(string key, Scope scope)
    {
        Dictionary<string, object> dict = ResolveDictFromScope(scope);
        if (dict.ContainsKey(key))
            return (T)dict[key];
        else
            throw new KeyNotFoundException($"Key '{key}' does not exist in the blackboard");
    }

    public T Get<T>(string key)
    {
        return Get<T>(key, Scope.GLOBAL);
    }

    public T Get<T>(string key, T defaultValue, Scope scope)
    {
        Dictionary<string, object> dict = ResolveDictFromScope(scope);
        if (dict.ContainsKey(key))
            return (T)dict[key];
        else
            return defaultValue;

    }

    public T Get<T>(string key, T defaultValue)
    {
        return Get<T>(key, defaultValue, Scope.GLOBAL);
    }

    public void Reset(Scope scope)
    {
        Dictionary<string, object> dict = ResolveDictFromScope(scope);
        dict.Clear();
    }

    private Dictionary<string, object> ResolveDictFromScope(Scope scope)
    {
        if (scope == Scope.TASK)
            return _taskData;
        else
            return _globalData;
    }

}
