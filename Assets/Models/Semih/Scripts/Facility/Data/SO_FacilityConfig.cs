using UnityEngine;

/// <summary>
/// Oyun dengesinin tek ayar yeri. Kisiye ozel odul ve ceza SO_VisitorData icindedir.
/// N(d) = min(baseVisitors + floor(d / daysPerExtraVisitor), maxVisitors)
/// R(d) = yuvarla( (rentBaseRatio + rentGrowthRatio * (1 - e^(-d / rentGrowthDays))) * rentRewardBase * N(d) )
/// </summary>
[CreateAssetMenu(fileName = "FacilityConfig", menuName = "Scriptable Objects/Facility/Config")]
public class SO_FacilityConfig : ScriptableObject
{
    [Header("Ziyaretci sayisi")]
    [Tooltip("Gun bazli ziyaretci sayisi (1. eleman = 1. gun). Bos veya gun sayisi asilirsa asagidaki formul kullanilir.")]
    [SerializeField] private int[] dailyVisitorCounts;
    [SerializeField, Min(1)] private int baseVisitors = 6;
    [SerializeField, Min(1)] private int daysPerExtraVisitor = 2;
    [SerializeField, Min(1)] private int maxVisitors = 12;

    [Header("Kira")]
    [SerializeField] private float rentBaseRatio = 0.50f;
    [SerializeField] private float rentGrowthRatio = 0.40f;
    [SerializeField, Min(0.01f)] private float rentGrowthDays = 6f;
    [SerializeField] private float rentRewardBase = 10f;
    [SerializeField, Min(1)] private int rentRounding = 5;

    [Header("Oyuncu")]
    [SerializeField, Min(0)] private int startingMoney = 0;
    [SerializeField, Min(0f)] private float correctSanityGain = 2f;

    [Header("Piyasa")]
    [SerializeField, Min(0.5f)] private float minMarketMultiplier = 0.85f;
    [SerializeField, Min(0.5f)] private float maxMarketMultiplier = 1.30f;

    [Header("Urun katalogu")]
    [SerializeField] private SO_ProductData[] productCatalog;

    [Header("Ziyaretci havuzu")]
    [SerializeField] private SO_VisitorData[] visitorPool;

    public int[] DailyVisitorCounts => dailyVisitorCounts;
    public int StartingMoney => startingMoney;
    public float CorrectSanityGain => correctSanityGain;
    public float MinMarketMultiplier => minMarketMultiplier;
    public float MaxMarketMultiplier => maxMarketMultiplier;
    public SO_ProductData[] ProductCatalog => productCatalog;
    public SO_VisitorData[] VisitorPool => visitorPool;

    public int VisitorCount(int day)
    {
        if (dailyVisitorCounts != null && day >= 1 && day <= dailyVisitorCounts.Length)
        {
            return Mathf.Max(1, dailyVisitorCounts[day - 1]);
        }

        return Mathf.Min(baseVisitors + day / daysPerExtraVisitor, maxVisitors);
    }

    public int Rent(int day)
    {
        float ratio = rentBaseRatio + rentGrowthRatio * (1f - Mathf.Exp(-day / rentGrowthDays));
        float raw = ratio * rentRewardBase * VisitorCount(day);
        return Mathf.FloorToInt(raw / rentRounding + 0.5f) * rentRounding;
    }
}
