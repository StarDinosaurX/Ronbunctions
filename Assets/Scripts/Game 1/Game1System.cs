using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Game1System : NetworkBehaviour
{

    public static Game1System Instance;

    [SerializeField] private GameObject statsPrefab;
    [SerializeField] private GameObject content;

    [SerializeField] private List<GameObject> dartsPrefabs;
    [SerializeField] private GameObject dartsGrid;

    private Dictionary<ulong, NetworkObject> playerStats;
    private Dictionary<int, NetworkObject> Choices;
    private Dictionary<ulong, int> playerChoice;

    [SerializeField] private NetworkTimer Timer;

    [SerializeField] private float time;

    public UnityEvent StartedGame;
    public UnityEvent EndedGame;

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
        playerStats = new();
        Choices = new();
        playerChoice = new();
    }
    
    public void SetTime(float newTime)
    {
        time = newTime;
    }

    public void StartGame()
    {

        if (!IsHost) return; // any code after will only be run by the host of the game

        InstantiatePlayers();

        GameStartedClientRPC();

        NetworkManager.Singleton.OnClientConnectedCallback += HandleJoin; // HandleJoin gets called when a new player joins the game

        NetworkManager.Singleton.OnClientDisconnectCallback += HandleDisconect; // HandleDisconnect gets called when a player leaved the game

        SetupBtns();

        Timer.SetTimer(time);
        Timer.StartTimer(true);
        Timer.RunOut += showChoices;

    }

    public void ContinueGame()
    {
        GameStartedClientRPC();

        foreach (NetworkObject obj in Choices.Values)
        {
            obj.Despawn();
        }
        Choices.Clear();
        foreach (ulong ClientId in playerStats.Keys)
        {
            MakeChoice(ClientId, -1);
        }

        SetupBtns();

        Timer.SetTimer(time);
        Timer.StartTimer(true);
    }

    [ClientRpc]
    private void GameStartedClientRPC()
    {
        StartedGame.Invoke();
    }

    private void InstantiatePlayers()
    {
        foreach(ulong ClientId in LobbyManager.Instance.players.Keys)
        {
            HandleJoin(ClientId);
        }
    }

    private NetworkObject SpwnObjForClient(GameObject prefab, ulong ClientId, GameObject parent)
    {
        Debug.Log("spawning object for client: " + ClientId);
        NetworkObject obj = NetworkManager.Singleton.SpawnManager.InstantiateAndSpawn(prefab.GetComponent<NetworkObject>(), ClientId, true);
        obj.TrySetParent(parent);
        return obj;
    }

    private void HandleJoin(ulong ClientId)
    {
        Debug.Log("trying to handle a player joining");
        NetworkObject obj = SpwnObjForClient(statsPrefab, ClientId, content);
        playerStats[ClientId] = obj;
        MakeChoice(ClientId, -1);
    }

    private void HandleDisconect(ulong CliendId)
    {
        if (!playerStats.ContainsKey(CliendId)) return;
        Debug.Log("disconnecting player");
        playerStats.Remove(CliendId);
        playerChoice.Remove(CliendId);
    }

    public static void MakeChoice(ulong ClientId, int choice)
    {
        Instance.playerChoice[ClientId] = choice;
    }

    private void SetupBtns()
    {
        int i = 0;
        foreach(ulong Client in playerStats.Keys)
        {
            int randnum = UnityEngine.Random.Range(0, dartsPrefabs.Count);
            NetworkObject obj = SpwnObjForClient(dartsPrefabs[randnum], LobbyManager.Instance.host.Value, dartsGrid);
            Choices.Add(i, obj);
            obj.GetComponent<Darts>().setIndex(i);
            i++;
        }
    }

    private void showChoices()
    {
        Dictionary<int, List<ulong>> pairedChoices = new();
        foreach(ulong Client in playerChoice.Keys)
        {
            if (playerChoice[Client] == -1) continue;
            Choices[playerChoice[Client]].GetComponent<Darts>().placeNameClientRPC(LobbyManager.Instance.players[Client].name.ToString());
            if (!pairedChoices.ContainsKey(playerChoice[Client]))
            {
                pairedChoices.Add(playerChoice[Client], new());
            }
            pairedChoices[playerChoice[Client]].Add(Client);
        }

        foreach(int index in pairedChoices.Keys)
        {
            int pointsToAdd = Choices[index].GetComponent<Darts>().boardValue;
            if (pairedChoices[index].Count == 1)
            {
                playerStats[pairedChoices[index][0]].GetComponent<PlayerStats>().AddPoints(pointsToAdd);
            }
            else if (pairedChoices[index].Count > 2)
            {
                foreach(ulong ClientId in pairedChoices[index])
                {
                    playerStats[ClientId].GetComponent<PlayerStats>().AddPoints(-pointsToAdd);
                }
            }
        }
        GameEndedClientRPC();
        Timer.SetTimer(0.0f);
    }

    [ClientRpc]
    private void GameEndedClientRPC()
    {
        EndedGame.Invoke();
    }

    new private void OnDestroy()
    {
        playerStats.Clear();
    }
}
