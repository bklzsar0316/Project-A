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

    public string ProductName => productName;
    public ProductCategory Category => category;
    public Sprite Icon => icon;
}
