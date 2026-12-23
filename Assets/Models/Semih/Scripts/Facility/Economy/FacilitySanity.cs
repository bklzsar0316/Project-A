using System.Reflection;
using UnityEngine;

/// <summary>
/// Programcinin PlayerStats.Sanity nesnesini kullanir; ikinci bir akil sagligi degeri tutmaz.
/// Sanity yalnizca azaltma sundugu icin artirma, private set'li CurrentSanity'ye reflection ile yazar.
/// Programci Sanity'ye IncreaseSanity eklerse yalnizca Set metodu degismelidir.
/// </summary>
public class FacilitySanity
{
    private static readonly PropertyInfo CurrentProperty =
        typeof(Sanity).GetProperty(nameof(Sanity.CurrentSanity));

    private readonly Sanity _sanity;

    public float Current => _sanity.CurrentSanity;
    public float Max => _sanity.MaxSanity;
    public bool IsEmpty => _sanity.CurrentSanity <= 0f;

    public FacilitySanity(Sanity sanity)
    {
        _sanity = sanity;
    }

    public void Decrease(float amount)
    {
        _sanity.DecreaseSanity(amount);
    }

    public void Increase(float amount)
    {
        Set(_sanity.CurrentSanity + Mathf.Max(0f, amount));
    }

    public void Refill()
    {
        Set(_sanity.MaxSanity);
    }

    private void Set(float value)
    {
        CurrentProperty.SetValue(_sanity, Mathf.Clamp(value, 0f, _sanity.MaxSanity));
    }
}
