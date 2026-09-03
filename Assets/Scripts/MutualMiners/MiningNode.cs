using UnityEngine;

public class MiningNode : Interactable
{
    [SerializeField] private GameObject visual;

    public override void ToggleVisual(bool active)
    {
        visual.SetActive(active);
    }

    public override float UseInteractive()
    {
        Debug.Log("thanks for mining");
        return 1.0f;
    }
}
