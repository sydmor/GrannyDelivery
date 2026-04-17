// Contributor: Michael Klein

using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class TutorialInstructionPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private TextMeshProUGUI subInstructionText;

    private Animator _animator;
    private Coroutine _currentCoroutine;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    void Start()
    {
        GameEventBus.Instance.Subscribe<DisplayTutorialMessageEvent>(OnShowMessage);
        GameEventBus.Instance.Subscribe<HideTutorialMessageEvent>(OnHide);
    }

    void OnDestroy()
    {
        GameEventBus.Instance.Unsubscribe<DisplayTutorialMessageEvent>(OnShowMessage);
        GameEventBus.Instance.Unsubscribe<HideTutorialMessageEvent>(OnHide);
    }

    private void OnShowMessage(DisplayTutorialMessageEvent e)
    {
        Debug.Log("Displaying Message!");
        ShowMessage(e.MainInstruction, e.SubInstruction);
    }

    private void OnHide(HideTutorialMessageEvent e)
    {
        Hide();
    }

    public void ShowMessage(string mainText, string subText = "")
    {
        if (_currentCoroutine != null)
        {
            StopCoroutine(_currentCoroutine);
        }

        _currentCoroutine = StartCoroutine(ShowMessageRoutine(mainText, subText));
    }

    public void Hide()
    {
        if (_currentCoroutine != null)
        {
            StopCoroutine(_currentCoroutine);
        }

        _animator.SetTrigger("hide");
    }

    private IEnumerator ShowMessageRoutine(string mainText, string subText)
    {
        _animator.SetTrigger("hide");
        yield return new WaitForSeconds(.70f);

        _animator.ResetTrigger("hide");

        instructionText.text = mainText;
        subInstructionText.text = subText;

        _animator.SetTrigger("show");
    }

}