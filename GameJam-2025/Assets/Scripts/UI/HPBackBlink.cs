using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HPBack の UI を体力減少時に点滅させるクラス
/// </summary>
public class HPBackBlink : MonoBehaviour
{
    [SerializeField] private Image hpBackImage;          // 点滅対象の Image
    [SerializeField] private PlayerStatus playerStatus;  // プレイヤーステータス参照

    [SerializeField] private float fadeDuration = 0.3f;  // フェード時間
    [SerializeField] private int blinkCount = 3;         // 点滅回数（1回につき2フェード）

    private bool isBlinking = false;
    private Color originalColor;

    private void Start()
    {
        originalColor = hpBackImage.color;
    }

    private void Update()
    {
        // フラグが立っていて、かつ現在点滅していなければ開始
        if (playerStatus.IsHealthDecreasing() && !isBlinking)
        {
            StartCoroutine(FadeBlink());
            playerStatus.ClearHealthDecreaseFlag(); // フラグリセット（再点滅を防ぐ）
        }
    }

    /// <summary>
    /// 点滅コルーチン本体（フェードアウト→インを繰り返す）
    /// </summary>
    private System.Collections.IEnumerator FadeBlink()
    {
        isBlinking = true;

        for (int i = 0; i < blinkCount; i++)
        {
            yield return StartCoroutine(FadeTo(0f)); // フェードアウト
            yield return StartCoroutine(FadeTo(1f)); // フェードイン
        }

        hpBackImage.color = originalColor;
        isBlinking = false;
    }

    /// <summary>
    /// Image の Alpha を指定値にフェード
    /// </summary>
    private System.Collections.IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = hpBackImage.color.a;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
            hpBackImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            timer += Time.deltaTime;
            yield return null;
        }

        hpBackImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, targetAlpha);
    }
}
