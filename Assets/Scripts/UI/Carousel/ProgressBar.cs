// Contributor: Michael Klein

using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [SerializeField] private GameObject _progressBarUnitPrefab;
    [SerializeField] private Color _activeUnitColor;
    [SerializeField] private Color _inactiveUnitColor;

    private GameObject[] _progressBarUnits = Array.Empty<GameObject>();
    private int _activeIndex;


    public void Build(int numOfPanels)
    {
        _activeIndex = 0;

        foreach (var unit in _progressBarUnits)
        {
            Destroy(unit);
        }
        _progressBarUnits = new GameObject[numOfPanels];

        for (int i = 0; i < numOfPanels; i++)
        {
            GameObject unit = Instantiate(_progressBarUnitPrefab, transform);
            _progressBarUnits[i] = unit;
        }

        UpdateVisuals();
    }

    public void IncrementProgress()
    {
        if (_activeIndex >= _progressBarUnits.Length - 1) return;

        _activeIndex++;
        UpdateVisuals();
    }

    public void DecrementProgress()
    {
        if (_activeIndex <= 0) return;

        _activeIndex--;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        for (int i = 0; i < _progressBarUnits.Length; i++)
        {
            Image img = _progressBarUnits[i].GetComponent<Image>();

            if (img != null)
            {
                img.color = (i == _activeIndex) ? _activeUnitColor : _inactiveUnitColor;
            }
        }
    }
}