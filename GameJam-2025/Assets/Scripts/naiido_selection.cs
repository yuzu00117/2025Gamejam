using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class naiido_selection : MonoBehaviour
{
    public enum Mode_State
    {
        naiido1,
        naiido2,
        naiido3
    }

    private Mode_State mode_state = Mode_State.naiido1;

    private bool trigger = true;
    private float trigger_count = 0f;
    private Animator animator;

    [Tooltip("Naiido 1 へ遷移するシーン名")]
    [SerializeField] private string Naiido1SceneName;
    [Tooltip("Naiido 2 へ遷移するシーン名")]
    [SerializeField] private string Naiido2SceneName;
    [Tooltip("Naiido 3 へ遷移するシーン名")]
    [SerializeField] private string Naiido3SceneName;

    private Vector2 moveInput = Vector2.zero;
    private bool submitPressed = false;

    public void GoToNaiido1Scene()
    {
        if (!string.IsNullOrEmpty(Naiido1SceneName))
            SceneManager.LoadScene(Naiido1SceneName);
        else
            Debug.LogWarning("Naiido1SceneName が未設定です。");
    }

    public void GoToNaiido2Scene()
    {
        if (!string.IsNullOrEmpty(Naiido2SceneName))
            SceneManager.LoadScene(Naiido2SceneName);
        else
            Debug.LogWarning("Naiido2SceneName が未設定です。");
    }

    public void GoToNaiido3Scene()
    {
        if (!string.IsNullOrEmpty(Naiido3SceneName))
            SceneManager.LoadScene(Naiido3SceneName);
        else
            Debug.LogWarning("Naiido3SceneName が未設定です。");
    }

    public void SetModeToNaiido1() => mode_state = Mode_State.naiido1;
    public void SetModeToNaiido2() => mode_state = Mode_State.naiido2;
    public void SetModeToNaiido3() => mode_state = Mode_State.naiido3;

    void Start()
    {
        mode_state = Mode_State.naiido1;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        ReadInput();

        if (trigger)
        {
            switch (mode_state)
            {
                case Mode_State.naiido1:
                    if (moveInput.x < -0.5f) SetModeToNaiido3();
                    else if (moveInput.x >  0.5f) SetModeToNaiido2();
                    trigger = false;
                    break;
                case Mode_State.naiido2:
                    if (moveInput.x < -0.5f) SetModeToNaiido1();
                    else if (moveInput.x >  0.5f) SetModeToNaiido3();
                    trigger = false;
                    break;
                case Mode_State.naiido3:
                    if (moveInput.x < -0.5f) SetModeToNaiido2();
                    else if (moveInput.x >  0.5f) SetModeToNaiido1();
                    trigger = false;
                    break;
            }
        }
        else
        {
            trigger_count += Time.deltaTime;
            if (trigger_count >= 0.3f)
            {
                trigger_count = 0f;
                trigger = true;
            }
        }

        if (submitPressed)
        {
            switch (mode_state)
            {
                case Mode_State.naiido1: GoToNaiido1Scene(); break;
                case Mode_State.naiido2: GoToNaiido2Scene(); break;
                case Mode_State.naiido3: GoToNaiido3Scene(); break;
            }
            submitPressed = false;
        }
    }

    void FixedUpdate()
    {
        bool is1 = (mode_state == Mode_State.naiido1);
        bool is2 = (mode_state == Mode_State.naiido2);
        bool is3 = (mode_state == Mode_State.naiido3);

        animator.SetBool("naiido1", is1);
        animator.SetBool("naiido2", is2);
        animator.SetBool("naiido3", is3);

        Debug.Log($"naiido1: {is1}, naiido2: {is2}, naiido3: {is3}");
    }

    private void ReadInput()
    {
        var gamepad = Gamepad.current;
        if (gamepad == null) return;

        moveInput = gamepad.leftStick.ReadValue();
        if (moveInput == Vector2.zero)
            moveInput = new Vector2(
                (gamepad.dpad.right.isPressed ?  1 : 0) + (gamepad.dpad.left.isPressed ? -1 : 0),
                (gamepad.dpad.up   .isPressed ?  1 : 0) + (gamepad.dpad.down .isPressed ? -1 : 0)
            );

        if (gamepad.buttonSouth.wasPressedThisFrame)
            submitPressed = true;

        Debug.Log($"LeftStick: {moveInput}, X: {gamepad.buttonSouth.isPressed}, Dpad: {gamepad.dpad.ReadValue()}");
    }
}
