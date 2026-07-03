using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Game1System : NetworkBehaviour
{
    [SerializeField] private GameObject statsPrefab;
    [SerializeField] private GameObject content;

    private Dictionary<ulong, NetworkObject> playerStats;

    private void Start()
    {
        playerStats = new();
    }

    public void StartGame()
    {

        if (!IsHost) return; // any code after will only be run by the host of the game

        InstantiatePlayers();

        LobbyManager.PlayerJoined += HandleJoin; // HandleJoin gets called when a new player joins the game

        LobbyManager.PlayerDisconected += HandleDisconect; // HandleDisconnect gets called when a player leaved the game


    }

    private void InstantiatePlayers()
    {
        foreach(ulong ClientId in LobbyManager.Instance.players.Keys)
        {
            HandleJoin(ClientId);
        }
    }

    private NetworkObject SpwnObjForClient(GameObject prefab, ulong ClientId)
    {
        Debug.Log("spawning object for client: " + ClientId);
        NetworkObject obj = NetworkManager.Singleton.SpawnManager.InstantiateAndSpawn(prefab.GetComponent<NetworkObject>(), ClientId, true);
        obj.TrySetParent(content);
        return obj;
    }

    private void HandleJoin(ulong ClientId)
    {
        Debug.Log("trying to handle a player joining");
        NetworkObject obj = SpwnObjForClient(statsPrefab, ClientId);
        playerStats[ClientId] = obj;
    }

    private void HandleDisconect(ulong CliendId)
    {
        if (!playerStats.ContainsKey(CliendId)) return;
        Debug.Log("disconnecting player");
        playerStats.Remove(CliendId);
    }

    private void OnDestroy()
    {
        playerStats.Clear();
    }
}
