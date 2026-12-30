using TMPro;
using UnityEngine;

/// <summary>FatihMonitor ekraninda penceredeki ziyaretcinin kaydini gosterir.</summary>
public class VisitorTerminalUI : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text requestText;
    [SerializeField] private TMP_Text noteText;
    [SerializeField] private VisitorFlowController flow;

    private void Awake()
    {
        Show(null);
    }

    private void OnEnable()
    {
        EventBus.Subscribe<CurrentVisitorChangedEvent>(OnVisitorChanged);
        if (flow == null) flow = FindAnyObjectByType<VisitorFlowController>();
        Show(flow != null ? flow.ActiveVisitorData : null);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<CurrentVisitorChangedEvent>(OnVisitorChanged);
    }

    private void OnVisitorChanged(CurrentVisitorChangedEvent e)
    {
        Show(e.Visitor);
    }

    private void Show(SO_VisitorData visitor)
    {
        bool has = visitor != null;
        nameText.text = has ? visitor.PatientName : "Pencere boş";
        requestText.text = has ? RequestLabel(visitor.RequestType) + ": " + visitor.RequestSummary : "Ziyaretçi çağırmak için zili çal.";
        noteText.text = has ? "Kayıt notu: " + visitor.RegistryNote : "";
    }

    private static string RequestLabel(VisitorRequestType type)
    {
        switch (type)
        {
            case VisitorRequestType.Product: return "Ürün";
            case VisitorRequestType.TechnicalSupport: return "Teknik yardım";
            default: return "Dert";
        }
    }
}
