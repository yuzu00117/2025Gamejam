using UnityEngine;

public class MachineEnemy : EnemyBasic
{
    public float moveSpeed = 2.0f;              // 移動速度
    public float groundCheckDistance = 1.0f;    // 足場の確認距離
    public Transform groundCheckOrigin;         // 足元のチェック用の位置（エンプティなど）

    private int moveDirection = 1;              // 右: +1, 左: -1

    protected override void Start()
    {
        base.Start();
    }

    protected override void Move()
    {
        // 横方向に移動
        transform.position += Vector3.right * moveSpeed * moveDirection * Time.deltaTime;

        // 足場があるか確認
        if (!IsGroundAhead())
        {
            // 足場がなければ反転
            Flip();
        }
    }

    private bool IsGroundAhead()
    {
        if (groundCheckOrigin == null)
        {
            Debug.LogWarning("groundCheckOrigin が設定されていません！");
            return true;
        }

        // 足元の前方に Ray を飛ばして地面があるか確認
        Vector3 direction = Vector3.down;
        Vector3 origin = groundCheckOrigin.position + Vector3.right * moveDirection * 0.5f;

        // デバッグ用に可視化
        Debug.DrawRay(origin, direction * groundCheckDistance, Color.red);

        return Physics.Raycast(origin, direction, groundCheckDistance);
    }

    private void Flip()
    {
        // 向きを反転
        moveDirection *= -1;

        // スプライトやモデルの反転（必要なら）
        Vector3 localScale = transform.localScale;
        localScale.x = Mathf.Abs(localScale.x) * moveDirection;
        transform.localScale = localScale;
    }
}
