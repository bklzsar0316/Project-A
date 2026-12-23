using System;
using UnityEngine;

/// <summary>
/// Oyuncudan uzaktaki oda isiklarini (ve golgelerini) yumusakca sondurur, yaklasinca geri acar.
/// Yakindaki isiklarin gorunumunu degistirmez. Yalnizca Play modunda calisir.
/// </summary>
public class RoomLightCuller : MonoBehaviour
{
    [SerializeField] private Transform viewer;
    [SerializeField] private Light[] lights = Array.Empty<Light>();
    [Tooltip("Bu mesafeye kadar isik tam parlaklikta.")]
    [SerializeField] private float fullDistance = 14f;
    [Tooltip("Bu mesafeden sonra isik tamamen kapali.")]
    [SerializeField] private float offDistance = 18f;

    private float[] _baseIntensities;

    private void Awake()
    {
        _baseIntensities = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i] != null) _baseIntensities[i] = lights[i].intensity;
        }
    }

    private void LateUpdate()
    {
        if (viewer == null) return;
        Vector3 position = viewer.position;

        for (int i = 0; i < lights.Length; i++)
        {
            Light target = lights[i];
            if (target == null) continue;

            float distance = Vector3.Distance(position, target.transform.position);
            float amount = Mathf.InverseLerp(offDistance, fullDistance, distance);
            bool visible = amount > 0f;

            if (target.enabled != visible) target.enabled = visible;
            if (visible) target.intensity = _baseIntensities[i] * amount;
        }
    }
}
