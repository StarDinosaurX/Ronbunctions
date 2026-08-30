using System;
using System.Collections.Generic;
using Mono.Cecil.Cil;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PeakParkPlayerController : NetworkBehaviour
{

    [SerializeField] private float speedFactor;
    [SerializeField] private float jumpFactor;

    private new Rigidbody2D rigidbody2D;
    private NetworkObject networkObject;
    [SerializeField] private TriggerSignals standingDetection;

    private List<GameObject> playersTop;

    private bool canJump;

    public event Action playersTopChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playersTop = new();

        if (IsOwner)
        {
            rigidbody2D = GetComponent<Rigidbody2D>();
            networkObject = GetComponent<NetworkObject>();

            canJump = true;

            standingDetection.TriggerEnter += JumpOn;
            standingDetection.TriggerExit += JumpOff;
        }

        standingDetection.TriggerEnter += AddPlayersTop;
        standingDetection.TriggerExit += RemovePlayersTop;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner) return;

        float direction = 0.0f;

        if (Input.GetKey(KeyCode.A)) direction -= speedFactor;
        if (Input.GetKey(KeyCode.D)) direction += speedFactor;
        rigidbody2D.linearVelocityX = direction;

        if (Input.GetKeyDown(KeyCode.Space) && canJump)
        {
            rigidbody2D.linearVelocityY = jumpFactor;
        }

    }

    private void JumpOn(Collider2D collision)
    {
        if (collision.TryGetComponent<NetworkObject>(out _))
        {
            networkObject.TrySetParent(collision.gameObject);
        }
        canJump = true;
    }

    private void AddPlayersTop(Collider2D collision)
    {
            PeakParkPlayerController controller;
            if (collision.TryGetComponent<PeakParkPlayerController>(out controller))
            {
                controller.playersTop.Add(gameObject);
                controller.playersTopChanged?.Invoke();
            }
    }

    private void JumpOff(Collider2D collision)
    {
        if (collision.TryGetComponent<NetworkObject>(out _))
        {
            networkObject.TryRemoveParent();
        }
        canJump = false;
    }

    private void RemovePlayersTop(Collider2D collision)
    {
            PeakParkPlayerController controller;
            if (collision.TryGetComponent<PeakParkPlayerController>(out controller))
            {
                controller.playersTop.Remove(gameObject);
                controller.playersTopChanged?.Invoke();           
            }
    }

    public int PlayersOnTop()
    {
        return playersTop.Count;
    }
}
