// Contributor: Michael Klein
using System;
using System.Collections.Generic;
using UnityEngine;

public class GameEventBus : MonoBehaviour
{
    private static GameEventBus _instance;

    // Since the same instance of GameEventBus is required for all scenes, 
    // I need to programmatically auto create the Instance at Runtime.
    // This is necessary because any scene can be loaded from the unity editor.
    public static GameEventBus Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject obj = new("GameEventBus");
                _instance = obj.AddComponent<GameEventBus>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Debug.Log("An instance of GameEventBus already exists.");
            Destroy(gameObject);
        }
    }

    class Subscription
    {
        public Delegate OriginalCallback;
        public Action<GameEvent> WrappedCallback;

        public Subscription(Delegate callback, Action<GameEvent> wrapped)
        {
            OriginalCallback = callback;
            WrappedCallback = wrapped;
        }
    }

    private readonly Dictionary<Type, List<Subscription>> _subscribers = new();

    /*
    * Creates a subscription. Stores callback into event list
    */
    public void Subscribe<T>(Action<T> callback) where T : GameEvent
    {
        Type type = typeof(T);

        if (!_subscribers.TryGetValue(type, out List<Subscription> subscriptions))
        {
            subscriptions = new List<Subscription>();
            _subscribers[type] = subscriptions;
        }

        // Ensures that a callback can only be subscribed to an event once
        if (subscriptions.Exists(subscription => subscription.OriginalCallback == (Delegate)callback))
        {
            Debug.Log(callback.GetType().Name + " has already subscribed to " + type);
            return;
        }

        Action<GameEvent> wrapped = (GameEvent e) => callback((T)e);
        subscriptions.Add(new Subscription(callback, wrapped));
    }

    /*
    * Unsubscribes a subscriber.  Removes callback from event list.
    */
    public void Unsubscribe<T>(Action<T> callback) where T : GameEvent
    {
        Type type = typeof(T);

        // Removes the callback from the event list.
        if (_subscribers.TryGetValue(type, out List<Subscription> subscriptions))
        {
            subscriptions.RemoveAll(subscription => subscription.OriginalCallback == (Delegate)callback);
        }
    }

    /*
    * Creates a subscription. Stores callback into event list
    */
    public void Emit(GameEvent gameEvent)
    {
        Type type = gameEvent.GetType();

        while (type != null && typeof(GameEvent).IsAssignableFrom(type))
        {
            if (_subscribers.TryGetValue(type, out List<Subscription> subscriptions))
            {
                foreach (Subscription subscription in subscriptions)
                {
                    subscription.WrappedCallback(gameEvent);
                }
            }
            type = type.BaseType;
        }
    }

}