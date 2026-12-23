using UnityEngine;

/// <summary>
/// Akil sagligi esigin altindayken mevcut bir isigin siddetini hafifce oynatir.
/// Yeni isik, golge ya da post-process eklemez.
/// </summary>
public class SanityLightFlicker : MonoBehaviour
{
    [SerializeField] private FacilityDayController day;
    [SerializeField] private Light targetLight;
    [SerializeField, Range(0f, 1f)] private float threshold = 0.4f;
    [SerializeField, Range(0f, 1f)] private float maxDim = 0.35f;
    [SerializeField, Min(0f)] private float speed = 7f;

    private float _baseIntensity;
    private bool _flickering;

    private void Awake()
    {
        if (targetLight != null) _baseIntensity = targetLight.intensity;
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
        targetLight.intensity = _baseIntensity * (1f - Mathf.Lerp(0.12f, maxDim, severity) * noise);
    }

    private void Restore()
    {
        if (!_flickering) return;
        _flickering = false;
        if (targetLight != null) targetLight.intensity = _baseIntensity;
    }
}
