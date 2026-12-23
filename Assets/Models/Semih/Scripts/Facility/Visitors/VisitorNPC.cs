using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Penceredeki ziyaretci. Ayni nesnedeki PatientNPC yalnizca termometre ve tabletin okudugu oturumu tasir.
/// Bu bilesen prefabda PatientNPC'den ONCE durmalidir: PlayerInteractor ilk IInteractable'i kullanir.
/// Yurumeyi PatientWalker yapar; yol, her parcasi 1,5 m'den uzun duz cizgilerden olusur.
/// </summary>
public class VisitorNPC : MonoBehaviour, IInteractable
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

    public void Walk(Transform[] path, bool reverse, Action onArrived)
    {
        StopAllCoroutines();
        StartCoroutine(WalkRoutine(path, reverse, onArrived));
    }

    private IEnumerator WalkRoutine(Transform[] path, bool reverse, Action onArrived)
    {
        for (int i = 1; i < path.Length; i++)
        {
            Transform target = path[reverse ? path.Length - 1 - i : i];
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;
            bool last = i == path.Length - 1;
            Quaternion rotation = last || direction.sqrMagnitude < 0.001f
                ? target.rotation
                : Quaternion.LookRotation(direction);

            // PatientWalker bu sicramayi LateUpdate'te yakalayip yurumeye cevirir.
            transform.SetPositionAndRotation(target.position, rotation);
            // Cagri kare dongusunun disindan geldiyse LateUpdate henuz calismamis olabilir; bir kare daha bekle.
            yield return null;
            if (!walker.IsWalking) yield return null;

            while (walker.IsWalking)
            {
                float bob = Mathf.Abs(Mathf.Sin(Time.time * bobSpeed)) * bobHeight;
                body.transform.localPosition = _bodyPosition + Vector3.up * bob;
                yield return null;
            }
        }

        body.transform.localPosition = _bodyPosition;
        onArrived?.Invoke();
    }
}
