using System.Collections.Generic;
using UnityEngine;

/// Helpers that create primitives, materials and soldier models.
public static class Build
{
    static Material lit, unlit;
    static readonly Dictionary<Color, Material> cache = new Dictionary<Color, Material>();

    public static void Init()
    {
        cache.Clear();
        lit = Resources.Load<Material>("Lit");
        unlit = Resources.Load<Material>("Unlit");
    }

    public static Material Mat(Color c, bool glow = false)
    {
        if (glow) return new Material(unlit) { color = c };
        if (!cache.TryGetValue(c, out var m)) cache[c] = m = new Material(lit) { color = c };
        return m;
    }

    public static GameObject Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color color, bool solid = false)
    {
        var go = GameObject.CreatePrimitive(type);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = Mat(color);
        if (!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    /// Capsule soldier with helmet and rifle. Returns the muzzle transform.
    public static Transform Soldier(Transform root, Color uniform, Color helmet)
    {
        Part(PrimitiveType.Capsule, root, new Vector3(0, 0.9f, 0), new Vector3(0.75f, 0.9f, 0.75f), uniform);
        Part(PrimitiveType.Sphere, root, new Vector3(0, 1.68f, 0), new Vector3(0.68f, 0.42f, 0.68f), helmet);
        Part(PrimitiveType.Cube, root, new Vector3(0, 1.45f, 0.32f), new Vector3(0.38f, 0.1f, 0.1f), Color.black);
        var gun = new Color(0.12f, 0.12f, 0.12f);
        Part(PrimitiveType.Cube, root, new Vector3(0.36f, 1.05f, 0.35f), new Vector3(0.12f, 0.18f, 0.7f), gun);
        Part(PrimitiveType.Cube, root, new Vector3(0.36f, 0.9f, 0.3f), new Vector3(0.08f, 0.22f, 0.12f), gun);
        var muzzle = new GameObject("Muzzle").transform;
        muzzle.SetParent(root, false);
        muzzle.localPosition = new Vector3(0.36f, 1.08f, 0.75f);
        return muzzle;
    }
}
