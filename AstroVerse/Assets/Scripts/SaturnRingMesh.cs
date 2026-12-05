using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SaturnRingMesh : MonoBehaviour
{
    public int segments = 128;
    public float innerRadius = 0.65f;
    public float outerRadius = 1.15f;
    public Material ringMaterial;

    void Start()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Saturn Ring";

        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[segments * 6];

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            Vector3 direction = new Vector3(
                Mathf.Cos(angle), 0, Mathf.Sin(angle));

            int index = i * 2;

            vertices[index] = direction * innerRadius;
            vertices[index + 1] = direction * outerRadius;

            uv[index] = new Vector2(0, (float)i / segments);
            uv[index + 1] = new Vector2(1, (float)i / segments);

            if (i < segments)
            {
                int t = i * 6;

                triangles[t] = index;
                triangles[t + 1] = index + 2;
                triangles[t + 2] = index + 1;

                triangles[t + 3] = index + 1;
                triangles[t + 4] = index + 2;
                triangles[t + 5] = index + 3;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshRenderer>().material = ringMaterial;
    }
}