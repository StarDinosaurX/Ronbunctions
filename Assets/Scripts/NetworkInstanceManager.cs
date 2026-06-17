using UnityEngine;

public class NetworkInstanceManager : MonoBehaviour
{
    private static NetworkInstanceManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
}
