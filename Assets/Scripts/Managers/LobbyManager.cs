using System;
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


    public static event Action lobbyUpdate;

    public static event Action<ulong> PlayerJoined;
    public static event Action<ulong> PlayerDisconected;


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

        GameManager.SceneChange += HostOnlyUIUpdate;

        RelayManager.joinedLobby += () =>
        {
            if (!IsHost)
            {
                NetworkManager.Singleton.OnClientConnectedCallback -= ClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= ClientDisconnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += ClientLeft;
            }
            HostOnlyUIUpdate();
        };
        RelayManager.leftLobby += () =>
        {
            if (!IsHost)
            {
                NetworkManager.Singleton.OnClientConnectedCallback += ClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += ClientDisconnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= ClientLeft;
            }
            players = new();
            LobbyManager.lobbyUpdate?.Invoke();
            HostOnlyUIUpdate();
        };
    }

    private void ClientConnected(ulong ClientId)
    {
        Debug.Log("Connection Started with Id: " + ClientId);

        // make first player host
        if (players.Count == 0) host = ClientId;

        // create default client info
        PlayerInfo playerInfo = new()
        {
            name = "Player " + ClientId
        };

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

        PlayerInfoUpdateClientRPC(ClientId, true, playerInfo);
    }

    [ClientRpc]
    private void RecieveLobbyInfoClientRPC(ulong ClientId, PlayerInfo info, ClientRpcParams rpcParams = default)
    {
        players[ClientId] = info;
    }

    [ClientRpc]
    private void RecieveHostInfoClientRPC(ulong HostId, ClientRpcParams rpcParams = default)
    {
        host = HostId;
    }

    [ClientRpc]
    private void PlayerInfoUpdateClientRPC(ulong ClientId, bool newClient, PlayerInfo info)
    {
        players[ClientId] = info;
        if(newClient) LobbyManager.PlayerJoined?.Invoke(ClientId);
        LobbyManager.lobbyUpdate?.Invoke();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void UpdateServerInfoServerRPC(PlayerInfo info, RpcParams rpcParams = default)
    {
        Debug.Log("request to change info from Id: " + rpcParams.Receive.SenderClientId);

        // check player info here
        
        PlayerInfoUpdateClientRPC(rpcParams.Receive.SenderClientId, false, info);
    }

    private void ClientDisconnected(ulong ClientId)
    {
        if (ClientId == NetworkManager.Singleton.LocalClientId)
        {
            Debug.Log("I have disconnected");
            return;
        }
        Debug.Log("Connection ended with Id: " + ClientId);
        PlayerRemoveClientRPC(ClientId);
    }

    [ClientRpc]
    private void PlayerRemoveClientRPC(ulong ClientId)
    {
        LobbyManager.PlayerDisconected?.Invoke(ClientId);
        if (players.ContainsKey(ClientId)) players.Remove(ClientId);
        LobbyManager.lobbyUpdate?.Invoke();
    }

    private void ClientLeft(ulong ClientId)
    {
        if (ClientId == NetworkManager.Singleton.LocalClientId)
        {
            RelayManager.LeaveRelay();
        }
    }

    public void HostOnlyUIUpdate()
    {
        foreach( GameObject obj in GameObject.FindGameObjectsWithTag("HostOnly"))
        {
            obj.SetActive(IsHost);
        }
    }
}
