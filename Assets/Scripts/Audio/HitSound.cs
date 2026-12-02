using UnityEngine;

[RequireComponent(typeof(Health))]
public class HitSound : MonoBehaviour
{
    // ===== ค่าที่ตั้งได้ =====
    [SerializeField] private AudioClip clip;

    private Health health;

    // ===== สมัครฟัง Event เลือดของตัวเอง =====
    private void Awake()
    {
        health = GetComponent<Health>();
        health.OnHealthChanged += PlayHit;
    }

    private void OnDestroy()
    {
        health.OnHealthChanged -= PlayHit;
    }

    // ===== โดนยิงแต่ยังไม่ตาย =====
    private void PlayHit(int current, int max)
    {
        if (current > 0 && GameAudio.Instance != null)
        {
            GameAudio.Instance.Play(clip, 0.08f);
        }
    }
}
