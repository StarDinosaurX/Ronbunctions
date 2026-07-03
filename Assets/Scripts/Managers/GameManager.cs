using System;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    private const string SELECTION_SCENE = "SelectionScreen";
    private const string STARTING_SCENE = "Management";


    public static event Action SceneChange;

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
        RelayManager.joinedLobby += () =>
        {
            LoadGame(SELECTION_SCENE);
        };
        RelayManager.leftLobby += () =>
        {
            SceneManager.LoadScene(STARTING_SCENE);
        };
    }

    public static void LoadGame(string gameName)
    {
        Instance.InstancedLoadGame(gameName);
    }

    public void InstancedLoadGame(string gameName)
    {
        if (!IsHost) return;
        NetworkManager.Singleton.SceneManager.LoadScene(gameName, LoadSceneMode.Single);
    }
}
