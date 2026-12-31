using UnityEngine;

/// <summary>
/// Dert anlatan ve teknik yardim isteyen ziyaretciyi pencereden odasina yurutur, konusmayi orada bitirir.
/// Urun isteyenlere karismaz. Prefabda VisitorNPC'den ONCE durmalidir: PlayerInteractor ilk IInteractable'i kullanir.
/// VisitorFlowController'daki OnReject, OnHelp ve OnReplySelected metotlarini adlariyla cagirir.
/// </summary>
public class VisitorRoomGuest : MonoBehaviour, IInteractable
{
    private enum Place
    {
        Window,
        Walking,
        InRoom,
        Leaving
    }

    [SerializeField] private VisitorNPC visitor;

    private VisitorFlowController _flow;
    private VisitorDialogueUI _dialogue;
    private VisitorRooms.Room _room;
    private Place _place = Place.Window;
    private bool _introHeard;

    private void OnEnable()
    {
        EventBus.Subscribe<VisitorResolvedEvent>(OnResolved);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<VisitorResolvedEvent>(OnResolved);
    }

    private void Start()
    {
        _flow = FindAnyObjectByType<VisitorFlowController>();
        _dialogue = FindAnyObjectByType<VisitorDialogueUI>();
        if (VisitorRooms.Instance != null && visitor.Data != null)
        {
            _room = VisitorRooms.Instance.Find(visitor.Data.RequestType);
        }
    }

    public void Interact()
    {
        if (_room == null || _flow == null || _dialogue == null)
        {
            visitor.Interact();
            return;
        }

        if (_flow.Current != visitor || _dialogue.IsOpen) return;

        SO_VisitorData data = visitor.Data;
        if (_place == Place.Window)
        {
            string[] lines = _introHeard ? new[] { data.RepeatLine } : data.ExaminationDialogues;
            _introHeard = true;
            _dialogue.Open(data.PatientName, lines, true, GoToRoom, Reject);
        }
        else if (_place == Place.InRoom)
        {
            _dialogue.Open(data.PatientName, new[] { data.RepeatLine }, true, Help, Reject,
                data.HasReplyOptions ? data.ReplyOptions : null, Reply);
        }
    }

    private void GoToRoom()
    {
        _place = Place.Walking;
        visitor.Walk(_room.route, false, () => _place = Place.InRoom);
        EventBus.Publish(new FacilityMessageEvent(
            visitor.Data.PatientName + " " + _room.directionName + " gidiyor. Peşinden git."));
    }

    private void Help()
    {
        _flow.SendMessage("OnHelp", SendMessageOptions.RequireReceiver);
    }

    private void Reject()
    {
        _flow.SendMessage("OnReject", SendMessageOptions.RequireReceiver);
    }

    private void Reply(VisitorReplyOption option)
    {
        _flow.SendMessage("OnReplySelected", option, SendMessageOptions.RequireReceiver);
    }

    // Akis, ziyaretciyi pencere yolundan cikarir. Odadaysa duvardan gecmesin diye yolu burada degistiririz.
    private void OnResolved(VisitorResolvedEvent e)
    {
        if (_place != Place.InRoom || e.Visitor != visitor.Data) return;

        _place = Place.Leaving;
        visitor.Walk(VisitorRooms.Instance.BuildExit(_room), false, () => Destroy(gameObject));
    }
}
