using UnityEngine;

[ExecuteInEditMode]
public class GLBMeshDrawer : MonoBehaviour
{
    [Header("Assign an Unlit material for OpenGL drawing")]
    public Material glMaterial;

    private MeshFilter meshFilter;
    private SkinnedMeshRenderer skinnedMeshRenderer;
    private Mesh bakedMesh;

    private Vector3[] vertices;
    private int[] triangles;
    private Color[] colors;

    void Start()
    {
        SetupMesh();
    }

    void OnValidate()
    {
        SetupMesh();
    }

    private void SetupMesh()
    {
        // Try MeshFilter first
        meshFilter = GetComponentInChildren<MeshFilter>();
        skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

        if (meshFilter == null && skinnedMeshRenderer == null)
        {
            Debug.LogWarning($"[{name}] No MeshFilter or SkinnedMeshRenderer found in this object or children!");
            return;
        }

        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            // Disable MeshRenderer so only GL drawing shows
            MeshRenderer mr = meshFilter.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = false;

            Mesh mesh = meshFilter.sharedMesh;
            ExtractMeshData(mesh);
        }

        if (skinnedMeshRenderer != null)
        {
            // Prepare a mesh for baking animated geometry
            bakedMesh = new Mesh();
        }
    }

    private void ExtractMeshData(Mesh mesh)
    {
        if (mesh == null) return;

        vertices = mesh.vertices;
        triangles = mesh.triangles;

        if (mesh.colors != null && mesh.colors.Length == mesh.vertexCount)
        {
            colors = mesh.colors;
            Debug.Log($"[{name}] ? Imported vertex colors found: {colors.Length}");

            for (int i = 0; i < Mathf.Min(10, colors.Length); i++)
                Debug.Log($"Vertex {i} color: {colors[i]}");
        }
        else
        {
            colors = new Color[mesh.vertexCount];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            Debug.LogWarning($"[{name}] ? No vertex colors found! Defaulting to white.");
        }

        Debug.Log($"[{name}] Mesh ready for GL drawing: {vertices.Length} vertices, {triangles.Length / 3} triangles");
    }

    void Update()
    {
        // If the cat is animated, bake mesh each frame
        if (skinnedMeshRenderer != null)
        {
            skinnedMeshRenderer.BakeMesh(bakedMesh);
            ExtractMeshData(bakedMesh);
        }
    }

    void OnRenderObject()
    {
        if (glMaterial == null || vertices == null || triangles == null) return;

        glMaterial.SetPass(0);

        GL.PushMatrix();
        GL.MultMatrix(transform.localToWorldMatrix);

        GL.Begin(GL.TRIANGLES);
        for (int i = 0; i < triangles.Length; i++)
        {
            int idx = triangles[i];
            GL.Color(colors[idx]);
            GL.Vertex(vertices[idx]);
        }
        GL.End();

        GL.PopMatrix();
    }
}
