using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Services.Matchmaker.Models;
using UnityEngine;

[GenerateSerializationForType(typeof(LobbyManager.PlayerInfo))]
public class LobbyManager : NetworkBehaviour
{
    public static LobbyManager Instance { get; private set; }

    // all information to be shared about the player
    public struct PlayerInfo : INetworkSerializable, IEquatable<PlayerInfo>
    {
        public FixedString32Bytes name;

        void INetworkSerializable.NetworkSerialize<T>(BufferSerializer<T> serializer)
        {
            serializer.SerializeValue(ref name);
        }

        bool IEquatable<PlayerInfo>.Equals(PlayerInfo other)
        {
            return name.Equals(other.name);
        }
    }

    public NetworkDictionary<ulong, PlayerInfo> players { get; private set; } = new(); // mapping of player IDs to player info
    public NetworkVariable<ulong> host { get; private set; } = new(); // ID of the current host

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
            }
        };
        RelayManager.leftLobby += () =>
        {
            if (!IsHost)
            {
                NetworkManager.Singleton.OnClientConnectedCallback += ClientConnected;
            }
            players.Clear();
        };
    }

    private void ClientConnected(ulong ClientId)
    {
        Debug.Log("Connection Started with Id: " + ClientId);

        // make first player host
        if (players.Count == 0) host.Value = ClientId;

        // create default client info
        players.Add(ClientId, new() { name = "Player " +  ClientId });
    }

    private void ClientDisconnected(ulong ClientId)
    {
        // if you disconnected dont blow up codebase, if host disconnected disconnect safely
        if (!NetworkManager.Singleton.IsHost)
        {
            if (ClientId == NetworkManager.Singleton.LocalClientId)
            {
                RelayManager.LeaveRelay();
            }
            return;
        }
        if (ClientId == NetworkManager.Singleton.LocalClientId) return;
             
        Debug.Log("Connection ended with Id: " + ClientId);

        if (players.ContainsKey(ClientId)) players.Remove(ClientId);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void UpdateServerInfoServerRPC(PlayerInfo info, RpcParams rpcParams = default)
    {
        Debug.Log("request to change info from Id: " + rpcParams.Receive.SenderClientId);

        // update client info
        players[rpcParams.Receive.SenderClientId] = info;
    }
}
