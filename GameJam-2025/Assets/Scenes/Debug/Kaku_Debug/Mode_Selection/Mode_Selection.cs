// using UnityEditor;
// using UnityEngine;
// using UnityEngine.SceneManagement;
// using UnityEngine.InputSystem;
// using System.Collections;

// public class Mode_Selection : MonoBehaviour
// {
//     public enum Mode_State //状態
//     {
//         Attack,
//         defend
//     }

//     private Mode_State mode_state = Mode_State.Attack;

//     bool is_attack = true;
//     bool is_defend = false;
//     Animator animator;

//     [SerializeField] private SceneAsset AttackScene;
//     [SerializeField] private SceneAsset DefendScene;

//     private Vector2 moveInput= Vector2.zero;
//     private bool submitPressed = false;

//     public void GoToAttackScene()
//     {
//         SceneManager.LoadScene(AttackScene.name);
//     }

//     public void GoToDefendScene()
//     {
//         SceneManager.LoadScene(DefendScene.name);
//     }

//     public void SetModeToAttack()
//     {
//         mode_state = Mode_State.Attack;
//     }
//     public void SetModeToDefend()
//     {
//         mode_state = Mode_State.defend;
//     }

//     void Start()
//     {
//         mode_state = Mode_State.Attack;
//         animator =GetComponent<Animator>();
//     }

//     private void Update()
//     {
//         ReadInput();

//         if (moveInput.x < -0.5f)
//         {
//             SetModeToAttack();
//         }
//         else if (moveInput.x > 0.5f)
//         {
//             SetModeToDefend();
//         }

//         if (submitPressed)
//         {
//             if (mode_state == Mode_State.defend)
//             {
//                 GoToDefendScene();
//             }
//             else if (mode_state==Mode_State.Attack)
//             {
//                 GoToAttackScene();
//             }

//             submitPressed = false;
//         }

//     }


//     private void FixedUpdate()
//     {
//         animator.SetBool("Is_Attack", is_attack);
//         animator.SetBool("Is_Defend", is_defend);


//         is_attack = (mode_state == Mode_State.Attack);
//         is_defend = (mode_state == Mode_State.defend);
//     }

//     private void ReadInput()
//     {
//         //コントローラー取得
//         Gamepad gamepad = Gamepad.current;
//         if (gamepad == null)
//         {
//             return;
//         }

//         //左スティックの方向
//         moveInput = gamepad.leftStick.ReadValue();

//         //十字キーの方向
//         if (moveInput == Vector2.zero)
//         {
//             moveInput = new Vector2
//                 (
//                 (gamepad.dpad.right.isPressed ? 1 : 0) + (gamepad.dpad.left.isPressed ? -1 : 0),
//                 (gamepad.dpad.up.isPressed ? 1 : 0) + (gamepad.dpad.down.isPressed ? -1 : 0)
//                 );
//         }

//         //Xボタン
//         if (gamepad.buttonSouth.wasPressedThisFrame)
//         {
//             submitPressed = true;
//         }

//         //デバッグログ
//         Debug.Log($"LeftStick: {moveInput}, X: {gamepad.buttonSouth.isPressed}, Dpad: {gamepad.dpad.ReadValue()}");
//     }
// }
