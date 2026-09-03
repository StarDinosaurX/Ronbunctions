using Unity.Netcode;
using UnityEngine;

public class ButtonPopup : MonoBehaviour
{
    [SerializeField] private GameObject visual;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckifOwner(collision, true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        CheckifOwner(collision, false);
    }

    private void CheckifOwner(Collider2D collision, bool active)
    {
        NetworkBehaviour behaviour;
        if (collision.TryGetComponent<NetworkBehaviour>(out behaviour))
        {
            if (behaviour.IsOwner)
            {
                visual.SetActive(active);
            }
        }
    }
}
