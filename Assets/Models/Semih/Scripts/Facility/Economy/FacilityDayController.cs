using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gun, para, kira ve oyun sonu. Ziyaretcinin kendisini VisitorFlowController yonetir.
/// </summary>
public class FacilityDayController : MonoBehaviour
{
    public static FacilityDayController Instance { get; private set; }

    [SerializeField] private SO_FacilityConfig config;
    [SerializeField] private VisitorFlowController flow;
    [SerializeField] private DaySummaryUI summaryUI;
    [SerializeField] private FPCameraController cameraController;
    [SerializeField, Min(0f)] private float summaryDelay = 2.5f;

    private readonly List<SO_VisitorData> _bag = new List<SO_VisitorData>();
    private readonly ProductInventory _inventory = new ProductInventory();
    private Sanity _sanity;
    private SO_VisitorData _lastDrawn;
    private int _day;
    private int _money;
    private int _earnedToday;
    private int _toCall;      // henuz cagrilmamis
    private int _remaining;   // henuz sonuclanmamis
    private bool _dayRunning;

    public int Day => _day;
    public int Money => _money;
    public int Remaining => _remaining;
    public ProductInventory Inventory => _inventory;
    public float SanityRatio => _sanity == null || _sanity.MaxSanity <= 0f ? 1f : _sanity.CurrentSanity / _sanity.MaxSanity;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnEnable()
    {
        EventBus.Subscribe<VisitorResolvedEvent>(OnVisitorResolved);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<VisitorResolvedEvent>(OnVisitorResolved);
    }

    private void Start()
    {
        if (config == null || config.VisitorPool == null || config.VisitorPool.Length == 0 || PlayerStats.Instance == null)
        {
            Debug.LogError("[Facility] Config, ziyaretci havuzu ya da PlayerStats eksik.", this);
            enabled = false;
            return;
        }

        _sanity = PlayerStats.Instance.Sanity;
        StartNewGame();
    }

    public void StartNewGame()
    {
        _money = config.StartingMoney;
        _sanity.Refill();
        _bag.Clear();
        _lastDrawn = null;
        _inventory.Reset(config.ProductCatalog);
        StartDay(1);
    }

    public bool TrySpend(int amount)
    {
        if (!_dayRunning || amount < 0 || _money < amount) return false;

        _money -= amount;
        PublishStats();
        return true;
    }

    public bool TryOrderProduct(SO_ProductData product)
    {
        if (product == null || !_dayRunning) return false;

        int cost = product.OrderPackCost;
        if (!TrySpend(cost))
        {
            int missing = cost - _money;
            EventBus.Publish(new FacilityMessageEvent(
                "Yetersiz bakiye! " + product.ProductName + " paketi " + cost + " TL (Eksik: " + missing + " TL)"));
            return false;
        }

        _inventory.AddPendingOrder(product, product.OrderPackSize);
        PublishInventory();
        EventBus.Publish(new FacilityMessageEvent(
            product.ProductName + " sipariş edildi (+" + product.OrderPackSize + " yarın gelecek, -" + cost + " TL)"));
        return true;
    }

    public void SetProductPrice(SO_ProductData product, int newPrice)
    {
        if (product == null) return;

        _inventory.SetPrice(product, newPrice);
        PublishInventory();
    }

    public bool TryConsumeProduct(SO_ProductData product)
    {
        if (!_inventory.TryConsume(product)) return false;

        PublishInventory();
        return true;
    }

    /// <summary>Zil calindiginda siradaki ziyaretciyi verir. Gunun kontenjani dolduysa false.</summary>
    public bool TryTakeNextVisitor(out SO_VisitorData visitor)
    {
        visitor = null;
        if (!_dayRunning || _toCall <= 0) return false;

        _toCall--;
        visitor = Draw();
        return true;
    }

    private void StartDay(int day)
    {
        _day = day;
        _earnedToday = 0;
        _toCall = _remaining = config.VisitorCount(day);
        _dayRunning = true;

        if (day > 1)
        {
            _inventory.RollDailyMarket(config.MinMarketMultiplier, config.MaxMarketMultiplier);
        }

        int delivered = _inventory.DeliverPendingOrders();

        flow.ResetFlow();
        PublishStats();
        PublishInventory();

        string message = "Gün " + day + " başladı.";
        if (day > 1)
        {
            int percent = Mathf.RoundToInt((_inventory.DailyMarketMultiplier - 1f) * 100f);
            string marketText = percent > 0 ? "+" + percent + "%" : percent < 0 ? percent + "%" : "Normal";
            message += " Piyasa: " + marketText + ".";
        }

        if (delivered > 0)
        {
            message += " Siparişin ulaştı (+" + delivered + " ürün).";
        }

        message += " Ziyaretçi çağırmak için zili çal.";
        EventBus.Publish(new FacilityMessageEvent(message));
    }

