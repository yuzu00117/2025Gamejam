using UnityEngine;

public class PlayerInputAction : MonoBehaviour
{
    public InputSystemActions inputActions { get; private set; }
    public object Player { get; internal set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        inputActions = new InputSystemActions();

        inputActions.Enable();
    }

    // Update is called once per frame
    void OnDestroy()
    {
        inputActions.Dispose();
    }
}
