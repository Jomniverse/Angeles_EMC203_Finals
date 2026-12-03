using UnityEngine;

public static class CubeMeshBuilder
{
    public static Mesh Build()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices =
        {
            new(-0.5f, -0.5f, -0.5f),
            new( 0.5f, -0.5f, -0.5f),
            new( 0.5f,  0.5f, -0.5f),
            new(-0.5f,  0.5f, -0.5f),

            new(-0.5f, -0.5f,  0.5f),
            new( 0.5f, -0.5f,  0.5f),
            new( 0.5f,  0.5f,  0.5f),
            new(-0.5f,  0.5f,  0.5f)
        };

        int[] triangles =
        {
            0, 2, 1, 0, 3, 2, // Front
            4, 5, 6, 4, 6, 7, // Back
            0, 4, 7, 0, 7, 3, // Left
            1, 2, 6, 1, 6, 5, // Right
            3, 7, 6, 3, 6, 2, // Top
            0, 1, 5, 0, 5, 4  // Bottom
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}