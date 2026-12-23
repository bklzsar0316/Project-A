using System.Collections.Generic;
using UnityEngine;

/// <summary>Ziyaretci yaklasinca iki kanadi yana kayan, uzaklasinca kapanan cam kapi.</summary>
public class AutoDoor : MonoBehaviour
{
    [SerializeField] private Transform leftLeaf;
    [SerializeField] private Transform rightLeaf;
    [Tooltip("Sag kanadin acilirken kaydigi yon ve mesafe. Sol kanat tersine kayar.")]
    [SerializeField] private Vector3 slide = new Vector3(0f, 0f, 1.08f);
    [SerializeField, Min(0f)] private float openDistance = 2.4f;
    [SerializeField, Min(0.1f)] private float speed = 1.8f;

    private Vector3 _leftClosed;
    private Vector3 _rightClosed;
    private float _amount;

    private void Awake()
    {
        _leftClosed = leftLeaf.localPosition;
        _rightClosed = rightLeaf.localPosition;
    }

    private void Update()
    {
        float target = IsVisitorNear() ? 1f : 0f;
        if (Mathf.Approximately(_amount, target)) return;

        _amount = Mathf.MoveTowards(_amount, target, speed * Time.deltaTime);
        float eased = Mathf.SmoothStep(0f, 1f, _amount);
        leftLeaf.localPosition = _leftClosed - slide * eased;
        rightLeaf.localPosition = _rightClosed + slide * eased;
    }

    private bool IsVisitorNear()
    {
        IReadOnlyList<VisitorNPC> visitors = VisitorNPC.Active;
        for (int i = 0; i < visitors.Count; i++)
        {
            Vector3 offset = visitors[i].transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude < openDistance * openDistance) return true;
        }
        return false;
    }
}
