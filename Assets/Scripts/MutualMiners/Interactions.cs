using NUnit.Framework;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Interactions : NetworkBehaviour
{

    private List<Interactable> nearby;

    private Interactable held = null;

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

        if (held != null)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                held.UseInteractive();
                held = null;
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
                if (time < 0.0)
                {
                    held = nearest;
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
