using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Playerpause : MonoBehaviour
{
    private InputSystemActions inputActions;
    
    private bool isPause = false;

    private void Start()
    {
        inputActions = GetComponent<PlayerInputAction>().inputActions;
    }

    private void Update()
    {
        inputActions.Player.pause.started += OnPause;
    }


    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (isPause)
            {
                Time.timeScale = 0.0f;
                isPause = false;
            }
            else if (!isPause)
            {
                Time.timeScale = 1.0f;
                isPause = true;
            }
        }
    }
}

