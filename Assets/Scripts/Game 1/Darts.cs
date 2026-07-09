using TMPro;
using Unity.Netcode;
using UnityEngine;

public class Darts : NetworkBehaviour
{
    public int boardValue;

    [SerializeField] private Transform NameTagPlacement;
    [SerializeField] private GameObject NameTagPrefab;

    private NetworkVariable<int> boardIndex = new();

    public void setIndex(int val)
    {
        if (!IsHost) return;
        boardIndex.Value = val;
    }

    [ClientRpc]
    public void placeNameClientRPC(string Name)
    {
        GameObject obj = Instantiate(NameTagPrefab);
        obj.GetComponent<TMP_Text>().text = Name;
        obj.transform.SetParent(NameTagPlacement);
    }

    public void ChooseDart()
    {
        chooseBtnRPC();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void chooseBtnRPC(RpcParams rpcParams = default)
    {
        Game1System.MakeChoice(rpcParams.Receive.SenderClientId, boardIndex.Value);
    }
}
