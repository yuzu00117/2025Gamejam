using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 10.0f;
    [SerializeField] private float damping = 0.9f;
    [SerializeField] private float maxChargeTime = 1.5f;
    [SerializeField, Range(0.0f, 1.0f)] private float needChargePer = 0.2f;
    [SerializeField] private float endVelocity = 0.1f;
    [SerializeField] private GameObject attackObj;

    private InputSystemActions inputActions;
    private PlayerController controller;
    private Rigidbody rb;

    private int playerLayer;
    private int enemyLayer;

    private float chargeTime = 0.0f;
    private float chargePer = 0.0f;

    private bool isCharging = false;
    private bool isAttacking = false;
    private bool isFirstAttack = false;

    private bool isMouseUsed = false;

    Vector2 direction = new Vector3(1.0f, 0.0f, 0.0f);
    Vector3 velocity = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputActions = GetComponent<PlayerInputAction>().inputActions;
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();

        inputActions.Player.Look.performed += OnMoveDirection;

        inputActions.Player.StartCharge.performed += (context) => { isCharging = true; };
        inputActions.Player.StartCharge.canceled += (context) => { isCharging = false; };

        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
        if (isCharging && !isAttacking) {
            chargeTime += Time.deltaTime;

        } else if (!isAttacking) {

            if(chargeTime > maxChargeTime) {
                chargeTime = maxChargeTime;
            }

            chargePer = chargeTime / maxChargeTime;
            chargeTime = 0.0f;

            // 最低チャージ時間を満たしているか
            if (chargePer >= needChargePer) {
                isAttacking = true;
                isFirstAttack = true;
            } else {
                isAttacking = false;
            }
        }
    }

    private void FixedUpdate()
    {
        // 最初だげ動かす
        if (isFirstAttack && isAttacking) {
            // コントローラーの制御無効化
            controller.canControll = false;
            isFirstAttack = false;

            // 移動方向を設定
            velocity = direction * (maxSpeed * chargePer);

            // レイヤーを変更
            Physics.IgnoreLayerCollision(playerLayer, enemyLayer, true);

            // 攻撃判定を有効化
            attackObj.SetActive(true);

        } else if(velocity.magnitude <= endVelocity && isAttacking) {
            controller.canControll = true;
            isAttacking = false;

            // レイヤーを元に戻す
            Physics.IgnoreLayerCollision(playerLayer, enemyLayer, false);

            // 攻撃判定を無効化
            attackObj.SetActive(false);
        }

        // 減速
        velocity *= damping;

        if(velocity.magnitude <= endVelocity) {
            velocity = Vector3.zero;
        }

    }

    private void OnGUI()
    {
#if UNITY_EDITOR
        GUIStyle style = new GUIStyle();
        style.fontSize = 64;

        GUILayout.BeginHorizontal();
        GUILayout.Label("Charge Time: " + chargeTime, style);
        GUILayout.Label("Charge Per: " + chargePer, style);
        GUILayout.Label("Velocity: " + velocity, style);
        GUILayout.EndHorizontal();
#endif
    }

    private void OnMoveDirection(InputAction.CallbackContext context)
    {
        if (context.control.device is Mouse) {
            Vector2 screenPos = Input.mousePosition;
            float distanceToCamera = Mathf.Abs(transform.position.z - Camera.main.transform.position.z);

            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, distanceToCamera));
            worldPos.z = transform.position.z;

            direction = (worldPos - transform.position).normalized;
        } else {
            Vector2 input = context.ReadValue<Vector2>();
            direction = new Vector3(input.x, input.y, 0).normalized;
        }
    }

    public Vector3 GetVelocity()
    {
        return velocity;
    }

    public Vector2 GetDirection()
    {
        return direction;
    }

    public bool IsAttacking()
    {
        return isAttacking;
    }

    public bool IsCharging()
    {
        return isCharging;
    }

    public float GetChargePer()
    {
        return chargePer;
    }
}
