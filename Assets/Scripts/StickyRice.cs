using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(SpriteRenderer))]
public class StickyRice : MonoBehaviour, IDamageable
{
    // ===== ค่าที่ตั้งได้ =====
    [SerializeField] private float speed = 5f;
    [SerializeField] private ThongYot thongYotPrefab;
    [SerializeField] private float fireDelay = 0.2f;
    [SerializeField] private float hurtCooldown = 1f;
    [SerializeField] private Vector2 arenaSize = new Vector2(10f, 5.5f);

    // ===== ของภายใน =====
    private Rigidbody2D body;
    private Health health;
    private SpriteRenderer sprite;
    private Camera cam;
    private Vector2 moveInput;
    private float nextFireTime;
    private float nextHurtTime;

    // ===== เริ่มต้น =====
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        sprite = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        health.OnDied += Die;
    }

    private void OnDestroy()
    {
        health.OnDied -= Die;
    }

    // ===== รับปุ่ม =====
    private void Update()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireDelay;
        }

        bool hurt = Time.time < nextHurtTime;
        sprite.enabled = !hurt || Mathf.Repeat(Time.time * 10f, 1f) > 0.5f;
    }

    // ===== เดิน =====
    private void FixedUpdate()
    {
        Vector2 next = body.position + moveInput * speed * Time.fixedDeltaTime;
        next.x = Mathf.Clamp(next.x, -arenaSize.x, arenaSize.x);
        next.y = Mathf.Clamp(next.y, -arenaSize.y, arenaSize.y);
        body.MovePosition(next);
    }

    // ===== ยิงทองหยอด =====
    private void Shoot()
    {
        Vector2 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouse - body.position).normalized;

        ThongYot thongYot = Instantiate(thongYotPrefab, body.position + direction * 0.6f, Quaternion.identity);
        thongYot.Launch(direction);
    }

    // ===== รับดาเมจ (IDamageable) =====
    public void TakeDamage(int amount)
    {
        if (Time.time < nextHurtTime) return;

        nextHurtTime = Time.time + hurtCooldown;
        health.TakeDamage(amount);
    }

    // ===== ตาย =====
    private void Die()
    {
        gameObject.SetActive(false);
    }
}
