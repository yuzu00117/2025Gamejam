using UnityEngine;
using System.Collections;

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

    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private float groundAheadOffset = 0.5f;
    [SerializeField] private LayerMask groundLayer;

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody>();
        rb.sleepThreshold = 0f; // スリープ無効化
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
        StartCoroutine(DelayedJump());
    }

    private IEnumerator DelayedJump()
    {
        yield return null; // 1フレーム待つ
        rb.velocity = Vector3.zero;
        Vector3 jumpDirection = (transform.right * moveDirection + Vector3.up).normalized;
        rb.AddForce(jumpDirection * jumpForce, ForceMode.VelocityChange);
    }

    private bool IsGrounded()
    {
        if (groundCheckOrigin == null) return false;

        bool grounded = Physics.CheckSphere(groundCheckOrigin.position, groundCheckRadius, groundLayer);
        Debug.DrawRay(groundCheckOrigin.position, Vector3.down * 0.1f, grounded ? Color.green : Color.red);
        return grounded;
    }

    private bool IsGroundAhead()
    {
        if (groundCheckOrigin == null) return true;

        Vector3 checkPosition = groundCheckOrigin.position + transform.right * moveDirection * groundAheadOffset;

        bool hasGround = Physics.CheckSphere(checkPosition, groundCheckRadius, groundLayer);
        Debug.DrawRay(checkPosition, Vector3.down * 0.1f, hasGround ? Color.cyan : Color.magenta);
        return hasGround;
    }

    private void Flip()
    {
        moveDirection *= -1;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale;
    }
}