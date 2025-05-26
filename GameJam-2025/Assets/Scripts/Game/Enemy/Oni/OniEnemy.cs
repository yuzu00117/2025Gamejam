using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class OniEnemy : EnemyBasic
{
    public float jumpAngleRange = 20.0f;    // プレイヤーの頭上にジャンプする角度の範囲

    private NavMeshAgent agent;         // NavMeshエージェント
    private Transform player;
    private Rigidbody rb;
    private PlayerController playerController;
    public bool isOnGround = false; // 地面にいるかどうか

    private OniStateBase state; // 現在の状態
    private StateManager stateManager; // ステートマネージャー

    public float slowRange = 8.0f; // 距離減衰を始める範囲

    //[ReadOnly] public string currentStateName; // 現在のステート名
    [SerializeField] private Vector3 groundRayOffset = new Vector3(0.0f, 0.5f, 0.0f); // 地面のRayのオフセット
    [SerializeField] private float groundRayDistance = 0.5f; // 地面のRayの長さ
    [SerializeField] public float playerYDiff = 5.0f; // 設定したメートル差がある場合ジャンプする
    [SerializeField] public float allowance = 2.0f; // ジャンプするときにどれくらい余裕を持たせるか
    [SerializeField] public float maxJumpHeight = 5.0f; // ジャンプの最大高さ

    protected override void Start()
    {
        base.Start();
        player = GamePlayManager.instance.GetPlayer();
        playerController = player.GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();

        // ステートの設定
        stateManager = new StateManager();
        state = new OniStateBase(this, stateManager);
        state.ChangeState(new OniChaseState());

        // NavMeshエージェントの設定
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = false; // NavMeshエージェントを無効にする
        agent.speed = status.moveSpeed; // エージェントの移動速度を設定
    }

    protected override void Move()
    {

        // Z軸の移動を禁止
        transform.position = new Vector3(transform.position.x, transform.position.y, 0.0f);

        stateManager.Update();
    }

    private void FixedUpdate()
    {
        Vector3 toPlayer = new Vector3(player.position.x - transform.position.x, 0.0f, 0.0f);
        Vector3 dir = toPlayer.normalized;

        float playerEnemyYDiff = player.position.y - transform.position.y;

        Ray groundRay = new Ray(transform.position, Vector3.down);
        Debug.DrawRay(groundRay.origin, groundRay.direction * groundRayDistance, Color.red);

        // 地面にいるかどうかをRayで判定
        RaycastHit hit;
        if (Physics.Raycast(transform.position + groundRayOffset, Vector3.down, out hit, groundRayDistance))
        {
            // 地面にいる
            isOnGround = true;
        }
        else
        {
            // 地面にいない
            isOnGround = false;
        }

        stateManager.FixedUpdate();
    }

    /// <summary>
    /// 剛体を取得します。
    /// </summary>
    /// <returns>剛体</returns>
    public Rigidbody GetRigidbody()
    {
        return rb;
    }

    private void OnTriggerEnter(Collider other)
    {
        stateManager.OnTriggerEnter(other);
    }

    private void OnGUI()
    {
        stateManager.UpdateWindow();
    }
}
