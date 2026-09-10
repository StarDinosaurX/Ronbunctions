using Unity.Netcode;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class Resource : Interactable
{
    [SerializeField] private NetworkObject networkObject;
    [SerializeField] private Vector3 HoldingPos;
    private bool isHeld = false;

    //[ServerRpc(RequireOwnership = false)]
    protected override void UseInteractiveServerSide(RpcParams rpcParams)
    {
        if (isHeld)
        {
            isHeld = false;
            networkObject.TryRemoveParent();
            Debug.Log("removing parent");
            networkObject.transform.position = MutualMinersSystems.instance.players[rpcParams.Receive.SenderClientId].transform.position;
        }
        else
        {
            isHeld = true;
            networkObject.TrySetParent(MutualMinersSystems.instance.players[rpcParams.Receive.SenderClientId]);
            Debug.Log("setting parent");
            networkObject.transform.localPosition = HoldingPos;
        }
    }
}
