using System;
using UnityEngine;

public class DriveInteractor : Vehicle
{
    [SerializeField] private GameObject vehicle;
    private new Rigidbody2D rigidbody;

    [SerializeField] private float speedFactor;

    private void Start()
    {
        rigidbody = vehicle.GetComponent<Rigidbody2D>();
    }

    protected override void Use(Controlls controlls)
    {
        Vector2 movement = Vector2.zero;

        if (controlls.left) movement.x -= 1;
        if (controlls.right) movement.x += 1;
        if (controlls.up) movement.y += 1;
        if (controlls.down) movement.y -= 1;

        rigidbody.MovePosition(rigidbody.position + movement.normalized * speedFactor * Time.deltaTime);
    }
}
