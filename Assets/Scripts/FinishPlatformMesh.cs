using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FinishPlatformMesh : MonoBehaviour
{
    [Header("Shape")]
    public float innerRadius = 0.6f;
    public float outerRadius = 2.6f;
    public float height = 0.8f;
    public int segments = 80;

    [Header("Collider")]
    public float colliderThickness = 0.1f;

    public void Generate()
    {
        GenerateVisualMesh();
        CreateFinishCollider();
    }

    void GenerateVisualMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "FinishPlatformVisual";

        Vector3[] vertices = new Vector3[(segments + 1) * 4];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[segments * 24];

        int v = 0;
        int t = 0;

        float uvScale = outerRadius * 2f;

        for (int i = 0; i <= segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            Vector3 innerTop = new Vector3(cos * innerRadius, height / 2f, sin * innerRadius);
            Vector3 outerTop = new Vector3(cos * outerRadius, height / 2f, sin * outerRadius);
            Vector3 innerBottom = innerTop + Vector3.down * height;
            Vector3 outerBottom = outerTop + Vector3.down * height;

            Vector2 uvInner = new Vector2(innerTop.x / uvScale + 0.5f, innerTop.z / uvScale + 0.5f);
            Vector2 uvOuter = new Vector2(outerTop.x / uvScale + 0.5f, outerTop.z / uvScale + 0.5f);

            vertices[v] = innerTop; uvs[v++] = uvInner;
            vertices[v] = outerTop; uvs[v++] = uvOuter;
            vertices[v] = innerBottom; uvs[v++] = uvInner;
            vertices[v] = outerBottom; uvs[v++] = uvOuter;

            if (i < segments)
            {
                int b = i * 4;

                // Top
                triangles[t++] = b;
                triangles[t++] = b + 1;
                triangles[t++] = b + 4;

                triangles[t++] = b + 1;
                triangles[t++] = b + 5;
                triangles[t++] = b + 4;

                // Bottom
                triangles[t++] = b + 2;
                triangles[t++] = b + 6;
                triangles[t++] = b + 3;

                triangles[t++] = b + 3;
                triangles[t++] = b + 6;
                triangles[t++] = b + 7;

                // Inner wall
                triangles[t++] = b;
                triangles[t++] = b + 4;
                triangles[t++] = b + 2;

                triangles[t++] = b + 2;
                triangles[t++] = b + 4;
                triangles[t++] = b + 6;

                // Outer wall
                triangles[t++] = b + 1;
                triangles[t++] = b + 3;
                triangles[t++] = b + 5;

                triangles[t++] = b + 3;
                triangles[t++] = b + 7;
                triangles[t++] = b + 5;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }

  
    void CreateFinishCollider()
    {
       
        BoxCollider old = GetComponent<BoxCollider>();
        if (old) DestroyImmediate(old);

        BoxCollider box = gameObject.AddComponent<BoxCollider>();

        box.size = new Vector3(
            outerRadius * 2f,
            colliderThickness,
            outerRadius * 2f
        );

        box.center = new Vector3(
            0f,
            height / 2f,
            0f
        );

        
    }
}