using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    GameManager game;
    PlayerController player;
    WaveManager waves;
    Joystick stick;
    GameObject controls, start, end;
    Text health, ammo, info, banner, result;

    public static HUD Create(GameManager game, PlayerController player, ThirdPersonCamera cam, WaveManager waves)
    {
        var go = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.matchWidthOrHeight = 1;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        var h = go.AddComponent<HUD>();
        h.game = game; h.player = player; h.waves = waves;
        h.BuildUI(cam);
        return h;
    }

    void BuildUI(ThirdPersonCamera cam)
    {
        controls = Panel(transform, Color.clear, false);
        var c = controls.transform;
        var look = Box(c, new Vector2(0.5f, 0), Vector2.one, Vector2.zero, Vector2.zero, Color.clear);
        look.AddComponent<DragArea>().Dragged = cam.Look;

        var pad = Box(c, Vector2.zero, Vector2.zero, new Vector2(230, 230), new Vector2(300, 300), new Color(0, 0, 0, 0.35f));
        stick = pad.AddComponent<Joystick>();
        var mid = Vector2.one * 0.5f;
        var knob = Box(pad.transform, mid, mid, Vector2.zero, new Vector2(120, 120), new Color(1, 1, 1, 0.6f));
        knob.GetComponent<Image>().raycastTarget = false;
        stick.Knob = (RectTransform)knob.transform;

        var fire = Hold(c, "FIRE", new Vector2(-220, 230), 220, v => player.FireHeld = v);
        fire.AddComponent<DragArea>().Dragged = cam.Look; // aim while firing
        Hold(c, "JUMP", new Vector2(-460, 140), 160, v => { if (v) player.Jump(); });
        Hold(c, "RELOAD", new Vector2(-180, 470), 160, v => { if (v) player.Weapon.Reload(); });

        health = Label(c, new Vector2(0, 1), new Vector2(230, -50), 40);
        ammo = Label(c, Vector2.one, new Vector2(-230, -50), 40);
        info = Label(c, new Vector2(0.5f, 1), new Vector2(0, -50), 36);
        banner = Label(c, mid, new Vector2(0, 220), 56);
        Label(c, mid, Vector2.zero, 44).text = "+";

        start = Menu("OPERATION SHADOW STRIKE", "START", game.StartGame, out var best);
        best.text = $"Best score: {game.BestScore}   Best wave: {game.BestWave}";
        end = Menu("MISSION FAILED", "PLAY AGAIN", game.Restart, out result);
    }

    public void ShowStart() => Show(start);
    public void ShowPlaying() => Show(controls);

    public void ShowEnd()
    {
        result.text = $"Score: {game.Score}   Wave: {waves.Wave}\nBest score: {game.BestScore}   Best wave: {game.BestWave}";
        Show(end);
    }

    void Show(GameObject panel)
    {
        foreach (var p in new[] { controls, start, end }) p.SetActive(p == panel);
    }

    void Update()
    {
        if (!game.Playing) { player.MoveInput = Vector2.zero; return; }
        player.MoveInput = stick.Value;
        var w = player.Weapon;
        health.text = $"HEALTH {Mathf.CeilToInt(player.Health.Current)}";
        ammo.text = w.Reloading ? "RELOADING..." : $"AMMO {w.Ammo} / {w.Reserve}";
        info.text = $"WAVE {waves.Wave}   SCORE {game.Score}   ENEMIES {waves.Alive}";
        banner.text = waves.BreakLeft > 0 ? $"Wave {waves.Wave + 1} in {Mathf.CeilToInt(waves.BreakLeft)}" : "";
    }

    static GameObject Box(Transform parent, Vector2 min, Vector2 max, Vector2 pos, Vector2 size, Color color)
    {
        var go = new GameObject("Box", typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = min; rt.anchorMax = max;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        go.GetComponent<Image>().color = color;
        return go;
    }

    static GameObject Panel(Transform parent, Color color, bool blocks)
    {
        var go = Box(parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, color);
        go.GetComponent<Image>().raycastTarget = blocks;
        return go;
    }

    static Text Label(Transform parent, Vector2 anchor, Vector2 pos, int size)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text), typeof(Outline));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(1000, 160);
        var t = go.GetComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.raycastTarget = false;
        return t;
    }

    static GameObject Hold(Transform parent, string text, Vector2 pos, float size, Action<bool> changed)
    {
        var corner = new Vector2(1, 0);
        var go = Box(parent, corner, corner, pos, Vector2.one * size, new Color(0, 0, 0, 0.45f));
        go.AddComponent<HoldButton>().Changed = changed;
        Label(go.transform, Vector2.one * 0.5f, Vector2.zero, 32).text = text;
        return go;
    }

    GameObject Menu(string title, string button, Action click, out Text sub)
    {
        var mid = Vector2.one * 0.5f;
        var panel = Panel(transform, new Color(0.1f, 0.07f, 0.03f, 0.85f), true);
        Label(panel.transform, mid, new Vector2(0, 220), 70).text = title;
        sub = Label(panel.transform, mid, new Vector2(0, 50), 40);
        var b = Box(panel.transform, mid, mid, new Vector2(0, -170), new Vector2(420, 130), new Color(0.25f, 0.45f, 0.2f));
        b.AddComponent<Button>().onClick.AddListener(() => click());
        Label(b.transform, mid, Vector2.zero, 48).text = button;
        return panel;
    }
}
