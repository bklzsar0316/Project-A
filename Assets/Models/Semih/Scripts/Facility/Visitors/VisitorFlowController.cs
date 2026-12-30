using System.Collections.Generic;
using Player;
using UnityEngine;

/// <summary>
/// Zil -> ziyaretci gelir -> konusma -> karar -> (urunse teslim) -> sonuc -> ziyaretci cikar.
/// Yardim tesisinin ana ziyaretci akisini yonetir.
/// </summary>
public class VisitorFlowController : MonoBehaviour
{
    private enum Stage
    {
        Empty,
        Arriving,
        Deciding,
        Delivering
    }

    [SerializeField] private FacilityDayController day;
    [SerializeField] private VisitorNPC visitorPrefab;
    [SerializeField] private VisitorDialogueUI dialogueUI;
    [Tooltip("Ilk nokta giris, son nokta pencere onu.")]
    [SerializeField] private Transform[] path;

    private readonly List<VisitorNPC> _leaving = new List<VisitorNPC>();
    private VisitorNPC _current;
    private Stage _stage = Stage.Empty;
    private bool _introHeard;

    public VisitorNPC Current => _current;
    public SO_VisitorData ActiveVisitorData =>
        _current != null && (_stage == Stage.Deciding || _stage == Stage.Delivering)
            ? _current.Data
            : null;
    public bool IsWaitingForVisitor => _stage == Stage.Empty;
    public bool IsWaitingForProduct => _stage == Stage.Delivering;

    private void OnEnable()
    {
        EventBus.Subscribe<BellRingEvent>(OnBellRing);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<BellRingEvent>(OnBellRing);
    }

    public void ResetFlow()
    {
        dialogueUI.Close();
        if (PlayerInteractor.Instance != null && PlayerInteractor.Instance.HeldItem is ProductItem heldProduct)
        {
            heldProduct.ReturnToShelf();
        }
        if (_current != null) Destroy(_current.gameObject);
        foreach (VisitorNPC visitor in _leaving)
        {
            if (visitor != null) Destroy(visitor.gameObject);
        }

        _leaving.Clear();
        _current = null;
        _stage = Stage.Empty;
        PublishCurrent();
    }

    private void OnBellRing(BellRingEvent e)
    {
        if (_stage != Stage.Empty)
        {
            Message("Önce sıradaki ziyaretçiyle ilgilen.");
            return;
        }

        if (!day.TryTakeNextVisitor(out SO_VisitorData data)) return;

        _current = Instantiate(visitorPrefab, path[0].position, path[0].rotation);
        _current.name = "Visitor_" + data.PatientName;
        _current.Initialize(data, this);
        _introHeard = false;
        _stage = Stage.Arriving;
        _current.Walk(path, false, OnArrived);
        Message("Bir ziyaretçi geliyor.");
    }

    private void OnArrived()
    {
        _stage = Stage.Deciding;
        PublishCurrent();
        Message(_current.Data.PatientName + " pencerede bekliyor.");
    }

    public void TalkTo(VisitorNPC visitor)
    {
        if (visitor != _current || dialogueUI.IsOpen) return;

        SO_VisitorData data = _current.Data;
        if (_stage == Stage.Deciding)
        {
            // Ikinci konusmada giris tekrarlanmaz, dogrudan karar gosterilir.
            string[] lines = _introHeard ? new[] { data.RepeatLine } : data.ExaminationDialogues;
            _introHeard = true;
            VisitorReplyOption[] replies = data.HasReplyOptions ? data.ReplyOptions : null;
            dialogueUI.Open(data.PatientName, lines, true, OnHelp, OnReject, replies, OnReplySelected);
        }
        else if (_stage == Stage.Delivering)
        {
            dialogueUI.Open(data.PatientName, new[] { data.WaitingLine },
                false, null, OnReject);
        }
    }

    /// <summary>Elde tutulan urunu penceredeki ziyaretciye verir. Urun teslim alindiysa (veya reddedilip gorusme bittiyse) true.</summary>
    public bool TryDeliver(VisitorNPC visitor, SO_ProductData product)
    {
        if (visitor != _current || _stage != Stage.Delivering)
        {
            Message("Önce konuşup yardım etmeyi kabul et.");
            return false;
        }

        if (product != _current.Data.RequestedProduct)
        {
            Resolve(VisitorDecision.Help, isCorrectOverride: false, wrongProduct: true);
            return true;
        }

        if (day != null && !day.Inventory.RollPriceAcceptance(product))
        {
            Resolve(VisitorDecision.Help, isCorrectOverride: false, priceRejected: true);
            return true;
        }

        if (day != null) day.TryConsumeProduct(product);

        Resolve(VisitorDecision.Help);
        return true;
    }

    private void OnHelp()
    {
        if (_stage != Stage.Deciding) return;

        SO_VisitorData data = _current.Data;
        if (data.RequestType == VisitorRequestType.Product && data.RequestedProduct != null)
        {
            _stage = Stage.Delivering;
            PublishOrder(data.RequestedProduct);
            Message("Raftan " + data.RequestedProduct.ProductName + " al ve ziyaretçiye ver.");
            return;
        }

        Resolve(VisitorDecision.Help);
    }

    private void OnReplySelected(VisitorReplyOption option)
    {
        if (_stage != Stage.Deciding || _current == null || option == null) return;

        bool shouldHelp = _current.Data.CorrectDecision == VisitorDecision.Help;
        bool isCorrect = shouldHelp && option.IsCorrect;
        bool wrongReply = shouldHelp && !option.IsCorrect;
        Resolve(
            VisitorDecision.Help,
            isCorrectOverride: isCorrect,
            wrongReply: wrongReply,
            customResponse: option.Response);
    }

    private void OnReject()
    {
        if (_stage == Stage.Deciding || _stage == Stage.Delivering) Resolve(VisitorDecision.Reject);
    }

    private void Resolve(
        VisitorDecision decision,
        bool? isCorrectOverride = null,
        bool wrongProduct = false,
        bool priceRejected = false,
        bool wrongReply = false,
        string customResponse = null)
    {
        VisitorNPC visitor = _current;
        visitor.Session.SetDecision(decision == VisitorDecision.Help ? PatientDecision.Treat : PatientDecision.Reject);
        visitor.Session.CompleteCase();

        _current = null;
        _stage = Stage.Empty;
        _leaving.Add(visitor);
        visitor.Walk(path, true, () =>
        {
            _leaving.Remove(visitor);
            Destroy(visitor.gameObject);
        });

        bool isCorrect = isCorrectOverride ?? (decision == visitor.Data.CorrectDecision);

        PublishCurrent();
        EventBus.Publish(new VisitorResolvedEvent
        {
            Visitor = visitor.Data,
            Decision = decision,
            IsCorrect = isCorrect,
            WrongProduct = wrongProduct,
            PriceRejected = priceRejected,
            WrongReply = wrongReply,
            CustomResponse = customResponse
        });
    }

    private void PublishCurrent()
    {
        EventBus.Publish(new CurrentVisitorChangedEvent { Visitor = _current != null ? _current.Data : null });
        PublishOrder(null);
    }

    private static void PublishOrder(SO_ProductData product)
    {
        EventBus.Publish(new ProductOrderChangedEvent { Product = product });
    }

    private static void Message(string text)
    {
        EventBus.Publish(new FacilityMessageEvent(text));
    }
}
