using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EndingScreen : MonoBehaviour
{
    public Image display;          // UI Image that shows the pictures
    public Sprite[] pictures;      // All pictures to show
    public float delay = 2f;       // Time each picture stays on screen

    private int index = 0;

    public GameObject menuPanel;

    void Start()
    {
        StartCoroutine(ShowPictures());
    }
    IEnumerator ShowPictures()
    {
        while (index < pictures.Length)
        {
            display.sprite = pictures[index];
            index++;
            yield return new WaitForSeconds(delay);
        }

        // Show the menu
        menuPanel.SetActive(true);
    }

    //IEnumerator ShowPictures()
    //{
    //    while (index < pictures.Length)
    //    {
    //        display.sprite = pictures[index];
    //        index++;
    //        yield return new WaitForSeconds(delay);
    //    }

    //    // Optional: do something when slideshow ends
    //    // e.g., load next scene, fade out, show credits, etc.
    //}
}