using System.Collections.Generic;
using UnityEngine;

/// Enclosed desert base: ground, walls, towers, cover crates and lighting.
public static class ArenaBuilder
{
    public const float Half = 25f;
    public static readonly List<Transform> Covers = new List<Transform>();

    public static void Create()
    {
        Covers.Clear();
        var root = new GameObject("Arena").transform;
        var sand = new Color(0.82f, 0.68f, 0.43f);
        var wall = new Color(0.6f, 0.47f, 0.3f);
        var wood = new Color(0.45f, 0.28f, 0.12f);
        Box(root, new Vector3(0, -0.5f, 0), new Vector3(Half * 2, 1, Half * 2), sand);
        for (int s = -1; s <= 1; s += 2)
        {
            Box(root, new Vector3(s * Half, 2, 0), new Vector3(1, 4, Half * 2 + 1), wall);
            Box(root, new Vector3(0, 2, s * Half), new Vector3(Half * 2 + 1, 4, 1), wall);
            for (int t = -1; t <= 1; t += 2)
                Box(root, new Vector3(s * Half, 3, t * Half), new Vector3(4, 6, 4), wall * 0.8f);
        }
        float[,] spots = { {-14,-8}, {-6,-2}, {7,-6}, {15,-12}, {-16,9}, {-3,10}, {9,7}, {16,14}, {1,1}, {-10,18} };
        for (int i = 0; i < spots.GetLength(0); i++)
        {
            var size = new Vector3(i % 2 == 0 ? 3.2f : 2f, 1.5f, 1.6f);
            Covers.Add(Box(root, new Vector3(spots[i, 0], 0.75f, spots[i, 1]), size, wood).transform);
        }
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.93f, 0.8f);
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.55f, 0.5f, 0.45f);
    }

    static GameObject Box(Transform root, Vector3 pos, Vector3 size, Color c) =>
        Build.Part(PrimitiveType.Cube, root, pos, size, c, true);
}
