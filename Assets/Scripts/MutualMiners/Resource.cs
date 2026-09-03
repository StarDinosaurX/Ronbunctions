using Unity.Netcode;
using UnityEngine;

public class Resource : Interactable
{
    [SerializeField] private NetworkObject networkObject;
    [SerializeField] private Vector3 HoldingPos;
    private bool isHeld = false;


    public override float UseInteractive(GameObject user)
    {
        if (isHeld)
        {
            isHeld = false;
            networkObject.TryRemoveParent();
            transform.position = user.transform.position;
            return 0;
        } else
        {
            isHeld = true;
            networkObject.TrySetParent(user);
            transform.localPosition = HoldingPos;
            return -1.0f;
        }
    }
}
