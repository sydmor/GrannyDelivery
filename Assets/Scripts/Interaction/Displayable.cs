
using System;
using UnityEngine;
using UnityEngine.Events;

public class Displayable : MonoBehaviour
{
    // Event to display Canvas
    public UnityEvent<Action> DisplayEvent;
    public UnityEvent<Vector2> NavigateEvent;
    public UnityEvent SubmitEvent;
    public UnityEvent CloseEvent;
}