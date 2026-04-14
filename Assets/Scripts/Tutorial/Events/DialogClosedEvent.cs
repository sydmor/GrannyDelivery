using UnityEngine;

public class DialogClosedEvent : GameEvent
{
    public string DialogName { get; }
    public DialogClosedEvent(GameObject source, string dialogName) : base(source)
    {
        DialogName = dialogName;
    }
}