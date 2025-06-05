using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TitleSubmitSimple : MonoBehaviour
{
    [Tooltip(" StartButton ")]
    public Button startButton;

    void Update()
    {
    
        if (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
        {
         
            startButton.onClick.Invoke();
        
            this.enabled = false;
        }
    }
}
