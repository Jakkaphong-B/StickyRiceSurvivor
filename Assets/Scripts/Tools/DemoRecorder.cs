using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;

[DefaultExecutionOrder(100)]
public class DemoRecorder : MonoBehaviour
{
    // ===== ค่าที่ตั้งได้ =====
    [SerializeField] private ThongYot thongYotPrefab;
    [SerializeField] private int fps = 30;
    [SerializeField] private float maxSeconds = 75f;
    [SerializeField] private int width = 1920;
    [SerializeField] private int height = 1080;
    [SerializeField] private float speed = 5f;
    [SerializeField] private Vector2 arena = new Vector2(9.5f, 5.2f);

    private string outDir;
    private StickyRice player;
    private Rigidbody2D body;
    private Camera cam;
    private RenderTexture target;
    private Texture2D frame;
    private StreamWriter log;
    private readonly HashSet<Health> watched = new HashSet<Health>();
    private readonly List<MoKaeng> crates = new List<MoKaeng>();
    private int frameIndex;
    private float nextShot;
    private int deathFrame = -1;

    // ===== เปิดเฉพาะตอนสั่ง -demo <โฟลเดอร์> =====
    private void Awake()
    {
        outDir = ReadArg("-demo");
        if (outDir == null)
        {
            Destroy(gameObject);
            return;
        }

        Directory.CreateDirectory(outDir);
        Time.captureFramerate = fps;
        Random.InitState(int.TryParse(ReadArg("-seed"), out int seed) ? seed : 7);
        log = new StreamWriter(Path.Combine(outDir, "events.csv"));
        log.WriteLine("time,event");
    }

    private void Start()
    {
        player = FindFirstObjectByType<StickyRice>();
        body = player.GetComponent<Rigidbody2D>();
        cam = Camera.main;
        target = new RenderTexture(width, height, 24);
        frame = new Texture2D(width, height, TextureFormat.RGB24, false);

        var canvas = FindFirstObjectByType<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 1f;
        canvas.sortingOrder = 100;

        crates.AddRange(FindObjectsByType<MoKaeng>(FindObjectsSortMode.None));
        Enemy.OnAnyEnemyKilled += OnEnemyKilled;
        var health = player.GetComponent<Health>();
        health.OnHealthChanged += (current, max) => Mark(current > 0 ? "player_hurt" : "player_last_hit");
        health.OnDied += OnPlayerDied;
        Mark("game_start");
    }

    private void OnDestroy()
    {
        Enemy.OnAnyEnemyKilled -= OnEnemyKilled;
        log?.Dispose();
    }

    // ===== เดินหลบและยิงอัตโนมัติ =====
    private void FixedUpdate()
    {
        if (player == null || !player.gameObject.activeSelf) return;

        Vector2 pos = body.position;
        Vector2 push = Vector2.zero;
        Transform aim = null;
        float best = float.MaxValue;

        foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            Watch(enemy.GetComponent<Health>());
            Vector2 away = pos - (Vector2)enemy.transform.position;
            float d = away.magnitude;
            if (d < 4f) push += away.normalized * (4f - d);
            if (d < best) { best = d; aim = enemy.transform; }
        }

        if (Time.time > 12f && best > 5f)
        {
            foreach (var crate in crates)
            {
                if (crate == null) continue;
                float d = Vector2.Distance(pos, crate.transform.position);
                if (d < 4f) { best = d; aim = crate.transform; }
            }
        }

        Vector2 orbit = new Vector2(-pos.y, pos.x).normalized * 0.6f - pos * 0.08f;
        Vector2 move = Vector2.ClampMagnitude(push + orbit, 1f);
        Vector2 next = pos + move * speed * Time.fixedDeltaTime;
        next.x = Mathf.Clamp(next.x, -arena.x, arena.x);
        next.y = Mathf.Clamp(next.y, -arena.y, arena.y);
        body.MovePosition(next);

        if (aim != null && thongYotPrefab != null && Time.time >= nextShot)
        {
            Vector2 dir = ((Vector2)aim.position - pos).normalized;
            ThongYot shot = Instantiate(thongYotPrefab, pos + dir * 0.6f, Quaternion.identity);
            shot.Launch(dir);
            nextShot = Time.time + 0.2f;
            Mark("shoot");
        }
    }

    // ===== เก็บภาพทุกเฟรม =====
    private void LateUpdate()
    {
        for (int i = crates.Count - 1; i >= 0; i--)
        {
            if (crates[i] == null)
            {
                crates.RemoveAt(i);
                Mark("mokaeng_break");
            }
        }

        cam.targetTexture = target;
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = target;
        frame.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        RenderTexture.active = null;
        cam.targetTexture = null;
        File.WriteAllBytes(Path.Combine(outDir, $"{frameIndex:D5}.jpg"), frame.EncodeToJPG(92));
        frameIndex++;

        bool timeUp = frameIndex >= maxSeconds * fps;
        bool afterDeath = deathFrame >= 0 && frameIndex - deathFrame >= 4 * fps;
        if (timeUp || afterDeath)
        {
            log.Flush();
            Application.Quit();
        }
    }

    // ===== จดเวลาเหตุการณ์ไว้ใส่เสียงตอนตัดต่อ =====
    private void Watch(Health health)
    {
        if (health == null || !watched.Add(health)) return;
        health.OnHealthChanged += (current, max) => { if (current > 0) Mark("hit"); };
    }

    private void OnEnemyKilled(int score) => Mark("enemy_die");

    private void OnPlayerDied()
    {
        deathFrame = frameIndex;
        Mark("game_over");
    }

    private void Mark(string name)
    {
        log.WriteLine($"{frameIndex / (float)fps:F3},{name}");
    }

    private static string ReadArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
