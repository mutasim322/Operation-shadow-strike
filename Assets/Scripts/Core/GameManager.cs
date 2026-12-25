using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    static bool startImmediately;
    public bool Playing { get; private set; }
    public int Score { get; private set; }
    public int BestScore => PlayerPrefs.GetInt("bestScore", 0);
    public int BestWave => PlayerPrefs.GetInt("bestWave", 0);
    WaveManager waves;
    HUD hud;

    public void Init(PlayerController p, WaveManager w, HUD h)
    {
        waves = w; hud = h;
        p.Game = this;
        p.Health.Died += GameOver;
        p.Health.Damaged += Sfx.Hit;
        if (startImmediately) StartGame(); else hud.ShowStart();
    }

    public void StartGame()
    {
        Playing = true;
        hud.ShowPlaying();
        waves.Begin();
    }

    public void AddScore(int points) => Score += points;

    void GameOver()
    {
        Playing = false;
        PlayerPrefs.SetInt("bestScore", Mathf.Max(BestScore, Score));
        PlayerPrefs.SetInt("bestWave", Mathf.Max(BestWave, waves.Wave));
        PlayerPrefs.Save();
        hud.ShowEnd();
    }

    public void Restart()
    {
        startImmediately = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
