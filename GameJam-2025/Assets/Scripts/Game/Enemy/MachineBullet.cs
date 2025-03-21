using UnityEngine;

public class MachineBullet : MonoBehaviour
{
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        // 0.5秒経ったらプレイヤーゆっくりを追尾する
        if (Time.time > 0.5f)
        {
            transform.LookAt(player.transform);
            // 弾をプレイヤーに向かって進める
            transform.position += transform.forward * 0.02f;
        }

        // 5秒後に消す
        Destroy(gameObject, 5.0f);
    }

    // なにかにぶつかったら消す
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) // プレイヤーにあたったら
        {
            Destroy(gameObject); // 弾を消す
        }
    }
}