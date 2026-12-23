using TMPro;
using UnityEngine;

/// <summary>Danisma penceresinin ustundeki sira tabelasi. Her ziyaretcide bir sonraki numarayi gosterir.</summary>
public class QueueSign : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private string emptyText = "BEKLEYİN";

    private int _number;

    private void OnEnable()
    {
        EventBus.Subscribe<CurrentVisitorChangedEvent>(OnVisitorChanged);
        label.text = emptyText;
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<CurrentVisitorChangedEvent>(OnVisitorChanged);
    }

    private void OnVisitorChanged(CurrentVisitorChangedEvent e)
    {
        label.text = e.Visitor != null ? "SIRA " + ++_number : emptyText;
    }
}
