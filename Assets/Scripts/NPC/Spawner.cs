using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Michael Halpin
/// 
/// Script to control spawning of NPCs. Will randomly spawn
/// on sidewalks in the scene its in.
/// </summary>
public class Spawner : MonoBehaviour
{
    [Header("NPC Spawn Settings")]
    [SerializeField] private GameObject NPC;
    [SerializeField] private int spawnAmount = 100;
    [SerializeField] private float spawnRadius = 250f;

    private int sidewalkMask;

    void Start()
    {
        if (NPC == null)
        {
            Debug.LogError("[ERROR]: NPC model is not assigned.");
            return;
        }

        sidewalkMask = 1 << NavMesh.GetAreaFromName("Sidewalk");

        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnNPC();
        }
    }

    /// <summary>
    /// Spawn an NPC at a random position on the nav mesh with a random rotation around the y axis.
    /// Only spawns on the sidewalk nav mesh.
    /// </summary>
    void SpawnNPC()
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector3 random = transform.position + Random.insideUnitSphere * spawnRadius;
            random.y = transform.position.y;

            if (NavMesh.SamplePosition(random, out NavMeshHit hit, 10f, sidewalkMask))
            {
                Instantiate(
                    NPC,
                    hit.position,
                    Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)
                );

                return;
            }
        }

        Debug.LogWarning("[ERROR]: Failed to spawn NPC on sidewalk");
    }
}