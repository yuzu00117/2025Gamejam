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
    // エネミーがすべて倒されたときに呼び出されるイベント   
    public System.Action OnAllEnemiesDefeated;

    [Header("エネミーのプレハブ")]

    // スポーンするエネミーのプレハブを指定
    [SerializeField] private GameObject EnemyType1;
    [SerializeField] private GameObject EnemyType2;
    [SerializeField] private GameObject EnemyType3;

    [Header("スポーン位置の設定")]
    [SerializeField, Tooltip("各スポーン位置間のディレイ時間（秒）")] private float spawnDelayBetweenPositions = 0.3f; // 各スポーン位置間のディレイ時間
    [SerializeField, Tooltip("スポーンオフセット距離（左右）")] private float spawnOffsetX = 2.0f; // 左右のスポーンオフセット距離
    
    [Header("スポーン回数設定")]
    [SerializeField, Tooltip("スポーンさせる最大回数（0以下はスポーンしない）")]
    private int maxSpawnCount = 1;

    private int currentSpawnCount = 0;
    private Vector3 spawnCenter;
    private List<GameObject> spawnedEnemies = new List<GameObject>();

    private void Start()
    {
        spawnCenter = transform.position;
        Debug.Log($"[EnemySpawner] Spawn Center Position: {spawnCenter}");
        StartCoroutine(SpawnEnemiesLoop());
    }

    private IEnumerator SpawnEnemiesLoop()
    {
        for (currentSpawnCount = 0; currentSpawnCount < maxSpawnCount; currentSpawnCount++)
        {
            yield return new WaitUntil(() => AllEnemiesDefeated());
            yield return SpawnEnemyGroupWithDelay();
        }
        // 最後のWaveも全滅した後に通知（ここでようやくフェーズ進行）
        yield return new WaitUntil(() => AllEnemiesDefeated());
        Debug.Log("[EnemySpawner] スポーン完了＆全敵撃破 → 完了通知送信");
        OnAllEnemiesDefeated?.Invoke();
        // 最大スポーン回数に達したら自分自身を破棄
        Destroy(gameObject);


    }

    private IEnumerator SpawnEnemyGroupWithDelay()
    {
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(SpawnEnemiesWithDelay());
    }

    private IEnumerator SpawnEnemiesWithDelay()
    {
        spawnedEnemies.Clear();

        Vector3 posLeft = transform.position + Vector3.left * spawnOffsetX;
        Vector3 posCenter = transform.position;
        Vector3 posRight = transform.position + Vector3.right * spawnOffsetX;

        Debug.Log($"Spawn Positions: Left={posLeft}, Center={posCenter}, Right={posRight}");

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
        GameObject enemyPrefab = null;

        for (int i = 0; i < enemyPrefabs.Length; i++)
        {
            enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            if (enemyPrefab != null) break;
        }

        if (enemyPrefab != null)
        {
            GameObject spawnedEnemy = Instantiate(enemyPrefab, worldPosition, Quaternion.identity);
            spawnedEnemy.transform.SetParent(null, true);
            spawnedEnemies.Add(spawnedEnemy);

            var destroyNotifier = spawnedEnemy.AddComponent<EnemyDestroyNotifier>();
            destroyNotifier.OnDestroyed += () => spawnedEnemies.Remove(spawnedEnemy);
        }
        else
        {
            Debug.LogWarning("No valid enemy prefab found to spawn.");
        }
    }

    private bool AllEnemiesDefeated()
    {
        spawnedEnemies.RemoveAll(e => e == null);
        return spawnedEnemies.Count == 0;
    }

    // 現在のスポーンカウントを取得
    public int GetCurrentSpawnCount()
    {
        return currentSpawnCount;
    }
}

public class EnemyDestroyNotifier : MonoBehaviour
{
    public System.Action OnDestroyed;
    private void OnDestroy()
    {
        OnDestroyed?.Invoke();
    }
}
