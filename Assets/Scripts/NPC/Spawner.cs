using UnityEngine;
using UnityEngine.AI;

public class Spawner : MonoBehaviour
{
    [Header("NPC Spawn Settings")]
    [SerializeField] private GameObject NPC;
    [SerializeField] private int spawnAmount = 100;

    private NavMeshTriangulation navMesh;

    void Start()
    {
        if (NPC == null)
        {
            Debug.LogError("[DEBUG]: NPC model is not assigned.");
            return;
        }

        navMesh = NavMesh.CalculateTriangulation();

        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnNPC();
        }
    }

    /// <summary>
    /// Spawn an NPC at a random position on the nav mesh with a random rotation around the y axis.
    /// </summary>
    void SpawnNPC()
    {
        (Vector3 spawnPosition, Quaternion spawnRotation) = GetRandomSpotOnNavMesh();
        Instantiate(NPC, spawnPosition, spawnRotation);
    }

    /// <summary>
    /// Get a random poistion on the nav mesh using the indicies and returning it with a
    /// random rotation around the y axis. (Spawn at a spot looking a certain way)
    /// </summary>
    /// <returns>(Vector3 position, Quaternion rotation)</returns>
    (Vector3, Quaternion) GetRandomSpotOnNavMesh()
    {
        // stay in groups of 3 since each triangle is 3 sequential indexes in the array
        int i = Random.Range(0, navMesh.indices.Length / 3) * 3;

        Vector3 v1 = navMesh.vertices[navMesh.indices[i]];
        Vector3 v2 = navMesh.vertices[navMesh.indices[i + 1]];
        Vector3 v3 = navMesh.vertices[navMesh.indices[i + 2]];

        float x = Random.value;
        float y = Random.value;

        // if point is outside of triangle, 'flip' it back inside
        if (x + y > 1f)
        {
            x = 1f - x;
            y = 1f - y;
        }

        return (
            v1 + x * (v2 - v1) + y * (v3 - v1),
            Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)
        );
    }
}