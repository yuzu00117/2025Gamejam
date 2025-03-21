using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CreatureEnemy : EnemyBasic
{
    public float moveSpeed = 2.0f;              // 移動のスピード
    public float jumpInterval = 2.0f;           // ジャンプの間隔（秒）
    public float jumpForce = 5.0f;              // ジャンプ力（固定値）
    public Transform groundCheckOrigin;         // 足元の位置
    public float groundCheckDistance = 1.0f;    // 地面チェックの距離

    private Rigidbody rb;
    private int moveDirection = 1;              // 右: +1, 左: -1
    private float jumpTimer = 0.0f;

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody>();
        rb.WakeUp();
    }

    protected override void Move()
    {
        jumpTimer += Time.deltaTime;

        if (IsGrounded() && jumpTimer >= jumpInterval)
        {
            Jump();
            jumpTimer = 0f;
        }

        // 足場がなければ反転
        if (!IsGroundAhead())
        {
            Flip();
        }
    }

    private void Jump()
    {
        rb.WakeUp();
        Vector3 jumpDirection = (Vector3.right * moveDirection + Vector3.up).normalized;
        rb.linearVelocity = Vector3.zero; // 一度速度をリセット（安定のため）
        rb.AddForce(jumpDirection * jumpForce, ForceMode.VelocityChange);
    }

    private bool IsGrounded()
    {
        if (groundCheckOrigin == null) return false;
        return Physics.Raycast(groundCheckOrigin.position, Vector3.down, groundCheckDistance);
    }

    private bool IsGroundAhead()
    {
        if (groundCheckOrigin == null) return true;
        Vector3 origin = groundCheckOrigin.position + Vector3.right * moveDirection * 0.5f;
        Debug.DrawRay(origin, Vector3.down * groundCheckDistance, Color.green);
        return Physics.Raycast(origin, Vector3.down, groundCheckDistance);
    }

    private void Flip()
    {
        moveDirection *= -1;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale;
    }
}
