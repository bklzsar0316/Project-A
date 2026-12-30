using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Katalogdaki urunler icin stok ve etiket fiyati satirlarini olusturur ve guncel tutar.
/// </summary>
public class StockPricingUI : MonoBehaviour
{
    [SerializeField] private Transform rowsRoot;
    [SerializeField] private StockPricingRowUI rowPrefab;

    private readonly List<StockPricingRowUI> _rows = new List<StockPricingRowUI>();

    private void OnEnable()
    {
        EventBus.Subscribe<InventoryChangedEvent>(OnInventoryChanged);
        RefreshAll();
    }

    private void Start()
    {
        RefreshAll();
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<InventoryChangedEvent>(OnInventoryChanged);
    }

    private void OnInventoryChanged(InventoryChangedEvent e)
    {
        RefreshAll();
    }

    private void EnsureRowsBuilt()
    {
        if (_rows.Count > 0 || rowPrefab == null || rowsRoot == null) return;

        FacilityDayController day = FacilityDayController.Instance;
        if (day == null || day.Inventory.Products.Count == 0) return;

        if (rowPrefab.gameObject.scene.IsValid())
        {
            rowPrefab.gameObject.SetActive(false);
        }

        IReadOnlyList<SO_ProductData> products = day.Inventory.Products;
        for (int i = 0; i < products.Count; i++)
        {
            SO_ProductData product = products[i];
            if (product == null) continue;

            StockPricingRowUI row = Instantiate(rowPrefab, rowsRoot);
            row.gameObject.SetActive(true);
            row.Bind(product);
            _rows.Add(row);
        }
    }

    private void RefreshAll()
    {
        EnsureRowsBuilt();

        for (int i = 0; i < _rows.Count; i++)
        {
            if (_rows[i] != null) _rows[i].Refresh();
        }
    }
}
