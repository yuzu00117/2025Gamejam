using UnityEngine;

public class UIPlayerHPGage2 : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 1.0f; // Scale speed
    private PlayerStatus playerStatus;
    private Vector3 firstScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStatus = GamePlayManager.instance.GetPlayer().GetComponent<PlayerStatus>();
        firstScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        float health = playerStatus.GetHealth();
        float maxHealth = playerStatus.maxHealth;

        // 割合を求める
        float per = health / maxHealth;

        float scaleX = Mathf.Lerp(transform.localScale.x, firstScale.x * per, scaleSpeed * Time.deltaTime);

        // スケールを変更する
        Vector3 scale = new Vector3(scaleX, firstScale.y, firstScale.z);
        transform.localScale = scale;
    }
}
