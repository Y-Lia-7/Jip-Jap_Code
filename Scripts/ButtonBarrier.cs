using UnityEngine;

public class ButtonBarrier : MonoBehaviour
{
    public GameObject barrier;             // Assign the barrier object
    public Sprite closedSprite;            // Green, solid sprite
    public Sprite openSprite;              // Pink, passable sprite

    private SpriteRenderer barrierSprite;
    private Collider2D barrierCollider;

    private int playersOnButton = 0;

    private void Start()
    {
        barrierSprite = barrier.GetComponent<SpriteRenderer>();
        barrierCollider = barrier.GetComponent<Collider2D>();

        // Start closed
        barrierSprite.sprite = closedSprite;
        barrierCollider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1") || collision.CompareTag("Player2"))
        {
            playersOnButton++;

            // Switch to open sprite and disable collider
            barrierSprite.sprite = openSprite;
            barrierCollider.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1") || collision.CompareTag("Player2"))
        {
            playersOnButton--;

            if (playersOnButton <= 0)
            {
                // Switch back to closed sprite and enable collider
                barrierSprite.sprite = closedSprite;
                barrierCollider.enabled = true;
            }
        }
    }
}