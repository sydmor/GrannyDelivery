using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Michael Halpin
/// 
/// This script draws a path on the full map to show how the player can get to a 
/// delivery target depending on if one is currently active (a delivery)
/// </summary>
[RequireComponent (typeof(LineRenderer))]
public class PathGenerator : MonoBehaviour
{
    public Transform player;

    private Transform target;
    private Transform currentTarget;

    private LineRenderer line;
    private NavMeshPath path;

    public float height = 2f;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        path = new NavMeshPath();
    }

    private void Update()
    {
        // if there isnt already an identified target find it and set it
        if (!currentTarget || !currentTarget.gameObject.activeInHierarchy)
            currentTarget = FindActiveTarget();

        target = currentTarget;

        if (!player || !target)
        {
            line.positionCount = 0;
            return;
        }

        // 'lower' pins to the ground and snap to a spot on the nav mesh to draw
        Vector3 playerPos = player.position;
        playerPos.y = 0f;

        Vector3 targetPos = target.position;
        targetPos.y = 0f;

        bool playerValid = NavMesh.SamplePosition(playerPos, out NavMeshHit playerHit, 50f, NavMesh.AllAreas);
        bool targetValid = NavMesh.SamplePosition(targetPos, out NavMeshHit targetHit, 50f, NavMesh.AllAreas);

        // back out if the nearest nav mesh is too far away
        if (!playerValid || !targetValid)
        {
            line.positionCount = 0;
            return;
        }

        NavMesh.CalculatePath(
            playerHit.position,
            targetHit.position,
            NavMesh.AllAreas,
            path
        );

        DrawPath(path);
    }

    private Transform FindActiveTarget()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Destination");

        foreach(GameObject obj in targets)
        {
            if (obj.activeInHierarchy)
                return obj.transform;
        }

        return null;
    }

    private void DrawPath(NavMeshPath path)
    {
        // no path found
        if (path.corners.Length < 2)
        {
            line.positionCount = 0;
            return;
        }

        line.positionCount = path.corners.Length;

        for (int i = 0; i < path.corners.Length; i++)
        {
            Vector3 pos = path.corners[i];
            pos.y = height;
            line.SetPosition(i, pos);
        }
    }
}
