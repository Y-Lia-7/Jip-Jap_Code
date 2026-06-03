using UnityEngine;

public class MovingKillZone : MonoBehaviour
{
    public Transform spawnPoint1; // Assign in Inspector
    public Transform spawnPoint2;
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;

    private Vector3 target;

    private void Start()
    {
        target = pointB.position;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            target = (target == pointA.position) ? pointB.position : pointA.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.CompareTag("Player1") || collision.CompareTag("Player2"))
        //{
        //    collision.transform.position = CheckpointManager.instance.currentCheckpoint.position;
        //}
        if (collision.CompareTag("Player1"))
        {
            collision.transform.position = spawnPoint1.position;
        }

        if (collision.CompareTag("Player2"))
        {
            collision.transform.position = spawnPoint2.position;
        }
    }
}
