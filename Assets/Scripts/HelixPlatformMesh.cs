using UnityEngine;

public class HelixPlatformMesh : MonoBehaviour
{
    [Header("Shape")]
    public float radius = 2f;
    public float width = 1.2f;
    public float height = 0.6f;
    public int segmentsPer60Deg = 20;

    [Header("Pattern")]
    public bool useRandomPattern = true;
    public float safeArcAngle = 60f;
    public float gapAngle = 45f;
    public float deadlyArcAngle = 25f;

    [Header("Deadly")]
    public bool spawnDeadlyArcs = true;
    [Range(0, 2)]
    public int maxDeadlyArcs = 2;

    [Header("Materials")]
    public Material safeMaterial;
    public Material deadlyMaterial;



    public void Generate(float startAngle)
    {
        ClearChildren();

        int deadlySpawned = 0;
        int deadlyLimit = spawnDeadlyArcs ? Random.Range(0, maxDeadlyArcs + 1) : 0;

        float angle = startAngle;

        // =========================
        // PICK RANDOM PATTERN
        // =========================
        int pattern = useRandomPattern ? Random.Range(0, 5) : 0;

        switch (pattern)
        {
            // -------------------------
            // 0️⃣ BIG SAFE ARC (≈300°)
            // -------------------------
            case 0:
                {
                    float bigArc = 300f;
                    CreateArc(angle, bigArc, safeMaterial, false);
                    break;
                }

            // -------------------------
            // 1️⃣ SAFE → GAP → SAFE
            // -------------------------
            case 1:
                {
                    CreateArc(angle, safeArcAngle, safeMaterial, false);
                    angle += safeArcAngle + gapAngle;

                    CreateArc(angle, safeArcAngle, safeMaterial, false);
                    break;
                }

            // -------------------------
            // 2️⃣ GAP → SAFE → GAP → SAFE
            // -------------------------
            case 2:
                {
                    angle += gapAngle;

                    CreateArc(angle, safeArcAngle, safeMaterial, false);
                    angle += safeArcAngle + gapAngle;

                    CreateArc(angle, safeArcAngle, safeMaterial, false);
                    break;
                }

            // -------------------------
            // 3️⃣ DEADLY → GAP → SAFE
            // -------------------------
            case 3:
                {
                    if (spawnDeadlyArcs && deadlySpawned < deadlyLimit)
                    {
                        CreateArc(angle, deadlyArcAngle, deadlyMaterial, true);
                        deadlySpawned++;
                        angle += deadlyArcAngle + gapAngle;
                    }

                    CreateArc(angle, safeArcAngle, safeMaterial, false);
                    break;
                }

            // -------------------------
            // 4️⃣ MIXED RANDOM SEGMENTS
            // -------------------------
            case 4:
                {
                    float endAngle = startAngle + 360f;

                    while (angle < endAngle - 20f)
                    {
                        int choice = Random.Range(0, 3);

                        // SAFE
                        if (choice == 0)
                        {
                            CreateArc(angle, safeArcAngle, safeMaterial, false);
                            angle += safeArcAngle;
                        }
                        // DEADLY
                        else if (choice == 1 && spawnDeadlyArcs && deadlySpawned < deadlyLimit)
                        {
                            CreateArc(angle, deadlyArcAngle, deadlyMaterial, true);
                            deadlySpawned++;
                            angle += deadlyArcAngle;
                        }
                        // GAP
                        else
                        {
                            angle += gapAngle;
                        }
                    }
                    break;
                }
        }
    }

