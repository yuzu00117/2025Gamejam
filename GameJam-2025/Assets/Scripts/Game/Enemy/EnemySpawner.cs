using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// エネミーを自動的にスポーンするコンポーネント。
/// 作成者: yuzu00117
/// </summary>
/// <remarks>
/// <para><b>概要:</b></para>
/// <para>・3種類のエネミープレハブ（EnemyType1, EnemyType2, EnemyType3）をInspectorで指定可能。</para>
/// <para>・スポーン間隔、スポーン位置のオフセット、private IEnumerator SpawnEnemiesLoop()を設定可能。</para>
/// <para>・スポーン時は左・中央・右の3箇所に順番にエネミーを出現させる。</para>
/// <para>・スポーンしたエネミーがすべて倒されるまで、次のエネミーはスポーンしない。</para>
/// <para>・プレハブが未設定の場合は警告を出力。</para>
/// </remarks>

public class EnemySpawner : MonoBehaviour
{
    public System.Action OnAllEnemiesDefeated;

    [Header("エネミーのプレハブ")]
    [SerializeField] private GameObject EnemyType1;
    [SerializeField] private GameObject EnemyType2;
    [SerializeField] private GameObject EnemyType3;

    [Header("スポーン位置の設定")]
    [SerializeField, Tooltip("各スポーン位置間のディレイ時間（秒）")]
    private float spawnDelayBetweenPositions = 0.3f;
    [SerializeField, Tooltip("スポーンオフセット距離（左右）")]
    private float spawnOffsetX = 2.0f;

    [Header("スポーンするまでのディレイ設定")]
    [SerializeField, Tooltip("開始前の待機時間（秒）")]
    private float spawnStartDelay = 0.0f;

    [Header("スポーン回数設定")]
    [SerializeField, Tooltip("スポーンさせる最大回数（0以下はスポーンしない）")]
    private int maxSpawnCount = 1;

    private int currentSpawnCount = 0;
    private List<GameObject> spawnedEnemies = new List<GameObject>();

    private void Start()
    {
        StartCoroutine(SpawnEnemiesLoop());
    }

    private IEnumerator SpawnEnemiesLoop()
    {
        for (currentSpawnCount = 0; currentSpawnCount < maxSpawnCount; currentSpawnCount++)
        {
            // Wave開始前の待機
            yield return new WaitForSeconds(spawnStartDelay);

            // 既存の全滅待ち → グループスポーン
            yield return new WaitUntil(() => AllEnemiesDefeated());
            yield return StartCoroutine(SpawnEnemyGroupWithDelay());
        }

        // 最終Wave全滅後の通知
        yield return new WaitUntil(() => AllEnemiesDefeated());
        OnAllEnemiesDefeated?.Invoke();
        Destroy(gameObject);
    }

    private IEnumerator SpawnEnemyGroupWithDelay()
    {
        yield return new WaitForSeconds(spawnStartDelay);
        yield return StartCoroutine(SpawnEnemiesWithDelay());
    }

    private IEnumerator SpawnEnemiesWithDelay()
    {
        spawnedEnemies.Clear();
        Vector3 posLeft = transform.position + Vector3.left * spawnOffsetX;
        Vector3 posCenter = transform.position;
        Vector3 posRight = transform.position + Vector3.right * spawnOffsetX;

        yield return StartCoroutine(SpawnEnemyWithDelay(posCenter));
        yield return StartCoroutine(SpawnEnemyWithDelay(posLeft));
        yield return StartCoroutine(SpawnEnemyWithDelay(posRight));
    }

    private IEnumerator SpawnEnemyWithDelay(Vector3 worldPosition)
    {
        yield return new WaitForSeconds(spawnDelayBetweenPositions);
        SpawnEnemyAtPosition(worldPosition);
    }

    private void SpawnEnemyAtPosition(Vector3 worldPosition)
    {
        GameObject[] enemyPrefabs = { EnemyType1, EnemyType2, EnemyType3 };
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (enemyPrefab == null)
        {
            Debug.LogWarning("No valid enemy prefab found to spawn.");
            return;
        }

        var spawnedEnemy = Instantiate(enemyPrefab, worldPosition, Quaternion.identity);
        spawnedEnemy.transform.SetParent(null, true);
        spawnedEnemies.Add(spawnedEnemy);

        var destroyNotifier = spawnedEnemy.AddComponent<EnemyDestroyNotifier>();
        destroyNotifier.OnDestroyed += () => spawnedEnemies.Remove(spawnedEnemy);
    }

    private bool AllEnemiesDefeated()
    {
        spawnedEnemies.RemoveAll(e => e == null);
        return spawnedEnemies.Count == 0;
    }

    public int GetCurrentSpawnCount() => currentSpawnCount;
}

public class EnemyDestroyNotifier : MonoBehaviour
{
    public System.Action OnDestroyed;
    private void OnDestroy() => OnDestroyed?.Invoke();
}

