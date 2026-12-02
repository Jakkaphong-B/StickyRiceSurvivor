using UnityEngine;

public class BigKhanomChan : Enemy
{
    // ===== ค่าของขนมชั้นก้อนใหญ่ =====
    [SerializeField] private KhanomChan smallKhanomChanPrefab;
    [SerializeField] private float hopTime = 0.6f;

    // ===== กระโดดเป็นจังหวะ: ไป-หยุด-ไป =====
    protected override void Move()
    {
        bool moving = Mathf.Repeat(Time.time, hopTime * 2f) < hopTime;
        body.linearVelocity = moving ? DirectionToTarget() * speed : Vector2.zero;
    }

    // ===== ตายแล้วแตกเป็นขนมชั้นชิ้นเล็ก 2 ชิ้น =====
    protected override void Die()
    {
        for (int i = 0; i < 2; i++)
        {
            Vector2 offset = Random.insideUnitCircle * 0.6f;
            Instantiate(smallKhanomChanPrefab, (Vector2)transform.position + offset, Quaternion.identity);
        }
        base.Die();
    }
}
