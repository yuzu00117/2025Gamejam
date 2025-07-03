using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.VFX;

/// <summary>
/// 弱点ラインを持つ敵クラス
/// プレイヤーの攻撃がラインに沿っているかを判定し、ヒット時にメッシュをカットする
/// </summary>
public class WeakPointEnemy : MonoBehaviour
{
    // ラインの中心からのオフセット
    public Vector3 offset = Vector3.zero;
    // ラインの傾き（角度）
    public float angle = 0.0f;
    // ラインの長さ
    public float lineLength = 3.0f;

    // ラインをランダムに分割するかどうかのフラグ
    public bool isRandomDivide = true;

    // ラインの角度の種類
    public List<float> randAngles = new List<float> { 0.0f, 45.0f, 90.0f, 135.0f, 180.0f };

    // 許容される攻撃角度
    public float allowedAngle = 20.0f; // 2025/05/27 角度を10度から20度に変更 
    // ラインからの許容距離
    public float allowedDistance = 20.0f; // 2025/05/27 距離を10から20に変更

    // ラインの幅（太さ）
    public float lineWidth = 1.0f;

    [SerializeField] private float lineThreshold = 1e-16f; // 線の有効とみなす閾値（未使用？）
    [SerializeField] private float matchRate = 0.5f; // 攻撃判定に必要なマッチ率（未使用？）
    [SerializeField] private List<GameObject> meshObjects; // カット対象のメッシュオブジェクト
    [SerializeField] private VisualEffect SennEffectPrefab;
    [SerializeField] private VisualEffect HitSlashEffectPrefab; // ヒットスラッシュエフェクト

    [SerializeField] private float cutForce = 5.0f; // カット後のオブジェクトに与える力

    private Vector3 startPoint; // ラインの始点
    private Vector3 endPoint;   // ラインの終点


    private LineRenderer lineRenderer; // ラインを描画するコンポーネント
    private PlayerAttack playerAttack; // プレイヤー攻撃スクリプトへの参照
    private PlayerStatus playerStatus; // プレイヤーのステータスへの参照
    private EnemyBasic basic;           // 敵の基本情報
    private Collider collider; // コライダー
    private bool isCut = false; // カットされたかどうかのフラグ


    private bool isHited = false;          // 攻撃がヒットしたかどうかのフラグ
    private bool isHitedFirst = true;
    float hitStopDuration = 0.1f;          // ヒットストップの持続時間
    float hitStopDurationScale = 0.5f;     // ヒットストップ中の時間スケール
    private bool isHitStopActive = false;  // ヒットストップがアクティブかどうか
    private float hitStopTime = 0.0f;      // ヒットストップの時間


