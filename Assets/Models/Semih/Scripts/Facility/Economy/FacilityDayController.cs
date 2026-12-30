using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gun, para, kira ve oyun sonu. Ziyaretcinin kendisini VisitorFlowController yonetir.
/// </summary>
public class FacilityDayController : MonoBehaviour
{
    [SerializeField] private SO_FacilityConfig config;
    [SerializeField] private VisitorFlowController flow;
    [SerializeField] private DaySummaryUI summaryUI;
    [SerializeField] private FPCameraController cameraController;
    [SerializeField, Min(0f)] private float summaryDelay = 2.5f;

    private readonly List<SO_VisitorData> _bag = new List<SO_VisitorData>();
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
    public float SanityRatio => _sanity == null || _sanity.MaxSanity <= 0f ? 1f : _sanity.CurrentSanity / _sanity.MaxSanity;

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
        StartDay(1);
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
        flow.ResetFlow();
        PublishStats();
        EventBus.Publish(new FacilityMessageEvent("Gün " + day + " başladı. Ziyaretçi çağırmak için zili çal."));
    }

    private void OnVisitorResolved(VisitorResolvedEvent e)
    {
        if (!_dayRunning) return;

        _remaining--;
        string result;
        if (e.IsCorrect)
        {
            _money += e.Visitor.Reward;
            _earnedToday += e.Visitor.Reward;
            _sanity.IncreaseSanity(config.CorrectSanityGain);
            result = "Doğru karar, +" + e.Visitor.Reward + " TL, +" + config.CorrectSanityGain + " akıl sağlığı";
        }
        else
        {
            _sanity.DecreaseSanity(e.Visitor.SanityPenalty);
            result = (e.Visitor.IsAnomaly ? "O bir insan değildi" : "Yanlış karar") +
                     ", -" + e.Visitor.SanityPenalty + " akıl sağlığı";
        }

        string response = e.Decision == VisitorDecision.Help ? e.Visitor.HelpResponse : e.Visitor.RejectResponse;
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
}
