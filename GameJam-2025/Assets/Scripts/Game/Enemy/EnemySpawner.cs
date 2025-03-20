using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // スポーンのモード
    public enum SpawnMode { Once, Seconds }

    // スポーンの種類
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

    private Vector3 spawnCenter; // スポーンの中心座標（ワールド座標）
    private bool spawnOnce = false; // 一回だけスポーンしたかの判定（SpawnMode.Once用）

    private void Start()
    {
        spawnCenter = transform.position;
        Debug.Log($"[EnemySpawner] Spawn Center Position: {spawnCenter}");

        if (spawnMode == SpawnMode.Seconds)
        {
            StartCoroutine(SpawnEnemiesLoop());
        }
        else if (spawnMode == SpawnMode.Once)
        {
            StartCoroutine(SpawnEnemyGroupWithDelay());
        }
    }

    private IEnumerator SpawnEnemiesLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            StartCoroutine(SpawnEnemyGroupWithDelay());
        }
    }

    private IEnumerator SpawnEnemyGroupWithDelay()
    {
        yield return new WaitForSeconds(0.5f); // 0.5秒のディレイ
        SpawnEnemyGroup();
    }

    private void SpawnEnemyGroup()
    {
        if (spawnMode == SpawnMode.Once && spawnOnce) return;
        spawnOnce = true;

        Vector3 posLeft = transform.position + Vector3.left * spawnOffsetX;
        Vector3 posCenter = transform.position;
        Vector3 posRight = transform.position + Vector3.right * spawnOffsetX;

        Debug.Log($"Spawn Positions: Left={posLeft}, Center={posCenter}, Right={posRight}");

        SpawnEnemyAtPosition(posLeft);
        SpawnEnemyAtPosition(posCenter);
        SpawnEnemyAtPosition(posRight);
    }

    private void SpawnEnemyAtPosition(Vector3 worldPosition)
    {
        GameObject enemyPrefab = spawnType switch
        {
            SpawnType.Random => Random.Range(0, 2) == 0 ? biologicalEnemyPrefab : mechanicalEnemyPrefab,
            SpawnType.BiologicalOnly => biologicalEnemyPrefab,
            SpawnType.MechanicalOnly => mechanicalEnemyPrefab,
            _ => null
        };

        if (enemyPrefab != null)
        {
            GameObject spawnedEnemy = Instantiate(enemyPrefab, worldPosition, Quaternion.identity);
            spawnedEnemy.transform.SetParent(null, true);
        }
    }
}
