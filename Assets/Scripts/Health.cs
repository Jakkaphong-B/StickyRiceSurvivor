using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    // ===== ค่าเลือด =====
    [SerializeField] private int maxHp = 3;

    public int CurrentHp { get; private set; }
    public int MaxHp => maxHp;
    public bool IsDead => CurrentHp <= 0;

    // ===== Event =====
    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    // ===== เริ่มต้น =====
    private void Awake()
    {
        CurrentHp = maxHp;
    }

    // ===== รับดาเมจ =====
    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;

        CurrentHp = Mathf.Max(CurrentHp - amount, 0);
        OnHealthChanged?.Invoke(CurrentHp, maxHp);

        if (IsDead)
        {
            OnDied?.Invoke();
        }
    }
}
