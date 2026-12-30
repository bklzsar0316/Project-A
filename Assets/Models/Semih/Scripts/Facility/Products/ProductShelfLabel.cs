using TMPro;
using UnityEngine;

/// <summary>
/// Raf etiketinde urunun adini, guncel satis fiyatini ve kalan stogunu gosterir.
/// </summary>
public class ProductShelfLabel : MonoBehaviour
{
    [SerializeField] private SO_ProductData product;
    [SerializeField] private TMP_Text label;

    private void Reset()
    {
        if (label == null) label = GetComponent<TMP_Text>();
    }

    private void Awake()
    {
        if (label == null) label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        EventBus.Subscribe<InventoryChangedEvent>(OnInventoryChanged);
        Refresh();
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<InventoryChangedEvent>(OnInventoryChanged);
    }

    private void OnInventoryChanged(InventoryChangedEvent e)
    {
        Refresh();
    }

    public void Refresh()
    {
        if (product == null || label == null) return;

        FacilityDayController day = FacilityDayController.Instance;
        if (day == null)
        {
            label.text = product.ProductName;
            return;
        }

        int price = day.Inventory.GetPrice(product);
        int stock = day.Inventory.GetStock(product);
        string stockText = stock > 0 ? "Stok: " + stock : "TÜKENDİ";
        label.text = product.ProductName + "\n" + price + " TL | " + stockText;
    }
}
