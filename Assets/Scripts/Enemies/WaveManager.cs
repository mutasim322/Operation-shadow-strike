using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public int Wave { get; private set; }
    public float BreakLeft { get; private set; }
    public int Alive => enemies.Count;
    readonly List<Enemy> enemies = new List<Enemy>();
    GameManager game;
    PlayerController player;
    int toSpawn;
    float spawnTimer;

    public void Init(GameManager g, PlayerController p) { game = g; player = p; }
    public void Begin() => BreakLeft = 3;

    void Update()
    {
        if (!game.Playing) return;
        enemies.RemoveAll(e => !e || e.Health.Dead);
        if (BreakLeft > 0)
        {
            BreakLeft -= Time.deltaTime;
            if (BreakLeft <= 0) { Wave++; toSpawn = 2 + Wave * 2; }
            return;
        }
        if (toSpawn > 0 && enemies.Count < 12 && (spawnTimer -= Time.deltaTime) <= 0)
        {
            spawnTimer = 0.8f;
            toSpawn--;
            enemies.Add(Enemy.Spawn(SpawnPoint(), Wave, player));
        }
        if (toSpawn == 0 && enemies.Count == 0)
        {
            game.AddScore(Wave * 250);
            BreakLeft = 5;
        }
    }

    Vector3 SpawnPoint()
    {
        var best = Vector3.zero;
        for (int i = 0; i < 10; i++)
        {
            float along = Random.Range(-20f, 20f), edge = Random.value < 0.5f ? -22 : 22;
            best = Random.value < 0.5f ? new Vector3(along, 0.1f, edge) : new Vector3(edge, 0.1f, along);
            if (Vector3.Distance(best, player.transform.position) > 18) break;
        }
        return best;
    }
}
