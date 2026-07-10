using System.Runtime.CompilerServices;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    private static LobbyUI Instance;

    [SerializeField] private GameObject lobbyInfoPnl;
    [SerializeField] private GameObject HostingBtns;

    [SerializeField] private TMP_Text playersText;
    [SerializeField] private TMP_Text hostText;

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
        LobbyManager.Instance.players.OnDictionaryChanged += UpdateUI;

        RelayManager.joinedLobby += () =>
        {
            lobbyInfoPnl.SetActive(true);
            HostingBtns.SetActive(false);
        };
        RelayManager.leftLobby += () =>
        {
            lobbyInfoPnl.SetActive(false);
            HostingBtns.SetActive(true);
        };

        DontDestroyOnLoad(gameObject);
    }

    private void UpdateUI(NetworkDictionaryEvent<ulong, LobbyManager.PlayerInfo> changeEvent)
    {
        if (RelayManager.Instance.joinCode != null)
        {
            hostText.text = "Join Code: " + RelayManager.Instance.joinCode;
        } else
        {
            hostText.text = "";
        }

        playersText.text = "";
        foreach (ulong Id in LobbyManager.Instance.players.Keys)
        {
            playersText.text += LobbyManager.Instance.players[Id].name;
            if (Id == LobbyManager.Instance.host.Value) playersText.text += " (Host)";
            playersText.text += "\n";
        }

        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("HostOnly"))
        {
            obj.SetActive(NetworkManager.Singleton.IsHost);
        }

    }

    public void ChangeName(string Name)
    {
        if (Name.Length == 0 || LobbyManager.Instance.players == null) return;
        LobbyManager.PlayerInfo info = LobbyManager.Instance.players[NetworkManager.Singleton.LocalClientId];
        info.name = Name;
        LobbyManager.Instance.UpdateServerInfoServerRPC(info); 
    }
}
