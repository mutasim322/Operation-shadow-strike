using UnityEngine;

/// Procedurally generated sounds; no external files.
public static class Sfx
{
    static AudioSource source;
    static AudioClip shot, hit, pickup, reload;

    public static void Create()
    {
        source = new GameObject("Sfx").AddComponent<AudioSource>();
        shot = Make("shot", 0.15f, (t, d) => Random.Range(-1f, 1f) * Mathf.Exp(-t * 30));
        hit = Make("hit", 0.12f, (t, d) => Mathf.Sin(2 * Mathf.PI * 160 * t) * (1 - t / d));
        pickup = Make("pickup", 0.25f, (t, d) => Mathf.Sin(2 * Mathf.PI * (500 + 1500 * t) * t) * (1 - t / d));
        reload = Make("reload", 0.3f, (t, d) => (t < 0.04f || t > 0.24f) ? Random.Range(-0.6f, 0.6f) : 0);
    }

    static AudioClip Make(string name, float dur, System.Func<float, float, float> wave)
    {
        const int rate = 22050;
        var data = new float[(int)(rate * dur)];
        for (int i = 0; i < data.Length; i++) data[i] = wave(i / (float)rate, dur);
        var clip = AudioClip.Create(name, data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static void Shot(float volume) => source.PlayOneShot(shot, volume);
    public static void Hit() => source.PlayOneShot(hit, 0.6f);
    public static void Pickup() => source.PlayOneShot(pickup, 0.6f);
    public static void Reload() => source.PlayOneShot(reload, 0.5f);
}
