using UnityEngine;

public class Pickup : MonoBehaviour
{
    bool isAmmo;
    PlayerController player;

    public void Init(bool ammo, PlayerController p)
    {
        isAmmo = ammo; player = p;
        var color = ammo ? new Color(0.9f, 0.75f, 0.1f) : Color.white;
        Build.Part(PrimitiveType.Cube, transform, Vector3.zero, Vector3.one * 0.6f, color);
        if (!ammo)
        {
            Build.Part(PrimitiveType.Cube, transform, Vector3.zero, new Vector3(0.62f, 0.4f, 0.14f), Color.red);
            Build.Part(PrimitiveType.Cube, transform, Vector3.zero, new Vector3(0.62f, 0.14f, 0.4f), Color.red);
        }
    }

    void Update()
    {
        transform.Rotate(0, 90 * Time.deltaTime, 0);
        var d = player.transform.position - transform.position;
        d.y = 0;
        if (player.Health.Dead || d.magnitude > 1.2f) return;
        if (isAmmo) player.Weapon.AddAmmo(60); else player.Health.Heal(35);
        Sfx.Pickup();
        Destroy(gameObject);
    }
}
