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

/// <summary>
/// リザルト画面が表示された後、指定秒数待ってから次のシーンへ自動遷移するためのスクリプト。
/// </summary>
[RequireComponent(typeof(Canvas))]
public class ResultCanvasTimer : MonoBehaviour
{
    [Tooltip("リザルト表示後、何秒待って次のシーンへ移るか")]
    [SerializeField] private float delaySeconds = 10f;

    [Tooltip("遷移先のシーン名 (Build Settings に登録したもの)")]
    [SerializeField] private string nextSceneName;

    private Coroutine timerCoroutine;

    private void OnEnable()
    {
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

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            Debug.LogWarning($"[{nameof(ResultCanvasTimer)}] nextSceneName が未設定です。");
    }
}
