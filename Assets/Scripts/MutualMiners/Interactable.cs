using Unity.Netcode;
using UnityEngine;

public abstract class Interactable : NetworkBehaviour
{
    [SerializeField] private GameObject visual;

    public void ToggleVisual(bool active)
    {
        visual.SetActive(active);
    }

    public abstract float UseInteractive(GameObject user); // returns delay time
}
