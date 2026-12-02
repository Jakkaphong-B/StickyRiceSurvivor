// Editor-only tool: builds the prefabs, the scene and the Windows .exe in one go.
// Not part of the game code that is presented.
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class GameBuilder
{
    const string SpriteDir = "Assets/Sprites";
    const string PrefabDir = "Assets/Prefabs";
    const string ScenePath = "Assets/Scenes/Main.unity";
    const float SpritePixelsPerUnit = 256f;
    const float LeafPixelsPerUnit = 64f;
    const string AudioDir = "Assets/Audio";

    [MenuItem("Sticky Rice Survivor/Build Everything")]
    public static void BuildAll()
    {
        AssetDatabase.Refresh();
        Directory.CreateDirectory(PrefabDir);
        Directory.CreateDirectory("Assets/Scenes");

        var s = new Sprites
        {
            stickyRice = ImportSprite("sticky_rice"), khanomChan = ImportSprite("khanom_chan"), chorMuang = ImportSprite("chor_muang"),
            bigKhanomChan = ImportSprite("big_khanom_chan"), moKaeng = ImportSprite("mo_kaeng"), thongYot = ImportSprite("thong_yot"),
            white = ImportSprite("white", 32f), leaf = ImportSprite("banana_leaf", LeafPixelsPerUnit, true),
        };

        audio = new Clips
        {
            shoot = ImportAudio("shoot"), hit = ImportAudio("hit"), enemyDie = ImportAudio("enemy_die"),
            mokaengBreak = ImportAudio("mokaeng_break"), playerHurt = ImportAudio("player_hurt"),
            gameStart = ImportAudio("game_start"), gameOver = ImportAudio("game_over"), music = ImportAudio("music_loop", true),
        };

        // ----- prefabs -----
        ThongYot thongYot = SavePrefab(MakeThongYot(s.thongYot), "ThongYot").GetComponent<ThongYot>();
        KhanomChan khanomChan = SavePrefab(MakeEnemy<KhanomChan>("KhanomChan", s.khanomChan, 1f, 2, 2.2f, 1, 1f), "KhanomChan").GetComponent<KhanomChan>();
        ChorMuang chorMuang = SavePrefab(MakeEnemy<ChorMuang>("ChorMuang", s.chorMuang, 1f, 1, 3.2f, 2, 0.6f), "ChorMuang").GetComponent<ChorMuang>();
        GameObject bigGo = MakeEnemy<BigKhanomChan>("BigKhanomChan", s.bigKhanomChan, 1.8f, 8, 1.8f, 5, 4f);
        SetRef(bigGo.GetComponent<BigKhanomChan>(), "smallKhanomChanPrefab", khanomChan);
        BigKhanomChan bigKhanomChan = SavePrefab(bigGo, "BigKhanomChan").GetComponent<BigKhanomChan>();
        GameObject moKaengPrefab = SavePrefab(MakeMoKaeng(s.moKaeng), "MoKaeng");
        GameObject playerPrefab = SavePrefab(MakePlayer(s.stickyRice, thongYot), "StickyRice");

        // ----- scene -----
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.10f, 0.20f, 0.12f);
        camGo.transform.position = new Vector3(0, 0, -10);
        camGo.AddComponent<AudioListener>();

        var ground = new GameObject("Ground");
        var gsr = ground.AddComponent<SpriteRenderer>();
        gsr.sprite = s.leaf;
        gsr.drawMode = SpriteDrawMode.Tiled;
        gsr.size = new Vector2(24f, 14f);
        gsr.sortingOrder = -10;

        var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        player.transform.position = Vector3.zero;

        foreach (var pos in new[] { new Vector2(-5f, 2.6f), new Vector2(5f, -2.6f), new Vector2(-4.5f, -3f), new Vector2(4.5f, 3f) })
        {
            var c = (GameObject)PrefabUtility.InstantiatePrefab(moKaengPrefab);
            c.transform.position = pos;
        }

        var spawner = new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
        var so = new SerializedObject(spawner);
        var arr = so.FindProperty("enemyPrefabs");
        khanomChan = AssetDatabase.LoadAssetAtPath<KhanomChan>($"{PrefabDir}/KhanomChan.prefab");
        chorMuang = AssetDatabase.LoadAssetAtPath<ChorMuang>($"{PrefabDir}/ChorMuang.prefab");
        bigKhanomChan = AssetDatabase.LoadAssetAtPath<BigKhanomChan>($"{PrefabDir}/BigKhanomChan.prefab");
        Enemy[] pool = { khanomChan, khanomChan, khanomChan, chorMuang, chorMuang, bigKhanomChan };
        arr.arraySize = pool.Length;
        for (int i = 0; i < pool.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = pool[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        BuildUI(player.GetComponent<Health>(), s.white);

        var gameAudio = new GameObject("GameAudio").AddComponent<GameAudio>();
        SetRef(gameAudio, "playerHealth", player.GetComponent<Health>());
        SetRef(gameAudio, "music", audio.music);
        SetRef(gameAudio, "startJingle", audio.gameStart);
        SetRef(gameAudio, "enemyDie", audio.enemyDie);
        SetRef(gameAudio, "playerHurt", audio.playerHurt);
        SetRef(gameAudio, "gameOver", audio.gameOver);

        var demo = new GameObject("DemoRecorder").AddComponent<DemoRecorder>();
        SetRef(demo, "thongYotPrefab", AssetDatabase.LoadAssetAtPath<ThongYot>($"{PrefabDir}/ThongYot.prefab"));

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        // ----- player settings -----
        PlayerSettings.companyName = "GI161";
        PlayerSettings.productName = "Sticky Rice Survivor";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SplashScreen.show = false;
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>($"{SpriteDir}/sticky_rice.png");
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        AssetDatabase.SaveAssets();

        // ----- build -----
        string outDir = Environment.GetEnvironmentVariable("GAME_BUILD_DIR");
        if (string.IsNullOrEmpty(outDir)) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../final_project/StickyRiceSurvivor_Game"));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = Path.Combine(outDir, "StickyRiceSurvivor.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        });
        Debug.Log($"BUILD RESULT: {report.summary.result}  errors={report.summary.totalErrors}  size={report.summary.totalSize}  path={outDir}");
        if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }

    class Sprites { public Sprite stickyRice, khanomChan, chorMuang, bigKhanomChan, moKaeng, thongYot, white, leaf; }
    class Clips { public AudioClip shoot, hit, enemyDie, mokaengBreak, playerHurt, gameStart, gameOver, music; }
    static Clips audio;

    static AudioClip ImportAudio(string name, bool music = false)
    {
        string path = $"{AudioDir}/{name}.wav";
        var imp = (AudioImporter)AssetImporter.GetAtPath(path);
        var settings = imp.defaultSampleSettings;
        settings.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = AudioCompressionFormat.Vorbis;
        settings.quality = music ? 0.6f : 0.8f;
        imp.defaultSampleSettings = settings;
        imp.forceToMono = !music;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    static Sprite ImportSprite(string name, float pixelsPerUnit = SpritePixelsPerUnit, bool tiled = false)
    {
        string path = $"{SpriteDir}/{name}.png";
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = pixelsPerUnit;
        imp.filterMode = FilterMode.Bilinear;
        imp.alphaIsTransparency = true;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = name != "white";
        imp.wrapMode = tiled ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        var settings = new TextureImporterSettings();
        imp.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        imp.SetTextureSettings(settings);
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static GameObject SavePrefab(GameObject go, string name)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static void SetFloat(Object o, string field, float v) { var so = new SerializedObject(o); so.FindProperty(field).floatValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }
    static void SetInt(Object o, string field, int v) { var so = new SerializedObject(o); so.FindProperty(field).intValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }
    static void SetRef(Object o, string field, Object v) { var so = new SerializedObject(o); so.FindProperty(field).objectReferenceValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }
    static void SetEnum(Object o, string field, int v) { var so = new SerializedObject(o); so.FindProperty(field).enumValueIndex = v; so.ApplyModifiedPropertiesWithoutUndo(); }

    static Rigidbody2D AddBody(GameObject go, float mass)
    {
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.mass = mass;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        return rb;
    }

    static GameObject MakeEnemy<T>(string name, Sprite sprite, float scale, int hp, float speed, int score, float mass) where T : Enemy
    {
        var go = new GameObject(name);
        go.transform.localScale = Vector3.one * scale;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;
        AddBody(go, mass);
        go.AddComponent<CircleCollider2D>().radius = 0.4f;
        SetInt(go.AddComponent<Health>(), "maxHp", hp);
        SetRef(go.AddComponent<HitSound>(), "clip", audio.hit);
        var e = go.AddComponent<T>();
        SetFloat(e, "speed", speed);
        SetInt(e, "score", score);
        return go;
    }

    static GameObject MakeThongYot(Sprite sprite)
    {
        var go = new GameObject("ThongYot");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;
        var rb = AddBody(go, 0.1f);
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.2f;
        col.isTrigger = true;
        go.AddComponent<ThongYot>();
        SetRef(go.AddComponent<PlaySound>(), "clip", audio.shoot);
        return go;
    }

    static GameObject MakeMoKaeng(Sprite sprite)
    {
        var go = new GameObject("MoKaeng");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;
        go.AddComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.9f);
        go.AddComponent<MoKaeng>();
        var breakSound = go.AddComponent<PlaySound>();
        SetRef(breakSound, "clip", audio.mokaengBreak);
        SetEnum(breakSound, "when", (int)PlaySound.When.Destroyed);
        SetFloat(breakSound, "pitchRange", 0.04f);
        return go;
    }

    static GameObject MakePlayer(Sprite sprite, ThongYot thongYot)
    {
        var go = new GameObject("StickyRice");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 3;
        AddBody(go, 5f);
        go.AddComponent<CircleCollider2D>().radius = 0.4f;
        SetInt(go.AddComponent<Health>(), "maxHp", 5);
        var p = go.AddComponent<StickyRice>();
        SetRef(p, "thongYotPrefab", thongYot);
        return go;
    }

    // ----- web build -----
    [MenuItem("Sticky Rice Survivor/Build WebGL")]
    public static void BuildWebGL()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.template = "APPLICATION:Minimal";
        PlayerSettings.defaultWebScreenWidth = 960;
        PlayerSettings.defaultWebScreenHeight = 540;
        AssetDatabase.SaveAssets();

        string outDir = Environment.GetEnvironmentVariable("WEB_BUILD_DIR");
        if (string.IsNullOrEmpty(outDir)) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../final_project/StickyRiceSurvivor_WebGL"));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        });
        Debug.Log($"WEBGL RESULT: {report.summary.result}  errors={report.summary.totalErrors}  size={report.summary.totalSize}  path={outDir}");
        if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }

    // ----- screenshots -----
    [MenuItem("Sticky Rice Survivor/Save Screenshots")]
    public static void SaveScreenshots()
    {
        string outDir = Environment.GetEnvironmentVariable("SHOT_DIR");
        if (string.IsNullOrEmpty(outDir)) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../final_project/docs_src/img"));
        Directory.CreateDirectory(outDir);
        EditorSceneManager.OpenScene(ScenePath);

        Place("KhanomChan", new Vector2(-6f, 1.6f), new Vector2(-3.4f, -2.4f), new Vector2(6.8f, -0.8f), new Vector2(1.5f, -4.2f));
        Place("ChorMuang", new Vector2(3.2f, 2.6f), new Vector2(-1.8f, 3.8f));
        Place("BigKhanomChan", new Vector2(6.4f, 3.2f));
        Place("ThongYot", new Vector2(-1.21f, 0.32f), new Vector2(-2.32f, 0.62f), new Vector2(-3.43f, 0.92f));

        var hp = GameObject.Find("HpFill").GetComponent<Image>();
        var score = GameObject.Find("ScoreText").GetComponent<Text>();
        var panel = GameObject.Find("GameOverPanel");
        var final = panel.transform.Find("FinalScore").GetComponent<Text>();

        hp.fillAmount = 0.6f;
        score.text = "SCORE: 24";
        panel.SetActive(false);
        Shoot(Path.Combine(outDir, "gameplay.png"));

        hp.fillAmount = 0f;
        score.text = final.text = "SCORE: 57";
        GameObject.Find("StickyRice").SetActive(false);
        panel.SetActive(true);
        Shoot(Path.Combine(outDir, "gameover.png"));
        Debug.Log($"SCREENSHOTS SAVED: {outDir}");
    }

    static void Place(string prefab, params Vector2[] positions)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/{prefab}.prefab");
        foreach (var pos in positions)
            ((GameObject)PrefabUtility.InstantiatePrefab(asset)).transform.position = pos;
    }

    static void Shoot(string path)
    {
        var cam = Camera.main;
        var rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt;
        var canvas = Object.FindFirstObjectByType<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 1f;
        canvas.sortingOrder = 100;
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        RenderTexture.active = null;
        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
    }

    // ----- UI -----
    static Font font;

    static void BuildUI(Health playerHealth, Sprite white)
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvasGo.transform;

        MakeText("HpLabel", root, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -18), new Vector2(60, 34), "HP", 26, TextAnchor.MiddleLeft);
        var back = MakeImage("HpBack", root, new Vector2(0, 1), new Vector2(0, 1), new Vector2(70, -20), new Vector2(260, 28), white, new Color(0, 0, 0, 0.6f));
        var fill = MakeImage("HpFill", back.transform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, white, new Color(0.94f, 0.27f, 0.27f));
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        fill.rectTransform.offsetMin = new Vector2(3, 3);
        fill.rectTransform.offsetMax = new Vector2(-3, -3);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;

        var score = MakeText("ScoreText", root, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -14), new Vector2(360, 40), "SCORE: 0", 30, TextAnchor.MiddleRight);
        var help = MakeText("HelpText", root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 12), new Vector2(1000, 30),
            "WASD: Move     Mouse: Aim + Hold Left Click: Shoot", 20, TextAnchor.MiddleCenter);
        help.color = new Color(1, 1, 1, 0.8f);

        var panel = MakeImage("GameOverPanel", root, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, white, new Color(0, 0, 0, 0.75f));
        panel.rectTransform.anchorMin = Vector2.zero;
        panel.rectTransform.anchorMax = Vector2.one;
        panel.rectTransform.offsetMin = Vector2.zero;
        panel.rectTransform.offsetMax = Vector2.zero;
        var title = MakeText("Title", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(800, 90), "GAME OVER", 72, TextAnchor.MiddleCenter);
        title.color = new Color(1f, 0.45f, 0.45f);
        var final = MakeText("FinalScore", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -5), new Vector2(800, 50), "SCORE: 0", 38, TextAnchor.MiddleCenter);
        MakeText("Hint", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -70), new Vector2(800, 40), "Press R to Restart", 28, TextAnchor.MiddleCenter);

        var ui = canvasGo.AddComponent<GameUI>();
        SetRef(ui, "playerHealth", playerHealth);
        SetRef(ui, "hpFill", fill);
        SetRef(ui, "scoreText", score);
        SetRef(ui, "gameOverPanel", panel.gameObject);
        SetRef(ui, "finalScoreText", final);
    }

    static RectTransform MakeRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static Text MakeText(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, string text, int fontSize, TextAnchor align)
    {
        var t = MakeRect(name, parent, anchor, pivot, pos, size).gameObject.AddComponent<Text>();
        t.font = font;
        t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold;
        t.alignment = align;
        t.color = Color.white;
        t.text = text;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        var o = t.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0, 0, 0, 0.8f);
        o.effectDistance = new Vector2(2, -2);
        return t;
    }

    static Image MakeImage(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Sprite sprite, Color color)
    {
        var img = MakeRect(name, parent, anchor, pivot, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        return img;
    }
}
