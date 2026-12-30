/// <summary>EventBus uzerinden yayinlanan yeni oyun olaylari.</summary>
public struct FacilityStatsChangedEvent
{
    public int Day;
    public int Money;
    public float Sanity;
    public float MaxSanity;
    public int RemainingVisitors;
}

/// <summary>Penceredeki ziyaretci degisti. Visitor null ise pencere bos.</summary>
public struct CurrentVisitorChangedEvent
{
    public SO_VisitorData Visitor;
}

/// <summary>Teslim edilecek urun degisti. Product null ise bekleyen siparis yok.</summary>
public struct ProductOrderChangedEvent
{
    public SO_ProductData Product;
}

public struct VisitorResolvedEvent
{
    public SO_VisitorData Visitor;
    public VisitorDecision Decision;
    public bool IsCorrect;
    public bool WrongProduct;
    public bool PriceRejected;
    public bool WrongReply;
    public string CustomResponse;
}

/// <summary>Stok, bekleyen siparis, satis fiyati veya gunluk piyasa degistiginde yayinlanir.</summary>
public struct InventoryChangedEvent
{
}

/// <summary>Ekranda kisa sure gorunecek bilgi satiri.</summary>
public struct FacilityMessageEvent
{
    public string Text;

    public FacilityMessageEvent(string text)
    {
        Text = text;
    }
}
