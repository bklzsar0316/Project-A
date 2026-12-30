using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Penceredeki ziyaretci. Ayni nesnedeki PatientNPC yalnizca termometre ve tabletin okudugu oturumu tasir.
/// Bu bilesen prefabda PatientNPC'den ONCE durmalidir: PlayerInteractor ilk IInteractable'i kullanir.
/// Yurumeyi PatientWalker yapar.
/// </summary>
public class VisitorNPC : MonoBehaviour, IInteractable, IProductReceiver
{
    [SerializeField] private PatientNPC patient;
    [SerializeField] private PatientWalker walker;
    [SerializeField] private MeshFilter body;
    [SerializeField] private float bobHeight = 0.035f;
    [SerializeField] private float bobSpeed = 11f;

    private static readonly List<VisitorNPC> ActiveVisitors = new List<VisitorNPC>();

    private VisitorFlowController _flow;
    private Vector3 _bodyPosition;

    /// <summary>Sahnedeki butun ziyaretciler (gelen, bekleyen, giden). Otomatik kapi kullanir.</summary>
    public static IReadOnlyList<VisitorNPC> Active => ActiveVisitors;

    public SO_VisitorData Data { get; private set; }
    public PatientSession Session { get; private set; }

    private void Awake()
    {
        _bodyPosition = body.transform.localPosition;
    }

    private void OnEnable()
    {
        ActiveVisitors.Add(this);
    }

    private void OnDisable()
    {
        ActiveVisitors.Remove(this);
    }

    public void Initialize(SO_VisitorData data, VisitorFlowController flow)
    {
        Data = data;
        _flow = flow;
        Session = new PatientSession(data);
        Session.StartCase();
        patient.Initialize(Session);
        if (data.BodyMesh != null) body.sharedMesh = data.BodyMesh;
    }

    public void Interact()
    {
        if (_flow != null) _flow.TalkTo(this);
    }

    public bool TryReceiveProduct(SO_ProductData product)
    {
        return _flow != null && _flow.TryDeliver(this, product);
    }

    public void Walk(Transform[] path, bool reverse, Action onArrived)
    {
        walker.WalkPath(path, reverse, () =>
        {
            body.transform.localPosition = _bodyPosition;
            onArrived?.Invoke();
        });
    }

    private void Update()
    {
        if (walker == null || !walker.IsWalking) return;

        float bob = Mathf.Abs(Mathf.Sin(Time.time * bobSpeed)) * bobHeight;
        body.transform.localPosition = _bodyPosition + Vector3.up * bob;
    }
}
