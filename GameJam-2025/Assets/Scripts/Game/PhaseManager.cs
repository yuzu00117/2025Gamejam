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
    [Header("各フェーズのスポナー設定（1フェーズに複数スポナー可）")]
    [SerializeField] private List<PhaseSpawnerGroup> phaseSpawnerGroups;

    [SerializeField] private GameObject resultCanvas;  // 追加: リザルト表示用キャンバス

    private int currentPhaseIndex = 0;

    public void Start()
    {
        if (resultCanvas != null)
            resultCanvas.SetActive(false);  // 初期非表示
        StartCoroutine(BeginPhase(currentPhaseIndex));
    }

    private IEnumerator BeginPhase(int phaseIndex)
    {
        if (phaseIndex >= phaseSpawnerGroups.Count)
        {
            Debug.Log("[PhaseManager] 全フェーズ完了！");
            if (resultCanvas != null)
                resultCanvas.SetActive(true);  // リザルトキャンバスを表示
            yield break;
        }

        Debug.Log($"[PhaseManager] フェーズ {phaseIndex + 1} 開始");

        yield return new WaitForSeconds(1.5f);

        List<GameObject> spawnerGroup = phaseSpawnerGroups[phaseIndex].spawners;
        int completedCount = 0;

        foreach (var spawnerObj in spawnerGroup)
        {
            spawnerObj.SetActive(true);
            var spawner = spawnerObj.GetComponent<EnemySpawner>();

            if (spawner == null)
            {
                Debug.LogError($"[PhaseManager] スポナーにEnemySpawnerが見つかりません: {spawnerObj.name}");
                continue;
            }

            spawner.OnAllEnemiesDefeated += () =>
            {
                completedCount++;
                Debug.Log($"[PhaseManager] スポナー終了通知: {spawnerObj.name}");

                if (completedCount >= spawnerGroup.Count)
                {
                    Debug.Log($"[PhaseManager] フェーズ {phaseIndex + 1} 完了");
                    StartCoroutine(EndPhase());
                }
            };
        }
    }

    private IEnumerator EndPhase()
    {
        yield return new WaitForSeconds(1.0f);
        currentPhaseIndex++;
        StartCoroutine(BeginPhase(currentPhaseIndex));
    }
}
