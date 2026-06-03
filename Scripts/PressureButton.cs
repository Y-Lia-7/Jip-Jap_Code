using UnityEngine;

public class PressureButton : MonoBehaviour
{
    public GameObject bridge; // Assign in Inspector
    private int playersOnButton = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1") || collision.CompareTag("Player2"))
        {
            playersOnButton++;
            bridge.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1") || collision.CompareTag("Player2"))
        {
            playersOnButton--;
            if (playersOnButton <= 0)
                bridge.SetActive(false);
        }
    }
}