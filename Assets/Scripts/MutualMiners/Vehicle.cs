using Unity.Netcode;
using UnityEngine;

public abstract class Vehicle : Interactable
{
    public struct Controlls : INetworkSerializable
    {
        public bool up;
        public bool down;
        public bool left;
        public bool right;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref up);
            serializer.SerializeValue(ref down);
            serializer.SerializeValue(ref left);
            serializer.SerializeValue(ref right);
        }
    }


    [SerializeField] private NetworkObject vehicleNetwork;
    private NetworkObject user = null;
    private new Collider2D collider = null;

    protected override void UseInteractiveServerSide(RpcParams rpcParams = default)
    {
        if (user == null)
        {
            user = MutualMinersSystems.instance.players[rpcParams.Receive.SenderClientId];
            user.TrySetParent(vehicleNetwork);
            user.gameObject.transform.localPosition = gameObject.transform.localPosition;
            if (collider == null)
            {
                collider = GetComponent<Collider2D>();
            }
            collider.enabled = false;
            
        } else
        {
            user.TryRemoveParent();
            user = null;
            if (collider == null)
            {
                collider = GetComponent<Collider2D>();
            }
            collider.enabled = true;
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void UseServerRPC(Controlls controlls, RpcParams rpcParams = default)
    {
        if (user == MutualMinersSystems.instance.players[rpcParams.Receive.SenderClientId])
        {
            Use(controlls);
        }
    }

    protected abstract void Use(Controlls controlls);
}
