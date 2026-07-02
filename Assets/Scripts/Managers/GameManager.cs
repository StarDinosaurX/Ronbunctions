using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    private string currentGame;

    private const string SELECTION_SCENE = "SelectionScreen";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentGame = SELECTION_SCENE;

        NetworkManager.Singleton.OnClientConnectedCallback += ClientConnected;

        RelayManager.joinedLobby += () =>
        {
            //SceneManager.LoadScene(currentGame);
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
        };
    }

    private void ClientConnected(ulong ClientId)
    {

        ClientRpcParams rpcParams = new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new ulong[] { ClientId }
            }
        };
        SyncGameClientRPC(currentGame, rpcParams);
    }

    [ClientRpc]
    private void SyncGameClientRPC(string currGame, ClientRpcParams rpcParams = default)
    {
        SceneManager.LoadScene(currGame);
    }

    public static void LoadGame(string gameName)
    {
        GameManager.Instance.LoadGameClientRPC(gameName);
    }

    [ClientRpc]
    private void LoadGameClientRPC(string gameName)
    {
        SceneManager.LoadScene(gameName);
    }

}
