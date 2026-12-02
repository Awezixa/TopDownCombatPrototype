using System;
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount);
}

public interface IDamageBlocker //for characters/ enemies which can block damage from certain directions 
{
    bool Blocks(Vector2 sourcePosition);
}


// Shared health system for player and enemies
public class Health : MonoBehaviour, IDamageable
{
    public float Max { get; private set; }
    public float Current { get; private set; }
    public float execute => Max > 0f ? Current / Max : 0f;
    public bool Invincible;   // cheat for player
    public ElementType Type = ElementType.Normal;

    public event Action<float> Damaged;
    public event Action<float, float> Hit;
    public event Action Blocked;
    public event Action Died;

    private IDamageBlocker blocker;

    private void Awake() => blocker = GetComponent<IDamageBlocker>();

    //
    public void TakeDamage(float amount) => ApplyDamage(amount, 1f);

    public void Init(float max)
    {
        Max = max;
        Current = max;
    }

    //shortened attack call, basically points in direction player facing or where mouse is
    public bool TakeDamage(float amount, Vector2 sourcePosition) => TakeDamage(amount, sourcePosition, ElementType.None);

    // Directional + typed damage. Returns false if it was blocked.
    public bool TakeDamage(float amount, Vector2 sourcePosition, ElementType attackType)
    {
        if (blocker != null && blocker.Blocks(sourcePosition))
        {
            Blocked?.Invoke();
            return false;
        }
        float mult = TypeChart.Get(attackType, Type);
        ApplyDamage(amount * mult, mult);
        return true;
    }

    // Typed damage with no direction 
    public void TakeTypedDamage(float amount, ElementType attackType)
    {
        float mult = TypeChart.Get(attackType, Type);//checking type chart to know what to multiply to apply damage correctly
        ApplyDamage(amount * mult, mult);
    }

    private void ApplyDamage(float amount, float mult)
    {
        if (Current <= 0f || Invincible) return;
        Current = Mathf.Max(0f, Current - amount);
        Damaged?.Invoke(amount);
        Hit?.Invoke(amount, mult);
        if (Current <= 0f) Died?.Invoke();
    }

    // refills health
    public void RestoreFull()
    {
        if (Current <= 0f) return;
        Current = Max;
    }




}