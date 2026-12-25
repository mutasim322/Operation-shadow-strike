using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    PlayerController player;
    float timer = 6;
    bool ammoNext = true;

    public void Init(PlayerController p) => player = p;

    void Update()
    {
        if (!player.Game || !player.Game.Playing || (timer -= Time.deltaTime) > 0) return;
        timer = 10;
        if (FindObjectsByType<Pickup>(FindObjectsSortMode.None).Length >= 4) return;
        for (int i = 0; i < 20; i++)
        {
            var pos = new Vector3(Random.Range(-21f, 21f), 0.7f, Random.Range(-21f, 21f));
            if (Physics.CheckSphere(pos, 0.5f)) continue;
            var item = new GameObject("Pickup").AddComponent<Pickup>();
            item.transform.position = pos;
            item.Init(ammoNext, player);
            ammoNext = !ammoNext;
            return;
        }
    }
}
