// Contributor: Michael Klein

using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class FPSDisplayer : MonoBehaviour
{
    public string FPSLabel = "FPS: ";

    private TextMeshProUGUI _tmpText;
    private PerformanceMonitor _performanceMonitor;

    void Awake()
    {
        _tmpText = GetComponent<TextMeshProUGUI>();
        _performanceMonitor = FindFirstObjectByType<PerformanceMonitor>();

        if (_performanceMonitor == null)
            Debug.LogError("Unable to find PerformanceMonitor.  " +
            "Please ensure that PerformanceMonitor is added to " +
            "the GameManager game object in the scene.");
    }

    // Update is called once per frame
    void Update()
    {
        _tmpText.text = FPSLabel + _performanceMonitor.CurrentFPS.ToString();
    }

}
