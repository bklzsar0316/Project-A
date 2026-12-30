using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Stok ve fiyat ekranindaki tek bir urun satirini gosterir; +/- ile satis fiyatini ayarlar.
/// </summary>
public class StockPricingRowUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private TMP_Text fairPriceText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button increaseButton;
    [SerializeField, Min(1)] private int priceStep = 1;

    private SO_ProductData _product;

    public void Bind(SO_ProductData product)
    {
        _product = product;

        if (iconImage != null)
        {
            iconImage.sprite = product != null ? product.Icon : null;
            iconImage.enabled = product != null && product.Icon != null;
        }

        if (nameText != null)
        {
            nameText.text = product != null ? product.ProductName : "";
        }

        if (decreaseButton != null)
        {
            decreaseButton.onClick.RemoveListener(OnDecreaseClicked);
            decreaseButton.onClick.AddListener(OnDecreaseClicked);
        }

        if (increaseButton != null)
        {
            increaseButton.onClick.RemoveListener(OnIncreaseClicked);
            increaseButton.onClick.AddListener(OnIncreaseClicked);
        }

        Refresh();
    }

    public void Refresh()
    {
        if (_product == null) return;

        FacilityDayController day = FacilityDayController.Instance;
        if (day == null) return;

        int stock = day.Inventory.GetStock(_product);
        int price = day.Inventory.GetPrice(_product);
        float fairPrice = day.Inventory.GetDailyFairPrice(_product);

        if (stockText != null)
        {
            stockText.text = stock > 0 ? "Stok: " + stock : "TÜKENDİ";
        }

        if (fairPriceText != null)
        {
            fairPriceText.text = "Adil: " + fairPrice.ToString("0.#") + " TL";
        }

        if (priceText != null)
        {
            priceText.text = price + " TL";
        }

        if (decreaseButton != null)
        {
            decreaseButton.interactable = price > 1;
        }
    }

    private void OnDecreaseClicked()
    {
        ChangePrice(-priceStep);
    }

    private void OnIncreaseClicked()
    {
        ChangePrice(priceStep);
    }

    private void ChangePrice(int delta)
    {
        if (_product == null || FacilityDayController.Instance == null) return;

        int current = FacilityDayController.Instance.Inventory.GetPrice(_product);
        FacilityDayController.Instance.SetProductPrice(_product, current + delta);
    }

    private void OnDestroy()
    {
        if (decreaseButton != null) decreaseButton.onClick.RemoveListener(OnDecreaseClicked);
        if (increaseButton != null) increaseButton.onClick.RemoveListener(OnIncreaseClicked);
    }
}
