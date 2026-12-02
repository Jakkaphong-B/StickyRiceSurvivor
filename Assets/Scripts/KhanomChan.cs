using UnityEngine;

public class KhanomChan : Enemy
{
    // ===== เดินตรงเข้าหาผู้เล่น =====
    protected override void Move()
    {
        body.linearVelocity = DirectionToTarget() * speed;
    }
}
