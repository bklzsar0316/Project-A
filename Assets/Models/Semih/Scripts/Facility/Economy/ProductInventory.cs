using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Oyun sirasindaki canli urun stogu, ertesi gune bekleyen siparisler, oyuncunun belirledigi
/// satis fiyatlari ve dinamik fiyat kabul olasiligini tutar.
/// </summary>
public class ProductInventory
{
    private readonly List<SO_ProductData> _products = new List<SO_ProductData>();
    private readonly Dictionary<SO_ProductData, int> _stock = new Dictionary<SO_ProductData, int>();
    private readonly Dictionary<SO_ProductData, int> _pendingOrders = new Dictionary<SO_ProductData, int>();
    private readonly Dictionary<SO_ProductData, int> _prices = new Dictionary<SO_ProductData, int>();

    public IReadOnlyList<SO_ProductData> Products => _products;
    public float DailyMarketMultiplier { get; private set; } = 1f;

    public ProductInventory(IEnumerable<SO_ProductData> products = null)
    {
        if (products != null) Reset(products);
    }

    public void Reset(IEnumerable<SO_ProductData> products)
    {
        _products.Clear();
        _stock.Clear();
        _pendingOrders.Clear();
        _prices.Clear();
        DailyMarketMultiplier = 1f;

        if (products == null) return;

        foreach (SO_ProductData product in products)
        {
            if (product == null || _stock.ContainsKey(product)) continue;
            EnsureProduct(product);
        }
    }

    public int GetStock(SO_ProductData product)
    {
        if (product == null) return 0;
        return _stock.TryGetValue(product, out int value) ? value : 0;
    }

    public bool HasStock(SO_ProductData product)
    {
        return GetStock(product) > 0;
    }

    public bool TryConsume(SO_ProductData product)
    {
        if (product == null || !_stock.TryGetValue(product, out int value) || value <= 0)
        {
            return false;
        }

        _stock[product] = value - 1;
        return true;
    }

    public int GetPendingOrder(SO_ProductData product)
    {
        if (product == null) return 0;
        return _pendingOrders.TryGetValue(product, out int value) ? value : 0;
    }

    public void AddPendingOrder(SO_ProductData product, int amount)
    {
        if (product == null || amount <= 0) return;

        EnsureProduct(product);
        _pendingOrders[product] += amount;
    }

    public int DeliverPendingOrders()
    {
        int deliveredTotal = 0;

        for (int i = 0; i < _products.Count; i++)
        {
            SO_ProductData product = _products[i];
            int pending = _pendingOrders[product];
            if (pending <= 0) continue;

            _stock[product] += pending;
            _pendingOrders[product] = 0;
            deliveredTotal += pending;
        }

        return deliveredTotal;
    }

    public int GetPrice(SO_ProductData product)
    {
        if (product == null) return 0;
        return _prices.TryGetValue(product, out int value) ? value : Mathf.Max(1, product.SuggestedPrice);
    }

    public void SetPrice(SO_ProductData product, int newPrice)
    {
        if (product == null) return;

        EnsureProduct(product);
        _prices[product] = Mathf.Max(1, newPrice);
    }

    public float RollDailyMarket(float minMultiplier, float maxMultiplier)
    {
        float min = Mathf.Max(0.1f, Mathf.Min(minMultiplier, maxMultiplier));
        float max = Mathf.Max(min, maxMultiplier);
        float raw = Random.Range(min, max);
        DailyMarketMultiplier = Mathf.Clamp(Mathf.Round(raw * 20f) / 20f, min, max);
        return DailyMarketMultiplier;
    }

    public float GetDailyFairPrice(SO_ProductData product)
    {
        return product == null ? 0f : product.SuggestedPrice * DailyMarketMultiplier;
    }

    public float GetAcceptChance(SO_ProductData product)
    {
        if (product == null) return 0f;

        float currentPrice = GetPrice(product);
        float fairPrice = GetDailyFairPrice(product);
        if (currentPrice <= fairPrice) return 1f;

        float maxPrice = fairPrice * product.MaxPriceMultiplier;
        if (maxPrice <= fairPrice || currentPrice >= maxPrice) return 0f;

        return Mathf.InverseLerp(maxPrice, fairPrice, currentPrice);
    }

    public bool RollPriceAcceptance(SO_ProductData product)
    {
        float chance = GetAcceptChance(product);
        if (chance >= 1f) return true;
        if (chance <= 0f) return false;
        return Random.value <= chance;
    }

    private void EnsureProduct(SO_ProductData product)
    {
        if (_stock.ContainsKey(product)) return;

        _products.Add(product);
        _stock[product] = Mathf.Max(0, product.StartingStock);
        _pendingOrders[product] = 0;
        _prices[product] = Mathf.Max(1, product.SuggestedPrice);
    }
}
