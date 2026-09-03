using NUnit.Framework;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Interactions : NetworkBehaviour
{
    private List<Interactable> nearby;

    private void Start()
    {
        nearby = new();
    }

    private void Update()
    {
        Interactable nearest = null;
        foreach (Interactable obj in nearby)
        {
            obj.ToggleVisual(false);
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
                nearest.UseInteractive(gameObject);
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
