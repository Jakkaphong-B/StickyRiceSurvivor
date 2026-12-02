using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ThongYot : MonoBehaviour
{
    // ===== ค่าของทองหยอด (กระสุน) =====
    [SerializeField] private float speed = 12f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 2f;

    private bool used;

    // ===== ยิงออกไป =====
    public void Launch(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
        Destroy(gameObject, lifeTime);
    }

    // ===== ชนอะไร =====
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || other.GetComponent<StickyRice>() != null) return;

        if (other.TryGetComponent(out IDamageable target))
        {
            used = true;
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
