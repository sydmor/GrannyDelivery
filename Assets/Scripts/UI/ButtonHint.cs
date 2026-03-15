// Contributor: Michael Klein

using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ButtonHint : MonoBehaviour
{

    private TextMeshProUGUI _buttonHintText;

    void Awake()
    {
        _buttonHintText = GetComponent<TextMeshProUGUI>();
    }

    public void DisplayButtonHint(string hint)
    {
        _buttonHintText.text = hint;
    }

    public void ClearButtonHint()
    {
        _buttonHintText.text = "";
    }
}
