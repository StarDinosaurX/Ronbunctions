using UnityEngine;

public class CameraFitter : MonoBehaviour
{
    [SerializeField] private float fittingSpeed;

    [SerializeField] private float minDist;
    [SerializeField] private float maxDist;

    [SerializeField] private MutualMinersSystems mutualMinersSystems;

    private GameObject[] players;
    private Camera camera;

    private void Start()
    {
        UpdatePlayerList();

        mutualMinersSystems.playerUpdate += UpdatePlayerList;

        camera = GetComponent<Camera>();
    }

    public void UpdatePlayerList()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
    }

    private void Update()
    {
        Vector2 avg = Vector2.zero;
        foreach (var player in players)
        {
            avg += (Vector2)player.transform.position;
        }
        avg /= players.Length;

        Vector2 dist = avg - (Vector2)transform.position;

        transform.position = transform.position + (Vector3)dist * fittingSpeed;

        float farthest = 0;
        foreach (var player in players)
        {
            float distance = (player.transform.position - transform.position).magnitude;
            if (distance > farthest)
            {
                farthest = distance;
            }
        }

        camera.orthographicSize = Mathf.Clamp(farthest/2, minDist, maxDist);

    }
}
