using UnityEngine;
using UnityEngine.UI;

public class PlayerAttackDirection : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform attackArrow;
    [SerializeField] private float radius = 3.0f;
    [SerializeField] private float delay = 2.0f;
    [SerializeField] private bool isChangePosition = true;
    [SerializeField] private bool isChangeRotation = true;

    private PlayerAttack attack;
    private PlayerStatus status;
    private RectTransform rectTransform;
    private Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attack = player.GetComponent<PlayerAttack>();
        status = player.GetComponent<PlayerStatus>();
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        // 方向から角度を求める
        Vector3 dir = attack.GetDirection().normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // カメラ座標の取得
        //attackArrow.localPosition = new Vector3(dir.x, dir.y, 0.0f) * radius;
        attackArrow.localPosition = Vector3.Slerp(attackArrow.localPosition, new Vector3(dir.x, dir.y, 0.0f) * radius, delay * Time.deltaTime);
        Vector2 screenPos = Camera.main.WorldToScreenPoint(attackArrow.position);

        // 位置の更新
        if(isChangePosition) rectTransform.position = screenPos;
        if(isChangeRotation) rectTransform.rotation = Quaternion.Euler(0.0f, 0.0f, angle);

        image.color = status.GetAbilityColor();
    }
}
