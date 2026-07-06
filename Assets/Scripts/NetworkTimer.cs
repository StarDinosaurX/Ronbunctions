using JetBrains.Annotations;
using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class NetworkTimer : NetworkBehaviour
{
    public NetworkVariable<int> Timer = new();
    private float ServerTimer;

    [SerializeField] private TMP_Text visual;

    private bool isRunning;

    public event Action RunOut;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isRunning = false;

        if (visual != null)
        {
            Timer.OnValueChanged += UpdateVisual;
            UpdateVisual(0, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isRunning && IsHost)
        {
            ServerTimer -= Time.deltaTime;
            if (Timer.Value != (int)ServerTimer)
            {
                Timer.Value = (int)ServerTimer;
            }
            if (ServerTimer < 0)
            {
                isRunning = false;
                RunOut?.Invoke();
            }
        }
    }

    private void UpdateVisual(int prev, int curr)
    {
        visual.text = "" + Timer.Value;
    }

    public void SetTimer(float time)
    {
        if (!IsHost) return;
        isRunning = false;
        ServerTimer = time;
        Timer.Value = (int)time;
    }

    public void StartTimer(bool start)
    {
        if (!IsHost) return;
        isRunning = start;
    }
}
