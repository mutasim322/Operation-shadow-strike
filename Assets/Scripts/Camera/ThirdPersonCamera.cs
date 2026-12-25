using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public float Yaw { get; private set; }
    float pitch = 12;
    Transform target;
    Camera cam;

    public static ThirdPersonCamera Create(Transform target)
    {
        var go = new GameObject("MainCamera") { tag = "MainCamera" };
        var c = go.AddComponent<ThirdPersonCamera>();
        c.target = target;
        c.cam = go.AddComponent<Camera>();
        c.cam.clearFlags = CameraClearFlags.SolidColor;
        c.cam.backgroundColor = new Color(0.55f, 0.75f, 0.92f);
        c.cam.fieldOfView = 65;
        go.AddComponent<AudioListener>();
        return c;
    }

    public void Look(Vector2 delta)
    {
        float k = 180f / Screen.height;
        Yaw += delta.x * k;
        pitch = Mathf.Clamp(pitch - delta.y * k, -25, 50);
    }

    public Vector3 AimPoint()
    {
        var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        // Start beside the player so things behind them are not targeted
        ray.origin = ray.GetPoint(Vector3.Distance(ray.origin, target.position + Vector3.up * 1.5f));
        return Physics.Raycast(ray, out var hit, 100) ? hit.point : ray.GetPoint(100);
    }

    void LateUpdate()
    {
        var rot = Quaternion.Euler(pitch, Yaw, 0);
        var pivot = target.position + Vector3.up * 1.8f + rot * Vector3.right * 0.8f;
        var back = rot * Vector3.back;
        float dist = 4.2f;
        if (Physics.SphereCast(pivot, 0.2f, back, out var hit, dist)) dist = hit.distance;
        transform.SetPositionAndRotation(pivot + back * dist, rot);
    }
}
