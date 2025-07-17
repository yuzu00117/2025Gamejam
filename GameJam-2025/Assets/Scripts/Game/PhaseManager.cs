using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 複数のEnemySpawnerを起動・管理し、全てのスポナーの敵が全滅したら次フェーズへ進行。
/// /// 作成者: yuzu00117
/// </summary>
[System.Serializable]
public class PhaseSpawnerGroup
{
    public List<GameObject> spawners; // このフェーズで起動するスポナー群
}

public class PhaseManager : MonoBehaviour
{
    [SerializeField] private List<PhaseSpawnerGroup> phaseSpawnerGroups;
    [SerializeField] private GameObject resultCanvas;

    [Header("ウェイト設定")]
    [SerializeField] private float phaseStartDelay = 0.5f;  // フェーズ開始前の待ち時間
    [SerializeField] private float phaseEndDelay   = 0.3f;  // フェーズ終了後の待ち時間

    private int currentPhaseIndex = 0;

    private void Start()
    {
        if (resultCanvas != null)
            resultCanvas.SetActive(false);

        StartCoroutine(BeginPhase(currentPhaseIndex));
    }

    private IEnumerator BeginPhase(int phaseIndex)
    {
        if (phaseIndex >= phaseSpawnerGroups.Count)
        {
            if (resultCanvas != null)
                resultCanvas.SetActive(true);
            yield break;
        }

        Debug.Log($"[PhaseManager] フェーズ {phaseIndex + 1} 開始");
        yield return new WaitForSeconds(phaseStartDelay);

        var spawners = phaseSpawnerGroups[phaseIndex].spawners;
        int completedCount = 0;

        foreach (var obj in spawners)
        {
            obj.SetActive(true);
            var spawner = obj.GetComponent<EnemySpawner>();
            if (spawner == null)
            {
                Debug.LogError($"[PhaseManager] EnemySpawner が見つかりません: {obj.name}");
                continue;
            }

            spawner.OnAllEnemiesDefeated += () =>
            {
                completedCount++;
                if (completedCount >= spawners.Count)
                {
                    Debug.Log($"[PhaseManager] フェーズ {phaseIndex + 1} 完了");
                    StartCoroutine(EndPhase());
                }
            };
        }
    }

    private IEnumerator EndPhase()
    {
        yield return new WaitForSeconds(phaseEndDelay);
        currentPhaseIndex++;
        StartCoroutine(BeginPhase(currentPhaseIndex));
    }
}

