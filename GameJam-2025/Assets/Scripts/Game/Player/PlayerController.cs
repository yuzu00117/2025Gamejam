using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    enum JumpState
    {
        None,
        Start,
        Jumping,
        End
    }

    [SerializeField] private GameObject model;
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float maxJumpTime = 0.5f;
    [SerializeField] private float groundRayDistance = 0.5f;
    [SerializeField] private float upRayDistance = 0.5f;
    [SerializeField] private float gravity = 20.0f;

    private Rigidbody rb;
    private PlayerAttack attack;
    private InputSystemActions inputActions;

    public Vector2 direction { get; private set; } = Vector2.right;
    public bool canControll = true;

    private Vector3 KnockBack;
    private Vector2 move;
    private bool isJumping;
    private bool isOnGround = true;

    private bool isJumpButton = false;
    private float jumpTime = 0.0f;
    private JumpState jumpState = JumpState.None;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // コンポーネントの取得
        rb = GetComponent<Rigidbody>();
        inputActions = GetComponent<PlayerInputAction>().inputActions;
        attack = GetComponent<PlayerAttack>();

        // インプットアクションの設定
        inputActions.Player.Move.started += OnMove;
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;
    }

    // Update is called once per frame
    void Update()
    {
        isJumpButton = inputActions.Player.Jump.IsPressed();
    }

    private void FixedUpdate()
    {
        // 移動処理
        Movement();

        if (!canControll) return;

        // 地面判定
        Ground();

        // ジャンプ処理
        Jump();

        // 移動方向の設定
        if (move.x > 0.0f) {
            direction = Vector2.right;
        } else if (move.x < 0.0f) {
            direction = Vector2.left;
        }
    }

    private void Movement()
    {
        Vector3 movement = new Vector3(move.x, 0, 0.0f);
        Vector3 atkVel = attack.GetVelocity();

        movement *= speed;
        movement.y = !canControll ? 0.0f : rb.linearVelocity.y - gravity;

        // 攻撃速度と移動速度の差がある場合、差が大きい方のdirectionを優先する
        if (atkVel.magnitude > movement.magnitude) {
            direction = atkVel.normalized;
        }

        animator.SetBool("IsWalking", move.x != 0.0f);

        model.transform.rotation = Quaternion.Euler(0.0f, direction.x > 0.0f ? 90.0f : -90.0f, 0.0f);

        rb.linearVelocity = movement + atkVel + KnockBack;//ノックバックベロシティを０
        KnockBack *= 0.9f;
    }



    public void KnokBack(Vector3 KnockBack)
    {
        // 攻撃中はノックバックを無効化
        if (attack != null && attack.IsAttacking())
        {
            return;
        }
        else
        {
            this.KnockBack = KnockBack;
        }
    }

    private void Ground()
    {
        Ray ray = new Ray(transform.position + new Vector3(0.0f, 0.5f), Vector3.down);
        RaycastHit hit;

        bool isHit = Physics.Raycast(ray, out hit, groundRayDistance);

        if (isHit) {
            if (hit.collider.tag == "Ground") {
                isOnGround = true;
            }
        } else {
            isOnGround = false;
        }

        animator.SetBool("IsOnGround", isOnGround);

        // デバッグ用にレイを可視化
        Debug.DrawRay(ray.origin, ray.direction * groundRayDistance, Color.red);
    }


    private void Jump()
    {
        switch (jumpState) {
            case JumpState.None:
                if (isJumpButton && isOnGround) {
                    JumpStart();
                    jumpState = JumpState.Start;
                }
                break;

            case JumpState.Start:
                JumpUpdate();

                Ray ray = new Ray(transform.position + new Vector3(0.0f, transform.localScale.y * 0.5f, 0.0f), Vector3.up);
                RaycastHit hit;

                bool isHit = Physics.Raycast(ray, out hit, upRayDistance);

                Debug.DrawRay(ray.origin, ray.direction * upRayDistance, Color.blue);

                // 頭上に地面があったらジャンプ処理を止める
                if (isHit) {
                    if (hit.collider.tag == "Ground") {
                        JumpEnd();
                        jumpState = JumpState.End;

                        break;
                    }
                }

                if (!isJumpButton) {
                    JumpEnd();
                    jumpState = JumpState.End;

                    break;
                }

                break;

            case JumpState.End:
                if (isOnGround) {
                    jumpState = JumpState.None;
                }
                break;

            default:
                break;
        }
    }


    private void JumpStart()
    {
        isJumping = true;
        jumpTime = 0.0f;

        //rb.AddForce(Vector3.up * (jumpForce), ForceMode.Impulse);

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0.0f);
    }

    private void JumpUpdate()
    {
        // ジャンプ中かつジャンプボタンが押されている場合
        if (isJumpButton && isJumping) {
            jumpTime += Time.fixedDeltaTime;

            // リミット時間内であればジャンプ
            if (jumpTime < maxJumpTime) {
                //rb.AddForce(Vector3.up * (jumpForce), ForceMode.Impulse);
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0.0f);
            }
        }
    }

    private void JumpEnd()
    {
        isJumping = false;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    public bool IsOnGround()
    {
        return isOnGround; 
    }

    public Vector2 GetMove()
    {
        return move;    
    }
    
    /// <summary>
    /// 重力を弱くするメソッド
    /// </summary>
    public void ReduceGravity()
    {
        gravity = 0.1f; // 重力を弱くする
    }

    /// <summary>
    /// 重力を戻すメソッド
    /// </summary>
    public void ResetGravity()
    {
        // ゆるやかに重力を戻すためにイージングをかける
        //gravity = Mathf.Lerp(gravity, 20.0f, Time.deltaTime * 2.0f); // 2秒かけて元の重力に戻す
        gravity = 1.0f; // 重力を戻す
    }
}
