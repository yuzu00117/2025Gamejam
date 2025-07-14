using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UITransScene : MonoBehaviour
{
    [SerializeField] private string sceneName = "GameScene";

    private InputSystemActions inputActions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputActions = new InputSystemActions();
        inputActions.Enable();

        inputActions.UI.Submit.performed += OnSubmit;
        inputActions.UI.Cancel.performed += OnCanncel;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }


    private void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.performed) {
            UnityEngine.SceneManagement.SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }


    private void OnCanncel(InputAction.CallbackContext context)
    {
        if (context.performed) {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
    }

}
