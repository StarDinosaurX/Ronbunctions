using TMPro;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerStats : NetworkBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text points;

    private NetworkVariable<int> currentPoints = new();

    private void Start()
    {
        if (IsHost) currentPoints.Value = 0;

        currentPoints.OnValueChanged += UpdatePoints;

        LobbyManager.Instance.players.OnDictionaryChanged += UpdateName;

        UpdateName();
        UpdatePoints();
    }

    public void AddPoints(int pts)
    {
        if (IsHost) currentPoints.Value += pts;
    }

    private void UpdatePoints(int prev = 0, int curr = 0)
    {
        points.text = "" + currentPoints.Value + " Points";
    }

    private void UpdateName(NetworkDictionaryEvent<ulong, LobbyManager.PlayerInfo> changeEvent = default)
    {
        if (!LobbyManager.Instance.players.ContainsKey(OwnerClientId)) return;
        nameText.text = LobbyManager.Instance.players[OwnerClientId].name.ToString();
    }
}
