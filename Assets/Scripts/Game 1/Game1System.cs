using NUnit.Framework;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;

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

    public void StartGame()
    {

        if (!IsHost) return; // any code after will only be run by the host of the game

        InstantiatePlayers();

        LobbyManager.PlayerJoined += HandleJoin; // HandleJoin gets called when a new player joins the game

        LobbyManager.PlayerDisconected += HandleDisconect; // HandleDisconnect gets called when a player leaved the game

        SetupBtns();

        Timer.SetTimer(time);
        Timer.StartTimer(true);
        Timer.RunOut += showChoices;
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
            int randnum = Random.Range(0, dartsPrefabs.Count);
            NetworkObject obj = SpwnObjForClient(dartsPrefabs[randnum], LobbyManager.Instance.host, dartsGrid);
            Choices.Add(i, obj);
            obj.GetComponent<Darts>().setIndex(i);
            i++;
        }
    }

    private void showChoices()
    {
        foreach(ulong Client in playerChoice.Keys)
        {
            if (playerChoice[Client] == -1) continue;
            Choices[playerChoice[Client]].GetComponent<Darts>().placeNameClientRPC(LobbyManager.Instance.players[Client].name);
        }
        Timer.SetTimer(0.0f);
    }

    private void OnDestroy()
    {
        playerStats.Clear();
    }
}
