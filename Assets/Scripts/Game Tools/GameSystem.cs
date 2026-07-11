using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public abstract class GameSystem : NetworkBehaviour
{
    public UnityEvent StartedGame;
    public UnityEvent EndedGame;

    // call method when starting the game, best to have setting ocurr beforehand
    protected void StartGame()
    {
        InstantiatePlayers();
        NetworkManager.Singleton.OnClientConnectedCallback += HandleJoin; // HandleJoin gets called when a new player joins the game
        NetworkManager.Singleton.OnClientDisconnectCallback += HandleDisconnect; // HandleDisconnect gets called when a player leaved the game
        GameStartedClientRPC();
    }

    [ClientRpc]
    protected void GameStartedClientRPC() // signal for every client
    {
        StartedGame?.Invoke();
    }

    [ClientRpc]
    protected void GameEndedClientRPC() // signal for every client
    {
        StartedGame?.Invoke();
    }

    // spawns a networkObject for all players, sets owner to ClientId, sets parent to parent
    // returns the spawned networkObject
    public static NetworkObject SpwnObjForClient(GameObject prefab, ulong ClientId, GameObject parent)
    {
        Debug.Log("spawning object for client: " + ClientId);
        NetworkObject obj = NetworkManager.Singleton.SpawnManager.InstantiateAndSpawn(prefab.GetComponent<NetworkObject>(), ClientId, true);
        obj.TrySetParent(parent);
        return obj;
    }

    protected void InstantiatePlayers()
    {
        foreach(ulong ClientId in LobbyManager.Instance.players.Keys)
        {
            HandleJoin(ClientId);
        }
    }

    protected abstract void HandleJoin(ulong ClientId); // code to handle a new player joining the game

    protected abstract void HandleDisconnect(ulong ClientId); // code to hande a current player disconnecting the game
}
