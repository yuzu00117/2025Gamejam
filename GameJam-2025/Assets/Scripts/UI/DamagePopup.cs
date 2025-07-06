using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI damageText;    // ダメージ表示用のテキスト
    [SerializeField] private float floatSpeed = 30.0f;        // 上に移動する速度
    [SerializeField] private float fadeDuration = 2.0f;       // フェードアウトにかかる時間

    private float elapsed;

    public void Init(int damage)
    {
        damageText.text = damage.ToString();
        elapsed = 0f;
        // 不透明に戻す
        var c = damageText.color;
        damageText.color = new Color(c.r, c.g, c.b, 1f);
    }

    private void Update()
    {
        // 上へ移動
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime, Space.Self);

        // フェード
        elapsed += Time.deltaTime;
        float alpha = 1f - (elapsed / fadeDuration);
        var c = damageText.color;
        damageText.color = new Color(c.r, c.g, c.b, Mathf.Max(alpha, 0f));

        // 終了したら破棄
        if (elapsed >= fadeDuration)
            Destroy(gameObject);
    }
}