    private void OnEnable()
    {
        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
        }
    }

    private void OnDisable()
    {
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }
    /// <summary>
    /// 初期化処理
    /// </summary>
    void Start()
    {
        basic = GetComponent<EnemyBasic>();
        collider = GetComponent<Collider>();

        // Emptyオブジェクトを生成
        GameObject emptyObject = new GameObject("LineObject");
        emptyObject.transform.position = transform.position;
        emptyObject.transform.rotation = transform.rotation;
        emptyObject.transform.localScale = transform.localScale;
        emptyObject.transform.parent = transform;

        lineRenderer = emptyObject.AddComponent<LineRenderer>();

        // ラインレンダラーの設定
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        lineRenderer.useWorldSpace = true;
        lineRenderer.SetPosition(0, startPoint);
        lineRenderer.SetPosition(1, endPoint);
        lineRenderer.material = basic.status.lineMaterial;
        lineRenderer.gameObject.layer = LayerMask.NameToLayer("ColorOnly"); // LayerをColorOnlyに設定

        // プレイヤー情報取得
        GameObject player = GameObject.Find("Player");
        playerAttack = player.GetComponent<PlayerAttack>();
        playerStatus = player.GetComponent<PlayerStatus>();


        // ランダムでラインを分割する場合
        if (isRandomDivide && randAngles.Count > 0)
        {
            angle = randAngles[Random.Range(0, randAngles.Count)];
        }
    }

    /// <summary>
    /// 毎フレーム呼ばれる更新処理
    /// </summary>
    void Update()
    {
        // ラインの位置を更新
        startPoint = transform.position + offset + Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;
        endPoint = transform.position + offset - Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;

        lineRenderer.SetPosition(0, startPoint);
        lineRenderer.SetPosition(1, endPoint);

        if(isCut) {
            basic.AddDamage(playerStatus.attackPower);
            RerollLineAngle(); // ラインの角度を再設定
            // プレイヤーのHPを回復
            playerStatus.AddHealth(basic.status.healPlayer);

            if (basic.IsAlive()) {
                isCut = false;
            } else {
                Cut();
            }
        }

        if (isHited) 
        {
            if(isHitedFirst)
            {
                hitStopTime = 0.0f;
                Time.timeScale = hitStopDurationScale;
                isHitStopActive = true; // ヒットストップをアクティブにする
                isHitedFirst = false;
            }
        }
        else
        {
            isHitedFirst = true;
        }

        if (isHitStopActive)
        {
            if (hitStopTime >= hitStopDuration)
            {
                isHitStopActive = false;     // ヒットストップを終了
                Time.timeScale = 1.0f;       // 時間を元に戻す
                Time.fixedDeltaTime = 0.02f; // FixedUpdateの時間も元に戻す
            }
            else
            {
                hitStopTime += Time.unscaledDeltaTime;
            }
        }


        // プレイヤー攻撃中の判定は、トリガー内イベントで行う
        //PlayerAttackingUpdate();
    }

    private void OnDestroy()
    {
        // ラインレンダラーのオブジェクトを削除
        if (lineRenderer != null)
        {
            Destroy(lineRenderer.gameObject);
        }
    }

    /// <summary>
    /// プレイヤーの攻撃判定を行う
    /// </summary>
    private void PlayerAttackingUpdate()
    {
        if (!playerAttack.IsAttacking()) return;
        if (playerAttack.attackPoints.Count == 0) return;

        // プレイヤーの攻撃軌跡（開始点・終了点）
        Vector3 playerStartPos = playerAttack.attackPoints[0];
        Vector3 playerEndPos = playerAttack.attackPoints[playerAttack.attackPoints.Count - 1];
        Debug.DrawLine(playerStartPos, playerEndPos, Color.red);

        Vector3 attackDir = playerEndPos - playerStartPos;

        // 攻撃ラインがコリジョンを貫通しているかの判定
        bool startOutside = collider.bounds.Contains(playerStartPos);
        bool endOutside = collider.bounds.Contains(playerEndPos);

        if (startOutside && endOutside) return;
        if (!collider.bounds.IntersectRay(new Ray(playerStartPos, attackDir.normalized), out float distance) && distance <= attackDir.magnitude) return;

        // ラインとの角度差チェック
        float dot = Vector2.Dot((endPoint - startPoint).normalized, attackDir.normalized);
        float angle = Mathf.Acos(Mathf.Abs(dot)) * Mathf.Rad2Deg;

        if (angle < allowedAngle) {
            Debug.Log("Angle");

            // ラインと攻撃の距離チェック
            float lineDistance = DistanceBetweenLineAndSegment(startPoint, endPoint, playerStartPos, playerEndPos);
            if (lineDistance < allowedDistance) {
                Debug.Log("Hit!");
                isHited = true;
            }
        }
    }

    /// <summary>
    /// プレイヤーの攻撃がトリガーに触れている間呼ばれる
    /// </summary>
    private void OnTriggerStay(Collider collider)
    {
        if (collider.tag != "Attack") return;
        PlayerAttackingUpdate();
    }

    /// <summary>
    /// プレイヤーの攻撃がトリガーから抜けたときに呼ばれる
    /// </summary>
    private void OnTriggerExit(Collider collider)
    {
        if (collider.tag != "Attack") return;
        if (!isHited) return;
        isCut = true;
        PlayHitSlashEffect(); // ヒットスラッシュエフェクトを再生

        //// メッシュのカット処理
        //Vector3 attackNormal = Vector3.Cross(endPoint - startPoint, Vector3.forward).normalized;
        //GameObject cutObject = meshObjects[0];

        //// メッシュが複数あった場合はメッシュを一つにする処理をする
        //if (meshObjects.Count > 1) {
        //    bool isEqaulOriginal = false;

        //    CombineInstance[] combineInstance = new CombineInstance[meshObjects.Count];
        //    Material[] materials = null;

        //    for (int i = 0; i < meshObjects.Count; i++) {
        //        Mesh mesh;

        //        var obj = meshObjects[i];

        //        if (obj == gameObject) isEqaulOriginal = true;

        //        Transform parent = obj.transform.parent;

        //        var smr = obj.GetComponent<SkinnedMeshRenderer>();

        //        // スケールと移動を一旦原点に戻す
        //        Vector3 originalScale = smr.transform.localScale;

        //        smr.transform.localScale = Vector3.one;

        //        if (smr != null) {
        //            mesh = new Mesh();
        //            smr.BakeMesh(mesh);

        //            if (materials == null)
        //                materials = smr.sharedMaterials;

        //        } else {
        //            mesh = Instantiate(obj.GetComponent<MeshFilter>().sharedMesh);
        //            if (materials == null)
        //                materials = obj.GetComponent<MeshRenderer>().sharedMaterials;
        //        }

        //        // スケールと移動を元に戻す
        //        smr.transform.localScale = originalScale;

        //        combineInstance[i].mesh = mesh;
        //        combineInstance[i].transform = obj.transform.localToWorldMatrix;
        //        //combineInstance[i].transform = Matrix4x4.identity;
        //    }

        //    Mesh combinedMesh = new Mesh();
        //    combinedMesh.CombineMeshes(combineInstance, true, false);

        //    // 新しい結合後のメッシュを生成
        //    GameObject cutMeshObject = new GameObject("CutMeshObject");
        //    cutMeshObject.AddComponent<MeshFilter>().mesh = combinedMesh;
        //    cutMeshObject.AddComponent<MeshRenderer>().materials = materials;
        //    cutMeshObject.transform.position = transform.position;
        //    cutMeshObject.transform.rotation = transform.rotation;
        //    //cutMeshObject.transform.localScale = transform.localScale;

        //    cutObject = cutMeshObject;

        //    // 全部終わったあとでDestroy
        //    foreach (var obj in meshObjects) {
        //        Destroy(obj);
        //    }

        //    if (!isEqaulOriginal) {
        //        Destroy(gameObject);
        //    }
        //}

        //// ラインを削除
        ////Destroy(lineRenderer.gameObject);

        //// カット処理
        //var cutObjects = MeshCut.CutMesh(cutObject, startPoint, attackNormal);
        //SetUpCuttedObject(cutObjects.original_anitiNormalside, -attackNormal);
        //SetUpCuttedObject(cutObjects.copy_normalside, attackNormal);
    }

    /// <summary>
    /// エディタ上でラインを表示する
    /// </summary>
    private void OnDrawGizmos()
    {
        startPoint = transform.position + offset + Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;
        endPoint = transform.position + offset - Quaternion.Euler(0, 0, angle) * Vector3.right * lineLength * 0.5f;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(startPoint, endPoint);
    }

    /// <summary>
    /// 線と線分間の最短距離を求める
    /// </summary>
    private float DistanceBetweenLineAndSegment(Vector2 lineA, Vector2 lineB, Vector2 segA, Vector2 segB)
    {
        float d1 = DistancePointToLine(segA, lineA, lineB);
        float d2 = DistancePointToLine(segB, lineA, lineB);
        return Mathf.Min(d1, d2);
    }

    /// <summary>
    /// 点と線の最短距離を求める
    /// </summary>
    private float DistancePointToLine(Vector2 point, Vector2 lineStart, Vector2 lineEnd)
    {
        Vector2 line = lineEnd - lineStart;
        Vector2 toPoint = point - lineStart;
        float t = Mathf.Clamp01(Vector2.Dot(toPoint, line) / line.sqrMagnitude);
        Vector2 projection = lineStart + t * line;
        return Vector2.Distance(point, projection);
    }

    /// <summary>
    /// カット後のオブジェクトにコライダーや剛体を付与して設定する
    /// </summary>
    private void SetUpCuttedObject(GameObject gameObject, Vector3 normal)
    {
        System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        Collider collision = gameObject.GetComponent<Collider>();

        if (collision != null) {
            Destroy(collision);
        }

        var rb = gameObject.GetComponent<Rigidbody>();

        if (rb == null) {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None | RigidbodyConstraints.FreezePositionZ;

        // プレイヤーの攻撃に応じて初速を与える
        rb.AddForce(playerAttack.GetComponent<Rigidbody>().linearVelocity * 0.5f + normal * cutForce, ForceMode.Impulse);

        // 時間経過で縮小・消滅するコンポーネント追加
        //gameObject.AddComponent<ShrinkOnFall>();

        // 不要なコンポーネントを削除
        Destroy(gameObject.GetComponent<WeakPointEnemy>());
        Destroy(gameObject.GetComponent<LineRenderer>());
        Destroy(gameObject.GetComponent<EnemyBasic>());

        // もし子オブジェクトにLineObjectがあれば削除
        Transform lineObject = gameObject.transform.Find("LineObject");
        if (lineObject != null)
        {
            Destroy(lineObject.gameObject);
        }

        // デフォルトレイヤーに変更
        gameObject.layer = LayerMask.NameToLayer("Default");
    }

    private void Cut()
    {
        // メッシュのカット処理
        Vector3 attackNormal = Vector3.Cross(endPoint - startPoint, Vector3.forward).normalized;
        GameObject cutObject = meshObjects[0];

        // メッシュが複数あった場合はメッシュを一つにする処理をする
        if (meshObjects.Count > 1) {
            bool isEqaulOriginal = false;

            CombineInstance[] combineInstance = new CombineInstance[meshObjects.Count];
            Material[] materials = null;

            for (int i = 0; i < meshObjects.Count; i++) {
                Mesh mesh;

                var obj = meshObjects[i];

                if (obj == gameObject) isEqaulOriginal = true;

                Transform parent = obj.transform.parent;

                var smr = obj.GetComponent<SkinnedMeshRenderer>();

                // スケールと移動を一旦原点に戻す
                Vector3 originalScale = smr.transform.localScale;

                smr.transform.localScale = Vector3.one;

                if (smr != null) {
                    mesh = new Mesh();
                    smr.BakeMesh(mesh);

                    if (materials == null)
                        materials = smr.sharedMaterials;

                } else {
                    mesh = Instantiate(obj.GetComponent<MeshFilter>().sharedMesh);
                    if (materials == null)
                        materials = obj.GetComponent<MeshRenderer>().sharedMaterials;
                }

                // スケールと移動を元に戻す
                smr.transform.localScale = originalScale;

                combineInstance[i].mesh = mesh;
                combineInstance[i].transform = obj.transform.localToWorldMatrix;
                //combineInstance[i].transform = Matrix4x4.identity;
            }

            Mesh combinedMesh = new Mesh();
            combinedMesh.CombineMeshes(combineInstance, true, false);

            // 新しい結合後のメッシュを生成
            GameObject cutMeshObject = new GameObject("CutMeshObject");
            cutMeshObject.AddComponent<MeshFilter>().mesh = combinedMesh;
            cutMeshObject.AddComponent<MeshRenderer>().materials = materials;
            cutMeshObject.transform.position = transform.position;
            cutMeshObject.transform.rotation = transform.rotation;
            //cutMeshObject.transform.localScale = transform.localScale;

            cutObject = cutMeshObject;

            // 全部終わったあとでDestroy
            foreach (var obj in meshObjects) {
                Destroy(obj);
            }

            if (!isEqaulOriginal) {
                Destroy(gameObject);
            }
        } else {
            // スキンメッシュだったらfilterとrendererを生成
            SkinnedMeshRenderer smr = cutObject.GetComponent<SkinnedMeshRenderer>();
            if (smr != null) {
                Mesh mesh = new Mesh();
                smr.BakeMesh(mesh);
                cutObject.AddComponent<MeshFilter>().mesh = mesh;
                cutObject.AddComponent<MeshRenderer>().materials = smr.sharedMaterials;

                smr.transform.SetParent(null);
                smr.transform.localScale = Vector3.one;

                if (smr.gameObject != gameObject) {
                    Destroy(gameObject);
                }

                DestroyImmediate(smr);
            }

            // カットオブジェクトが自分自身の子供だったら、親を削除
            if (IsParentMe(cutObject.transform.parent)) {
                cutObject.transform.SetParent(null);
                Destroy(gameObject);
            }
        }

        // ラインを削除
        //Destroy(lineRenderer.gameObject);

        // ヒットエフェクトを再生
        PlayCutEffect();

        // カット処理
        var cutObjects = MeshCut.CutMesh(cutObject, startPoint, attackNormal);
        SetUpCuttedObject(cutObjects.original_anitiNormalside, -attackNormal);
        SetUpCuttedObject(cutObjects.copy_normalside, attackNormal);

    }

    private void PlayCutEffect()
    {
        if (SennEffectPrefab != null)
        {
            // 一閃の中心位置（startとendの中間）に再生
            Vector3 center = (startPoint + endPoint) * 0.5f;
            Quaternion rot = Quaternion.LookRotation(Vector3.forward, endPoint - startPoint); // 縦向きエフェクト用
            Instantiate(SennEffectPrefab, center, rot).Play();
        }
    }

    private void PlayHitSlashEffect()
    {
        if (HitSlashEffectPrefab != null)
        {
            Vector3 center = (startPoint + endPoint) * 0.5f;
            Vector3 direction = (endPoint - startPoint).normalized;

            VisualEffect fx = Instantiate(HitSlashEffectPrefab, center, Quaternion.identity);
            fx.SetVector3("CutDirection", direction); // ← VFX Graphに渡す
            Debug.Log("dir: " + direction);
            fx.Play();
        }
    }

    public void RerollLineAngle()
    {
        if (isRandomDivide && randAngles.Count > 0)
        {
            angle = randAngles[Random.Range(0, randAngles.Count)];
        }
    }

    bool IsParentMe(Transform parent)
    {
        if (parent == null) return false;
        if (parent == transform) return true;
        return IsParentMe(parent.parent);
    }
}