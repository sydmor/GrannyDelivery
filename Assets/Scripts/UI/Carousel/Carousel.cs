// Contributor: Michael Klein

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Carousel : MonoBehaviour
{
    [SerializeField] private ProgressBar _progressBar;
    [SerializeField] private Transform _contentPanel;
    [SerializeField] private Button _leftButton;
    [SerializeField] private Button _rightButton;
    [SerializeField] private Button _closeButton;

    private GameObject[] _panels;
    private int _currentIndex;

    public void Build(GameObject[] panels, UnityAction close)
    {
        _panels = panels;
        _currentIndex = 0;

        _progressBar.Build(panels.Length);

        foreach (Transform child in _contentPanel)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < _panels.Length; i++)
        {
            GameObject panelInstance = Instantiate(_panels[i], _contentPanel);
            panelInstance.SetActive(i == 0);
            _panels[i] = panelInstance;
        }

        UpdateButtons();

        _leftButton.onClick.RemoveAllListeners();
        _rightButton.onClick.RemoveAllListeners();

        _leftButton.onClick.AddListener(OnSlideLeft);
        _rightButton.onClick.AddListener(OnSlideRight);

        _closeButton.onClick.RemoveAllListeners();
        _closeButton.onClick.AddListener(close);
    }

    public void OnSlideRight()
    {
        if (_currentIndex >= _panels.Length - 1) return;

        _panels[_currentIndex].SetActive(false);
        _currentIndex++;
        _panels[_currentIndex].SetActive(true);

        _progressBar.IncrementProgress();
        UpdateButtons();
    }

    public void OnSlideLeft()
    {
        if (_currentIndex <= 0) return;

        _panels[_currentIndex].SetActive(false);
        _currentIndex--;
        _panels[_currentIndex].SetActive(true);

        _progressBar.DecrementProgress();
        UpdateButtons();
    }

    public void OnClose()
    {

    }

    private void UpdateButtons()
    {
        _leftButton.interactable = _currentIndex > 0;
        _leftButton.gameObject.SetActive(_currentIndex > 0);

        _rightButton.interactable = _currentIndex < _panels.Length - 1;
        _rightButton.gameObject.SetActive(_currentIndex < _panels.Length - 1);
    }
}