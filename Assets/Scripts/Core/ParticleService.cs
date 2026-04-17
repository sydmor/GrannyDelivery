// Contributor: Michael Klein
using UnityEngine;

public class ParticleService : MonoBehaviour
{
    [SerializeField] private GameObject _magicPoofPrefab;

    public void SpawnMagicPoof(Vector3 position)
    {
        Instantiate(_magicPoofPrefab, position, Quaternion.identity);
    }
}