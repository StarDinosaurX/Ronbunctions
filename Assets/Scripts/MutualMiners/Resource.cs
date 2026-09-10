using System;
using Unity.Netcode;
using UnityEngine;

public class Resource : Interactable
{
    [SerializeField] private NetworkObject networkObject;
    [SerializeField] private Vector3 HoldingPos;
    [field: SerializeField] public int Value { get; private set; }

    private bool isHeld = false;

    private new Collider2D collider;

    private void Start()
    {
        collider = GetComponent<Collider2D>();
    }

    //[ServerRpc(RequireOwnership = false)]
    protected override void UseInteractiveServerSide(RpcParams rpcParams)
    {
        if (isHeld)
        {
            isHeld = false;
            //collider.enabled = true;
            networkObject.TryRemoveParent();
            //Debug.Log("removing parent");

            networkObject.transform.position = MutualMinersSystems.instance.players[rpcParams.Receive.SenderClientId].transform.position;
        }
        else
        {
            isHeld = true;
            //collider.enabled = false; 
            networkObject.TrySetParent(MutualMinersSystems.instance.players[rpcParams.Receive.SenderClientId]);
            //Debug.Log("setting parent");

            networkObject.transform.localPosition = HoldingPos;
        }
    }

    public void removeResource()
    {
        networkObject.Despawn();
    }
}
