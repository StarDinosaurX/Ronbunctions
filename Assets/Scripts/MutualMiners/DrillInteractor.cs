using System.Threading;
using UnityEngine;

public class DrillInteractor : Vehicle
{
    [SerializeField] private Transform spherePos;
    [SerializeField] private float sphereRadius;

    [SerializeField] private float speedFactor;

    private float timer;

    protected override void Use(Controlls controlls)
    {
        if (timer <= 0 && controlls.right)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(spherePos.position, sphereRadius);
            foreach (Collider2D collision in colliders)
            {
                if (collision.TryGetComponent<MiningNode>(out MiningNode node))
                {
                    float time = node.UseInteractive();
                    timer = time / speedFactor;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }
}
