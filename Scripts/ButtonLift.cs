using UnityEngine;

public class ButtonLift : MonoBehaviour
{
    public Transform platform;
    public Transform startPoint;
    public Transform endPoint;
    public float speed = 3f;

    private int playersOnButton = 0;
    private bool isActive = false;

    private void Update()
    {
        if (isActive)
        {
            platform.position = Vector3.MoveTowards(
                platform.position,
                endPoint.position,
                speed * Time.deltaTime
            );
        }
        else
        {
            platform.position = Vector3.MoveTowards(
                platform.position,
                startPoint.position,
                speed * Time.deltaTime
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1") || collision.CompareTag("Player2"))
        {
            playersOnButton++;
            isActive = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1") || collision.CompareTag("Player2"))
        {
            playersOnButton--;

            if (playersOnButton <= 0)
                isActive = false;
        }
    }
}