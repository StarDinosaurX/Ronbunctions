using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using UnityEngine;

public class MutualMinersSystems : GameSystem
{
    public static MutualMinersSystems instance { get; private set; }

    [SerializeField] private GameObject playerPrefab;

    public Dictionary<ulong, NetworkObject> players { get; private set; }

    public Action playerUpdate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!IsHost) return;

        players = new();
        instance = this;

        StartGame();
    }

    protected override void HandleJoin(ulong ClientId)
    {
        Debug.Log("Player joining: " + ClientId);
        var obj = GameSystem.SpwnObjForClient(playerPrefab, ClientId, gameObject);
        players.Add(ClientId, obj);
        obj.TryRemoveParent();
        playerUpdateClientRPC();
    }

    protected override void HandleDisconnect(ulong ClientId)
    {
        Debug.Log("Player disconnecting: " + ClientId);
        players.Remove(ClientId);
        playerUpdateClientRPC();
    }

    [ClientRpc]
    public void playerUpdateClientRPC()
    {
        playerUpdate?.Invoke();
    }
}
