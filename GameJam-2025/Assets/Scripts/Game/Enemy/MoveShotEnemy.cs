using UnityEngine;

public class MoveShotEnemy : EnemyBasic
{
    enum State
    { Moving, Attack } // 移動タイプの列挙体

    public float maxSpeed = 3.0f;           // 移動速度
    public float moveAttenuation = 0.5f;    // 移動減衰時間
    public float discoveryDistance = 10.0f; // 発見距離
    public float reExplorationDistance = 20.0f; // 再探索距離
    public float lookSpeed = 0.5f; // 視線の向き
    public float explorationFov = 60.0f;        // 敵がプレイヤーを発見する角度
    public float attackDuration = 0.5f; // 攻撃時間

    [SerializeField] private GameObject bulletObject; // 弾のPrefab
    [SerializeField] private Transform muzzle;       // マズルフラッシュの位置

    private State state = State.Moving;     // 状態
    private Transform playerTransform = null;        // プレイヤーのTransform
    private Rigidbody rb = null;            // Rigidbody
    private float atkTime = 0.0f;   // 攻撃時間

    protected override void Start()
    {
        base.Start();
        playerTransform = GamePlayManager.instance.GetPlayer().transform;

        rb = GetComponent<Rigidbody>();
    }

    protected override void Move()
    {
        switch(state)
        {
            case State.Moving:
                //ProvePlayer();
                break;

            case State.Attack:
                Attack();
                break;
        }


        Vector3 toPlayer = playerTransform.position - transform.position;
        Quaternion quat = Quaternion.LookRotation(toPlayer) * Quaternion.Euler(0.0f, -90.0f, 0.0f);

        transform.rotation = Quaternion.Slerp(transform.rotation, quat, Time.deltaTime * lookSpeed);
    }

    private void FixedUpdate()
    {
        switch(state) {
            case State.Moving:
                ProvePlayer();
                break;
            case State.Attack:
                break;
        }
    }

    private void Attack()
    {
        atkTime += Time.deltaTime;

        float angle = Vector3.Dot(transform.right, (playerTransform.position - transform.position).normalized);
        angle = Mathf.Acos(Mathf.Abs(angle)) * Mathf.Rad2Deg;

        // プレイヤーが範囲内にいるか
        if (angle < explorationFov * 0.5f && atkTime > attackDuration)
        {
            atkTime = 0.0f;
            var bullet = Instantiate(bulletObject, muzzle.position, transform.rotation);
        }

        // ちょっと離れたら動くモードにする
        if ((playerTransform.position - transform.position).sqrMagnitude > reExplorationDistance * reExplorationDistance)
        {
            state = State.Moving;
        }
    }

    private void ProvePlayer()
    {
        Vector3 toPlayer = playerTransform.position - transform.position;
        Vector3 desiredVelocity = toPlayer.normalized * maxSpeed;
        Vector3 streering = desiredVelocity - rb.linearVelocity;

        // streeringを距離に応じて減衰
        float distance = toPlayer.magnitude;
        float attenuation = Mathf.Clamp01(distance / discoveryDistance);

        Vector3 acce = streering * moveAttenuation * attenuation;
        rb.AddForce(acce, ForceMode.VelocityChange);

        // プレイヤーとの距離が近くなったら攻撃状態に遷移
        if (distance < discoveryDistance)
        {
            state = State.Attack;
            rb.linearVelocity = Vector3.zero; // 移動を止める
        }
    }
}
