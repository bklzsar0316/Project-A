using UnityEngine;

/// <summary>
/// Akil sagligi esigin altindayken mevcut isiklarin (gunes ve tavan lambalari) siddetini hafifce oynatir.
/// Yeni isik, golge ya da post-process eklemez.
/// </summary>
public class SanityLightFlicker : MonoBehaviour
{
    [SerializeField] private FacilityDayController day;
    [SerializeField] private Light targetLight;
    [SerializeField] private Light[] ceilingLights = System.Array.Empty<Light>();
    [SerializeField, Range(0f, 1f)] private float threshold = 0.4f;
    [SerializeField, Range(0f, 1f)] private float maxDim = 0.35f;
    [SerializeField, Min(0f)] private float speed = 7f;

    private float _baseIntensity;
    private float[] _ceilingIntensities;
    private bool _flickering;

    private void Awake()
    {
        if (targetLight != null) _baseIntensity = targetLight.intensity;

        _ceilingIntensities = new float[ceilingLights.Length];
        for (int i = 0; i < ceilingLights.Length; i++)
        {
            if (ceilingLights[i] != null) _ceilingIntensities[i] = ceilingLights[i].intensity;
        }
    }

    private void OnDisable()
    {
        Restore();
    }

    private void Update()
    {
        if (targetLight == null || day == null) return;

        float ratio = day.SanityRatio;
        if (ratio >= threshold)
        {
            Restore();
            return;
        }

        _flickering = true;
        float severity = 1f - ratio / threshold;
        float noise = Mathf.Clamp01(Mathf.PerlinNoise(Time.time * speed, 0.37f));
        SetIntensity(1f - Mathf.Lerp(0.12f, maxDim, severity) * noise);
    }

    private void Restore()
    {
        if (!_flickering) return;
        _flickering = false;
        SetIntensity(1f);
    }

    private void SetIntensity(float factor)
    {
        if (targetLight != null) targetLight.intensity = _baseIntensity * factor;
        for (int i = 0; i < ceilingLights.Length; i++)
        {
            if (ceilingLights[i] != null) ceilingLights[i].intensity = _ceilingIntensities[i] * factor;
        }
    }
}
