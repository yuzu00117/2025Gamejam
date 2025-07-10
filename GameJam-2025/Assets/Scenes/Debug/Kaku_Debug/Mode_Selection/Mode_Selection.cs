using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Mode_Selection : MonoBehaviour
{
    public enum Mode_State { Attack, Defend }

    private Mode_State mode_state = Mode_State.Attack;

    [Header("Scene Names (Build Settings 内の名称)")]
    [SerializeField] private string attackSceneName;
    [SerializeField] private string defendSceneName;

    private Animator animator;
    private Vector2 moveInput = Vector2.zero;
    private bool submitPressed = false;

    private void Start()
    {
        mode_state = Mode_State.Attack;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        ReadInput();
        // 左・右入力でモード切替
        if (moveInput.x < -0.5f)  mode_state = Mode_State.Attack;
        else if (moveInput.x > 0.5f) mode_state = Mode_State.Defend;

        // 決定入力でシーン遷移
        if (submitPressed)
        {
            switch (mode_state)
            {
                case Mode_State.Attack: LoadSceneByName(attackSceneName);  break;
                case Mode_State.Defend: LoadSceneByName(defendSceneName);  break;
            }
            submitPressed = false;
        }
    }

    private void FixedUpdate()
    {
        // Animator パラメータ更新
        animator.SetBool("Is_Attack", mode_state == Mode_State.Attack);
        animator.SetBool("Is_Defend", mode_state == Mode_State.Defend);
    }

    /// <summary>
    /// 文字列で受け取ったシーン名をロードする共通メソッド
    /// </summary>
    public void LoadSceneByName(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning($"{nameof(Mode_Selection)}: シーン名が設定されていません。");
        }
    }

    /// <summary>
    /// Gamepad から入力を読み取る
    /// </summary>
    private void ReadInput()
    {
        var gamepad = Gamepad.current;
        if (gamepad == null) return;

        // 左スティック
        moveInput = gamepad.leftStick.ReadValue();

        // 左スティックがゼロなら十字キーで代用
        if (moveInput == Vector2.zero)
        {
            moveInput = new Vector2(
                (gamepad.dpad.right.isPressed ? 1 : 0) + (gamepad.dpad.left.isPressed ? -1 : 0),
                (gamepad.dpad.up   .isPressed ? 1 : 0) + (gamepad.dpad.down .isPressed ? -1 : 0));
        }

        // X ボタン（buttonSouth）で決定
        if (gamepad.buttonSouth.wasPressedThisFrame)
        {
            submitPressed = true;
        }


    }
}
