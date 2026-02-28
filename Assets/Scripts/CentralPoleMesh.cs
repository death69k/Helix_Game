using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CentralPoleMesh : MonoBehaviour
{
    public float radius = 0.5f;
    public int segments = 40;

    float currentHeight;
    MeshFilter meshFilter;

    float fixedTopY;
    bool topInitialized;

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
    }

    public void Generate(float height)
    {
        currentHeight = height;
        meshFilter.mesh = BuildMesh(height);

        if (!topInitialized)
        {
            fixedTopY = transform.position.y;
            topInitialized = true;
        }
    }

    public void SetBottom(float bottomY)
    {
        float height = Mathf.Abs(fixedTopY - bottomY);

        meshFilter.mesh = BuildMesh(height);

        // keep top locked
        transform.position = new Vector3(
            transform.position.x,
            fixedTopY - height / 2f,
            transform.position.z
        );
    }

    Mesh BuildMesh(float height)
    {
        Mesh mesh = new Mesh();
        mesh.name = "CentralPoleMesh";

        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        int[] triangles = new int[segments * 6];

        for (int i = 0; i <= segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            vertices[i] = new Vector3(x, height / 2f, z);
            vertices[i + segments + 1] = new Vector3(x, -height / 2f, z);

            if (i < segments)
            {
                int top = i;
                int bottom = i + segments + 1;

                triangles[i * 6] = top;
                triangles[i * 6 + 1] = top + 1;
                triangles[i * 6 + 2] = bottom;
                triangles[i * 6 + 3] = top + 1;
                triangles[i * 6 + 4] = bottom + 1;
                triangles[i * 6 + 5] = bottom;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }
}