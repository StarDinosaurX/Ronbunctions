using Unity.Netcode;
using UnityEngine;

public class MiningNode : Interactable
{
    [SerializeField] private GameObject RescourcePrefab;
    [SerializeField] private Vector3 RescourceSpawnOffset;

    public override float UseInteractive(GameObject user)
    {
        Debug.Log("thanks for mining");
        var obj = GameSystem.SpwnObjForClient(RescourcePrefab, LobbyManager.Instance.host.Value, gameObject);
        obj.transform.position = Vector3.zero;
        obj.TryRemoveParent();
        obj.transform.position += RescourceSpawnOffset;
        return 1.0f;
    }
}
