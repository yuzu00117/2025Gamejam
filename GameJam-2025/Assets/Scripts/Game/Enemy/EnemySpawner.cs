using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public System.Action OnAllEnemiesDefeated;

    [Header("エネミーのプレハブ")]
    [SerializeField] private GameObject EnemyType1;
    [SerializeField] private GameObject EnemyType2;
    [SerializeField] private GameObject EnemyType3;

    [Header("スポーン設定")]
    [SerializeField, Tooltip("各スポーン位置間のディレイ時間（秒）")]
    private float spawnDelayBetweenPositions = 0.3f;
    [SerializeField, Tooltip("スポーンオフセット距離（左右）")]
    private float spawnOffsetX = 2.0f;
    [SerializeField, Tooltip("Wave開始前の待機時間（秒）")]
    private float spawnStartDelay = 0.0f;
    [SerializeField, Tooltip("スポーンさせる最大Wave数（0以下はスポーンしない）")]
    private int maxSpawnCount = 1;

    private int currentSpawnCount = 0;
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private List<GameObject> validPrefabs = new List<GameObject>();

    private void Start()
    {
        // 一度だけフィルタリングしておく
        if (EnemyType1 != null) validPrefabs.Add(EnemyType1);
        if (EnemyType2 != null) validPrefabs.Add(EnemyType2);
        if (EnemyType3 != null) validPrefabs.Add(EnemyType3);
        if (validPrefabs.Count == 0)
        {
            Debug.LogWarning("EnemySpawner: No enemy prefabs assigned!");
            enabled = false;
            return;
        }

        StartCoroutine(SpawnEnemiesLoop());
    }

    private IEnumerator SpawnEnemiesLoop()
    {
        while (currentSpawnCount < maxSpawnCount)
        {
            currentSpawnCount++;
            yield return new WaitForSeconds(spawnStartDelay);
            yield return new WaitUntil(AllEnemiesDefeated);
            yield return StartCoroutine(SpawnEnemiesWithDelay());
        }

        yield return new WaitUntil(AllEnemiesDefeated);
        OnAllEnemiesDefeated?.Invoke();
        Destroy(gameObject);
    }

    private IEnumerator SpawnEnemiesWithDelay()
    {
        // スポーン位置を配列に
        Vector3[] positions = new Vector3[]
        {
            transform.position,
            transform.position + Vector3.left * spawnOffsetX,
            transform.position + Vector3.right * spawnOffsetX,
        };

        // 登録プレハブ数だけ（最大3体）スポーン
        int spawnCount = Mathf.Min(validPrefabs.Count, positions.Length);
        for (int i = 0; i < spawnCount; i++)
        {
            yield return new WaitForSeconds(spawnDelayBetweenPositions);
            var prefab = validPrefabs[Random.Range(0, validPrefabs.Count)];
            var e = Instantiate(prefab, positions[i], Quaternion.identity);
            e.transform.SetParent(null, true);
            spawnedEnemies.Add(e);

            // 倒されたらリストから除外
            var notifier = e.AddComponent<EnemyDestroyNotifier>();
            notifier.OnDestroyed += () => spawnedEnemies.Remove(e);
        }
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
