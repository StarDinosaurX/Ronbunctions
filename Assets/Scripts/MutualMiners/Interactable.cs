using Unity.Netcode;
using UnityEngine;

public abstract class Interactable : NetworkBehaviour
{
    [SerializeField] protected GameObject visual;
    [SerializeField] protected float Delay;

    public void ToggleVisual(bool active)
    {
        visual.SetActive(active);
    }

    public float UseInteractive()
    {
        UseInteractiveServerRPC();
        return Delay;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void UseInteractiveServerRPC(RpcParams rpcParams = default)
    {
        UseInteractiveServerSide(rpcParams);
    }

    protected abstract void UseInteractiveServerSide(RpcParams rpcParams);
}
