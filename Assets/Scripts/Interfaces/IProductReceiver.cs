/// <summary>
/// Elde tutulan bir urunu teslim alabilen nesneler icin ortak arayuz.
/// </summary>
public interface IProductReceiver
{
    bool TryReceiveProduct(SO_ProductData product);
}
