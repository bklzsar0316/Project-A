using UnityEngine;

public enum ProductCategory
{
    Vitamin,
    Protein,
    Natural
}

[CreateAssetMenu(fileName = "Product_", menuName = "Scriptable Objects/Facility/Product")]
public class SO_ProductData : ScriptableObject
{
    [SerializeField] private string productName;
    [SerializeField] private ProductCategory category;
    [SerializeField] private Sprite icon;

    [Header("Ekonomi ve Stok")]
    [SerializeField, Min(0)] private int unitCost = 6;
    [SerializeField, Min(1)] private int suggestedPrice = 10;
    [SerializeField, Min(1.05f)] private float maxPriceMultiplier = 1.6f;
    [SerializeField, Min(0)] private int startingStock = 3;
    [SerializeField, Min(1)] private int orderPackSize = 5;

    public string ProductName => productName;
    public ProductCategory Category => category;
    public Sprite Icon => icon;
    public int UnitCost => unitCost;
    public int SuggestedPrice => suggestedPrice;
    public float MaxPriceMultiplier => maxPriceMultiplier;
    public int StartingStock => startingStock;
    public int OrderPackSize => orderPackSize;
    public int OrderPackCost => unitCost * orderPackSize;
}
