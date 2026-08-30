using System;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using UnityEngine;

public class MutualMinersSystems : GameSystem
{
    [SerializeField] private GameObject playerPrefab;

    public Action playerUpdate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!IsHost) return;

        StartGame();
    }

    protected override void HandleJoin(ulong ClientId)
    {
        Debug.Log("Player joining: " + ClientId);
        GameSystem.SpwnObjForClient(playerPrefab, ClientId, gameObject);
        playerUpdateClientRPC();
    }

    protected override void HandleDisconnect(ulong ClientId)
    {
        Debug.Log("Player disconnecting: " + ClientId);
        playerUpdateClientRPC();
    }

    [ClientRpc]
    public void playerUpdateClientRPC()
    {
        playerUpdate?.Invoke();
    }
}
