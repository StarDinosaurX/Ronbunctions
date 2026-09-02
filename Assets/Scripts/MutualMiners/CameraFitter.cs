using Unity.Netcode;
using UnityEngine;

public class CameraFitter : MonoBehaviour
{
    [SerializeField] private float fittingSpeed;
    [SerializeField] private float cameraMoveSpeed;
    [SerializeField] private float minDist;
    [SerializeField] private float maxDist;
    [SerializeField] private Vector3 maxDistLocation;
    [SerializeField] private Vector2 playerCamOffset;

    [SerializeField] private float deltaFix;

    private bool zoomedOut = false;
    private new Camera camera;
    private GameObject player;

    private void Start()
    {
        camera = GetComponent<Camera>();
        CheckPlayer();
        
    }

    private void Update()
    {
        if (!zoomedOut && Input.mouseScrollDelta.y < 0) zoomedOut = true;
        else if (zoomedOut && Input.mouseScrollDelta.y > 0) zoomedOut = false;

        if (zoomedOut)
        {
            transform.position += fittingSpeed * Time.deltaTime * (maxDistLocation - transform.position);
            camera.orthographicSize += (maxDist - camera.orthographicSize) * fittingSpeed * Time.deltaTime;

            if ((maxDistLocation - transform.position).magnitude < deltaFix) transform.position = maxDistLocation;
            if (Mathf.Abs(maxDist - camera.orthographicSize) < deltaFix) camera.orthographicSize = maxDist;
        } else
        {
            if (player != null || CheckPlayer())
            {
                float speed;
                if (camera.orthographicSize == minDist)
                {
                    speed = cameraMoveSpeed;
                } else
                {
                    speed = fittingSpeed;
                }

                transform.position += speed * Time.deltaTime * (player.transform.position + (Vector3)playerCamOffset - transform.position);
            }
            camera.orthographicSize += (minDist - camera.orthographicSize) * fittingSpeed * Time.deltaTime;

            if (Mathf.Abs(minDist - camera.orthographicSize) < deltaFix) camera.orthographicSize = minDist;
        }

        transform.position = new Vector3(transform.position.x, transform.position.y, -10);
    }

    private bool CheckPlayer()
    {
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Player"))
        {
            if (obj.GetComponent<MinerPlayerController>().IsOwner)
            {
                player = obj.GetComponent<MinerPlayerController>().gameObject;
                return true;
            }
        }
        return false;
    }
}
