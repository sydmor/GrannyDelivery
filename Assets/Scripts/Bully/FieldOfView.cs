//Contributor: Xi Xia

using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FieldOfView:MonoBehaviour
{
    [Header("Field Of View Settings")]
    public float radius;
    public float angle;
    public float meshResolution = 1f;

    [Header("References")]
    public GameObject player;

    [Header("Layer Masks")]
    public LayerMask targetMask;
    public LayerMask obstructionMask;

    [Header("Status")]
    public bool canSeePlayer;

    private Mesh viewMesh;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        viewMesh = new Mesh();
        viewMesh.name = "View Mesh";
        GetComponent<MeshFilter>().mesh = viewMesh;

        StartCoroutine(FOVRoutine());
    }
    private void LateUpdate()
    {
        DrawFieldOfView();
    }

    private IEnumerator FOVRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
        //Look for target within the range, elevate the origin to chest level to detect cars
        Vector3 origin = transform.position + Vector3.up * 1f;
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);

        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;

            if (target.CompareTag("Player"))
            {
                Vector3 targetCenter = target.position + Vector3.up * 1f;
                Vector3 directionToTarget = (targetCenter - origin).normalized;

                //check if target is inside the view angle
                if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
                {
                    float distanceToTarget = Vector3.Distance(origin, targetCenter);

                    //raycast to see if obstacle blocks the view
                    if (!Physics.Raycast(origin, directionToTarget, distanceToTarget, obstructionMask))
                    {
                        canSeePlayer = true;
                    }
                    else
                    {
                        canSeePlayer = false; //view blocked
                    }
                }
                else
                {
                    canSeePlayer = false; //outside view angle
                }
            }
            else
            {
                canSeePlayer = false; //saw sth not tagged as player
            }
        }
        else if (canSeePlayer)
        {
            canSeePlayer = false; //player left radius
        }
    } 

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
        {
            angleInDegrees += transform.eulerAngles.y;
        }

        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }

    void DrawFieldOfView()
    {
        int stepCount = Mathf.RoundToInt(angle * meshResolution);
        float stepAngleSize = angle / stepCount;

        System.Collections.Generic.List<Vector3> viewPoints = new System.Collections.Generic.List<Vector3>();
        for(int i = 0; i <= stepCount; i++)
        {
            float curAngle = transform.eulerAngles.y - angle / 2 + stepAngleSize * i;
            ViewCastInfo newViewCast = ViewCast(curAngle);
            viewPoints.Add(newViewCast.point);
        }

        int vertextCount = viewPoints.Count + 1;
        Vector3[] vertices = new Vector3[vertextCount];
        int[] triangles = new int[(vertextCount - 2) * 3];

        float liftHeight = 0.5f;
        vertices[0] = new Vector3(0, liftHeight, 0);

        for(int i = 0; i < vertextCount - 1; i++)
        {
            Vector3 localPoint = transform.InverseTransformPoint(viewPoints[i]);
            localPoint.y = liftHeight;
            vertices[i +1] = localPoint;

            if(i < vertextCount - 2)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
        }

        viewMesh.Clear();
        viewMesh.vertices = vertices;
        viewMesh.triangles = triangles;
        viewMesh.RecalculateNormals();
    }

    public struct ViewCastInfo
    {
        public bool hit;
        public Vector3 point;
        public float dst;
        public float angle;

        public ViewCastInfo(bool _hit, Vector3 _point, float _dst, float _angle)
        {
            hit = _hit;
            point = _point;
            dst = _dst;
            angle = _angle;
        }
    }

    ViewCastInfo ViewCast(float globalAngle)
    {
        Vector3 dir = DirFromAngle(globalAngle, true);
        Vector3 origin = transform.position + Vector3.up * 1f;
        RaycastHit hit;

        if(Physics.Raycast(origin, dir, out hit, radius, obstructionMask))
        {
            return new ViewCastInfo(true, hit.point, hit.distance, globalAngle);
        }
        else
        {
            return new ViewCastInfo(false, transform.position + dir * radius, radius, globalAngle);
        }
    }

//#if UNITY_EDITOR
//    private void OnDrawGizmos()
//    {
//        //color Orange
//        UnityEditor.Handles.color = new Color(1.0f, 0.5f, 0.0f);

//        Vector3 viewAngle01 = DirFromAngle(-angle / 2, false);
//        Vector3 viewAngle02 = DirFromAngle(angle / 2, false);

//        //two edges of the cone
//        UnityEditor.Handles.DrawLine(transform.position, transform.position + viewAngle01 * radius);
//        UnityEditor.Handles.DrawLine(transform.position, transform.position + viewAngle02 * radius);
//        //arc of the cone
//        UnityEditor.Handles.DrawWireArc(transform.position, Vector3.up, viewAngle01, angle, radius);
//    }
//#endif
}
