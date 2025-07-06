/// <summary>
/// リザルト画面が表示された後、指定秒数待ってから次のシーンへ自動遷移するためのスクリプト。
/// 作成者: yuzu00117
/// </summary>
/// <remarks>
/// <para><b>概要:</b></para>
/// <para>・リザルト画面が表示された後、指定秒数待ってから次のシーンへ自動遷移するためのスクリプト。</para>
/// <para>・Canvasコンポーネントがアタッチされている必要がある。</para>
/// <para>・遷移先のシーン名と待機時間はInspectorから設定可能。</para>
/// <para>・Canvasが非アクティブ化された場合はコルーチンを停止する。</para>
/// </remarks>

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

#if UNITY_EDITOR
using UnityEditor;  // SceneAsset を扱うのに必要
#endif

[RequireComponent(typeof(Canvas))]
public class ResultCanvasTimer : MonoBehaviour
{
    [Tooltip("リザルト表示後、何秒待って次のシーンへ移るか")]
    [SerializeField] private float delaySeconds = 10f;

    // Editor 上でドラッグ＆ドロップできるシーンアセット
    #if UNITY_EDITOR
    [Tooltip("Inspector で選択する遷移先シーン")]
    [SerializeField] private SceneAsset nextSceneAsset;
    #endif

    // ビルド時に使うシーン名（Inspector からは隠す）
    [SerializeField, HideInInspector] private string nextSceneName;

    private Coroutine timerCoroutine;

    // Inspector 変更時や保存時に自動でシーン名を更新
    private void OnValidate()
    {
    #if UNITY_EDITOR
        if (nextSceneAsset != null)
            nextSceneName = nextSceneAsset.name;
    #endif
    }

    private void OnEnable()
    {
        // 既に走っているコルーチンがあれば停止してから再スタート
        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);
        timerCoroutine = StartCoroutine(AutoLoadNextScene());
    }

    private void OnDisable()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    private IEnumerator AutoLoadNextScene()
    {
        yield return new WaitForSeconds(delaySeconds);

        // ビルド後は nextSceneName を使ってシーンをロード
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            Debug.LogWarning($"[{nameof(ResultCanvasTimer)}] nextSceneName が未設定です。");
    }
}
