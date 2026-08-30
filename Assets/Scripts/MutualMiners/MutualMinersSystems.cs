using System.Runtime.CompilerServices;
using UnityEngine;

public class MutualMinersSystems : GameSystem
{
    [SerializeField] private GameObject playerPrefab;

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
    }

    protected override void HandleDisconnect(ulong ClientId)
    {
        Debug.Log("Player disconnecting: " + ClientId);
    }
}
