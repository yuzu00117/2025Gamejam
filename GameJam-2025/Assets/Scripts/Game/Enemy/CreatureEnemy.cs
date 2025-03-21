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

    private float flipCooldown = 0.5f;          // 反転のクールタイム
    private float lastFlipTime = -999f;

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

        // 地面にいるときだけ足場チェックして反転（クールタイム付き）
        if (IsGrounded() && !IsGroundAhead() && Time.time - lastFlipTime >= flipCooldown)
        {
            Flip();
            lastFlipTime = Time.time;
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

        rb.linearVelocity = new Vector3(0f, 0f, 0f); // 安定させる
        Vector3 jumpDirection = (Vector3.right * moveDirection * 0.5f + Vector3.up * 1.2f).normalized;

        rb.AddForce(jumpDirection * jumpForce, ForceMode.Impulse); // VelocityChange → Impulse に変更
    }

    private bool IsGrounded()
    {
        if (groundCheckOrigin == null) return false;

        Collider[] colliders = Physics.OverlapSphere(groundCheckOrigin.position, groundCheckRadius);
        foreach (Collider col in colliders)
        {
            if (col.CompareTag("Ground")) // ← タグが "Ground" のものだけを地面と判定
            {
                Debug.DrawRay(groundCheckOrigin.position, Vector3.down * 0.1f, Color.green);
                return true;
            }
        }

        Debug.DrawRay(groundCheckOrigin.position, Vector3.down * 0.1f, Color.red);
        return false;
    }


    private bool IsGroundAhead()
    {
        if (groundCheckOrigin == null) return true;

        Vector3 forward = Vector3.right * moveDirection;
        Vector3 basePos = groundCheckOrigin.position;
        Vector3 checkPos = new Vector3(basePos.x + forward.x * groundAheadOffset, basePos.y - 0.05f, basePos.z);

        Collider[] colliders = Physics.OverlapSphere(checkPos, groundCheckRadius);
        foreach (Collider col in colliders)
        {
            if (col.CompareTag("Ground")) // ← タグで判定
            {
                Debug.DrawRay(checkPos, Vector3.down * 0.1f, Color.cyan);
                return true;
            }
        }

        Debug.DrawRay(checkPos, Vector3.down * 0.1f, Color.magenta);
        return false;
    }


    private void Flip()
    {
        moveDirection *= -1;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheckOrigin == null) return;

        Vector3 forward = Vector3.right * moveDirection;
        Vector3 basePos = groundCheckOrigin.position;
        Vector3 checkPos = new Vector3(basePos.x + forward.x * groundAheadOffset, basePos.y - 0.05f, basePos.z);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(checkPos, groundCheckRadius);
    }
}
