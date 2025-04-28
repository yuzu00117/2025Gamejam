using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeakPointEnemy : MonoBehaviour
{
    public Vector3 offset = Vector3.zero;
    public float angle = 0.0f;
    public float lineLength = 3.0f;
    
    public float allowedAngle = 10.0f; // 許容角度
    public float allowedDistance =10.0f; // 許容距離

    public float lineWidth = 3.0f; // 線の幅

    [SerializeField] private float lineThreshold = 1e-16f; // 線の長さの閾値
    [SerializeField] private float matchRate = 0.5f;
    [SerializeField] private List<GameObject> meshObjects;


    private Vector3 startPoint;
    private Vector3 endPoint;

    private LineRenderer lineRenderer;
    private PlayerAttack playerAttack;
    private EnemyBasic basic;

    private bool isHited = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        basic = GetComponent<EnemyBasic>();

        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;

        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;

        lineRenderer.useWorldSpace = true;
        lineRenderer.SetPosition(0, startPoint);
        lineRenderer.SetPosition(1, endPoint);

        lineRenderer.material = basic.status.lineMaterial;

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

        //PlayerAttackingUpdate();
    }

    private void PlayerAttackingUpdate()
    {
        if (!playerAttack.IsAttacking()) return;
        if(playerAttack.attackPoints.Count == 0) return;

        // プレイヤーの攻撃の開始位置と終了位置
        Vector2 playerStartPos = playerAttack.attackPoints[0];
        Vector2 playerEndPos = playerAttack.attackPoints[playerAttack.attackPoints.Count - 1];

        Debug.DrawLine(playerStartPos, playerEndPos, Color.red);

        // 平行判定
        float dot = Vector2.Dot((endPoint - startPoint).normalized, (playerEndPos - playerStartPos).normalized);
        float angle = Mathf.Acos(Mathf.Abs(dot)) * Mathf.Rad2Deg;

        if (angle < allowedAngle)  {

            Debug.Log("Angle");

            float distance = DistanceBetweenLineAndSegment(startPoint, endPoint, playerStartPos, playerEndPos);
            if (distance < allowedDistance) {
                // 攻撃ヒット
                Debug.Log("Hit!");

                isHited = true;
            }
        }
    }

    private void OnTriggerStay(Collider collider)
    {
        if (collider.tag != "Attack") return;

        PlayerAttackingUpdate();
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.tag != "Attack") return;
        if (!isHited) return;

        Mesh mesh = basic.GetMesh();

        Vector3 attackNormal = Vector3.Cross(endPoint - startPoint, Vector3.forward).normalized;

        foreach (var meshObj in meshObjects) {
            var cutObjcts = MeshCut.CutMesh(meshObj, startPoint, attackNormal);

            SetUpCuttedObject(cutObjcts.original_anitiNormalside);
            SetUpCuttedObject(cutObjcts.copy_normalside);
        }
    }

    private void OnDrawGizmos()
    {
        startPoint = transform.position + offset + Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;
        endPoint = transform.position + offset - Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(startPoint, endPoint);
    }

    private float DistanceBetweenLineAndSegment(Vector2 lineA, Vector2 lineB, Vector2 segA, Vector2 segB)
    {
        // 線（lineA-lineB）に、移動開始点と終了点（segA, segB）を落とした距離の最小値を使う
        float d1 = DistancePointToLine(segA, lineA, lineB);
        float d2 = DistancePointToLine(segB, lineA, lineB);
        return Mathf.Min(d1, d2);
    }

    private float DistancePointToLine(Vector2 point, Vector2 lineStart, Vector2 lineEnd)
    {
        Vector2 line = lineEnd - lineStart;
        Vector2 toPoint = point - lineStart;
        float t = Mathf.Clamp01(Vector2.Dot(toPoint, line) / line.sqrMagnitude);
        Vector2 projection = lineStart + t * line;
        return Vector2.Distance(point, projection);
    }

    private void SetUpCuttedObject(GameObject gameObject)
    {
        Collider collision = gameObject.GetComponent<Collider>();

        if (collision != null) {
            Destroy(collision);
        }

        var meshCollider = gameObject.AddComponent<MeshCollider>();
        meshCollider.convex = true;
        meshCollider.sharedMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;

        var rb = gameObject.GetComponent<Rigidbody>();

        if (rb == null) {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None | RigidbodyConstraints.FreezePositionZ;

        rb.AddForce(playerAttack.GetComponent<Rigidbody>().linearVelocity * 0.5f, ForceMode.Impulse);

        gameObject.AddComponent<ShrinkOnFall>();

        Destroy(gameObject.GetComponent<WeakPointEnemy>());
        Destroy(gameObject.GetComponent<LineRenderer>());
        Destroy(gameObject.GetComponent<EnemyBasic>());

        gameObject.layer = LayerMask.NameToLayer("Default"); // 敵のレイヤーに設定
    }
}
