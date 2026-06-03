using UnityEngine;
using UnityEngine.InputSystem;

public class ControlsTrigger : MonoBehaviour

{
    public GameObject ControlsUI;

    public void OpenControlsPanel()
    {
        ControlsUI.SetActive(true);
    }

    public void CloseControlsPanel()
    {
        ControlsUI.SetActive(false);
    }

    public void ToggleControlsPanel()
    {
        ControlsUI.SetActive(!ControlsUI.activeSelf);
    }
}
