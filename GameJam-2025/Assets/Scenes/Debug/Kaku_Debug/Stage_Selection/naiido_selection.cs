using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class naiido_selection : MonoBehaviour
{
    public enum Mode_State //状態Add commentMore actions
    {
        naiido1,
        naiido2,
        naiido3
    }

    private Mode_State mode_state = Mode_State.naiido1;

    bool is_naiido1 = true; 
    bool is_naiido2 = false;
    bool is_naiido3 = false;

    bool trigger = true;
    float trigger_count = 0;
    Animator animator;

    [SerializeField] private SceneAsset Naiido1Scene;
    [SerializeField] private SceneAsset Naiido2Scene;
    [SerializeField] private SceneAsset Naiido3Scene;

    private Vector2 moveInput = Vector2.zero;
    private bool submitPressed = false;



    public void GoToNaiido1Scene()
    {
        SceneManager.LoadScene(Naiido1Scene.name);
    }
    public void GoToNaiido2Scene()
    {
        SceneManager.LoadScene(Naiido2Scene.name);
    }
    public void GoToNaiido3Scene()
    {
        SceneManager.LoadScene(Naiido3Scene.name);
    }

    public void SetModeToNaiido1()
    {
        mode_state = Mode_State.naiido1;
    }
    public void SetModeToNaiido2()
    {
        mode_state = Mode_State.naiido2;
    }
    public void SetModeToNaiido3()
    {
        mode_state = Mode_State.naiido3;
    }

    void Start()
    {
        mode_state = Mode_State.naiido1;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        ReadInput();

        if (trigger)
        {
            switch (mode_state)
            {
                case Mode_State.naiido1:
                
                    if (moveInput.x < -0.5f)
                    {          
                        SetModeToNaiido3();
                    }
                    else if (moveInput.x > 0.5f)
                    {
                        SetModeToNaiido2();
                    }
                    trigger = false;
                    break;

                case Mode_State.naiido2:
                
                    if (moveInput.x < -0.5f)
                    {
                        SetModeToNaiido1();
                    }
                    else if (moveInput.x > 0.5f)
                    {
                        SetModeToNaiido3();
                    }
                    trigger = false;
                    break;

                case Mode_State.naiido3:
                
                    if (moveInput.x < -0.5f)
                    {
                        SetModeToNaiido2();
                    }
                    else if (moveInput.x > 0.5f)
                    {
                        SetModeToNaiido1();
                    }
                    trigger = false;
                    break;
            }
        }
        else
        {
            trigger_count += Time.deltaTime;

            if (trigger_count >= 0.3f) 
            {
                trigger_count = 0;
                trigger = true;
            }
        }


        if (submitPressed)
        {
            switch (mode_state)
            {
                case Mode_State.naiido1:
                    GoToNaiido1Scene();
                    break;

                case Mode_State.naiido2:
                    GoToNaiido2Scene();
                    break;

                case Mode_State.naiido3:
                    GoToNaiido3Scene();
                    break;
            }

            submitPressed = false;
        }

    }


    private void FixedUpdate()
    {
        animator.SetBool("naiido1", is_naiido1);
        animator.SetBool("naiido2", is_naiido2);
        animator.SetBool("naiido3", is_naiido3);

        is_naiido1 = (mode_state == Mode_State.naiido1);
        is_naiido2 = (mode_state == Mode_State.naiido2);
        is_naiido3 = (mode_state == Mode_State.naiido3);

        Debug.Log($"naiido1: {is_naiido1}, naiido2: {is_naiido2}, naiido3: {is_naiido3}");
    }

    private void ReadInput()
    {
        //コントローラー取得
        Gamepad gamepad = Gamepad.current;
        if (gamepad == null)
        {
            return;
        }

        //左スティックの方向
        moveInput = gamepad.leftStick.ReadValue();

        //十字キーの方向
        if (moveInput == Vector2.zero)
        {
            moveInput = new Vector2
                (
                (gamepad.dpad.right.isPressed ? 1 : 0) + (gamepad.dpad.left.isPressed ? -1 : 0),
                (gamepad.dpad.up.isPressed ? 1 : 0) + (gamepad.dpad.down.isPressed ? -1 : 0)
                );
        }

        //Xボタン
        if (gamepad.buttonSouth.wasPressedThisFrame)
        {
            submitPressed = true;
        }

        //デバッグログ
        Debug.Log($"LeftStick: {moveInput}, X: {gamepad.buttonSouth.isPressed}, Dpad: {gamepad.dpad.ReadValue()}");
    }
}
