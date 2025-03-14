using UnityEngine;
using UnityEngine.UI;

public class PlayerAttackDirection : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform attackArrow;
    [SerializeField] private float radius = 3.0f;

    private PlayerAttack attack;
    private RectTransform rectTransform;
    private Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attack = player.GetComponent<PlayerAttack>();
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        //if(attack.IsCharging()) {
        //    image.enabled = true;
            
        //    //Color color = image.color;
        //    //color.a = attack.GetChargePer();

        //    //image.color = color;

        //} else {
        //    image.enabled = false;
        //}

        // 方向から角度を求める
        Vector2 dir = attack.GetDirection().normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // カメラ座標の取得
        attackArrow.localPosition = new Vector3(dir.x, dir.y, 0.0f) * radius;
        Vector2 screenPos = Camera.main.WorldToScreenPoint(attackArrow.position);

        // 位置の更新
        rectTransform.position = screenPos;
    }
}
