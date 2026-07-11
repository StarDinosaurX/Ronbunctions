using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PeakParkPlayerController : NetworkBehaviour
{

    [SerializeField] private float speedFactor;
    [SerializeField] private float jumpFactor;

    private new Rigidbody2D rigidbody2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner) return;

        float direction = 0.0f;

        if (Input.GetKey(KeyCode.A)) direction -= speedFactor;
        if (Input.GetKey(KeyCode.D)) direction += speedFactor;
        rigidbody2D.linearVelocityX = direction;

        if (Input.GetKeyDown(KeyCode.Space)) rigidbody2D.linearVelocityY = jumpFactor;

    }
}
