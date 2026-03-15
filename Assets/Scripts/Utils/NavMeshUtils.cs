// Contributor: Michael Klein

using UnityEngine;
using UnityEngine.AI;

public static class NavMeshUtils
{
    /// <summary>
    /// Computes the distance between 2 points a NavMeshAgent will travel on a NavMesh
    /// </summary>
    /// <param name="startPos">The starting position the agent will be moving from</param>
    /// <param name="endPos">The ending position the agent will be moving to</param>
    /// <returns>The distance between the startPos and endPos on the NavMesh</returns>
    public static float CalculatePathLength(Vector3 startPos, Vector3 endPos, float offset = 10f)
    {
        // Snap start to NavMesh
        if (!NavMesh.SamplePosition(startPos, out NavMeshHit startHit, offset, NavMesh.AllAreas))
            return Mathf.Infinity;

        // Snap end to NavMesh
        if (!NavMesh.SamplePosition(endPos, out NavMeshHit endHit, offset, NavMesh.AllAreas))
            return Mathf.Infinity;

        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = 0,
            areaMask = NavMesh.AllAreas
        };

        NavMeshPath path = new NavMeshPath();
        NavMesh.CalculatePath(startHit.position, endHit.position, filter, path);

        if (!NavMesh.CalculatePath(startHit.position, endHit.position, NavMesh.AllAreas, path))
            return Mathf.Infinity;

        if (path.status == NavMeshPathStatus.PathInvalid)
            return Mathf.Infinity;

        float distance = 0;
        for (int i = 1; i < path.corners.Length; ++i)
        {
            distance += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        }
        return distance;
    }

}
