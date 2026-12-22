using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralOrbitRing : MonoBehaviour
{
    public int segments = 96;
    public float radius = 2.5f;
    public float ringWidth = 0.08f;

    private Mesh orbitMesh;

    void Start()
    {
        GenerateRing();
    }

    void GenerateRing()
    {
        int count = Mathf.Max(3, segments);
        int sideVertices = (count + 1) * 2;

        float innerRadius = Mathf.Max(0.001f, radius - ringWidth / 2f);
        float outerRadius = radius + ringWidth / 2f;

        Vector3[] vertices = new Vector3[sideVertices * 2];
        Vector3[] normals = new Vector3[vertices.Length];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[count * 12];

        // Generate vertices, normals and UV coordinates
        for (int i = 0; i <= count; i++)
        {
            float t = (float)i / count;
            float angle = t * Mathf.PI * 2f;

            float x = Mathf.Cos(angle);
            float z = Mathf.Sin(angle);

            int v = i * 2;

            vertices[v] = new Vector3(
                x * innerRadius, 0, z * innerRadius);

            vertices[v + 1] = new Vector3(
                x * outerRadius, 0, z * outerRadius);

            normals[v] = Vector3.up;
            normals[v + 1] = Vector3.up;

            uv[v] = new Vector2(t, 0);
            uv[v + 1] = new Vector2(t, 1);

            // Generate the bottom surface
            vertices[v + sideVertices] = vertices[v];
            vertices[v + 1 + sideVertices] = vertices[v + 1];

            normals[v + sideVertices] = Vector3.down;
            normals[v + 1 + sideVertices] = Vector3.down;

            uv[v + sideVertices] = uv[v];
            uv[v + 1 + sideVertices] = uv[v + 1];
        }

        // Generate triangles
        for (int i = 0; i < count; i++)
        {
            int v = i * 2;
            int t = i * 12;

            triangles[t] = v;
            triangles[t + 1] = v + 2;
            triangles[t + 2] = v + 1;

            triangles[t + 3] = v + 1;
            triangles[t + 4] = v + 2;
            triangles[t + 5] = v + 3;

            int b = v + sideVertices;

            triangles[t + 6] = b;
            triangles[t + 7] = b + 1;
            triangles[t + 8] = b + 2;

            triangles[t + 9] = b + 1;
            triangles[t + 10] = b + 3;
            triangles[t + 11] = b + 2;
        }

        orbitMesh = new Mesh();
        orbitMesh.name = "Procedural Orbit Ring";

        orbitMesh.vertices = vertices;
        orbitMesh.triangles = triangles;
        orbitMesh.normals = normals;
        orbitMesh.uv = uv;

        orbitMesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = orbitMesh;
    }

    void OnDestroy()
    {
        if (orbitMesh != null)
            Destroy(orbitMesh);
    }
}