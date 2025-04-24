using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // スポーンのモード（1回のみ or 一定間隔でスポーン）
    public enum SpawnMode { Once, Seconds }

    // スポーンするエネミーの種類（ランダム・生物のみ・機械のみ）
    public enum SpawnType { Random, BiologicalOnly, MechanicalOnly }

    [Header("エネミーのプレハブ")]
    [SerializeField] private GameObject biologicalEnemyPrefab; // 生物エネミーのプレハブ
    [SerializeField] private GameObject mechanicalEnemyPrefab; // 機械エネミーのプレハブ

    [Header("スポーン設定")]
    [SerializeField] private SpawnMode spawnMode = SpawnMode.Seconds; // スポーンモード選択
    [SerializeField] private SpawnType spawnType = SpawnType.Random; // スポーン方式の選択
    [SerializeField] private float spawnInterval = 2.0f; // スポーン間隔（秒）

    [Header("スポーン位置の設定")]
    [SerializeField] private float spawnOffsetX = 2.0f; // 左右のスポーンオフセット距離
    [SerializeField] private float spawnDelayBetweenPositions = 0.3f; // 各スポーン位置間のディレイ時間

    private Vector3 spawnCenter; // スポーンの中心座標（ワールド座標）
    private bool spawnOnce = false; // 一回だけスポーンしたかの判定（SpawnMode.Once用）

    private void Start()
    {
        // スポーンの基準座標を取得
        spawnCenter = transform.position;
        Debug.Log($"[EnemySpawner] Spawn Center Position: {spawnCenter}");

        // スポーンモードに応じて処理を開始
        if (spawnMode == SpawnMode.Seconds)
        {
            StartCoroutine(SpawnEnemiesLoop()); // 一定間隔でスポーンを繰り返す
        }
        else if (spawnMode == SpawnMode.Once)
        {
            StartCoroutine(SpawnEnemyGroupWithDelay()); // 1回だけスポーン
        }
    }

    // 一定間隔ごとにエネミーをスポーンする
    private IEnumerator SpawnEnemiesLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            //StartCoroutine(SpawnEnemyGroupWithDelay());

            SpawnEnemyAtPosition(spawnCenter);
        }
    }

    // 0.5秒のディレイ後にスポーンを実行
    private IEnumerator SpawnEnemyGroupWithDelay()
    {
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(SpawnEnemiesWithDelay());
    }

    // 各スポーン位置にディレイをかけながらエネミーをスポーン
    private IEnumerator SpawnEnemiesWithDelay()
    {
        if (spawnMode == SpawnMode.Once && spawnOnce) yield break; // 1回のみのモードで既にスポーン済みなら終了
        spawnOnce = true;

        // スポーン位置を決定
        Vector3 posLeft = transform.position + Vector3.left * spawnOffsetX; // 左のスポーン位置
        Vector3 posCenter = transform.position; // 中央のスポーン位置
        Vector3 posRight = transform.position + Vector3.right * spawnOffsetX; // 右のスポーン位置

        Debug.Log($"Spawn Positions: Left={posLeft}, Center={posCenter}, Right={posRight}");

        // 左の位置にエネミーをスポーン
        yield return StartCoroutine(SpawnEnemyWithDelay(posCenter));

        // 中央の位置にエネミーをスポーン
        yield return StartCoroutine(SpawnEnemyWithDelay(posLeft));

        // 右の位置にエネミーをスポーン
        yield return StartCoroutine(SpawnEnemyWithDelay(posRight));
    }

    // 指定の位置にエネミーをスポーンする（ディレイあり）
    private IEnumerator SpawnEnemyWithDelay(Vector3 worldPosition)
    {
        yield return new WaitForSeconds(spawnDelayBetweenPositions); // 指定したディレイ時間待機
        SpawnEnemyAtPosition(worldPosition);
    }

    // エネミーをスポーンさせる
    private void SpawnEnemyAtPosition(Vector3 worldPosition)
    {
        // スポーンタイプに応じたエネミーの選択
        GameObject enemyPrefab = spawnType switch
        {
            SpawnType.Random => Random.Range(0, 2) == 0 ? biologicalEnemyPrefab : mechanicalEnemyPrefab,
            SpawnType.BiologicalOnly => biologicalEnemyPrefab,
            SpawnType.MechanicalOnly => mechanicalEnemyPrefab,
            _ => null
        };

        // 選択されたエネミーが存在すればスポーン
        if (enemyPrefab != null)
        {
            GameObject spawnedEnemy = Instantiate(enemyPrefab, worldPosition, Quaternion.identity);
            spawnedEnemy.transform.SetParent(null, true); // 親を解除しワールド座標に固定
        }
    }
}
