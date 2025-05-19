using UnityEngine;

public class OniFallState : OniStateBase
{
    bool previouslyOnGround = false;

    protected override void Enter()
    {
        base.Enter();

        agent.enabled = true;
        rb.isKinematic = true;
    }

    protected override void FixedUpdate()
    {
        Vector3 toPlayer = player.position - transform.position;
        float xDir = toPlayer.x < 0 ? -1 : 1;

        // エネミーがプレイヤーよりも上か
        if (-toPlayer.y < 0) {
            ChangeState(new OniChaseState());
            return;
        }

        // 空中にいたら物理演算に任せる
        //agent.enabled = oni.isOnGround;
        //rb.isKinematic = oni.isOnGround;

        //// 初めて地面から離れたときエージェントの速度を剛体に渡す
        //if(previouslyOnGround && !oni.isOnGround) {
        //    rb.linearVelocity = agent.velocity;
        //}

        const float attackFov = 45.0f; // 攻撃の視野角
        float besideDot = Vector2.Dot(Vector2.right * xDir, toPlayer.normalized);
        bool isBeside = Mathf.Abs(besideDot) > Mathf.Cos(Mathf.Deg2Rad * attackFov * 0.5f);

        if (isBeside) {
            ChangeState(new OniAttackState());
            return;
        }

        //// 目標を設定
        if (oni.isOnGround) agent.SetDestination(player.position);

        //previouslyOnGround = oni.isOnGround;
    }

    protected override void Exit()
    {
        base.Exit();

        rb.isKinematic = false;
        agent.enabled = false;

        rb.linearVelocity = agent.velocity;
    }
}
