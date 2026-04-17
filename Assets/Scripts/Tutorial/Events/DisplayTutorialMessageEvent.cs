// Contributor: Michael Klein

using UnityEngine;

public class DisplayTutorialMessageEvent : GameEvent
{
    public string MainInstruction { get; }
    public string SubInstruction { get; }

    public DisplayTutorialMessageEvent(GameObject source, string mainInstruction, string subInstruction = "") : base(source)
    {
        MainInstruction = mainInstruction;
        SubInstruction = subInstruction;
    }

}