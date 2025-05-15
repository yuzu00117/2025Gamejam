using UnityEditor.Build;
using UnityEngine;

public class OniAttackState : OniStateBase
{
    private Vector3 targetPos = Vector3.zero; // 敵が攻撃する座標
    private float attackTime = 0.0f;
    private float attackCoolTime = 0.0f;
    private readonly float MAX_JUMP_HEIGHT = 10.0f; // ジャンプの最大高さ
    private bool isAttacking = false;
    private Collider collider;

    protected override void Enter()
    {
        base.Enter();
        targetPos = player.position;
        attackTime = oni.status.attackSpeed;
        attackCoolTime = 0.0f;

        rb.linearVelocity = Vector3.zero;

        collider = oni.GetComponent<Collider>();
    }

    protected override void Update()
    {
        base.Update();

        Vector3 toPlayer = player.position - transform.position;

        if(!isAttacking) attackCoolTime += Time.deltaTime;

        // クールダウンが終わったら攻撃する
        if (attackCoolTime > oni.status.attackInterval && !isAttacking && player) {
            attackCoolTime = 0.0f;
            isAttacking = true;
            attackTime = oni.status.attackSpeed;

            targetPos = player.position;

            Vector3 diff = targetPos - transform.position;

            float vX = diff.x / oni.status.attackSpeed;
            float vY = diff.y + 0.5f * Mathf.Abs(Physics.gravity.magnitude) * oni.status.attackSpeed * oni.status.attackSpeed / oni.status.attackSpeed;


            rb.AddForce(new Vector3(vX, vY, 0.0f), ForceMode.VelocityChange);
        }

        // プレイヤーが指定の範囲から離れたら攻撃をやめる
        if(toPlayer.sqrMagnitude > oni.status.attackRange * oni.status.attackRange) {
            ChangeState(new OniChaseState());
            return;
        }

        // 差分が設定したメートル差がある場合ステートを変える
        if (-toPlayer.y > oni.playerYDiff && oni.isOnGround && !isAttacking) {
            ChangeState(new OniFallState());
            return;
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!isAttacking) return;

        Vector3 diff = targetPos - transform.position;
        float distance = diff.sqrMagnitude;

        Vector3 acce = (diff - rb.linearVelocity * attackTime) * 2.0f / (attackTime * attackTime);

        attackTime -= Time.fixedDeltaTime;

        if(attackTime <= 0.0f) {

            Debug.Log("Attack Finish!");

            //rb.linearVelocity = Vector3.zero;
            isAttacking = false;
            attackCoolTime = 0.0f;
            attackTime = oni.status.attackInterval;

            collider.isTrigger = false;

            return;
        }

        //rb.AddForce(acce);
    }

    protected override void Exit()
    {
        base.Exit();
        collider.isTrigger = false;
    }
}
