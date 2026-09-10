using Unity.Netcode;
using UnityEngine;

public class MiningNode : Interactable
{
    [SerializeField] private GameObject RescourcePrefab;
    [SerializeField] private Vector3 RescourceSpawnOffset;

    protected override void UseInteractiveServerSide(RpcParams rpcParams)
    {
        Debug.Log("thanks for mining");
        var obj = GameSystem.SpwnObjForClient(RescourcePrefab, LobbyManager.Instance.host.Value, gameObject);
        obj.transform.localPosition = Vector3.zero;
        obj.TryRemoveParent();
        obj.transform.position += RescourceSpawnOffset;
    }
}
