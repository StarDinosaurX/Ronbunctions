using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class LobbyManager : NetworkBehaviour
{
    public static LobbyManager Instance { get; private set; }

    // all information to be shared about the player
    public struct PlayerInfo : INetworkSerializable
    {
        public string name;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref name);
        }
    }

    public Dictionary<ulong, PlayerInfo> players { get; private set; } = new(); // mapping of player IDs to player info
    public ulong host { get; private set; } // ID of the current host

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += ClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += ClientDisconnected;

        RelayManager.joinedLobby += () =>
        {
            if (!IsHost)
            {
                NetworkManager.Singleton.OnClientConnectedCallback -= ClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= ClientDisconnected;
                NetworkManager.Singleton.OnServerStopped += RelayManager.LeaveRelay;
            }
        };
        RelayManager.leftLobby += () =>
        {
            if (!IsHost)
            {
                NetworkManager.Singleton.OnClientConnectedCallback += ClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += ClientDisconnected;
                NetworkManager.Singleton.OnServerStopped -= RelayManager.LeaveRelay;
            }
            players = new();
        };
    }

    private void ClientConnected(ulong ClientId)
    {
        Debug.Log("Connection Started with Id: " + ClientId);

        // make first player host
        if (players.Count == 0) host = ClientId;

        // create default client info
        PlayerInfo playerInfo = new(); 
        playerInfo.name = "Player " + ClientId;

        // update new client with old client info
        ClientRpcParams rpcParams = new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new ulong[] { ClientId }
            }
        };
        foreach (ulong Id in players.Keys)
        {
            RecieveLobbyInfoClientRPC(Id, players[Id], rpcParams);
        }
        RecieveHostInfoClientRPC(host, rpcParams);

        // update new client info for all clients
        PlayerInfoUpdateClientRPC(ClientId, playerInfo);
    }

    [ClientRpc]
    private void RecieveLobbyInfoClientRPC(ulong ClientId, PlayerInfo info, ClientRpcParams rpcParams = default)
    {
        players[ClientId] = info;
    }

    [ClientRpc]
    private void RecieveHostInfoClientRPC(ulong HostId, ClientRpcParams rpcParams = default)
    {
        host = host;
    }

    [ClientRpc]
    private void PlayerInfoUpdateClientRPC(ulong ClientId, PlayerInfo info)
    {
        players[ClientId] = info;
    }

    [ServerRpc]
    public void UpdateServerInfoServerRPC(PlayerInfo info, ServerRpcParams rpcParams = default)
    {
        Debug.Log("request to change info from Id: " + rpcParams.Receive.SenderClientId);

        // check player info here
        
        PlayerInfoUpdateClientRPC(rpcParams.Receive.SenderClientId, info);
    }

    private void ClientDisconnected(ulong ClientId)
    {
        Debug.Log("Connection ended with Id: " + ClientId);
        PlayerRemoveClientRPC(ClientId);
    }

    [ClientRpc]
    private void PlayerRemoveClientRPC(ulong ClientId)
    {
        if (players.ContainsKey(ClientId)) players.Remove(ClientId);
    }
}
