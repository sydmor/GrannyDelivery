// Contributor: Michael Klein

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class StateContext
{
    public NavMeshAgent Agent;
    public GameObject GameObject;
    public Animator Anim;
    public Dictionary<string, object> _data;

    public Action<string> ChangeState;

    public StateContext(GameObject agent, Action<string> changeState)
    {
        ChangeState = changeState;
        GameObject = agent;
        Agent = agent.GetComponent<NavMeshAgent>();
        Anim = agent.GetComponent<Animator>();
        _data = new Dictionary<string, object>();
    }

    public void SetData<T>(string key, T value)
    {
        _data[key] = value;
    }

    public T GetData<T>(string key)
    {
        if (_data.ContainsKey(key))
            return (T)_data[key];
        else
            throw new KeyNotFoundException($"Key '{key}' does not exist in the state context");
    }
    

}