using Unity.Collections.LowLevel.Unsafe;
using UnityEditor.Build;
using UnityEngine;

public class OniChaseState : OniStateBase
{
    const float jumpCoolTimeMax = 0.5f; // ジャンプのクールタイム

    private float jumpHeight = 0.0f;
    private bool isJumping = false;
    private float jumpCoolTime = 0.0f;
    private Collider collider;
    private PlayerAttack playerAttack;

    protected override void Enter()
    {
        base.Enter();
        collider = oni.GetComponent<Collider>();
        playerAttack = player.GetComponent<PlayerAttack>();
    }

    protected override void Update()
    {
        base.Update();

        if(oni.isOnGround) jumpCoolTime += Time.deltaTime;
        else jumpCoolTime = 0.0f;
    }

    protected override void FixedUpdate()
    {
        EnemyStatus enemyStatus = oni.status;

        Vector3 toPlayer = player.position - transform.position;
        float xDir = toPlayer.x < 0 ? -1 : 1;

        #region 移動処理

        // 現在の速度を取得
        Vector3 velocity = rb.linearVelocity;
        float currentSpeed = velocity.sqrMagnitude;

        // 距離によって速度を減衰する
        float xDiff = Mathf.Abs(toPlayer.x) + oni.status.attackRange;
        float t = Mathf.Clamp01(1f - (xDiff / oni.slowRange)); // slowRangeは減速開始距離
        float speedFactor = 1f - t; // 近づくほど 0 に近づく

        // 一定の速度で移動する
        rb.linearVelocity = new Vector3(xDir * enemyStatus.moveSpeed * speedFactor, velocity.y, 0.0f);

        #endregion

        #region ジャンプ処理

        // プレイヤーの高さとエネミーの高さの差を計算
        float playerEnemyYDiff = player.position.y - transform.position.y;

        // 設定された差分よりも大きくてジャンプしてない
        if(playerEnemyYDiff > oni.playerYDiff && oni.isOnGround && !isJumping && jumpCoolTime > jumpCoolTimeMax) {
            Vector2 playerDiff = new Vector2(player.position.x - transform.position.x, player.position.y - transform.position.y);
            Vector2 dir2 = playerDiff.normalized;

            float dot = Vector2.Dot(Vector2.up, dir2);

            // 頭上に飛べるような角度にプレイヤーがいる場合真上にジャンプする
            if(Mathf.Abs(Mathf.Acos(dot)) < Mathf.Deg2Rad * oni.jumpAngleRange) {
                jumpHeight = playerEnemyYDiff + oni.allowance;
                float jumpVelocity = Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * jumpHeight);

                rb.AddForce(Vector3.up * jumpVelocity, ForceMode.Impulse);

                isJumping = true;
                jumpCoolTime = 0.0f;

                // ジャンプするときに床をすり抜けるよに
                collider.isTrigger = true;
            }
        } else if(isJumping && rb.linearVelocity.y <= 2.0f) {
            // 速度が落下に近づいたらすり抜けを辞める
            collider.isTrigger = false;
            isJumping = false;
        }

        #endregion

        #region プレイヤーよりも上にいるときの落下処理

        if(-playerEnemyYDiff > oni.playerYDiff && oni.isOnGround && !isJumping) {
            ChangeState(new OniFallState());
            return;
        }

        #endregion

        #region 攻撃処理
        const float attackFov = 45.0f; // 攻撃の視野角
        float besideDot = Vector2.Dot(Vector2.right * xDir, toPlayer.normalized);
        bool isBeside = Mathf.Abs(besideDot) > Mathf.Cos(Mathf.Deg2Rad * attackFov * 0.5f);


        // プレイヤーとの距離が攻撃範囲よりも近い
        if (toPlayer.sqrMagnitude <= oni.status.attackRange * oni.status.attackRange && !playerAttack.IsAttacking() && 
            oni.isOnGround && !isJumping && isBeside)
        {
            ChangeState(new OniAttackState());
            return;
        }
        #endregion
    }

    protected override void UpdateWindow()
    {
        base.UpdateWindow();

        base.UpdateWindow();

        // フォントサイズを大きくする
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 20;
        style.normal.textColor = Color.white;
        GUI.skin.label = style;


        GUI.Label(new Rect(0, 0, 800, 400), "Chase State");
        GUI.Label(new Rect(0, 50, 800, 400), "Jump Cool Time: " + jumpCoolTime);
        GUI.Label(new Rect(0, 70, 800, 400), "Jump Height: " + jumpHeight);
    }
}
