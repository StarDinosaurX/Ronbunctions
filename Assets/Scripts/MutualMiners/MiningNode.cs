using Unity.Netcode;
using UnityEngine;

public class MiningNode : Interactable
{
    [SerializeField] private GameObject RescourcePrefab;
    [SerializeField] private float RescourceSpawnOffset;

    protected override void UseInteractiveServerSide(RpcParams rpcParams)
    {
        Debug.Log("thanks for mining");
        var obj = GameSystem.SpwnObjForClient(RescourcePrefab, LobbyManager.Instance.host.Value, gameObject);
        obj.transform.position = gameObject.transform.position;
        obj.transform.position += (Vector3)(Random.onUnitCircle * RescourceSpawnOffset);
        obj.TryRemoveParent(true);
    }
}
