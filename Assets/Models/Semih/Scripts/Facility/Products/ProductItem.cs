using Player;
using UnityEngine;

/// <summary>
/// Raftan alinan urun. Sadece kendi urun verisini tasir; sahne nesnelerini veya ziyaretci sinifini tanimaz.
/// Teslim etme islemi IProductReceiver arayuzu uzerinden yapilir.
/// </summary>
public class ProductItem : MonoBehaviour, IInteractable
{
    [SerializeField] private SO_ProductData data;
    [SerializeField, Min(0.01f)] private float holdScaleMultiplier = 1f;
    [SerializeField, Min(0.1f)] private float useDistance = 4f;

    private Transform _shelfParent;
    private Vector3 _shelfPosition;
    private Quaternion _shelfRotation;
    private Vector3 _shelfScale;
    private Collider[] _colliders;
    private bool[] _colliderStates;
    private bool _isHeld;

    public SO_ProductData Data => data;

    private void Awake()
    {
        _shelfParent = transform.parent;
        _shelfPosition = transform.localPosition;
        _shelfRotation = transform.localRotation;
        _shelfScale = transform.localScale;
        _colliders = GetComponentsInChildren<Collider>(true);
        _colliderStates = new bool[_colliders.Length];
    }

    public void Interact()
    {
        if (_isHeld) Use();
        else PickUp();
    }

    private void PickUp()
    {
        PlayerInteractor interactor = PlayerInteractor.Instance;
        if (data == null || interactor == null || interactor.ProductHoldPoint == null) return;

        FacilityDayController day = FacilityDayController.Instance;
        if (day != null && !day.Inventory.HasStock(data))
        {
            EventBus.Publish(new FacilityMessageEvent(
                data.ProductName + " stoğu tükendi! Bilgisayardan sipariş ver."));
            return;
        }

        if (!interactor.TryHold(this)) return;

        _isHeld = true;
        DisableColliders();
        transform.SetParent(interactor.ProductHoldPoint, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = _shelfScale * holdScaleMultiplier;
    }

    private void Use()
    {
        PlayerInteractor interactor = PlayerInteractor.Instance;
        if (interactor == null) return;

        if (interactor.TryRaycast(out RaycastHit hit, useDistance, QueryTriggerInteraction.Ignore))
        {
            IProductReceiver receiver = hit.collider.GetComponentInParent<IProductReceiver>();
            if (receiver != null)
            {
                if (receiver.TryReceiveProduct(data)) ReturnToShelf();
                return;
            }

            if (hit.collider.GetComponentInParent<ProductShelf>() != null)
            {
                ReturnToShelf();
                return;
            }
        }

        EventBus.Publish(new FacilityMessageEvent("Ürünü ziyaretçiye ver ya da rafa bakıp geri koy."));
    }

    public void ReturnToShelf()
    {
        if (!_isHeld) return;

        transform.SetParent(_shelfParent, false);
        transform.localPosition = _shelfPosition;
        transform.localRotation = _shelfRotation;
        transform.localScale = _shelfScale;
        RestoreColliders();
        _isHeld = false;

        if (PlayerInteractor.Instance != null)
        {
            PlayerInteractor.Instance.ReleaseHeld(this);
        }
    }

    private void DisableColliders()
    {
        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] == null) continue;
            _colliderStates[i] = _colliders[i].enabled;
            _colliders[i].enabled = false;
        }
    }

    private void RestoreColliders()
    {
        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] != null) _colliders[i].enabled = _colliderStates[i];
        }
    }

    private void OnDestroy()
    {
        if (!_isHeld) return;
        _isHeld = false;
        if (PlayerInteractor.Instance != null)
        {
            PlayerInteractor.Instance.ReleaseHeld(this);
        }
    }
}
