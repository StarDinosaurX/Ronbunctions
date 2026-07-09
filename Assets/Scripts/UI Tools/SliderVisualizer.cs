using TMPro;
using UnityEngine;

public class SliderVisualizer : MonoBehaviour
{
    public void UpdateVisuals(float num)
    {
        GetComponent<TMP_Text>().text = num.ToString();
    }
}
