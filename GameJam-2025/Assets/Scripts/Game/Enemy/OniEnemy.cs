using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class OniEnemy : EnemyBasic
{
    private NavMeshAgent agent;         // NavMeshエージェント
    private Transform player;
    private Rigidbody rb;
    private PlayerController playerController;
    private bool isOnGround = false; // 地面にいるかどうか

    [SerializeField] private float groundRayDistance = 0.5f; // 地面のRayの長さ
    [SerializeField] private float playerYDiff = 5.0f; // 設定したメートル差がある場合ジャンプする
    [SerializeField] private float allowance = 2.0f; // ジャンプするときにどれくらい余裕を持たせるか
    [SerializeField] private float maxJumpHeight = 5.0f; // ジャンプの最大高さ




    protected override void Start()
    {
        base.Start();
        player = GamePlayManager.instance.GetPlayer();
        playerController = player.GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    protected override void Move()
    {

        // Z軸の移動を禁止
        transform.position = new Vector3(transform.position.x, transform.position.y, 0.0f);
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
        if (Physics.Raycast(transform.position, Vector3.down, out hit, groundRayDistance))
        {
            // 地面にいる
            isOnGround = true;
        }
        else
        {
            // 地面にいない
            isOnGround = false;
        }

        // プレイヤーがエネミーより上にいる場合のジャンプ処理
        if (playerEnemyYDiff >= playerYDiff && isOnGround)
        {

            // 上の障害物があった場合
            GameObject upObject = null;
            if (Physics.Raycast(transform.position, Vector3.up, out RaycastHit hit2, maxJumpHeight))
            {
                upObject = hit2.collider.gameObject;

                // v = √(2gh)
                float jumpVelocity = Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * (playerYDiff + allowance));
                rb.AddForce(Vector3.up * jumpVelocity * rb.mass, ForceMode.Impulse);
            }
        } else if(player.position.y - transform.position.y < 0.0f && isOnGround) { // エネミーがプレイヤーより上にいる
            // 降りる
            if (rb.linearVelocity.sqrMagnitude < status.moveSpeed * status.moveSpeed)
            {
                rb.AddForce(Vector3.right * status.moveSpeed, ForceMode.VelocityChange);
            }
        } else {
            // 一定の速度でプレイヤーに向かって移動する
            if (rb.linearVelocity.sqrMagnitude < status.moveSpeed * status.moveSpeed)
            {
                rb.AddForce(dir * status.moveSpeed, ForceMode.VelocityChange);
            }
        }
    }
}
