using NUnit.Framework;
using TMPro;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using System;
using System.Collections.Generic;

public class MultiPersonPlatform : NetworkBehaviour
{

    [SerializeField] private int numBelowPlayerCount;
    private int currentCount;

    private bool isMoving;
    private bool isMovingForward;

    [SerializeField] private Transform targetObj;
    private Vector2 movePos;
    private Vector2 originalPos;

    [SerializeField] private float moveSpeed;
    private float timer;

    [SerializeField] private TMP_Text display;

    private List<PeakParkPlayerController> currentlyOnTop;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPos = transform.position;
        movePos = targetObj.transform.position;
        currentlyOnTop = new();
        UpdateVisual();
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsHost) return;

        if (isMoving)
        {
            if (isMovingForward)
            {
                timer += moveSpeed * Time.deltaTime;
                if (timer > 1.0)
                {
                    timer = 1.0f;
                    isMoving = false;
                }
            } else
            {
                timer -= moveSpeed * Time.deltaTime;
                if (timer < 0.0)
                {
                    timer = 0.0f;
                    isMoving = false;
                }
            }

            transform.position = Vector2.Lerp(originalPos, movePos, timer);
        }
    }

    private void OnTransformChildrenChanged()
    {
        foreach (PeakParkPlayerController player in currentlyOnTop)
        {
            player.playersTopChanged -= UpdateCount;
        }
        currentlyOnTop.Clear();
        UpdateCount();
        foreach (var controller in transform.GetComponentsInChildren<PeakParkPlayerController>())
        {
            currentlyOnTop.Add(controller);
            controller.playersTopChanged += UpdateCount;
        }
    }

    public void UpdateCount()
    {
        if (!IsHost) return;

        currentCount = GetComponentsInChildren<PeakParkPlayerController>().Length;

        if (currentCount + numBelowPlayerCount >= LobbyManager.Instance.players.Count)
        {
            isMovingForward = true;
            if (timer != 1.0f)
            {
                isMoving = true;
            }
        }
        if (currentCount + numBelowPlayerCount < LobbyManager.Instance.players.Count)
        {
            isMovingForward = false;
            if (timer != 0.0f)
            {
                isMoving = true;
            }
        }

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        int i = LobbyManager.Instance.players.Count - currentCount - numBelowPlayerCount;
        UpdateVisualClientRPC(i);
    }

    [ClientRpc]
    private void UpdateVisualClientRPC(int num)
    {
        display.text = num.ToString();
    }
}
