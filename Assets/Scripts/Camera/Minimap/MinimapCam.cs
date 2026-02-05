using UnityEngine;

public class MinimapCam : MonoBehaviour
{
    public GameObject player;
    public float camHeight = 30f;

    void LateUpdate()
    {
        transform.position = new Vector3(player.transform.position.x, camHeight, player.transform.position.z);
    }
}