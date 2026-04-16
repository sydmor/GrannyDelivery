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

    private GameObject[] _prefabs;
    private GameObject[] _instances;
    private int _currentIndex;

    public void Build(GameObject[] panelPrefabs, UnityAction close, CarouselConfig config)
    {
        _prefabs = panelPrefabs;
        _instances = new GameObject[panelPrefabs.Length];
        _currentIndex = 0;

        _progressBar.Build(panelPrefabs.Length);

        foreach (Transform child in _contentPanel)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < _prefabs.Length; i++)
        {
            GameObject instance = Instantiate(_prefabs[i], _contentPanel);
            RectTransform rt = instance.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            instance.SetActive(i == 0);
            _instances[i] = instance;
        }

        UpdateButtons();

        _leftButton.onClick.RemoveAllListeners();
        _rightButton.onClick.RemoveAllListeners();

        _leftButton.onClick.AddListener(OnSlideLeft);
        _rightButton.onClick.AddListener(OnSlideRight);


        _closeButton.onClick.RemoveAllListeners();
        if (config.DisplayCloseButton)
        {
            _closeButton.onClick.AddListener(close);
        }
        else
        {
            _closeButton.gameObject.SetActive(false);
        }
    }

    public void OnSlideRight()
    {
        if (_currentIndex >= _instances.Length - 1) return;

        _instances[_currentIndex].SetActive(false);
        _currentIndex++;
        _instances[_currentIndex].SetActive(true);

        _progressBar.IncrementProgress();
        UpdateButtons();
    }

    public void OnSlideLeft()
    {
        if (_currentIndex <= 0) return;

        _instances[_currentIndex].SetActive(false);
        _currentIndex--;
        _instances[_currentIndex].SetActive(true);

        _progressBar.DecrementProgress();
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        _leftButton.interactable = _currentIndex > 0;
        _leftButton.gameObject.SetActive(_currentIndex > 0);

        _rightButton.interactable = _currentIndex < _instances.Length - 1;
        _rightButton.gameObject.SetActive(_currentIndex < _instances.Length - 1);
    }
}