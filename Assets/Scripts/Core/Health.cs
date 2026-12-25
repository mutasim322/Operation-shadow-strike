using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float Max = 100, Current = 100;
    public bool Dead => Current <= 0;
    public event Action Died, Damaged;

    public void Set(float max) { Max = Current = max; }

    public void Damage(float amount)
    {
        if (Dead) return;
        Current = Mathf.Max(0, Current - amount);
        Damaged?.Invoke();
        if (Dead) Died?.Invoke();
    }

    public void Heal(float amount) { if (!Dead) Current = Mathf.Min(Max, Current + amount); }
}
