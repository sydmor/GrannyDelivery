// Contributor: Sydney Morisoli
// Contributor: Dev Patel

using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    void Awake()
    {
        GameObject spawn = GameObject.FindGameObjectWithTag("PlayerSpawn");
        if (spawn != null)
        {
            Vector3 spawnPosition = spawn.transform.position;
            Quaternion spawnRotation = spawn.transform.rotation;

            transform.SetPositionAndRotation(spawnPosition, spawnRotation);

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.position = spawnPosition;
                rb.rotation = spawnRotation;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        else
        {
            Debug.LogWarning("No PlayerSpawn object found in scene!");
        }
    }
}