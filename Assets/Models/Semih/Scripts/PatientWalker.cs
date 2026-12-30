using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ziyaretciyi verilen nokta dizisi veya hedef konum boyunca sabit hizda yurutur.
/// Yururken collider'lari kapatir, hedefe varinca eski durumlarina dondurur.
/// </summary>
[DisallowMultipleComponent]
public class PatientWalker : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;

    private readonly List<Vector3> _route = new List<Vector3>();
    private Collider[] _colliders;
    private bool[] _colliderStates;
    private Quaternion _finalRotation;
    private Action _onArrived;
    private int _routeIndex;
    private bool _walking;

    public bool IsWalking => _walking;

    private void Awake()
    {
        EnsureCollidersCached();
    }

    public void WalkPath(Transform[] path, bool reverse, Action onArrived = null)
    {
        if (path == null || path.Length < 2)
        {
            Stop();
            onArrived?.Invoke();
            return;
        }

        _route.Clear();
        for (int i = 1; i < path.Length; i++)
        {
            Transform point = path[reverse ? path.Length - 1 - i : i];
            if (point != null) _route.Add(point.position);
        }

        if (_route.Count == 0)
        {
            Stop();
            onArrived?.Invoke();
            return;
        }

        Transform lastPoint = path[reverse ? 0 : path.Length - 1];
        StartWalking(lastPoint != null ? lastPoint.rotation : transform.rotation, onArrived);
    }

    public void WalkTo(Vector3 target, Quaternion finalRotation, Action onArrived = null)
    {
        _route.Clear();
        _route.Add(target);
        StartWalking(finalRotation, onArrived);
    }

    public void Stop()
    {
        _onArrived = null;
        _route.Clear();
        _routeIndex = 0;

        if (!_walking) return;
        RestoreColliders();
        _walking = false;
    }

    private void StartWalking(Quaternion finalRotation, Action onArrived)
    {
        EnsureCollidersCached();
        _finalRotation = finalRotation;
        _onArrived = onArrived;
        _routeIndex = 0;

        if (!_walking)
        {
            for (int i = 0; i < _colliders.Length; i++)
            {
                if (_colliders[i] == null) continue;
                _colliderStates[i] = _colliders[i].enabled;
                _colliders[i].enabled = false;
            }
        }

        _walking = true;
    }

    private void Update()
    {
        if (_walking) Step(Time.deltaTime);
    }

    private void Step(float dt)
    {
        if (_routeIndex >= _route.Count)
        {
            Arrive();
            return;
        }

        Vector3 waypoint = _route[_routeIndex];
        Vector3 position = transform.position;
        Vector3 next = Vector3.MoveTowards(position, waypoint, speed * dt);

        Vector3 flat = waypoint - position;
        flat.y = 0f;
        if (flat.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);

        transform.position = next;

        if ((waypoint - next).sqrMagnitude < 0.0001f)
        {
            _routeIndex++;
            if (_routeIndex >= _route.Count) Arrive();
        }
    }

    private void Arrive()
    {
        transform.rotation = _finalRotation;
        RestoreColliders();
        _walking = false;

        Action callback = _onArrived;
        _onArrived = null;
        callback?.Invoke();
    }

    private void EnsureCollidersCached()
    {
        if (_colliders != null) return;
        _colliders = GetComponentsInChildren<Collider>(true);
        _colliderStates = new bool[_colliders.Length];
    }

    private void RestoreColliders()
    {
        if (_colliders == null) return;
        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] != null) _colliders[i].enabled = _colliderStates[i];
        }
    }
}
