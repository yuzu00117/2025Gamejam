using Unity.Hierarchy;
using UnityEditor.Build;
using UnityEngine;

public class OniAttackState : OniStateBase
{
    private Vector3 targetPos = Vector3.zero; // 敵が攻撃する座標
    private float attackTime = 0.0f;
    private float attackCoolTime = 0.0f;
    private bool isAttacking = false;
    private Collider collider;

    protected override void Enter()
    {
        base.Enter();
        targetPos = player.position;
        attackTime = oni.status.attackSpeed;
        attackCoolTime = oni.status.attackInterval * 0.5f; // 攻撃クールタイムを半分にする

        rb.linearVelocity = Vector3.zero;

        collider = oni.GetComponent<Collider>();
    }

    protected override void Update()
    {
        base.Update();

        Vector3 toPlayer = player.position - transform.position;

        if (!isAttacking) attackCoolTime += Time.deltaTime;
        if (isAttacking) attackTime += Time.deltaTime;

        // クールダウンが終わったら攻撃する
        if (attackCoolTime > oni.status.attackInterval && !isAttacking) {
            Debug.Log("Attack!!");

            attackCoolTime = 0.0f;
            isAttacking = true;
            attackTime = 0.0f;

            targetPos = player.position;

            Vector3 diff = (targetPos - transform.position) + (targetPos - transform.position).normalized * 2.0f;
            float time = oni.status.attackSpeed;

            float vX = diff.x / time;
            float vY = (diff.y + 0.5f * Mathf.Abs(Physics.gravity.y) * time * time) / time;

            Vector3 desiredVelocity = new Vector3(vX, vY, 0.0f);
            Vector3 impulse = desiredVelocity * rb.mass; // Δv * m = impulse

            rb.AddForce(impulse, ForceMode.Impulse);
        }

        if (attackTime >= oni.status.attackSpeed && isAttacking) {
            rb.linearVelocity = Vector3.zero;
            isAttacking = false;
            attackCoolTime = 0.0f;
            collider.isTrigger = false;
        }

        // プレイヤーが指定の範囲から離れたら攻撃をやめる
        if (toPlayer.sqrMagnitude > oni.status.attackRange * oni.status.attackRange) {
            ChangeState(new OniChaseState());
            return;
        }

        // 差分が設定したメートル差がある場合ステートを変える
        if (-toPlayer.y > oni.playerYDiff && oni.isOnGround && !isAttacking) {
            ChangeState(new OniFallState());
            return;
        }
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);

        if (!isAttacking) return;
        if (!other.CompareTag("Player")) return;

        float besidePower = rb.linearVelocity.x;

        player.GetComponent<PlayerStatus>().AddDamage(oni.status.attackPower);
        player.GetComponent<PlayerController>().KnokBack(new Vector3(besidePower * 5.0f, 0.0f));
    }

    protected override void Exit()
    {
        base.Exit();
        collider.isTrigger = false;
    }

    protected override void UpdateWindow()
    {
        base.UpdateWindow();

        // フォントサイズを大きくする
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 20;
        style.normal.textColor = Color.white;
        GUI.skin.label = style;


        GUI.Label(new Rect(0, 0, 800, 400), "Attack State");
        GUI.Label(new Rect(0, 20, 800, 400), "Attack Time: " + attackTime);
        GUI.Label(new Rect(0, 40, 800, 400), "Attack Cool Time: " + attackCoolTime);
    }

    /// <summary>
    /// 開始地点と終了地点、角度から発射速度を計算する
    /// </summary>
    /// <param name="start">開始地点</param>
    /// <param name="end">終了地点</param>
    /// <param name="angle">角度</param>
    /// <returns></returns>
    // XY平面用：角度から速度を求めてベクトルを返す
    private Vector3 CalucateLaunchVelocity(Vector3 start, Vector3 end, float angle)
    {
        float g = Mathf.Abs(Physics.gravity.y); // 重力加速度
        float x = end.x - start.x; // 水平方向距離
        float y = end.y - start.y; // 高低差
        float rad = angle * Mathf.Deg2Rad; // 角度をラジアンに変換

        float speed = Mathf.Sqrt((g * x * x) / (2f * Mathf.Cos(rad) * Mathf.Cos(rad) * (x * Mathf.Tan(rad) + y)));

        if(float.IsNaN(speed)) {
            Debug.Log("発射速度が計算できませんでした。");
            return Vector3.zero;
        }

        float vx = speed * Mathf.Cos(rad); // 水平方向の速度
        float vy = speed * Mathf.Sin(rad); // 垂直方向の速度

        // 速度ベクトルを返す
        return new Vector3(vx, vy, 0.0f);
    }

    private (float min, float max) GetAngleRange(Vector3 start, Vector3 end, float v)
    {   
        Vector3 diff = end - start;

        float x = new Vector2(diff.x, diff.z).magnitude; // 水平方向の距離
        float y = diff.y;
        float g = Mathf.Abs(Physics.gravity.y);

        float v2 = v * v;
        float v4 = v2 * v2;

        float rootTerm = v4 - g * (g * x * x + 2 * y * v2);

        if (rootTerm < 0f)
        {
            Debug.Log("発射角度が計算できませんでした。");
            return (0, 0);
        }

        float sqrt = Mathf.Sqrt(rootTerm);

        float tan1 = (v2 + sqrt) / (g * x);
        float tan2 = (v2 - sqrt) / (g * x);

        float angle1 = Mathf.Atan(tan1);
        float angle2 = Mathf.Atan(tan2);

        float min = Mathf.Min(angle1, angle2);
        float max = Mathf.Max(angle1, angle2);

        return (min, max);
    }
}
