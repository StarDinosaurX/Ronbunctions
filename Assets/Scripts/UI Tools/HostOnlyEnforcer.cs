using Unity.Netcode;
using UnityEngine;

public class HostOnlyEnforcer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnforceHostVision();
    }

    private void OnEnable()
    {
        EnforceHostVision();
    }

    private void EnforceHostVision()
    {
        if (!NetworkManager.Singleton.IsHost)
        {
            gameObject.SetActive(false);
        }
    }
}
