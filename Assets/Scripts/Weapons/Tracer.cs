using UnityEngine;

/// Shot line plus muzzle flash, removed after a few frames.
public static class Tracer
{
    static Material material;

    public static void Spawn(Vector3 from, Vector3 to)
    {
        var color = new Color(1f, 0.85f, 0.3f);
        if (!material) material = Build.Mat(color, true);
        var go = new GameObject("Tracer");
        var line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = material;
        line.startWidth = 0.05f;
        line.endWidth = 0.02f;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        var flash = Build.Part(PrimitiveType.Sphere, go.transform, from, Vector3.one * 0.25f, color);
        flash.GetComponent<Renderer>().sharedMaterial = material;
        var light = flash.AddComponent<Light>();
        light.color = color;
        light.range = 4;
        Object.Destroy(go, 0.05f);
    }
}
