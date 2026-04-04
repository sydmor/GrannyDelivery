using UnityEngine;

public class SkateboardCollectable : AbstractCollectable
{

    [SerializeField] private GameObject _smokePrefab;

    protected override void OnCollected(Collider player)
    {
        Instantiate(_smokePrefab, transform.position, Quaternion.identity);

        player.GetComponent<PlayerMovementRootMotion>().StartSkateboarding();

        Destroy(this.gameObject);
    }
}
