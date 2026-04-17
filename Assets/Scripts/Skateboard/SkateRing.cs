// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.Events;

public class SkateRing : MonoBehaviour
{
    [SerializeField] private int _rewardAmount = 1;
    private bool _hasEntered = false;
    [SerializeField] private UnityEvent _ringEnteredEvent;

    Material _mat;

    void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        _mat = renderer.material;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!_hasEntered && other.CompareTag("Player"))
        {
            _hasEntered = true;
            GameContext.Instance.PlayerWallet.AddMoney(1);
            // TODO: Add Success sound
            _mat.DisableKeyword("_EMISSION");
            _ringEnteredEvent.Invoke();
        }
    }

    public void ResetAndHide()
    {
        gameObject.SetActive(false);
        _mat.EnableKeyword("_EMISSION");
        _hasEntered = false;
    }

}