using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalZone : MonoBehaviour
{
    private bool player1Inside = false;
    private bool player2Inside = false;

    [Header("Scene to Load")]
    public string sceneName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1"))
            player1Inside = true;

        if (collision.CompareTag("Player2"))
            player2Inside = true;

        CheckForSceneChange();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1"))
            player1Inside = false;

        if (collision.CompareTag("Player2"))
            player2Inside = false;
    }

    private void CheckForSceneChange()
    {
        if (player1Inside && player2Inside)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}