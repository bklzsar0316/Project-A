using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Urun siparis ekranindaki tek bir urun satirini gosterir.
/// </summary>
public class ProductOrderRowUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private TMP_Text orderButtonText;
    [SerializeField] private Button orderButton;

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

        if (orderButton != null)
        {
            orderButton.onClick.RemoveListener(OnOrderClicked);
            orderButton.onClick.AddListener(OnOrderClicked);
        }

        Refresh();
    }

    public void Refresh()
    {
        if (_product == null) return;

        FacilityDayController day = FacilityDayController.Instance;
        if (day == null) return;

        int stock = day.Inventory.GetStock(_product);
        int pending = day.Inventory.GetPendingOrder(_product);
        if (stockText != null)
        {
            stockText.text = pending > 0
                ? "Stok: " + stock + "  |  Yarın: +" + pending
                : "Stok: " + stock;
        }

        int cost = _product.OrderPackCost;
        if (orderButtonText != null)
        {
            orderButtonText.text = "Sipariş (+" + _product.OrderPackSize + " / " + cost + " TL)";
        }

        if (orderButton != null)
        {
            orderButton.interactable = day.Money >= cost;
        }
    }

    private void OnOrderClicked()
    {
        if (_product == null || FacilityDayController.Instance == null) return;
        FacilityDayController.Instance.TryOrderProduct(_product);
    }

    private void OnDestroy()
    {
        if (orderButton != null)
        {
            orderButton.onClick.RemoveListener(OnOrderClicked);
        }
    }
}
