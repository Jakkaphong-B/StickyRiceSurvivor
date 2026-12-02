using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(SpriteRenderer))]
public abstract class Enemy : MonoBehaviour, IDamageable
{
    // ===== ค่าที่ลูกแต่ละตัวตั้งเองได้ =====
    [SerializeField] protected float speed = 2f;
    [SerializeField] private int touchDamage = 1;
    [SerializeField] private int score = 1;

    // ===== Event: ศัตรูตัวไหนตายก็แจ้ง =====
    public static event Action<int> OnAnyEnemyKilled;

    // ===== ของที่ใช้ร่วมกัน =====
    protected Rigidbody2D body;
    protected Transform target;
    private Health health;
    private SpriteRenderer sprite;

    // ===== เริ่มต้น =====
    protected virtual void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        sprite = GetComponent<SpriteRenderer>();
        health.OnDied += Die;
    }

    private void Start()
    {
        StickyRice player = FindFirstObjectByType<StickyRice>();
        if (player != null)
        {
            target = player.transform;
        }
    }

    private void OnDestroy()
    {
        health.OnDied -= Die;
    }

    // ===== เดิน (ลูกต้องเขียนเอง) =====
    private void FixedUpdate()
    {
        if (target == null)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }
        Move();
    }

    protected abstract void Move();

    protected Vector2 DirectionToTarget()
    {
        return ((Vector2)target.position - body.position).normalized;
    }

    // ===== รับดาเมจ (IDamageable) =====
    public void TakeDamage(int amount)
    {
        sprite.color = new Color(1f, 0.6f, 0.6f);
        Invoke(nameof(ResetColor), 0.1f);
        health.TakeDamage(amount);
    }

    private void ResetColor()
    {
        sprite.color = Color.white;
    }

    // ===== ตาย =====
    protected virtual void Die()
    {
        OnAnyEnemyKilled?.Invoke(score);
        Destroy(gameObject);
    }

    // ===== ชนผู้เล่น =====
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out StickyRice player))
        {
            player.TakeDamage(touchDamage);
        }
    }
}
