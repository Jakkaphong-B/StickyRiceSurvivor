using UnityEngine;

public class ChorMuang : Enemy
{
    // ===== ค่าการบินซิกแซก =====
    [SerializeField] private float waveSize = 3f;
    [SerializeField] private float waveSpeed = 6f;

    private float waveOffset;

    // ===== เริ่มต้น =====
    protected override void Awake()
    {
        base.Awake();
        waveOffset = Random.Range(0f, 10f);
    }

    // ===== บินซิกแซกเข้าหาผู้เล่น =====
    protected override void Move()
    {
        Vector2 forward = DirectionToTarget();
        Vector2 side = new Vector2(-forward.y, forward.x);
        float wave = Mathf.Sin((Time.time + waveOffset) * waveSpeed) * waveSize;

        body.linearVelocity = forward * speed + side * wave;
    }
}
