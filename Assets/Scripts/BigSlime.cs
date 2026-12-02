using UnityEngine;

public class BigSlime : Enemy
{
    // ===== ค่าของสไลม์ยักษ์ =====
    [SerializeField] private Slime smallSlimePrefab;
    [SerializeField] private float hopTime = 0.6f;

    // ===== กระโดดเป็นจังหวะ: ไป-หยุด-ไป =====
    protected override void Move()
    {
        bool moving = Mathf.Repeat(Time.time, hopTime * 2f) < hopTime;
        body.linearVelocity = moving ? DirectionToTarget() * speed : Vector2.zero;
    }

    // ===== ตายแล้วแตกเป็นสไลม์เล็ก 2 ตัว =====
    protected override void Die()
    {
        for (int i = 0; i < 2; i++)
        {
            Vector2 offset = Random.insideUnitCircle * 0.6f;
            Instantiate(smallSlimePrefab, (Vector2)transform.position + offset, Quaternion.identity);
        }
        base.Die();
    }
}
