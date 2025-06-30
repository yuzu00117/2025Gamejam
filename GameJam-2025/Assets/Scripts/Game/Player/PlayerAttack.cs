using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public List<Vector3> attackPoints = new List<Vector3>();

    [SerializeField] private Animator animator;
    [SerializeField] private float maxSpeed = 10.0f;
    [SerializeField] private float damping = 0.9f;
    [SerializeField] private float maxChargeTime = 1.5f;
    [SerializeField, Range(0.0f, 1.0f)] private float needChargePer = 0.2f;
    [SerializeField] private float endVelocity = 0.1f;
    [SerializeField] private GameObject attackObj;
    [SerializeField] private GameObject afterImageObj;
    [SerializeField] private float afterImageInterval = 0.1f;
    [SerializeField] private float slomotionScale = 0.5f; // スローモーションの倍率
    [SerializeField] private Vector3 attackOffsetPos = Vector3.zero;
    [SerializeField, Range(0.0f, 1.0f)] private float interpolationFoward = 0.95f;
    [SerializeField, Range(0.0f, 1.0f)] private float interpolationBackward = 0.97f;
    [SerializeField, Range(0.0f, 1.0f)] private float interpolation = 0.95f;
    [SerializeField, Range(0.0f, 1.0f)] private float targetPer = 0.8f; 

    private InputSystemActions inputActions;
    private PlayerController controller;
    private PlayerStatus playerStatus;
    private BoneAfterImage boneAfterImage;
    
    private bool isPause = false;

    private int playerLayer;
    private int enemyLayer;
    private int dashPlatformLayer;

    private float chargeTime = 0.0f;
    private float slomotionTime = 0.0f; // スローモーション時間
    private float slomotionPer = 0.0f; // スローモーションの割合（0.0f ~ 1.0f）
    private float chargePer = 0.0f;

    private bool isCharging = false;
    private bool isAttacking = false;
    private bool isFirstAttack = false;

    private bool isMoveForwardGage = true; // 前にゲージが進んでるか

    private float afterImageTime = 0.0f;

    private Vector2 direction = new Vector3(1.0f, 0.0f, 0.0f);
    private Vector3 velocity = Vector3.zero;

    private Vector3 lastAfterImagePos = Vector3.zero;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackOffsetPos *= transform.localScale.x; // 攻撃オフセット位置をスケールに合わせる

        inputActions = GetComponent<PlayerInputAction>().inputActions;
        controller = GetComponent<PlayerController>();
        playerStatus = GetComponent<PlayerStatus>();
       
        inputActions.Player.Look.performed += OnMoveDirection;

        inputActions.Player.StartCharge.performed += (context) => { isCharging = true; };
        inputActions.Player.StartCharge.canceled += (context) => { isCharging = false; };

        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");
        dashPlatformLayer = LayerMask.NameToLayer("OneWayPlatform"); // 足場ブロックのレイヤー

        boneAfterImage = GetComponent<BoneAfterImage>();
    }

    // Update is called once per frame
    void Update()
    {

        inputActions.Player.pause.started += OnPause;
        if (isPause)
        {
            if (isCharging && !isAttacking)
            {
                chargeTime += Time.deltaTime;
                slomotionTime += Time.deltaTime;
                chargePer = chargeTime / maxChargeTime;
                slomotionPer = slomotionTime / maxChargeTime;

                // チャージ毎に0.5倍速を目標にTimeScaleを設定
                slomotionPer = Mathf.Clamp01(slomotionPer); // 0.0f ~ 1.0f に制限
                Time.timeScale = Mathf.Lerp(1.0f, slomotionScale, slomotionPer);
                Time.fixedDeltaTime = Time.timeScale * 0.02f;

                // 重力を弱くする
                controller.ReduceGravity();
            }
            else if (!isAttacking)
            {
                if (chargeTime > maxChargeTime)
                {
                    chargeTime = maxChargeTime;
                }

                chargePer = chargeTime / maxChargeTime;
                chargeTime = 0.0f;
                slomotionTime = 0.0f;
                afterImageTime = 0.0f;

                // 最低チャージ時間を満たしているか
                if (chargePer >= needChargePer)
                {
                    isAttacking = true;
                    isFirstAttack = true;

                    // チャージの補間処理
                    //if ((isMoveForwardGage && chargePer >= interpolationFoward) || 
                    //    (!isMoveForwardGage && chargePer >= interpolationBackward)) {
                    //    chargePer = 1.0f;
                    //}


                    // ChargePerがtargetPerに近いほど1.0fに近づくように補間
                    float proximity = 1.0f - Mathf.Abs(chargePer - targetPer); // 距離が小さいほど

                    // 補間処理
                    if (proximity > interpolation) proximity = 1.0f;

                    chargePer = proximity;

                    Debug.Log($"Charge Per: {chargePer}");

                    float velPer = GetEndVelocity() / GetVelocity().magnitude;
                    velPer = Mathf.Clamp01(velPer - 0.3f);

                    Time.timeScale = 1.0f;
                    Time.fixedDeltaTime = Time.timeScale * 0.02f;
                }
                else if (Time.timeScale <= 0.1)
                {
                    isAttacking = false;

                    float velPer = GetEndVelocity() / GetVelocity().magnitude;
                    velPer = Mathf.Clamp01(velPer - 0.3f);

                    Time.timeScale = 1.0f;
                    Time.fixedDeltaTime = Time.timeScale * 0.02f;
                }


            }
            else
            {
                // 重力を有効化
                controller.ResetGravity();

                // チャージ毎に0.5倍速を目標にTimeScaleを設定
                //Time.timeScale = Mathf.Lerp(Time.timeScale, 1.0f, velPer);
                //Time.fixedDeltaTime = Time.timeScale * 0.02f;

                //afterImageTime += Time.deltaTime;

                //// 一定時間ごとに残像を生成
                //if (afterImageTime >= afterImageInterval)
                //{
                //    // 残像を生成
                //    boneAfterImage.Create();

                //    afterImageTime = 0.0f;
                //}


                // 残像生成処理を一時的に無効化中
                // 居合エフェクトの作成の関係上、残像が邪魔になるため

                // Vector3 afterDir = transform.position - lastAfterImagePos;

                // // 一定距離ごとに残像を生成
                // if (afterDir.sqrMagnitude >= afterImageInterval * afterImageInterval) {
                //     // 残像を生成
                //     boneAfterImage.Create();
                //     lastAfterImagePos = transform.position;
                // }
            }
            animator.SetBool("IsAttack", isAttacking);
        }
    }

    private void FixedUpdate()
    {
        // 最初だげ動かす
        if (isFirstAttack && isAttacking)
        {
            // コントローラーの制御無効化
            controller.canControll = false;
            isFirstAttack = false;

            // 移動方向を設定
            velocity = direction * (maxSpeed * chargePer);

            // レイヤーを変更
            Physics.IgnoreLayerCollision(playerLayer, enemyLayer, true);
            // 足場との衝突を無効化（すり抜け可能に）
            Physics.IgnoreLayerCollision(playerLayer, dashPlatformLayer, true);

            // 攻撃判定を有効化
            attackObj.SetActive(true);

            attackPoints.Add(transform.position);

        }
        // 攻撃終了
        else if (velocity.magnitude <= endVelocity && isAttacking)
        {
            controller.canControll = true;
            isAttacking = false;
            chargePer = 0.0f;

            // デバッグ用
            //foreach(var point in attackPoints)
            //{
            //    Debug.Log(point);
            //}

            attackPoints.Clear();

            // スピードを方向に合わせて設定
            velocity = direction * velocity.magnitude;

            // レイヤーを元に戻す
            Physics.IgnoreLayerCollision(playerLayer, enemyLayer, false);
            // 足場との衝突を元に戻す（通常判定に）
            Physics.IgnoreLayerCollision(playerLayer, dashPlatformLayer, false);
            // 攻撃判定を無効化
            attackObj.SetActive(false);
        }
        else if (isAttacking)
        {
            attackPoints.Add(transform.position);
        }

        // アニメーションの再生時間を設定
        animator.SetFloat("AttackPer", Mathf.Clamp01(endVelocity / velocity.magnitude - 0.3f));

        // 減速
        velocity *= damping;

        if (velocity.magnitude <= endVelocity)
        {
            velocity = Vector3.zero;
        }

    }

    private void OnMoveDirection(InputAction.CallbackContext context)
    {
        if (context.control.device is Mouse)
        {
            Vector2 screenPos = Input.mousePosition;
            float distanceToCamera = Mathf.Abs(transform.position.z - Camera.main.transform.position.z);

            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, distanceToCamera));
            worldPos.z = transform.position.z;

            direction = (worldPos - transform.position + attackOffsetPos).normalized;
        }
        else
        {
            Vector2 input = context.ReadValue<Vector2>() * 0.5f; // 2025/05/27 入力感度を50%に調整
            direction = new Vector3(input.x, input.y, 0).normalized;
        }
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

public Vector3 GetVelocity()
    {
        return velocity;
    }

    public float GetEndVelocity()
    {
        return endVelocity;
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
