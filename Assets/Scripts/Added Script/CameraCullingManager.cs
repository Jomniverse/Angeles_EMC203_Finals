using UnityEngine;

public static class CameraCullingManager
{
    public static bool IsWithinCameraRange(
        Camera camera, Vector3 position, float radius)
    {
        Vector3 direction =
            position - camera.transform.position;

        float forward = Vector3.Dot(
            camera.transform.forward, direction);

        float right = Vector3.Dot(
            camera.transform.right, direction);

        float up = Vector3.Dot(
            camera.transform.up, direction);

        if (forward + radius < camera.nearClipPlane ||
            forward - radius > camera.farClipPlane)
        {
            return false;
        }

        float verticalRange;

        if (camera.orthographic)
        {
            verticalRange = camera.orthographicSize;
        }
        else
        {
            verticalRange = Mathf.Max(0f, forward + radius) *
                Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        }

        float horizontalRange = verticalRange * camera.aspect;

        if (Mathf.Abs(right) > horizontalRange + radius)
        {
            return false;
        }

        if (Mathf.Abs(up) > verticalRange + radius)
        {
            return false;
        }

        return true;
    }

    public static Matrix4x4 GetRenderMatrix(
        Matrix4x4 matrix, Camera camera)
    {
        Vector3 position = matrix.GetColumn(3);

        Vector3 scale = new Vector3(
            ((Vector3)matrix.GetColumn(0)).magnitude,
            ((Vector3)matrix.GetColumn(1)).magnitude,
            ((Vector3)matrix.GetColumn(2)).magnitude
        );

        float radius = scale.magnitude * 0.5f;

        if (IsWithinCameraRange(camera, position, radius))
        {
            return matrix;
        }

        return Matrix4x4.TRS(
            position,
            Quaternion.identity,
            Vector3.zero
        );
    }
}