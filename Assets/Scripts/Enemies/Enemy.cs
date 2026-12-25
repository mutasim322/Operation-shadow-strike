using UnityEngine;

/// Chase, sometimes take cover behind crates, shoot when close.
public class Enemy : MonoBehaviour
{
    public Health Health { get; private set; }
    CharacterController body;
    PlayerController player;
    Transform muzzle;
    float speed, accuracy, nextShot, nextDecision, coverUntil, fall, stuck, detour, deathYaw;
    Vector3 coverPoint;

    public static Enemy Spawn(Vector3 pos, int wave, PlayerController player)
    {
        var go = new GameObject("Enemy");
        go.transform.position = pos;
        var e = go.AddComponent<Enemy>();
        e.body = go.AddComponent<CharacterController>();
        e.body.height = 1.8f; e.body.radius = 0.4f; e.body.center = new Vector3(0, 0.9f, 0);
        e.Health = go.AddComponent<Health>();
        e.Health.Set(75 + wave * 5);
        e.muzzle = Build.Soldier(go.transform, new Color(0.6f, 0.22f, 0.15f), new Color(0.2f, 0.1f, 0.08f));
        e.player = player;
        e.speed = Mathf.Min(2.6f + wave * 0.25f, 6f);
        e.accuracy = Mathf.Min(0.25f + wave * 0.06f, 0.8f);
        e.nextShot = Time.time + 1.5f;
        e.Health.Died += e.OnDeath;
        return e;
    }

    void OnDeath()
    {
        body.enabled = false;
        deathYaw = transform.eulerAngles.y;
        player.Game.AddScore(100);
    }

    void Update()
    {
        if (Health.Dead) { Fall(); return; }
        if (!player.Game.Playing) return;
        var toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0;
        float dist = toPlayer.magnitude;
        var eye = transform.position + Vector3.up * 1.5f;
        var target = player.transform.position + Vector3.up * 1.1f;
        // Player is on Ignore Raycast, so any hit means something blocks the view
        bool sees = dist < 22 && !Physics.Linecast(eye, target);

        if (Time.time > nextDecision)
        {
            nextDecision = Time.time + Random.Range(4f, 7f);
            if (Random.value < 0.4f) PickCover();
        }

        var move = Vector3.zero;
        if (Time.time < coverUntil)
        {
            var d = coverPoint - transform.position; d.y = 0;
            if (d.magnitude > 0.6f) move = d.normalized;
        }
        else if (!sees || dist > 10) move = toPlayer.normalized;

        if (move != Vector3.zero) Walk(move);
        else body.Move(Vector3.down * 5 * Time.deltaTime);

        var look = sees || move == Vector3.zero ? toPlayer : move;
        if (look != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 10 * Time.deltaTime);

        if (sees && Time.time >= nextShot) Shoot(target);
    }

    void Walk(Vector3 dir)
    {
        var chest = transform.position + Vector3.up * 0.8f;
        if (stuck > 0.4f) { detour = Random.value < 0.5f ? 90 : -90; stuck = -0.6f; }
        if (stuck < 0) dir = Quaternion.Euler(0, detour, 0) * dir;
        else if (Physics.Raycast(chest, dir, out var hit, 1.3f) && !hit.collider.GetComponent<Enemy>())
            dir = Vector3.ProjectOnPlane(dir, hit.normal).normalized + hit.normal * 0.3f;
        var before = transform.position;
        body.Move((dir.normalized * speed + Vector3.down * 5) * Time.deltaTime);
        var moved = transform.position - before; moved.y = 0;
        if (stuck < 0) stuck = Mathf.Min(0, stuck + Time.deltaTime);
        else stuck = moved.magnitude < speed * Time.deltaTime * 0.3f ? stuck + Time.deltaTime : 0;
    }

    void PickCover()
    {
        Transform best = null;
        float bestDist = 14;
        foreach (var c in ArenaBuilder.Covers)
        {
            float d = Vector3.Distance(c.position, transform.position);
            if (d < bestDist) { bestDist = d; best = c; }
        }
        if (!best) return;
        var away = best.position - player.transform.position; away.y = 0;
        coverPoint = best.position + away.normalized * 2f;
        coverUntil = Time.time + Random.Range(2.5f, 4f);
    }

    void Shoot(Vector3 target)
    {
        nextShot = Time.time + Random.Range(1f, 1.8f) - accuracy * 0.5f;
        bool hits = Random.value < accuracy;
        Tracer.Spawn(muzzle.position, hits ? target : target + Random.onUnitSphere * 1.5f);
        Sfx.Shot(0.2f);
        if (hits) player.Health.Damage(7);
    }

    void Fall()
    {
        if (fall >= 1) return;
        fall = Mathf.Min(1, fall + Time.deltaTime * 3);
        transform.rotation = Quaternion.Euler(-90 * fall, deathYaw, 0);
        if (fall >= 1) Destroy(gameObject, 3);
    }
}
