using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class MoKaeng : MonoBehaviour, IDamageable
{
    // ===== ค่าของขนมหม้อแกง =====
    [SerializeField] private int hitsToBreak = 3;

    private SpriteRenderer sprite;

    // ===== เริ่มต้น =====
    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // ===== โดนยิง (IDamageable) =====
    public void TakeDamage(int amount)
    {
        hitsToBreak -= amount;
        sprite.color = Color.Lerp(sprite.color, Color.black, 0.25f);

        if (hitsToBreak <= 0)
        {
            Destroy(gameObject);
        }
    }
}
