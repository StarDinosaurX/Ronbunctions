using Unity.Netcode;
using UnityEngine;

public class MinerPlayerController : NetworkBehaviour
{
    [SerializeField] private float speedFactor;
    public bool canMove = true;

    private new Rigidbody2D rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!IsOwner) return;
        rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner) return;

        if (canMove)
        {
            Vector2 movement = Vector2.zero;

            if (Input.GetKey(KeyCode.A)) movement.x -= 1;
            if (Input.GetKey(KeyCode.D)) movement.x += 1;
            if (Input.GetKey(KeyCode.W)) movement.y += 1;
            if (Input.GetKey(KeyCode.S)) movement.y -= 1;

            rigidbody.MovePosition(rigidbody.position + movement.normalized * speedFactor * Time.deltaTime);
        }
    }


}
