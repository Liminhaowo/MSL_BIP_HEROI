using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public sealed class HealthChangedEvent : UnityEvent<int, int>
{
}

public class Health : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 100;
    public bool invulnerable;
    public HealthChangedEvent OnChanged = new HealthChangedEvent();
    public UnityEvent OnDeath = new UnityEvent();

    public int Current { get; private set; }

    private bool isDead;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        Current = maxHealth;
        OnChanged.Invoke(Current, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || invulnerable || isDead)
            return;

        Current = Mathf.Max(0, Current - amount);
        OnChanged.Invoke(Current, maxHealth);

        if (Current == 0)
        {
            isDead = true;
            OnDeath.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || isDead)
            return;

        int healed = amount >= maxHealth - Current ? maxHealth : Current + amount;
        if (healed == Current)
            return;

        Current = healed;
        OnChanged.Invoke(Current, maxHealth);
    }
}
