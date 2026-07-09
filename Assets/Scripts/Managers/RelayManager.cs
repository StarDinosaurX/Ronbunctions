using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RelayManager : NetworkBehaviour
{
    
    public static RelayManager Instance {  get; private set; } // static instance singleton

    public string joinCode { get; private set; } = null; // code for joining the lobby

    public static event Action joinedLobby; // Action event for when you join a lobby
    public static event Action leftLobby; // Action event for when you left a lobby
    public static event Action joinFail; // Action event for when you fail to join a lobby

    private const int LOBBY_MAX = 8; // max number of players who can join the lobby
    private const string PROTOCOL_TYPE = "wss"; // networking

    private const string DEFAULT_SCENE = "Management";

    // ensure singeton
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private async void Start()
    {
        // sync with unity services
        await UnityServices.InitializeAsync();

        AuthenticationService.Instance.SignedIn += () =>
        {
            Debug.Log("signed in" + AuthenticationService.Instance.PlayerId);
        };

        // sign in to unity services (Anonymously)
        await AuthenticationService.Instance.SignInAnonymouslyAsync();

        DontDestroyOnLoad(gameObject);
    }

    public static async void CreateRelay()
    {
        try
        {
            // create relay
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(LOBBY_MAX - 1);
            Instance.joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            Debug.Log(Instance.joinCode);

            // start host
            RelayServerData relayServerData = AllocationUtils.ToRelayServerData(allocation, PROTOCOL_TYPE);
            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);
            NetworkManager.Singleton.StartHost();

            // send signal
            RelayManager.joinedLobby?.Invoke();

        }
        catch (RelayServiceException e)
        {
            Debug.Log(e);
        }
    }

    public static async void JoinRelay(string joinCode)
    {
        if (joinCode.Length == 0) return;
        try
        {
            Debug.Log("Joining relay with code: " + joinCode);

            // join Relay
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
            RelayServerData relayServerData = AllocationUtils.ToRelayServerData(joinAllocation, PROTOCOL_TYPE);

            // start client
            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);
            NetworkManager.Singleton.StartClient();

            // send signal
            RelayManager.joinedLobby?.Invoke();

        }
        catch (RelayServiceException e)
        {
            // send failiure signal
            RelayManager.joinFail?.Invoke();
            Debug.Log(e);
        }
    }

    public static void LeaveRelay(bool isTrue = true)
    {
        Debug.Log("leaving the relay");

        // send signal
        RelayManager.leftLobby?.Invoke();

        // shut down client
        NetworkManager.Singleton.Shutdown();
        Instance.joinCode = null;

        SceneManager.LoadScene(DEFAULT_SCENE);
    }


}
