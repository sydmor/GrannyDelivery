// Contributor: Michael Klein

using UnityEngine;

public class PerformanceMonitor : MonoBehaviour
{

    public int CurrentFPS { get; private set; }
    public float fpsMeasureInterval = 0.5f;

    private int _frameCount = 0;
    private float _timer = 0f;

    void Update()
    {
        ComputeFPS();
    }

    // To compute Frames per Second, we will collect the total number of frames over
    // a specified interval.  Once the time has surpassed the proposed interval, the 
    // total number of frames will be divided by the time passed.
    void ComputeFPS()
    {
        _timer += Time.deltaTime;
        _frameCount++;

        if (_timer > fpsMeasureInterval)
        {
            CurrentFPS = (int)(_frameCount / _timer);
            _frameCount = 0;
            _timer = 0f;
        }

    }
}
