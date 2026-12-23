using Player;
using UnityEngine;

/// <summary>
/// Raftan alinan urun. Termometreyle ayni TryHold / ReleaseHeld duzenini kullanir.
/// Stok sinirsizdir: teslim edilen urun rafa geri doner.
/// </summary>
public class ProductItem : MonoBehaviour, IInteractable
{
    [SerializeField] private SO_ProductData data;
    [SerializeField] private VisitorFlowController flow;
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private Camera playerCam;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private Collider itemCollider;
    [SerializeField] private float useDistance = 4f;

    private Transform _shelfParent;
    private Vector3 _shelfPosition;
    private Quaternion _shelfRotation;

    public static ProductItem Held { get; private set; }
    public SO_ProductData Data => data;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Held = null;
    }

    private void Awake()
    {
        _shelfParent = transform.parent;
        _shelfPosition = transform.localPosition;
        _shelfRotation = transform.localRotation;
    }

    public void Interact()
    {
        if (Held == this) Use();
        else PickUp();
    }

    private void PickUp()
    {
        if (!interactor.TryHold(this)) return;

        Held = this;
        itemCollider.enabled = false;
        transform.SetParent(holdPoint, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    private void Use()
    {
        Ray ray = playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, useDistance))
        {
            VisitorNPC visitor = hit.collider.GetComponentInParent<VisitorNPC>();
            if (visitor != null)
            {
                if (flow.TryDeliver(visitor, data)) ReturnToShelf();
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

    private void ReturnToShelf()
    {
        transform.SetParent(_shelfParent, false);
        transform.localPosition = _shelfPosition;
        transform.localRotation = _shelfRotation;
        itemCollider.enabled = true;
        Held = null;
        interactor.ReleaseHeld(this);
    }

    private void OnDestroy()
    {
        if (Held != this) return;
        Held = null;
        if (interactor != null) interactor.ReleaseHeld(this);
    }
}
