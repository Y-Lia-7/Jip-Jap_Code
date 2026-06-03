using UnityEngine;

public class MenuTrigger : MonoBehaviour
{
    public GameObject settingsUI;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            settingsUI.SetActive(!settingsUI.activeSelf);
        }
    }
    public void CloseSettingsPanel()
    {
        settingsUI.SetActive(false);
    }
}
