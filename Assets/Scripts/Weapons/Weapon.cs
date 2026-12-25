using UnityEngine;

public class Weapon : MonoBehaviour
{
    public const int MagSize = 30;
    public int Ammo { get; private set; } = MagSize;
    public int Reserve { get; private set; } = 120;
    public bool Reloading { get; private set; }
    Transform muzzle;
    float nextShot, reloadDone;

    public void Init(Transform m) => muzzle = m;
    public void AddAmmo(int n) => Reserve += n;

    public void Reload()
    {
        if (Reloading || Ammo == MagSize || Reserve == 0) return;
        Reloading = true;
        reloadDone = Time.time + 1.5f;
        Sfx.Reload();
    }

    void Update()
    {
        if (!Reloading || Time.time < reloadDone) return;
        int n = Mathf.Min(MagSize - Ammo, Reserve);
        Ammo += n; Reserve -= n;
        Reloading = false;
    }

    public void TryFire(Vector3 aim)
    {
        if (Reloading || Time.time < nextShot) return;
        if (Ammo == 0) { Reload(); return; }
        nextShot = Time.time + 0.13f;
        Ammo--;
        // Cast from the chest so the muzzle cannot shoot through cover
        var chest = transform.position + Vector3.up * 1.4f;
        var dir = (aim - chest).normalized;
        var end = chest + dir * 100;
        if (Physics.Raycast(chest, dir, out var hit, 100))
        {
            end = hit.point;
            var enemy = hit.collider.GetComponent<Enemy>();
            if (enemy) { enemy.Health.Damage(25); Sfx.Hit(); }
        }
        Tracer.Spawn(muzzle.position, end);
        Sfx.Shot(0.5f);
    }
}
