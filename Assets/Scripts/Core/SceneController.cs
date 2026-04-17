// Contributor: Michael Klein
using System.Collections;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    private static SceneController _instance;

    [SerializeField] private Animator _fadeAnim;

    public static SceneController Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject prefab = Resources.Load<GameObject>("SceneController");
                GameObject obj = Instantiate(prefab);
                _instance = obj.GetComponent<SceneController>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Debug.Log("An instance of SceneController already exists.");
            Destroy(gameObject);
        }
    }

    public void ChangeScene(string sceneName)
    {
        StartCoroutine(ChangeSceneCoroutine(sceneName));

    }

    private IEnumerator ChangeSceneCoroutine(string sceneName)
    {
        _fadeAnim.SetTrigger("fade_out");
        yield return null;

        // Ensures that scene doesn't change until fade out animation has started and completd
        while (!_fadeAnim.GetCurrentAnimatorStateInfo(0).IsName("fade_out"))
        {
            yield return null;
        }
        while (_fadeAnim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);


        _fadeAnim.SetTrigger("fade_in");

        while (!_fadeAnim.GetCurrentAnimatorStateInfo(0).IsName("fade_in"))
        {
            yield return null;
        }
        while (_fadeAnim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        Debug.Log("Emitting SceneLoadedEvent");
        GameEventBus.Instance.Emit(new SceneLoadedEvent(gameObject));
    }
}