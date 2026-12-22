using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float Current { get; private set; }
    public bool IsAlive => Current > 0f;
    public event Action<Health> Defeated;

    void Awake() => Current = maxHealth;

    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f) return;
        Current = Mathf.Max(0f, Current - amount);
        if (!IsAlive) Defeated?.Invoke(this);
    }
}
