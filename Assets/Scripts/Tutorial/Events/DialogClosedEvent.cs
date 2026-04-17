// Contributor: Michael Klein

using UnityEngine;

public class DialogClosedEvent : GameEvent
{
    public string DialogName { get; }
    public string Data { get; }
    public DialogClosedEvent(GameObject source, string dialogName, string data = "") : base(source)
    {
        DialogName = dialogName;
        Data = data;
    }
}