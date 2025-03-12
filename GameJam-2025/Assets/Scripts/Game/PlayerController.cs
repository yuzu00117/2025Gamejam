using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float groundRayDistance = 1f;

    private Rigidbody rb;
    private InputSystemActions inputActions;

    private Vector2 move;
    private bool isJumping;
    private bool isOnGround = true;

    private void Awake()
    {
        // インプットアクションの初期化
        inputActions = new InputSystemActions();

        // インプットアクションの設定
        inputActions.Player.Move.started += OnMove;
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;

        inputActions.Player.Jump.performed += OnJumpStart;
        //inputActions.Player.Jump.canceled += OnJumpCanceled;

        // インプットアクションの有効化
        inputActions.Enable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // コンポーネントの取得
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        // 移動処理
        Vector3 movement = new Vector3(move.x, 0, 0.0f);

        movement *= speed;
        movement.y = rb.linearVelocity.y;

        rb.linearVelocity = movement;

        // 地面判定
        Ray ray = new Ray(transform.position, Vector3.down);
        RaycastHit hit;

        bool isHit = Physics.Raycast(ray, out hit, groundRayDistance);

        if (isHit) {
            if (hit.collider.tag == "Ground") {
                isOnGround = true;
            }
        }

        // デバッグ用にレイを可視化
        Debug.DrawRay(ray.origin, ray.direction * groundRayDistance, Color.red);

        // ジャンプ処理
        if (isJumping && isOnGround) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
        }

        isJumping = false;
    }

    private void OnDestroy()
    {
        // インプットアクションの破棄
        inputActions.Dispose();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    private void OnJumpStart(InputAction.CallbackContext context)
    {
        isJumping = context.ReadValueAsButton();
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumping = false;
    }
}
