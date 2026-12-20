/* 
    ------------------- Code Monkey -------------------

    Thank you for downloading this package
    I hope you find it useful in your projects
    If you have any questions let me know
    Cheers!

               unitycodemonkey.com
    --------------------------------------------------
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FieldOfView : MonoBehaviour {

    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float fov;
    [SerializeField] private float viewDistance;

    private Mesh mesh;
    private Vector3 origin;
    private float startingAngle;

    Vector3 vertex = new Vector3();

    private void Start() 
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        //origin = new Vector3(transform.position.x, 0f, transform.position.z);
    }

    private void LateUpdate() 
    {
        int rayCount = 50;
        float angle = startingAngle;
        float angleIncrease = fov / rayCount;

        Vector3[] vertices = new Vector3[rayCount + 1 + 1];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[rayCount * 3];

        vertices[0] = origin;

        int vertexIndex = 1;
        int triangleIndex = 0;
        for (int i = 0; i <= rayCount; i++) {

            RaycastHit raycastHit;
            if (Physics.Raycast(transform.position - origin, GetVectorFromAngle(angle), out raycastHit, viewDistance, layerMask))
            {
                vertex = new Vector3(raycastHit.point.x, 0f, raycastHit.point.z);
                Debug.LogError(vertex);

                Debug.DrawLine(transform.position, GetVectorFromAngle(angle), Color.cyan);
            }
            else
            {
                //No hit
                vertex = origin + (GetVectorFromAngle(angle) * viewDistance);
            }

            vertices[vertexIndex] = vertex;

            if (i > 0) {
                triangles[triangleIndex + 0] = 0;
                triangles[triangleIndex + 1] = vertexIndex - 1;
                triangles[triangleIndex + 2] = vertexIndex;

                triangleIndex += 3;
            }

            vertexIndex++;
            angle -= angleIncrease;
        }


        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.bounds = new Bounds(origin, Vector3.one * 1000f);
    }

    public void SetOrigin(Vector3 origin) 
    {
        this.origin = origin;
    }

    public void SetAimDirection(Vector3 aimDirection) 
    {
        startingAngle = GetAngleFromVectorFloat(aimDirection) + fov / 2f;
    }

    public void SetFoV(float fov) 
    {
        this.fov = fov;
    }

    public void SetViewDistance(float viewDistance) 
    {
        this.viewDistance = viewDistance;
    }

    public static float GetAngleFromVectorFloat(Vector3 dir)
    {
        dir = dir.normalized;
        float n = Mathf.Atan2(dir.z, dir.x) * Mathf.Rad2Deg;
        if (n < 0) n += 360;

        return n;
    }

    public static Vector3 GetVectorFromAngle(float angle)
    {
        // angle = 0 -> 360
        float angleRad = angle * (Mathf.PI / 180f);
        return new Vector3(Mathf.Cos(angleRad), 0f,Mathf.Sin(angleRad));
    }
}
