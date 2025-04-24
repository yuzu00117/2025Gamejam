using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeakPointEnemy : MonoBehaviour
{
    public Vector3 offset = Vector3.zero;
    public float angle = 0.0f;
    public float lineLength = 3.0f;
    public float angleD = 0.0f;
    public float lineWidth = 3.0f; // 線の幅

    [SerializeField] private float lineThreshold = 1e-16f; // 線の長さの閾値
    [SerializeField] private float matchRate = 0.5f;


    private Vector3 startPoint;
    private Vector3 endPoint;

    private LineRenderer lineRenderer;
    private PlayerAttack playerAttack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;

        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;

        lineRenderer.useWorldSpace = true;
        lineRenderer.SetPosition(0, startPoint);
        lineRenderer.SetPosition(1, endPoint);

        GameObject player = GameObject.Find("Player");
        playerAttack = player.GetComponent<PlayerAttack>();
    }

    // Update is called once per frame
    void Update()
    {
        startPoint = transform.position + offset + Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;
        endPoint = transform.position + offset - Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;

        lineRenderer.SetPosition(0, startPoint);
        lineRenderer.SetPosition(1, endPoint);

        PlayerAttackingUpdate();
    }

    private void PlayerAttackingUpdate()
    {
        if (!playerAttack.IsAttacking()) return;
        if(playerAttack.attackPoints.Count == 0) return;

        // プレイヤーの攻撃の開始位置と終了位置
        Vector2 playerStartPos = playerAttack.attackPoints[0];
        Vector2 playerEndPos = playerAttack.attackPoints[playerAttack.attackPoints.Count - 1];

        Debug.DrawLine(playerStartPos, playerEndPos, Color.red);

        // プレイヤーのX上に敵の線のXがかぶってるなら
        if(startPoint.x < playerEndPos.x && endPoint.x > playerStartPos.x)
        {
            float angle = Vector3.Angle((endPoint - startPoint).normalized, (playerEndPos - playerStartPos).normalized);

            Debug.Log("Angle: " + angle);
            Debug.Log("軌跡上に敵のXがあるよおお");

            // 角度が近かったら当たり
            if (angle < 45.0f)
            {
                Debug.Log("Hit!!");
            }
        }
    }

    private static bool IsCrossing(Vector2 startPoint1, Vector2 endPoint1, Vector2 startPoint2, Vector2 endPoint2)
    {
        // ベクトルP1Q1
        var vector1 = endPoint1 - startPoint1;
        // ベクトルP2Q2
        var vector2 = endPoint2 - startPoint2;
        //
        // 以下条件をすべて満たすときが交差となる
        //
        //    P1Q1 x P1P2 と P1Q1 x P1Q2 が異符号
        //                かつ
        //    P2Q2 x P2P1 と P2Q2 x P2Q1 が異符号
        //
        return Cross(vector1, startPoint2 - startPoint1) * Cross(vector1, endPoint2 - startPoint1) < 0 &&
               Cross(vector2, startPoint1 - startPoint2) * Cross(vector2, endPoint1 - startPoint2) < 0;
    }

    private static float Cross(Vector2 p1, Vector2 p2)
        => (p1.x * p2.y - p1.y * p2.x);
}