    private void OnVisitorResolved(VisitorResolvedEvent e)
    {
        if (!_dayRunning) return;

        _remaining--;
        string result;
        string response;

        if (e.PriceRejected)
        {
            _sanity.DecreaseSanity(e.Visitor.SanityPenalty);
            result = "Fiyat çok pahalı, -" + e.Visitor.SanityPenalty + " akıl sağlığı";
            response = "Bu fiyat çok pahalı, almıyorum.";
        }
        else if (e.IsCorrect)
        {
            bool isProductSale = e.Decision == VisitorDecision.Help &&
                                 e.Visitor.RequestType == VisitorRequestType.Product &&
                                 e.Visitor.RequestedProduct != null;
            int earned = isProductSale ? _inventory.GetPrice(e.Visitor.RequestedProduct) : e.Visitor.Reward;

            _money += earned;
            _earnedToday += earned;
            _sanity.IncreaseSanity(config.CorrectSanityGain);
            result = "Doğru karar, +" + earned + " TL, +" + config.CorrectSanityGain + " akıl sağlığı";
            response = !string.IsNullOrEmpty(e.CustomResponse)
                ? e.CustomResponse
                : (e.Decision == VisitorDecision.Help ? e.Visitor.HelpResponse : e.Visitor.RejectResponse);
        }
        else
        {
            _sanity.DecreaseSanity(e.Visitor.SanityPenalty);
            string reason;
            if (e.WrongProduct)
            {
                reason = e.Visitor.IsAnomaly ? "O bir insan değildi (yanlış ürün)" : "Yanlış ürün";
            }
            else if (e.WrongReply)
            {
                reason = "Yanlış cevap";
            }
            else
            {
                reason = e.Visitor.IsAnomaly ? "O bir insan değildi" : "Yanlış karar";
            }
            result = reason + ", -" + e.Visitor.SanityPenalty + " akıl sağlığı";

            if (!string.IsNullOrEmpty(e.CustomResponse))
            {
                response = e.CustomResponse;
            }
            else if (e.WrongProduct && !string.IsNullOrEmpty(e.Visitor.WrongProductLine))
            {
                response = e.Visitor.WrongProductLine;
            }
            else
            {
                response = e.Decision == VisitorDecision.Help ? e.Visitor.HelpResponse : e.Visitor.RejectResponse;
            }
        }

        EventBus.Publish(new FacilityMessageEvent(e.Visitor.PatientName + "\n" + response + "\n" + result));
        PublishStats();

        if (_sanity.IsEmpty || _remaining <= 0)
        {
            _dayRunning = false;
            StartCoroutine(FinishDay());
        }
    }

    private IEnumerator FinishDay()
    {
        yield return new WaitForSeconds(summaryDelay);

        // Monitorden cikis imleci kilitler; ozet ancak oyuncu normal kameradayken acilabilir.
        while (cameraController != null && cameraController.CurrentMode != CameraMode.Gameplay) yield return null;

        if (_sanity.IsEmpty)
        {
            summaryUI.Show("OYUN BİTTİ", "Akıl sağlığın tükendi.", _earnedToday, null, _money,
                _sanity.CurrentSanity, _sanity.MaxSanity, "Yeniden başlat", StartNewGame);
            yield break;
        }

        int rent = config.Rent(_day);
        if (_money < rent)
        {
            summaryUI.Show("OYUN BİTTİ", "Kirayı ödeyemedin. Eksik: " + (rent - _money) + " TL", _earnedToday, rent, _money,
                _sanity.CurrentSanity, _sanity.MaxSanity, "Yeniden başlat", StartNewGame);
            yield break;
        }

        _money -= rent;
        PublishStats();
        summaryUI.Show("GÜN " + _day + " SONU", "Kira ödendi.", _earnedToday, rent, _money,
            _sanity.CurrentSanity, _sanity.MaxSanity, "Sonraki gün", () => StartDay(_day + 1));
    }

    /// <summary>Havuz bitene kadar kimse tekrarlanmaz; havuz yenilenince ayni kisi art arda gelmez.</summary>
    private SO_VisitorData Draw()
    {
        if (_bag.Count == 0) _bag.AddRange(config.VisitorPool);

        int index = Random.Range(0, _bag.Count);
        if (_bag[index] == _lastDrawn && _bag.Count > 1) index = (index + 1) % _bag.Count;

        _lastDrawn = _bag[index];
        _bag.RemoveAt(index);
        return _lastDrawn;
    }

    private void PublishStats()
    {
        EventBus.Publish(new FacilityStatsChangedEvent
        {
            Day = _day,
            Money = _money,
            Sanity = _sanity.CurrentSanity,
            MaxSanity = _sanity.MaxSanity,
            RemainingVisitors = _remaining
        });
    }

    private static void PublishInventory()
    {
        EventBus.Publish(new InventoryChangedEvent());
    }
}
