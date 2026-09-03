using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public abstract void ToggleVisual(bool active);

    public abstract float UseInteractive(); // returns delay time
}