    // =========================
    // ARC MESH
    // =========================
    void CreateArc(float startAngle, float arcAngle, Material mat, bool deadly)
    {
        int segments = Mathf.Max(1, Mathf.RoundToInt((arcAngle / 60f) * segmentsPer60Deg));
        float step = arcAngle / segments;

        Mesh mesh = new Mesh();
        mesh.name = deadly ? "DeadlyArc" : "SafeArc";

        Vector3[] verts = new Vector3[(segments + 1) * 8];
        int[] tris = new int[segments * 36 + 12]; // +12 for start & end caps

        int v = 0, t = 0;

        // =========================
        // BODY
        // =========================
        for (int i = 0; i <= segments; i++)
        {
            float a = (startAngle + i * step) * Mathf.Deg2Rad;

            Vector3 ot = new Vector3(Mathf.Cos(a) * radius, height / 2f, Mathf.Sin(a) * radius);
            Vector3 it = new Vector3(Mathf.Cos(a) * (radius - width), height / 2f, Mathf.Sin(a) * (radius - width));
            Vector3 ob = ot + Vector3.down * height;
            Vector3 ib = it + Vector3.down * height;

            // innerTop, outerTop, innerBottom, outerBottom (duplicated for normals)
            verts[v++] = it; verts[v++] = ot;
            verts[v++] = ib; verts[v++] = ob;
            verts[v++] = it; verts[v++] = ot;
            verts[v++] = ib; verts[v++] = ob;

            if (i < segments)
            {
                int b = i * 8;

                // Top
                tris[t++] = b; tris[t++] = b + 1; tris[t++] = b + 9;
                tris[t++] = b; tris[t++] = b + 9; tris[t++] = b + 8;

                // Bottom
                tris[t++] = b + 2; tris[t++] = b + 10; tris[t++] = b + 3;
                tris[t++] = b + 3; tris[t++] = b + 10; tris[t++] = b + 11;

                // Inner wall
                tris[t++] = b + 4; tris[t++] = b + 12; tris[t++] = b + 6;
                tris[t++] = b + 6; tris[t++] = b + 12; tris[t++] = b + 14;

                // Outer wall
                tris[t++] = b + 5; tris[t++] = b + 7; tris[t++] = b + 13;
                tris[t++] = b + 7; tris[t++] = b + 15; tris[t++] = b + 13;
            }
        }

        // =========================
        // START CAP (fully closed)
        // =========================
        int s = 0;

        tris[t++] = s + 0; tris[t++] = s + 2; tris[t++] = s + 1;
        tris[t++] = s + 1; tris[t++] = s + 2; tris[t++] = s + 3;

        // =========================
        // END CAP (fully closed)
        // =========================
        int e = segments * 8;

        tris[t++] = e + 1; tris[t++] = e + 2; tris[t++] = e + 0;
        tris[t++] = e + 3; tris[t++] = e + 2; tris[t++] = e + 1;

        // =========================
        // APPLY
        // =========================
        mesh.vertices = verts;
        mesh.triangles = tris;
        
        mesh.RecalculateNormals();
        Vector3[] normals = mesh.normals;

        for (int i = 0; i < verts.Length; i++)
        {
            if (Mathf.Abs(verts[i].y - (height / 2f)) < 0.001f)
            {
                normals[i] = Vector3.up;
            }
        }

        mesh.normals = normals;

        GameObject arc = new GameObject(mesh.name);
        arc.transform.SetParent(transform, false);

        arc.AddComponent<MeshFilter>().mesh = mesh;
        arc.AddComponent<MeshRenderer>().material = mat;
        CreateFlatArcCollider(startAngle, arcAngle, arc);

        if (deadly)
        {
            arc.tag = "Deadly";
        }
        else
            arc.tag = "Safe";

    }

    void InvertColliderMesh(Mesh mesh)
    {
        int[] tris = mesh.triangles;

        for (int i = 0; i < tris.Length; i += 3)
        {
            int temp = tris[i];
            tris[i] = tris[i + 2];
            tris[i + 2] = temp;
        }

        mesh.triangles = tris;
    }


    void CreateFlatArcCollider(float startAngle, float arcAngle, GameObject arc)
    {
        int segments = Mathf.Max(1, Mathf.RoundToInt(arcAngle / 15f));
        float step = arcAngle / segments;

        Vector3[] verts = new Vector3[(segments + 1) * 2];
        int[] tris = new int[segments * 6];

        int v = 0;
        int t = 0;

        for (int i = 0; i <= segments; i++)
        {
            float a = (startAngle + i * step) * Mathf.Deg2Rad;

            Vector3 outer = new Vector3(
                Mathf.Cos(a) * radius,
                height / 2f,
                Mathf.Sin(a) * radius
            );

            Vector3 inner = new Vector3(
                Mathf.Cos(a) * (radius - width),
                height / 2f,
                Mathf.Sin(a) * (radius - width)
            );

            verts[v++] = inner;
            verts[v++] = outer;

            if (i < segments)
            {
                int b = i * 2;

                // quad = 2 triangles
                tris[t++] = b;
                tris[t++] = b + 1;
                tris[t++] = b + 2;

                tris[t++] = b + 1;
                tris[t++] = b + 3;
                tris[t++] = b + 2;
            }
        }

        Mesh colMesh = new Mesh();
        colMesh.name = "FlatArcCollider";
        colMesh.vertices = verts;
        colMesh.triangles = tris;

       
        InvertColliderMesh(colMesh);

        colMesh.RecalculateNormals();
        colMesh.RecalculateBounds();

        GameObject colObj = new GameObject("ArcCollider");
        colObj.transform.SetParent(arc.transform, false); 

        MeshCollider mc = colObj.AddComponent<MeshCollider>();
        mc.sharedMesh = colMesh;
        mc.convex = false;
    }
    void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }
}