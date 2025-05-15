using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // スポーンのモード（1回のみ or 一定間隔でスポーン）
    public enum SpawnMode { Once, Multiple }

    [Header("エネミーのプレハブ")]

    // スポーンするエネミーのプレハブを指定
    [SerializeField] private GameObject EnemyType1; 
    [SerializeField] private GameObject EnemyType2; 
    [SerializeField] private GameObject EnemyType3;

    [Header("スポーン設定")]
    [SerializeField] private SpawnMode spawnMode = SpawnMode.Multiple; 
    [SerializeField, Tooltip("スポーン間隔（秒）")] private float spawnInterval = 2.0f; // スポーン間隔（秒）

    [Header("スポーン位置の設定")]
    [SerializeField, Tooltip("スポーンオフセット距離（左右）")] private float spawnOffsetX = 2.0f; // 左右のスポーンオフセット距離
    [SerializeField, Tooltip("各スポーン位置間のディレイ時間（秒）")] private float spawnDelayBetweenPositions = 0.3f; // 各スポーン位置間のディレイ時間

    private Vector3 spawnCenter; // スポーンの中心座標（ワールド座標）
    private bool spawnOnce = false; // 一回だけスポーンしたかの判定（SpawnMode.Once用）

    private void Start()
    {
        // スポーンの基準座標を取得
        spawnCenter = transform.position;
        Debug.Log($"[EnemySpawner] Spawn Center Position: {spawnCenter}");

        // スポーンモードに応じて処理を開始
        if (spawnMode == SpawnMode.Multiple) 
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
            StartCoroutine(SpawnEnemyGroupWithDelay());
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
        // ランダムにエネミーを選択
        GameObject[] enemyPrefabs = { EnemyType1, EnemyType2, EnemyType3 };
        GameObject enemyPrefab = null;

        // 有効なプレハブが選択されるまで繰り返す
        for (int i = 0; i < enemyPrefabs.Length; i++)
        {
            enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            if (enemyPrefab != null) break; // 有効なプレハブが見つかったら終了
        }

        // 選択されたエネミーが存在すればスポーン
        if (enemyPrefab != null)
        {
            GameObject spawnedEnemy = Instantiate(enemyPrefab, worldPosition, Quaternion.identity);
            spawnedEnemy.transform.SetParent(null, true); // 親を解除しワールド座標に固定
        }
        else
        {
            Debug.LogWarning("No valid enemy prefab found to spawn.");
        }
    }
}
