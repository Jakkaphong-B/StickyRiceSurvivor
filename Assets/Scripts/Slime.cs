using UnityEngine;

public class Slime : Enemy
{
    // ===== เดินตรงเข้าหาผู้เล่น =====
    protected override void Move()
    {
        body.linearVelocity = DirectionToTarget() * speed;
    }
}
