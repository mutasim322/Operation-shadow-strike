using UnityEngine;

/// The only component in the scene: builds the whole game at runtime.
public class GameBootstrap : MonoBehaviour
{
    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Build.Init();
        ArenaBuilder.Create();
        Sfx.Create();

        var player = PlayerController.Spawn(new Vector3(0, 0.1f, -12));
        var cam = ThirdPersonCamera.Create(player.transform);
        player.Cam = cam;
        var game = new GameObject("Game").AddComponent<GameManager>();
        var waves = game.gameObject.AddComponent<WaveManager>();
        game.gameObject.AddComponent<PickupSpawner>().Init(player);
        waves.Init(game, player);
        game.Init(player, waves, HUD.Create(game, player, cam, waves));
    }
}
