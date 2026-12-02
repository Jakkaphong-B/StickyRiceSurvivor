using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public enum When { Spawn, Destroyed }

    // ===== ค่าที่ตั้งได้ =====
    [SerializeField] private AudioClip clip;
    [SerializeField] private When when = When.Spawn;
    [SerializeField] private float pitchRange = 0.06f;

    // ===== ตอนเกิด =====
    private void Start()
    {
        if (when == When.Spawn) Play();
    }

    // ===== ตอนถูกทำลาย (ไม่นับตอนโหลดฉากใหม่) =====
    private void OnDestroy()
    {
        if (when == When.Destroyed && gameObject.scene.isLoaded) Play();
    }

    private void Play()
    {
        if (GameAudio.Instance != null)
        {
            GameAudio.Instance.Play(clip, pitchRange);
        }
    }
}
