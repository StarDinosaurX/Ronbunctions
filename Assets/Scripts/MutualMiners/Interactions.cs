using NUnit.Framework;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class Interactions : NetworkBehaviour
{

    private List<Interactable> nearby;
    [SerializeField] private MinerPlayerController playerController;
    [SerializeField] private NetworkTransform networkTransform;

    private Interactable held = null;

    private float timer;

    private void Start()
    {
        nearby = new();
    }

    private void Update()
    {
        foreach (Interactable obj in nearby)
        {
            obj.ToggleVisual(false);
        }

        if (timer > 0)
        {
            timer -= Time.deltaTime;
            return;
        }


        if (held != null)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                held.UseInteractive();
                playerController.canMove = true;
                held = null;
                return;
            }
            if (held is Vehicle)
            {
                playerController.canMove = false;
                transform.parent.localPosition = held.transform.localPosition;

                Vehicle.Controlls controlls = new();

                if (Input.GetKey(KeyCode.A)) controlls.left = true;
                if (Input.GetKey(KeyCode.D)) controlls.right = true;
                if (Input.GetKey(KeyCode.W)) controlls.up = true;
                if (Input.GetKey(KeyCode.S)) controlls.down = true;

                ((Vehicle)held).UseServerRPC(controlls);
            }
            return;
        }

        Interactable nearest = null;
        foreach (Interactable obj in nearby)
        {
            if (nearest == null)
            {
                nearest = obj;
            } else
            {
                if ((obj.transform.position - transform.position).magnitude < 
                    (nearest.transform.position - transform.position).magnitude)
                {
                    nearest = obj;
                }
            }
        }

        if (nearest != null)
        {
            nearest.ToggleVisual(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                float time = nearest.UseInteractive();
                if (time <= 0.0)
                {
                    held = nearest;
                } else
                {
                    timer = time;
                }

            }
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsOwner) return;
        Interactable interactable;
        if (collision.TryGetComponent<Interactable>(out interactable))
        {
            nearby.Add(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsOwner) return;
        Interactable interactable;
        if (collision.TryGetComponent<Interactable>(out interactable))
        {
            interactable.ToggleVisual(false);
            nearby.Remove(interactable);
        }
    }
}
