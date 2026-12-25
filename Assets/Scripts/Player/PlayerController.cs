using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Health Health { get; private set; }
    public Weapon Weapon { get; private set; }
    public GameManager Game;
    public ThirdPersonCamera Cam;
    [HideInInspector] public Vector2 MoveInput;
    [HideInInspector] public bool FireHeld;
    CharacterController body;
    float vertical;
    bool jumpQueued;

    public static PlayerController Spawn(Vector3 pos)
    {
        var go = new GameObject("Player") { layer = 2 }; // Ignore Raycast
        go.transform.position = pos;
        var p = go.AddComponent<PlayerController>();
        p.body = go.AddComponent<CharacterController>();
        p.body.height = 1.8f; p.body.radius = 0.4f; p.body.center = new Vector3(0, 0.9f, 0);
        p.Health = go.AddComponent<Health>();
        var muzzle = Build.Soldier(go.transform, new Color(0.2f, 0.4f, 0.18f), new Color(0.13f, 0.25f, 0.11f));
        p.Weapon = go.AddComponent<Weapon>();
        p.Weapon.Init(muzzle);
        return p;
    }

    public void Jump() => jumpQueued = true;

    void Update()
    {
        if (!Game || !Game.Playing) return;
        var input = MoveInput + new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1);
        var yaw = Quaternion.Euler(0, Cam.Yaw, 0);
        var move = yaw * new Vector3(input.x, 0, input.y);
        float speed = input.magnitude > 0.85f ? 7f : 4f; // push the stick fully to run

        if (Input.GetKeyDown(KeyCode.Space)) jumpQueued = true;
        if (body.isGrounded) vertical = jumpQueued ? 7f : -1f;
        jumpQueued = false;
        vertical -= 20f * Time.deltaTime;
        body.Move((move * speed + Vector3.up * vertical) * Time.deltaTime);
        transform.rotation = yaw;

        if (FireHeld || Input.GetKey(KeyCode.F)) Weapon.TryFire(Cam.AimPoint());
        if (Input.GetKeyDown(KeyCode.R)) Weapon.Reload();
    }
}
