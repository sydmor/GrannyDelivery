// Contributor: Michael Klein

using System;

public class UIButton
{
    public string Text;
    public Action Action;

    public UIButton(string text, Action action)
    {
        Text = text;
        Action = action;
    }
}