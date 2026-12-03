using UnityEngine;

public static class PyramidMeshBuilder
{
    public static Mesh Build()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices =
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3(0, 0.5f, 0)
        };

        int[] triangles =
        {
            0, 1, 2,
            1, 3, 2,

            0, 4, 1,
            1, 4, 3,
            3, 4, 2,
            2, 4, 0
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}