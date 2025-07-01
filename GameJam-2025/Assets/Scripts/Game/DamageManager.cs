using UnityEngine;

public class DamageManager : MonoBehaviour
{
    [Header("ポップアップ用プリハブ（Inspector でセット）")]
    [SerializeField] private GameObject popupPrefab;

    [Header("表示先 Canvas（Inspector でセット）")]
    [SerializeField] private Canvas targetCanvas;

    /// <summary>
    /// ダメージポップアップを表示する
    /// </summary>
    public void ShowDamage(Vector3 worldPos, int damage)
    {
        if (popupPrefab == null)
        {
            Debug.LogError("DamageManager: popupPrefab が設定されていません！");
            return;
        }
        if (targetCanvas == null)
        {
            Debug.LogError("DamageManager: targetCanvas が設定されていません！");
            return;
        }

        // 1. インスタンス生成
        var go = Instantiate(popupPrefab, targetCanvas.transform);

        // 2. ワールド→スクリーン座標変換
        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            targetCanvas.transform as RectTransform,
            screenPos,
            targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCanvas.worldCamera,
            out Vector2 localPos);

        go.GetComponent<RectTransform>().anchoredPosition = localPos;

        // 3. 初期化（DamagePopup スクリプトを想定）
        go.GetComponent<DamagePopup>().Init(damage);
    }
}
