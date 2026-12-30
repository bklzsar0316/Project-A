using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bilgisayar terminalindeki sayfalar (Ana ekran, Ziyaretci Kaydi, Urun Siparisi, Stok & Fiyatlar)
/// arasindaki gecisi ve ustteki geri cubugunu yonetir.
/// </summary>
public class FacilityTerminalController : MonoBehaviour
{
    [Header("Ust Cubuk")]
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text statusText;

    [Header("Ana Menu Butonlari")]
    [SerializeField] private Button visitorRecordsButton;
    [SerializeField] private Button productOrderButton;
    [SerializeField] private Button stockPricingButton;

    [Header("Sayfalar")]
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject visitorPanel;
    [SerializeField] private GameObject orderPanel;
    [SerializeField] private GameObject stockPricingPanel;

    private void Awake()
    {
        if (backButton != null) backButton.onClick.AddListener(ShowHome);
        if (visitorRecordsButton != null) visitorRecordsButton.onClick.AddListener(ShowVisitors);
        if (productOrderButton != null) productOrderButton.onClick.AddListener(ShowOrders);
        if (stockPricingButton != null) stockPricingButton.onClick.AddListener(ShowStockPricing);
    }

    private void OnEnable()
    {
        EventBus.Subscribe<FacilityStatsChangedEvent>(OnStatsChanged);
        EventBus.Subscribe<InventoryChangedEvent>(OnInventoryChanged);
        RefreshStatus();
    }

    private void Start()
    {
        ShowHome();
        RefreshStatus();
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<FacilityStatsChangedEvent>(OnStatsChanged);
        EventBus.UnSubscribe<InventoryChangedEvent>(OnInventoryChanged);
    }

    private void OnDestroy()
    {
        if (backButton != null) backButton.onClick.RemoveListener(ShowHome);
        if (visitorRecordsButton != null) visitorRecordsButton.onClick.RemoveListener(ShowVisitors);
        if (productOrderButton != null) productOrderButton.onClick.RemoveListener(ShowOrders);
        if (stockPricingButton != null) stockPricingButton.onClick.RemoveListener(ShowStockPricing);
    }

    public void ShowHome()
    {
        SetPage(homePanel, "ANA EKRAN", false);
    }

    public void ShowVisitors()
    {
        SetPage(visitorPanel, "ZİYARETÇİ KAYDI", true);
    }

    public void ShowOrders()
    {
        SetPage(orderPanel, "ÜRÜN SİPARİŞİ", true);
    }

    public void ShowStockPricing()
    {
        SetPage(stockPricingPanel, "STOK & FİYATLAR", true);
    }

    private void SetPage(GameObject activePage, string title, bool showBack)
    {
        if (homePanel != null) homePanel.SetActive(homePanel == activePage);
        if (visitorPanel != null) visitorPanel.SetActive(visitorPanel == activePage);
        if (orderPanel != null) orderPanel.SetActive(orderPanel == activePage);
        if (stockPricingPanel != null) stockPricingPanel.SetActive(stockPricingPanel == activePage);

        if (backButton != null) backButton.gameObject.SetActive(showBack);
        if (titleText != null) titleText.text = title;
    }

    private void OnStatsChanged(FacilityStatsChangedEvent e)
    {
        RefreshStatus();
    }

    private void OnInventoryChanged(InventoryChangedEvent e)
    {
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        if (statusText == null) return;

        FacilityDayController day = FacilityDayController.Instance;
        if (day == null)
        {
            statusText.text = "";
            return;
        }

        int percent = Mathf.RoundToInt((day.Inventory.DailyMarketMultiplier - 1f) * 100f);
        string marketText = percent > 0 ? "+" + percent + "%" : percent < 0 ? percent + "%" : "Normal";
        statusText.text = "Bakiye: " + day.Money + " TL  |  Piyasa: " + marketText;
    }
}
