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
    public static float CalculatePathLength(Vector3 startPos, Vector3 endPos)
    {
        NavMeshPath path = new NavMeshPath();
        NavMesh.CalculatePath(startPos, endPos, NavMesh.AllAreas, path);
 
 
        float distance = 0;
        for (int i = 1; i < path.corners.Length; ++i)
        {
            distance += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        }
        return distance;
    }

}
