using System.Collections.Generic;
using UnityEngine;

public class InstancedBoxRenderer
{
    private readonly Mesh mesh;
    private readonly Material material;

    private const int batchSize = 1023;

    private Matrix4x4[] batchMatrices =
        new Matrix4x4[batchSize];

    private Camera mainCamera;

    public InstancedBoxRenderer(Mesh mesh, Material material)
    {
        this.mesh = mesh;
        this.material = material;

        mainCamera = Camera.main;
    }

    public void Render(List<Matrix4x4> matrices)
    {
        if (matrices.Count == 0) return;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        for (int i = 0; i < matrices.Count; i += batchSize)
        {
            int count = Mathf.Min(
                batchSize, matrices.Count - i);

            for (int j = 0; j < count; j++)
            {
                Matrix4x4 matrix = matrices[i + j];

                if (mainCamera != null)
                {
                    batchMatrices[j] =
                        CameraCullingManager.GetRenderMatrix(
                            matrix, mainCamera);
                }
                else
                {
                    batchMatrices[j] = matrix;
                }
            }

            Graphics.DrawMeshInstanced(
                mesh,
                0,
                material,
                batchMatrices,
                count
            );
        }
    }
}