using UnityEngine;

public class KillZone : MonoBehaviour
{
    public Transform spawnPoint1; // Assign in Inspector
    public Transform spawnPoint2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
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