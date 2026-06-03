using UnityEngine;

public class SettingsTrigger : MonoBehaviour
{
    public GameObject SettingsUI;

    public void OpenControlsPanel()
    {
        SettingsUI.SetActive(true);
    }

    public void CloseControlsPanel()
    {
        SettingsUI.SetActive(false);
    }

    public void ToggleControlsPanel()
    {
        SettingsUI.SetActive(!SettingsUI.activeSelf);
    }
}
