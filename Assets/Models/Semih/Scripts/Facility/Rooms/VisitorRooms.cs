using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Hangi talebin hangi odaya gittigini ve yurume noktalarini tutar. Sahnede bir tane bulunur.</summary>
public class VisitorRooms : MonoBehaviour
{
    [Serializable]
    public class Room
    {
        [Tooltip("Mesajda gorunur, ornek: dert odasına")]
        public string directionName;
        public VisitorRequestType requestType;
        [Tooltip("Ilk nokta pencere onu, son nokta odada durulacak yer.")]
        public Transform[] route;
    }

    [Tooltip("Ziyaretcinin giris yolu: ilk nokta disarisi, son nokta pencere onu.")]
    [SerializeField] private Transform[] entrancePath;
    [SerializeField] private Room[] rooms;

    public static VisitorRooms Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>Bu talep icin oda yoksa null doner; ziyaretci pencerede kalir.</summary>
    public Room Find(VisitorRequestType type)
    {
        if (rooms == null) return null;
        foreach (Room room in rooms)
        {
            if (room.requestType == type && room.route != null && room.route.Length > 1) return room;
        }
        return null;
    }

    /// <summary>Odadan disari: oda yolu tersten, sonra giris yolu tersten (pencere onu atlanir).</summary>
    public Transform[] BuildExit(Room room)
    {
        var exit = new List<Transform>();
        for (int i = room.route.Length - 1; i > 0; i--) exit.Add(room.route[i]);
        for (int i = entrancePath.Length - 2; i >= 0; i--) exit.Add(entrancePath[i]);
        return exit.ToArray();
    }
}
