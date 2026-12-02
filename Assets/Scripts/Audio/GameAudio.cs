using System.Collections;
using UnityEngine;

public class GameAudio : MonoBehaviour
{
    // ===== ค่าที่ตั้งได้ =====
    [SerializeField] private Health playerHealth;
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip startJingle;
    [SerializeField] private AudioClip enemyDie;
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private float musicVolume = 0.45f;
    [SerializeField] private float musicDelay = 1.1f;

    public static GameAudio Instance { get; private set; }

    private AudioSource musicSource;
    private AudioSource[] sfxSources;
    private int nextSource;

    // ===== เริ่มต้น =====
    private void Awake()
    {
        Instance = this;
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = 0f;

        sfxSources = new AudioSource[8];
        for (int i = 0; i < sfxSources.Length; i++)
        {
            sfxSources[i] = gameObject.AddComponent<AudioSource>();
        }
    }

    // ===== รอไฟล์เสียงโหลดเสร็จ (บนเว็บโหลดทีหลัง) แล้วเริ่มเพลง =====
    private IEnumerator Start()
    {
        yield return WaitUntilLoaded(startJingle);
        yield return WaitUntilLoaded(music);
        Play(startJingle);
        musicSource.PlayDelayed(musicDelay);
        yield return FadeMusic(musicVolume, musicDelay, 0.3f);
    }

    private IEnumerator WaitUntilLoaded(AudioClip clip)
    {
        if (clip == null) yield break;
        if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        while (clip.loadState == AudioDataLoadState.Loading) yield return null;
    }

    // ===== สมัครฟัง Event =====
    private void OnEnable()
    {
        Enemy.OnAnyEnemyKilled += OnEnemyKilled;
        playerHealth.OnHealthChanged += OnPlayerHurt;
        playerHealth.OnDied += OnPlayerDied;
    }

    // ===== เลิกฟัง Event =====
    private void OnDisable()
    {
        Enemy.OnAnyEnemyKilled -= OnEnemyKilled;
        playerHealth.OnHealthChanged -= OnPlayerHurt;
        playerHealth.OnDied -= OnPlayerDied;
        if (Instance == this) Instance = null;
    }

    // ===== ตอบสนอง Event =====
    private void OnEnemyKilled(int score)
    {
        Play(enemyDie, 0.06f);
    }

    private void OnPlayerHurt(int current, int max)
    {
        if (current > 0) Play(playerHurt);
    }

    private void OnPlayerDied()
    {
        StopAllCoroutines();
        StartCoroutine(FadeMusic(0f, 0f, 0.5f));
        Play(gameOver);
    }

    // ===== เล่นเสียงสั้น =====
    public void Play(AudioClip clip, float pitchRange = 0f)
    {
        if (clip == null) return;

        AudioSource source = sfxSources[nextSource];
        nextSource = (nextSource + 1) % sfxSources.Length;
        source.pitch = 1f + Random.Range(-pitchRange, pitchRange);
        source.PlayOneShot(clip);
    }

    // ===== ค่อย ๆ เปลี่ยนความดังเพลง =====
    private IEnumerator FadeMusic(float target, float delay, float duration)
    {
        yield return new WaitForSecondsRealtime(delay);

        float start = musicSource.volume;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            musicSource.volume = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }
        musicSource.volume = target;
    }
}
