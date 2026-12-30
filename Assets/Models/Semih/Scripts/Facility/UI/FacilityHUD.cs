using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Para, akil sagligi, gun, kalan ziyaretci, kisa mesaj ve bakilan nesne ipucu.</summary>
public class FacilityHUD : MonoBehaviour
{
    private const float PromptInterval = 0.1f;

    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text visitorsText;
    [SerializeField] private TMP_Text sanityText;
    [SerializeField] private Image sanityFill;
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private GameObject orderPanel;
    [SerializeField] private Image orderIcon;
    [SerializeField] private TMP_Text orderText;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private Camera playerCam;
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private float rayDistance = 4f;
    [SerializeField] private float messageDuration = 6f;

    private float _messageUntil;
    private float _nextPrompt;
    private string _prompt;

    private void Awake()
    {
        messagePanel.SetActive(false);
        orderPanel.SetActive(false);
        promptText.text = _prompt = "";
    }

    private void Start()
    {
        if (interactor == null) interactor = FindAnyObjectByType<PlayerInteractor>();
    }

    private void OnEnable()
    {
        EventBus.Subscribe<FacilityStatsChangedEvent>(OnStatsChanged);
        EventBus.Subscribe<FacilityMessageEvent>(OnMessage);
        EventBus.Subscribe<ProductOrderChangedEvent>(OnOrderChanged);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<FacilityStatsChangedEvent>(OnStatsChanged);
        EventBus.UnSubscribe<FacilityMessageEvent>(OnMessage);
        EventBus.UnSubscribe<ProductOrderChangedEvent>(OnOrderChanged);
    }

    private void OnStatsChanged(FacilityStatsChangedEvent e)
    {
        dayText.text = "Gün " + e.Day;
        moneyText.text = e.Money + " TL";
        visitorsText.text = "Kalan ziyaretçi: " + e.RemainingVisitors;
        sanityText.text = "Akıl sağlığı " + Mathf.CeilToInt(e.Sanity);
        float ratio = e.MaxSanity > 0f ? e.Sanity / e.MaxSanity : 0f;
        sanityFill.rectTransform.anchorMax = new Vector2(ratio, 1f);
    }

    private void OnMessage(FacilityMessageEvent e)
    {
        messageText.text = e.Text;
        messagePanel.SetActive(true);
        _messageUntil = Time.time + messageDuration;
    }

    private void OnOrderChanged(ProductOrderChangedEvent e)
    {
        orderPanel.SetActive(e.Product != null);
        if (e.Product == null) return;
        orderIcon.sprite = e.Product.Icon;
        orderText.text = e.Product.ProductName;
    }

    private void Update()
    {
        if (messagePanel.activeSelf && Time.time >= _messageUntil) messagePanel.SetActive(false);

        if (Time.unscaledTime < _nextPrompt) return;
        _nextPrompt = Time.unscaledTime + PromptInterval;

        bool playing = Cursor.lockState == CursorLockMode.Locked;
        if (crosshair.activeSelf != playing) crosshair.SetActive(playing);

        string prompt = playing ? FindPrompt() : "";
        if (prompt == _prompt) return;
        _prompt = prompt;
        promptText.text = prompt;
    }

    private string FindPrompt()
    {
        Ray ray = playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, rayDistance)) return "";

        IInteractable held = interactor != null ? interactor.HeldItem : null;

        if (held is ProductItem)
        {
            if (hit.collider.GetComponentInParent<IProductReceiver>() != null) return "E - Ürünü ver";
            return hit.collider.GetComponentInParent<ProductShelf>() != null ? "E - Rafa geri koy" : "";
        }

        if (held is Thermometer || held is PulseTablet)
        {
            return hit.collider.CompareTag("Counter") ? "E - Tezgâha bırak" : "";
        }

        switch (hit.collider.GetComponentInParent<IInteractable>())
        {
            case Bell _: return "E - Zili çal";
            case VisitorNPC visitor: return visitor.Data != null ? "E - Konuş: " + visitor.Data.PatientName : "";
            case ProductItem product: return FormatProductPrompt(product.Data);
            case Thermometer _: return "E - Termometre";
            case PulseTablet _: return "E - Nabız tableti";
            case FatihMonitor _: return "E - Ziyaretçi kaydı";
            default: return "";
        }
    }

    private static string FormatProductPrompt(SO_ProductData data)
    {
        if (data == null) return "";

        FacilityDayController day = FacilityDayController.Instance;
        if (day == null) return "E - Al: " + data.ProductName;

        int stock = day.Inventory.GetStock(data);
        if (stock <= 0) return data.ProductName + " (Stok tükendi)";

        int price = day.Inventory.GetPrice(data);
        return "E - Al: " + data.ProductName + " (" + stock + " adet | " + price + " TL)";
    }
}
