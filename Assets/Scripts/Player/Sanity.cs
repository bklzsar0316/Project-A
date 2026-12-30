using UnityEngine;

public class Sanity
{
    public float CurrentSanity {get; private set;}
    public float MaxSanity {get; private set;}
    public bool IsEmpty => CurrentSanity <= 0f;

    public Sanity(float maxSanity)
    {
        MaxSanity = maxSanity;
        CurrentSanity = maxSanity;
    }
    
    public void DecreaseSanity(float amount)
    {
        if (amount < 0f)
        {
            return;
        }
        
        CurrentSanity = Mathf.Max(CurrentSanity - amount, 0f);
    }

    public void IncreaseSanity(float amount)
    {
        if (amount < 0f)
        {
            return;
        }

        CurrentSanity = Mathf.Min(CurrentSanity + amount, MaxSanity);
    }

    public void Refill()
    {
        CurrentSanity = MaxSanity;
    }
}
