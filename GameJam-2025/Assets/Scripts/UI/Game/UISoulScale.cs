using UnityEngine;

public class UISoulScale : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 1.0f; // Scale speed
    [SerializeField] private float minScale = 0.5f; // Minimum scale
    private Vector3 firstScale;
    private PlayerStatus playerStatus;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStatus = GamePlayManager.instance.GetPlayer().GetComponent<PlayerStatus>();
        firstScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        float healthPer = playerStatus.GetHealth() / playerStatus.maxHealth;
        Vector3 scale = Vector3.Lerp(transform.localScale, firstScale * healthPer, scaleSpeed * Time.deltaTime);

        // 最小サイズだったら？
        if(scale.sqrMagnitude / firstScale.sqrMagnitude < minScale * minScale) {
            return;
        }

        // スケールを更新
        transform.localScale = scale;
    }
}
