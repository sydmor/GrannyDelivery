// Contributor: Michael Klein

using UnityEngine;

public class FullMapFollow : MonoBehaviour
{
    [SerializeField] private Transform _following;

    void LateUpdate()
    {
        if (!_following)
            return;
        transform.position = new Vector3(
            _following.position.x, transform.position.y, _following.position.z);
    }
}
