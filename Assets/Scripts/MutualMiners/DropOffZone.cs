using TMPro;
using Unity.Netcode;
using UnityEngine;

public class DropOffZone : NetworkBehaviour
{
    public NetworkVariable<int> money = new();

    [SerializeField] private TMP_Text Visual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        money.OnValueChanged += (int prevVal, int newVal) =>
        {
            Visual.text = "$" + newVal;
        };

        if (!IsHost) return;

        money.Value = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsHost) return;

        Debug.Log("collision");
        if (collision.TryGetComponent<Resource>(out Resource resource))
        {
            Debug.Log("got rescource");
            money.Value += resource.Value;
            resource.removeResource();
        }
    }
}
